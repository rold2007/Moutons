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
        var sheepEntities = System.Collections.Immutable.ImmutableHashSet.Create(sheep);
        var grassPositions = System.Collections.Immutable.ImmutableHashSet.Create(grass);

        EntityManager manager = new EntityManager(sheepEntities, grassPositions);

        Assert.Equal(sheepEntities, manager.SheepEntities);
        Assert.Equal(grassPositions, manager.GrassPositions);
    }

    [Fact]
    public void Constructor_StoresSheepEntities()
    {
        Sheep sheep = new Sheep(75, new Point(2, 3));
        var sheepEntities = System.Collections.Immutable.ImmutableHashSet.Create(sheep);
        var grassPositions = System.Collections.Immutable.ImmutableHashSet<Point>.Empty;

        EntityManager manager = new EntityManager(sheepEntities, grassPositions);

        Assert.Equal(sheepEntities, manager.SheepEntities);
    }
}
