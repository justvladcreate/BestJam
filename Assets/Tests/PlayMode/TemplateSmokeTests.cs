using System;
using System.Collections;
using System.IO;
using BestJam;
using BestJam.Game;
using BestJam.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace BestJam.Tests
{
    /// <summary>
    /// End-to-end editor PlayMode smoke tests.
    /// One run covers menu, settings, gameplay, pause, resume, scene return and screenshots.
    /// </summary>
    public sealed class TemplateSmokeTests
    {
        private const float LoadTimeout = 20f;

        private static string ScreenshotDirectory
        {
            get
            {
                string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
                return Path.Combine(projectRoot, "TestArtifacts", "Screenshots");
            }
        }

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            // Tests must be silent.
            AudioListener.pause = true;
            AudioListener.volume = 0f;
            Time.timeScale = 1f;
            Directory.CreateDirectory(ScreenshotDirectory);

            if (AppRoot.Instance != null)
            {
                UnityEngine.Object.Destroy(AppRoot.Instance.gameObject);
                yield return null;
            }

            AsyncOperation load = SceneManager.LoadSceneAsync("Bootstrap", LoadSceneMode.Single);
            Assert.IsNotNull(load, "Bootstrap scene is missing from Build Settings.");

            while (!load.isDone)
            {
                yield return null;
            }

            yield return WaitFor(
                () => AppRoot.Instance != null && AppRoot.Instance.UI != null && AppRoot.Instance.UI.IsInitialized,
                LoadTimeout,
                "AppRoot/AppUI did not initialize.");

            yield return WaitFor(
                () => !AppRoot.Instance.IsLoading && SceneManager.GetActiveScene().name == "MainMenu",
                LoadTimeout,
                "MainMenu did not load.");

            // AppSettings.Load can restore the volume; mute again after startup.
            AudioListener.pause = true;
            AudioListener.volume = 0f;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1f;
            AudioListener.volume = 0f;

            if (AppRoot.Instance != null)
            {
                UnityEngine.Object.Destroy(AppRoot.Instance.gameObject);
                yield return null;
            }
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            AudioListener.pause = false;
            AudioListener.volume = 1f;
            Time.timeScale = 1f;
        }

        [UnityTest]
        public IEnumerator Menu_IsVisible_AndUsesPixelFont()
        {
            AppUI ui = AppRoot.Instance.UI;

            Assert.IsTrue(ui.IsMainMenuVisible, "Main menu is not visible.");
            Assert.IsTrue(ui.HasGameFont, "Runtime pixel font was not created.");
            Assert.AreEqual(FilterMode.Bilinear, ui.GameFontFilter, "Game font atlas must use Bilinear filtering.");
            Assert.GreaterOrEqual(ui.PanelScale, 1f, "Panel scale must be a positive integer scale.");
            Assert.AreEqual(0f, AudioListener.volume, 0.0001f, "Tests must stay silent.");

            yield return Capture("01_MainMenu");
        }

        [UnityTest]
        public IEnumerator Settings_FromMenu_ReturnsToMenu()
        {
            AppRoot root = AppRoot.Instance;

            root.OpenSettings();
            yield return null;

            Assert.IsTrue(root.UI.IsSettingsVisible, "Settings screen is not visible.");
            Assert.IsFalse(root.UI.IsMainMenuVisible, "Main menu should be hidden while settings is open.");
            yield return Capture("02_Settings_FromMenu");

            root.CloseSettings();
            yield return null;

            Assert.IsFalse(root.UI.IsSettingsVisible, "Settings screen did not close.");
            Assert.IsTrue(root.UI.IsMainMenuVisible, "Main menu did not return.");
        }

        [UnityTest]
        public IEnumerator Gameplay_Pause_Resume_ReturnToMenu_WithScreenshots()
        {
            AppRoot root = AppRoot.Instance;

            root.StartGame();
            yield return WaitFor(
                () => !root.IsLoading && root.InGameplay && SceneManager.GetActiveScene().name == "Gameplay",
                LoadTimeout,
                "Gameplay scene did not load.");

            Assert.IsTrue(root.UI.IsGameVisible, "Game screen is not visible in gameplay.");
            Assert.IsNotNull(GameSession.Instance, "GameSession is missing.");
            Assert.IsTrue(GameSession.Instance.IsRunning, "GameSession did not start.");
            yield return Capture("03_Game_Intro");

            root.Pause();
            yield return null;

            Assert.IsTrue(root.IsPaused, "Pause did not set the paused state.");
            Assert.AreEqual(0f, Time.timeScale, 0.0001f, "Pause must set Time.timeScale to 0.");
            Assert.IsTrue(root.UI.IsPauseVisible, "Pause screen is not visible.");
            Assert.IsFalse(root.UI.IsGameVisible, "Game screen should be hidden while paused.");
            yield return Capture("04_Pause");

            root.OpenSettings();
            yield return null;

            Assert.IsTrue(root.UI.IsSettingsVisible, "Settings did not open from pause.");
            yield return Capture("05_Settings_FromPause");

            root.CloseSettings();
            yield return null;

            Assert.IsTrue(root.UI.IsPauseVisible, "Settings should return to pause.");
            Assert.IsTrue(root.IsPaused, "Game should stay paused after closing settings.");

            root.Resume();
            yield return null;

            Assert.IsFalse(root.IsPaused, "Resume did not clear the paused state.");
            Assert.AreEqual(1f, Time.timeScale, 0.0001f, "Resume must restore Time.timeScale.");
            Assert.IsTrue(root.UI.IsGameVisible, "Game screen did not return after resume.");

            root.RequestMainMenu();
            yield return WaitFor(
                () => !root.IsLoading && !root.InGameplay && SceneManager.GetActiveScene().name == "MainMenu",
                LoadTimeout,
                "MainMenu did not load after returning from gameplay.");

            Assert.IsTrue(root.UI.IsMainMenuVisible, "Main menu is not visible after returning.");
        }

        [UnityTest]
        public IEnumerator Game_IntroAndJournal_WithScreenshots()
        {
            AppRoot root = AppRoot.Instance;
            root.StartGame();
            yield return WaitFor(
                () => !root.IsLoading && root.InGameplay && SceneManager.GetActiveScene().name == "Gameplay",
                LoadTimeout,
                "Gameplay scene did not load.");

            GameSession session = GameSession.Instance;
            Assert.IsNotNull(session, "GameSession is missing.");

            session.SkipIntroForTests();
            yield return null;

            Assert.IsTrue(session.State.BodyFound, "Body was not discovered.");
            Assert.IsTrue(session.State.JournalUnlocked, "Journal was not unlocked.");
            yield return Capture("06_Office");

            session.OpenJournalForTests();
            yield return null;
            yield return Capture("07_Journal_Clues");

            session.CloseJournalForTests();
            yield return null;
        }

        [UnityTest]
        public IEnumerator Game_AllCluesAndInterviews_CorrectEnding()
        {
            AppRoot root = AppRoot.Instance;
            root.StartGame();
            yield return WaitFor(
                () => !root.IsLoading && root.InGameplay && SceneManager.GetActiveScene().name == "Gameplay",
                LoadTimeout,
                "Gameplay scene did not load.");

            GameSession session = GameSession.Instance;
            session.SkipIntroForTests();
            session.AddAllCluesForTests();
            session.CompleteInterviewsForTests();
            session.MarkAllPresentedForTests();
            yield return null;

            Assert.IsTrue(GameScreen.CanAccuse(session.State), "Accusation should be unlocked.");
            Assert.AreEqual(11, session.State.FoundMandatoryClues(), "Eleven mandatory clues are expected.");
            Assert.AreEqual(2, session.State.InvestigationStage, "All interviews and clues should reach stage 2.");

            session.OpenJournalForTests();
            yield return null;
            yield return Capture("08_Journal_Full");

            root.UI.Game.ShowJournalTabForTests("suspects");
            yield return Capture("19_Journal_Suspects");

            root.UI.Game.ShowJournalTabForTests("testimony");
            yield return Capture("20_Journal_Testimony");

            session.CloseJournalForTests();
            yield return null;

            session.OpenAccusationForTests();
            yield return null;
            yield return Capture("09_Accusation");

            session.AccuseForTests("elena");
            yield return null;

            Assert.IsTrue(session.IsEnded, "Correct accusation did not end the game.");
            Assert.AreEqual("elena", session.State.AccusedSuspectId, "Wrong accused suspect.");
            yield return Capture("10_Ending_Dialogue");

            int guard = 0;
            while (session.HasDialogueForTests && session.CurrentSpeakerForTests != "Марк" && guard < 40)
            {
                session.AdvanceForTests();
                guard++;
                yield return null;
            }

            yield return Capture("10_Ending_Reveal");

            for (int i = 0; i < 4 && session.HasDialogueForTests; i++)
            {
                session.AdvanceForTests();
                yield return null;
            }

            yield return Capture("10c_Ending_Name");

            if (session.HasDialogueForTests)
            {
                session.AdvanceForTests();
                yield return null;
            }

            yield return Capture("10d_Ending_Realization");

            guard = 0;
            while (session.HasDialogueForTests &&
                   (session.CurrentLineTextForTests == null || !session.CurrentLineTextForTests.Contains("Я знала")) &&
                   guard < 20)
            {
                session.AdvanceForTests();
                guard++;
                yield return null;
            }

            yield return Capture("10e_Ending_Knew");

            guard = 0;
            while (session.HasDialogueForTests && guard < 40)
            {
                session.AdvanceForTests();
                guard++;
                yield return null;
            }

            yield return Capture("10b_Ending_Card");
        }

        [UnityTest]
        public IEnumerator Game_DialogueTopics_WithScreenshots()
        {
            AppRoot root = AppRoot.Instance;
            root.StartGame();
            yield return WaitFor(
                () => !root.IsLoading && root.InGameplay && SceneManager.GetActiveScene().name == "Gameplay",
                LoadTimeout,
                "Gameplay scene did not load.");

            GameSession session = GameSession.Instance;
            session.SkipIntroForTests();
            yield return null;

            Assert.IsTrue(session.State.BodyFound, "Body should be discovered for this test.");
            Assert.IsTrue(session.State.JournalUnlocked, "Journal should be unlocked for this test.");

            for (int c = 0; c < GameContent.Characters.Length; c++)
            {
                Assert.AreEqual(3, session.VisibleTopicCountForTests(GameContent.Characters[c].Id),
                    "Every suspect should start with the same number of topics.");
            }

            session.TravelForTests("living");
            yield return null;
            yield return Capture("28_Character_Panel");

            session.TravelForTests("library");
            yield return null;
            yield return Capture("29_Library");

            session.TravelForTests("garden");
            yield return null;
            yield return Capture("30_Garden");

            session.TravelForTests("living");
            yield return null;

            session.TalkForTests("gleb");
            yield return null;
            yield return AdvanceUntilChoices(session);
            yield return Capture("12_Dialogue_Topics");

            session.ChooseForTests(0); // relationship
            yield return null;
            yield return Capture("14_Gleb_Dialogue");
            yield return AdvanceUntilChoices(session);

            session.ChooseForTests(1); // alibi
            yield return null;
            yield return AdvanceUntilChoices(session);

            session.ChooseForTests(2); // last meeting
            yield return null;
            yield return AdvanceUntilChoices(session);

            Assert.IsTrue(session.State.IsInterviewed("gleb"), "Three topics should mark Gleb as interviewed.");
            yield return Capture("21_Topics_Done");

            session.ChooseForTests(3); // present evidence
            yield return null;
            yield return Capture("18_EvidenceBoard");

            for (int c = 0; c < GameContent.Characters.Length; c++)
            {
                for (int clue = 0; clue < GameContent.Clues.Length; clue++)
                {
                    EvidenceResponse response = GameContent.GetEvidenceResponse(
                        GameContent.Characters[c].Id,
                        GameContent.Clues[clue].Id);
                    Assert.IsNotNull(response, "Missing reaction for " + GameContent.Characters[c].Id + " / " + GameContent.Clues[clue].Id);
                }
            }

            root.UI.Game.CloseModalsForTests();
            yield return null;
        }

        private static IEnumerator AdvanceUntilChoices(GameSession session)
        {
            int guard = 0;
            while (!session.HasChoicesForTests && session.HasDialogueForTests && guard < 24)
            {
                session.AdvanceForTests();
                guard++;
                yield return null;
            }

            yield return null;
        }

        [UnityTest]
        public IEnumerator Game_CrossCharacterHint_UnlocksTopic()
        {
            AppRoot root = AppRoot.Instance;
            root.StartGame();
            yield return WaitFor(
                () => !root.IsLoading && root.InGameplay && SceneManager.GetActiveScene().name == "Gameplay",
                LoadTimeout,
                "Gameplay scene did not load.");

            GameSession session = GameSession.Instance;
            session.SkipIntroForTests();
            yield return null;

            session.TravelForTests("living");
            yield return null;

            session.TalkForTests("nina");
            yield return null;
            yield return AdvanceUntilChoices(session);

            session.ChooseForTests(1); // alibi
            yield return null;
            yield return AdvanceUntilChoices(session);

            Assert.IsTrue(session.IsTopicAvailableForTests("gleb", "library"),
                "Nina's mention of footsteps should unlock Gleb's library topic.");
            Assert.AreEqual(3, session.VisibleTopicCountForTests("elena"),
                "Unlock should target only the mentioned character.");

            float startedAt = Time.realtimeSinceStartup;
            while (!root.UI.Game.NotificationTextForTests.Contains("Глеб Рудин"))
            {
                if (Time.realtimeSinceStartup - startedAt > 20f)
                {
                    Assert.Fail("New-topic notification did not appear in the queue.");
                }

                yield return null;
            }

            yield return Capture("22b_Unlocked_Topic_Notification");
            root.UI.Game.HideNotification();

            session.ChooseForTests(4); // end conversation
            yield return null;

            session.TalkForTests("gleb");
            yield return null;
            yield return AdvanceUntilChoices(session);

            Assert.AreEqual(4, session.VisibleTopicCountForTests("gleb"),
                "Gleb should now have an extra topic option.");
            yield return Capture("22_Unlocked_Topic");

            session.ChooseForTests(5); // end conversation
            yield return null;
        }

        [UnityTest]
        public IEnumerator Game_Opening_StartsInLivingWithTutorial()
        {
            AppRoot root = AppRoot.Instance;
            root.StartGame();
            yield return WaitFor(
                () => !root.IsLoading && root.InGameplay && SceneManager.GetActiveScene().name == "Gameplay",
                LoadTimeout,
                "Gameplay scene did not load.");

            GameSession session = GameSession.Instance;
            Assert.IsTrue(root.UI.Game.IsCaseIntroVisible, "Case intro should be visible on game start.");

            root.UI.Game.AdvanceTutorialForTests();
            yield return null;

            int guard = 0;
            while (session.HasDialogueForTests && guard < 40)
            {
                session.AdvanceForTests();
                guard++;
                yield return null;
            }

            yield return null;

            Assert.AreEqual("living", session.State.CurrentLocationId, "The opening should move the player to the living room.");
            Assert.IsTrue(root.UI.Game.IsTutorialVisible, "The tutorial should start right after the living-room scene.");
            yield return Capture("27_Opening_Tutorial");

            root.UI.Game.CloseModalsForTests();
            yield return null;
        }

        [UnityTest]
        public IEnumerator Game_JournalBeforeBody_HidesVerdict()
        {
            AppRoot root = AppRoot.Instance;
            root.StartGame();
            yield return WaitFor(
                () => !root.IsLoading && root.InGameplay && SceneManager.GetActiveScene().name == "Gameplay",
                LoadTimeout,
                "Gameplay scene did not load.");

            GameSession session = GameSession.Instance;
            Assert.IsTrue(session.State.JournalUnlocked, "Journal should be available from the start.");
            Assert.IsFalse(session.State.BodyFound, "Body should not be found at this point.");

            root.UI.Game.CloseModalsForTests();
            root.UI.Game.ShowJournal(session.State);
            yield return null;
            yield return Capture("23_Journal_Empty");

            Assert.IsFalse(root.UI.Game.IsVerdictButtonVisible,
                "Verdict button must stay hidden until the body is found.");

            session.CloseJournalForTests();
            yield return null;
        }

        [UnityTest]
        public IEnumerator Game_IntroTutorialAndClueReveal_WithScreenshots()
        {
            AppRoot root = AppRoot.Instance;
            root.StartGame();
            yield return WaitFor(
                () => !root.IsLoading && root.InGameplay && SceneManager.GetActiveScene().name == "Gameplay",
                LoadTimeout,
                "Gameplay scene did not load.");

            GameSession session = GameSession.Instance;
            Assert.IsTrue(root.UI.Game.IsCaseIntroVisible, "Case intro should be visible on game start.");
            yield return Capture("15_CaseIntro");

            session.SkipIntroForTests();
            yield return null;

            session.TravelForTests("living");
            yield return null;

            root.UI.Game.ShowTutorial(null);
            yield return null;
            yield return Capture("16_UiTutorial");

            root.UI.Game.AdvanceTutorialForTests();
            yield return null;
            yield return Capture("25_Tutorial_Inspect");

            root.UI.Game.AdvanceTutorialForTests();
            yield return null;
            yield return Capture("26_Tutorial_Characters");

            root.UI.Game.AdvanceTutorialForTests();
            yield return null;
            yield return Capture("24_Tutorial_Verdict");

            root.UI.Game.CloseModalsForTests();

            root.UI.Game.ShowClueReveal(GameContent.GetClue("CL_03"), null);
            yield return null;
            yield return Capture("17_ClueReveal");
            root.UI.Game.CloseModalsForTests();
        }

        [UnityTest]
        public IEnumerator Game_WrongAccusation_Ending()
        {
            AppRoot root = AppRoot.Instance;
            root.StartGame();
            yield return WaitFor(
                () => !root.IsLoading && root.InGameplay && SceneManager.GetActiveScene().name == "Gameplay",
                LoadTimeout,
                "Gameplay scene did not load.");

            GameSession session = GameSession.Instance;
            session.SkipIntroForTests();
            session.AddAllCluesForTests();
            session.CompleteInterviewsForTests();
            session.MarkAllPresentedForTests();
            yield return null;

            session.AccuseForTests("gleb");
            yield return null;

            Assert.IsTrue(session.IsEnded, "Wrong accusation did not end the game.");
            Assert.AreEqual("gleb", session.State.AccusedSuspectId, "Wrong accused suspect.");
            yield return Capture("11_Ending_Wrong");

            int guard = 0;
            while (session.HasDialogueForTests && guard < 40)
            {
                session.AdvanceForTests();
                guard++;
                yield return null;
            }

            yield return Capture("11b_Ending_Wrong_Card");
        }

        [UnityTest]
        public IEnumerator Game_JournalNotification_AppearsAndFades()
        {
            AppRoot root = AppRoot.Instance;
            root.StartGame();
            yield return WaitFor(
                () => !root.IsLoading && root.InGameplay && SceneManager.GetActiveScene().name == "Gameplay",
                LoadTimeout,
                "Gameplay scene did not load.");

            GameSession session = GameSession.Instance;
            session.SkipIntroForTests();
            yield return null;

            GameScreen screen = root.UI.Game;
            const string notificationText =
                "Журнал: мастер-ключ выдан Е. Р. в 20:39 и не возвращён. Откройте журнал → «Противоречия».";
            screen.ShowNotification("ПРОТИВОРЕЧИЕ В ПОКАЗАНИЯХ", notificationText, "verdict");
            yield return null;
            yield return null;

            Assert.IsTrue(screen.NotificationVisibleForTests, "Journal notification should be visible.");
            Assert.AreEqual(notificationText, screen.NotificationTextForTests, "Journal notification text mismatch.");
            yield return Capture("31_Journal_Notification");

            yield return WaitFor(() => !screen.NotificationVisibleForTests, 12f,
                "Journal notification should hide itself.");
        }

        [UnityTest]
        public IEnumerator Game_ContradictionUnlock_ShowsNotification()
        {
            AppRoot root = AppRoot.Instance;
            root.StartGame();
            yield return WaitFor(
                () => !root.IsLoading && root.InGameplay && SceneManager.GetActiveScene().name == "Gameplay",
                LoadTimeout,
                "Gameplay scene did not load.");

            GameSession session = GameSession.Instance;
            session.SkipIntroForTests();
            session.CompleteInterviewsForTests();
            session.AddAllCluesForTests();
            yield return null;

            session.TravelForTests("living");
            yield return null;

            session.TalkForTests("elena");
            yield return null;
            yield return AdvanceUntilChoices(session);

            session.PresentEvidenceForTests("CL_08");
            yield return null;
            yield return AdvanceUntilChoices(session);

            Assert.IsTrue(session.State.HasEstablishedContradiction("elena_key"),
                "Presenting the key log to Elena should establish the master-key contradiction.");
            Assert.IsTrue(root.UI.Game.NotificationVisibleForTests,
                "Unlocking a contradiction should show a journal notification.");

            float startedAt = Time.realtimeSinceStartup;
            while (!root.UI.Game.NotificationTextForTests.Contains("Противоречия"))
            {
                if (Time.realtimeSinceStartup - startedAt > 14f)
                {
                    Assert.Fail("Contradiction notification did not appear in the queue.");
                }

                yield return null;
            }

            Assert.IsTrue(root.UI.Game.NotificationVisibleForTests,
                "Contradiction notification should be visible.");
            yield return Capture("32_Contradiction_Notification");

            root.UI.Game.HideNotification();
        }

        [UnityTest]
        public IEnumerator Game_Storage_MannequinThenBody_WithScreenshots()
        {
            AppRoot root = AppRoot.Instance;
            root.StartGame();
            yield return WaitFor(
                () => !root.IsLoading && root.InGameplay && SceneManager.GetActiveScene().name == "Gameplay",
                LoadTimeout,
                "Gameplay scene did not load.");

            GameSession session = GameSession.Instance;
            session.StartInvestigationForTests();
            session.CompleteInterviewsForTests();
            yield return null;

            session.InspectForTests("office_blood");
            yield return null;
            yield return AdvanceUntilChoices(session);
            root.UI.Game.CloseClueRevealForTests();
            yield return null;

            Assert.IsTrue(session.State.HasClue("CL_01"), "Blood trail should be found first.");
            session.InspectForTests("office_door");
            yield return null;
            yield return AdvanceUntilChoices(session);

            session.State.AddClue("CL_08");
            session.PlayTopicForTests("elena", "key");
            yield return null;
            yield return AdvanceUntilChoices(session);

            session.PlayTopicForTests("elena", GameContent.StorageDoorTopicId);
            yield return null;
            yield return Capture("32b_Elena_Key_Handover");
            yield return AdvanceUntilChoices(session);
            Assert.AreEqual("storage", session.State.CurrentLocationId, "Elena's key topic should lead to storage.");

            Assert.AreEqual(1, root.UI.Game.VisibleHotspotCountForTests,
                "Only the mannequin should be available at first.");
            Assert.AreEqual("BG_06_A", root.UI.Game.BackgroundIdForTests,
                "The storage must start on the normal background.");
            yield return Capture("33a_Storage_Mannequin_Only");

            session.InspectForTests("storage_hangers");
            yield return null;
            Assert.IsFalse(session.State.HasInspected("storage", "storage_hangers"),
                "Hangers must stay hidden until the mannequin is moved.");
            Assert.IsFalse(session.State.BodyFound, "Body must not be revealed before the mannequin is inspected.");

            session.InspectForTests("storage_mannequin");
            yield return null;
            yield return AdvanceUntilChoices(session);
            Assert.IsTrue(session.State.HasClue("CL_12"), "Mannequin clue should be recorded.");
            Assert.IsTrue(session.State.HasInspected("storage", "storage_mannequin"),
                "Mannequin hotspot should be marked as inspected.");
            Assert.IsTrue(session.IsTopicAvailableForTests("gleb", "storage"),
                "The cufflink on the mannequin should unlock Gleb's storage question.");
            yield return Capture("33_Mannequin_Clue");
            root.UI.Game.CloseClueRevealForTests();
            yield return null;

            Assert.AreEqual(1, root.UI.Game.VisibleHotspotCountForTests,
                "Only the hangers should remain after the mannequin is moved.");
            Assert.AreEqual("BG_06_A", root.UI.Game.BackgroundIdForTests);
            yield return Capture("33b_Storage_Hangers_Only");

            session.InspectForTests("storage_hangers");
            yield return null;
            yield return AdvanceUntilChoices(session);
            Assert.IsFalse(session.State.BodyFound, "Hangers must reveal only the transport cover.");
            Assert.AreEqual(1, root.UI.Game.VisibleHotspotCountForTests,
                "Only the transport cover should remain after the hangers are moved.");
            yield return Capture("33c_Storage_Cover_Only");

            session.InspectForTests("storage_cover");
            yield return null;
            yield return Capture("34_Body_Discovery");
            yield return AdvanceUntilChoices(session);
            yield return null;

            Assert.IsTrue(session.State.BodyFound, "Body should be discovered after opening the cover.");
            Assert.AreEqual("BG_06_B", root.UI.Game.BackgroundIdForTests,
                "The storage background must switch to the body after the cover is opened.");
            Assert.AreEqual(1, root.UI.Game.VisibleHotspotCountForTests,
                "Only the body should remain inspectable after discovery.");
            yield return Capture("35_Body_Clue");
            root.UI.Game.CloseClueRevealForTests();
            yield return null;
        }

        [UnityTest]
        public IEnumerator Game_DoorVariantHiddenBeforeReason()
        {
            AppRoot root = AppRoot.Instance;
            root.StartGame();
            yield return WaitFor(
                () => !root.IsLoading && root.InGameplay && SceneManager.GetActiveScene().name == "Gameplay",
                LoadTimeout,
                "Gameplay scene did not load.");

            GameSession session = GameSession.Instance;
            session.StartInvestigationForTests();
            yield return null;

            Assert.IsFalse(session.IsTopicAvailableForTests("elena", GameContent.StorageDoorTopicId),
                "The key request must not appear before the detective knows about the master key.");
            Assert.IsFalse(session.State.ServiceDoorOpened);
            Assert.AreEqual("office", session.State.CurrentLocationId);
        }

        [UnityTest]
        public IEnumerator Game_NoClueHotspot_MarkedInspected()
        {
            AppRoot root = AppRoot.Instance;
            root.StartGame();
            yield return WaitFor(
                () => !root.IsLoading && root.InGameplay && SceneManager.GetActiveScene().name == "Gameplay",
                LoadTimeout,
                "Gameplay scene did not load.");

            GameSession session = GameSession.Instance;
            session.StartInvestigationForTests();
            yield return null;

            session.TravelForTests("garden");
            yield return null;
            session.InspectForTests("garden_butt");
            yield return null;
            yield return AdvanceUntilChoices(session);

            Assert.IsTrue(session.State.HasInspected("garden", "garden_butt"),
                "Atmospheric hotspot should be marked as inspected.");
            yield return Capture("36_Garden_Inspected");
        }

        [UnityTest]
        public IEnumerator Game_JournalCanOpenDuringInterrogation()
        {
            AppRoot root = AppRoot.Instance;
            root.StartGame();
            yield return WaitFor(
                () => !root.IsLoading && root.InGameplay && SceneManager.GetActiveScene().name == "Gameplay",
                LoadTimeout,
                "Gameplay scene did not load.");

            GameSession session = GameSession.Instance;
            session.SkipIntroForTests();
            session.TravelForTests("living");
            yield return null;

            session.TalkForTests("elena");
            yield return null;
            yield return AdvanceUntilChoices(session);

            Assert.IsTrue(session.HasChoicesForTests, "Interrogation choices should be open.");
            session.OpenJournalForTests();
            yield return null;

            Assert.IsTrue(root.UI.Game.JournalVisibleForTests, "Journal should open during an interrogation.");
            Assert.IsTrue(session.HasChoicesForTests, "Interrogation choices should survive opening the journal.");
            yield return Capture("37_Journal_During_Interrogation");

            session.CloseJournalForTests();
            yield return null;

            Assert.IsFalse(root.UI.Game.JournalVisibleForTests, "Journal should close.");
            Assert.IsTrue(session.HasChoicesForTests, "Interrogation choices should survive closing the journal.");
        }

        [UnityTest]
        public IEnumerator Game_RestartAfterEnding_RestoresTopbar()
        {
            AppRoot root = AppRoot.Instance;
            root.StartGame();
            yield return WaitFor(
                () => !root.IsLoading && root.InGameplay && SceneManager.GetActiveScene().name == "Gameplay",
                LoadTimeout,
                "Gameplay scene did not load.");

            GameSession session = GameSession.Instance;
            session.SkipIntroForTests();
            session.AddAllCluesForTests();
            session.CompleteInterviewsForTests();
            session.MarkAllPresentedForTests();
            yield return null;

            session.AccuseForTests("gleb");
            yield return null;

            int guard = 0;
            while (session.HasDialogueForTests && guard < 40)
            {
                session.AdvanceForTests();
                guard++;
                yield return null;
            }

            root.RequestMainMenu();
            yield return WaitFor(
                () => !root.IsLoading && SceneManager.GetActiveScene().name == "MainMenu",
                LoadTimeout,
                "Main menu did not load after the ending.");

            root.StartGame();
            yield return WaitFor(
                () => !root.IsLoading && root.InGameplay && SceneManager.GetActiveScene().name == "Gameplay",
                LoadTimeout,
                "Gameplay scene did not load on the second run.");

            GameSession secondSession = GameSession.Instance;
            secondSession.SkipIntroForTests();
            yield return null;

            Assert.IsTrue(root.UI.Game.TopbarVisibleForTests,
                "Topbar must be visible again after starting a new game.");
            Assert.GreaterOrEqual(root.UI.Game.LocationTabCountForTests, 6,
                "Location tabs must be available again after starting a new game.");
            yield return Capture("38_Second_Run_Topbar");
        }

        [UnityTest]
        public IEnumerator Game_EvidencePresentation_AddsTestimonyAndQuestion()
        {
            AppRoot root = AppRoot.Instance;
            root.StartGame();
            yield return WaitFor(
                () => !root.IsLoading && root.InGameplay && SceneManager.GetActiveScene().name == "Gameplay",
                LoadTimeout,
                "Gameplay scene did not load.");

            GameSession session = GameSession.Instance;
            session.SkipIntroForTests();
            session.State.AddClue("CL_14");
            session.TravelForTests("living");
            yield return null;

            session.TalkForTests("pavel");
            yield return null;
            yield return AdvanceUntilChoices(session);

            session.PresentEvidenceForTests("CL_14");
            yield return null;
            yield return AdvanceUntilChoices(session);

            string reaction = session.State.GetPresentedTestimony("pavel", "CL_14");
            Assert.IsTrue(reaction.Contains("Она звонила"),
                "Presenting the call log should make Pavel admit the call.");
            Assert.IsTrue(session.State.HasFact("pavel_call_confronted"),
                "Confronting Pavel with the call log should record the break.");
            Assert.IsFalse(session.IsTopicAvailableForTests("pavel", "call"),
                "After the break, Pavel's denial question must be gone.");
            Assert.IsTrue(session.IsTopicAvailableForTests("pavel", "call_after"),
                "After his admission, Pavel's evidence-only follow-up should open.");

            session.OpenJournalForTests();
            yield return null;
            root.UI.Game.ShowJournalTabForTests("testimony");
            yield return Capture("39_Evidence_Testimony");
            session.CloseJournalForTests();
        }

        [Test]
        public void Game_DoorRequiresActOneConditions()
        {
            var state = new GameState();
            state.CurrentAct = GameAct.Act1;
            state.AddClue("CL_01");
            state.MarkInspected("office", "office_door");

            CharacterTopic door = GameContent.GetTopic("elena", GameContent.StorageDoorTopicId);
            Assert.IsNotNull(door, "Elena's door topic must exist.");
            Assert.IsFalse(GameContent.CanOpenStorage(state), "Door must stay locked before three full interviews.");
            Assert.IsFalse(GameContent.IsTopicAvailable(state, "elena", door),
                "The key request must stay hidden until the detective knows about the master key.");

            for (int c = 0; c < 3; c++)
            {
                CharacterDefinition character = GameContent.Characters[c];
                for (int t = 0; t < GameContent.MainTopicIds.Length; t++)
                {
                    state.MarkTopic(character.Id, GameContent.MainTopicIds[t]);
                }

                state.SetInterviewed(character.Id, true);
            }

            Assert.IsTrue(GameContent.CanOpenStorage(state), "Three full interviews, CL_01 and door inspection must unlock base access.");
            Assert.IsFalse(GameContent.IsTopicAvailable(state, "elena", door),
                "Base access is not enough: the detective must first ask about the master key.");

            state.AddClue("CL_08");
            state.AddFact("elena_initials_confirmed", "test", SourceType.System);
            state.MarkTopic("elena", "key");
            Assert.IsTrue(GameContent.CanRequestStorageKey(state));
            Assert.IsTrue(GameContent.IsTopicAvailable(state, "elena", door),
                "After the key question, Elena must offer the master key.");
        }

        [Test]
        public void Game_VerdictC7_RequiresGroupsAndSourceTypes()
        {
            var state = new GameState();
            state.BodyPhase = BodyState.BodyFound;
            for (int c = 0; c < GameContent.Characters.Length; c++)
            {
                CharacterDefinition character = GameContent.Characters[c];
                for (int t = 0; t < GameContent.MainTopicIds.Length; t++)
                {
                    state.MarkTopic(character.Id, GameContent.MainTopicIds[t]);
                }

                state.SetInterviewed(character.Id, true);
            }

            Assert.IsFalse(GameContent.CanAccuse(state), "No contradictions must lock the verdict.");

            state.EstablishContradiction("nina_key");
            Assert.IsFalse(GameContent.CanAccuse(state), "One contradiction must lock the verdict.");

            state.EstablishContradiction("elena_key");
            Assert.AreEqual(2, GameContent.CountEstablishedGroups(state), "Two independent groups are present.");
            Assert.IsFalse(GameContent.CanAccuse(state), "Two documents of the same type must not satisfy C7 source diversity.");

            state.EstablishContradiction("gleb_corridor");
            Assert.IsTrue(GameContent.HasTwoSourceTypes(state), "Witness testimony must add a second source type.");
            Assert.IsTrue(GameContent.CanAccuse(state), "C7 must unlock after two groups and two source types.");
        }

        [Test]
        public void Game_FinalReveal_HidesRealNameUntilStop()
        {
            var state = new GameState();
            state.BodyPhase = BodyState.BodyFound;
            for (int i = 0; i < GameContent.Clues.Length; i++)
            {
                state.AddClue(GameContent.Clues[i].Id);
            }

            DialogueLine[] lines = GameContent.BuildCorrectEnding(state);
            int stopIndex = -1;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Text.Contains("СТОП! СНЯТО!"))
                {
                    stopIndex = i;
                    break;
                }
            }

            Assert.GreaterOrEqual(stopIndex, 0, "Correct ending must contain the film stop.");
            for (int i = 0; i < stopIndex; i++)
            {
                Assert.IsFalse(lines[i].Text.Contains("Андрей"),
                    "The real name must not appear before the film stop. Offending line: " + lines[i].Text);
            }

            bool knew = false;
            bool father = false;
            for (int i = stopIndex; i < lines.Length; i++)
            {
                if (lines[i].Text.Contains("Я знала"))
                {
                    knew = true;
                }

                if (lines[i].Text.Contains("Андрей был моим отцом"))
                {
                    father = true;
                }
            }

            Assert.IsTrue(knew, "The correct ending must reveal that Elena knew who Nina was.");
            Assert.IsTrue(father, "The correct ending must reveal Nina's real parentage.");
        }

        [Test]
        public void Game_PreFinaleDialogue_HasNoRealNameOrParentage()
        {
            for (int c = 0; c < GameContent.Characters.Length; c++)
            {
                CharacterDefinition character = GameContent.Characters[c];
                CharacterTopic[] topics = GameContent.GetTopics(character.Id);
                for (int t = 0; t < topics.Length; t++)
                {
                    CharacterTopic topic = topics[t];
                    Action<string> check = line =>
                    {
                        Assert.IsFalse(line.Contains("Андрей"),
                            "Pre-finale topic line contains the real name: " + character.Id + "/" + topic.Id + " -> " + line);
                        Assert.IsFalse(line.Contains("внебрач"),
                            "Pre-finale topic line spoils the parentage: " + character.Id + "/" + topic.Id + " -> " + line);
                    };

                    if (topic.DialogueLines != null)
                    {
                        for (int l = 0; l < topic.DialogueLines.Length; l++)
                        {
                            check(topic.DialogueLines[l].Text);
                        }
                    }

                    if (topic.Lines != null)
                    {
                        for (int l = 0; l < topic.Lines.Length; l++)
                        {
                            check(topic.Lines[l]);
                        }
                    }
                }
            }
        }

        [Test]
        public void Game_Dossier_DoesNotSpoilNina()
        {
            var state = new GameState();
            CharacterDefinition nina = GameContent.GetCharacter("nina");
            string motive = GameContent.GetDossierMotive(state, nina);

            Assert.AreEqual("Отношения с хозяином — подробности не установлены.", motive);
            Assert.IsFalse(motive.Contains("дочь"));
            Assert.IsFalse(motive.Contains("наслед"));

            state.AddFact("nina_mother_known");
            motive = GameContent.GetDossierMotive(state, nina);
            Assert.IsFalse(motive.Contains("дочь"), "Late personal grievance must not spoil the parentage.");
            Assert.IsFalse(motive.Contains("наслед"), "Late personal grievance must not spoil the inheritance angle.");
        }

        [Test]
        public void Game_ClueContextNote_AfterTestimony()
        {
            var state = new GameState();
            ClueDefinition cup = GameContent.GetClue("CL_03");

            Assert.IsFalse(GameContent.GetClueDescription(state, cup).Contains("Павел"));
            state.AddFact("pavel_tea_known");
            Assert.IsTrue(GameContent.GetClueDescription(state, cup).Contains("Павел сообщил"),
                "The cup card must gain a sourced context note after Pavel's testimony.");
        }

        [Test]
        public void Game_NinaMotherTopic_Gated()
        {
            var state = new GameState();
            state.BodyPhase = BodyState.BodyFound;
            CharacterTopic mother = GameContent.GetTopic("nina", GameContent.NinaMotherTopicId);

            Assert.IsNotNull(mother, "Nina's late mother topic must exist.");
            Assert.IsFalse(GameContent.IsTopicAvailable(state, "nina", mother),
                "The mother topic must be hidden before its conditions.");

            state.MarkTopic("nina", "relationship");
            state.MarkTopic("nina", "note");
            state.MarkTopic("nina", "keys");
            state.RaiseCharacterStage("nina", CharacterStage.Challenged);

            Assert.IsTrue(GameContent.IsTopicAvailable(state, "nina", mother),
                "The mother topic must open after body, relationship, note, keys and Challenged.");
        }

        [Test]
        public void Game_ElenaInitials_HasNoCameraLeak()
        {
            CharacterTopic initials = GameContent.GetTopic("elena", "initials");
            Assert.IsNotNull(initials);
            var texts = new System.Collections.Generic.List<string>();
            if (initials.Lines != null)
            {
                texts.AddRange(initials.Lines);
            }

            if (initials.DialogueLines != null)
            {
                for (int i = 0; i < initials.DialogueLines.Length; i++)
                {
                    texts.Add(initials.DialogueLines[i].Text);
                }
            }

            for (int i = 0; i < texts.Count; i++)
            {
                string line = texts[i].ToLowerInvariant();
                Assert.IsFalse(line.Contains("камер"), "Initials must not mention cameras: " + texts[i]);
                Assert.IsFalse(line.Contains("кнопк"), "Initials must not mention a button: " + texts[i]);
                Assert.IsFalse(line.Contains("планшет"), "Initials must not mention a tablet: " + texts[i]);
            }

            Assert.IsFalse(initials.UnlockHint.ToLowerInvariant().Contains("камер"));
        }

        [Test]
        public void Game_ElenaCamera_RequiresClueAndCameraContext()
        {
            var state = new GameState();
            state.Reset();
            state.CurrentAct = GameAct.Act3;
            state.AddClue("CL_07");
            state.AddFact("elena_initials_confirmed", "test", SourceType.System);
            CharacterTopic camera = GameContent.GetTopic("elena", "camera");

            Assert.IsNotNull(camera);
            Assert.IsFalse(GameContent.IsTopicAvailable(state, "elena", camera),
                "Camera topic must stay hidden without prior camera context.");

            state.MarkTopic("gleb", "library");
            Assert.IsTrue(GameContent.IsTopicAvailable(state, "elena", camera),
                "Camera topic must open after CL_07, initials and a camera source.");
        }

        [Test]
        public void Game_ElenaKey_RequiresCl08AndInitials()
        {
            var state = new GameState();
            state.Reset();
            state.CurrentAct = GameAct.Act3;
            state.AddClue("CL_08");
            CharacterTopic key = GameContent.GetTopic("elena", "key");

            Assert.IsNotNull(key);
            Assert.IsFalse(GameContent.IsTopicAvailable(state, "elena", key),
                "Key topic must wait for confirmed initials.");

            state.AddFact("elena_initials_confirmed", "test", SourceType.System);
            Assert.IsTrue(GameContent.IsTopicAvailable(state, "elena", key),
                "Key topic must open after CL_08 and confirmed initials.");
        }

        [Test]
        public void Game_NinaKeys_UsesOfficeKeyAndPavelAlibi()
        {
            CharacterTopic keys = GameContent.GetTopic("nina", "keys");
            Assert.IsNotNull(keys);
            Assert.IsNotNull(keys.UnlockFrom);
            Assert.Contains("pavel:alibi", keys.UnlockFrom);
            Assert.IsFalse(System.Array.IndexOf(keys.UnlockFrom, "pavel:last") >= 0,
                "Pavel's last meeting must not be the source of Nina's key topic.");
            Assert.IsTrue(keys.UnlockHint.Contains("ключом от кабинета"));
            Assert.IsFalse(keys.UnlockHint.ToLowerInvariant().Contains("мастер-ключ"));
        }

        [Test]
        public void Game_StorageHotspots_UseTransportCover()
        {
            LocationDefinition storage = GameContent.GetLocation("storage");
            Assert.IsNotNull(storage);

            HotspotDefinition mannequin = null;
            HotspotDefinition hangers = null;
            HotspotDefinition cover = null;
            for (int i = 0; i < storage.Hotspots.Length; i++)
            {
                switch (storage.Hotspots[i].Id)
                {
                    case "storage_mannequin": mannequin = storage.Hotspots[i]; break;
                    case "storage_hangers": hangers = storage.Hotspots[i]; break;
                    case "storage_cover": cover = storage.Hotspots[i]; break;
                }
            }

            Assert.IsNotNull(mannequin);
            Assert.IsNotNull(hangers);
            Assert.IsNotNull(cover);
            Assert.AreEqual("CL_12", mannequin.ClueId);
            Assert.IsTrue(mannequin.HideAfterInspected, "The mannequin must disappear after inspection.");
            Assert.AreEqual("storage_mannequin", hangers.HiddenUntilInspectedHotspotId,
                "Hangers must stay hidden until the mannequin is moved.");
            Assert.IsTrue(hangers.HideAfterInspected, "Hangers must disappear after they are moved.");
            Assert.IsFalse(hangers.RevealsBody, "Hangers must reveal the cover, not the body.");
            Assert.IsTrue(cover.RevealsBody, "The transport cover must trigger the body discovery.");
            Assert.AreEqual("storage_hangers", cover.HiddenUntilInspectedHotspotId);
            Assert.AreEqual("storage_hangers", cover.RequiresInspectedHotspotId);
            Assert.AreEqual("BG_06_A", storage.BackgroundId);
            Assert.AreEqual("BG_06_B", storage.BackgroundIdAfterBodyFound,
                "The storage must switch to the body background after discovery.");
        }

        [Test]
        public void Game_StorageHotspots_RevealInSequence()
        {
            var state = new GameState();
            state.Reset();
            LocationDefinition storage = GameContent.GetLocation("storage");
            HotspotDefinition mannequin = Array.Find(storage.Hotspots, h => h.Id == "storage_mannequin");
            HotspotDefinition hangers = Array.Find(storage.Hotspots, h => h.Id == "storage_hangers");
            HotspotDefinition cover = Array.Find(storage.Hotspots, h => h.Id == "storage_cover");
            HotspotDefinition body = Array.Find(storage.Hotspots, h => h.Id == "storage_body");

            Assert.IsTrue(GameContent.IsHotspotVisible(state, storage, mannequin));
            Assert.IsFalse(GameContent.IsHotspotVisible(state, storage, hangers));
            Assert.IsFalse(GameContent.IsHotspotVisible(state, storage, cover));
            Assert.IsFalse(GameContent.IsHotspotVisible(state, storage, body));

            state.MarkInspected("storage", "storage_mannequin");
            Assert.IsFalse(GameContent.IsHotspotVisible(state, storage, mannequin));
            Assert.IsTrue(GameContent.IsHotspotVisible(state, storage, hangers));
            Assert.IsFalse(GameContent.IsHotspotVisible(state, storage, cover));

            state.MarkInspected("storage", "storage_hangers");
            Assert.IsFalse(GameContent.IsHotspotVisible(state, storage, hangers));
            Assert.IsTrue(GameContent.IsHotspotVisible(state, storage, cover));

            state.BodyPhase = BodyState.BodyFound;
            Assert.IsFalse(GameContent.IsHotspotVisible(state, storage, cover));
            Assert.IsTrue(GameContent.IsHotspotVisible(state, storage, body));
        }

        [Test]
        public void Game_CrossCharacterTopics_Exist()
        {
            Assert.IsNotNull(GameContent.GetTopic("elena", "about_nina_mother"));
            Assert.IsNotNull(GameContent.GetTopic("gleb", "about_nina_mother"));
            Assert.IsNotNull(GameContent.GetTopic("pavel", "about_nina_mother"));
            Assert.IsNotNull(GameContent.GetTopic("nina", "confirm_pavel"));
            Assert.IsNotNull(GameContent.GetTopic("gleb", "corridor"));
            Assert.IsNotNull(GameContent.GetTopic("gleb", "about_finance"));
            Assert.IsNotNull(GameContent.GetTopic("pavel", "about_finance"));
        }

        [Test]
        public void Game_CrossCharacterFollowUps_UnlockAndCarrySources()
        {
            var state = new GameState();
            state.Reset();
            state.CurrentAct = GameAct.Act3;
            state.BodyPhase = BodyState.BodyFound;
            state.MarkTopic("nina", "relationship");
            state.MarkTopic("nina", "note");
            state.MarkTopic("nina", "keys");
            state.RaiseCharacterStage("nina", CharacterStage.Challenged);
            state.MarkTopic("pavel", "alibi");
            state.MarkTopic("elena", "finance");

            CharacterTopic mother = GameContent.GetTopic("nina", "mother");
            Assert.IsNotNull(mother);
            Assert.IsTrue(GameContent.IsTopicAvailable(state, "nina", mother),
                "Nina's mother topic must open after body, relationship, note, keys and Challenged.");

            state.MarkTopic("nina", "mother");

            Assert.IsTrue(GameContent.IsTopicAvailable(state, "elena", GameContent.GetTopic("elena", "about_nina_mother")),
                "Elena must be askable about Nina's mother.");
            Assert.IsTrue(GameContent.IsTopicAvailable(state, "gleb", GameContent.GetTopic("gleb", "about_nina_mother")),
                "Gleb must react to Nina's mother.");
            Assert.IsTrue(GameContent.IsTopicAvailable(state, "pavel", GameContent.GetTopic("pavel", "about_nina_mother")),
                "Pavel must have an optional reaction to Nina's mother.");
            Assert.IsTrue(GameContent.IsTopicAvailable(state, "nina", GameContent.GetTopic("nina", "confirm_pavel")),
                "Nina must be askable about Pavel's exit.");
            Assert.IsTrue(GameContent.IsTopicAvailable(state, "gleb", GameContent.GetTopic("gleb", "about_finance")),
                "Gleb must be askable about Elena's finances.");
            Assert.IsTrue(GameContent.IsTopicAvailable(state, "pavel", GameContent.GetTopic("pavel", "about_finance")),
                "Pavel must be askable about Elena's finances.");
        }

        [Test]
        public void Game_InitialCharacterHints_UnlockPromisedTopics()
        {
            var state = new GameState();
            state.Reset();

            state.MarkTopic("gleb", "relationship");
            Assert.IsTrue(GameContent.IsTopicAvailable(state, "pavel", GameContent.GetTopic("pavel", "debt")),
                "Gleb's hint about Pavel's debt must open Pavel's debt topic.");

            state.MarkTopic("nina", "relationship");
            Assert.IsTrue(GameContent.IsTopicAvailable(state, "nina", GameContent.GetTopic("nina", "keys")),
                "Nina's hint about another key must open her key topic.");

            state.MarkTopic("pavel", "relationship");
            Assert.IsTrue(GameContent.IsTopicAvailable(state, "pavel", GameContent.GetTopic("pavel", "elena")),
                "Pavel's hint about Elena must open his Elena topic.");

            state.AddClue("CL_14");
            Assert.IsTrue(GameContent.IsTopicAvailable(state, "pavel", GameContent.GetTopic("pavel", "call")),
                "The call log must open Pavel's call topic without forcing evidence presentation first.");
        }

        [Test]
        public void Game_EvidenceConfrontations_BreakInitialDenials()
        {
            EvidenceResponse debt = GameContent.GetEvidenceResponse("pavel", "CL_11");
            Assert.GreaterOrEqual(debt.Lines.Length, 3, "The debt confrontation must be a full scene.");
            Assert.AreEqual("pavel_debt_minimized", debt.ClaimId);
            Assert.AreEqual("pavel_debt_confronted", debt.GrantsFactId);

            EvidenceResponse call = GameContent.GetEvidenceResponse("pavel", "CL_14");
            Assert.GreaterOrEqual(call.Lines.Length, 3, "The call confrontation must be a full scene.");
            Assert.AreEqual("pavel_call_denial", call.ClaimId);
            Assert.AreEqual("pavel_call_confronted", call.GrantsFactId);

            EvidenceResponse key = GameContent.GetEvidenceResponse("nina", "CL_08");
            Assert.GreaterOrEqual(key.Lines.Length, 3, "Nina must break when shown the key log.");
            Assert.AreEqual("nina_key_denial", key.ClaimId);
            Assert.AreEqual("nina_key_confronted", key.GrantsFactId);
            Assert.AreEqual("keys", key.UnlocksTopicId);

            EvidenceResponse camera = GameContent.GetEvidenceResponse("elena", "CL_07");
            Assert.GreaterOrEqual(camera.Lines.Length, 3, "Elena must react to the camera log.");
            Assert.AreEqual("elena_camera_account_admitted", camera.GrantsFactId);

            CharacterTopic after = GameContent.GetTopic("pavel", "call_after");
            Assert.IsNotNull(after, "Pavel needs an evidence-only follow-up topic.");
            Assert.Contains("pavel_call_confronted", after.RequiredFactIds);
        }

        [Test]
        public void Game_PerLineSpeakers_AreExplicit()
        {
            CharacterTopic initials = GameContent.GetTopic("elena", "initials");
            Assert.IsNotNull(initials.DialogueLines);
            Assert.AreEqual("Детектив", initials.DialogueLines[0].Speaker);
            Assert.AreEqual("Елена", initials.DialogueLines[1].Speaker);

            CharacterTopic finance = GameContent.GetTopic("elena", "finance");
            Assert.IsNotNull(finance.DialogueLines);
            Assert.AreEqual("Детектив", finance.DialogueLines[0].Speaker);
            Assert.AreEqual("Елена", finance.DialogueLines[1].Speaker);

            CharacterTopic mother = GameContent.GetTopic("nina", "mother");
            Assert.IsNotNull(mother.DialogueLines);
            Assert.AreEqual("Детектив", mother.DialogueLines[0].Speaker);
            Assert.AreEqual("Нина", mother.DialogueLines[1].Speaker);

            CharacterTopic corridor = GameContent.GetTopic("gleb", "corridor");
            Assert.IsNotNull(corridor.DialogueLines);
            Assert.AreEqual("Детектив", corridor.DialogueLines[0].Speaker);
            Assert.AreEqual("Глеб", corridor.DialogueLines[1].Speaker);

            CharacterTopic confirmPavel = GameContent.GetTopic("nina", "confirm_pavel");
            Assert.IsNotNull(confirmPavel.DialogueLines);
            Assert.IsTrue(confirmPavel.DialogueLines[1].Text.Contains("до девяти"));
            Assert.IsFalse(confirmPavel.DialogueLines[1].Text.Contains("20:10"));
        }

        [Test]
        public void Game_ElenaAlibi_BodyLineIsConditional()
        {
            CharacterTopic alibi = GameContent.GetTopic("elena", "alibi");
            Assert.IsNotNull(alibi.DialogueLines);
            bool found = false;
            for (int i = 0; i < alibi.DialogueLines.Length; i++)
            {
                if (alibi.DialogueLines[i].Text.Contains("не знала, что вы там найдёте"))
                {
                    found = true;
                    Assert.IsNotNull(alibi.DialogueLines[i].RequiredFactIds);
                    Assert.Contains("body_found", alibi.DialogueLines[i].RequiredFactIds);
                }
            }

            Assert.IsTrue(found, "After-body alibi line must exist and be gated by body_found.");
        }

        [Test]
        public void GameAssets_AreAssigned()
        {
            GameAssets assets = Resources.Load<GameAssets>("GameAssets");
            Assert.IsNotNull(assets, "GameAssets is missing from Resources.");

            for (int i = 0; i < GameContent.AllBackgroundIds.Length; i++)
            {
                Assert.IsNotNull(assets.GetBackground(GameContent.AllBackgroundIds[i]),
                    "Missing background: " + GameContent.AllBackgroundIds[i]);
            }

            for (int i = 0; i < GameContent.Characters.Length; i++)
            {
                Assert.IsNotNull(assets.GetPortrait(GameContent.Characters[i].Id, "neutral"),
                    "Missing portrait: " + GameContent.Characters[i].Id);
            }

            for (int i = 0; i < GameContent.Clues.Length; i++)
            {
                if (GameContent.Clues[i].Mandatory)
                {
                    Assert.IsNotNull(assets.GetClueIcon(GameContent.Clues[i].Id),
                        "Missing mandatory clue icon: " + GameContent.Clues[i].Id);
                }
            }
        }

        [Test]
        public void GameAudioLibrary_IsAssigned()
        {
            GameAudioLibrary library = Resources.Load<GameAudioLibrary>("GameAudioLibrary");
            Assert.IsNotNull(library, "GameAudioLibrary is missing from Resources.");

            for (int i = 0; i < GameContent.AllMusicIds.Length; i++)
            {
                Assert.IsNotNull(library.GetMusic(GameContent.AllMusicIds[i]),
                    "Missing music: " + GameContent.AllMusicIds[i]);
            }

            for (int i = 0; i < GameContent.AllAmbienceIds.Length; i++)
            {
                Assert.IsNotNull(library.GetAmbience(GameContent.AllAmbienceIds[i]),
                    "Missing ambience: " + GameContent.AllAmbienceIds[i]);
            }

            for (int i = 0; i < GameContent.AllSfxIds.Length; i++)
            {
                Assert.IsNotNull(library.GetSfx(GameContent.AllSfxIds[i]),
                    "Missing SFX: " + GameContent.AllSfxIds[i]);
            }

            for (int i = 0; i < GameContent.AllVoiceIds.Length; i++)
            {
                Assert.IsNotNull(library.GetVoice(GameContent.AllVoiceIds[i]),
                    "Missing voice: " + GameContent.AllVoiceIds[i]);
            }
        }

        [Test]
        public void PauseAction_IsConfigured()
        {
            InputActionAsset actions = InputSystem.actions;
            Assert.IsNotNull(actions, "Project-wide Input System actions are missing.");

            InputAction pause = actions.FindAction("Player/Pause", false);
            Assert.IsNotNull(pause, "Player/Pause action is missing.");

            bool hasEscape = false;
            bool hasGamepadStart = false;

            foreach (InputBinding binding in pause.bindings)
            {
                if (binding.path == "<Keyboard>/escape")
                {
                    hasEscape = true;
                }
                else if (binding.path == "<Gamepad>/start")
                {
                    hasGamepadStart = true;
                }
            }

            Assert.IsTrue(hasEscape, "Pause is not bound to Escape.");
            Assert.IsTrue(hasGamepadStart, "Pause is not bound to gamepad Start.");
        }

        [Test]
        public void AppSettings_ClampValues()
        {
            AppSettings settings = AppRoot.Instance.Settings;
            Assert.IsNotNull(settings, "AppSettings is missing.");

            float master = settings.MasterVolume;
            float music = settings.MusicVolume;
            float sfx = settings.SfxVolume;
            float renderScale = settings.RenderScale;
            bool vsync = settings.VSync;

            try
            {
                settings.SetMasterVolume(2f);
                Assert.AreEqual(1f, settings.MasterVolume, 0.0001f);

                settings.SetMasterVolume(-1f);
                Assert.AreEqual(0f, settings.MasterVolume, 0.0001f);

                settings.SetMusicVolume(-0.5f);
                Assert.AreEqual(0f, settings.MusicVolume, 0.0001f);

                settings.SetSfxVolume(1.5f);
                Assert.AreEqual(1f, settings.SfxVolume, 0.0001f);

                settings.SetRenderScale(0.1f);
                Assert.AreEqual(0.5f, settings.RenderScale, 0.0001f);

                settings.SetRenderScale(2f);
                Assert.AreEqual(1f, settings.RenderScale, 0.0001f);

                settings.SetVSync(!vsync);
                Assert.AreEqual(!vsync, settings.VSync);
            }
            finally
            {
                settings.SetMasterVolume(master);
                settings.SetMusicVolume(music);
                settings.SetSfxVolume(sfx);
                settings.SetRenderScale(renderScale);
                settings.SetVSync(vsync);
                settings.Save();

                AudioListener.volume = 0f;
                Time.timeScale = 1f;
            }
        }

        private static IEnumerator WaitFor(Func<bool> condition, float timeout, string failureMessage)
        {
            float startedAt = Time.realtimeSinceStartup;

            while (!condition())
            {
                if (Time.realtimeSinceStartup - startedAt > timeout)
                {
                    Assert.Fail(failureMessage);
                }

                yield return null;
            }
        }

        private static IEnumerator Capture(string fileName)
        {
            Directory.CreateDirectory(ScreenshotDirectory);

            AppUI ui = AppRoot.Instance.UI;
            PanelSettings panelSettings = ui.PanelSettingsAsset;
            RenderTexture previousTarget = panelSettings.targetTexture;
            bool previousClear = panelSettings.clearColor;
            Color previousClearColor = panelSettings.colorClearValue;
            float previousScale = panelSettings.scale;

            const int width = 1920;
            const int height = 1080;
            var renderTexture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            renderTexture.Create();

            panelSettings.targetTexture = renderTexture;
            panelSettings.clearColor = true;
            panelSettings.colorClearValue = new Color(0.024f, 0.035f, 0.055f, 1f);
            panelSettings.scale = 1.125f;

            // Let fades and layout settle before capturing.
            yield return new WaitForSecondsRealtime(0.4f);

            // Wait for UI Toolkit to render into the RenderTexture.
            yield return null;
            yield return null;

            RenderTexture.active = renderTexture;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            texture.Apply();
            RenderTexture.active = null;

            panelSettings.targetTexture = previousTarget;
            panelSettings.clearColor = previousClear;
            panelSettings.colorClearValue = previousClearColor;
            panelSettings.scale = previousScale;

            string path = Path.Combine(ScreenshotDirectory, fileName + ".png");
            byte[] png = texture.EncodeToPNG();
            UnityEngine.Object.Destroy(texture);
            renderTexture.Release();
            UnityEngine.Object.Destroy(renderTexture);
            File.WriteAllBytes(path, png);

            Assert.IsTrue(File.Exists(path), "Screenshot was not created: " + path);
            Debug.Log("[Test] Screenshot: " + path);
        }
    }
}
