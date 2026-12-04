using System.Collections.Immutable;
using System.Drawing;

namespace Moutons.Core;

public enum Direction
{
   Left,
   Right,
   Up,
   Down
}

public class GameLogic
{
   private readonly int worldWidth;
   private readonly int worldHeight;

   private EntityManager entities { get; }

   public ImmutableHashSet<Sheep> SheepEntities => entities.SheepEntities;
   public ImmutableHashSet<Point> GrassPositions => entities.GrassPositions;
   public ImmutableHashSet<Point> FencePositions => entities.FencePositions;

   public bool StateChanged(GameLogic other)
   {
      ArgumentNullException.ThrowIfNull(other);

      bool sheepPositionsChanged = !SheepEntities.Select(sheep => sheep.Position).ToHashSet()
         .SetEquals(other.SheepEntities.Select(sheep => sheep.Position));
      bool grassPositionsChanged = !GrassPositions.SetEquals(other.GrassPositions);
      bool fencePositionsChanged = !FencePositions.SetEquals(other.FencePositions);
      return sheepPositionsChanged || grassPositionsChanged || fencePositionsChanged;
   }

   public GameLogic(int worldWidth, int worldHeight)
   {
      this.worldWidth = worldWidth;
      this.worldHeight = worldHeight;
      entities = new EntityManager(ImmutableHashSet<Sheep>.Empty, ImmutableHashSet<Point>.Empty, ImmutableHashSet<Point>.Empty);
   }

   private GameLogic(int worldWidth, int worldHeight, EntityManager currentState)
   {
      this.worldWidth = worldWidth;
      this.worldHeight = worldHeight;
      entities = currentState;
   }

   public GameLogic MoveSheep(Direction direction)
   {
      Point delta = direction switch
      {
         Direction.Left => new Point(-1, 0),
         Direction.Right => new Point(1, 0),
         Direction.Up => new Point(0, -1),
         Direction.Down => new Point(0, 1),
         _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, "Unsupported direction.")
      };

      ImmutableHashSet<Sheep> newSheepEntities = entities.SheepEntities
         .Select(sheep => sheep with
         {
            Position = new Point(
               Math.Clamp(sheep.Position.X + delta.X, 1, worldWidth - 2),
               Math.Clamp(sheep.Position.Y + delta.Y, 1, worldHeight - 2))
         })
         .ToImmutableHashSet();
      return new GameLogic(worldWidth, worldHeight, new EntityManager(newSheepEntities, entities.GrassPositions, entities.FencePositions));
   }

   public GameLogic SpawnGrass(Point grassPosition)
   {
      return new GameLogic(worldWidth, worldHeight, new EntityManager(entities.SheepEntities, entities.GrassPositions.Add(grassPosition), entities.FencePositions));
   }

   public GameLogic SpawnSheep(Point point, int health = 100)
   {
      return new GameLogic(worldWidth, worldHeight, new EntityManager(entities.SheepEntities.Add(new Sheep(health, point)), entities.GrassPositions, entities.FencePositions));
   }

   public GameLogic SpawnFence(Point point)
   {
      return new GameLogic(worldWidth, worldHeight, new EntityManager(entities.SheepEntities, entities.GrassPositions, entities.FencePositions.Add(point)));
   }
}