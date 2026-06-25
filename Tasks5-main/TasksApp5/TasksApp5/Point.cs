namespace TasksApp5
{
    public struct Point
    {
        public int X;
        public int Y;

        public void Move(int deltaX, int deltaY)
        {
            X += deltaX;
            Y += deltaY;
        }

        public string PrintCoordinates()
        {
            return $"Точка: ({X}, {Y})";
        }
    }
}