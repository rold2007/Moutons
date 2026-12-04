using System.Drawing;
using Moutons.Core;
using Xunit;

namespace Tests.Core;

public class EntityManagerTests
{
    [Fact]
    public void Constructor_StoresSheepEntitiesAndGrassPositions()
    {
        Sheep sheep = new Sheep(100, new Point(2, 3));
        Point grass = new Point(4, 5);
        Point fence = new Point(6, 7);
        var sheepEntities = System.Collections.Immutable.ImmutableHashSet.Create(sheep);
        var grassPositions = System.Collections.Immutable.ImmutableHashSet.Create(grass);
        var fencePositions = System.Collections.Immutable.ImmutableHashSet.Create(fence);

        EntityManager manager = new EntityManager(sheepEntities, grassPositions, fencePositions);

        Assert.Equal(sheepEntities, manager.SheepEntities);
        Assert.Equal(grassPositions, manager.GrassPositions);
        Assert.Equal(fencePositions, manager.FencePositions);
    }

    [Fact]
    public void Constructor_StoresSheepEntities()
    {
        Sheep sheep = new Sheep(75, new Point(2, 3));
        var sheepEntities = System.Collections.Immutable.ImmutableHashSet.Create(sheep);
        var grassPositions = System.Collections.Immutable.ImmutableHashSet<Point>.Empty;

        EntityManager manager = new EntityManager(
            sheepEntities,
            grassPositions,
            System.Collections.Immutable.ImmutableHashSet<Point>.Empty);

        Assert.Equal(sheepEntities, manager.SheepEntities);
    }
}
