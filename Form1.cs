using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tic_Tac_Tow_Game.Properties;

namespace Tic_Tac_Tow_Game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color White= Color.FromArgb(255,255,255);

            Pen WithPen=new Pen(White);
            WithPen.Width = 15;
            
            WithPen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            WithPen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            e.Graphics.DrawLine(WithPen, 492, 100, 492, 450);
            // الخط الثاني (بين العمود 2 و 3)
            e.Graphics.DrawLine(WithPen, 622, 100, 622, 450);

            // --- الخطوط الأفقية (Horizontal) ---
            // الخط الأفقي الأول (تحت أول صف)
            e.Graphics.DrawLine(WithPen, 360, 205, 750, 205);

            // الخط الأفقي الثاني (تحت ثاني صف) - قمنا بزيادة الرقم لـ 335 بدلاً من 305
            e.Graphics.DrawLine(WithPen, 360, 335, 750, 335);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ChangeImage(button1);
        }

        enum enPlayer { player1, player2 }
        enum enWinner
        {
            player1,player2,Draw,GameInProgress
        }
        enPlayer PlayerTurn=enPlayer.player1;
        struct StGameStatus
        {
            public short PlyCount;
            public enWinner Winner;
            public bool GameOver;
        }
        StGameStatus GameStatus;

        bool CheackValue(Button btn1,Button btn2,Button btn3)
        {
            if (btn1.Tag.ToString() != "?" && btn1.Tag.ToString() == btn2.Tag.ToString() && btn1.Tag.ToString() == btn3.Tag.ToString())
            {
                DisabeldAllControls();
                btn1.BackColor = Color.GreenYellow;
                btn2.BackColor = Color.GreenYellow;
                btn3.BackColor = Color.GreenYellow;

                if (btn1.Tag.ToString() == "X")
                {
                    GameStatus.Winner=enWinner.player1;
                    GameStatus.GameOver=true;
                    EndGame();
                    return true;
                }
                else
                {
                    GameStatus.Winner =enWinner.player2;
                    GameStatus.GameOver=false;
                    EndGame();
                    return true;
                }

            }
            GameStatus.GameOver = false;
            return false;
        }

        void EndGame()
        {
            LblTurn.Text = "Game Over";

            switch (GameStatus.Winner)
            {
                case enWinner.player1:
                    LblWinner.Text = "Player1";
                    break;
                case enWinner.player2:
                    LblWinner.Text = "Player2";
                    break;
                default:
                    LblWinner.Text = "Draw";
                    break;
            }
            MessageBox.Show("Game Over", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void checkWinner()
        {
            if (CheackValue(button1, button2, button3))
                return;
            if (CheackValue(button4, button5, button6))
                return;
            if (CheackValue(button7, button8, button9))
                return;
            if (CheackValue(button1, button4, button7))
                return;
            if (CheackValue(button2, button5, button8))
                return;
            if (CheackValue(button3, button6, button9))
                return;
            if (CheackValue(button1, button5, button9))
                return;
            if (CheackValue(button3, button5, button7))
                return;
        }

        public void ChangeImage(Button Btn)
        {
            if (Btn.Tag.ToString() == "?")
            {
                switch (PlayerTurn)
                {
                    case enPlayer.player1:
                        Btn.BackgroundImage = Resources.X_PNG_Clipart_removebg_preview;
                        PlayerTurn = enPlayer.player2;
                        LblTurn.Text = "Player 2";
                        GameStatus.PlyCount++;
                        Btn.Tag = "X";
                        checkWinner();
                        break;
                    case enPlayer.player2:
                        Btn.BackgroundImage = Resources.O_image_removebg_preview;
                        PlayerTurn = enPlayer.player1;
                        LblTurn.Text = "Player1";
                        Btn.Tag = "O";
                        GameStatus.PlyCount++;
                        checkWinner();
                        break;
                }

            }
            else { 
            MessageBox.Show("Wrong Choice ", "Wrong",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (GameStatus.PlyCount == 9 && GameStatus.Winner==enWinner.GameInProgress)
            {
                GameStatus.GameOver = true;
                GameStatus.Winner = enWinner.Draw;
                EndGame();
            }
        }

        void DisabeldAllControls()
        {
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;
            button6.Enabled = false;
            button7.Enabled = false;
            button8.Enabled = false;
            button9.Enabled = false;

        }

        void EneabledAllControls()
        {
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;
            button5.Enabled = true;
            button6.Enabled = true;
            button7.Enabled = true;
            button8.Enabled = true;
            button9.Enabled = true;

        }
        void RestButton(Button btn)
        {
            btn.BackgroundImage = Resources.Question_Mark_removebg_preview;
            btn.Tag = "?";
            btn.BackColor = Color.Transparent;
        }

        public void RestartGame()
        {
            EneabledAllControls();  
            RestButton(button1 );
            RestButton(button2 );
            RestButton(button3 );
            RestButton(button4 );
            RestButton(button5 );
            RestButton(button6 );
            RestButton(button7 );
            RestButton(button8 );
            RestButton(button9 );

            PlayerTurn = enPlayer.player1;
            LblTurn.Text = "Player1";

            GameStatus.PlyCount = 0;
            GameStatus.GameOver = false;
            GameStatus.Winner = enWinner.GameInProgress;
            LblWinner.Text = "In Progress";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ChangeImage(button2);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ChangeImage(button3);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ChangeImage(button4);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ChangeImage(button5);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ChangeImage(button6);

        }

        private void button7_Click(object sender, EventArgs e)
        {
            ChangeImage(button7);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            ChangeImage(button8);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            ChangeImage(button9);
        }

        private void BtnRestart_Click(object sender, EventArgs e)
        {
            RestartGame();
        }
    }
}
