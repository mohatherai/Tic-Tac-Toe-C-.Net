using System;
using System.Drawing;
using System.Windows.Forms;

namespace Tic_Tac_Toe_Game
{
    public partial class frTicTacToe : Form
    {
        public frTicTacToe()
        {
            InitializeComponent();
        }

        string currentPlayer = "X";

        Image X_Image = Properties.Resources.icons8_x_100;
        Image O_Image = Properties.Resources.icons8_o_100;

        void InitializeBoard()
        {
            foreach (Control c in panGame.Controls)
            {
                if (c is Button btn)
                {
                    btn.Tag = null;
                    btn.Text = "";
                    btn.BackgroundImage = null; 
                    btn.Click -= GameButton_Click;
                    btn.Click += GameButton_Click;

                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                }
            }

            currentPlayer = "X";
        }

        private void panGame_Paint(object sender, PaintEventArgs e)
        {
            Pen pen = new Pen(Color.Cyan, 8);
            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            int size = 450;
            int startX = (panGame.Width - size) / 2;
            int startY = 150;
            int cell = size / 3;

            e.Graphics.DrawLine(pen, startX + cell, startY, startX + cell, startY + size);
            e.Graphics.DrawLine(pen, startX + 2 * cell, startY, startX + 2 * cell, startY + size);

            e.Graphics.DrawLine(pen, startX, startY + cell, startX + size, startY + cell);
            e.Graphics.DrawLine(pen, startX, startY + 2 * cell, startX + size, startY + 2 * cell);
        }

        void GetPlayers()
        {
            lblPlayerX.Text = txtPlayerOne.Text;
            lblPlayerO.Text = txtPlayerTwo.Text;
        }

        bool IsEmpty()
        {
            return !(txtPlayerOne.Text == "" || txtPlayerTwo.Text == "");
        }

        void SwitchPlayer()
        {
            currentPlayer = (currentPlayer == "X") ? "O" : "X";
        }

        private void GameButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (btn.Tag != null)
                return;

            if (currentPlayer == "X")
                btn.BackgroundImage = X_Image;
            else
                btn.BackgroundImage = O_Image;

            btn.BackgroundImageLayout = ImageLayout.Stretch;
            btn.Tag = currentPlayer;

            // فحص الفوز
            if (CheckWin())
            {
                MessageBox.Show($"Player {currentPlayer} Wins! 🎉");

                if (currentPlayer == "X")
                    lblCounterX.Text = (int.Parse(lblCounterX.Text) + 1).ToString();
                else
                    lblCounterO.Text = (int.Parse(lblCounterO.Text) + 1).ToString();

                InitializeBoard();
                return;
            }

            if (IsDraw())
            {
                MessageBox.Show("Draw! 🤝");
                lblCounterDraw.Text = (int.Parse(lblCounterDraw.Text) + 1).ToString();
                InitializeBoard();
                return;
            }

            SwitchPlayer();
        }

        bool CheckWin()
        {
            Button[,] grid = new Button[3, 3]
            {
                { btnPos1, btnPos2, btnPos3 },
                { btnPos4, btnPos5, btnPos6 },
                { btnPos7, btnPos8, btnPos9 }
            };

            for (int i = 0; i < 3; i++)
            {
                if (grid[i, 0].Tag != null &&
                    grid[i, 0].Tag.Equals(grid[i, 1].Tag) &&
                    grid[i, 1].Tag.Equals(grid[i, 2].Tag))
                    return true;

                if (grid[0, i].Tag != null &&
                    grid[0, i].Tag.Equals(grid[1, i].Tag) &&
                    grid[1, i].Tag.Equals(grid[2, i].Tag))
                    return true;
            }

            if (grid[0, 0].Tag != null &&
                grid[0, 0].Tag.Equals(grid[1, 1].Tag) &&
                grid[1, 1].Tag.Equals(grid[2, 2].Tag))
                return true;

            if (grid[0, 2].Tag != null &&
                grid[0, 2].Tag.Equals(grid[1, 1].Tag) &&
                grid[1, 1].Tag.Equals(grid[2, 0].Tag))
                return true;

            return false;
        }

        bool IsDraw()
        {
            foreach (Control c in panGame.Controls)
            {
                if (c is Button btn && btn.Tag == null)
                    return false;
            }
            return true;
        }

        private void btnGetStarted_Click(object sender, EventArgs e)
        {
            panSetInformation.Visible = true;
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (!IsEmpty())
            {
                MessageBox.Show("Please Enter Name Of Players !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            GetPlayers();
            panPlay.Visible = true;
            InitializeBoard();
        }

        private void btnGameOver_Click(object sender, EventArgs e)
        {
            int x = int.Parse(lblCounterX.Text);
            int o = int.Parse(lblCounterO.Text);

            string winner = "";

            if (x > o)
                winner = lblPlayerX.Text;
            else if (o > x)
                winner = lblPlayerO.Text;
            else
                winner = "Draw!";

            frmWindoWiner frm = new frmWindoWiner(winner);
            frm.ShowDialog();
        }


    }
}