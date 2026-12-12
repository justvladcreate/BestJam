using System.Collections.Generic;

namespace BestJam.Game.Knowledge
{
    /// <summary>
    /// Append-only event log. The engine is the only writer.
    /// </summary>
    public sealed class EventStore
    {
        private readonly List<GameEvent> events = new List<GameEvent>();
        private readonly HashSet<string> eventIds = new HashSet<string>();

        public IReadOnlyList<GameEvent> Events => events;
        public int Count => events.Count;

        public bool Contains(string eventId)
        {
            return !string.IsNullOrEmpty(eventId) && eventIds.Contains(eventId);
        }

        public bool Append(GameEvent gameEvent)
        {
            if (gameEvent == null || string.IsNullOrEmpty(gameEvent.EventId))
            {
                return false;
            }

            if (!eventIds.Add(gameEvent.EventId))
            {
                return false;
            }

            gameEvent.Sequence = events.Count;
            events.Add(gameEvent);
            return true;
        }

        public void Clear()
        {
            events.Clear();
            eventIds.Clear();
        }
    }
}
