using System;
using System.Collections.Generic; // Добавили для работы со списками List
using System.Threading;

class Program
{
    static void Main()
    {
        Console.Title = "Змейка";
        Console.CursorVisible = false;
        Console.SetWindowSize(80, 25);
        Console.SetBufferSize(80, 25);

    
        List<(int X, int Y)> snake = new List<(int, int)>();
        
        
        snake.Add((40, 12));
        
       
        snake.Add((39, 12)); 
        snake.Add((38, 12)); 
     

        int directionX = 1;
        int directionY = 0;

        while (true)
        {
            
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                switch (key.Key)
                {
                    case ConsoleKey.UpArrow: directionX = 0; directionY = -1; break;
                    case ConsoleKey.DownArrow: directionX = 0; directionY = 1; break;
                    case ConsoleKey.LeftArrow: directionX = -1; directionY = 0; break;
                    case ConsoleKey.RightArrow: directionX = 1; directionY = 0; break;
                }
            }

            
            var head = snake[0];
            
            // Вычисляем, где будет новая голова
            int newHeadX = head.X + directionX;
            int newHeadY = head.Y + directionY;
            
           
            snake.Insert(0, (newHeadX, newHeadY));
            
           
            snake.RemoveAt(snake.Count - 1);
         

            Console.Clear();

            // Рисуем границы (код тот же)
            for (int i = 0; i < Console.WindowWidth; i++)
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

            // === ИЗМЕНЕНИЯ В ОТРИСОВКЕ ===
            // Рисуем всю змейку в цикле
            // Переменная segment будет по очереди принимать значения всех элементов списка
            foreach (var segment in snake)
            {
                Console.SetCursorPosition(segment.X, segment.Y);
                Console.Write('O'); // Каждый сегмент рисуем как O
            }
            // ===========================

            Thread.Sleep(100);
        }
    }
}
