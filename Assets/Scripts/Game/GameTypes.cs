using System;
using System.Collections.Generic;
using BestJam.Game.Knowledge;

namespace BestJam.Game
{
    public enum GameAct
    {
        Prologue = 0,
        Act1 = 1,
        Act2 = 2,
        Act3 = 3,
        Final = 4
    }

    public enum BodyState
    {
        Hidden = 0,
        MannequinSeen = 1,
        BodyFound = 2
    }

    public enum CharacterStage
    {
        Unmet = 0,
        Initial = 1,
        Challenged = 2,
        Cornered = 3
    }

    public enum ContradictionKind
    {
        Strict = 0,
        Hypothesis = 1
    }

    public enum ContradictionState
    {
        Locked = 0,
        Candidate = 1,
        Established = 2,
        Resolved = 3
    }

    public enum SourceType
    {
        Unknown = 0,
        PhysicalObservation = 1,
        Document = 2,
        WitnessTestimony = 3,
        Admission = 4,
        Log = 5,
        System = 6,
        FinalReveal = 7
    }

    [Serializable]
    public sealed class CharacterDefinition
    {
        public string Id;
        public string Name;
        public string Role;
        public string Motive;
        public string Alibi;
        public string Testimony;
        public string[] InitialLines;
        public string[] RelatedClueIds;
    }

    [Serializable]
    public sealed class DialogueLineDefinition
    {
        public string Speaker;
        public string Text;
        public string[] RequiredFactIds;
        public string[] ForbiddenFactIds;
        public string[] RequiredClueIds;
        public string ClaimId;
        public string LineType;
        public bool IsImportant = true;
    }

    [Serializable]
    public sealed class CharacterTopic
    {
        public string Id;
        public string Label;
        public string Speaker;
        public string[] Lines;
        public DialogueLineDefinition[] DialogueLines;
        public string[] BlockedLines;
        public string CodaStage1;
        public string CodaStage2;
        public string[] UnlockFrom;
        public string UnlockHint;
        public string Summary;
        public string RequiresClueId;
        public bool HiddenUntilUnlocked;

        // GDD v2.8 knowledge gating.
        public GameAct MinAct = GameAct.Prologue;
        public BodyState MinBodyState = BodyState.Hidden;
        public CharacterStage MinStage = CharacterStage.Unmet;
        public string[] RequiredFactIds;
        public string[] ForbiddenFactIds;
        public string[] RequiredAnyClueIds;
        public string[] GrantedFactIds;
        public string ClaimId;
        public string CorrectionClaimId;
        public string CorrectedClaimId;
        public bool IsBaseTopic;
        public bool IsOptional;
        public string EffectId;
        public string JournalTag;
        public string JournalShort;
        public string JournalType;
        public string JournalSource;
        public bool JournalImportant;
        public string EstablishesContradictionId;
        public string EstablishesRequiresClaimId;

        // Strong coda lines are local to the character, not global investigation stage.
        public CharacterStage Coda2MinStage = CharacterStage.Challenged;
        public string Coda2RequiredContradictionId;
        public string Coda2RequiredTopicId;
        public string Coda2RequiredClueId;
        public string Coda2RequiredFactId;
    }

    [Serializable]
    public sealed class EvidenceResponse
    {
        public string CharacterId;
        public string ClueId;
        public string Speaker;
        public string[] Lines;
        public int Stage;
        public string UnlocksTopicId;

        // GDD v2.8: a reaction may teach a fact/claim and may be a correction.
        public string GrantsFactId;
        public string ClaimId;
        public bool IsCorrection;
    }

    [Serializable]
    public sealed class ClueDefinition
    {
        public string Id;
        public string Title;
        public string Description;
        public string LocationId;
        public bool Mandatory;
        public SourceType SourceType = SourceType.PhysicalObservation;
        public string[] RawFactIds;
    }

    [Serializable]
    public sealed class HotspotDefinition
    {
        public string Id;
        public string Title;
        public string ClueId;
        public string TargetLocationId;
        public string Speaker;
        public string[] Lines;
        public string SfxId;
        public bool RequiresBodyFound;
        public bool RevealsBody;
        public string RequiresClueId;

        // GDD v2.8 physical world locks.
        public BodyState RequiredBodyState = BodyState.Hidden;
        public string BlocksUntilClueId;
        public string RequiresInspectedHotspotId;
        public string HiddenUntilInspectedHotspotId;
        public bool HideAfterInspected;
        public string BlockedLine;
        public bool IsServiceDoor;
        public bool OpensStorage;
        public bool RequiresBaseInterviews;
        public string[] RequiredFactIds;

        public HotspotDefinition WithSfx(string sfxId)
        {
            SfxId = sfxId;
            return this;
        }

        public HotspotDefinition WithBodyRequired()
        {
            RequiresBodyFound = true;
            return this;
        }

        public HotspotDefinition WithBodyReveal()
        {
            RevealsBody = true;
            return this;
        }

        public HotspotDefinition WithClueRequired(string clueId)
        {
            RequiresClueId = clueId;
            return this;
        }

        public HotspotDefinition WithBlockedUntil(string clueId, string blockedLine)
        {
            BlocksUntilClueId = clueId;
            BlockedLine = blockedLine;
            return this;
        }
    }

    [Serializable]
    public sealed class LocationDefinition
    {
        public string Id;
        public string Title;
        public string Subtitle;
        public string BackgroundId;
        public string BackgroundIdAfterBodyFound;
        public string[] CharacterIds;
        public HotspotDefinition[] Hotspots;
    }

    [Serializable]
    public sealed class ContradictionDefinition
    {
        public string Id;
        public string Title;
        public string Claim;
        public string Fact;
        public string RequiresClueId;
        public string RequiresSecondClueId;
        public string RequiresCharacterId;
        public string RequiresTopicId;
        public string RequiresSecondCharacterId;
        public string RequiresSecondTopicId;

        // GDD v2.8 strict/hypothesis and evidence-gated establishment.
        public ContradictionKind Kind = ContradictionKind.Strict;
        public string DependenceGroupId;
        public SourceType SourceType = SourceType.WitnessTestimony;
        public string ClaimCharacterId;
        public string ClaimTopicId;
        public string ClaimId;
        public string ClaimText;
        public string FactClueId;
        public string FactText;
        public string PresentationCharacterId;
        public string PresentationClueId;
        public bool PresentationCreatesClaim;
        public bool EstablishOnSecondTestimony;
        public string SecondCharacterId;
        public string SecondTopicId;
        public bool EstablishOnTopicAsked;
        public bool RequiresBodyFound;
        public string[] RequiredFactIds;
        public string JournalTitle;
        public string JournalShort;
    }

    public readonly struct DialogueLine
    {
        public readonly string Speaker;
        public readonly string Text;
        public readonly string CharacterId;
        public readonly string Expression;

        public DialogueLine(string speaker, string text, string characterId = null, string expression = "neutral")
        {
            Speaker = speaker;
            Text = text;
            CharacterId = string.IsNullOrEmpty(characterId) ? InferCharacterId(speaker) : characterId;
            Expression = expression;
        }

        private static string InferCharacterId(string speaker)
        {
            switch (speaker)
            {
                case "Вы":
                case "Детектив":
                    return "detective";
                case "Глеб":
                case "Глеб Рудин":
                    return "gleb";
                case "Елена":
                case "Елена Рудина":
                    return "elena";
                case "Павел":
                case "Павел Серов":
                    return "pavel";
                case "Нина":
                case "Нина Белова":
                    return "nina";
                case "Марк":
                case "Режиссёр":
                    return "director";
                case "Ассистент":
                    return "assistant";
                case "Андрей":
                    return "andrei";
                default:
                    return null;
            }
        }
    }

    public sealed class DialogueChoice
    {
        public readonly string Label;
        public readonly Action Action;
        public readonly bool Done;

        public DialogueChoice(string label, Action action, bool done = false)
        {
            Label = label;
            Action = action;
            Done = done;
        }
    }

    public sealed class GameState
    {
        private readonly HashSet<string> clues = new HashSet<string>();
        private readonly HashSet<string> topics = new HashSet<string>();
        private readonly HashSet<string> interviewed = new HashSet<string>();
        private readonly HashSet<string> inspectedHotspots = new HashSet<string>();
        private readonly HashSet<string> talkedTo = new HashSet<string>();
        private readonly HashSet<string> unlockedTopics = new HashSet<string>();
        private readonly HashSet<string> presentedClues = new HashSet<string>();
        private readonly Dictionary<string, string> presentedTestimony = new Dictionary<string, string>();
        private readonly Dictionary<string, HashSet<string>> suspectClues = new Dictionary<string, HashSet<string>>();
        private readonly EventEngine engine = new EventEngine();

        public EventEngine Engine => engine;

        public GameAct CurrentAct { get; set; } = GameAct.Prologue;
        public BodyState BodyPhase { get; set; } = BodyState.Hidden;
        public bool ServiceDoorOpened { get; set; }

        public bool BodyFound
        {
            get { return BodyPhase == BodyState.BodyFound; }
            set
            {
                if (value)
                {
                    BodyPhase = BodyState.BodyFound;
                }
                else if (BodyPhase == BodyState.BodyFound)
                {
                    BodyPhase = BodyState.Hidden;
                }
            }
        }

        public bool MannequinSeen => BodyPhase >= BodyState.MannequinSeen;
        public bool IntroCompleted { get; set; }
        public bool JournalUnlocked { get; set; }
        public bool GameEnded { get; set; }
        public string CurrentLocationId { get; set; } = "yard";
        public string AccusedSuspectId { get; set; }

        public IEnumerable<string> FoundClues => clues;
        public IEnumerable<string> MarkedContradictions => engine.Knowledge.EstablishedContradictions;
        public IEnumerable<string> KnownFacts => engine.Knowledge.DetectiveFacts;
        public IEnumerable<string> KnownClaims => engine.Knowledge.DetectiveClaimKeys;

        public bool HasClue(string clueId)
        {
            return !string.IsNullOrEmpty(clueId) && clues.Contains(clueId);
        }

        public bool AddClue(string clueId)
        {
            if (string.IsNullOrEmpty(clueId) || !clues.Add(clueId))
            {
                return false;
            }

            ClueDefinition clue = GameContent.GetClue(clueId);
            if (clue != null)
            {
                engine.RecordEvidenceFound(clue.Id, clue.SourceType, clue.RawFactIds, CurrentAct, clue.LocationId);
            }

            return true;
        }

        public int FoundMandatoryClues()
        {
            int count = 0;
            for (int i = 0; i < GameContent.Clues.Length; i++)
            {
                ClueDefinition clue = GameContent.Clues[i];
                if (clue.Mandatory && clues.Contains(clue.Id))
                {
                    count++;
                }
            }

            return count;
        }

        public bool HasFact(string factId)
        {
            return engine.Knowledge.DetectiveHasFact(factId);
        }

        public void AddFact(string factId)
        {
            AddFact(factId, factId, SourceType.System);
        }

        public void AddFact(string factId, string sourceId, SourceType sourceType)
        {
            if (!string.IsNullOrEmpty(factId))
            {
                engine.LearnFact(factId, string.IsNullOrEmpty(sourceId) ? factId : sourceId, sourceType, CurrentAct);
            }
        }

        public bool HasClaim(string claimKey)
        {
            if (string.IsNullOrEmpty(claimKey))
            {
                return false;
            }

            int separator = claimKey.IndexOf(':');
            if (separator <= 0 || separator >= claimKey.Length - 1)
            {
                return false;
            }

            return engine.Knowledge.DetectiveHasClaim(
                claimKey.Substring(0, separator),
                claimKey.Substring(separator + 1));
        }

        public bool HasClaim(string characterId, string claimId)
        {
            return engine.Knowledge.DetectiveHasClaim(characterId, claimId);
        }

        public void AddClaim(string claimKey)
        {
            if (string.IsNullOrEmpty(claimKey))
            {
                return;
            }

            int separator = claimKey.IndexOf(':');
            if (separator <= 0 || separator >= claimKey.Length - 1)
            {
                return;
            }

            AddClaim(claimKey.Substring(0, separator), claimKey.Substring(separator + 1));
        }

        public void AddClaim(string characterId, string claimId)
        {
            if (!string.IsNullOrEmpty(characterId) && !string.IsNullOrEmpty(claimId))
            {
                engine.RecordClaim(characterId, claimId, ClaimPolarity.Positive, claimId, CurrentAct);
            }
        }

        public void RecordActChanged(GameAct act)
        {
            CurrentAct = act;
            engine.RecordActChanged(act);
        }

        public void RecordTopicAsked(
            string characterId,
            string topicId,
            string claimId,
            string[] factIds,
            bool isBaseTopic)
        {
            engine.RecordTopicAsked(characterId, topicId, claimId, factIds, isBaseTopic, CurrentAct, CurrentLocationId);
        }

        public void RecordEvidencePresented(
            string characterId,
            string clueId,
            string claimId,
            string grantedFactId,
            bool isCorrection,
            bool isRelevant,
            SourceType sourceType)
        {
            engine.RecordEvidencePresented(
                characterId, clueId, claimId, grantedFactId, isCorrection, isRelevant,
                sourceType, CurrentAct, CurrentLocationId);
        }

        public void RecordClaimCorrected(
            string characterId,
            string oldClaimId,
            string newClaimId,
            string sourceLineId)
        {
            engine.RecordClaimCorrected(characterId, oldClaimId, newClaimId, sourceLineId, CurrentAct);
        }

        public void RecordBodyDiscovered()
        {
            engine.RecordBodyDiscovered(CurrentAct);
        }

        public void RecordFinalReveal()
        {
            engine.RecordFinalReveal(CurrentAct);
        }

        public CharacterStage GetCharacterStage(string characterId)
        {
            return engine.Knowledge.GetStage(characterId);
        }

        public void SetCharacterStage(string characterId, CharacterStage stage)
        {
            if (!string.IsNullOrEmpty(characterId))
            {
                engine.RecordStage(characterId, stage, StageChangeReason.Manual, CurrentAct);
            }
        }

        public void RaiseCharacterStage(string characterId, CharacterStage stage)
        {
            if (!string.IsNullOrEmpty(characterId) && GetCharacterStage(characterId) < stage)
            {
                engine.RecordStage(characterId, stage, StageChangeReason.Manual, CurrentAct);
            }
        }

        public bool HasTopic(string characterId, string topicId)
        {
            return topics.Contains(CharacterTopicKey(characterId, topicId));
        }

        public void MarkTopic(string characterId, string topicId)
        {
            topics.Add(CharacterTopicKey(characterId, topicId));
        }

        public int CountAskedTopics(string characterId)
        {
            int count = 0;
            CharacterTopic[] characterTopics = GameContent.GetTopics(characterId);
            for (int i = 0; i < characterTopics.Length; i++)
            {
                if (HasTopic(characterId, characterTopics[i].Id))
                {
                    count++;
                }
            }

            return count;
        }

        public bool HasInspected(string locationId, string hotspotId)
        {
            return inspectedHotspots.Contains(locationId + ":" + hotspotId);
        }

        public void MarkInspected(string locationId, string hotspotId)
        {
            if (!string.IsNullOrEmpty(locationId) && !string.IsNullOrEmpty(hotspotId))
            {
                inspectedHotspots.Add(locationId + ":" + hotspotId);
            }
        }

        public bool HasTalkedTo(string characterId)
        {
            return !string.IsNullOrEmpty(characterId) && talkedTo.Contains(characterId);
        }

        public void MarkTalkedTo(string characterId)
        {
            if (!string.IsNullOrEmpty(characterId))
            {
                talkedTo.Add(characterId);
            }
        }

        public bool HasUnlockedTopic(string characterId, string topicId)
        {
            return unlockedTopics.Contains(CharacterTopicKey(characterId, topicId));
        }

        public void UnlockTopic(string characterId, string topicId)
        {
            if (!string.IsNullOrEmpty(characterId) && !string.IsNullOrEmpty(topicId))
            {
                unlockedTopics.Add(CharacterTopicKey(characterId, topicId));
            }
        }

        public bool HasPresentedClue(string characterId, string clueId)
        {
            return !string.IsNullOrEmpty(characterId) &&
                   !string.IsNullOrEmpty(clueId) &&
                   presentedClues.Contains(CharacterTopicKey(characterId, clueId));
        }

        public void MarkCluePresented(string characterId, string clueId)
        {
            MarkCluePresented(characterId, clueId, null);
        }

        public void MarkCluePresented(string characterId, string clueId, string testimony)
        {
            if (string.IsNullOrEmpty(characterId) || string.IsNullOrEmpty(clueId))
            {
                return;
            }

            string key = CharacterTopicKey(characterId, clueId);
            presentedClues.Add(key);

            if (!string.IsNullOrEmpty(testimony))
            {
                presentedTestimony[key] = testimony;
            }
        }

        public string GetPresentedTestimony(string characterId, string clueId)
        {
            string testimony;
            return presentedTestimony.TryGetValue(CharacterTopicKey(characterId, clueId), out testimony)
                ? testimony
                : null;
        }

        public bool IsInterviewed(string characterId)
        {
            return interviewed.Contains(characterId);
        }

        public void SetInterviewed(string characterId, bool value)
        {
            if (value)
            {
                interviewed.Add(characterId);
            }
            else
            {
                interviewed.Remove(characterId);
            }
        }

        public int InterviewedCount => interviewed.Count;

        public bool HasFullInterview(string characterId)
        {
            if (string.IsNullOrEmpty(characterId))
            {
                return false;
            }

            for (int i = 0; i < GameContent.MainTopicIds.Length; i++)
            {
                if (!HasTopic(characterId, GameContent.MainTopicIds[i]))
                {
                    return false;
                }
            }

            return true;
        }

        public int FullInterviewCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < GameContent.Characters.Length; i++)
                {
                    if (HasFullInterview(GameContent.Characters[i].Id))
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        public int InvestigationStage
        {
            get
            {
                if (BodyPhase != BodyState.BodyFound)
                {
                    return 0;
                }

                return FullInterviewCount >= 3 ? 2 : 1;
            }
        }

        public bool HasContradiction(string contradictionId)
        {
            return engine.Knowledge.HasEstablishedContradiction(contradictionId);
        }

        public bool HasEstablishedContradiction(string contradictionId)
        {
            return engine.Knowledge.HasEstablishedContradiction(contradictionId);
        }

        public void EstablishContradiction(string contradictionId)
        {
            EstablishContradiction(contradictionId, null);
        }

        public void EstablishContradiction(string contradictionId, string actorId)
        {
            if (!string.IsNullOrEmpty(contradictionId))
            {
                engine.RecordContradictionEstablished(contradictionId, actorId, CurrentAct, CurrentLocationId);
            }
        }

        public void ResolveContradiction(string contradictionId)
        {
            if (!string.IsNullOrEmpty(contradictionId))
            {
                engine.RecordContradictionResolved(contradictionId, CurrentAct);
            }
        }

        public bool IsContradictionResolved(string contradictionId)
        {
            return engine.Knowledge.IsResolvedContradiction(contradictionId);
        }

        public ContradictionState GetContradictionState(ContradictionDefinition definition)
        {
            if (definition == null)
            {
                return ContradictionState.Locked;
            }

            if (engine.Knowledge.IsResolvedContradiction(definition.Id))
            {
                return ContradictionState.Resolved;
            }

            if (engine.Knowledge.HasEstablishedContradiction(definition.Id))
            {
                return ContradictionState.Established;
            }

            return GameContent.IsContradictionCandidate(this, definition)
                ? ContradictionState.Candidate
                : ContradictionState.Locked;
        }

        public int EstablishedContradictionCount => engine.Knowledge.EstablishedContradictionCount;

        public bool ToggleContradiction(string contradictionId)
        {
            if (engine.Knowledge.HasEstablishedContradiction(contradictionId))
            {
                engine.RecordContradictionResolved(contradictionId, CurrentAct);
                return false;
            }

            EstablishContradiction(contradictionId);
            return true;
        }

        public bool HasSuspectClue(string suspectId, string clueId)
        {
            HashSet<string> linked;
            return suspectClues.TryGetValue(suspectId, out linked) && linked.Contains(clueId);
        }

        public void LinkClueToSuspect(string suspectId, string clueId)
        {
            if (string.IsNullOrEmpty(suspectId) || string.IsNullOrEmpty(clueId))
            {
                return;
            }

            HashSet<string> linked;
            if (!suspectClues.TryGetValue(suspectId, out linked))
            {
                linked = new HashSet<string>();
                suspectClues.Add(suspectId, linked);
            }

            linked.Add(clueId);
        }

        public void UnlinkClueFromSuspect(string suspectId, string clueId)
        {
            HashSet<string> linked;
            if (suspectClues.TryGetValue(suspectId, out linked))
            {
                linked.Remove(clueId);
            }
        }

        public void Reset()
        {
            clues.Clear();
            topics.Clear();
            interviewed.Clear();
            inspectedHotspots.Clear();
            talkedTo.Clear();
            unlockedTopics.Clear();
            presentedClues.Clear();
            presentedTestimony.Clear();
            suspectClues.Clear();
            engine.Reset();
            engine.StartSession();
            CurrentAct = GameAct.Prologue;
            BodyPhase = BodyState.Hidden;
            ServiceDoorOpened = false;
            IntroCompleted = false;
            JournalUnlocked = false;
            GameEnded = false;
            CurrentLocationId = "yard";
            AccusedSuspectId = null;
        }

        private static string CharacterTopicKey(string characterId, string topicId)
        {
            return characterId + ":" + topicId;
        }
    }
}
