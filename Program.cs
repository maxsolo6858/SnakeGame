using System;
using System.Threading;



class Program
{
    static void Main()
    {
        Console.Title = "Змейка";
        Console.CursorVisible = false;
        Console.SetWindowSize(80, 25);
        Console.SetBufferSize(80, 25);




        int headX = 40;
        int headY = 12;



        int directionX = 1;
        int directionY = 0;

        while (true)
        {

            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);


                switch (key.Key)
                {
                    case ConsoleKey.UpArrow: 
                    if(directionX != 1)
                        {
                            directionX = 0;
                            directionY = -1;
                        }
                        break;

                    case ConsoleKey.DownArrow:

                    if(directionY != -1)
                        {
                            directionX = 0;
                            directionY = 1;
                        }
                        break;   
                    
                    case ConsoleKey.LeftArrow:

                    if(directionX != 1)
                        {
                            directionX = -1;
                            directionY = 0;
                        }
                        break;
                    
                    case ConsoleKey.RightArrow:
                    if(directionX != -1)
                        {
                            directionX = 1;
                            directionY = 0;
                        }
                        break;

                        case ConsoleKey.Escape:

                        return;


                } 
            }

            headX = headX + directionX;
            headY = headY + directionY;

            if(headX <= 0 || headX >= Console.WindowWidth - 1 ||
            headY <= 0 || headY >= Console.WindowHeight - 1)
            {
                Console.Clear();
                Console.SetCursorPosition(Console.WindowWidth / 2 - 10, 
                Console.WindowHeight / 2);
                Console.WriteLine("GAME OVER! Press any key to exit...");
                Console.ReadKey(true);
                break;
            }

            Console.Clear();

            for(int i = 0; i < Console.WindowWidth; i++)
            {
                Console.SetCursorPosition(i, 0);
                Console.Write('#');

                Console.SetCursorPosition(i, Console.WindowHeight - 1);
                Console.Write('#');
            }

            for (int i = 0; i < Console.WindowHeight; i++)
            {
                Console.SetCursorPosition(0, i);
                Console.Write('#');

                Console.SetCursorPosition(Console.WindowWidth - 1, i);
                Console.Write('#');
            }

            Console.SetCursorPosition(headX, headY);
            Console.Write('O');


            Thread.Sleep(100);
        }
    }
}