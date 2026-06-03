using System.Collections.Generic;

namespace NetworkPractice
{
    public class ApplyInputSystem
    {
        private WorldState _gameState;
        private Dictionary<string, EntityDefinition> _definitions;

        public ApplyInputSystem(Dictionary<string, EntityDefinition> definitions, WorldState gameState)
        {
            _definitions = definitions;
            _gameState = gameState;
        }

        public void Update(ControllerInput[] inputs)
        {
            Dictionary<string, ControllerInput> inputMap = new();
            foreach (ControllerInput input in inputs)
            {
                if (input.EntityId != null)
                    inputMap[input.EntityId] = input;
            }

            foreach (EntityState entity in _gameState.Entities)
            {
                if (inputMap.TryGetValue(entity.Id ?? "", out ControllerInput input))
                    ApplyInput(entity, input);
            }
        }

        private void ApplyInput(EntityState entity, ControllerInput input)
        {
            if (_definitions.TryGetValue(entity.Type ?? "", out EntityDefinition? definition) &&
                definition is ControllableDefinition controllable)
            {
                if (input.MoveRight)
                    entity.Velocity.X = controllable.MoveSpeed;
                else if (input.MoveLeft)
                    entity.Velocity.X = -controllable.MoveSpeed;
                else
                    entity.Velocity.X = 0f;

                if (input.Jump && entity.Grounded)
                {
                    AudioService.Post(AudioEvent.StaticListener("jump"));
                    entity.Velocity.Y = controllable.JumpForce;
                    entity.Grounded = false;
                }
            }
        }
    }
}