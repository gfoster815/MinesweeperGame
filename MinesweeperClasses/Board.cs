using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinesweeperClasses
{
    public class Board
    {
        public int Size { get; set; }
        public float Difficulty {  get; set; }
        public Cell[,] Cells { get; set; }
        public int RewardsRemaining { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public enum GameStatus { InProgress, Won, Lost}

        Random random = new Random();


        public Board(int Size, float Difficulty)
        {
            this.Size = Size;
            this.Difficulty = Difficulty;
            Cells = new Cell[Size, Size];
            RewardsRemaining = 0;
            InitializeBoard(Size, Difficulty);
        }

        private void InitializeBoard(int Size, float Difficulty)
        {
            SetupBombs(Size, Difficulty);
            SetupRewards();
            CalculateNumberOfBombNeighbors();
            StartTime = DateTime.Now;
        }

        public void UseSpecialBonus()
        {

        }

        public int DetermineFinalScore()
        {
            return 0;
        }

        private bool IsCellOnBoard(int row, int col)
        {
            return false;
        }

        private void CalculateNumberOfBombNeighbors()
        {
            (int rowOffset, int colOffset)[] directions = new (int, int)[]
                {
                    (-1, -1), (-1, 0), (-1, +1), (0, -1), (0, +1), (+1, -1), (+1, 0), (+1, +1)
                };

            for (int row = 0; row < Size; row++)
            {
                for (int col = 0; col < Size; col++)
                {
                    int bombCount = 0;

                    foreach (var dir in directions)
                    {
                        int newRow = row + dir.rowOffset;
                        int newCol = col + dir.colOffset;

                        if (newRow >= 0 && newRow < Size && newCol >= 0 && newCol < Size)
                        {
                            if (Cells[newRow, newCol].IsBomb)
                            {
                                bombCount++;
                            }
                        }
                    }
                    Cells[row, col].NumberOfBombNeighbors = bombCount;
                }
            }
        }

        private void SetupBombs(int Size, float Difficulty)
        {
            int totalCells = Size * Size;
            int bombCount = (int)Math.Round(Size * Size * Difficulty);

            List<int> bombPositions = Enumerable.Range(0, totalCells)
            .OrderBy(x => random.Next())
            .Take(bombCount)
            .ToList();

            for (int row = 0; row < Size; row++)
            {
                for (int col = 0; col < Size; col++)
                {
                    int index = row * Size + col;
                    bool hasMine = bombPositions.Contains(index);

                    Cells[row, col] = new Cell(row, col, hasMine);
                }
            }
        }

        private void SetupRewards()
        {

        }

        public GameStatus DetermineGameState()
        {
            return GameStatus.InProgress;
        }
    }
}
