using System.Collections.Immutable;
using System.Drawing;
using GameEngine;
using Moutons.Core;
using Xunit;

namespace Tests.GameEngine;

public class GameRendererTests
{
    [Fact]
    public void Render_DrawsGrassGreenSheepWhiteAndFencesGray()
    {
        GameRenderer renderer = new GameRenderer(20, 20);
        Point sheepPosition = new Point(1, 1);
        Point grassPosition = new Point(5, 5);
        Point fencePosition = new Point(0, 0);
        GameLogic previous = new GameLogic(20, 20);
        GameLogic current = previous
            .SpawnSheep(sheepPosition)
            .SpawnGrass(grassPosition)
            .SpawnFence(fencePosition);

        ImmutableDictionary<Point, Color> rendered = renderer.Render(previous, current);

        Assert.Equal(Color.Green, rendered[grassPosition]);
        Assert.Equal(Color.White, rendered[sheepPosition]);
        Assert.Equal(Color.FromArgb(48, 48, 48), rendered[fencePosition]);
    }

    [Fact]
    public void Render_DrawsFenceAcrossEveryBoundaryPosition()
    {
        const int width = 8;
        const int height = 6;
        GameRenderer renderer = new GameRenderer(width, height);
        GameLogic previous = new GameLogic(width, height);
        GameLogic current = previous;

        for (int x = 0; x < width; x++)
        {
            current = current.SpawnFence(new Point(x, 0));
            current = current.SpawnFence(new Point(x, height - 1));
        }

        for (int y = 1; y < height - 1; y++)
        {
            current = current.SpawnFence(new Point(0, y));
            current = current.SpawnFence(new Point(width - 1, y));
        }

        ImmutableDictionary<Point, Color> rendered = renderer.Render(previous, current);
        Color fenceColor = Color.FromArgb(48, 48, 48);

        for (int x = 0; x < width; x++)
        {
            Assert.Equal(fenceColor, rendered[new Point(x, 0)]);
            Assert.Equal(fenceColor, rendered[new Point(x, height - 1)]);
        }

        for (int y = 1; y < height - 1; y++)
        {
            Assert.Equal(fenceColor, rendered[new Point(0, y)]);
            Assert.Equal(fenceColor, rendered[new Point(width - 1, y)]);
        }
    }

    [Fact]
    public void Render_ClearsRemovedFence()
    {
        GameRenderer renderer = new GameRenderer(20, 20);
        Point fencePosition = new Point(0, 0);
        GameLogic previous = new GameLogic(20, 20).SpawnFence(fencePosition);

        ImmutableDictionary<Point, Color> rendered = renderer.Render(previous, new GameLogic(20, 20));

        Assert.Equal(Color.Black, rendered[fencePosition]);
    }

    [Fact]
    public void Render_DoesNotRedrawFenceAddedUnderSheep()
    {
        GameRenderer renderer = new GameRenderer(20, 20);
        Point position = new Point(5, 5);
        GameLogic previous = new GameLogic(20, 20).SpawnSheep(position);
        GameLogic current = previous.SpawnFence(position);

        ImmutableDictionary<Point, Color> rendered = renderer.Render(previous, current);

        Assert.Empty(rendered);
    }

    [Fact]
    public void Render_ClearsPreviousSheepPositionToGrass()
    {
        GameRenderer renderer = new GameRenderer(20, 20);
        Point previousPosition = new Point(5, 5);
        Point sheepPosition = new Point(6, 5);
        GameLogic previous = new GameLogic(20, 20)
            .SpawnGrass(previousPosition)
            .SpawnSheep(previousPosition);

        ImmutableDictionary<Point, Color> rendered = renderer.Render(previous, previous.MoveSheep(Direction.Right));

        Assert.Equal(Color.Green, rendered[previousPosition]);
        Assert.Equal(Color.White, rendered[sheepPosition]);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(19, 0)]
    [InlineData(0, 19)]
    [InlineData(19, 19)]
    [InlineData(10, 0)]
    [InlineData(10, 19)]
    [InlineData(0, 10)]
    [InlineData(19, 10)]
    public void Render_DrawsSheepAtBoundaryCoordinates(int x, int y)
    {
        GameRenderer renderer = new GameRenderer(20, 20);
        Point sheepPosition = new Point(x, y);
        GameLogic empty = new GameLogic(20, 20);
        GameLogic current = empty.SpawnSheep(sheepPosition);

        ImmutableDictionary<Point, Color> rendered = renderer.Render(empty, current);

        Assert.Equal(Color.White, rendered[sheepPosition]);
    }

    [Fact]
    public void Render_MultipleCallsOnlyReturnChangesFromCurrentFrame()
    {
        GameRenderer renderer = new GameRenderer(20, 20);
        Point firstPosition = new Point(5, 5);
        Point secondPosition = new Point(6, 5);
        Point thirdPosition = new Point(7, 5);
        GameLogic first = new GameLogic(20, 20).SpawnSheep(firstPosition);
        GameLogic second = first.MoveSheep(Direction.Right);
        GameLogic third = second.MoveSheep(Direction.Right);

        renderer.Render(first, second);
        ImmutableDictionary<Point, Color> rendered = renderer.Render(second, third);

        Assert.Equal(Color.Black, rendered[secondPosition]);
        Assert.Equal(Color.White, rendered[thirdPosition]);
        Assert.DoesNotContain(firstPosition, rendered.Keys);
    }

    [Fact]
    public void Render_ReturnsEmptyWhenStateHasNotChanged()
    {
        GameRenderer renderer = new GameRenderer(20, 20);
        GameLogic gameLogic = new GameLogic(20, 20).SpawnSheep(new Point(10, 10));

        Assert.Empty(renderer.Render(gameLogic, gameLogic));
    }

    [Fact]
    public void Render_ReturnsImmutableDictionary()
    {
        GameRenderer renderer = new GameRenderer(20, 20);
        GameLogic previous = new GameLogic(20, 20).SpawnSheep(new Point(5, 5));
        GameLogic current = new GameLogic(20, 20).SpawnSheep(new Point(10, 10));

        IDictionary<Point, Color> rendered = renderer.Render(previous, current);

        Assert.Throws<NotSupportedException>(() => rendered.Add(new Point(0, 0), Color.White));
    }
}
