using System.Collections.Immutable;
using System.Drawing;

namespace Moutons.Core;

public class EntityManager
{
    public ImmutableHashSet<Sheep> SheepEntities { get; }
    public ImmutableHashSet<Point> GrassPositions { get; }
    public ImmutableHashSet<Point> FencePositions { get; }

    public EntityManager(ImmutableHashSet<Sheep> sheepEntities, ImmutableHashSet<Point> grassPositions, ImmutableHashSet<Point> fencePositions)
    {
        SheepEntities = sheepEntities;
        GrassPositions = grassPositions;
        FencePositions = fencePositions;
    }
}
