using System.Numerics;

namespace NetworkPractice
{
    public class PresentationManager
    {
        private FootstepTracker? _footstepTracker;
        private readonly AudioManager _audioManager;
        private Vector2 _lastListenerPosition;

        public PresentationManager()
        {
            _audioManager = new AudioManager();
        }

        public void EnterWorld(WorldState state, WorldGrid grid)
        {
            _footstepTracker = new FootstepTracker(state, grid);
        }

        public void Update(WorldState state, int? controlledEntityId)
        {
            _footstepTracker?.Update(state);

            if (controlledEntityId is int controlledId && state.TryGetEntity(controlledId, out var entity))
            {
                _lastListenerPosition = entity.Position;
            }

            _audioManager.Update(state, _lastListenerPosition);
        }
    }
}