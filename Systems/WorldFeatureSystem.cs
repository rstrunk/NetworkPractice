using System;
using System.Linq;
using Microsoft.Xna.Framework;

namespace NetworkPractice
{
    public class WorldFeatureSystem
    {
        private WorldGrid _grid;
        private WorldState _gameState;
        private int _nextFeatureId;

        public WorldFeatureSystem(WorldGrid grid, WorldState gameState)
        {
            _grid = grid;
            _gameState = gameState;
        }

        public bool AddFeature(FeatureType type, Vector2 position)
        {
            if (!_grid.InBounds(position)) return false;
            Point gridPos = _grid.PointToTile(position);
            bool validFloor = false;
            int col = gridPos.X;
            int row = gridPos.Y;
            foreach (int i in _grid.FloorRows)
            {
                if (i == row)
                {
                    validFloor = true;
                    break;
                }
            }
            if (!validFloor)
            {
                throw new System.ArgumentException($"Invalid floor row for feature placement: {row}");
            }

            if (CheckForOverlap(type, col, row)) return false;

            switch (type)
            {
                case FeatureType.Wall:
                    {
                        AddWall(col, row);
                        break;
                    }
                default:
                    throw new System.ArgumentException($"Unsupported feature type: {type}");
            }

            FeatureState featureState = new FeatureState
            {
                Id = _nextFeatureId++,
                Type = type,
                Position = new System.Numerics.Vector2(position.X, position.Y)
            };
            _gameState.Features = _gameState.Features.Append(featureState).ToArray();
            return true;
        }

        public void RemoveFeature(int featureId)
        {
            FeatureState? featureToRemove = _gameState.Features.FirstOrDefault(f => f.Id == featureId);
            if (featureToRemove == null)
            {
                throw new System.ArgumentException($"Feature with ID {featureId} not found.");
            }

            Point gridPos = _grid.PointToTile(new Vector2(featureToRemove.Position.X, featureToRemove.Position.Y));
            int col = gridPos.X;
            int row = gridPos.Y;

            switch (featureToRemove.Type)
            {
                case FeatureType.Wall:
                    RemoveWall(col, row);
                    break;
                default:
                    throw new System.ArgumentException($"Unsupported feature type: {featureToRemove.Type}");
            }

            _gameState.Features = _gameState.Features.Where(f => f.Id != featureId).ToArray();
        }

        private void AddWall(int col, int row)
        {
            FeatureDefinition def = DefinitionRegistry.GetFeatureDefinition(FeatureType.Wall);

            for (int i = col; i < col + def.WidthInTiles; i++)
            {
                for (int j = row; j > row - def.HeightInTiles; j--)
                {
                    if (j == row - (def.HeightInTiles - 1))
                        _grid.SetTile(i, j, TileType.WallTop);
                    else if (i == col || i == col + def.WidthInTiles - 1)
                        _grid.SetTile(i, j, TileType.WallSide);
                    else
                        _grid.SetTile(i, j, TileType.Blocked);
                }
            }
        }

        private void RemoveWall(int col, int row)
        {
            FeatureDefinition def = DefinitionRegistry.GetFeatureDefinition(FeatureType.Wall);

            for (int i = col; i < col + def.WidthInTiles; i++)
            {
                for (int j = row; j > row - def.HeightInTiles; j--)
                {
                    if (j == row)
                        _grid.SetTile(i, j, TileType.Floor);
                    else
                        _grid.SetTile(i, j, TileType.Empty);
                }
            }
        }

        public bool CheckForOverlap(FeatureType featureType, int col, int row)
        {
            FeatureDefinition def = DefinitionRegistry.GetFeatureDefinition(featureType);
            foreach (var existingFeature in _gameState.Features)
            {
                Point existingGridPos = _grid.PointToTile(new Vector2(existingFeature.Position.X, existingFeature.Position.Y));
                if (existingGridPos.Y != row) continue;

                FeatureDefinition existingDef = DefinitionRegistry.GetFeatureDefinition(existingFeature.Type);

                if (col < existingGridPos.X + existingDef.WidthInTiles &&
                    col + def.WidthInTiles > existingGridPos.X)
                {
                    return true;
                }
            }
            return false;
        }

        public Vector2 FindSpawnPosition(int floor = 0)
        {
            if (floor == 0)
            {
                Random rand = new Random();
                floor = rand.Next(2, _grid.Floors + 1);
            }

            int floorRow = _grid.FloorRows[floor - 1];
            int col;
            bool validColumn;

            Random randomColumn = new Random();
            do
            {
                col = randomColumn.Next(1, _grid.Columns - 1);
                validColumn = true;

                foreach (var feature in _gameState.Features)
                {
                    Point featureGridPos = _grid.PointToTile(new Vector2(feature.Position.X, feature.Position.Y));
                    if (featureGridPos.Y != floorRow) continue;

                    FeatureDefinition def = DefinitionRegistry.GetFeatureDefinition(feature.Type);
                    if (!def.SafeToSpawn &&
    col >= featureGridPos.X &&
    col < featureGridPos.X + def.WidthInTiles)
                    {
                        validColumn = false;
                        break;
                    }
                }
            } while (!validColumn);

            return new Vector2(col * _grid.TileSize, floorRow * _grid.TileSize);
        }
    }
}