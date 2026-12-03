using System;

namespace DungeonRider.Core.Maps
{
    public class DungeonMap
    {
        private readonly char[,] fields;

        public int Width
        {
            get
            {
                return fields.GetLength(1);
            }
        }

        public int Height
        {
            get
            {
                return fields.GetLength(0);
            }
        }

        public DungeonMap(int width, int height)
        {
            width = Math.Max(width, 3);
            height = Math.Max(height, 3);

            fields = new char[height, width];

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (IsEdge(x, y))
                    {
                        fields[y, x] = '#';
                    }
                    else
                    {
                        fields[y, x] = '.';
                    }
                }
            }
        }

        public char GetField(int x, int y)
        {
            if (IsInside(x, y))
            {
                return fields[y, x];
            }

            return '#';
        }

        public void SetField(int x, int y, char symbol)
        {
            if (IsInside(x, y))
            {
                fields[y, x] = symbol;
            }
        }

        public bool IsInside(int x, int y)
        {
            return x >= 0 && x < Width && y >= 0 && y < Height;
        }

        public bool IsWalkable(int x, int y)
        {
            return IsInside(x, y) && fields[y, x] != '#';
        }

        private bool IsEdge(int x, int y)
        {
            return x == 0 || x == Width - 1 || y == 0 || y == Height - 1;
        }
    }
}


