using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private void InitializeComponent()
        {
            components = new Container();
            colorDialog1 = new ColorDialog();
            startbutton = new Button();
            piccanvas = new PictureBox();
            txtscore = new Label();
            txthighcore = new Label();
            gamtimer = new System.Windows.Forms.Timer(components);
            choice1 = new Button();
            choice2 = new Button();
            livestext = new Label();
            ((ISupportInitialize)piccanvas).BeginInit();
            SuspendLayout();
            // 
            // startbutton
            // 
            startbutton.BackColor = SystemColors.GradientActiveCaption;
            startbutton.Location = new Point(618, 12);
            startbutton.Name = "startbutton";
            startbutton.Size = new Size(112, 34);
            startbutton.TabIndex = 0;
            startbutton.Text = "Start";
            startbutton.UseVisualStyleBackColor = false;
            startbutton.Click += startgame;
            // 
            // piccanvas
            // 
            piccanvas.BackColor = SystemColors.ControlDark;
            piccanvas.Location = new Point(32, 12);
            piccanvas.Name = "piccanvas";
            piccanvas.Size = new Size(580, 680);
            piccanvas.TabIndex = 2;
            piccanvas.TabStop = false;
            piccanvas.Paint += UpdatePictureBoxGraphics;
            // 
            // txtscore
            // 
            txtscore.AutoSize = true;
            txtscore.Location = new Point(618, 49);
            txtscore.Name = "txtscore";
            txtscore.Size = new Size(80, 25);
            txtscore.TabIndex = 3;
            txtscore.Text = "Score: 0 ";
            // 
            // txthighcore
            // 
            txthighcore.AutoSize = true;
            txthighcore.Location = new Point(618, 99);
            txthighcore.Name = "txthighcore";
            txthighcore.Size = new Size(97, 25);
            txthighcore.TabIndex = 4;
            txthighcore.Text = "High score";
            // 
            // gamtimer
            // 
            gamtimer.Interval = 60;
            gamtimer.Tick += gametimerevent;
            // 
            // choice1
            // 
            choice1.Location = new Point(618, 160);
            choice1.Name = "choice1";
            choice1.Size = new Size(112, 145);
            choice1.TabIndex = 5;
            choice1.Text = "button1";
            choice1.UseVisualStyleBackColor = true;
            choice1.Visible = false;
            choice1.Click += choice1press;

            // 
            // choice2
            // 
            choice2.Location = new Point(618, 323);
            choice2.Name = "choice2";
            choice2.Size = new Size(112, 145);
            choice2.TabIndex = 6;
            choice2.Text = "button2";
            choice2.UseVisualStyleBackColor = true;
            choice2.Visible = false;
            choice2.Click += choice2press;
            // 
            // livestext
            // 
            livestext.AutoSize = true;
            livestext.Location = new Point(618, 74);
            livestext.Name = "livestext";
            livestext.Size = new Size(69, 25);
            livestext.TabIndex = 11;
            livestext.Text = "Lives: 1";
            // 
            // Form1
            // 
            ClientSize = new Size(742, 690);
            Controls.Add(livestext);
            Controls.Add(choice2);
            Controls.Add(choice1);
            Controls.Add(txthighcore);
            Controls.Add(txtscore);
            Controls.Add(piccanvas);
            Controls.Add(startbutton);
            Name = "Form1";
            Text = "Form1";
            KeyDown += keyisdown;
            KeyUp += keyisup;
            ((ISupportInitialize)piccanvas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private ColorDialog colorDialog1;
        private Button startbutton;
        private PictureBox piccanvas;
        private Label txtscore;
        private Label txthighcore;
        private System.Windows.Forms.Timer gamtimer;
        private Button choice1;
        private Button choice2;
        private Label livestext;
    }
}
