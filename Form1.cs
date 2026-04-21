using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Igra
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
            gameCanvas.Size = new Size(315, 525);
        }

        const int r = 15; // Высота в клетках
        const int c = 9; // Ширина в клетках
        const int p = 35; // Размер одной клетки в пикселях
        int[,] space = new int[r, c];

        int X = 4;
        int Y = 0;



        // отрисовка поля
        private void DrawGrid(Graphics g)
        {
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    g.DrawRectangle(Pens.Gray, j * p, i * p, p, p);
                }
            }
        }        

        // Метод для рисования одного блока
        private void DrawBlock(Graphics g, int x, int y, Brush color)
        {
            // Рисуем закрашенный квадрат
            g.FillRectangle(color, x * p, y * p, p, p);
        }

        

        // падающий блокэ
        private void EndBlock(Graphics g)
        {
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    if (space[i, j] == 1) // Если в этой клетке есть блок
                    {
                        DrawBlock(g, j, i, Brushes.Blue); // Рисуем его синим
                    }
                }
            }
        }

        // таймер для падения через время
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Y < r - 1 && space[Y + 1,X]!=1)
            {
                Y++;
            }
            else
            {
                space[Y,X] = 1;
                EndX(X);
                Y = 0;
                X = 4;                
            }
            gameCanvas.Invalidate();
        }





        private void gameCanvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            DrawGrid(g);

            EndBlock(g);

            DrawBlock(g, X, Y, Brushes.Orange);
            
        }

        //  удаления блоков по X
        private void EndX(int X)
        {
            
            for (int k = 0; k < r; k++)
            {
                int t = 0;
                for (int i = 0; i < c; i++)
                {
                    if (space[k, i] == 1)
                    {
                        t++;
                    }
                }
                if (t == c)
                {
                    for (int j = k; j >0; j--)
                    {
                        for (int m = 0; m < c; m++) 
                        {
                            space[j, m] = space[j - 1, m];
                        }
                        
                    }
                    for (int i = 0; i < c; i++)
                    {
                        space[0, i] = 0;
                    }
                    k--;
                }
            }
        }


        // управление с клавиатуры
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {

            switch (e.KeyCode)
            {
                case Keys.S:    //вниз
                    if (Y < r - 1 && space[Y + 1, X] != 1)
                    {
                        Y++;
                    }

                    break;
                case Keys.A:  // Влево
                    if (X > 0 && space[Y, X - 1] != 1)
                    {
                        X--;
                    }

                    break;
                case Keys.D:   // Вправо
                    if (X < c - 1 && space[Y, X + 1] != 1)
                    {
                        X++;
                    }
                    break;
            
            }
            gameCanvas.Invalidate();

        }

        private void gameCanvas_Click(object sender, EventArgs e)
        {

        }
    }
}
