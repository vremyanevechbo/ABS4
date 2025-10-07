using System;
using System.Collections.Generic;
namespace ArtStudio
{
    public interface IArt
    {
        void CreateLine(int startX, int startY, int endX, int endY);
        void CreateEllipse(int centerX, int centerY, int radius);
        void CreateSquare(int topLeftX, int topLeftY, int sideLength);
    }
    public class DrawingBoard : IArt
    {
        private List<string> drawings;
        public DrawingBoard()
        {
            drawings = new List<string>();
            Console.WriteLine("Доска для рисования создана");
        }
        public void CreateLine(int startX, int startY, int endX, int endY)
        {
            string line = $"Линия от ({startX},{startY}) до ({endX},{endY})";
            drawings.Add(line);
            Console.WriteLine($"Нарисовано: {line}");
        }
        public void CreateEllipse(int centerX, int centerY, int radius)
        {
            string ellipse = $"Эллипс в точке ({centerX},{centerY}) радиусом {radius}";
            drawings.Add(ellipse);
            Console.WriteLine($"Нарисован: {ellipse}");
        }
        public void CreateSquare(int topLeftX, int topLeftY, int sideLength)
        {
            string square = $"Квадрат в ({topLeftX},{topLeftY}) размером {sideLength}x{sideLength}";
            drawings.Add(square);
            Console.WriteLine($"Нарисован: {square}");
        }
        public void ShowAllDrawings()
        {
            Console.WriteLine("\nВсе рисунки на доске:");
            Console.WriteLine("=====================");
            if (drawings.Count == 0)
            {
                Console.WriteLine("Доска пустая");
                return;
            }
            for (int i = 0; i < drawings.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {drawings[i]}");
            }
        }
        public void ClearBoard()
        {
            drawings.Clear();
            Console.WriteLine("Доска очищена");
        }
    }
    class Program
    {
        static void Main()
        {
            DrawingBoard board = new DrawingBoard();
            Console.WriteLine("\nПроцесс рисования:");
            Console.WriteLine("======================================");
            IArt art = board;
            art.CreateLine(0, 0, 120, 120);
            art.CreateEllipse(60, 60, 20);
            art.CreateSquare(15, 15, 70);
            art.CreateLine(120, 120, 220, 60);
            art.CreateEllipse(180, 90, 25);
            board.ShowAllDrawings();
            Console.WriteLine("\nОчистка доски:");
            Console.WriteLine("==============");
            board.ClearBoard();
            board.ShowAllDrawings();
            Console.WriteLine("\nРисуем заново:");
            Console.WriteLine("==============================");
            art.CreateSquare(10, 10, 40);
            art.CreateEllipse(30, 30, 10);
            board.ShowAllDrawings();
        }
    }
}