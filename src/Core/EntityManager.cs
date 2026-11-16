using System.Collections.Immutable;
using System.Drawing;

namespace Moutons.Core;

public class EntityManager
{
    public ImmutableHashSet<Sheep> SheepEntities { get; }
    public ImmutableHashSet<Point> GrassPositions { get; }
    // TODO Add fences that cannot be crossed by sheeps.

    public EntityManager(ImmutableHashSet<Sheep> sheepEntities, ImmutableHashSet<Point> grassPositions)
    {
        SheepEntities = sheepEntities;
        GrassPositions = grassPositions;
    }
}
