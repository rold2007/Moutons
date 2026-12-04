using GameEngine;
using Moutons.Core;
using Spectre.Console;
using System.Drawing;
using System.Diagnostics;
using DrawingColor = System.Drawing.Color;

namespace Moutons.UI;

public class GameApp
{
   private readonly int canvasWidth;
   private readonly int canvasHeight;

   private GameLogic gameLogic;
   private GameLogic lastDisplayedGameLogic;
   private GameRenderer renderer;
   private Dictionary<Point, DrawingColor> pixels = new Dictionary<Point, DrawingColor>();
   private Stopwatch timer;
   private int frameCount;
   private long startElapsedMilliseconds;
   private bool renderGame;
   private bool updateDisplay;

   public GameApp(int canvasWidth, int canvasHeight)
   {
      this.canvasWidth = canvasWidth;
      this.canvasHeight = canvasHeight;

      gameLogic = new GameLogic(canvasWidth, canvasHeight);
      lastDisplayedGameLogic = gameLogic;
      renderer = new GameRenderer(canvasWidth, canvasHeight);

      gameLogic = gameLogic.SpawnSheep(new Point(1, 1));
      gameLogic = gameLogic.SpawnGrass(new Point(10, 10));
      gameLogic = gameLogic.SpawnGrass(new Point(10, 11));
      gameLogic = gameLogic.SpawnGrass(new Point(10, 12));
      gameLogic = gameLogic.SpawnGrass(new Point(11, 10));
      gameLogic = gameLogic.SpawnGrass(new Point(11, 11));
      gameLogic = gameLogic.SpawnGrass(new Point(11, 12));
      gameLogic = gameLogic.SpawnGrass(new Point(12, 10));
      gameLogic = gameLogic.SpawnGrass(new Point(12, 11));
      gameLogic = gameLogic.SpawnGrass(new Point(12, 12));
      gameLogic = gameLogic.SpawnGrass(new Point(13, 11));

      for (int x = 0; x < canvasWidth; x++)
      {
         gameLogic = gameLogic.SpawnFence(new Point(x, 0));
         gameLogic = gameLogic.SpawnFence(new Point(x, canvasHeight - 1));
      }

      for (int y = 1; y < canvasHeight - 1; y++)
      {
         gameLogic = gameLogic.SpawnFence(new Point(0, y));
         gameLogic = gameLogic.SpawnFence(new Point(canvasWidth - 1, y));
      }

      timer = Stopwatch.StartNew();
      frameCount = 0;
      startElapsedMilliseconds = 0;
      renderGame = true;
      updateDisplay = true;
   }

   public void Run(Layout layout, LiveDisplayContext ctx)
   {
      layout["Top"].Update(Align.Center(new Markup("[grey]Starting...[/]")));

      while (true)
      {
         frameCount++;
         long elapsedMilliseconds = timer.ElapsedMilliseconds;
         long timeSinceLastFPSUpdate = elapsedMilliseconds - startElapsedMilliseconds;

         if (timeSinceLastFPSUpdate > 250)
         {
            UpdateFpsDisplay(layout, elapsedMilliseconds);
         }

         if (renderGame)
         {
            RenderGameFrame(layout);
         }

         if (updateDisplay)
         {
            ctx.Refresh();
            updateDisplay = false;
         }

         HandlePlayerInput();
      }
   }

   private void UpdateFpsDisplay(Layout layout, long elapsedMilliseconds)
   {
      int fps = (int)Math.Round(frameCount / (elapsedMilliseconds / 1000.0));
      layout["Top"].Update(Align.Center(new Markup($"[grey]|[/] {fps} FPS")));
      frameCount = 0;
      startElapsedMilliseconds = elapsedMilliseconds;
      updateDisplay = true;
   }

   private void RenderGameFrame(Layout layout)
   {
      foreach (KeyValuePair<Point, DrawingColor> changedPixel in renderer.Render(lastDisplayedGameLogic, gameLogic))
      {
         pixels[changedPixel.Key] = changedPixel.Value;
      }

      layout["Bottom"].Update(new Markup(ConsoleUtils.BuildCanvasMarkup(canvasWidth, canvasHeight, pixels)));
      lastDisplayedGameLogic = gameLogic;
      renderGame = false;
      updateDisplay = true;
   }

   private void HandlePlayerInput()
   {
      if (AnsiConsole.Console.Input.IsKeyAvailable())
      {
         ConsoleKeyInfo? key = AnsiConsole.Console.Input.ReadKey(true);

         if (!key.HasValue)
         {
            return;
         }

         if (key.Value.Key == ConsoleKey.Escape)
         {
            Environment.Exit(0);
         }

         // TODO Add logic to limit the sheep speed.
         gameLogic = key.Value.Key switch
         {
            ConsoleKey.LeftArrow => gameLogic.MoveSheep(Direction.Left),
            ConsoleKey.RightArrow => gameLogic.MoveSheep(Direction.Right),
            ConsoleKey.UpArrow => gameLogic.MoveSheep(Direction.Up),
            ConsoleKey.DownArrow => gameLogic.MoveSheep(Direction.Down),
            _ => gameLogic
         };

         if (gameLogic.StateChanged(lastDisplayedGameLogic))
         {
            renderGame = true;
         }
      }
   }
}
