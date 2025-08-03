namespace MinesweeperClasses
{
    public class Cell
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public bool IsVisited { get; set; }
        public bool IsBomb { get; set; }
        public bool IsFlagged { get; set; }
        public int NumberOfBombNeighbors { get; set; }
        public bool HasSpecialReward { get; set; }

        public Cell(int Row, int Column, bool IsBomb)
        {
            this.Row = Row;
            this.Column = Column;
            this.IsBomb = IsBomb;
            IsVisited = false;
            IsFlagged = false;
            NumberOfBombNeighbors = 0;
            HasSpecialReward = false;
    }
    }


}