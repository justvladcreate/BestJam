using System;
using System.Collections.Generic;
using BestJam.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace BestJam.Game
{
    public sealed class GameScreen : UIScreen
    {
        public event Action JournalRequested;
        public event Action PauseRequested;
        public event Action<string> LocationRequested;
        public event Action<string> HotspotRequested;
        public event Action<string> CharacterRequested;
        public event Action AdvanceRequested;
        public event Action<int> ChoiceSelected;
        public event Action JournalClosed;
        public event Action<string> ContradictionToggled;
        public event Action AccuseRequested;
        public event Action VerdictConfirmed;
        public event Action AccusationClosed;
        public event Action EndingClosed;

        public string SelectedSuspect { get; private set; }

        private readonly GameAssets assets;
        private readonly Image backgroundImage;
        private readonly VisualElement backgroundPlaceholder;
        private readonly Label backgroundIdLabel;
        private readonly Label backgroundTitleLabel;
        private readonly VisualElement locationTabs;
        private readonly ScrollView hotspotList;
        private readonly VisualElement characterList;
        private readonly VisualElement hotspotPanel;
        private readonly VisualElement characterPanel;
        private readonly Label locationTitle;
        private readonly Label locationSubtitle;
        private readonly Button journalButton;
        private readonly Button pauseButton;
        private readonly VisualElement dialoguePanel;
        private readonly Image dialoguePortrait;
        private readonly VisualElement dialoguePortraitFrame;
        private readonly Label dialoguePortraitPlaceholder;
        private readonly VisualElement actorStage;
        private readonly Image actorImage;
        private readonly Image actorShadow;
        private readonly Image actorShadowBack;
        private readonly Label dialogueSpeaker;
        private readonly Label dialogueText;
        private readonly Button dialogueNext;
        private readonly ScrollView dialogueChoices;
        private readonly VisualElement journalOverlay;
        private readonly VisualElement journalTabs;
        private readonly ScrollView journalContent;
        private readonly Label journalStatus;
        private readonly Button accuseButton;
        private readonly Button journalClose;
        private readonly VisualElement accusationOverlay;
        private readonly VisualElement accusationList;
        private readonly Label accusationError;
        private readonly Button accusationBack;
        private readonly Button accusationConfirm;
        private readonly VisualElement endingOverlay;
        private readonly Image endingBackground;
        private readonly Image endingPortrait;
        private readonly Label endingStop;
        private readonly Label endingTitle;
        private readonly Label endingBody;
        private readonly Label endingPostscript;
        private readonly Button endingClose;

        private readonly VisualElement screenFade;
        private readonly VisualElement gameTopbar;
        private readonly VisualElement gameHeader;
        private readonly Label thoughtLabel;
        private readonly VisualElement tutorialOverlay;
        private readonly VisualElement tutorialCard;
        private readonly VisualElement tutorialMaskTop;
        private readonly VisualElement tutorialMaskLeft;
        private readonly VisualElement tutorialMaskRight;
        private readonly VisualElement tutorialMaskBottom;
        private readonly VisualElement tutorialSpotlight;
        private readonly Label tutorialStepLabel;
        private readonly Label tutorialTitleLabel;
        private readonly VisualElement tutorialImportant;
        private readonly Label tutorialTextLabel;
        private readonly Button tutorialNextButton;
        private readonly Button tutorialSkipButton;
        private readonly VisualElement clueRevealOverlay;
        private readonly Image clueRevealImage;
        private readonly Label clueRevealTitle;
        private readonly Label clueRevealDescription;
        private readonly Label clueRevealPlace;
        private readonly Button clueRevealNext;
        private readonly VisualElement evidenceOverlay;
        private readonly Label evidenceTitle;
        private readonly Label evidenceHint;
        private readonly ScrollView evidenceList;
        private readonly Button evidenceBack;
        private readonly VisualElement notificationToast;
        private readonly VisualElement notificationIcon;
        private readonly Label notificationTitle;
        private readonly Label notificationText;

        private int notificationVersion;
        private bool notificationActive;
        private bool notificationVisible;
        private bool interrogationMode;
        private bool journalVisible;
        private bool journalHidDialogue;
        private readonly Queue<NotificationItem> notificationQueue = new Queue<NotificationItem>();

        private sealed class NotificationItem
        {
            public string Title;
            public string Text;
            public string IconId;
        }

        private Action tutorialFinished;
        private Action clueRevealFinished;
        private Action evidenceBackAction;
        private Action<ClueDefinition> evidenceSelected;
        private int tutorialStepIndex;
        private bool tutorialActive;
        private bool characterPanelWasHidden;
        private string testimonyFilter = "all";
        private readonly HashSet<string> expandedTestimonyCharacters = new HashSet<string>();
        private readonly HashSet<string> expandedTestimonyEntries = new HashSet<string>();
        private readonly HashSet<string> expandedTestimonyReactions = new HashSet<string>();

        private GameState state;
        private string currentJournalTab = "clues";
        private bool dialogueOpen;
        private readonly Dictionary<string, Button> accusationButtons = new Dictionary<string, Button>();

        public GameScreen(VisualTreeAsset template) : base(template)
        {
            assets = Resources.Load<GameAssets>("GameAssets");

            backgroundImage = Root.Q<Image>("game-background");
            backgroundPlaceholder = Root.Q<VisualElement>("background-placeholder");
            backgroundIdLabel = Root.Q<Label>("background-id");
            backgroundTitleLabel = Root.Q<Label>("background-title");
            locationTabs = Root.Q<VisualElement>("location-tabs");
            hotspotList = Root.Q<ScrollView>("hotspot-list");
            characterList = Root.Q<VisualElement>("character-list");
            hotspotPanel = Root.Q<VisualElement>("hotspot-panel");
            characterPanel = Root.Q<VisualElement>("character-panel");
            locationTitle = Root.Q<Label>("location-title");
            locationSubtitle = Root.Q<Label>("location-subtitle");
            journalButton = Root.Q<Button>("journal-button");
            pauseButton = Root.Q<Button>("game-pause-button");
            dialoguePanel = Root.Q<VisualElement>("dialogue-panel");
            dialoguePortrait = Root.Q<Image>("dialogue-portrait");
            dialoguePortraitFrame = Root.Q<VisualElement>("dialogue-portrait-frame");
            dialoguePortraitPlaceholder = Root.Q<Label>("dialogue-portrait-placeholder");
            actorStage = Root.Q<VisualElement>("actor-stage");
            actorImage = Root.Q<Image>("actor-image");
            actorShadow = Root.Q<Image>("actor-shadow");
            actorShadowBack = Root.Q<Image>("actor-shadow-back");
            dialogueSpeaker = Root.Q<Label>("dialogue-speaker");
            dialogueText = Root.Q<Label>("dialogue-text");
            dialogueNext = Root.Q<Button>("dialogue-next");
            dialogueChoices = Root.Q<ScrollView>("dialogue-choices");
            journalOverlay = Root.Q<VisualElement>("journal-overlay");
            journalTabs = Root.Q<VisualElement>("journal-tabs");
            journalContent = Root.Q<ScrollView>("journal-content");
            journalStatus = Root.Q<Label>("journal-status");
            accuseButton = Root.Q<Button>("accuse-button");
            journalClose = Root.Q<Button>("journal-close");
            accusationOverlay = Root.Q<VisualElement>("accusation-overlay");
            accusationList = Root.Q<VisualElement>("accusation-list");
            accusationError = Root.Q<Label>("accusation-error");
            accusationBack = Root.Q<Button>("accusation-back");
            accusationConfirm = Root.Q<Button>("accusation-confirm");
            endingOverlay = Root.Q<VisualElement>("ending-overlay");
            endingBackground = Root.Q<Image>("ending-background");
            endingPortrait = Root.Q<Image>("ending-portrait");
            endingStop = Root.Q<Label>("ending-stop");
            endingTitle = Root.Q<Label>("ending-title");
            endingBody = Root.Q<Label>("ending-body");
            endingPostscript = Root.Q<Label>("ending-postscript");
            endingClose = Root.Q<Button>("ending-close");

            screenFade = Root.Q<VisualElement>("screen-fade");
            gameTopbar = Root.Q<VisualElement>(className: "game-topbar");
            gameHeader = Root.Q<VisualElement>(className: "game-header");
            thoughtLabel = Root.Q<Label>("thought-label");
            tutorialOverlay = Root.Q<VisualElement>("tutorial-overlay");
            tutorialCard = Root.Q<VisualElement>("tutorial-card");
            tutorialMaskTop = Root.Q<VisualElement>("tutorial-mask-top");
            tutorialMaskLeft = Root.Q<VisualElement>("tutorial-mask-left");
            tutorialMaskRight = Root.Q<VisualElement>("tutorial-mask-right");
            tutorialMaskBottom = Root.Q<VisualElement>("tutorial-mask-bottom");
            tutorialSpotlight = Root.Q<VisualElement>("tutorial-spotlight");
            tutorialStepLabel = Root.Q<Label>("tutorial-step");
            tutorialTitleLabel = Root.Q<Label>("tutorial-title");
            tutorialImportant = Root.Q<VisualElement>("tutorial-important");
            tutorialTextLabel = Root.Q<Label>("tutorial-text");
            tutorialNextButton = Root.Q<Button>("tutorial-next");
            tutorialSkipButton = Root.Q<Button>("tutorial-skip");
            clueRevealOverlay = Root.Q<VisualElement>("clue-reveal");
            clueRevealImage = Root.Q<Image>("clue-image");
            clueRevealTitle = Root.Q<Label>("clue-title");
            clueRevealDescription = Root.Q<Label>("clue-description");
            clueRevealPlace = Root.Q<Label>("clue-place");
            clueRevealNext = Root.Q<Button>("clue-next");
            evidenceOverlay = Root.Q<VisualElement>("evidence-overlay");
            evidenceTitle = Root.Q<Label>("evidence-title");
            evidenceHint = Root.Q<Label>("evidence-hint");
            evidenceList = Root.Q<ScrollView>("evidence-list");
            evidenceBack = Root.Q<Button>("evidence-back");
            notificationToast = Root.Q<VisualElement>("notification-toast");
            notificationIcon = Root.Q<VisualElement>("notification-icon");
            notificationTitle = Root.Q<Label>("notification-title");
            notificationText = Root.Q<Label>("notification-text");

            if (backgroundImage != null)
            {
                backgroundImage.scaleMode = UnityEngine.ScaleMode.ScaleAndCrop;
            }

            if (dialoguePortrait != null)
            {
                dialoguePortrait.scaleMode = UnityEngine.ScaleMode.ScaleAndCrop;
                dialoguePortrait.tintColor = new Color(1f, 0.94f, 0.86f, 1f);
            }

            if (endingBackground != null)
            {
                endingBackground.scaleMode = UnityEngine.ScaleMode.ScaleAndCrop;
            }

            if (endingPortrait != null)
            {
                endingPortrait.scaleMode = UnityEngine.ScaleMode.ScaleAndCrop;
                endingPortrait.tintColor = new Color(1f, 0.94f, 0.86f, 1f);
            }

            if (hotspotList != null) hotspotList.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            if (dialogueChoices != null) dialogueChoices.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            StyleScrollbar(journalContent);

            var hotspotScroll = Root.Q<ScrollView>("hotspot-list");
            if (hotspotScroll != null) hotspotScroll.verticalScrollerVisibility = ScrollerVisibility.Hidden;

            var dialogueTextScroll = Root.Q<ScrollView>("dialogue-text-scroll");
            if (dialogueTextScroll != null) dialogueTextScroll.verticalScrollerVisibility = ScrollerVisibility.Hidden;

            var endingScroll = Root.Q<ScrollView>("ending-scroll");
            StyleScrollbar(endingScroll);
            StyleScrollbar(evidenceList);
            StyleScrollbar(dialogueChoices);

            if (evidenceList != null)
            {
                evidenceList.contentContainer.style.flexDirection = FlexDirection.Row;
                evidenceList.contentContainer.style.flexWrap = Wrap.Wrap;
            }

            if (journalButton != null) journalButton.clicked += () => JournalRequested?.Invoke();
            if (pauseButton != null) pauseButton.clicked += () => PauseRequested?.Invoke();
            if (dialogueNext != null) dialogueNext.clicked += () => AdvanceRequested?.Invoke();
            if (journalClose != null) journalClose.clicked += () => JournalClosed?.Invoke();
            if (accuseButton != null) accuseButton.clicked += () => AccuseRequested?.Invoke();
            if (accusationBack != null) accusationBack.clicked += () => AccusationClosed?.Invoke();
            if (accusationConfirm != null) accusationConfirm.clicked += () => VerdictConfirmed?.Invoke();
            if (endingClose != null) endingClose.clicked += () => EndingClosed?.Invoke();
            if (tutorialNextButton != null) tutorialNextButton.clicked += AdvanceTutorial;
            if (tutorialSkipButton != null) tutorialSkipButton.clicked += FinishTutorial;
            if (clueRevealNext != null) clueRevealNext.clicked += CloseClueReveal;
            if (evidenceBack != null) evidenceBack.clicked += BackFromEvidence;

            if (journalClose != null)
            {
                journalClose.text = string.Empty;
                journalClose.Add(CssIcons.Create("close"));
            }

            if (journalStatus != null && journalStatus.parent != null)
            {
                journalStatus.parent.Insert(0, CssIcons.Create("verdict"));
            }

            HideDialogue();
            HideJournal();
            HideAccusation();
            HideEnding();
            CloseModalsForTests();
            if (screenFade != null) screenFade.style.opacity = 0f;
            if (thoughtLabel != null) thoughtLabel.style.display = DisplayStyle.None;
            HideTutorial();
            HideClueReveal();
            HideEvidence();
        }

        public override VisualElement DefaultFocus => journalButton;

        public void ResetView()
        {
            HideDialogue();
            HideJournal();
            HideAccusation();
            HideEnding();
            CloseModalsForTests();
            if (screenFade != null) screenFade.style.opacity = 0f;
            if (thoughtLabel != null) thoughtLabel.style.display = DisplayStyle.None;
            HideTutorial();
            HideClueReveal();
            HideEvidence();
            dialogueOpen = false;
            interrogationMode = false;
            journalVisible = false;
            journalHidDialogue = false;
            SelectedSuspect = null;
            currentJournalTab = "clues";

            if (gameTopbar != null) gameTopbar.style.display = DisplayStyle.Flex;
            if (gameHeader != null) gameHeader.style.display = DisplayStyle.Flex;
            if (endingBody != null) endingBody.style.display = DisplayStyle.Flex;

            if (locationTabs != null) locationTabs.Clear();
            if (hotspotList != null) hotspotList.Clear();
            if (characterList != null) characterList.Clear();

            if (backgroundImage != null) backgroundImage.style.display = DisplayStyle.None;
            if (backgroundPlaceholder != null) backgroundPlaceholder.style.display = DisplayStyle.Flex;
            if (backgroundIdLabel != null) backgroundIdLabel.text = "BG_01";
            if (backgroundTitleLabel != null) backgroundTitleLabel.text = "Загородный дом";
            if (locationTitle != null) locationTitle.text = "Загородный дом";
            if (locationSubtitle != null) locationSubtitle.text = string.Empty;
            if (journalButton != null)
            {
                journalButton.style.display = DisplayStyle.None;
                journalButton.SetEnabled(false);
            }
        }

        public void SetJournalEnabled(bool enabled)
        {
            if (journalButton == null)
            {
                return;
            }

            bool show = enabled && (!dialogueOpen || interrogationMode);
            journalButton.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
            journalButton.SetEnabled(show);
        }

        public void SetInterrogationMode(bool enabled)
        {
            interrogationMode = enabled;

            if (dialogueOpen)
            {
                SetJournalEnabled(state != null && state.JournalUnlocked);
            }
        }

        public void SetLocation(LocationDefinition location, GameState gameState)
        {
            if (location == null)
            {
                return;
            }

            state = gameState;
            state.CurrentLocationId = location.Id;

            ApplyBackground(location);
            if (screenFade != null)
            {
                screenFade.style.opacity = 0.45f;
                FadeOut(screenFade, 0.28f, null);
            }

            if (locationTitle != null) locationTitle.text = location.Title;
            if (locationSubtitle != null) locationSubtitle.text = location.Subtitle;

            RebuildLocationTabs(location);
            RebuildHotspots(location);
            RebuildCharacters(location);

            SetJournalEnabled(state != null && state.JournalUnlocked);
        }

        public void ShowDialogueLine(DialogueLine line)
        {
            dialogueOpen = true;
            ShowDialoguePanel();
            if (dialoguePanel != null) dialoguePanel.style.height = 220f;
            if (actorStage != null) actorStage.style.bottom = 238f;
            SetDialogueSpeaker(line.Speaker);
            SetDialogueText(line.Text);
            ApplyPortrait(line.CharacterId, line.Expression);

            if (dialogueChoices != null)
            {
                dialogueChoices.Clear();
                dialogueChoices.style.display = DisplayStyle.None;
            }

            if (dialogueNext != null)
            {
                dialogueNext.style.display = DisplayStyle.Flex;
                dialogueNext.Focus();
            }
        }

        public void ShowChoices(string speaker, string prompt, IReadOnlyList<DialogueChoice> choices)
        {
            dialogueOpen = true;
            ShowDialoguePanel();
            if (dialoguePanel != null) dialoguePanel.style.height = 280f;
            if (actorStage != null) actorStage.style.bottom = 298f;
            SetDialogueSpeaker(speaker);
            SetDialogueText(prompt);
            ApplyPortrait("detective", "neutral");

            if (dialogueNext != null)
            {
                dialogueNext.style.display = DisplayStyle.None;
            }

            if (dialogueChoices == null)
            {
                return;
            }

            dialogueChoices.Clear();
            dialogueChoices.style.display = DisplayStyle.Flex;
            dialogueChoices.contentContainer.style.flexDirection = FlexDirection.Row;
            dialogueChoices.contentContainer.style.flexWrap = Wrap.Wrap;

            for (int i = 0; i < choices.Count; i++)
            {
                int index = i;
                DialogueChoice choice = choices[i];
                var button = new Button(() => ChoiceSelected?.Invoke(index))
                {
                    text = choice.Done ? "✓  " + choice.Label : choice.Label
                };
                button.AddToClassList("pixel-button");
                button.AddToClassList("choice-button");
                button.EnableInClassList("choice-button--done", choice.Done);
                button.style.width = Length.Percent(48);
                dialogueChoices.Add(button);

                if (i == 0)
                {
                    button.Focus();
                }
            }
        }

        public void HideDialogue()
        {
            dialogueOpen = false;

            if (dialoguePanel != null) dialoguePanel.style.display = DisplayStyle.None;
            if (dialogueChoices != null) dialogueChoices.Clear();
            if (actorStage != null) actorStage.style.display = DisplayStyle.None;
            if (thoughtLabel != null) thoughtLabel.style.display = DisplayStyle.None;

            if (hotspotPanel != null && hotspotList != null)
            {
                hotspotPanel.style.display = hotspotList.childCount > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            }

            if (characterPanel != null && characterList != null)
            {
                characterPanel.style.display = characterList.childCount > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            }

            SetJournalEnabled(state != null && state.JournalUnlocked);
        }

        public void ShowJournal(GameState gameState)
        {
            state = gameState;

            if (journalOverlay == null)
            {
                return;
            }

            journalOverlay.style.display = DisplayStyle.Flex;
            journalVisible = true;
            HideNotification();

            if (interrogationMode && dialogueOpen)
            {
                journalHidDialogue = true;
                if (dialoguePanel != null) dialoguePanel.style.display = DisplayStyle.None;
                if (actorStage != null) actorStage.style.display = DisplayStyle.None;
            }

            FadeIn(journalOverlay, 0.18f);
            RebuildJournalTabs();
            RebuildJournalContent();

            if (journalStatus != null)
            {
                bool ready = CanAccuse(state);
                int clueCount = 0;
                for (int i = 0; i < GameContent.Clues.Length; i++)
                {
                    if (state != null && state.HasClue(GameContent.Clues[i].Id))
                    {
                        clueCount++;
                    }
                }

                int contradictionCount = GameContent.CountEstablishedContradictions(state);
                int interviewed = state != null ? state.FullInterviewCount : 0;
                string stateText = ready ? "ДОСТАТОЧНО ДЛЯ ОБВИНЕНИЯ" : "ДЕЛО ПРОДОЛЖАЕТСЯ";
                journalStatus.text = stateText + "   УЛИКИ: " + clueCount +
                    " · ПРОТИВОРЕЧИЯ: " + contradictionCount +
                    " · ДОПРОШЕНО: " + interviewed + "/" + GameContent.Characters.Length;
            }

            if (accuseButton != null)
            {
                bool bodyFound = state != null && state.BodyFound;
                accuseButton.style.display = bodyFound ? DisplayStyle.Flex : DisplayStyle.None;
                accuseButton.SetEnabled(CanAccuse(state));
                accuseButton.tooltip = "Соберите достаточно информации и выберите подозреваемого.";
            }

            if (journalClose != null)
            {
                journalClose.Focus();
            }
        }

        public void HideJournal()
        {
            journalVisible = false;
            if (journalOverlay != null) journalOverlay.style.display = DisplayStyle.None;

            if (journalHidDialogue)
            {
                journalHidDialogue = false;
                if (dialogueOpen)
                {
                    if (dialoguePanel != null) dialoguePanel.style.display = DisplayStyle.Flex;
                    if (actorStage != null) actorStage.style.display = DisplayStyle.Flex;
                }
            }
        }

        public bool JournalVisibleForTests => journalVisible;

        public bool TopbarVisibleForTests =>
            gameTopbar != null && gameTopbar.resolvedStyle.display == DisplayStyle.Flex;

        public int LocationTabCountForTests => locationTabs != null ? locationTabs.childCount : 0;

        public void ShowJournalTabForTests(string tabId)
        {
            if (string.IsNullOrEmpty(tabId))
            {
                return;
            }

            currentJournalTab = tabId;
            RebuildJournalTabs();
            RebuildJournalContent();
        }

        public void AdvanceTutorialForTests()
        {
            AdvanceTutorial();
        }

        public void ShowAccusation(GameState gameState)
        {
            state = gameState;
            HideJournal();
            SelectedSuspect = null;

            if (accusationOverlay == null)
            {
                return;
            }

            accusationOverlay.style.display = DisplayStyle.Flex;
            FadeIn(accusationOverlay, 0.18f);
            if (accusationError != null) accusationError.text = string.Empty;
            if (accusationConfirm != null) accusationConfirm.SetEnabled(false);
            if (accusationList == null) return;

            accusationList.Clear();
            accusationButtons.Clear();

            for (int i = 0; i < GameContent.Characters.Length; i++)
            {
                CharacterDefinition character = GameContent.Characters[i];
                var button = new Button(() => SelectSuspect(character.Id))
                {
                    text = character.Name
                };
                button.AddToClassList("pixel-button");
                button.AddToClassList("accusation-option");
                accusationList.Add(button);
                accusationButtons[character.Id] = button;
            }
        }

        public void SelectSuspect(string characterId)
        {
            SelectedSuspect = characterId;

            foreach (KeyValuePair<string, Button> pair in accusationButtons)
            {
                pair.Value.EnableInClassList("accusation-option--selected", pair.Key == characterId);
            }

            if (accusationConfirm != null) accusationConfirm.SetEnabled(true);
            if (accusationError != null) accusationError.text = string.Empty;
        }

        public void HideAccusation()
        {
            if (accusationOverlay != null) accusationOverlay.style.display = DisplayStyle.None;
        }

        public void ShowAccusationError(string message)
        {
            if (accusationError != null) accusationError.text = message;
        }

        public void ShowEndingCard(bool correct, CharacterDefinition accused)
        {
            HideDialogue();
            HideJournal();
            HideAccusation();
            EnterEndingPresentation();

            if (endingOverlay == null)
            {
                return;
            }

            endingOverlay.style.display = DisplayStyle.Flex;
            FadeIn(endingOverlay, 0.3f);

            Sprite setSprite = correct && assets != null ? assets.GetBackground("BG_03_R") : null;
            if (endingBackground != null)
            {
                endingBackground.sprite = setSprite;
                endingBackground.style.display = setSprite != null ? DisplayStyle.Flex : DisplayStyle.None;
            }

            Sprite director = correct && assets != null
                ? assets.GetPortrait("director", "serious")
                : null;
            if (endingPortrait != null)
            {
                endingPortrait.sprite = director;
                endingPortrait.style.display = director != null ? DisplayStyle.Flex : DisplayStyle.None;
            }

            if (endingStop != null) endingStop.text = correct ? "СТОП!" : "ДЕЛО ЗАКРЫТО";
            if (endingTitle != null) endingTitle.text = correct ? "ИДЕАЛЬНАЯ ИМПРОВИЗАЦИЯ" : "НЕ ТОТ УБИЙЦА";

            if (endingBody != null)
            {
                endingBody.text = string.Empty;
                endingBody.style.display = DisplayStyle.None;
            }

            if (endingPostscript != null)
            {
                endingPostscript.text = correct
                    ? GameContent.BuildCorrectPostscript(state)
                    : GameContent.BuildWrongPostscript(state);
            }

            if (endingClose != null) endingClose.Focus();
        }

        public void EnterEndingPresentation()
        {
            if (gameTopbar != null) gameTopbar.style.display = DisplayStyle.None;
            if (gameHeader != null) gameHeader.style.display = DisplayStyle.None;
            if (hotspotPanel != null) hotspotPanel.style.display = DisplayStyle.None;
            if (characterPanel != null) characterPanel.style.display = DisplayStyle.None;
            HideNotification();
            SetJournalEnabled(false);
        }

        public void HideEnding()
        {
            if (endingOverlay != null) endingOverlay.style.display = DisplayStyle.None;
        }

        private void ShowDialoguePanel()
        {
            if (dialoguePanel != null) dialoguePanel.style.display = DisplayStyle.Flex;
            if (thoughtLabel != null) thoughtLabel.style.display = DisplayStyle.None;
            if (hotspotPanel != null) hotspotPanel.style.display = DisplayStyle.None;
            if (characterPanel != null) characterPanel.style.display = DisplayStyle.None;
            if (journalButton != null)
            {
                bool show = interrogationMode && state != null && state.JournalUnlocked;
                journalButton.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
                journalButton.SetEnabled(show);
            }
        }

        private void SetDialogueSpeaker(string speaker)
        {
            if (dialogueSpeaker == null) return;
            dialogueSpeaker.text = speaker ?? string.Empty;
            dialogueSpeaker.style.display = string.IsNullOrEmpty(speaker) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        private void SetDialogueText(string text)
        {
            if (dialogueText != null) dialogueText.text = text ?? string.Empty;
        }

        private void ApplyPortrait(string characterId, string expression)
        {
            Sprite sprite = assets != null ? assets.GetPortrait(characterId, expression) : null;
            bool hasSprite = sprite != null;

            if (actorStage != null)
            {
                actorStage.style.display = hasSprite ? DisplayStyle.Flex : DisplayStyle.None;
            }

            if (actorImage != null)
            {
                actorImage.sprite = sprite;
                actorImage.scaleMode = UnityEngine.ScaleMode.ScaleToFit;
            }

            if (actorShadow != null)
            {
                actorShadow.sprite = sprite;
                actorShadow.scaleMode = UnityEngine.ScaleMode.ScaleToFit;
                actorShadow.tintColor = Color.black;
            }

            if (actorShadowBack != null)
            {
                actorShadowBack.sprite = sprite;
                actorShadowBack.scaleMode = UnityEngine.ScaleMode.ScaleToFit;
                actorShadowBack.tintColor = Color.black;
            }

            if (dialoguePortraitFrame != null)
            {
                dialoguePortraitFrame.style.display = DisplayStyle.None;
            }

            if (dialoguePortrait != null)
            {
                dialoguePortrait.sprite = sprite;
                dialoguePortrait.style.display = DisplayStyle.None;
            }

            if (dialoguePortraitPlaceholder != null)
            {
                dialoguePortraitPlaceholder.style.display = DisplayStyle.None;
            }
        }

        private void ApplyBackground(LocationDefinition location)
        {
            string backgroundId = location.BackgroundId;
            if (state != null && state.BodyFound && !string.IsNullOrEmpty(location.BackgroundIdAfterBodyFound))
            {
                backgroundId = location.BackgroundIdAfterBodyFound;
            }

            Sprite sprite = assets != null ? assets.GetBackground(backgroundId) : null;

            if (backgroundImage != null)
            {
                backgroundImage.sprite = sprite;
                backgroundImage.style.display = sprite != null ? DisplayStyle.Flex : DisplayStyle.None;
            }

            if (backgroundPlaceholder != null)
            {
                backgroundPlaceholder.style.display = sprite == null ? DisplayStyle.Flex : DisplayStyle.None;
            }

            if (backgroundIdLabel != null) backgroundIdLabel.text = backgroundId;
            if (backgroundTitleLabel != null) backgroundTitleLabel.text = location.Title;
        }

        private void RebuildLocationTabs(LocationDefinition current)
        {
            if (locationTabs == null) return;
            locationTabs.Clear();

            if (current.Id == "yard" || current.Id == "set" || (state != null && !state.IntroCompleted))
            {
                locationTabs.style.display = DisplayStyle.None;
                return;
            }

            locationTabs.style.display = DisplayStyle.Flex;

            AddLocationTab("office", "КАБИНЕТ", current.Id);
            AddLocationTab("living", "ГОСТИНАЯ", current.Id);
            AddLocationTab("kitchen", "КУХНЯ", current.Id);
            AddLocationTab("hallway", "ПРИХОЖАЯ", current.Id);
            AddLocationTab("library", "БИБЛИОТЕКА", current.Id);
            AddLocationTab("garden", "САД", current.Id);

            if (state != null && (state.ServiceDoorOpened || state.BodyFound))
            {
                AddLocationTab("storage", "ПОДСОБКА", current.Id);
            }
        }

        private void AddLocationTab(string locationId, string label, string currentId)
        {
            var button = new Button(() => LocationRequested?.Invoke(locationId))
            {
                text = label
            };
            button.AddToClassList("pixel-button");
            button.AddToClassList("location-tab");
            button.EnableInClassList("location-tab--active", locationId == currentId);
            locationTabs.Add(button);
        }

        private void RebuildHotspots(LocationDefinition location)
        {
            if (hotspotList == null) return;
            hotspotList.Clear();
            if (hotspotPanel != null) hotspotPanel.style.display = location.Hotspots.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;

            for (int i = 0; i < location.Hotspots.Length; i++)
            {
                HotspotDefinition hotspot = location.Hotspots[i];
                if (hotspot.RequiresBodyFound && state != null && !state.BodyFound)
                {
                    continue;
                }

                if (hotspot.RevealsBody && state != null && state.BodyFound)
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(hotspot.RequiresClueId) &&
                    (state == null || !state.HasClue(hotspot.RequiresClueId)))
                {
                    continue;
                }

                bool found = state != null &&
                    (state.HasInspected(location.Id, hotspot.Id) ||
                     (!string.IsNullOrEmpty(hotspot.ClueId) && state.HasClue(hotspot.ClueId)));
                var button = new Button(() => HotspotRequested?.Invoke(hotspot.Id));
                button.AddToClassList("pixel-button");
                button.AddToClassList("hotspot-button");
                button.EnableInClassList("hotspot-button--found", found);

                var status = new VisualElement();
                status.AddToClassList("status-dot");
                status.EnableInClassList("status-dot--done", found);
                button.Add(status);

                var label = new Label(hotspot.Title);
                label.AddToClassList("hotspot-label");
                button.Add(label);
                hotspotList.Add(button);
            }
        }

        private void RebuildCharacters(LocationDefinition location)
        {
            if (characterList == null) return;
            characterList.Clear();
            if (characterPanel != null) characterPanel.style.display = location.CharacterIds.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;

            for (int i = 0; i < location.CharacterIds.Length; i++)
            {
                CharacterDefinition character = GameContent.GetCharacter(location.CharacterIds[i]);
                if (character == null) continue;

                bool interviewed = state != null && state.IsInterviewed(character.Id);
                var button = new Button(() => CharacterRequested?.Invoke(character.Id));
                button.AddToClassList("pixel-button");
                button.AddToClassList("character-button");
                button.EnableInClassList("character-button--interviewed", interviewed);

                Sprite portrait = assets != null ? assets.GetPortrait(character.Id, "neutral") : null;
                if (portrait != null)
                {
                    var photo = new Image { sprite = portrait };
                    photo.AddToClassList("character-thumb");
                    photo.scaleMode = UnityEngine.ScaleMode.ScaleAndCrop;
                    photo.tintColor = new Color(1f, 0.96f, 0.9f, 1f);
                    button.Add(photo);
                }
                else
                {
                    var placeholder = new Label(character.Name.Substring(0, 1));
                    placeholder.AddToClassList("character-thumb");
                    placeholder.AddToClassList("character-thumb--placeholder");
                    button.Add(placeholder);
                }

                var text = new VisualElement();
                text.AddToClassList("character-text");
                button.Add(text);

                var name = new Label(character.Name);
                name.AddToClassList("character-name");
                text.Add(name);

                var role = new Label(character.Role);
                role.AddToClassList("character-role");
                text.Add(role);

                var badge = new Label(interviewed ? "ДОПРОШЕН" : "НЕ ДОПРОШЕН");
                badge.AddToClassList("character-badge");
                badge.EnableInClassList("character-badge--done", interviewed);
                text.Add(badge);
                characterList.Add(button);
            }
        }

        private void RebuildJournalTabs()
        {
            if (journalTabs == null) return;
            journalTabs.Clear();

            AddJournalTab("clues", "УЛИКИ");
            AddJournalTab("testimony", "ПОКАЗАНИЯ");
            AddJournalTab("contradictions", "ПРОТИВОРЕЧИЯ");
            AddJournalTab("suspects", "ПОДОЗРЕВАЕМЫЕ");
        }

        private void AddJournalTab(string id, string label)
        {
            var button = new Button(() =>
            {
                currentJournalTab = id;
                RebuildJournalTabs();
                RebuildJournalContent();
            })
            {
                text = label
            };
            button.AddToClassList("pixel-button");
            button.AddToClassList("journal-tab");
            button.EnableInClassList("journal-tab--active", id == currentJournalTab);
            journalTabs.Add(button);
        }

        private void RebuildJournalContent()
        {
            if (journalContent == null || state == null) return;
            journalContent.Clear();

            switch (currentJournalTab)
            {
                case "testimony":
                    BuildTestimony();
                    break;
                case "contradictions":
                    BuildContradictions();
                    break;
                case "suspects":
                    BuildSuspects();
                    break;
                default:
                    BuildClues();
                    break;
            }
        }

        private void BuildClues()
        {
            bool any = false;

            for (int i = 0; i < GameContent.Clues.Length; i++)
            {
                ClueDefinition clue = GameContent.Clues[i];
                if (!state.HasClue(clue.Id)) continue;

                any = true;
                journalContent.Add(CreateClueCard(clue));
            }

            if (!any)
            {
                journalContent.Add(CreateHint("Улик пока нет. Осмотрите дом."));
            }
        }

        private VisualElement CreateClueCard(ClueDefinition clue)
        {
            var card = new VisualElement();
            card.AddToClassList("journal-card");

            Sprite icon = assets != null ? assets.GetClueIcon(clue.Id) : null;
            if (icon != null)
            {
                var image = new Image { sprite = icon };
                image.AddToClassList("clue-icon");
                card.Add(image);
            }
            else
            {
                var placeholder = new Label(clue.Id);
                placeholder.AddToClassList("clue-icon-placeholder");
                card.Add(placeholder);
            }

            var text = new VisualElement();
            text.AddToClassList("journal-card-text");

            var title = new Label(clue.Title);
            title.AddToClassList("journal-card-title");
            text.Add(title);

            var description = new Label(GameContent.GetClueDescription(state, clue));
            description.AddToClassList("journal-card-description");
            text.Add(description);

            LocationDefinition location = GameContent.GetLocation(clue.LocationId);
            var place = new Label(location != null ? "Место: " + location.Title : "Место: неизвестно");
            place.AddToClassList("journal-card-place");
            text.Add(place);

            card.Add(text);
            return card;
        }

        private sealed class TestimonyEntry
        {
            public CharacterTopic Topic;
            public bool Important;
            public bool Contradiction;
            public string ContradictionTitle;
        }

        private void BuildTestimony()
        {
            BuildTestimonyFilters();

            bool anyCharacter = false;
            for (int i = 0; i < GameContent.Characters.Length; i++)
            {
                CharacterDefinition character = GameContent.Characters[i];
                List<TestimonyEntry> entries = CollectTestimonyEntries(character);
                bool hasReactions = CountPresentedReactions(character) > 0;

                if (entries.Count == 0 && !(testimonyFilter == "all" && hasReactions))
                {
                    continue;
                }

                anyCharacter = true;
                BuildTestimonyCharacter(character, entries, hasReactions);
            }

            if (!anyCharacter)
            {
                journalContent.Add(CreateHint(testimonyFilter == "important"
                    ? "Важных показаний пока нет. Откройте все, чтобы увидеть детали."
                    : "Показаний пока нет."));
            }
        }

        private void BuildTestimonyFilters()
        {
            var row = new VisualElement();
            row.AddToClassList("testimony-filters");
            AddTestimonyFilter(row, "all", "ВСЕ");
            AddTestimonyFilter(row, "important", "ТОЛЬКО ВАЖНОЕ");
            AddTestimonyFilter(row, "contradictions", "ПРОТИВОРЕЧИЯ");
            journalContent.Add(row);
        }

        private void AddTestimonyFilter(VisualElement row, string filterId, string label)
        {
            var button = new Button(() =>
            {
                testimonyFilter = filterId;
                RebuildJournalContent();
            })
            {
                text = label
            };
            button.AddToClassList("pixel-button");
            button.AddToClassList("testimony-filter");
            button.EnableInClassList("testimony-filter--active", testimonyFilter == filterId);
            row.Add(button);
        }

        private List<TestimonyEntry> CollectTestimonyEntries(CharacterDefinition character)
        {
            var entries = new List<TestimonyEntry>();
            CharacterTopic[] topics = GameContent.GetTopics(character.Id);

            for (int t = 0; t < topics.Length; t++)
            {
                CharacterTopic topic = topics[t];
                if (!state.HasTopic(character.Id, topic.Id))
                {
                    continue;
                }

                string contradictionTitle;
                bool contradiction = TryGetContradictionForTopic(character.Id, topic, out contradictionTitle);
                bool important = topic.JournalImportant || contradiction || !string.IsNullOrEmpty(topic.ClaimId);

                if (testimonyFilter == "important" && !important)
                {
                    continue;
                }

                if (testimonyFilter == "contradictions" && !contradiction)
                {
                    continue;
                }

                entries.Add(new TestimonyEntry
                {
                    Topic = topic,
                    Important = important,
                    Contradiction = contradiction,
                    ContradictionTitle = contradictionTitle
                });
            }

            entries.Sort((a, b) =>
            {
                if (a.Contradiction != b.Contradiction)
                {
                    return a.Contradiction ? -1 : 1;
                }

                if (a.Important != b.Important)
                {
                    return a.Important ? -1 : 1;
                }

                return 0;
            });

            return entries;
        }

        private bool TryGetContradictionForTopic(string characterId, CharacterTopic topic, out string title)
        {
            for (int i = 0; i < GameContent.Contradictions.Length; i++)
            {
                ContradictionDefinition contradiction = GameContent.Contradictions[i];
                if (contradiction.Kind != ContradictionKind.Strict ||
                    !state.HasEstablishedContradiction(contradiction.Id) ||
                    contradiction.ClaimCharacterId != characterId)
                {
                    continue;
                }

                bool byTopic = !string.IsNullOrEmpty(contradiction.ClaimTopicId) &&
                               contradiction.ClaimTopicId == topic.Id;
                bool byClaim = !string.IsNullOrEmpty(contradiction.ClaimId) &&
                               !string.IsNullOrEmpty(topic.ClaimId) &&
                               contradiction.ClaimId == topic.ClaimId;

                if (byTopic || byClaim)
                {
                    title = string.IsNullOrEmpty(contradiction.JournalTitle)
                        ? contradiction.Title
                        : contradiction.JournalTitle;
                    return true;
                }
            }

            title = null;
            return false;
        }

        private void BuildTestimonyCharacter(CharacterDefinition character, List<TestimonyEntry> entries, bool hasReactions)
        {
            bool expanded = expandedTestimonyCharacters.Contains(character.Id);
            var card = new VisualElement();
            card.AddToClassList("journal-card");
            card.AddToClassList("testimony-card");

            var header = new Button(() =>
            {
                ToggleTestimonyCharacter(character.Id);
            })
            {
                text = character.Name + "  ·  " + character.Role + "  ·  " +
                       GameContent.GetDossierStatus(state, character) + "  ·  " + entries.Count
            };
            header.AddToClassList("pixel-button");
            header.AddToClassList("testimony-header");
            header.EnableInClassList("testimony-header--expanded", expanded);
            card.Add(header);

            int visibleCount = expanded ? entries.Count : Mathf.Min(3, entries.Count);
            for (int i = 0; i < visibleCount; i++)
            {
                card.Add(BuildTestimonyEntry(character, entries[i]));
            }

            if (entries.Count > 3)
            {
                var more = new Button(() => ToggleTestimonyCharacter(character.Id))
                {
                    text = expanded ? "СВЕРНУТЬ" : "ПОКАЗАТЬ ВСЕ"
                };
                more.AddToClassList("pixel-button");
                more.AddToClassList("testimony-more");
                card.Add(more);
            }

            if (testimonyFilter == "all" && hasReactions)
            {
                card.Add(BuildTestimonyReactions(character));
            }

            journalContent.Add(card);
        }

        private VisualElement BuildTestimonyEntry(CharacterDefinition character, TestimonyEntry entry)
        {
            string key = character.Id + ":" + entry.Topic.Id;
            bool expanded = expandedTestimonyEntries.Contains(key);

            var row = new VisualElement();
            row.AddToClassList("testimony-entry");
            row.RegisterCallback<ClickEvent>(evt =>
            {
                if (expandedTestimonyEntries.Contains(key))
                {
                    expandedTestimonyEntries.Remove(key);
                }
                else
                {
                    expandedTestimonyEntries.Add(key);
                }

                RebuildJournalContent();
            });

            var tag = new Label(entry.Topic.JournalTag);
            tag.AddToClassList("testimony-tag");
            row.Add(tag);

            var summary = new Label(Truncate(entry.Topic.Summary, 90));
            summary.AddToClassList("testimony-summary");
            row.Add(summary);

            var type = new Label(entry.Topic.JournalType);
            type.AddToClassList("testimony-type");
            row.Add(type);

            var source = new Label(entry.Topic.JournalSource);
            source.AddToClassList("testimony-source");
            row.Add(source);

            if (entry.Contradiction)
            {
                var badge = new Label("ПРОТИВОРЕЧИЕ");
                badge.AddToClassList("testimony-contradiction");
                row.Add(badge);
            }

            var container = new VisualElement();
            container.AddToClassList("testimony-entry-wrap");
            container.Add(row);

            if (expanded)
            {
                var details = new VisualElement();
                details.AddToClassList("testimony-details");

                var full = new Label(GetTopicFullText(entry.Topic));
                full.AddToClassList("testimony-detail-text");
                details.Add(full);

                var sourceLine = new Label("Источник: " + entry.Topic.Label + " · " + entry.Topic.JournalSource);
                sourceLine.AddToClassList("testimony-detail-source");
                details.Add(sourceLine);

                if (entry.Contradiction)
                {
                    var related = new Label("Связано с: " + entry.ContradictionTitle);
                    related.AddToClassList("testimony-detail-source");
                    details.Add(related);
                }

                container.Add(details);
            }

            return container;
        }

        private VisualElement BuildTestimonyReactions(CharacterDefinition character)
        {
            int count = CountPresentedReactions(character);
            bool expanded = expandedTestimonyReactions.Contains(character.Id);

            var container = new VisualElement();
            container.AddToClassList("testimony-reactions");

            var header = new Button(() =>
            {
                if (expandedTestimonyReactions.Contains(character.Id))
                {
                    expandedTestimonyReactions.Remove(character.Id);
                }
                else
                {
                    expandedTestimonyReactions.Add(character.Id);
                }

                RebuildJournalContent();
            })
            {
                text = "Реакции на улики (" + count + ")"
            };
            header.AddToClassList("pixel-button");
            header.AddToClassList("testimony-reactions-header");
            container.Add(header);

            if (!expanded)
            {
                return container;
            }

            for (int c = 0; c < GameContent.Clues.Length; c++)
            {
                ClueDefinition clue = GameContent.Clues[c];
                string reaction = state.GetPresentedTestimony(character.Id, clue.Id);
                if (string.IsNullOrEmpty(reaction))
                {
                    continue;
                }

                var row = new VisualElement();
                row.AddToClassList("testimony-reaction-row");

                var title = new Label(clue.Title);
                title.AddToClassList("testimony-reaction-title");
                row.Add(title);

                var text = new Label("«" + reaction + "»");
                text.AddToClassList("testimony-reaction-text");
                row.Add(text);

                container.Add(row);
            }

            return container;
        }

        private int CountPresentedReactions(CharacterDefinition character)
        {
            int count = 0;
            for (int c = 0; c < GameContent.Clues.Length; c++)
            {
                if (!string.IsNullOrEmpty(state.GetPresentedTestimony(character.Id, GameContent.Clues[c].Id)))
                {
                    count++;
                }
            }

            return count;
        }

        private void ToggleTestimonyCharacter(string characterId)
        {
            if (expandedTestimonyCharacters.Contains(characterId))
            {
                expandedTestimonyCharacters.Remove(characterId);
            }
            else
            {
                expandedTestimonyCharacters.Add(characterId);
            }

            RebuildJournalContent();
        }

        private string GetTopicFullText(CharacterTopic topic)
        {
            var builder = new System.Text.StringBuilder();
            if (topic.DialogueLines != null && topic.DialogueLines.Length > 0)
            {
                for (int i = 0; i < topic.DialogueLines.Length; i++)
                {
                    DialogueLineDefinition line = topic.DialogueLines[i];
                    if (!IsTestimonyLineActive(line))
                    {
                        continue;
                    }

                    if (builder.Length > 0)
                    {
                        builder.Append("\n");
                    }

                    builder.Append(line.Speaker == "Детектив" ? "Вы" : line.Speaker);
                    builder.Append(": ");
                    builder.Append(line.Text);
                }
            }
            else if (topic.Lines != null)
            {
                for (int i = 0; i < topic.Lines.Length; i++)
                {
                    if (builder.Length > 0)
                    {
                        builder.Append("\n");
                    }

                    builder.Append(topic.Speaker);
                    builder.Append(": ");
                    builder.Append(topic.Lines[i]);
                }
            }

            return builder.ToString();
        }

        private bool IsTestimonyLineActive(DialogueLineDefinition line)
        {
            if (line == null)
            {
                return false;
            }

            if (line.RequiredFactIds != null)
            {
                for (int i = 0; i < line.RequiredFactIds.Length; i++)
                {
                    if (!state.HasFact(line.RequiredFactIds[i]))
                    {
                        return false;
                    }
                }
            }

            if (line.ForbiddenFactIds != null)
            {
                for (int i = 0; i < line.ForbiddenFactIds.Length; i++)
                {
                    if (state.HasFact(line.ForbiddenFactIds[i]))
                    {
                        return false;
                    }
                }
            }

            if (line.RequiredClueIds != null)
            {
                for (int i = 0; i < line.RequiredClueIds.Length; i++)
                {
                    if (!state.HasClue(line.RequiredClueIds[i]))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static string Truncate(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
            {
                return text ?? string.Empty;
            }

            return text.Substring(0, Mathf.Max(0, maxLength - 1)) + "…";
        }

        private void BuildContradictions()
        {
            int shown = 0;

            for (int i = 0; i < GameContent.Contradictions.Length; i++)
            {
                ContradictionDefinition contradiction = GameContent.Contradictions[i];
                if (contradiction.Kind != ContradictionKind.Strict ||
                    !GameContent.IsContradictionAvailable(state, contradiction))
                {
                    continue;
                }

                shown++;

                var card = new VisualElement();
                card.AddToClassList("journal-card");

                var text = new VisualElement();
                text.AddToClassList("journal-card-text");
                card.Add(text);

                var title = new Label(string.IsNullOrEmpty(contradiction.JournalTitle)
                    ? contradiction.Title
                    : contradiction.JournalTitle);
                title.AddToClassList("journal-card-title");
                text.Add(title);

                var status = new Label("УСТАНОВЛЕНО");
                status.AddToClassList("journal-card-status");
                status.AddToClassList("journal-card-status--done");
                text.Add(status);

                var claim = new Label(contradiction.Claim);
                claim.AddToClassList("journal-card-description");
                text.Add(claim);

                var fact = new Label(contradiction.Fact);
                fact.AddToClassList("journal-card-description");
                text.Add(fact);

                journalContent.Add(card);
            }

            if (shown == 0)
            {
                journalContent.Add(CreateHint("Противоречий пока нет. Сопоставляйте показания с найденными уликами."));
            }
        }

        private void BuildSuspects()
        {
            var boardHint = new Label("Досье: роль, мотив и заявленное алиби. Показания и противоречия — в отдельных вкладках.");
            boardHint.AddToClassList("journal-board-hint");
            journalContent.Add(boardHint);

            for (int i = 0; i < GameContent.Characters.Length; i++)
            {
                CharacterDefinition character = GameContent.Characters[i];

                var card = new VisualElement();
                card.AddToClassList("journal-card");

                var text = new VisualElement();
                text.AddToClassList("journal-card-text");
                card.Add(text);

                var title = new Label(character.Name);
                title.AddToClassList("journal-card-title");
                text.Add(title);

                var role = new Label(character.Role);
                role.AddToClassList("journal-card-place");
                text.Add(role);

                string dossierStatus = GameContent.GetDossierStatus(state, character);
                bool interviewed = state.HasFullInterview(character.Id);
                var status = new Label(dossierStatus);
                status.AddToClassList("journal-card-status");
                status.EnableInClassList("journal-card-status--done", interviewed);
                text.Add(status);

                var motive = new Label("Мотив: " + GameContent.GetDossierMotive(state, character));
                motive.AddToClassList("journal-card-description");
                text.Add(motive);

                var alibi = new Label("Алиби по словам: " + GameContent.GetDossierAlibi(state, character));
                alibi.AddToClassList("journal-card-place");
                text.Add(alibi);

                journalContent.Add(card);
            }
        }

        private static Label CreateHint(string text)
        {
            var label = new Label(text);
            label.AddToClassList("journal-card-place");
            return label;
        }

        public static bool CanAccuse(GameState state)
        {
            return GameContent.CanAccuse(state);
        }


        private static string PortraitPlaceholder(string characterId, string expression)
        {
            string code;
            string name;
            switch (characterId)
            {
                case "gleb": code = "CH_01"; name = "ГЛЕБ"; break;
                case "elena": code = "CH_02"; name = "ЕЛЕНА"; break;
                case "pavel": code = "CH_03"; name = "ПАВЕЛ"; break;
                case "nina": code = "CH_04"; name = "НИНА"; break;
                case "detective": code = "CH_05"; name = "ДЕТЕКТИВ"; break;
                case "director": code = "CH_07"; name = "РЕЖИССЁР"; break;
                default: code = characterId; name = characterId; break;
            }

            return code + "\n" + name + "\n" + expression;
        }
        public bool IsCaseIntroVisible => tutorialOverlay != null &&
                                           tutorialOverlay.style.display.value == DisplayStyle.Flex &&
                                           tutorialStepIndex < 0;

        public bool IsTutorialVisible => tutorialOverlay != null &&
                                         tutorialOverlay.style.display.value == DisplayStyle.Flex &&
                                         tutorialStepIndex >= 0;

        public bool IsClueRevealVisible => clueRevealOverlay != null &&
                                           clueRevealOverlay.style.display.value == DisplayStyle.Flex;

        public bool IsVerdictButtonVisible => accuseButton != null &&
                                              accuseButton.style.display.value == DisplayStyle.Flex;

        public void ShowCaseIntro(string caseNumber, string title, string text, Action onContinue)
        {
            tutorialStepIndex = -1;
            tutorialActive = true;
            tutorialFinished = onContinue;

            if (tutorialStepLabel != null) tutorialStepLabel.text = caseNumber;
            if (tutorialTitleLabel != null) tutorialTitleLabel.text = title;
            if (tutorialTextLabel != null) tutorialTextLabel.text = text;
            if (tutorialNextButton != null) tutorialNextButton.text = "ОТКРЫТЬ ДЕЛО";
            if (tutorialSkipButton != null) tutorialSkipButton.style.display = DisplayStyle.None;
            if (tutorialImportant != null) tutorialImportant.style.display = DisplayStyle.None;

            if (tutorialOverlay != null) tutorialOverlay.style.display = DisplayStyle.Flex;
            if (tutorialSpotlight != null) tutorialSpotlight.style.display = DisplayStyle.None;
            HideMasks();
            ShowFullMask();

            if (tutorialCard != null)
            {
                tutorialCard.style.left = Length.Percent(20);
                tutorialCard.style.top = Length.Percent(16);
                tutorialCard.style.width = Length.Percent(60);
            }

            FadeIn(tutorialOverlay, 0.25f);
            tutorialNextButton?.Focus();
        }

        public void ShowTutorial(Action onFinished)
        {
            tutorialStepIndex = 0;
            tutorialActive = true;
            tutorialFinished = onFinished;

            if (tutorialNextButton != null) tutorialNextButton.text = "ДАЛЕЕ";
            if (tutorialSkipButton != null) tutorialSkipButton.style.display = DisplayStyle.Flex;
            if (tutorialOverlay != null) tutorialOverlay.style.display = DisplayStyle.Flex;

            ApplyTutorialStep();
            FadeIn(tutorialOverlay, 0.25f);
            tutorialNextButton?.Focus();
        }

        private void ApplyTutorialStep()
        {
            if (!tutorialActive || tutorialStepIndex < 0)
            {
                return;
            }

            VisualElement target = null;
            string title = string.Empty;
            string text = string.Empty;

            switch (tutorialStepIndex)
            {
                case 0:
                    target = locationTabs;
                    title = "ЛОКАЦИИ";
                    text = "Сверху — комнаты дома. Переходите между ними, чтобы искать улики и людей.";
                    break;
                case 1:
                    target = hotspotPanel;
                    title = "ОСМОТР";
                    text = "Слева — предметы. Нажмите, чтобы осмотреть. Найденное попадёт в журнал.";
                    break;
                case 2:
                    target = characterPanel;
                    title = "ПЕРСОНАЖИ";
                    text = "Справа — люди в комнате. Нажмите на имя, чтобы начать допрос.";
                    characterPanelWasHidden = characterPanel != null && characterPanel.style.display.value == DisplayStyle.None;
                    if (characterPanel != null) characterPanel.style.display = DisplayStyle.Flex;
                    break;
                case 3:
                    target = journalButton;
                    title = "ЖУРНАЛ";
                    text = "Здесь хранятся улики, показания и противоречия. Главное — вынести вердикт, когда будете готовы. Журнал всегда под рукой.";
                    if (journalButton != null) journalButton.style.display = DisplayStyle.Flex;
                    break;
            }

            if (tutorialStepLabel != null) tutorialStepLabel.text = "ОБУЧЕНИЕ  " + (tutorialStepIndex + 1) + " / 4";
            if (tutorialTitleLabel != null) tutorialTitleLabel.text = title;
            if (tutorialTextLabel != null) tutorialTextLabel.text = text;

            if (tutorialImportant != null)
            {
                tutorialImportant.style.display = tutorialStepIndex == 3 ? DisplayStyle.Flex : DisplayStyle.None;
            }

            if (tutorialCard != null)
            {
                tutorialCard.style.left = 24f;
                tutorialCard.style.top = 100f;
                tutorialCard.style.width = 500f;
            }

            if (target != null)
            {
                Rect rect = target.worldBound;

                if (tutorialStepIndex == 0)
                {
                    rect = new Rect(0f, 0f, Root.worldBound.width, 58f);
                }

                if (tutorialStepIndex == 2 && (rect.width < 2f || rect.height < 2f))
                {
                    const float panelWidth = 340f;
                    const float panelHeight = 320f;
                    rect = new Rect(
                        Root.worldBound.width - 18f - panelWidth,
                        Root.worldBound.height - 18f - panelHeight,
                        panelWidth,
                        panelHeight);
                }

                if (rect.width > 2f && rect.height > 2f)
                {
                    PlaceTutorialCard(rect);
                    ApplyMasks(rect);
                    if (tutorialSpotlight != null)
                    {
                        tutorialSpotlight.style.display = DisplayStyle.Flex;
                        tutorialSpotlight.style.left = rect.x - 4f;
                        tutorialSpotlight.style.top = rect.y - 4f;
                        tutorialSpotlight.style.width = rect.width + 8f;
                        tutorialSpotlight.style.height = rect.height + 8f;
                    }
                }
                else
                {
                    HideMasks();
                    ShowFullMask();
                }
            }
            else
            {
                HideMasks();
                ShowFullMask();
            }
        }

        private void PlaceTutorialCard(Rect target)
        {
            if (tutorialCard == null)
            {
                return;
            }

            const float width = 500f;
            const float estimatedHeight = 310f;
            const float gap = 16f;

            float x;
            float y;

            switch (tutorialStepIndex)
            {
                case 1:
                    x = target.xMax + gap;
                    y = target.y;
                    break;
                case 2:
                    x = target.x - width - gap;
                    y = target.y;
                    break;
                case 3:
                    x = target.x - width - gap;
                    y = target.yMax + gap;
                    break;
                default:
                    x = 24f;
                    y = target.yMax + gap;
                    break;
            }

            float screenWidth = Root.worldBound.width;
            float screenHeight = Root.worldBound.height;
            x = Mathf.Clamp(x, 12f, Mathf.Max(12f, screenWidth - width - 12f));
            y = Mathf.Clamp(y, 12f, Mathf.Max(12f, screenHeight - estimatedHeight - 12f));

            tutorialCard.style.left = x;
            tutorialCard.style.top = y;
            tutorialCard.style.width = width;
        }

        private void AdvanceTutorial()
        {
            if (!tutorialActive)
            {
                return;
            }

            if (tutorialStepIndex < 0 || tutorialStepIndex >= 3)
            {
                FinishTutorial();
                return;
            }

            tutorialStepIndex++;
            ApplyTutorialStep();
        }

        private void FinishTutorial()
        {
            if (!tutorialActive)
            {
                return;
            }

            tutorialActive = false;
            HideTutorial();

            Action finished = tutorialFinished;
            tutorialFinished = null;

            if (characterPanelWasHidden && characterPanel != null)
            {
                characterPanel.style.display = DisplayStyle.None;
            }
            characterPanelWasHidden = false;

            SetJournalEnabled(state != null && state.JournalUnlocked);
            finished?.Invoke();
        }

        private void HideTutorial()
        {
            if (tutorialOverlay != null) tutorialOverlay.style.display = DisplayStyle.None;
            if (tutorialSpotlight != null) tutorialSpotlight.style.display = DisplayStyle.None;
            HideMasks();
        }

        private void ShowFullMask()
        {
            if (tutorialMaskTop == null) return;
            tutorialMaskTop.style.display = DisplayStyle.Flex;
            tutorialMaskTop.style.left = 0;
            tutorialMaskTop.style.top = 0;
            tutorialMaskTop.style.width = Length.Percent(100);
            tutorialMaskTop.style.height = Length.Percent(100);
        }

        private void HideMasks()
        {
            if (tutorialMaskTop != null) tutorialMaskTop.style.display = DisplayStyle.None;
            if (tutorialMaskLeft != null) tutorialMaskLeft.style.display = DisplayStyle.None;
            if (tutorialMaskRight != null) tutorialMaskRight.style.display = DisplayStyle.None;
            if (tutorialMaskBottom != null) tutorialMaskBottom.style.display = DisplayStyle.None;
        }

        private void ApplyMasks(Rect rect)
        {
            float width = Root.worldBound.width;
            float height = Root.worldBound.height;

            SetMask(tutorialMaskTop, 0f, 0f, width, rect.y);
            SetMask(tutorialMaskBottom, 0f, rect.yMax, width, height - rect.yMax);
            SetMask(tutorialMaskLeft, 0f, rect.y, rect.x, rect.height);
            SetMask(tutorialMaskRight, rect.xMax, rect.y, width - rect.xMax, rect.height);
        }

        private static void SetMask(VisualElement mask, float left, float top, float width, float height)
        {
            if (mask == null) return;

            if (width <= 0f || height <= 0f)
            {
                mask.style.display = DisplayStyle.None;
                return;
            }

            mask.style.display = DisplayStyle.Flex;
            mask.style.left = left;
            mask.style.top = top;
            mask.style.width = width;
            mask.style.height = height;
        }

        public void ShowClueReveal(ClueDefinition clue, Action onClose)
        {
            if (clue == null || clueRevealOverlay == null)
            {
                onClose?.Invoke();
                return;
            }

            clueRevealFinished = onClose;

            Sprite sprite = assets != null ? assets.GetClueIcon(clue.Id) : null;
            if (clueRevealImage != null)
            {
                clueRevealImage.sprite = sprite;
                clueRevealImage.scaleMode = UnityEngine.ScaleMode.ScaleAndCrop;
                clueRevealImage.style.display = sprite != null ? DisplayStyle.Flex : DisplayStyle.None;
            }

            if (clueRevealTitle != null) clueRevealTitle.text = clue.Title;
            if (clueRevealDescription != null) clueRevealDescription.text = GameContent.GetClueDescription(state, clue);

            LocationDefinition location = GameContent.GetLocation(clue.LocationId);
            if (clueRevealPlace != null)
            {
                clueRevealPlace.text = location != null ? "МЕСТО: " + location.Title : string.Empty;
            }

            clueRevealOverlay.style.display = DisplayStyle.Flex;
            FadeIn(clueRevealOverlay, 0.2f);
            clueRevealNext?.Focus();
        }

        private void CloseClueReveal()
        {
            HideClueReveal();
            Action finished = clueRevealFinished;
            clueRevealFinished = null;
            finished?.Invoke();
        }

        private void HideClueReveal()
        {
            if (clueRevealOverlay != null) clueRevealOverlay.style.display = DisplayStyle.None;
        }

        public void ShowEvidenceBoard(
            IReadOnlyList<ClueDefinition> clues,
            Action<ClueDefinition> onSelected,
            Action onBack)
        {
            if (evidenceOverlay == null || evidenceList == null)
            {
                return;
            }

            evidenceSelected = onSelected;
            evidenceBackAction = onBack;
            evidenceList.Clear();
            HideDialogue();

            if (evidenceTitle != null)
            {
                evidenceTitle.text = "ЧТО ПРЕДЪЯВИТЬ?";
            }

            if (evidenceHint != null)
            {
                evidenceHint.text = "Покажите улику. Реакция попадёт в показания и может открыть новый вопрос.";
                evidenceHint.style.display = DisplayStyle.Flex;
            }

            int rows = Mathf.Max(1, Mathf.CeilToInt(clues.Count / 2f));
            evidenceList.style.height = Mathf.Min(420f, rows * 106f + 8f);

            for (int i = 0; i < clues.Count; i++)
            {
                ClueDefinition clue = clues[i];
                ClueDefinition captured = clue;
                var card = new Button(() =>
                {
                    HideEvidence();
                    evidenceSelected?.Invoke(captured);
                });
                card.AddToClassList("evidence-card");

                Sprite icon = assets != null ? assets.GetClueIcon(clue.Id) : null;
                if (icon != null)
                {
                    var image = new Image { sprite = icon };
                    image.AddToClassList("evidence-card-image");
                    image.scaleMode = UnityEngine.ScaleMode.ScaleAndCrop;
                    card.Add(image);
                }
                else
                {
                    var placeholder = new Label(clue.Id);
                    placeholder.AddToClassList("evidence-card-placeholder");
                    card.Add(placeholder);
                }

                var label = new Label(clue.Title);
                label.AddToClassList("evidence-card-label");
                card.Add(label);
                evidenceList.Add(card);
            }

            evidenceOverlay.style.display = DisplayStyle.Flex;
            FadeIn(evidenceOverlay, 0.2f);
        }

        public void ShowClueLinker(
            string suspectName,
            IReadOnlyList<ClueDefinition> clues,
            Func<string, bool> isLinked,
            Action<string> toggleLink)
        {
            if (evidenceOverlay == null || evidenceList == null)
            {
                return;
            }

            evidenceSelected = null;
            evidenceBackAction = RebuildJournalContent;
            evidenceList.Clear();

            if (evidenceTitle != null)
            {
                evidenceTitle.text = "УЛИКИ: " + (suspectName ?? string.Empty).ToUpperInvariant();
            }

            if (evidenceHint != null)
            {
                evidenceHint.text = "Нажмите на улику, чтобы привязать её к подозреваемому или убрать.";
                evidenceHint.style.display = DisplayStyle.Flex;
            }

            int rows = Mathf.Max(1, Mathf.CeilToInt(clues.Count / 2f));
            evidenceList.style.height = Mathf.Min(420f, rows * 106f + 8f);

            for (int i = 0; i < clues.Count; i++)
            {
                ClueDefinition clue = clues[i];
                ClueDefinition captured = clue;

                var card = new Button();
                card.AddToClassList("evidence-card");

                Sprite icon = assets != null ? assets.GetClueIcon(clue.Id) : null;
                if (icon != null)
                {
                    var image = new Image { sprite = icon };
                    image.AddToClassList("evidence-card-image");
                    image.scaleMode = UnityEngine.ScaleMode.ScaleAndCrop;
                    card.Add(image);
                }
                else
                {
                    var placeholder = new Label(clue.Id);
                    placeholder.AddToClassList("evidence-card-placeholder");
                    card.Add(placeholder);
                }

                var label = new Label(clue.Title);
                label.AddToClassList("evidence-card-label");
                card.Add(label);

                var linkState = new Label();
                linkState.AddToClassList("evidence-card-state");
                card.Add(linkState);

                Action refreshState = () =>
                {
                    bool linked = isLinked != null && isLinked(captured.Id);
                    card.EnableInClassList("evidence-card--linked", linked);
                    linkState.text = linked ? "СВЯЗАНО" : string.Empty;
                };

                card.clicked += () =>
                {
                    toggleLink?.Invoke(captured.Id);
                    refreshState();
                };

                refreshState();
                evidenceList.Add(card);
            }

            evidenceOverlay.style.display = DisplayStyle.Flex;
            FadeIn(evidenceOverlay, 0.2f);
        }

        private void BackFromEvidence()
        {
            HideEvidence();
            Action back = evidenceBackAction;
            evidenceBackAction = null;
            evidenceSelected = null;
            back?.Invoke();
        }

        private void HideEvidence()
        {
            if (evidenceOverlay != null) evidenceOverlay.style.display = DisplayStyle.None;
        }

        public void CloseClueRevealForTests()
        {
            CloseClueReveal();
        }

        public void ShowThought(string text)
        {
            if (thoughtLabel == null || string.IsNullOrEmpty(text))
            {
                return;
            }

            thoughtLabel.text = text;
            thoughtLabel.style.display = DisplayStyle.Flex;
            FadeIn(thoughtLabel, 0.25f);
            Root.schedule.Execute(() => FadeOut(thoughtLabel, 0.35f, () => thoughtLabel.style.display = DisplayStyle.None))
                .StartingIn(2600);
        }

        public void ShowNotification(string title, string text, string iconId = "clue")
        {
            if (notificationToast == null || string.IsNullOrEmpty(text))
            {
                return;
            }

            if (notificationActive)
            {
                notificationQueue.Enqueue(new NotificationItem
                {
                    Title = title,
                    Text = text,
                    IconId = iconId
                });
                return;
            }

            notificationActive = true;
            PresentNotification(title, text, iconId);
        }

        private void PresentNotification(string title, string text, string iconId)
        {
            notificationVersion++;
            int version = notificationVersion;

            if (notificationIcon != null)
            {
                notificationIcon.Clear();
                notificationIcon.Add(CssIcons.Create(string.IsNullOrEmpty(iconId) ? "clue" : iconId));
            }

            if (notificationTitle != null) notificationTitle.text = title ?? string.Empty;
            if (notificationText != null) notificationText.text = text;

            notificationToast.style.display = DisplayStyle.Flex;
            notificationVisible = true;
            FadeIn(notificationToast, 0.18f);

            float visibleSeconds = Mathf.Clamp(3.6f + text.Length * 0.035f, 3.6f, 9f);

            Root.schedule.Execute(() =>
            {
                if (version != notificationVersion)
                {
                    return;
                }

                FadeOut(notificationToast, 0.3f, () =>
                {
                    if (version != notificationVersion)
                    {
                        return;
                    }

                    notificationToast.style.opacity = 0f;
                    notificationToast.style.display = DisplayStyle.None;
                    notificationVisible = false;
                    notificationActive = false;

                    if (notificationQueue.Count > 0)
                    {
                        NotificationItem next = notificationQueue.Dequeue();
                        notificationActive = true;
                        PresentNotification(next.Title, next.Text, next.IconId);
                    }
                });
            }).StartingIn(Mathf.RoundToInt(visibleSeconds * 1000f));
        }

        public void HideNotification()
        {
            notificationVersion++;
            notificationActive = false;
            notificationVisible = false;
            notificationQueue.Clear();
            if (notificationToast == null)
            {
                return;
            }

            notificationToast.style.opacity = 0f;
            notificationToast.style.display = DisplayStyle.None;
        }

        public bool NotificationVisibleForTests => notificationVisible;

        public string NotificationTextForTests => notificationText != null ? notificationText.text : string.Empty;

        private static void FadeIn(VisualElement element, float duration)
        {
            if (element == null) return;

            element.style.opacity = 0f;
            float startedAt = Time.realtimeSinceStartup;
            IVisualElementScheduledItem item = null;
            item = element.schedule.Execute(() =>
            {
                float t = Mathf.Clamp01((Time.realtimeSinceStartup - startedAt) / duration);
                element.style.opacity = t;
                if (t >= 1f) item?.Pause();
            }).Every(16);
        }

        private static void FadeOut(VisualElement element, float duration, Action onComplete)
        {
            if (element == null) return;

            float startedAt = Time.realtimeSinceStartup;
            IVisualElementScheduledItem item = null;
            item = element.schedule.Execute(() =>
            {
                float t = Mathf.Clamp01((Time.realtimeSinceStartup - startedAt) / duration);
                element.style.opacity = 1f - t;
                if (t >= 1f)
                {
                    item?.Pause();
                    onComplete?.Invoke();
                }
            }).Every(16);
        }

        public void CloseModalsForTests()
        {
            tutorialActive = false;
            tutorialFinished = null;
            clueRevealFinished = null;
            evidenceSelected = null;
            evidenceBackAction = null;
            HideTutorial();
            HideClueReveal();
            HideEvidence();
            HideNotification();
            if (thoughtLabel != null) thoughtLabel.style.display = DisplayStyle.None;
        }

        private static void StyleScrollbar(ScrollView scroll)
        {
            if (scroll == null) return;

            scroll.verticalScrollerVisibility = ScrollerVisibility.Auto;
            Scroller scroller = scroll.verticalScroller;
            if (scroller == null) return;

            scroller.style.width = 10f;
            scroller.style.backgroundColor = new Color(0.08f, 0.06f, 0.04f, 0.9f);

            VisualElement dragger = scroller.Q<VisualElement>("unity-dragger");
            if (dragger == null) dragger = scroller.Q<VisualElement>(className: "unity-scroller__dragger");
            if (dragger != null) dragger.style.backgroundColor = new Color(0.79f, 0.64f, 0.36f, 1f);

            VisualElement low = scroller.Q<VisualElement>("unity-low-button");
            if (low != null) low.style.display = DisplayStyle.None;
            VisualElement high = scroller.Q<VisualElement>("unity-high-button");
            if (high != null) high.style.display = DisplayStyle.None;
        }


    }
}
