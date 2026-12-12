using System;
using System.Collections.Generic;

namespace BestJam.Game.Knowledge
{
    public enum GameEventType
    {
        SessionStarted = 0,
        ActChanged = 1,
        ObjectInspected = 2,
        EvidenceDiscovered = 3,
        TopicAsked = 4,
        EvidencePresented = 5,
        BodyDiscovered = 6,
        ContradictionEstablished = 7,
        ContradictionResolved = 8,
        StageChanged = 9,
        FactLearned = 10,
        ClaimRecorded = 11,
        FinalReveal = 12,
        VerdictUnlocked = 13,
        ClaimCorrected = 14
    }

    public enum KnowledgeLayer
    {
        WorldTruth = 0,
        PlayerDiscovery = 1,
        DetectiveKnowledge = 2,
        CharacterKnowledge = 3,
        FilmScriptTruth = 4
    }

    public enum ClaimPolarity
    {
        Positive = 0,
        Negative = 1,
        Uncertain = 2
    }

    public enum FactConfidence
    {
        Observed = 0,
        Reported = 1,
        Documented = 2,
        Inferred = 3,
        Unverified = 4
    }

    public enum StageChangeReason
    {
        BaseTopic = 0,
        FollowUpTopic = 1,
        RelevantEvidence = 2,
        Contradiction = 3,
        Manual = 4
    }

    public sealed class GameEvent
    {
        public string EventId;
        public GameEventType Type;
        public SourceType SourceType = SourceType.System;
        public string SourceId;
        public string ActorId;
        public string TargetId;
        public string LocationId;
        public GameAct Act = GameAct.Prologue;
        public int Sequence;
        public string[] FactIds;
        public string[] ClaimIds;
        public ClaimPolarity Polarity = ClaimPolarity.Positive;
        public bool IsCorrection;
        public string CorrectedClaimId;
        public bool IsBaseTopic;
        public bool IsRelevant = true;
        public CharacterStage Stage = CharacterStage.Unmet;
        public StageChangeReason StageReason = StageChangeReason.Manual;
        public string Payload;
        public string[] VisibilityScopes;
    }

    public sealed class FactRecord
    {
        public string FactId;
        public string Proposition;
        public string SourceId;
        public SourceType SourceType;
        public FactConfidence Confidence;
        public KnowledgeLayer Layer;
        public string OwnerCharacterId;
        public GameAct LearnedAtAct;
        public int Sequence;
        public string[] VisibilityScopes;
        public string Key;
    }

    public sealed class ClaimRecord
    {
        public string ClaimId;
        public string CharacterId;
        public string PropositionId;
        public ClaimPolarity Polarity;
        public string SourceLineId;
        public GameAct AtAct;
        public int Sequence;
        public bool IsCorrection;
        public string CorrectedClaimId;
        public string Key;
    }

    public readonly struct StageChange
    {
        public readonly string CharacterId;
        public readonly CharacterStage From;
        public readonly CharacterStage To;
        public readonly StageChangeReason Reason;

        public StageChange(string characterId, CharacterStage from, CharacterStage to, StageChangeReason reason)
        {
            CharacterId = characterId;
            From = from;
            To = to;
            Reason = reason;
        }
    }

    public sealed class EventResult
    {
        public GameEvent Event;
        public bool IsDuplicate;
        public readonly List<string> NewFactIds = new List<string>();
        public readonly List<string> NewClaimIds = new List<string>();
        public readonly List<StageChange> StageChanges = new List<StageChange>();
        public readonly List<string> NewContradictions = new List<string>();
        public readonly List<string> Notifications = new List<string>();
    }
}
