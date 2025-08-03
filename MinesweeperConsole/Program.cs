using MinesweeperClasses;
using System.Drawing;

namespace MinesweeperConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Welcome to Minesweeper!");

            Board board = new Board(10, 0.1f);
            Console.WriteLine("Here is the answer key for the first board");
            PrintAnswers(board);


            board = new Board(20, 0.22f);
            Console.WriteLine("Here is the answer key for the second board");
            PrintAnswers(board);
        }

        public static void PrintAnswers(Board board)
        {
            Console.Write("   ");
            for (int i = 0; i < board.Size; i++)
            {
                if (i < 9)
                {
                    Console.Write("  " + i + " ");
                }
                else
                {
                    Console.Write("  " + i);
                }
            }
            Console.Write("\n");

  

            for (int col = 0; col < board.Size; col++)
            {
                Console.Write("   ");
                for (int row = 0; row < board.Size; row++)
                {
                    Console.Write("+---");
                }
                Console.Write("+\n");

                if (col < 10)
                {
                    Console.Write(" " + col + " ");
                }
                else
                {
                    Console.Write(col + " ");
                }


                for (int row = 0; row < board.Size; row++)
                {
                    if (board.Cells[col, row].IsBomb)
                    {
                        Console.Write("| ");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("B");
                        Console.ResetColor();
                        Console.Write(" ");
                    }
                    else if (board.Cells[col, row].NumberOfBombNeighbors > 0)
                    {
                        Console.Write("| " + board.Cells[col,row].NumberOfBombNeighbors + " ");
                    }
                    else if (board.Cells[col, row].NumberOfBombNeighbors == 0)
                    {
                        Console.Write("| " + "." + " ");
                    }
                }
                Console.Write("|\n");

                
            }
            Console.Write("   ");

            for (int j = 0; j < board.Size; j++)
            {
                Console.Write("+---");
            }
            Console.Write("+\n\n");
        }
    }
}