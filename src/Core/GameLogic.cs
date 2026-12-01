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

   private EntityManager CurrentState { get; }
   // TODO The code already handles the previous displayed game logic, this previous states looks like another layer which complicates things.
   private EntityManager PreviousState { get; }

   // TODO These properties look like unit test helpers, consider moving them somewhere else.   
   public ImmutableHashSet<Sheep> SheepEntities => CurrentState.SheepEntities;
   public ImmutableHashSet<Sheep> PreviousSheepEntities => PreviousState.SheepEntities;
   public ImmutableHashSet<Point> GrassPositions => CurrentState.GrassPositions;
   public bool SheepPositionChanged => !SheepEntities.Select(sheep => sheep.Position).ToHashSet()
      .SetEquals(PreviousSheepEntities.Select(sheep => sheep.Position));

   public bool StateChanged(GameLogic other)
   {
      ArgumentNullException.ThrowIfNull(other);

      bool sheepPositionsChanged = !SheepEntities.Select(sheep => sheep.Position).ToHashSet()
         .SetEquals(other.SheepEntities.Select(sheep => sheep.Position));
      bool grassPositionsChanged = !GrassPositions.SetEquals(other.GrassPositions);
      return sheepPositionsChanged || grassPositionsChanged;
   }

   public GameLogic(int worldWidth, int worldHeight)
   {
      this.worldWidth = worldWidth;
      this.worldHeight = worldHeight;
      CurrentState = new EntityManager(ImmutableHashSet<Sheep>.Empty, ImmutableHashSet<Point>.Empty);
      PreviousState = new EntityManager(ImmutableHashSet<Sheep>.Empty, ImmutableHashSet<Point>.Empty);
   }

   private GameLogic(int worldWidth, int worldHeight, EntityManager currentState, EntityManager previousState)
   {
      this.worldWidth = worldWidth;
      this.worldHeight = worldHeight;
      CurrentState = currentState;
      PreviousState = previousState;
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

      ImmutableHashSet<Sheep> newSheepEntities = CurrentState.SheepEntities
         .Select(sheep => sheep with
         {
            Position = new Point(
               Math.Clamp(sheep.Position.X + delta.X, 1, worldWidth - 2),
               Math.Clamp(sheep.Position.Y + delta.Y, 1, worldHeight - 2))
         })
         .ToImmutableHashSet();
      return new GameLogic(worldWidth, worldHeight, new EntityManager(newSheepEntities, CurrentState.GrassPositions), CurrentState);
   }

   public GameLogic SpawnGrass(Point grassPosition)
   {
      return new GameLogic(worldWidth, worldHeight, new EntityManager(CurrentState.SheepEntities, CurrentState.GrassPositions.Add(grassPosition)), CurrentState);
   }

   public GameLogic SpawnSheep(Point point, int health = 100)
   {
      return new GameLogic(worldWidth, worldHeight, new EntityManager(CurrentState.SheepEntities.Add(new Sheep(health, point)), CurrentState.GrassPositions), CurrentState);
   }
}