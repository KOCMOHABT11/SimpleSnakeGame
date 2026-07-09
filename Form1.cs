using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace snakeGame
{
    public partial class Form1 : Form
    {
        public List<PictureBox> Snake = new List<PictureBox>();
        public int SnakeSize = 0;
        public int sizeOfSides =50;
        public int dirx = 0;
        public int diry = 0;
        public Random random = new Random();
        


        public Form1()
        {
            InitializeComponent();
            AppleSpawner();
            MapGeneration();
            SnakeSpawner();
            
            timer1.Tick += new EventHandler(_update);
            timer1.Interval = 250;
            timer1.Start();
            this.KeyDown += new KeyEventHandler(OKP);
        }

        public void MapGeneration()
        {
            int picBoxSize = 50;
            int widthPictBoxCount = 15;
            int heightPictBoxCount = 15;

            for (int i = 1; i <= heightPictBoxCount; i++)
            {
                for (int j = 1; j <= widthPictBoxCount; j++)
                {
                    PictureBox pictureBox = new PictureBox();
                    pictureBox.Name = ("pBox"+j+","+i).ToString();
                    pictureBox.BackColor = Color.Green;
                    pictureBox.BorderStyle = BorderStyle.FixedSingle;
                    pictureBox.Size = new Size(picBoxSize, picBoxSize);
                    pictureBox.Location = new Point(50*j,50*i);
                    pictureBox.SendToBack();
                    this.Controls.Add(pictureBox);
                }
            }
        }

        private void SnakeSpawner()
        {
            PictureBox pictureBox = new PictureBox();
            pictureBox.Name = "headPicBox";
            pictureBox.BackColor = Color.Green;
            pictureBox.BackgroundImage = Image.FromFile("snkhead.jpg");
            pictureBox.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox.BorderStyle= BorderStyle.FixedSingle;
            pictureBox.Size = new Size(50, 50);
            pictureBox.Location= new Point(50*8, 50*8);
            this.Controls.Add(pictureBox);
            pictureBox.BringToFront();
            Snake.Add(pictureBox);
        }

        private void AppleSpawner()
        {
            PictureBox pictureBox = new PictureBox();
            pictureBox.Name = "applePicBox";
            pictureBox.BackColor = Color.Green;
            pictureBox.BackgroundImage = Image.FromFile("apple.jpg");
            pictureBox.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox.BorderStyle = BorderStyle.FixedSingle;
            pictureBox.Size = new Size(50, 50);
            pictureBox.Location = new Point(50 * random.Next(1, 16), 50 * random.Next(1,16));
            this.Controls.Add(pictureBox);
            pictureBox.BringToFront();

            for (int i = 0; i < SnakeSize; i++)
            {
                if (Snake[i].Location == pictureBox.Location)
                {
                    this.Controls.Remove(pictureBox);
                    AppleSpawner();
                }
            }
        }

        private void ImageSpawner()
        {
            for (int i = 0; i <= SnakeSize; i++)
            {
                if (i == 0)
                {
                    Snake[i].BackgroundImage = Image.FromFile("snkhead.jpg");
                    Snake[i].BackgroundImageLayout = ImageLayout.Stretch;
                }
                else if (i == SnakeSize)
                {
                    Snake[i].BackgroundImage = Image.FromFile("snktail.jpg");
                    Snake[i].BackgroundImageLayout = ImageLayout.Stretch;
                }
                else
                {
                    Snake[i].BackgroundImage = Image.FromFile("snkbody.jpg");
                    Snake[i].BackgroundImageLayout = ImageLayout.Stretch;
                }
            }
        }

        private void MoveSnake()
        {
            for (int i = SnakeSize; i >= 1; i--)
            {
                Snake[i].Location = Snake[i - 1].Location;
                if (dirx == 1)
                {
                    ImageSpawner();
                    Snake[i].BackgroundImage.RotateFlip(RotateFlipType.Rotate180FlipNone);
                }
                if (dirx == -1)
                {
                    ImageSpawner();
                }
                if (diry == 1)
                {
                    ImageSpawner();
                    Snake[i].BackgroundImage.RotateFlip(RotateFlipType.Rotate270FlipNone);
                }
                if(diry == -1)
                {
                    ImageSpawner();
                    Snake[i].BackgroundImage.RotateFlip(RotateFlipType.Rotate90FlipNone);
                }
            }
            Snake[0].Location = new Point(Snake[0].Location.X + dirx * sizeOfSides, Snake[0].Location.Y + diry * sizeOfSides);
            /*if (Snake[0].Location == (this.Controls["applePicBox"] as PictureBox).Location) EatApple();*/
            EatItSelf();
        }

        private void _update(Object myObject, EventArgs e)
        {
            CheckBorder();
            EatApple();
            MoveSnake();
            //ImageSpawner();
        }

        private void EatApple()
        {
            PictureBox headPicBox = Snake[0];
            PictureBox applePicBox = this.Controls["applePicBox"] as PictureBox;

            if (headPicBox.Location == applePicBox.Location)
            {
                Controls.Remove(applePicBox);
                AppleSpawner();

                SnakeSize = SnakeSize + 1;
                label1.Text = $"Score: {SnakeSize}";

                int i = SnakeSize;
                PictureBox Body = new PictureBox();
                Body.Name = "Body";
                Body.BackColor = Color.Purple;
                Body.BorderStyle = BorderStyle.FixedSingle;
                Body.Size = new Size(50, 50);
                Body.Location = new Point(Snake[i - 1].Location.X + dirx * sizeOfSides, Snake[i - 1].Location.Y - diry * sizeOfSides);
                this.Controls.Add(Body);
                Body.BringToFront();

                Snake.Add(Body);
                Snake[0].BringToFront();
            }
        }

        private void CheckBorder()
        {
            if (Snake[0].Location.X < 1 * sizeOfSides)
            {
                timer1.Interval = 1000;
                timer1.Start();
                Application.Restart();
            }
            if (Snake[0].Location.X >= 16 * sizeOfSides)
            {
                timer1.Interval = 1000;
                timer1.Start();
                Application.Restart();
            }
            if (Snake[0].Location.Y < 1 * sizeOfSides)
            {
                timer1.Interval = 1000;
                timer1.Start();
                Application.Restart();
            }
            if (Snake[0].Location.Y >= 16 * sizeOfSides)
            {
                timer1.Interval = 1000;
                timer1.Start();
                Application.Restart();
            }
        }

        private void EatItSelf()
        {
            for (int i = 1; i < SnakeSize; i++)
            {
                if (Snake[0].Location == Snake[i].Location)
                {
                    timer1.Interval = 1000;
                    timer1.Start();
                    Application.Restart();
                }
            }
        }

        private void RightTurn()
        {
            for (int i = SnakeSize; i >= 1; i--)
            {
                if (i == 0)
                {
                    Snake[i].BackgroundImage = Image.FromFile("snkhead.jpg");
                    Snake[i].BackgroundImageLayout = ImageLayout.Stretch;
                    Snake[i].BackgroundImage.RotateFlip(RotateFlipType.Rotate180FlipY);
                }
                else if (i == SnakeSize)
                {
                    Snake[i].BackgroundImage = Image.FromFile("snktail.jpg");
                    Snake[i].BackgroundImageLayout = ImageLayout.Stretch;
                    Snake[i].BackgroundImage.RotateFlip(RotateFlipType.Rotate180FlipY);
                }
                else
                {
                    Snake[i].BackgroundImage = Image.FromFile("snkbody.jpg");
                    Snake[i].BackgroundImageLayout = ImageLayout.Stretch;
                    Snake[i].BackgroundImage.RotateFlip(RotateFlipType.Rotate180FlipY);
                }
            }
        }
        private void OKP(object sender, KeyEventArgs e)
        {
            PictureBox headPicBox = this.Controls["headPicBox"] as PictureBox;
            switch (e.KeyCode.ToString())
            {
                case "Right":
                    if (dirx == -1){break;}
                    else {dirx = 1; diry = 0; break; }
                    
                case "Left":
                    if (dirx == 1) { break; }
                    else { dirx = -1; diry = 0; break; }
                case "Up":
                    if (diry == 1) { break; }
                    else { diry = -1; dirx = 0; break; }
                case "Down":
                    if (diry == -1) { break; }
                    else { diry = 1; dirx = 0; break; }
            }
        }



        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
