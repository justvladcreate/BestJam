using System;
using System.Collections;
using System.Collections.Generic;
using BestJam.UI;
using UnityEngine;

namespace BestJam.Game
{
    /// <summary>
    /// Detective flow: intro, body discovery, locations, interrogations,
    /// journal, accusation and both endings.
    /// </summary>
    public sealed class GameSession : MonoBehaviour
    {
        public static GameSession Instance { get; private set; }

        private AppUI ui;
        private GameScreen screen;
        private GameAudioLibrary audioLibrary;
        private GameState state = new GameState();
        private readonly HashSet<string> visitedLocations = new HashSet<string>();
        private bool tutorialCompleted;
        private bool endingSequence;
        private bool endingRevealPlayed;

        private sealed class NewTopicHint
        {
            public string CharacterId;
            public string CharacterName;
            public string Label;
            public string Hint;
        }

        private DialogueLine[] lines;
        private int lineIndex;
        private Action onDialogueComplete;
        private DialogueChoice[] choices;
        private CharacterDefinition currentCharacter;
        private bool running;

        public bool IsRunning => running;
        public bool IsEnded => state.GameEnded;
        public GameState State => state;

        // Test/debug hooks: drive the same flow without simulating pointer events.
        public void SkipIntroForTests()
        {
            lines = null;
            choices = null;
            onDialogueComplete = null;
            screen.CloseModalsForTests();
            screen.HideDialogue();

            tutorialCompleted = true;
            state.IntroCompleted = true;
            state.BodyFound = true;
            state.JournalUnlocked = true;
            state.AddClue("CL_01");
            state.AddClue("CL_02");
            SetLocation("office");
            screen.SetJournalEnabled(true);
        }

        public void StartInvestigationForTests()
        {
            lines = null;
            choices = null;
            onDialogueComplete = null;
            screen.CloseModalsForTests();
            screen.HideDialogue();

            tutorialCompleted = true;
            state.IntroCompleted = true;
            state.BodyFound = false;
            state.JournalUnlocked = true;
            SetLocation("office");
            screen.SetJournalEnabled(true);
        }

        public void CompleteInterviewsForTests()
        {
            for (int i = 0; i < GameContent.Characters.Length; i++)
            {
                CharacterDefinition character = GameContent.Characters[i];
                for (int j = 0; j < GameContent.MainTopicIds.Length; j++)
                {
                    state.MarkTopic(character.Id, GameContent.MainTopicIds[j]);
                }

                state.SetInterviewed(character.Id, true);
            }

            LocationDefinition location = GameContent.GetLocation(state.CurrentLocationId);
            if (location != null)
            {
                screen.SetLocation(location, state);
            }
        }

        public void AddAllCluesForTests()
        {
            for (int i = 0; i < GameContent.Clues.Length; i++)
            {
                state.AddClue(GameContent.Clues[i].Id);
            }

            LocationDefinition location = GameContent.GetLocation(state.CurrentLocationId);
            if (location != null)
            {
                screen.SetLocation(location, state);
            }
        }

        public void MarkAllPresentedForTests()
        {
            for (int c = 0; c < GameContent.Characters.Length; c++)
            {
                string characterId = GameContent.Characters[c].Id;
                for (int i = 0; i < GameContent.Clues.Length; i++)
                {
                    if (state.HasClue(GameContent.Clues[i].Id))
                    {
                        state.MarkCluePresented(characterId, GameContent.Clues[i].Id);
                    }
                }
            }
        }

        public void PresentEvidenceForTests(string clueId)
        {
            if (currentCharacter == null)
            {
                return;
            }

            ClueDefinition clue = GameContent.GetClue(clueId);
            if (clue != null && state.HasClue(clueId))
            {
                PresentEvidence(clue);
            }
        }

        public void OpenJournalForTests()
        {
            OpenJournal();
        }

        public void CloseJournalForTests()
        {
            CloseJournal();
        }

        public void TravelForTests(string locationId)
        {
            TravelTo(locationId);
        }

        public void InspectForTests(string hotspotId)
        {
            InspectHotspot(hotspotId);
        }

        public void TalkForTests(string characterId)
        {
            TalkTo(characterId);
        }

        public void ChooseForTests(int index)
        {
            SelectChoice(index);
        }

        public void AdvanceForTests()
        {
            AdvanceDialogue();
        }

        public bool HasChoicesForTests => choices != null;

        public bool HasDialogueForTests => lines != null;

        public string CurrentSpeakerForTests =>
            lines != null && lineIndex >= 0 && lineIndex < lines.Length ? lines[lineIndex].Speaker : null;

        public int VisibleTopicCountForTests(string characterId)
        {
            CharacterTopic[] topics = GameContent.GetTopics(characterId);
            int count = 0;

            for (int i = 0; i < topics.Length; i++)
            {
                if (GameContent.IsTopicAvailable(state, characterId, topics[i]))
                {
                    count++;
                }
            }

            return count;
        }

        public bool IsTopicAvailableForTests(string characterId, string topicId)
        {
            CharacterTopic[] topics = GameContent.GetTopics(characterId);

            for (int i = 0; i < topics.Length; i++)
            {
                if (topics[i].Id == topicId)
                {
                    return GameContent.IsTopicAvailable(state, characterId, topics[i]);
                }
            }

            return false;
        }

        public void OpenAccusationForTests()
        {
            OpenAccusation();
        }

        public void AccuseForTests(string suspectId)
        {
            screen.SelectSuspect(suspectId);
            ConfirmVerdict();
        }

        public void Initialize(AppUI appUi)
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
            ui = appUi;
            screen = ui.Game;
            audioLibrary = Resources.Load<GameAudioLibrary>("GameAudioLibrary");

            if (screen == null)
            {
                Debug.LogError("[Game] GameScreen is missing.");
                return;
            }

            screen.JournalRequested += OpenJournal;
            screen.PauseRequested += OnPauseRequested;
            screen.LocationRequested += TravelTo;
            screen.HotspotRequested += InspectHotspot;
            screen.CharacterRequested += TalkTo;
            screen.AdvanceRequested += AdvanceDialogue;
            screen.ChoiceSelected += SelectChoice;
            screen.JournalClosed += CloseJournal;
            screen.AccuseRequested += OpenAccusation;
            screen.VerdictConfirmed += ConfirmVerdict;
            screen.AccusationClosed += OnAccusationClosed;
            screen.EndingClosed += OnEndingClosed;
        }

        public void Begin()
        {
            if (screen == null)
            {
                return;
            }

            state.Reset();
            state.JournalUnlocked = true;
            running = true;
            endingSequence = false;
            endingRevealPlayed = false;
            currentCharacter = null;
            if (screen != null) screen.SetInterrogationMode(false);
            lines = null;
            choices = null;
            onDialogueComplete = null;

            screen.ResetView();
            ui.ShowGame();
            visitedLocations.Clear();
            tutorialCompleted = false;
            PlayMusic("MUS_01");
            PlayAmbience("AMB_01");
            PlaySfx("SFX_01");
            screen.ShowCaseIntro("ДЕЛО №17", GameContent.CaseIntroTitle, GameContent.CaseIntroBody, StartIntro);
        }

        public void End()
        {
            running = false;
            endingSequence = false;
            endingRevealPlayed = false;
            lines = null;
            choices = null;
            onDialogueComplete = null;
            currentCharacter = null;
            if (screen != null) screen.SetInterrogationMode(false);

            if (screen != null)
            {
                screen.HideDialogue();
                screen.HideJournal();
                screen.HideAccusation();
                screen.CloseModalsForTests();
            }

            AudioService.Instance?.StopAll();
        }

        private string AmbienceFor(string locationId)
        {
            switch (locationId)
            {
                case "hallway": return "AMB_02";
                case "office": return "AMB_03";
                case "living": return "AMB_04";
                case "kitchen": return "AMB_05";
                case "library": return "AMB_02";
                case "garden": return "AMB_01";
                case "storage": return "AMB_06";
                case "set": return "AMB_07";
                default: return "AMB_01";
            }
        }

        private void PlayMusic(string id)
        {
            if (audioLibrary != null) AudioService.Instance?.PlayMusic(audioLibrary.GetMusic(id));
        }

        private void PlayAmbience(string id)
        {
            if (audioLibrary != null) AudioService.Instance?.PlayAmbience(audioLibrary.GetAmbience(id));
        }

        private void PlaySfx(string id)
        {
            if (!string.IsNullOrEmpty(id) && audioLibrary != null)
            {
                AudioService.Instance?.PlaySfx(audioLibrary.GetSfx(id));
            }
        }

        private void PlayVoice(string id)
        {
            if (audioLibrary != null) AudioService.Instance?.PlayVoice(audioLibrary.GetVoice(id));
        }

        private void OnPauseRequested()
        {
            if (!state.GameEnded)
            {
                AppRoot.Instance?.TogglePause();
            }
        }

        private void StartIntro()
        {
            SetLocation("yard");
            PlayLines(GameContent.IntroLines, () =>
            {
                SetLocation("hallway");
                PlaySfx("SFX_03");
                state.IntroCompleted = true;
                SetLocation("living");
                PlaySfx("SFX_04");
                PlayLines(GameContent.LivingSceneLines, () =>
                {
                    screen.ShowTutorial(() =>
                    {
                        tutorialCompleted = true;
                        MaybeShowLocationThought("living");
                    });
                });
            });
        }

        private void DiscoverBody()
        {
            if (state.BodyFound)
            {
                return;
            }

            state.BodyFound = true;
            state.JournalUnlocked = true;
            state.AddClue("CL_02");
            SetLocation("storage");
            PlayMusic("MUS_03");
            PlaySfx("SFX_34");
            PlaySfx("SFX_07");

            PlayLines(GameContent.DiscoveryLines, () =>
            {
                screen.ShowClueReveal(GameContent.GetClue("CL_02"), () =>
                {
                    SetLocation("storage");
                    screen.SetJournalEnabled(true);
                    PlayMusic("MUS_02");
                    screen.ShowNotification("ДЕЛО ЗАФИКСИРОВАНО",
                        "Тело и место преступления добавлены в журнал. Дальше — улики, показания и противоречия.",
                        "journal");
                });
            });
        }

        private void TravelTo(string locationId)
        {
            if (!running || state.GameEnded || lines != null || choices != null)
            {
                return;
            }

            LocationDefinition location = GameContent.GetLocation(locationId);
            if (location == null)
            {
                return;
            }

            state.CurrentLocationId = locationId;
            screen.SetLocation(location, state);
            PlayAmbience(AmbienceFor(locationId));
            PlayMusic("MUS_02");
            PlaySfx(locationId == "library" || locationId == "garden" ? "SFX_33" : "SFX_04");
            MaybeShowLocationThought(locationId);
        }

        private void SetLocation(string locationId)
        {
            LocationDefinition location = GameContent.GetLocation(locationId);
            if (location != null)
            {
                screen.SetLocation(location, state);
                PlayAmbience(AmbienceFor(locationId));
            }
        }

        private void InspectHotspot(string hotspotId)
        {
            if (!running || state.GameEnded || lines != null || choices != null)
            {
                return;
            }

            LocationDefinition location = GameContent.GetLocation(state.CurrentLocationId);
            if (location == null)
            {
                return;
            }

            HotspotDefinition hotspot = FindHotspot(location, hotspotId);
            if (hotspot == null)
            {
                return;
            }

            if (hotspot.RequiresBodyFound && !state.BodyFound)
            {
                return;
            }

            if (!string.IsNullOrEmpty(hotspot.RequiresClueId) && !state.HasClue(hotspot.RequiresClueId))
            {
                return;
            }

            state.MarkInspected(state.CurrentLocationId, hotspot.Id);

            if (hotspot.RevealsBody)
            {
                PlaySfx(hotspot.SfxId);
                DiscoverBody();
                return;
            }

            if (!string.IsNullOrEmpty(hotspot.TargetLocationId))
            {
                TravelTo(hotspot.TargetLocationId);
                return;
            }

            bool addedClue = false;
            HashSet<string> contradictionsBefore = CollectAvailableContradictions();
            HashSet<string> topicsBefore = CollectAvailableTopics();
            if (!string.IsNullOrEmpty(hotspot.ClueId) && !state.HasClue(hotspot.ClueId))
            {
                state.AddClue(hotspot.ClueId);
                addedClue = true;
                PlaySfx("SFX_17");
            }

            PlaySfx(hotspot.SfxId);

            DialogueLine[] hotspotLines = BuildHotspotLines(hotspot);
            PlayLines(hotspotLines, () =>
            {
                if (addedClue)
                {
                    screen.ShowClueReveal(GameContent.GetClue(hotspot.ClueId), () =>
                    {
                        screen.SetLocation(location, state);
                        NotifyNewContradictions(contradictionsBefore);
                        NotifyNewTopicsFromClue(topicsBefore);
                    });
                }
                else
                {
                    screen.SetLocation(location, state);
                }
            });
        }

        private void TalkTo(string characterId)
        {
            if (!running || state.GameEnded || lines != null || choices != null)
            {
                return;
            }

            currentCharacter = GameContent.GetCharacter(characterId);
            PlayMusic("MUS_04");
            if (currentCharacter == null)
            {
                return;
            }

            state.MarkTalkedTo(characterId);
            screen.SetInterrogationMode(true);

            int stage = state.InvestigationStage;
            string[] initialLines = currentCharacter.InitialLines;
            string line = initialLines != null && initialLines.Length > 0
                ? initialLines[Mathf.Min(stage, initialLines.Length - 1)]
                : string.Empty;

            var intro = new[]
            {
                new DialogueLine(currentCharacter.Name, line, currentCharacter.Id, ExpressionForInitial(currentCharacter.Id, stage))
            };

            PlayLines(intro, ShowTopicMenu);
        }

        private void ShowTopicMenu()
        {
            if (currentCharacter == null)
            {
                return;
            }

            var options = new List<DialogueChoice>();
            CharacterTopic[] topics = GameContent.GetTopics(currentCharacter.Id);

            for (int i = 0; i < topics.Length; i++)
            {
                CharacterTopic topic = topics[i];
                if (!GameContent.IsTopicAvailable(state, currentCharacter.Id, topic))
                {
                    continue;
                }

                bool asked = state.HasTopic(currentCharacter.Id, topic.Id);
                options.Add(new DialogueChoice(
                    topic.Label,
                    () => PlayTopic(topic),
                    asked));
            }

            if (HasAnyClue())
            {
                options.Add(new DialogueChoice("Предъявить улику", ShowEvidenceChoices));
            }

            options.Add(new DialogueChoice("Закончить разговор", EndConversation));
            ShowChoices("Вы", "О чём спросить?", options);
        }

        private void PlayTopic(CharacterTopic topic)
        {
            string expression = ExpressionForTopic(currentCharacter.Id, topic.Id);
            var topicLines = new List<DialogueLine>();

            for (int i = 0; i < topic.Lines.Length; i++)
            {
                topicLines.Add(new DialogueLine(topic.Speaker, topic.Lines[i], currentCharacter.Id, expression));
            }

            int stage = state.InvestigationStage;
            string coda = stage >= 2 ? topic.CodaStage2 : stage == 1 ? topic.CodaStage1 : null;
            if (!string.IsNullOrEmpty(coda))
            {
                topicLines.Add(new DialogueLine(topic.Speaker, coda, currentCharacter.Id, expression));
            }

            PlayLines(topicLines.ToArray(), () =>
            {
                bool alreadyAsked = state.HasTopic(currentCharacter.Id, topic.Id);
                int stageBefore = state.InvestigationStage;
                HashSet<string> contradictionsBefore = CollectAvailableContradictions();
                HashSet<string> availableBefore = CollectAvailableTopics();
                state.MarkTopic(currentCharacter.Id, topic.Id);

                if (GameContent.AreMainTopicsAsked(state, currentCharacter.Id))
                {
                    state.SetInterviewed(currentCharacter.Id, true);
                }

                HashSet<string> availableAfter = CollectAvailableTopics();
                HashSet<string> contradictionsAfter = CollectAvailableContradictions();

                if (!alreadyAsked)
                {
                    if (!string.IsNullOrEmpty(topic.Summary))
                    {
                        screen.ShowNotification("ПОКАЗАНИЕ ЗАПИСАНО",
                            currentCharacter.Name + ": " + topic.Summary,
                            "journal");
                        PlaySfx("SFX_16");
                    }
                }

                if (HasNewlyAvailableTopic(availableBefore, availableAfter))
                {
                    PlaySfx("SFX_16");
                }

                if (stageBefore == 1 && state.InvestigationStage >= 2)
                {
                    screen.ShowNotification("РАССЛЕДОВАНИЕ ПРОДВИНУЛОСЬ",
                        "Свидетели больше не будут повторять одно и то же. Вернитесь к тем, кого уже допросили, и задайте новые вопросы.",
                        "journal");
                }

                NotifyNewContradictions(contradictionsBefore, contradictionsAfter);

                List<NewTopicHint> newTopics = CollectNewTopicHints(availableBefore, availableAfter);
                if (newTopics.Count > 0)
                {
                    screen.ShowNotification("НОВЫЙ ВОПРОС", BuildNewTopicText(newTopics), "people");
                }

                LocationDefinition location = GameContent.GetLocation(state.CurrentLocationId);
                if (location != null)
                {
                    screen.SetLocation(location, state);
                }

                ShowTopicMenu();
            });
        }

        private void ShowEvidenceChoices()
        {
            var clues = new List<ClueDefinition>();
            for (int i = 0; i < GameContent.Clues.Length; i++)
            {
                ClueDefinition clue = GameContent.Clues[i];
                if (state.HasClue(clue.Id))
                {
                    clues.Add(clue);
                }
            }

            if (clues.Count == 0)
            {
                ShowTopicMenu();
                return;
            }

            screen.ShowEvidenceBoard(clues, PresentEvidence, ShowTopicMenu);
        }

        private void PresentEvidence(ClueDefinition clue)
        {
            HashSet<string> contradictionsBefore = CollectAvailableContradictions();

            EvidenceResponse response = GameContent.GetEvidenceResponse(
                currentCharacter.Id,
                clue.Id,
                state.InvestigationStage);

            string expression = ExpressionForEvidence(currentCharacter.Id, state.InvestigationStage);
            string reaction = response != null && response.Lines.Length > 0
                ? response.Lines[0]
                : GenericEvidenceLine(currentCharacter.Id);

            state.MarkCluePresented(currentCharacter.Id, clue.Id, reaction);

            if (response == null)
            {
                var generic = new[]
                {
                    new DialogueLine(currentCharacter.Name, reaction, currentCharacter.Id, expression)
                };
                PlayLines(generic, () =>
                {
                    NotifyNewContradictions(contradictionsBefore, CollectAvailableContradictions());
                    ShowTopicMenu();
                });
                return;
            }

            var responseLines = new DialogueLine[response.Lines.Length];
            for (int i = 0; i < response.Lines.Length; i++)
            {
                responseLines[i] = new DialogueLine(response.Speaker, response.Lines[i], currentCharacter.Id, expression);
            }

            PlayLines(responseLines, () =>
            {
                UnlockTopicFromEvidence(response);
                NotifyNewContradictions(contradictionsBefore, CollectAvailableContradictions());
                ShowTopicMenu();
            });
        }

        private void UnlockTopicFromEvidence(EvidenceResponse response)
        {
            if (response == null || string.IsNullOrEmpty(response.UnlocksTopicId) || currentCharacter == null)
            {
                return;
            }

            string topicId = response.UnlocksTopicId;
            if (state.HasTopic(currentCharacter.Id, topicId) ||
                state.HasUnlockedTopic(currentCharacter.Id, topicId))
            {
                return;
            }

            CharacterTopic topic = GameContent.GetTopic(currentCharacter.Id, topicId);
            if (topic == null)
            {
                return;
            }

            if (GameContent.IsTopicAvailable(state, currentCharacter.Id, topic))
            {
                return;
            }

            state.UnlockTopic(currentCharacter.Id, topicId);
            PlaySfx("SFX_16");
            screen.ShowNotification("НОВЫЙ ВОПРОС",
                "После предъявления улики открылся новый вопрос: «" + topic.Label + "». Он доступен в этом разговоре.",
                "people");
        }

        private static string GenericEvidenceLine(string characterId)
        {
            switch (characterId)
            {
                case "gleb": return "Я не знаю, что вы хотите услышать.";
                case "elena": return "И что это доказывает?";
                case "pavel": return "Я не понимаю, зачем вы мне это показываете.";
                case "nina": return "Я не знаю.";
                default: return "Это ничего не доказывает.";
            }
        }

        private void EndConversation()
        {
            lines = null;
            choices = null;
            onDialogueComplete = null;
            screen.SetInterrogationMode(false);
            screen.HideDialogue();

            LocationDefinition location = GameContent.GetLocation(state.CurrentLocationId);
            if (location != null)
            {
                screen.SetLocation(location, state);
            }

            currentCharacter = null;
            PlayMusic("MUS_02");
        }

        private void OpenJournal()
        {
            if (!running || state.GameEnded)
            {
                return;
            }

            bool inInterrogation = currentCharacter != null && (lines != null || choices != null);
            if (!inInterrogation && (lines != null || choices != null))
            {
                return;
            }

            PlaySfx("SFX_16");
            screen.ShowJournal(state);
        }

        private void CloseJournal()
        {
            screen.HideJournal();
        }

        private void OpenAccusation()
        {
            if (!GameScreen.CanAccuse(state))
            {
                return;
            }

            PlayMusic("MUS_05");
            screen.ShowAccusation(state);
        }

        private void OnAccusationClosed()
        {
            screen.HideAccusation();
            screen.ShowJournal(state);
        }

        private void ConfirmVerdict()
        {
            string accusedId = screen.SelectedSuspect;
            if (string.IsNullOrEmpty(accusedId))
            {
                screen.ShowAccusationError("Выберите подозреваемого.");
                return;
            }

            state.AccusedSuspectId = accusedId;
            state.GameEnded = true;
            running = false;
            screen.SetInterrogationMode(false);
            PlaySfx("SFX_18");

            CharacterDefinition accused = GameContent.GetCharacter(accusedId);
            bool correct = accusedId == "elena";

            screen.HideAccusation();
            screen.HideJournal();
            screen.SetJournalEnabled(false);

            LocationDefinition backdrop = GameContent.GetLocation("office");
            if (backdrop != null)
            {
                screen.SetLocation(backdrop, state);
            }

            screen.EnterEndingPresentation();
            PlayMusic(correct ? "MUS_05" : "MUS_06");

            endingSequence = true;
            endingRevealPlayed = false;

            DialogueLine[] endingLines = correct
                ? GameContent.EndingCorrectLines
                : GameContent.BuildWrongEnding(accused);

            PlayLines(endingLines, () =>
            {
                endingSequence = false;

                if (!correct)
                {
                    PlayMusic("MUS_06");
                    PlaySfx("SFX_23");
                }

                screen.ShowEndingCard(correct, accused);
            });
        }

        private void OnEndingClosed()
        {
            AppRoot.Instance?.RequestMainMenu();
        }

        private void ShowLine(DialogueLine line)
        {
            if (endingSequence && !endingRevealPlayed && line.Speaker == "Марк")
            {
                endingRevealPlayed = true;

                LocationDefinition setLocation = GameContent.GetLocation("set");
                if (setLocation != null)
                {
                    screen.SetLocation(setLocation, state);
                }

                PlayEndingRevealAudio();
            }

            screen.ShowDialogueLine(line);
        }

        private void PlayEndingRevealAudio()
        {
            AudioService.Instance?.StopMusic();
            AudioService.Instance?.StopAmbience();
            PlaySfx("SFX_25");
            PlaySfx("SFX_22");
            PlaySfx("SFX_21");
            PlayAmbience("AMB_08");
            PlayMusic("MUS_06");
            StartCoroutine(PlayEndingRevealTail());
        }

        private IEnumerator PlayEndingRevealTail()
        {
            yield return new WaitForSecondsRealtime(2.2f);
            PlaySfx("SFX_35");
            PlaySfx("SFX_23");
            PlayAmbience("AMB_09");
        }

        private void PlayLines(DialogueLine[] dialogueLines, Action onComplete)
        {
            if (dialogueLines == null || dialogueLines.Length == 0)
            {
                onComplete?.Invoke();
                return;
            }

            lines = dialogueLines;
            lineIndex = 0;
            choices = null;
            onDialogueComplete = onComplete;
            ShowLine(lines[0]);
        }

        private void AdvanceDialogue()
        {
            if (lines == null)
            {
                return;
            }

            lineIndex++;
            if (lineIndex < lines.Length)
            {
                ShowLine(lines[lineIndex]);
                return;
            }

            Action complete = onDialogueComplete;
            lines = null;
            onDialogueComplete = null;
            screen.HideDialogue();
            complete?.Invoke();
        }

        private void ShowChoices(string speaker, string prompt, List<DialogueChoice> options)
        {
            choices = options.ToArray();
            screen.ShowChoices(speaker, prompt, options);
        }

        private void SelectChoice(int index)
        {
            if (choices == null || index < 0 || index >= choices.Length)
            {
                return;
            }

            DialogueChoice choice = choices[index];
            choices = null;
            choice.Action?.Invoke();
        }

        private bool HasAnyClue()
        {
            foreach (string clueId in state.FoundClues)
            {
                if (!string.IsNullOrEmpty(clueId))
                {
                    return true;
                }
            }

            return false;
        }

        private static HotspotDefinition FindHotspot(LocationDefinition location, string hotspotId)
        {
            for (int i = 0; i < location.Hotspots.Length; i++)
            {
                if (location.Hotspots[i].Id == hotspotId)
                {
                    return location.Hotspots[i];
                }
            }

            return null;
        }

        private static DialogueLine[] BuildHotspotLines(HotspotDefinition hotspot)
        {
            string[] source = hotspot.Lines;
            var result = new DialogueLine[source.Length];

            for (int i = 0; i < source.Length; i++)
            {
                result[i] = new DialogueLine(hotspot.Speaker, source[i]);
            }

            return result;
        }

        private void OnDestroy()
        {
            if (screen != null)
            {
                screen.JournalRequested -= OpenJournal;
                screen.PauseRequested -= OnPauseRequested;
                screen.LocationRequested -= TravelTo;
                screen.HotspotRequested -= InspectHotspot;
                screen.CharacterRequested -= TalkTo;
                screen.AdvanceRequested -= AdvanceDialogue;
                screen.ChoiceSelected -= SelectChoice;
                screen.JournalClosed -= CloseJournal;
                screen.AccuseRequested -= OpenAccusation;
                screen.VerdictConfirmed -= ConfirmVerdict;
                screen.AccusationClosed -= OnAccusationClosed;
                screen.EndingClosed -= OnEndingClosed;
            }

            if (Instance == this)
            {
                Instance = null;
            }
        }
        private HashSet<string> CollectAvailableTopics()
        {
            var available = new HashSet<string>();

            for (int c = 0; c < GameContent.Characters.Length; c++)
            {
                string characterId = GameContent.Characters[c].Id;
                CharacterTopic[] topics = GameContent.GetTopics(characterId);

                for (int t = 0; t < topics.Length; t++)
                {
                    if (GameContent.IsTopicAvailable(state, characterId, topics[t]))
                    {
                        available.Add(characterId + ":" + topics[t].Id);
                    }
                }
            }

            return available;
        }

        private static bool HasNewlyAvailableTopic(HashSet<string> before, HashSet<string> after)
        {
            foreach (string key in after)
            {
                if (!before.Contains(key))
                {
                    return true;
                }
            }

            return false;
        }

        private List<NewTopicHint> CollectNewTopicHints(HashSet<string> before, HashSet<string> after)
        {
            var hints = new List<NewTopicHint>();

            for (int c = 0; c < GameContent.Characters.Length; c++)
            {
                CharacterDefinition character = GameContent.Characters[c];
                CharacterTopic[] topics = GameContent.GetTopics(character.Id);

                for (int t = 0; t < topics.Length; t++)
                {
                    string key = character.Id + ":" + topics[t].Id;
                    if (after.Contains(key) && !before.Contains(key))
                    {
                        hints.Add(new NewTopicHint
                        {
                            CharacterId = character.Id,
                            CharacterName = character.Name,
                            Label = topics[t].Label,
                            Hint = topics[t].UnlockHint
                        });
                    }
                }
            }

            return hints;
        }

        private string BuildNewTopicText(List<NewTopicHint> hints)
        {
            if (hints.Count == 1)
            {
                NewTopicHint hint = hints[0];
                string explanation = string.IsNullOrEmpty(hint.Hint) ? string.Empty : " " + hint.Hint;

                if (currentCharacter != null && hint.CharacterId == currentCharacter.Id)
                {
                    return "В этом разговоре открылся новый вопрос: «" + hint.Label + "»." + explanation;
                }

                if (state.HasTalkedTo(hint.CharacterId))
                {
                    return "Вернитесь к разговору. " + hint.CharacterName + ": новый вопрос «" + hint.Label + "»." + explanation;
                }

                return "Новый вариант диалога. " + hint.CharacterName + ": «" + hint.Label + "»." + explanation;
            }

            var builder = new System.Text.StringBuilder("Новые вопросы. ");
            bool anyTalked = false;

            for (int i = 0; i < hints.Count; i++)
            {
                NewTopicHint hint = hints[i];
                if (i > 0)
                {
                    builder.Append("; ");
                }

                builder.Append(hint.CharacterName);
                builder.Append(": «");
                builder.Append(hint.Label);
                builder.Append("»");

                if (state.HasTalkedTo(hint.CharacterId))
                {
                    anyTalked = true;
                }
            }

            builder.Append(anyTalked ? ". Вернитесь к разговору." : ". Появятся новые варианты диалога.");
            return builder.ToString();
        }

        private HashSet<string> CollectAvailableContradictions()
        {
            var available = new HashSet<string>();

            for (int i = 0; i < GameContent.Contradictions.Length; i++)
            {
                ContradictionDefinition contradiction = GameContent.Contradictions[i];
                if (GameContent.IsContradictionAvailable(state, contradiction))
                {
                    available.Add(contradiction.Id);
                }
            }

            return available;
        }

        private void NotifyNewContradictions(HashSet<string> before)
        {
            NotifyNewContradictions(before, CollectAvailableContradictions());
        }

        private void NotifyNewTopicsFromClue(HashSet<string> before)
        {
            List<NewTopicHint> newTopics = CollectNewTopicHints(before, CollectAvailableTopics());
            if (newTopics.Count == 0)
            {
                return;
            }

            PlaySfx("SFX_16");
            screen.ShowNotification("НОВЫЙ ВОПРОС", BuildNewTopicText(newTopics), "people");
        }

        private void NotifyNewContradictions(HashSet<string> before, HashSet<string> after)
        {
            if (after == null || after.Count == 0)
            {
                return;
            }

            for (int i = 0; i < GameContent.Contradictions.Length; i++)
            {
                ContradictionDefinition contradiction = GameContent.Contradictions[i];
                if (!after.Contains(contradiction.Id))
                {
                    continue;
                }

                if (before != null && before.Contains(contradiction.Id))
                {
                    continue;
                }

                PlaySfx("SFX_17");
                screen.ShowNotification("ПРОТИВОРЕЧИЕ В ПОКАЗАНИЯХ",
                    contradiction.Fact + " Откройте журнал → «Противоречия».",
                    "verdict");
            }
        }

        private static string ExpressionForInitial(string characterId, int stage)
        {
            if (stage <= 0)
            {
                return "neutral";
            }

            switch (characterId)
            {
                case "gleb": return stage >= 2 ? "broken" : "scared";
                case "elena": return "cold";
                case "pavel": return stage >= 2 ? "desperate" : "panic";
                case "nina": return "tearful";
                default: return "neutral";
            }
        }

        private static string ExpressionForTopic(string characterId, string topicId)
        {
            switch (characterId)
            {
                case "gleb":
                    if (topicId == "last") return "broken";
                    if (topicId == "library" || topicId == "storage") return "scared";
                    if (topicId == "relationship" || topicId == "inheritance") return "angry";
                    return "neutral";
                case "elena":
                    if (topicId == "phone") return "angry";
                    if (topicId == "alibi") return "neutral";
                    return "cold";
                case "pavel":
                    if (topicId == "debt" || topicId == "elena") return "desperate";
                    if (topicId == "alibi" || topicId == "tea") return "panic";
                    return "neutral";
                case "nina":
                    if (topicId == "keys" || topicId == "note") return "scared";
                    if (topicId == "relationship" || topicId == "last") return "tearful";
                    if (topicId == "alibi") return "cold";
                    return "neutral";
                default:
                    return "neutral";
            }
        }

        private static string ExpressionForEvidence(string characterId, int stage)
        {
            if (stage >= 2)
            {
                switch (characterId)
                {
                    case "gleb": return "scared";
                    case "elena": return "cold";
                    case "pavel": return "desperate";
                    case "nina": return "tearful";
                }
            }
            else if (stage == 1 && characterId == "pavel")
            {
                return "panic";
            }

            return "neutral";
        }

        private void MaybeShowLocationThought(string locationId)
        {
            if (string.IsNullOrEmpty(locationId) || revisited(locationId))
            {
                return;
            }

            string thought = GameContent.ThoughtForLocation(locationId);
            if (!string.IsNullOrEmpty(thought))
            {
                screen.ShowThought(thought);
            }
        }

        private bool revisited(string locationId)
        {
            return !visitedLocations.Add(locationId);
        }


    }
}
