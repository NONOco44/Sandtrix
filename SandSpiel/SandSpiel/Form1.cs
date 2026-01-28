using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SandSpiel
{
    public partial class Form1 : Form
    {
        tile[,] tiles = new tile[40,60];
        block currentBlock;
        int tileSize = 10;
        bool mouseDown = false;
        String difficulty = "easy";
        bool gameStarted = false;
        Color defaultColor = Color.White;

        public Form1()
        {
            InitializeComponent();
            SetDoubleBuffered(panel1);
        }

        public void genTiles()
        {
            for (int j = 0; j < tiles.GetLength(1); j++)
            {
                for (int i = 0; i < tiles.GetLength(0); i++)
                {
                    tiles[i, j] = new tile(new Point(i, j), tileSize, false);
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            if (!gameStarted) { return; }
            for (int j = 0; j < tiles.GetLength(1); j++)
            {
                for (int i = 0; i < tiles.GetLength(0); i++)
                {
                    tiles[i, j].draw(e.Graphics);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void sandPhysics(int i, int j)
        {
            if (i >= 1)
            {
                if (!tiles[i - 1, j + 1].isColored())
                {
                    tiles[i, j].setColored(false);
                    tiles[i - 1, j + 1].setColored(true);
                    tiles[i - 1, j + 1].setBlockColor(tiles[i, j].getBlockColor());
                    tiles[i, j].setBlockColor(defaultColor);
                    return;
                }
            }
            if (i <= tiles.GetLength(0) - 2)
            {
                if (!tiles[i + 1, j + 1].isColored())
                {
                    tiles[i, j].setColored(false);
                    tiles[i + 1, j + 1].setColored(true);
                    tiles[i + 1, j + 1].setBlockColor(tiles[i, j].getBlockColor());
                    tiles[i, j].setBlockColor(defaultColor);
                    return;
                }
            }

            return;
        }

        private void GameLoop_Tick(object sender, EventArgs e)
        {
            for (int j = tiles.GetLength(1) - 2; j >= 0; j--)
            {
                for (int i = 0; i < tiles.GetLength(0); i++)
                {
                    if (tiles[i, j].isColored())
                    {
                        if (tiles[i, j + 1].isColored())
                        {
                            sandPhysics(i, j);
                        }
                        else if (!tiles[i, j + 1].isColored())
                        {
                            tiles[i, j].setColored(false);
                            tiles[i, j + 1].setColored(true);
                            tiles[i, j + 1].setBlockColor(tiles[i, j].getBlockColor());
                            tiles[i, j].setBlockColor(defaultColor);
                        }

                        panel1.Invalidate();
                    }
                }
            }
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (!gameStarted) { return; }
            for (int j = 0; j < tiles.GetLength(1); j++)
            {
                for (int i = 0; i < tiles.GetLength(0); i++)
                {
                    if (tiles[i, j].getBounds().Contains(e.Location) && !tiles[i, j].isColored())
                    {
                        tiles[i, j].setColored(true);
                        panel1.Invalidate();
                    }
                }
            }
            mouseDown = true;
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!mouseDown) return;
            for (int j = 0; j < tiles.GetLength(1); j++)
            {
                for (int i = 0; i < tiles.GetLength(0); i++)
                {
                    if (tiles[i,j].getBounds().Contains(e.Location) && !tiles[i,j].isColored())
                    {
                        tiles[i, j].setColored(true); 
                        panel1.Invalidate();
                    }
                }
            }
        }

        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
            mouseDown = false;
        }

        private void startGameButton_Click(object sender, EventArgs e)
        {
            switch (comboBox1.Text)
            {
                case "easy":
                    difficulty = "easy";
                    tileSize = 20;
                    break;
                case "medium":
                    difficulty = "medium";
                    tileSize = 10;
                    break;
                case "hard":
                    difficulty = "hard";
                    tileSize = 5;
                    break;
            }
            tiles = new tile[panel1.Width / tileSize, panel1.Height / tileSize];

            genTiles();
            gameStarted = true;
            GameLoop.Enabled = true;

            currentBlock = new block(new Point(0, 0), 0, 0, Color.Red, tiles);

            panel1.Invalidate();
        }

        public static void SetDoubleBuffered(System.Windows.Forms.Control c)
        {
            if (System.Windows.Forms.SystemInformation.TerminalServerSession)
                return;

            System.Reflection.PropertyInfo aProp =
                  typeof(System.Windows.Forms.Control).GetProperty(
                        "DoubleBuffered",
                        System.Reflection.BindingFlags.NonPublic |
                        System.Reflection.BindingFlags.Instance);

            aProp.SetValue(c, true, null);
        }
    }
}
