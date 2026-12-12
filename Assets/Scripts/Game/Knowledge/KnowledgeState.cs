using System;
using System.Collections.Generic;

namespace BestJam.Game.Knowledge
{
    /// <summary>
    /// Five independent knowledge layers from GDD v2.8.
    /// World truth and film-script truth are never exposed to the detective automatically.
    /// </summary>
    public sealed class KnowledgeState
    {
        private readonly HashSet<string> worldTruthFacts = new HashSet<string>();
        private readonly HashSet<string> playerDiscoveryFacts = new HashSet<string>();
        private readonly HashSet<string> detectiveFacts = new HashSet<string>();
        private readonly HashSet<string> filmScriptFacts = new HashSet<string>();
        private readonly Dictionary<string, HashSet<string>> characterFacts = new Dictionary<string, HashSet<string>>();
        private readonly Dictionary<string, ClaimRecord> detectiveClaims = new Dictionary<string, ClaimRecord>();
        private readonly HashSet<string> characterClaimKeys = new HashSet<string>();
        private readonly Dictionary<string, string> correctedClaims = new Dictionary<string, string>();
        private readonly Dictionary<string, CharacterStage> stages = new Dictionary<string, CharacterStage>();
        private readonly HashSet<string> establishedContradictions = new HashSet<string>();
        private readonly HashSet<string> resolvedContradictions = new HashSet<string>();
        private readonly List<FactRecord> factRecords = new List<FactRecord>();
        private readonly List<ClaimRecord> claimRecords = new List<ClaimRecord>();
        private readonly HashSet<string> factKeys = new HashSet<string>();

        public IReadOnlyList<FactRecord> FactRecords => factRecords;
        public IReadOnlyList<ClaimRecord> ClaimRecords => claimRecords;
        public IEnumerable<string> DetectiveFacts => detectiveFacts;
        public IEnumerable<string> PlayerFacts => playerDiscoveryFacts;
        public IEnumerable<string> WorldTruth => worldTruthFacts;
        public IEnumerable<string> FilmScriptTruth => filmScriptFacts;
        public IEnumerable<string> EstablishedContradictions => establishedContradictions;
        public int EstablishedContradictionCount => establishedContradictions.Count;

        public bool AddFact(FactRecord record, KnowledgeLayer layer, string ownerCharacterId = null)
        {
            if (record == null || string.IsNullOrEmpty(record.FactId))
            {
                return false;
            }

            record.Layer = layer;
            record.OwnerCharacterId = ownerCharacterId;
            record.Key = FactKey(record.FactId, layer, ownerCharacterId);

            switch (layer)
            {
                case KnowledgeLayer.WorldTruth:
                    worldTruthFacts.Add(record.FactId);
                    break;
                case KnowledgeLayer.PlayerDiscovery:
                    playerDiscoveryFacts.Add(record.FactId);
                    break;
                case KnowledgeLayer.DetectiveKnowledge:
                    detectiveFacts.Add(record.FactId);
                    break;
                case KnowledgeLayer.FilmScriptTruth:
                    filmScriptFacts.Add(record.FactId);
                    break;
                case KnowledgeLayer.CharacterKnowledge:
                    if (string.IsNullOrEmpty(ownerCharacterId))
                    {
                        return false;
                    }

                    HashSet<string> facts;
                    if (!characterFacts.TryGetValue(ownerCharacterId, out facts))
                    {
                        facts = new HashSet<string>();
                        characterFacts.Add(ownerCharacterId, facts);
                    }

                    facts.Add(record.FactId);
                    break;
            }

            if (!factKeys.Add(record.Key))
            {
                return false;
            }

            factRecords.Add(record);
            return true;
        }

        public bool HasFact(string factId, KnowledgeLayer layer, string ownerCharacterId = null)
        {
            if (string.IsNullOrEmpty(factId))
            {
                return false;
            }

            switch (layer)
            {
                case KnowledgeLayer.WorldTruth:
                    return worldTruthFacts.Contains(factId);
                case KnowledgeLayer.PlayerDiscovery:
                    return playerDiscoveryFacts.Contains(factId);
                case KnowledgeLayer.DetectiveKnowledge:
                    return detectiveFacts.Contains(factId);
                case KnowledgeLayer.FilmScriptTruth:
                    return filmScriptFacts.Contains(factId);
                case KnowledgeLayer.CharacterKnowledge:
                    HashSet<string> facts;
                    return !string.IsNullOrEmpty(ownerCharacterId) &&
                           characterFacts.TryGetValue(ownerCharacterId, out facts) &&
                           facts.Contains(factId);
                default:
                    return false;
            }
        }

        public bool WorldTruthHasFact(string factId)
        {
            return HasFact(factId, KnowledgeLayer.WorldTruth);
        }

        public bool PlayerHasSeen(string factId)
        {
            return HasFact(factId, KnowledgeLayer.PlayerDiscovery);
        }

        public bool DetectiveHasFact(string factId)
        {
            return HasFact(factId, KnowledgeLayer.DetectiveKnowledge);
        }

        public bool FilmScriptHasFact(string factId)
        {
            return HasFact(factId, KnowledgeLayer.FilmScriptTruth);
        }

        public bool CharacterHasFact(string characterId, string factId)
        {
            return HasFact(factId, KnowledgeLayer.CharacterKnowledge, characterId);
        }

        public bool AddClaim(ClaimRecord record, bool detectiveKnowledge, bool characterKnowledge)
        {
            if (record == null || string.IsNullOrEmpty(record.ClaimId) || string.IsNullOrEmpty(record.CharacterId))
            {
                return false;
            }

            record.Key = ClaimKey(record.CharacterId, record.ClaimId);
            bool added = false;

            if (detectiveKnowledge && !detectiveClaims.ContainsKey(record.Key))
            {
                detectiveClaims.Add(record.Key, record);
                added = true;
            }

            if (characterKnowledge && characterClaimKeys.Add(record.Key))
            {
                added = true;
            }

            if (added)
            {
                claimRecords.Add(record);
            }

            return added;
        }

        public bool DetectiveHasClaim(string characterId, string claimId)
        {
            return !string.IsNullOrEmpty(characterId) &&
                   !string.IsNullOrEmpty(claimId) &&
                   detectiveClaims.ContainsKey(ClaimKey(characterId, claimId));
        }

        public bool CharacterHasClaim(string characterId, string claimId)
        {
            return !string.IsNullOrEmpty(characterId) &&
                   !string.IsNullOrEmpty(claimId) &&
                   characterClaimKeys.Contains(ClaimKey(characterId, claimId));
        }

        public void MarkClaimCorrected(string characterId, string oldClaimId, string newClaimId)
        {
            if (string.IsNullOrEmpty(characterId) ||
                string.IsNullOrEmpty(oldClaimId) ||
                string.IsNullOrEmpty(newClaimId))
            {
                return;
            }

            correctedClaims[ClaimKey(characterId, oldClaimId)] = newClaimId;
        }

        public bool IsClaimCorrected(string characterId, string claimId)
        {
            return !string.IsNullOrEmpty(characterId) &&
                   !string.IsNullOrEmpty(claimId) &&
                   correctedClaims.ContainsKey(ClaimKey(characterId, claimId));
        }

        public string GetCorrectedClaimId(string characterId, string claimId)
        {
            string corrected;
            return !string.IsNullOrEmpty(characterId) &&
                   !string.IsNullOrEmpty(claimId) &&
                   correctedClaims.TryGetValue(ClaimKey(characterId, claimId), out corrected)
                ? corrected
                : null;
        }

        public IEnumerable<ClaimRecord> GetClaims(string characterId)
        {
            foreach (KeyValuePair<string, ClaimRecord> pair in detectiveClaims)
            {
                if (pair.Value.CharacterId == characterId)
                {
                    yield return pair.Value;
                }
            }
        }

        public IEnumerable<string> DetectiveClaimKeys => detectiveClaims.Keys;

        public CharacterStage GetStage(string characterId)
        {
            CharacterStage stage;
            return !string.IsNullOrEmpty(characterId) && stages.TryGetValue(characterId, out stage)
                ? stage
                : CharacterStage.Unmet;
        }

        public bool TrySetStage(string characterId, CharacterStage stage, out CharacterStage previous)
        {
            previous = GetStage(characterId);
            if (string.IsNullOrEmpty(characterId) || previous == stage)
            {
                return false;
            }

            stages[characterId] = stage;
            return true;
        }

        public void SeedWorldTruth(string factId, string sourceId)
        {
            AddFact(new FactRecord
            {
                FactId = factId,
                Proposition = factId,
                SourceId = sourceId,
                SourceType = SourceType.System,
                Confidence = FactConfidence.Documented,
                LearnedAtAct = GameAct.Prologue
            }, KnowledgeLayer.WorldTruth);
        }

        public void SeedFilmScriptTruth(string factId, string sourceId)
        {
            AddFact(new FactRecord
            {
                FactId = factId,
                Proposition = factId,
                SourceId = sourceId,
                SourceType = SourceType.System,
                Confidence = FactConfidence.Documented,
                LearnedAtAct = GameAct.Prologue
            }, KnowledgeLayer.FilmScriptTruth);
        }

        public bool EstablishContradiction(string contradictionId)
        {
            if (string.IsNullOrEmpty(contradictionId))
            {
                return false;
            }

            resolvedContradictions.Remove(contradictionId);
            return establishedContradictions.Add(contradictionId);
        }

        public bool ResolveContradiction(string contradictionId)
        {
            return !string.IsNullOrEmpty(contradictionId) && resolvedContradictions.Add(contradictionId);
        }

        public bool HasEstablishedContradiction(string contradictionId)
        {
            return !string.IsNullOrEmpty(contradictionId) && establishedContradictions.Contains(contradictionId);
        }

        public bool IsResolvedContradiction(string contradictionId)
        {
            return !string.IsNullOrEmpty(contradictionId) && resolvedContradictions.Contains(contradictionId);
        }

        public IReadOnlyList<FactRecord> GetFactRecords(string factId)
        {
            var result = new List<FactRecord>();
            for (int i = 0; i < factRecords.Count; i++)
            {
                if (factRecords[i].FactId == factId)
                {
                    result.Add(factRecords[i]);
                }
            }

            return result;
        }

        public void Reset()
        {
            worldTruthFacts.Clear();
            playerDiscoveryFacts.Clear();
            detectiveFacts.Clear();
            filmScriptFacts.Clear();
            characterFacts.Clear();
            detectiveClaims.Clear();
            characterClaimKeys.Clear();
            correctedClaims.Clear();
            stages.Clear();
            establishedContradictions.Clear();
            resolvedContradictions.Clear();
            factRecords.Clear();
            claimRecords.Clear();
            factKeys.Clear();
        }

        private static string FactKey(string factId, KnowledgeLayer layer, string ownerCharacterId)
        {
            return factId + "|" + (int)layer + "|" + (ownerCharacterId ?? string.Empty);
        }

        private static string ClaimKey(string characterId, string claimId)
        {
            return characterId + ":" + claimId;
        }
    }
}
