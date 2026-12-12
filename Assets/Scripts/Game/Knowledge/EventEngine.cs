using System;
using System.Collections.Generic;

namespace BestJam.Game.Knowledge
{
    /// <summary>
    /// The single writer for facts, claims, character stages and contradictions.
    /// UI and GameSession publish events; the engine updates knowledge and
    /// returns causally justified changes.
    /// </summary>
    public sealed class EventEngine
    {
        public EventStore Store { get; } = new EventStore();
        public KnowledgeState Knowledge { get; } = new KnowledgeState();
        public GameAct CurrentAct { get; private set; } = GameAct.Prologue;

        public EventResult Process(GameEvent gameEvent)
        {
            if (gameEvent == null)
            {
                return new EventResult();
            }

            if (Store.Contains(gameEvent.EventId))
            {
                return new EventResult { Event = gameEvent, IsDuplicate = true };
            }

            if (!Store.Append(gameEvent))
            {
                return new EventResult { Event = gameEvent, IsDuplicate = true };
            }

            var result = new EventResult { Event = gameEvent };

            switch (gameEvent.Type)
            {
                case GameEventType.SessionStarted:
                    KnowledgeSeed.Seed(Knowledge);
                    CurrentAct = GameAct.Prologue;
                    break;
                case GameEventType.ActChanged:
                    CurrentAct = gameEvent.Act;
                    break;
                case GameEventType.ObjectInspected:
                case GameEventType.EvidenceDiscovered:
                    AddFacts(gameEvent, result, KnowledgeLayer.PlayerDiscovery, null);
                    AddFacts(gameEvent, result, KnowledgeLayer.DetectiveKnowledge, null);
                    break;
                case GameEventType.TopicAsked:
                    AddClaims(gameEvent, result, true, true);
                    AddFacts(gameEvent, result, KnowledgeLayer.DetectiveKnowledge, null);
                    AddFacts(gameEvent, result, KnowledgeLayer.CharacterKnowledge, gameEvent.ActorId);
                    RaiseStage(gameEvent.ActorId,
                        gameEvent.IsBaseTopic ? CharacterStage.Initial : CharacterStage.Challenged,
                        gameEvent.IsBaseTopic ? StageChangeReason.BaseTopic : StageChangeReason.FollowUpTopic,
                        result);
                    break;
                case GameEventType.EvidencePresented:
                    AddClaims(gameEvent, result, true, true);
                    AddFacts(gameEvent, result, KnowledgeLayer.DetectiveKnowledge, null);
                    AddFacts(gameEvent, result, KnowledgeLayer.CharacterKnowledge, gameEvent.ActorId);
                    if (gameEvent.IsRelevant)
                    {
                        RaiseStage(gameEvent.ActorId, CharacterStage.Challenged, StageChangeReason.RelevantEvidence, result);
                    }
                    break;
                case GameEventType.BodyDiscovered:
                    AddSingleFact("body_found", "CL_02", SourceType.PhysicalObservation, FactConfidence.Observed,
                        gameEvent.Act, gameEvent.Sequence, KnowledgeLayer.PlayerDiscovery, null, result);
                    AddSingleFact("body_found", "CL_02", SourceType.PhysicalObservation, FactConfidence.Observed,
                        gameEvent.Act, gameEvent.Sequence, KnowledgeLayer.DetectiveKnowledge, null, result);
                    break;
                case GameEventType.ContradictionEstablished:
                    if (Knowledge.EstablishContradiction(gameEvent.TargetId))
                    {
                        result.NewContradictions.Add(gameEvent.TargetId);
                    }

                    if (!string.IsNullOrEmpty(gameEvent.ActorId))
                    {
                        RaiseStage(gameEvent.ActorId, CharacterStage.Challenged, StageChangeReason.Contradiction, result);
                        if (Knowledge.DetectiveHasFact("body_found"))
                        {
                            RaiseStage(gameEvent.ActorId, CharacterStage.Cornered, StageChangeReason.Contradiction, result);
                        }
                    }
                    break;
                case GameEventType.ContradictionResolved:
                    Knowledge.ResolveContradiction(gameEvent.TargetId);
                    break;
                case GameEventType.StageChanged:
                    RaiseStage(gameEvent.ActorId, gameEvent.Stage, gameEvent.StageReason, result);
                    break;
                case GameEventType.FactLearned:
                    AddFacts(gameEvent, result, KnowledgeLayer.DetectiveKnowledge, null);
                    break;
                case GameEventType.ClaimRecorded:
                    AddClaims(gameEvent, result, true, true);
                    break;
                case GameEventType.ClaimCorrected:
                    AddClaims(gameEvent, result, true, true);
                    if (gameEvent.ClaimIds != null &&
                        gameEvent.ClaimIds.Length > 0 &&
                        !string.IsNullOrEmpty(gameEvent.CorrectedClaimId))
                    {
                        Knowledge.MarkClaimCorrected(
                            gameEvent.ActorId,
                            gameEvent.CorrectedClaimId,
                            gameEvent.ClaimIds[0]);
                    }
                    break;
                case GameEventType.FinalReveal:
                    RevealFinalTruth(gameEvent, result);
                    break;
                case GameEventType.VerdictUnlocked:
                    break;
            }

            return result;
        }

        public EventResult StartSession()
        {
            return Process(new GameEvent
            {
                EventId = "session:start",
                Type = GameEventType.SessionStarted,
                SourceType = SourceType.System,
                SourceId = "session",
                Act = GameAct.Prologue
            });
        }

        public EventResult RecordActChanged(GameAct act)
        {
            return Process(new GameEvent
            {
                EventId = "act:" + (int)act,
                Type = GameEventType.ActChanged,
                SourceType = SourceType.System,
                SourceId = "act",
                Act = act
            });
        }

        public EventResult RecordEvidenceFound(
            string clueId,
            SourceType sourceType,
            string[] factIds,
            GameAct act,
            string locationId = null)
        {
            return Process(new GameEvent
            {
                EventId = "evidence:" + clueId,
                Type = GameEventType.EvidenceDiscovered,
                SourceType = sourceType,
                SourceId = clueId,
                LocationId = locationId,
                Act = act,
                FactIds = factIds,
                VisibilityScopes = new[] { "detective", "player" }
            });
        }

        public EventResult RecordTopicAsked(
            string characterId,
            string topicId,
            string claimId,
            string[] factIds,
            bool isBaseTopic,
            GameAct act,
            string locationId = null)
        {
            string eventId = "topic:" + characterId + ":" + topicId;
            return Process(new GameEvent
            {
                EventId = eventId,
                Type = GameEventType.TopicAsked,
                SourceType = SourceType.WitnessTestimony,
                SourceId = topicId,
                ActorId = characterId,
                LocationId = locationId,
                Act = act,
                ClaimIds = string.IsNullOrEmpty(claimId) ? null : new[] { claimId },
                FactIds = factIds,
                IsBaseTopic = isBaseTopic,
                VisibilityScopes = new[] { "detective", "character:" + characterId }
            });
        }

        public EventResult RecordEvidencePresented(
            string characterId,
            string clueId,
            string claimId,
            string grantedFactId,
            bool isCorrection,
            bool isRelevant,
            SourceType sourceType,
            GameAct act,
            string locationId = null)
        {
            string eventId = "present:" + characterId + ":" + clueId;
            return Process(new GameEvent
            {
                EventId = eventId,
                Type = GameEventType.EvidencePresented,
                SourceType = sourceType,
                SourceId = clueId,
                ActorId = characterId,
                LocationId = locationId,
                Act = act,
                ClaimIds = string.IsNullOrEmpty(claimId) ? null : new[] { claimId },
                FactIds = string.IsNullOrEmpty(grantedFactId) ? null : new[] { grantedFactId },
                IsCorrection = isCorrection,
                IsRelevant = isRelevant,
                VisibilityScopes = new[] { "detective", "character:" + characterId }
            });
        }

        public EventResult RecordBodyDiscovered(GameAct act, string locationId = "storage")
        {
            return Process(new GameEvent
            {
                EventId = "body:CL_02",
                Type = GameEventType.BodyDiscovered,
                SourceType = SourceType.PhysicalObservation,
                SourceId = "CL_02",
                LocationId = locationId,
                Act = act,
                VisibilityScopes = new[] { "detective", "player" }
            });
        }

        public EventResult RecordContradictionEstablished(
            string contradictionId,
            string actorId,
            GameAct act,
            string locationId = null)
        {
            return Process(new GameEvent
            {
                EventId = "contradiction:" + contradictionId,
                Type = GameEventType.ContradictionEstablished,
                SourceType = SourceType.System,
                SourceId = contradictionId,
                TargetId = contradictionId,
                ActorId = actorId,
                LocationId = locationId,
                Act = act,
                VisibilityScopes = new[] { "detective" }
            });
        }

        public EventResult RecordClaimCorrected(
            string characterId,
            string oldClaimId,
            string newClaimId,
            string sourceLineId,
            GameAct act)
        {
            return Process(new GameEvent
            {
                EventId = "claim-corrected:" + characterId + ":" + oldClaimId + ":" + newClaimId,
                Type = GameEventType.ClaimCorrected,
                SourceType = SourceType.WitnessTestimony,
                SourceId = sourceLineId,
                ActorId = characterId,
                Act = act,
                ClaimIds = new[] { newClaimId },
                CorrectedClaimId = oldClaimId,
                IsCorrection = true
            });
        }

        public EventResult RecordContradictionResolved(string contradictionId, GameAct act)
        {
            return Process(new GameEvent
            {
                EventId = "contradiction-resolved:" + contradictionId,
                Type = GameEventType.ContradictionResolved,
                SourceType = SourceType.System,
                SourceId = contradictionId,
                TargetId = contradictionId,
                Act = act
            });
        }

        public EventResult RecordStage(string characterId, CharacterStage stage, StageChangeReason reason, GameAct act)
        {
            return Process(new GameEvent
            {
                EventId = "stage:" + characterId + ":" + (int)stage,
                Type = GameEventType.StageChanged,
                SourceType = SourceType.System,
                SourceId = "stage",
                ActorId = characterId,
                Stage = stage,
                StageReason = reason,
                Act = act
            });
        }

        public EventResult LearnFact(string factId, string sourceId, SourceType sourceType, GameAct act)
        {
            return Process(new GameEvent
            {
                EventId = "fact:" + factId + ":" + sourceId,
                Type = GameEventType.FactLearned,
                SourceType = sourceType,
                SourceId = sourceId,
                FactIds = new[] { factId },
                Act = act
            });
        }

        public EventResult RecordClaim(string characterId, string claimId, ClaimPolarity polarity, string sourceLineId, GameAct act)
        {
            return Process(new GameEvent
            {
                EventId = "claim:" + characterId + ":" + claimId,
                Type = GameEventType.ClaimRecorded,
                SourceType = SourceType.WitnessTestimony,
                SourceId = sourceLineId,
                ActorId = characterId,
                ClaimIds = new[] { claimId },
                Polarity = polarity,
                Act = act
            });
        }

        public EventResult RecordFinalReveal(GameAct act, string locationId = "set")
        {
            return Process(new GameEvent
            {
                EventId = "final:reveal",
                Type = GameEventType.FinalReveal,
                SourceType = SourceType.FinalReveal,
                SourceId = "final",
                LocationId = locationId,
                Act = act,
                VisibilityScopes = new[] { "detective", "player" }
            });
        }

        public void Reset()
        {
            Store.Clear();
            Knowledge.Reset();
            CurrentAct = GameAct.Prologue;
        }

        private void AddFacts(GameEvent gameEvent, EventResult result, KnowledgeLayer layer, string ownerCharacterId)
        {
            if (gameEvent.FactIds == null)
            {
                return;
            }

            for (int i = 0; i < gameEvent.FactIds.Length; i++)
            {
                string factId = gameEvent.FactIds[i];
                if (string.IsNullOrEmpty(factId))
                {
                    continue;
                }

                var record = new FactRecord
                {
                    FactId = factId,
                    Proposition = factId,
                    SourceId = gameEvent.SourceId,
                    SourceType = gameEvent.SourceType,
                    Confidence = ConfidenceFor(gameEvent.SourceType),
                    LearnedAtAct = gameEvent.Act,
                    Sequence = gameEvent.Sequence,
                    VisibilityScopes = gameEvent.VisibilityScopes
                };

                if (Knowledge.AddFact(record, layer, ownerCharacterId))
                {
                    AddNewFact(result, factId);
                }
            }
        }

        private void AddSingleFact(
            string factId,
            string sourceId,
            SourceType sourceType,
            FactConfidence confidence,
            GameAct act,
            int sequence,
            KnowledgeLayer layer,
            string ownerCharacterId,
            EventResult result)
        {
            var record = new FactRecord
            {
                FactId = factId,
                Proposition = factId,
                SourceId = sourceId,
                SourceType = sourceType,
                Confidence = confidence,
                LearnedAtAct = act,
                Sequence = sequence
            };

            if (Knowledge.AddFact(record, layer, ownerCharacterId))
            {
                AddNewFact(result, factId);
            }
        }

        private void AddClaims(GameEvent gameEvent, EventResult result, bool detectiveKnowledge, bool characterKnowledge)
        {
            if (gameEvent.ClaimIds == null || string.IsNullOrEmpty(gameEvent.ActorId))
            {
                return;
            }

            for (int i = 0; i < gameEvent.ClaimIds.Length; i++)
            {
                string claimId = gameEvent.ClaimIds[i];
                if (string.IsNullOrEmpty(claimId))
                {
                    continue;
                }

                var record = new ClaimRecord
                {
                    ClaimId = claimId,
                    CharacterId = gameEvent.ActorId,
                    PropositionId = claimId,
                    Polarity = gameEvent.Polarity,
                    SourceLineId = gameEvent.SourceId,
                    AtAct = gameEvent.Act,
                    Sequence = gameEvent.Sequence,
                    IsCorrection = gameEvent.IsCorrection,
                    CorrectedClaimId = gameEvent.CorrectedClaimId
                };

                if (Knowledge.AddClaim(record, detectiveKnowledge, characterKnowledge))
                {
                    AddNewClaim(result, claimId);
                }
            }
        }

        private void RaiseStage(string characterId, CharacterStage stage, StageChangeReason reason, EventResult result)
        {
            if (string.IsNullOrEmpty(characterId))
            {
                return;
            }

            CharacterStage previous = Knowledge.GetStage(characterId);
            if (previous >= stage)
            {
                return;
            }

            if (Knowledge.TrySetStage(characterId, stage, out previous))
            {
                result.StageChanges.Add(new StageChange(characterId, previous, stage, reason));
            }
        }

        private void RevealFinalTruth(GameEvent gameEvent, EventResult result)
        {
            RevealFact(KnowledgeSeed.AndreyIsVictorActor, gameEvent, result);
            RevealFact(KnowledgeSeed.GlebPavelAreActors, gameEvent, result);
            RevealFact(KnowledgeSeed.ElenaKilledAndrey, gameEvent, result);
            RevealFact(KnowledgeSeed.NinaIsAndreyDaughter, gameEvent, result);
            RevealFact(KnowledgeSeed.ElenaKnowsNinaParentage, gameEvent, result);
            RevealFact(KnowledgeSeed.Case71IsReal, gameEvent, result);

            RevealFact(KnowledgeSeed.FilmVictorIsCharacter, gameEvent, result);
            RevealFact(KnowledgeSeed.FilmElenaPlaysWife, gameEvent, result);
            RevealFact(KnowledgeSeed.FilmNinaHousekeeperOnly, gameEvent, result);
            RevealFact(KnowledgeSeed.FilmGlebBrotherRole, gameEvent, result);
            RevealFact(KnowledgeSeed.FilmPavelPartnerRole, gameEvent, result);
        }

        private void RevealFact(string factId, GameEvent gameEvent, EventResult result)
        {
            if (!Knowledge.WorldTruthHasFact(factId) && !Knowledge.FilmScriptHasFact(factId))
            {
                return;
            }

            var record = new FactRecord
            {
                FactId = factId,
                Proposition = factId,
                SourceId = "final_reveal",
                SourceType = SourceType.FinalReveal,
                Confidence = FactConfidence.Documented,
                LearnedAtAct = gameEvent.Act,
                Sequence = gameEvent.Sequence
            };

            if (Knowledge.AddFact(record, KnowledgeLayer.DetectiveKnowledge))
            {
                AddNewFact(result, factId);
            }
        }

        private static void AddNewFact(EventResult result, string factId)
        {
            if (!result.NewFactIds.Contains(factId))
            {
                result.NewFactIds.Add(factId);
            }
        }

        private static void AddNewClaim(EventResult result, string claimId)
        {
            if (!result.NewClaimIds.Contains(claimId))
            {
                result.NewClaimIds.Add(claimId);
            }
        }

        private static FactConfidence ConfidenceFor(SourceType sourceType)
        {
            switch (sourceType)
            {
                case SourceType.PhysicalObservation:
                    return FactConfidence.Observed;
                case SourceType.Document:
                case SourceType.Log:
                case SourceType.System:
                    return FactConfidence.Documented;
                case SourceType.WitnessTestimony:
                case SourceType.Admission:
                    return FactConfidence.Reported;
                default:
                    return FactConfidence.Unverified;
            }
        }
    }
}
