using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SandSpiel
{
    public class block
    {
        int[,] TBlock = 
        {
           { 1, 1, 1, 1},
           { 1, 1, 1, 1},
           { 0, 1, 1, 0},
           { 0, 1, 1, 0},
        };

        Point pos = new Point();
        int type = 0;
        int rotation = 0;
        Color blockColor;
        tile[,] tiles;
        int[,] selLayout;

        public block(Point pos, int type, int rotation, Color blockColor, tile[,] tiles)
        {
            this.pos = pos;
            this.type = type;
            this.rotation = rotation;
            this.blockColor = blockColor;
            this.tiles = tiles;

            switch (this.type) 
            {
                case 0: 
                    selLayout = TBlock; 
                    break;
            }

            spawnBlock();
        }

        public void spawnBlock()
        {
            for (int i = 0; i < selLayout.GetLength(0); i++)
            {
                for (int j = 0; j < selLayout.GetLength(1); j++)
                {
                    int x = pos.X + i;
                    int y = pos.Y + j;
                    if (selLayout[i, j] == 1)
                    {
                        tiles[y, x].setColored(true);
                        tiles[y, x].setBlockColor(blockColor);
                    }
                }
            }
        }

        public Point getPos() { return pos; }
        public int getType() { return type; }
        public int getRotation() { return rotation; }
        public Color getColor() { return blockColor; }
        public void setRotation(int rotation) { this.rotation = rotation; }
        public void setPos(Point pos) { this.pos = pos; }
    }
}
