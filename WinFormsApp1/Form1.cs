using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading.Tasks;
namespace WinFormsApp1
{

    public partial class Form1 : Form
    {


        private List<Circle> Snake = new List<Circle>();
        private Circle food = new Circle();
        private List<Circle> obstacle = new List<Circle>();

        int maxwidth;
        int maxheight;
        int rapidspeed = 60;
        int score = 0;
        int highscore = 0;
        bool pause = false;
        int tillevel = 3;
        int fruitcount = 1;
        int snakespeed = 60;
        int obstaclecount = 0;
        int clusterodd = 0;
        int lives = 1;
        bool validlvl = false;
        private List<Circle> foods = new List<Circle>();

        string[] upsidelist = { "+1 fruit", "slower snake", "+10% clusterodds", "50% for +1 life" }; //fruit clusters //lives??? //bonus point fruit //more valueable
        string[] downsidelist = { "quicker snake", "+1 obstacle(s)", "rapid speed boost after eating" }; //2 snakes?? 
        int uplistlen => upsidelist.Length;
        int downlistlen => downsidelist.Length;

        Random rand = new Random();

        bool goleft, goright, goup, godown;


        public Form1()
        {
            InitializeComponent();
            new Settings();

        }



        private void keyisdown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left && Settings.directions != "right")
            {
                goleft = true;
            }
            if (e.KeyCode == Keys.Right && Settings.directions != "left")
            {
                goright = true;
            }
            if (e.KeyCode == Keys.Up && Settings.directions != "down")
            {
                goup = true;
            }
            if (e.KeyCode == Keys.Down && Settings.directions != "up")
            {
                godown = true;
            }
        }

        private void keyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                goleft = false;
            }
            if (e.KeyCode == Keys.Right)
            {
                goright = false;
            }
            if (e.KeyCode == Keys.Up)
            {
                goup = false;
            }
            if (e.KeyCode == Keys.Down)
            {
                godown = false;
            }
        }

        private void startgame(object sender, EventArgs e)
        {
            ResetGame();

        }

        private void gametimerevent(object sender, EventArgs e)
        {
            // setting the directions
            if (goleft)
            {
                Settings.directions = "left";
            }
            if (goright)
            {
                Settings.directions = "right";
            }
            if (godown)
            {
                Settings.directions = "down";
            }
            if (goup)
            {
                Settings.directions = "up";
            }
            // end of directions
            for (int i = Snake.Count - 1; i >= 0; i--)
            {
                if (i == 0)

                {
                    while (pause == true)
                    {
                        Thread.Sleep(1);
                    }
                    switch (Settings.directions)
                    {
                        case "left":
                            Snake[i].X--;
                            break;
                        case "right":
                            Snake[i].X++;
                            break;
                        case "down":
                            Snake[i].Y++;
                            break;
                        case "up":
                            Snake[i].Y--;
                            break;
                    }
                    if (Snake[i].X < 0)
                    {
                        gameover();
                        Snake[i].X = maxwidth;
                    }
                    if (Snake[i].X > maxwidth)
                    {
                        gameover();
                        Snake[i].X = 0;
                    }
                    if (Snake[i].Y < 0)
                    {
                        gameover();
                        Snake[i].Y = maxheight;
                    }
                    if (Snake[i].Y > maxheight)
                    {
                        gameover();
                        Snake[i].Y = 0;
                    }

                    for (int f = 0; f < foods.Count; f++)
                    {
                        if (Snake[0].X == foods[f].X && Snake[0].Y == foods[f].Y)
                        {
                            EatFoodAtIndex(f);
                            break;
                        }
                    }

                    for (int o = 0; o < obstacle.Count; o++)
                    {
                        if (Snake[0].X == obstacle[o].X && Snake[0].Y == obstacle[o].Y)
                        {
                            gameover();
                            break;
                        }
                    }


                    for (int j = 1; j < Snake.Count; j++)
                    {
                        if (Snake[i].X == Snake[j].X && Snake[i].Y == Snake[j].Y)
                        {
                            gameover();
                        }
                    }


                }
                else
                {
                    Snake[i].X = Snake[i - 1].X;
                    Snake[i].Y = Snake[i - 1].Y;
                }
            }
            piccanvas.Invalidate();




        }

        private void UpdatePictureBoxGraphics(object sender, PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;
            Brush snakeColour;
            for (int i = 0; i < Snake.Count; i++)
            {
                if (i == 0)
                {
                    snakeColour = Brushes.Black;
                }
                else
                {
                    snakeColour = Brushes.DarkGreen;
                }
                canvas.FillEllipse(snakeColour, new Rectangle
                    (
                    Snake[i].X * Settings.width,
                    Snake[i].Y * Settings.height,
                    Settings.width, Settings.height
                    ));
            }
            foreach (var f in foods)
            {
                canvas.FillEllipse(Brushes.DarkRed, new Rectangle(
                    f.X * Settings.width,
                    f.Y * Settings.height,
                    Settings.width, Settings.height));
            }
            foreach (var l in obstacle)
            {
                canvas.FillEllipse(Brushes.SlateGray, new Rectangle(
                    l.X * Settings.width,
                    l.Y * Settings.height,
                    Settings.width, Settings.height));
            }

        }

        private void ResetGame()
        {
            maxwidth = piccanvas.Width / Settings.width - 1;
            maxheight = piccanvas.Height / Settings.height - 1;

            Snake.Clear();
            startbutton.Enabled = false;
            choice1.Enabled = false;
            choice2.Enabled = false;
            tillevel = 3;
            score = 0;
            choice1.Visible = false;
            choice2.Visible = false;

            txtscore.Text = "Score: " + score;
            Settings.directions = "right";
            obstacle.Clear();
            Circle head = new Circle { X = 5, Y = 25 };
            Snake.Add(head); // add head to list

            for (int i = 0; i < 7; i++)
            {
                Circle body = new Circle();
                Snake.Add(body);
            }

            foods.Clear();
            foods.Add(new Circle { X = rand.Next(0, maxwidth), Y = rand.Next(0, maxheight) });
            fruitcount = 1;
            snakespeed = 60;
            obstaclecount = 0;
            rapidspeed = 60;
            clusterodd = 0;
            lives = 1;
            livestext.Text = "Lives: " + lives;
            gamtimer.Interval = Math.Max(1, snakespeed);
            gamtimer.Start();

        }


        private void gameover()
        {
            lives--;
            livestext.Text = "Lives: " + lives;
            if (lives < 1)
            {
                gamtimer.Stop();
                startbutton.Enabled = true;

                if (score > highscore)
                {
                    highscore = score;

                    txthighcore.Text = "High Score: " + highscore;
                    txthighcore.ForeColor = Color.Maroon;
                    txthighcore.TextAlign = ContentAlignment.MiddleCenter;
                }
            }
            else
            {
                for (int i = Snake.Count - 1; i >= 0; i--)
                {
                    for (int o = 0; o < obstacle.Count; o++)
                    {

                        if (Snake[0].X == obstacle[o].X && Snake[0].Y == obstacle[o].Y)
                        {
                            if (Settings.directions == "left")
                            {
                                Snake[i].X = Snake[i].X - 2;
                            }
                            if (Settings.directions == "right")
                            {
                                Snake[i].X = Snake[i].X + 2;
                            }
                            if (Settings.directions == "down")
                            {
                                Snake[i].X = Snake[i].X + 2;
                            }
                            if (Settings.directions == "up")
                            {
                                Snake[i].X = Snake[i].X - 2;
                            }
                        }

                    }

                }
            }
        }
        private void levelup()
        {
            validlvl = false;
            while (!validlvl)
            {
                choice1.Text = upsidelist[rand.Next(0, uplistlen)] + ", but " + downsidelist[rand.Next(0, downlistlen)];
                choice2.Text = upsidelist[rand.Next(0, uplistlen)] + ", but " + downsidelist[rand.Next(0, downlistlen)];
                //choice2.Text = "+10% clusterodds";
                validlvl = true;
                
                if ((choice1.Text.Contains("+10% clusterodds") || choice2.Text.Contains("+10% clusterodds"))
        && fruitcount == 1)
                {
                    validlvl = false;
                }

                
                if (choice1.Text == choice2.Text)
                {
                    validlvl = false;
                }
            }


            choice1.Visible = true;
            choice1.Enabled = true;
            choice2.Visible = true;
            choice2.Enabled = true;
            gamtimer.Stop();
            tillevel = tillevel * 2;
            if (rapidspeed != 60)
            {
                RapidSpeed();
            }
        }

        private void choice2press(object sender, EventArgs e)
        {
            if (choice2.Text.Contains("+1 fruit"))
            {
                fruitcount += 1;
            }
            if (choice2.Text.Contains("quicker snake"))
            {
                snakespeed = (int)(snakespeed * 0.8);
                gamtimer.Interval = snakespeed;
            }
            if (choice2.Text.Contains("slower snake"))
            {
                snakespeed = (int)(snakespeed * 1.2);
                gamtimer.Interval = snakespeed;

            }
            if (choice2.Text.Contains("+1 obstacle(s)"))
            {
                obstaclecount++;

            }
            if (choice2.Text.Contains("rapid speed boost after eating"))
            {
                rapidspeed = rapidspeed / 2;

            }
            if (choice2.Text.Contains("+10% clusterodds"))
            {
                clusterodd = clusterodd + 10;

            }
            if (choice2.Text.Contains("50% for +1 life"))
            {
                if (rand.Next(2) == 1)
                {
                    lives = lives + 1;
                }
            }
            livestext.Text = "Lives: " + lives;
            gamtimer.Start();
            choice1.Visible = false;
            choice1.Enabled = false;
            choice2.Visible = false;
            choice2.Enabled = false;
            pause = false;

        }

        private void choice1press(object sender, EventArgs e)
        {
            if (choice1.Text.Contains("+1 fruit"))
            {
                fruitcount++;
            }
            if (choice1.Text.Contains("quicker snake"))
            {
                snakespeed = (int)(snakespeed * 0.7);
                gamtimer.Interval = snakespeed;

            }
            if (choice1.Text.Contains("slower snake"))
            {
                snakespeed = (int)(snakespeed * 1.3);
                gamtimer.Interval = snakespeed;

            }
            if (choice1.Text.Contains("+1 obstacle(s)"))
            {
                obstaclecount++;

            }
            if (choice1.Text.Contains("rapid speed boost after eating"))
            {
                rapidspeed = snakespeed / 3;

            }
            if (choice1.Text.Contains("+10% clusterodds"))
            {
                clusterodd = clusterodd + 10;

            }
            if (choice1.Text.Contains("50% for +1 life"))
            {
                if (rand.Next(2) == 1)
                {
                    lives++;
                }
            }

            livestext.Text = "Lives: " + lives;
            gamtimer.Start();
            choice1.Visible = false;
            choice1.Enabled = false;
            choice2.Visible = false;
            choice2.Enabled = false;
            pause = false;

        }

        private void EatFoodAtIndex(int index)
        {

            if (index < 0 || index >= foods.Count) return;


            Circle body = new Circle
            {
                X = Snake[Snake.Count - 1].X,
                Y = Snake[Snake.Count - 1].Y
            };
            Snake.Add(body);


            score += 1;
            txtscore.Text = "Score:" + score;


            foods.RemoveAt(index);
            while (foods.Count < fruitcount)
            {
                foods.Add(GetRandomFreeCircle());
            }

            while (obstacle.Count < obstaclecount)
            {
                obstacle.Add(GetRandomFreeCircle());
            }

            piccanvas.Invalidate();


            if (score == tillevel)
            {
                pause = true;
                levelup();
            }
            RapidSpeed();
        }
        private async Task RapidSpeed()
        {
            if (rapidspeed != 60)
            {
                gamtimer.Interval = rapidspeed;
                await Task.Delay(1000);
                gamtimer.Interval = snakespeed;
            }
        }
        private Circle GetRandomFreeCircle()
        {
            Circle c;

            if (foods.Count > 1 && clusterodd > 0)
            {
                if (rand.Next(1, 100) < clusterodd)
                {
                    int i = rand.Next(foods.Count);
                    int p = rand.Next(foods[i].X - 100 / clusterodd, foods[i].X + 100 / clusterodd);
                    int g = rand.Next(foods[i].Y - 100 / clusterodd, foods[i].Y + 100 / clusterodd);
                    p = Math.Clamp(p, 0, maxwidth);
                    g = Math.Clamp(g, 0, maxheight);
                    int sss = 0;
                    while (sss < foods.Count)
                    {
                        if (foods[sss].X == p || foods[sss].Y == p)
                        {
                            p = foods[i].X + 1;
                            g = foods[i].Y + 1;
                        }
                        sss++;

                    }
                    c = new Circle { X = p, Y = g };
                    return c;

                }

            }


            c = new Circle { X = rand.Next(1, maxwidth), Y = rand.Next(1, maxheight) };


            return c;
        }
    }
}
