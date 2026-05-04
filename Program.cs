using _3DArrayMover;

internal class Program
{
    private static bool gameOver;
    private static int highScore;
    private static ConsoleKeyInfo keyPressed;
    private static int moves;

    private static void Main(string[] args)
    {
        PlayingField.InitializePlayingField();

        do
        {
            Console.Clear();
            Console.WriteLine("3DArrayMover - version 1.0.117");
            Console.WriteLine("");
            Console.WriteLine("Highscore: " + highScore);
            Console.WriteLine("Moves: " + moves + (PlayingField.DidMonsterDestroyBoulder() ? " - Monster destroyed a boulder!" : ""));
            Console.WriteLine("");
            Console.Write(PlayingField.DrawPlayingField());

            // Evaluate collision (player might have moved into monster)
            if (PlayingField.MonsterAtePlayer())
            {
                gameOver = true;

                Console.WriteLine("Oh, no! Monster ate you in " + moves + " moves!");
                Thread.Sleep(1000);
                Console.WriteLine("Press any key to try again - ESC to exit.");
            }
            else
            {
                Console.WriteLine("Use cursor keys to move player horizontal and vertical.");
                Console.WriteLine("Press A to move a layer up - Z to move a layer down - ESC to exit.");
            }

            // Await key press
            keyPressed = Console.ReadKey();

            if (gameOver)
            {
                // Update highscore
                if (moves > highScore)
                {
                    highScore = moves;
                }

                // Restart game
                PlayingField.InitializePlayingField();
                gameOver = false;
                moves = 0;
            }
            else
            {
                moves++;

                // Evaluate key press
                switch (keyPressed.Key)
                {
                    case ConsoleKey.A:
                        PlayingField.MovePlayerLayerUp();
                        break;
                    case ConsoleKey.Z:
                        PlayingField.MovePlayerLayerDown();
                        break;
                    case ConsoleKey.DownArrow:
                        PlayingField.MovePlayerDown();
                        break;
                    case ConsoleKey.LeftArrow:
                        PlayingField.MovePlayerLeft();
                        break;
                    case ConsoleKey.RightArrow:
                        PlayingField.MovePlayerRight();
                        break;
                    case ConsoleKey.UpArrow:
                        PlayingField.MovePlayerUp();
                        break;
                }

                // Move monster
                PlayingField.MoveMonster();
            }
        }
        while (keyPressed.Key != ConsoleKey.Escape);

        Environment.Exit(0);
    }
}
