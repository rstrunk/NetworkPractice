using System.Collections.Generic;

namespace NetworkPractice
{
    public static class TileRegistry
    {
        private static readonly Dictionary<TileType, TileDefinition> _definitions = new()
        {
            [TileType.Empty] = new TileDefinition { IsPassable = true },
            [TileType.Floor] = new TileDefinition { IsPassable = false, FootstepSound = SoundId.FootstepFloor },
            [TileType.Ladder] = new TileDefinition { IsPassable = true, IsClimbable = true, FootstepSound = SoundId.FootstepLadder },
            [TileType.WallTop] = new TileDefinition { IsPassable = false, IsPlatform = true, FootstepSound = SoundId.FootstepWall },
            [TileType.WallSide] = new TileDefinition { IsPassable = true, IsClimbable = true, FootstepSound = SoundId.FootstepWallSide },            
            [TileType.WallPlatform] = new TileDefinition { IsPassable = false, IsPlatform = true, FootstepSound = SoundId.FootstepWall },
            [TileType.Blocked] = new TileDefinition { IsPassable = false },
            [TileType.Ice] = new TileDefinition { IsPassable = false, SpeedMultiplier = 1.5f, FootstepSound = SoundId.FootstepIce },
            [TileType.Lava] = new TileDefinition { IsPassable = true, DoesDamage = true, FootstepSound = SoundId.FootstepLava },
            [TileType.PitSide] = new TileDefinition { IsPassable = true, IsClimbable = true, FootstepSound = SoundId.FootstepPitSide },
            [TileType.PitBottom] = new TileDefinition { IsPassable = false, DoesDamage = false, FootstepSound = SoundId.FootstepPitBottom }
        };

        public static TileDefinition Get(TileType type) => _definitions[type];
    }
}