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

   // TODO Need to simplify this logic, it is becoming a mess.
   public ImmutableDictionary<System.Drawing.Point, Color> Render(GameLogic previousGameLogic, GameLogic currentGameLogic)
   {
      ImmutableHashSet<Point> currentSheepPositions = currentGameLogic.SheepEntities
         .Select(sheep => sheep.Position)
         .ToImmutableHashSet();
      ImmutableHashSet<Point> previousSheepPositions = previousGameLogic.SheepEntities
         .Select(sheep => sheep.Position)
         .ToImmutableHashSet();
      ImmutableHashSet<Point> newSheepPositions = currentSheepPositions.Except(previousSheepPositions);
      ImmutableHashSet<Point> newGrassPositions = currentGameLogic.GrassPositions.Except(previousGameLogic.GrassPositions);
      ImmutableHashSet<Point> currentFencePositions = currentGameLogic.FencePositions;
      ImmutableHashSet<Point> newFencePositions = currentFencePositions.Except(previousGameLogic.FencePositions);
      ImmutableHashSet<Point> oldFencePositions = previousGameLogic.FencePositions.Except(currentFencePositions);

      newGrassPositions = newGrassPositions.Except(currentSheepPositions);

      if (!newSheepPositions.IsEmpty || !newGrassPositions.IsEmpty || !newFencePositions.IsEmpty || !oldFencePositions.IsEmpty)
      {
         ImmutableHashSet<Point> oldSheepPositions = previousSheepPositions.Except(currentSheepPositions);

         foreach (Point oldSheepPosition in oldSheepPositions)
         {
            if (currentFencePositions.Contains(oldSheepPosition))
            {
               Buffer = Buffer.SetPixel(oldSheepPosition, FenceColor);
            }
            else if (currentGameLogic.GrassPositions.Contains(oldSheepPosition))
            {
               Buffer = Buffer.SetPixel(oldSheepPosition, Color.Green);
            }
            else
            {
               Buffer = Buffer.SetPixel(oldSheepPosition, Color.Black);
            }
         }

         foreach (Point oldFencePosition in oldFencePositions)
         {
            Color color = currentSheepPositions.Contains(oldFencePosition)
               ? Color.White
               : currentGameLogic.GrassPositions.Contains(oldFencePosition) ? Color.Green : Color.Black;
            Buffer = Buffer.SetPixel(oldFencePosition, color);
         }

         foreach (Point newGrassPosition in newGrassPositions)
         {
            Buffer = Buffer.SetPixel(newGrassPosition, currentFencePositions.Contains(newGrassPosition) ? FenceColor : Color.Green);
         }

         foreach (Point newFencePosition in newFencePositions)
         {
            Buffer = Buffer.SetPixel(newFencePosition, currentSheepPositions.Contains(newFencePosition) ? Color.White : FenceColor);
         }

         foreach (Point newSheepPosition in newSheepPositions)
         {
            Buffer = Buffer.SetPixel(newSheepPosition, Color.White);
         }

         ImmutableDictionary<System.Drawing.Point, Color> changedPixels = Buffer.Render();

         Buffer = Buffer.Reset();

         return changedPixels;
      }

      return [];
   }
}