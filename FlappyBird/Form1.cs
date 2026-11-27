using System.Drawing.Drawing2D;

namespace FlappyBird
{
    public partial class Form1 : Form
    {
        private Player player = new Player();
        private GameState game = new GameState();
        private Random rnd = new Random();
        private bool pipe1Passed, pipe2Passed;
        private const int Gap = 150;

        private PictureBox bird = new PictureBox();
        private PictureBox pipeTop1 = new PictureBox();
        private PictureBox pipeBottom1 = new PictureBox();
        private PictureBox pipeTop2 = new PictureBox();
        private PictureBox pipeBottom2 = new PictureBox();
        private PictureBox ground = new PictureBox();
        private Label lblScore = new Label();
        private Panel pnlGameOver = new Panel();
        private Label lblGameOver = new Label();
        private Button btnRestart = new Button();
        private System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();

        // Çarpışma ve animasyon durumu
        private Control? hitObject = null;   // kuşun çarptığı nesne
        private int flapTick = 0;            // kanat çırpma sayacı

        public Form1()
        {
            InitializeComponent();
            BuildUI();
            gameTimer.Tick += GameTimer_Tick;
            this.KeyDown += Form1_KeyDown;
            this.Paint += Form1_Paint;
            ResetGame();
        }

        // Pembe-mavi gökyüzü geçişi
        private void Form1_Paint(object? sender, PaintEventArgs e)
        {
            using var br = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(135, 206, 250),
                Color.FromArgb(255, 214, 230),
                90f);
            e.Graphics.FillRectangle(br, this.ClientRectangle);
            if (game.IsGameOver && hitObject == this)
            {
                using var redPen = new Pen(Color.Red, 8);
                e.Graphics.DrawLine(redPen, 0, 0, this.ClientSize.Width, 0);
            }
        }

        private void BuildUI()
        {
            this.Text = "Flappy Bird";
            this.ClientSize = new Size(500, 660);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.SkyBlue;
            this.KeyPreview = true;
            this.DoubleBuffered = true;

            // Kuş
            bird.Size = new Size(44, 34);
            bird.BackColor = Color.Transparent;
            bird.Location = new Point(100, 300);
            bird.Paint += Bird_Paint;

            // Borular
            foreach (var p in new[] { pipeTop1, pipeBottom1, pipeTop2, pipeBottom2 })
            {
                p.BackColor = Color.FromArgb(94, 189, 48);
                p.Width = 70;
                p.Height = 250;
                p.Paint += Pipe_Paint;
            }

            // Zemin
            ground.BackColor = Color.FromArgb(222, 184, 120);
            ground.Size = new Size(500, 80);
            ground.Location = new Point(0, 580);
            ground.Paint += Ground_Paint;

            // Skor
            lblScore.Text = "Skor: 0";
            lblScore.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblScore.AutoSize = true;
            lblScore.ForeColor = Color.White;
            lblScore.BackColor = Color.Transparent;
            lblScore.Location = new Point(10, 10);

            // Game Over paneli
            pnlGameOver.Size = new Size(300, 190);
            pnlGameOver.Location = new Point(100, 200);
            pnlGameOver.BackColor = Color.FromArgb(40, 40, 40);
            pnlGameOver.Visible = false;

            lblGameOver.Text = "GAME OVER";
            lblGameOver.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblGameOver.ForeColor = Color.White;
            lblGameOver.TextAlign = ContentAlignment.MiddleCenter;
            lblGameOver.Size = new Size(300, 110);
            lblGameOver.Location = new Point(0, 0);

            btnRestart.Text = "Yeniden Başlat";
            btnRestart.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnRestart.Size = new Size(180, 45);
            btnRestart.Location = new Point(60, 120);
            btnRestart.BackColor = Color.HotPink;
            btnRestart.FlatStyle = FlatStyle.Flat;
            btnRestart.TabStop = false;
            btnRestart.Click += (s, e) => ResetGame();

            pnlGameOver.Controls.Add(lblGameOver);
            pnlGameOver.Controls.Add(btnRestart);

            gameTimer.Interval = 20;

            this.Controls.Add(pnlGameOver);
            this.Controls.Add(lblScore);
            this.Controls.Add(bird);
            this.Controls.Add(pipeTop1);
            this.Controls.Add(pipeBottom1);
            this.Controls.Add(pipeTop2);
            this.Controls.Add(pipeBottom2);
            this.Controls.Add(ground);
            pnlGameOver.BringToFront();
        }

        // ---------- Çizim metotları ----------

        private void Bird_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool dead = game.IsGameOver;

            // Hıza göre eğim
            float angle = Math.Clamp(player.VelocityY * 3f, -25f, 60f);
            g.TranslateTransform(bird.Width / 2f, bird.Height / 2f);
            g.RotateTransform(angle);
            g.TranslateTransform(-bird.Width / 2f, -bird.Height / 2f);

            Brush bodyBrush = dead ? Brushes.IndianRed : Brushes.Gold;
            Brush tailBrush = dead ? Brushes.Firebrick : Brushes.Goldenrod;

            // Kuyruk
            g.FillPolygon(tailBrush, new[] {
                new Point(4, 14), new Point(0, 8), new Point(0, 22) });
            // Gövde
            g.FillEllipse(bodyBrush, 3, 4, 34, 26);
            g.DrawEllipse(Pens.DarkGoldenrod, 3, 4, 34, 26);
            // Pembe yanak
            g.FillEllipse(Brushes.HotPink, 24, 17, 9, 7);

            // Çırpan kanat: sinüs ile yukarı-aşağı
            float flap = (float)Math.Sin(flapTick * 0.6) * 7f;
            if (dead) flap = 0;
            float wingY = 14 + flap;
            g.FillEllipse(Brushes.LightPink, 8, wingY, 16, 11);
            g.DrawEllipse(Pens.DeepPink, 8, wingY, 16, 11);

            // Göz
            g.FillEllipse(Brushes.White, 24, 7, 11, 11);
            if (dead)
            {
                // Ölünce X göz
                g.DrawLine(Pens.Black, 27, 9, 33, 15);
                g.DrawLine(Pens.Black, 33, 9, 27, 15);
            }
            else
            {
                g.FillEllipse(Brushes.Black, 29, 10, 5, 5);
            }
            // Gaga
            g.FillPolygon(Brushes.OrangeRed, new[] {
                new Point(36, 16), new Point(44, 19), new Point(36, 23) });
        }

        private void Pipe_Paint(object? sender, PaintEventArgs e)
        {
            var p = (PictureBox)sender!;
            bool isHit = game.IsGameOver && hitObject == p;
            Color edge = isHit ? Color.Red : Color.DarkGreen;

            using var pen = new Pen(edge, isHit ? 5 : 3);
            e.Graphics.DrawRectangle(pen, 1, 1, p.Width - 3, p.Height - 3);

            // Boru ağzı
            Color capColor = isHit ? Color.FromArgb(220, 60, 60) : Color.FromArgb(70, 150, 35);
            using var cap = new SolidBrush(capColor);
            int capY = (p == pipeTop1 || p == pipeTop2) ? p.Height - 22 : 0;
            e.Graphics.FillRectangle(cap, 0, capY, p.Width, 22);
            e.Graphics.DrawRectangle(pen, 1, capY + 1, p.Width - 3, 20);

            // Küçük pembe detay
            using var pink = new SolidBrush(Color.FromArgb(200, 255, 150, 190));
            e.Graphics.FillRectangle(pink, 10, capY + 6, 8, 8);
        }

        private void Ground_Paint(object? sender, PaintEventArgs e)
        {
            bool isHit = game.IsGameOver && hitObject == ground;

            e.Graphics.FillRectangle(isHit ? Brushes.Red : Brushes.ForestGreen, 0, 0, ground.Width, 15);
            e.Graphics.DrawLine(isHit ? Pens.DarkRed : Pens.DarkGreen, 0, 15, ground.Width, 15);

            // Pembe çiçekler
            for (int x = 20; x < ground.Width; x += 60)
            {
                e.Graphics.FillEllipse(Brushes.HotPink, x, 2, 8, 8);
                e.Graphics.FillEllipse(Brushes.Yellow, x + 2, 4, 4, 4);
            }
        }

        // ---------- Oyun mantığı ----------

        private void ResetGame()
        {
            game.Reset();
            player.Reset();
            hitObject = null;
            bird.Top = 300;
            pipeTop1.Left = 500;
            pipeBottom1.Left = 500;
            pipeTop2.Left = 850;
            pipeBottom2.Left = 850;
            SetPipeHeights(pipeTop1, pipeBottom1);
            SetPipeHeights(pipeTop2, pipeBottom2);
            pipe1Passed = false;
            pipe2Passed = false;
            lblScore.Text = "Skor: 0";
            pnlGameOver.Visible = false;
            this.ActiveControl = null;
            RefreshAll();
            gameTimer.Start();
        }

        private void RefreshAll()
        {
            bird.Invalidate();
            ground.Invalidate();
            pipeTop1.Invalidate();
            pipeBottom1.Invalidate();
            pipeTop2.Invalidate();
            pipeBottom2.Invalidate();
        }

        private void SetPipeHeights(PictureBox top, PictureBox bottom)
        {
            int topHeight = rnd.Next(80, 330);
            top.Height = topHeight;
            top.Top = 0;
            bottom.Top = topHeight + Gap;
            bottom.Height = ground.Top - bottom.Top;
            top.Invalidate();
            bottom.Invalidate();
        }

        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            player.Update();
            bird.Top += (int)player.VelocityY;

            // Zıplayınca kanat hızlı çırpsın, düşerken yavaş
            flapTick += player.VelocityY < 0 ? 3 : 1;
            bird.Invalidate();

            MovePipes(pipeTop1, pipeBottom1, ref pipe1Passed);
            MovePipes(pipeTop2, pipeBottom2, ref pipe2Passed);

            Rectangle hit = Rectangle.Inflate(bird.Bounds, -6, -6);

            Control? collided = null;
            if (hit.IntersectsWith(ground.Bounds)) collided = ground;
            else if (hit.IntersectsWith(pipeTop1.Bounds)) collided = pipeTop1;
            else if (hit.IntersectsWith(pipeBottom1.Bounds)) collided = pipeBottom1;
            else if (hit.IntersectsWith(pipeTop2.Bounds)) collided = pipeTop2;
            else if (hit.IntersectsWith(pipeBottom2.Bounds)) collided = pipeBottom2;
            else if (bird.Top < 0) collided = this; // tavan

            if (collided != null)
            {
                hitObject = collided;
                EndGame();
            }
        }

        private void MovePipes(PictureBox top, PictureBox bottom, ref bool passed)
        {
            top.Left -= game.PipeSpeed;
            bottom.Left -= game.PipeSpeed;

            if (!passed && top.Right < bird.Left)
            {
                passed = true;
                game.Score++;
                lblScore.Text = "Skor: " + game.Score;
            }

            if (top.Right < 0)
            {
                top.Left = 550;
                bottom.Left = 550;
                SetPipeHeights(top, bottom);
                passed = false;
            }
        }

        private void EndGame()
        {
            gameTimer.Stop();
            game.IsGameOver = true;
            game.IsRunning = false;

            if (bird.Top < 0) bird.Top = 0;

            lblGameOver.Text = "GAME OVER\nSkor: " + game.Score;
            pnlGameOver.Visible = true;
            pnlGameOver.BringToFront();
            RefreshAll();
            this.Invalidate(); // tavana çarpınca kırmızı çizgi için
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (game.IsGameOver)
            {
                if (e.KeyCode == Keys.R || e.KeyCode == Keys.Enter)
                {
                    ResetGame();
                    e.SuppressKeyPress = true;
                }
                return;
            }

            if (e.KeyCode == Keys.Space)
            {
                player.Jump();
                e.SuppressKeyPress = true;
            }
        }
    }
}