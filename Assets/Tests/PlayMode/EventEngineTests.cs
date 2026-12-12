using BestJam.Game;
using BestJam.Game.Knowledge;
using NUnit.Framework;

namespace BestJam.Tests
{
    /// <summary>
    /// Unit tests for the event-sourced knowledge engine from GDD v2.8.
    /// These tests do not need a scene or the UI.
    /// </summary>
    public sealed class EventEngineTests
    {
        [Test]
        public void Engine_StartSession_SeedsWorldTruthButNotDetectiveKnowledge()
        {
            var engine = new EventEngine();
            engine.StartSession();

            Assert.IsTrue(engine.Knowledge.WorldTruthHasFact(KnowledgeSeed.ElenaKilledAndrey));
            Assert.IsTrue(engine.Knowledge.WorldTruthHasFact(KnowledgeSeed.NinaIsAndreyDaughter));
            Assert.IsTrue(engine.Knowledge.WorldTruthHasFact(KnowledgeSeed.ElenaKnowsNinaParentage));
            Assert.IsTrue(engine.Knowledge.FilmScriptHasFact(KnowledgeSeed.FilmNinaHousekeeperOnly));

            Assert.IsFalse(engine.Knowledge.DetectiveHasFact(KnowledgeSeed.ElenaKilledAndrey),
                "World truth must not leak into detective knowledge.");
            Assert.IsFalse(engine.Knowledge.DetectiveHasFact(KnowledgeSeed.NinaIsAndreyDaughter),
                "Nina's parentage must stay hidden until FinalReveal.");
            Assert.AreEqual(1, engine.Store.Count, "Only the session-start event must be stored.");
            Assert.AreEqual(0, engine.Store.Events[0].Sequence);
        }

        [Test]
        public void Engine_EvidenceDiscovery_AddsObservationButNotConclusion()
        {
            var engine = new EventEngine();
            engine.StartSession();

            engine.RecordEvidenceFound(
                "CL_08",
                SourceType.Log,
                new[] { "master_key_er_2039", "office_key_nb_2047_2108", "master_key_not_returned" },
                GameAct.Act1);

            Assert.IsTrue(engine.Knowledge.DetectiveHasFact("master_key_er_2039"));
            Assert.IsTrue(engine.Knowledge.DetectiveHasFact("office_key_nb_2047_2108"));
            Assert.IsTrue(engine.Knowledge.PlayerHasSeen("master_key_er_2039"));

            Assert.IsFalse(engine.Knowledge.DetectiveHasFact("elena_initials_confirmed"),
                "Finding the key log must not identify E.R. automatically.");
            Assert.IsFalse(engine.Knowledge.DetectiveHasFact(KnowledgeSeed.NinaIsAndreyDaughter),
                "Evidence discovery must not reveal world truth.");
            Assert.IsFalse(engine.Knowledge.CharacterHasFact("elena", "master_key_er_2039"),
                "Evidence in the detective's hands must not become Elena's knowledge automatically.");

            FactRecord record = engine.Knowledge.GetFactRecords("master_key_er_2039")[0];
            Assert.AreEqual(SourceType.Log, record.SourceType);
            Assert.AreEqual("CL_08", record.SourceId);
            Assert.AreEqual(FactConfidence.Documented, record.Confidence);
        }

        [Test]
        public void Engine_TopicAsked_RecordsClaimAndCharacterKnowledge()
        {
            var engine = new EventEngine();
            engine.StartSession();

            EventResult result = engine.RecordTopicAsked(
                "elena",
                "alibi",
                "elena_alibi",
                new[] { "elena_garden_alibi" },
                true,
                GameAct.Act1);

            Assert.IsTrue(engine.Knowledge.DetectiveHasClaim("elena", "elena_alibi"));
            Assert.IsTrue(engine.Knowledge.CharacterHasClaim("elena", "elena_alibi"));
            Assert.IsTrue(engine.Knowledge.DetectiveHasFact("elena_garden_alibi"));
            Assert.IsTrue(engine.Knowledge.CharacterHasFact("elena", "elena_garden_alibi"));
            Assert.IsFalse(engine.Knowledge.CharacterHasFact("gleb", "elena_garden_alibi"),
                "Character knowledge must stay isolated per person.");
            Assert.AreEqual(CharacterStage.Initial, engine.Knowledge.GetStage("elena"));
            Assert.AreEqual(1, result.NewClaimIds.Count);
            Assert.AreEqual(1, result.NewFactIds.Count);
        }

        [Test]
        public void Engine_EvidencePresented_RaisesChallenged()
        {
            var engine = new EventEngine();
            engine.StartSession();

            engine.RecordTopicAsked("elena", "alibi", "elena_alibi", null, true, GameAct.Act1);
            Assert.AreEqual(CharacterStage.Initial, engine.Knowledge.GetStage("elena"));

            EventResult result = engine.RecordEvidencePresented(
                "elena",
                "CL_08",
                "elena_key_denial",
                null,
                false,
                true,
                SourceType.Log,
                GameAct.Act3);

            Assert.IsTrue(engine.Knowledge.DetectiveHasClaim("elena", "elena_key_denial"));
            Assert.AreEqual(CharacterStage.Challenged, engine.Knowledge.GetStage("elena"));
            Assert.AreEqual(1, result.StageChanges.Count);
        }

        [Test]
        public void Engine_Contradiction_CornersOnlyAfterBody()
        {
            var engine = new EventEngine();
            engine.StartSession();
            engine.RecordTopicAsked("elena", "alibi", "elena_alibi", null, true, GameAct.Act1);

            engine.RecordContradictionEstablished("elena_key", "elena", GameAct.Act3);
            Assert.AreEqual(CharacterStage.Challenged, engine.Knowledge.GetStage("elena"),
                "A contradiction without the body must not corner the character.");

            engine.RecordBodyDiscovered(GameAct.Act3);
            engine.RecordContradictionEstablished("elena_camera", "elena", GameAct.Act3);
            Assert.AreEqual(CharacterStage.Cornered, engine.Knowledge.GetStage("elena"),
                "A strict contradiction after the body may corner the character.");

            engine.RecordTopicAsked("elena", "last", null, null, true, GameAct.Act3);
            Assert.AreEqual(CharacterStage.Cornered, engine.Knowledge.GetStage("elena"),
                "Stages must be monotonic: a later base topic must not lower Cornered.");
        }

        [Test]
        public void Engine_BodyDiscovery_DoesNotRaiseAllStages()
        {
            var engine = new EventEngine();
            engine.StartSession();
            engine.RecordTopicAsked("gleb", "alibi", "gleb_alibi", null, true, GameAct.Act1);

            engine.RecordBodyDiscovered(GameAct.Act3);

            Assert.AreEqual(CharacterStage.Initial, engine.Knowledge.GetStage("gleb"),
                "Body discovery is not a global interrogation stage switch.");
            Assert.AreEqual(CharacterStage.Unmet, engine.Knowledge.GetStage("pavel"));
        }

        [Test]
        public void Engine_FinalReveal_CopiesWorldTruthToDetective()
        {
            var engine = new EventEngine();
            engine.StartSession();

            Assert.IsFalse(engine.Knowledge.DetectiveHasFact(KnowledgeSeed.NinaIsAndreyDaughter));

            engine.RecordFinalReveal(GameAct.Final);

            Assert.IsTrue(engine.Knowledge.DetectiveHasFact(KnowledgeSeed.NinaIsAndreyDaughter));
            Assert.IsTrue(engine.Knowledge.DetectiveHasFact(KnowledgeSeed.ElenaKnowsNinaParentage));
            Assert.IsTrue(engine.Knowledge.DetectiveHasFact(KnowledgeSeed.AndreyIsVictorActor));
            Assert.IsTrue(engine.Knowledge.DetectiveHasFact(KnowledgeSeed.GlebPavelAreActors));
            Assert.IsTrue(engine.Knowledge.DetectiveHasFact(KnowledgeSeed.FilmNinaHousekeeperOnly));
            Assert.IsTrue(engine.Knowledge.WorldTruthHasFact(KnowledgeSeed.NinaIsAndreyDaughter),
                "The final reveal copies, it does not erase world truth.");
        }

        [Test]
        public void Engine_ClaimCorrection_KeepsOriginalAndMarksCorrection()
        {
            var engine = new EventEngine();
            engine.StartSession();

            engine.RecordTopicAsked("nina", "keys", "nina_key_denial", null, false, GameAct.Act3);
            engine.RecordClaimCorrected(
                "nina",
                "nina_key_denial",
                "nina_key_admission",
                "keys",
                GameAct.Act3);

            Assert.IsTrue(engine.Knowledge.DetectiveHasClaim("nina", "nina_key_denial"),
                "The original denial must stay in the history.");
            Assert.IsTrue(engine.Knowledge.DetectiveHasClaim("nina", "nina_key_admission"));
            Assert.IsTrue(engine.Knowledge.IsClaimCorrected("nina", "nina_key_denial"));
            Assert.AreEqual("nina_key_admission",
                engine.Knowledge.GetCorrectedClaimId("nina", "nina_key_denial"));
        }

        [Test]
        public void Engine_DuplicateEvent_IsIdempotent()
        {
            var engine = new EventEngine();
            engine.StartSession();

            EventResult first = engine.RecordTopicAsked(
                "nina", "note", "nina_note_admission", new[] { "nina_note_received" }, false, GameAct.Act3);
            int eventCount = engine.Store.Count;
            int factCount = engine.Knowledge.FactRecords.Count;
            int claimCount = engine.Knowledge.ClaimRecords.Count;

            EventResult second = engine.RecordTopicAsked(
                "nina", "note", "nina_note_admission", new[] { "nina_note_received" }, false, GameAct.Act3);

            Assert.IsTrue(first.NewFactIds.Count > 0);
            Assert.IsTrue(second.IsDuplicate);
            Assert.AreEqual(eventCount, engine.Store.Count);
            Assert.AreEqual(factCount, engine.Knowledge.FactRecords.Count);
            Assert.AreEqual(claimCount, engine.Knowledge.ClaimRecords.Count);
        }

        [Test]
        public void GameState_UsesEngineForFactsClaimsAndReveal()
        {
            var state = new GameState();
            state.Reset();

            state.AddClue("CL_08");
            Assert.IsTrue(state.HasFact("master_key_er_2039"),
                "Finding CL_08 must add its raw observation fact through the engine.");
            Assert.IsTrue(state.Engine.Store.Contains("evidence:CL_08"));

            GameEvent evidenceEvent = state.Engine.Store.Events[state.Engine.Store.Count - 1];
            Assert.AreEqual("CL_08", evidenceEvent.SourceId);
            Assert.AreEqual("hallway", evidenceEvent.LocationId);
            Assert.IsNotNull(evidenceEvent.VisibilityScopes);
            Assert.Contains("detective", evidenceEvent.VisibilityScopes);

            state.AddClaim("elena", "elena_key_denial");
            Assert.IsTrue(state.HasClaim("elena", "elena_key_denial"));

            state.RecordBodyDiscovered();
            Assert.IsTrue(state.HasFact("body_found"));

            Assert.IsFalse(state.HasFact(KnowledgeSeed.NinaIsAndreyDaughter),
                "World truth must not leak into GameState before the finale.");

            state.RecordFinalReveal();
            Assert.IsTrue(state.HasFact(KnowledgeSeed.NinaIsAndreyDaughter),
                "Final reveal must copy the parentage truth into detective knowledge.");
        }

        [Test]
        public void Engine_EventStore_PreservesOrderAndSequence()
        {
            var engine = new EventEngine();
            engine.StartSession();
            engine.RecordActChanged(GameAct.Act1);
            engine.RecordEvidenceFound("CL_01", SourceType.PhysicalObservation, new[] { "trace_at_service_door" }, GameAct.Act1);
            engine.RecordBodyDiscovered(GameAct.Act3);

            Assert.AreEqual(4, engine.Store.Count);
            for (int i = 0; i < engine.Store.Events.Count; i++)
            {
                Assert.AreEqual(i, engine.Store.Events[i].Sequence);
            }

            Assert.AreEqual(GameEventType.SessionStarted, engine.Store.Events[0].Type);
            Assert.AreEqual(GameEventType.BodyDiscovered, engine.Store.Events[3].Type);
        }
    }
}
