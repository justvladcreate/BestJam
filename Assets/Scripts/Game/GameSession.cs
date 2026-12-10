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
        private readonly GameState state = new GameState();
        private readonly HashSet<string> visitedLocations = new HashSet<string>();
        private bool tutorialCompleted;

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

        public int VisibleTopicCountForTests(string characterId)
        {
            CharacterTopic[] topics = GameContent.GetTopics(characterId);
            int count = 0;

            for (int i = 0; i < topics.Length; i++)
            {
                if (GameContent.IsTopicAvailable(state, topics[i]))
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
                    return GameContent.IsTopicAvailable(state, topics[i]);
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
            screen.ContradictionToggled += ToggleContradiction;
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
            currentCharacter = null;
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
            lines = null;
            choices = null;
            onDialogueComplete = null;
            currentCharacter = null;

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

        private IEnumerator PlayEndingAudio(bool correct)
        {
            AudioService.Instance?.StopMusic();
            AudioService.Instance?.StopAmbience();

            if (correct)
            {
                PlayVoice("VO_02");
                yield return new WaitForSecondsRealtime(1.3f);
                PlayVoice("VO_03");
                PlaySfx("SFX_25");
                PlaySfx("SFX_22");
                PlaySfx("SFX_21");
                PlayAmbience("AMB_08");
                PlayMusic("MUS_06");
                yield return new WaitForSecondsRealtime(3.5f);
                PlaySfx("SFX_35");
                PlaySfx("SFX_23");
                PlayAmbience("AMB_09");
            }
            else
            {
                PlayMusic("MUS_06");
                yield return new WaitForSecondsRealtime(1.2f);
                PlaySfx("SFX_23");
            }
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
                    screen.ShowNotification("ЖУРНАЛ ДЕЛА ОТКРЫТ",
                        "Улики, показания и противоречия теперь собраны в журнале. Кнопка «ЖУРНАЛ» — вверху справа.",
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

            int stage = state.InvestigationStage;
            string[] initialLines = currentCharacter.InitialLines;
            string line = initialLines != null && initialLines.Length > 0
                ? initialLines[Mathf.Min(stage, initialLines.Length - 1)]
                : string.Empty;

            var intro = new[]
            {
                new DialogueLine(currentCharacter.Name, line, currentCharacter.Id, "neutral")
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
                if (!GameContent.IsTopicAvailable(state, topic))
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
            string expression = currentCharacter.Id == "nina" && topic.Id == "keys" ? "confused" : "neutral";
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

                List<string> newTopics = CollectNewTopicHints(availableBefore, availableAfter);
                if (newTopics.Count > 0)
                {
                    string topicText = newTopics.Count == 1
                        ? newTopics[0] + ". Вернитесь к разговору и задайте этот вопрос."
                        : string.Join("; ", newTopics.ToArray()) + ". Эти вопросы теперь доступны в разговорах.";
                    screen.ShowNotification("НОВЫЙ ВОПРОС", topicText, "people");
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
            EvidenceResponse response = GameContent.GetEvidenceResponse(
                currentCharacter.Id,
                clue.Id,
                state.InvestigationStage);

            if (response != null)
            {
                var responseLines = new DialogueLine[response.Lines.Length];
                for (int i = 0; i < response.Lines.Length; i++)
                {
                    responseLines[i] = new DialogueLine(response.Speaker, response.Lines[i], currentCharacter.Id, "neutral");
                }
                PlayLines(responseLines, ShowTopicMenu);
                return;
            }

            var generic = new[]
            {
                new DialogueLine(currentCharacter.Name, "Это ничего не доказывает.", currentCharacter.Id, "neutral")
            };
            PlayLines(generic, ShowTopicMenu);
        }

        private void EndConversation()
        {
            lines = null;
            choices = null;
            onDialogueComplete = null;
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
            if (!running || state.GameEnded || lines != null || choices != null)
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

        private void ToggleContradiction(string contradictionId)
        {
            state.ToggleContradiction(contradictionId);
            screen.ShowJournal(state);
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
            PlaySfx("SFX_18");

            CharacterDefinition accused = GameContent.GetCharacter(accusedId);
            bool correct = accusedId == "elena";
            screen.ShowEnding(correct, accused);
            StartCoroutine(PlayEndingAudio(correct));
        }

        private void OnEndingClosed()
        {
            AppRoot.Instance?.RequestMainMenu();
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
            screen.ShowDialogueLine(lines[0]);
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
                screen.ShowDialogueLine(lines[lineIndex]);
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
                screen.ContradictionToggled -= ToggleContradiction;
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
                    if (GameContent.IsTopicAvailable(state, topics[t]))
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

        private List<string> CollectNewTopicHints(HashSet<string> before, HashSet<string> after)
        {
            var hints = new List<string>();

            for (int c = 0; c < GameContent.Characters.Length; c++)
            {
                CharacterDefinition character = GameContent.Characters[c];
                CharacterTopic[] topics = GameContent.GetTopics(character.Id);

                for (int t = 0; t < topics.Length; t++)
                {
                    string key = character.Id + ":" + topics[t].Id;
                    if (after.Contains(key) && !before.Contains(key))
                    {
                        hints.Add(character.Name + ": «" + topics[t].Label + "»");
                    }
                }
            }

            return hints;
        }

        private HashSet<string> CollectAvailableContradictions()
        {
            var available = new HashSet<string>();

            for (int i = 0; i < GameContent.Contradictions.Length; i++)
            {
                ContradictionDefinition contradiction = GameContent.Contradictions[i];
                if (IsContradictionAvailable(contradiction))
                {
                    available.Add(contradiction.Id);
                }
            }

            return available;
        }

        private bool IsContradictionAvailable(ContradictionDefinition contradiction)
        {
            if (state.HasContradiction(contradiction.Id)) return false;
            if (!state.HasClue(contradiction.RequiresClueId)) return false;
            if (!string.IsNullOrEmpty(contradiction.RequiresSecondClueId) &&
                !state.HasClue(contradiction.RequiresSecondClueId)) return false;
            if (!string.IsNullOrEmpty(contradiction.RequiresCharacterId) &&
                !state.IsInterviewed(contradiction.RequiresCharacterId)) return false;
            if (!string.IsNullOrEmpty(contradiction.RequiresTopicId) &&
                !state.HasTopic(contradiction.RequiresCharacterId, contradiction.RequiresTopicId)) return false;
            return true;
        }

        private void NotifyNewContradictions(HashSet<string> before)
        {
            NotifyNewContradictions(before, CollectAvailableContradictions());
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

                screen.ShowNotification("ПРОТИВОРЕЧИЕ В ПОКАЗАНИЯХ",
                    contradiction.Fact + " Откройте журнал → «Противоречия».",
                    "verdict");
            }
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
