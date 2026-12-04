using System.Collections.Immutable;
using System.Drawing;
using Moutons.Core;

namespace GameEngine;

public class GameRenderer
{
   private static readonly Color FenceColor = Color.FromArgb(48, 48, 48);
   private DisplayBuffer Buffer { get; set; }

   public GameRenderer(int width, int height)
   {
      Buffer = new DisplayBuffer(width, height);

      Buffer = Buffer.Clear(Color.Black);
   }

   public ImmutableDictionary<Point, Color> Render(GameLogic previousGameLogic, GameLogic currentGameLogic)
   {
      ImmutableHashSet<Point> previousSheepPositions = previousGameLogic.SheepEntities
         .Select(sheep => sheep.Position)
         .ToImmutableHashSet();
      ImmutableHashSet<Point> currentSheepPositions = currentGameLogic.SheepEntities
         .Select(sheep => sheep.Position)
         .ToImmutableHashSet();
      ImmutableHashSet<Point> changedPositions = previousSheepPositions.SymmetricExcept(currentSheepPositions)
         .Union(previousGameLogic.GrassPositions.SymmetricExcept(currentGameLogic.GrassPositions))
         .Union(previousGameLogic.FencePositions.SymmetricExcept(currentGameLogic.FencePositions));

      bool pixelsChanged = false;
      foreach (Point position in changedPositions)
      {
         Color previousColor = GetPixelColor(position, previousGameLogic, previousSheepPositions);
         Color currentColor = GetPixelColor(position, currentGameLogic, currentSheepPositions);

         if (previousColor != currentColor)
         {
            Buffer = Buffer.SetPixel(position, currentColor);
            pixelsChanged = true;
         }
      }

      if (!pixelsChanged)
      {
         return [];
      }

      ImmutableDictionary<Point, Color> changedPixels = Buffer.Render();
      Buffer = Buffer.Reset();
      return changedPixels;
   }

   private static Color GetPixelColor(
      Point position,
      GameLogic gameLogic,
      ImmutableHashSet<Point> sheepPositions)
   {
      if (sheepPositions.Contains(position))
      {
         return Color.White;
      }

      if (gameLogic.FencePositions.Contains(position))
      {
         return FenceColor;
      }

      return gameLogic.GrassPositions.Contains(position) ? Color.Green : Color.Black;
   }
}