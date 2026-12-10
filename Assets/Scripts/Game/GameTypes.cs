using System;
using System.Collections.Generic;

namespace BestJam.Game
{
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
    public sealed class CharacterTopic
    {
        public string Id;
        public string Label;
        public string Speaker;
        public string[] Lines;
        public string CodaStage1;
        public string CodaStage2;
        public string[] UnlockFrom;
        public string UnlockHint;
        public string Summary;
        public string RequiresClueId;
        public bool HiddenUntilUnlocked;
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
    }

    [Serializable]
    public sealed class ClueDefinition
    {
        public string Id;
        public string Title;
        public string Description;
        public string LocationId;
        public bool Mandatory;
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
        private readonly HashSet<string> contradictions = new HashSet<string>();
        private readonly HashSet<string> inspectedHotspots = new HashSet<string>();
        private readonly HashSet<string> talkedTo = new HashSet<string>();
        private readonly HashSet<string> unlockedTopics = new HashSet<string>();
        private readonly HashSet<string> presentedClues = new HashSet<string>();
        private readonly Dictionary<string, string> presentedTestimony = new Dictionary<string, string>();
        private readonly Dictionary<string, HashSet<string>> suspectClues = new Dictionary<string, HashSet<string>>();

        public bool BodyFound { get; set; }
        public bool IntroCompleted { get; set; }
        public bool JournalUnlocked { get; set; }
        public bool GameEnded { get; set; }
        public string CurrentLocationId { get; set; } = "yard";
        public string AccusedSuspectId { get; set; }

        public IEnumerable<string> FoundClues => clues;
        public IEnumerable<string> MarkedContradictions => contradictions;

        public bool HasClue(string clueId)
        {
            return !string.IsNullOrEmpty(clueId) && clues.Contains(clueId);
        }

        public bool AddClue(string clueId)
        {
            return !string.IsNullOrEmpty(clueId) && clues.Add(clueId);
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
            for (int i = 0; i < GameContent.GetTopics(characterId).Length; i++)
            {
                if (HasTopic(characterId, GameContent.GetTopics(characterId)[i].Id))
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

        public int InvestigationStage
        {
            get
            {
                if (!BodyFound)
                {
                    return 0;
                }

                return InterviewedCount >= 3 && FoundMandatoryClues() >= 6 ? 2 : 1;
            }
        }

        public bool HasContradiction(string contradictionId)
        {
            return contradictions.Contains(contradictionId);
        }

        public bool ToggleContradiction(string contradictionId)
        {
            if (contradictions.Contains(contradictionId))
            {
                contradictions.Remove(contradictionId);
                return false;
            }

            contradictions.Add(contradictionId);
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
            contradictions.Clear();
            inspectedHotspots.Clear();
            talkedTo.Clear();
            unlockedTopics.Clear();
            presentedClues.Clear();
            presentedTestimony.Clear();
            suspectClues.Clear();
            BodyFound = false;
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
