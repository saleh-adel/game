using System.Numerics;

namespace game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
        void Shoot()
        {
            //  Õ—Ìﬂ «·”Â„ ··Ì„Ì‰
            Arrow.Left += 100;

            // ≈–« Œ—Ã «·”Â„ „‰ «·‘«‘…
            if (Arrow.Left > 600)
            {
                // ≈⁄«œ… ’Ê—… «··«⁄» ≈·Ï Ê÷⁄ «·‹ idle
                player.Image = Properties.Resources.idle;

                // ≈⁄«œ… ’Ê—… «·”Â„ «·√’·Ì…
                Arrow.Image = Properties.Resources.Arrow;

                // ≈⁄«œ… „ﬂ«‰ «·”Â„ √„«„ «··«⁄»
                Arrow.Top = player.Top + 35;
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {

                Arrow.Left = player.Left;
                player.Image = Properties.Resources.shoot;

            }


            // «· Õ—ﬂ ··√⁄·Ï
            if (e.KeyCode == Keys.Up)
            {
                if (player.Top > 50)
                {
                    player.Top -= 10;   // ‰«ﬁ’ 10 ·· Õ—ﬂ ··√⁄·Ï
                }
            }

            // «· Õ—ﬂ ··√”›·
            if (e.KeyCode == Keys.Down)
            {
                if (player.Top < 230)
                {
                    player.Top += 10;   // “«∆œ 10 ·· Õ—ﬂ ··√”›·
                }
            }
        }

        private void pictureBox1_LocationChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        void Balloon()
        {
            Random rnd = new Random();

            int x, y, z;

            // --- «·»«·Ê‰ «·√Ê· ---
            if (b_1.Top < 20)
            {
                // ≈⁄«œ… «·»«·Ê‰ ··√”›·
                b_1.Top = 300;

                // «Œ Ì«— „ﬂ«‰ ⁄‘Ê«∆Ì √›ﬁÌ
                x = rnd.Next(200, 600);

                // Ê÷⁄ «·»«·Ê‰ ›Ì «·√”›· »„ﬂ«‰ ÃœÌœ
                b_1.Location = new Point(x, 500);
            }

            // --- «·»«·Ê‰ «·À«‰Ì ---
            if (b_2.Top < 20)
            {
                b_2.Top = 300;

                y = rnd.Next(200, 600);

                b_2.Location = new Point(y, 500);
            }

            // --- «·»«·Ê‰ «·À«·À ---
            if (b_3.Top < 20)
            {
                b_3.Top = 300;

                z = rnd.Next(200, 600);

                b_3.Location = new Point(z, 500);
            }
            else
            {
                //  Õ—Ìﬂ «·»«·Ê‰«  ··√⁄·Ï
                b_1.Top -= 5;
                b_2.Top -= 8;
                b_3.Top -= 10;
            }

        }
        int score;

        void Game()
        {
            // --- «’ÿœ«„ „⁄ «·»«·Ê‰ «·√Ê· ---
            if (Arrow.Bounds.IntersectsWith(b_1.Bounds))
            {
                b_1.Top = 400;   // ≈⁄«œ… «·»«·Ê‰ ··√”›·
                score += 1;     // “Ì«œ… «·‰ﬁ«ÿ
                label1.Text = "Score: " + score;

                Arrow.Image = Properties.Resources.Explosion; // ’Ê—… «·«‰›Ã«—
            }

            // --- «’ÿœ«„ „⁄ «·»«·Ê‰ «·À«‰Ì ---
            if (Arrow.Bounds.IntersectsWith(b_2.Bounds))
            {
                b_2.Top = 400;
                score += 1;
                label1.Text = "Score: " + score;

                Arrow.Image = Properties.Resources.Explosion;
            }

            // --- «’ÿœ«„ „⁄ «·»«·Ê‰ «·À«·À ---
            if (Arrow.Bounds.IntersectsWith(b_3.Bounds))
            {
                b_3.Top = 400;
                score += 1;
                label1.Text = "Score: " + score;

                Arrow.Image = Properties.Resources.Explosion;
            }
        }



        private void timer1_Tick(object sender, EventArgs e)
        {
            Shoot();
            Balloon();
            Game();
        }

        private void Arrow_Click(object sender, EventArgs e)
        {

        }
    }
}

