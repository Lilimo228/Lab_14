using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_14
{
    public partial class Form1 : Form
    {
        private int radiusBig = 150;     
        private int squareSize = 40;    
        private int centerX, centerY;   

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            centerX = pictureBox1.Width / 2;
            centerY = pictureBox1.Height / 2;
        }

        private void buttonDraw_Click(object sender, EventArgs e)
        {
            int count;
            if (!int.TryParse(textBoxCount.Text, out count) || count < 1)
            {
                MessageBox.Show("Введите положительное целое число!");
                return;
            }

            Bitmap bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.White);

            g.DrawEllipse(Pens.LightGray, centerX - radiusBig, centerY - radiusBig,
                          radiusBig * 2, radiusBig * 2);

            DrawSquares(g, count, 0);

            pictureBox1.Image = bmp;
        }

        private void DrawSquares(Graphics g, int total, int currentIndex)
        {

            if (currentIndex >= total)
                return;

            double angle = 2 * Math.PI * currentIndex / total;

            int squareCenterX = centerX + (int)(radiusBig * Math.Cos(angle));
            int squareCenterY = centerY + (int)(radiusBig * Math.Sin(angle));

            int x = squareCenterX - squareSize / 2;
            int y = squareCenterY - squareSize / 2;

            g.DrawRectangle(Pens.Blue, x, y, squareSize, squareSize);
            g.FillRectangle(Brushes.LightBlue, x, y, squareSize, squareSize);

            DrawSquares(g, total, currentIndex + 1);
        }

        private void ButtonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
