using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SandSpiel
{
    public class tile
    {
        Point pos = new Point();
        int tileSize = 10;
        int offset = 0;
        String color = "white";
        bool colored = false;
        Rectangle bounds = new Rectangle();
        Color blockColor = Color.White;

        public tile(Point pos, int tileSize, bool colored)
        {
            this.tileSize = tileSize;
            this.pos = pos;
            this.colored = colored;
            bounds = new Rectangle((pos.X * tileSize) + offset, (pos.Y * tileSize) + offset, tileSize - offset, tileSize - offset);
        }

        public void draw(Graphics g)
        {
            if (colored)
            {
                g.FillRectangle(new SolidBrush(blockColor), (pos.X * tileSize) - offset, (pos.Y * tileSize) - offset, tileSize - offset, tileSize - offset);
            } else
            {
                g.FillRectangle(new SolidBrush(Color.Black), (pos.X * tileSize) + offset, (pos.Y * tileSize) + offset, tileSize - offset, tileSize - offset);
            }
        }

        public Point getPos() { return pos; }
        public String getColor() { return color; }
        public bool isColored() { return colored; }
        public void setColored(bool colored) { this.colored = colored; }
        public Rectangle getBounds() { return bounds; }
        public Color getBlockColor() { return blockColor; }
        public void setBlockColor(Color blockColor) { this.blockColor = blockColor; }

    }
}
