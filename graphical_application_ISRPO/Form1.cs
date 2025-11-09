using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace graphical_application_ISRPO
{

    public partial class Form1 : Form
    {
        private readonly string[] values = { "A","A","B","B","C","C","D","D",
                                             "E","E","F","F","G","G","H","H" };
        private Button[] buttons;
        private Button firstClicked, secondClicked;
        private int moves = 0;
        private Label labelMoves;
        private Button buttonReset;

        public Form1()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeGame()
        {
            buttons = new Button[16];
            for (int i = 0; i < 16; i++)
            {
                var btn = new Button
                {
                    Size = new Size(60, 60),
                    Location = new Point(40 + (i % 4) * 65, 40 + (i / 4) * 65),
                    Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                    Text = "?",
                    Tag = i
                };
                btn.Click += Card_Click;
                Controls.Add(btn);
                buttons[i] = btn;
            }

            labelMoves = new Label { AutoSize = true, Location = new Point(10, 12), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            buttonReset = new Button { Text = " Новая игра", Location = new Point(110, 310), Size = new Size(100, 30) };

            
            buttonReset.Click += ButtonReset_Click;

            Controls.Add(labelMoves);
            Controls.Add(buttonReset);

            ResetGame();
        }

        
        private void ButtonReset_Click(object sender, EventArgs e)
        {
            ResetGame();
        }

        private void ResetGame()
        {
            moves = 0;
            labelMoves.Text = "Ходы: 0";

            // Перемешиваем значения без кортежей
            var rnd = new Random();
            for (int i = values.Length - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                string temp = values[i];
                values[i] = values[j];
                values[j] = temp;
            }

            foreach (var btn in buttons)
            {
                btn.Text = "?";
                btn.Enabled = true;
                btn.BackColor = SystemColors.Control;
            }
            firstClicked = secondClicked = null;
        }

        private void Card_Click(object sender, EventArgs e)
        {
            var clicked = sender as Button;
            if (clicked == null || clicked.Text != "?" || secondClicked != null) return;

            int index = (int)clicked.Tag;
            clicked.Text = values[index];

            if (firstClicked == null)
            {
                firstClicked = clicked;
                firstClicked.BackColor = Color.LightSkyBlue;
            }
            else
            {
                secondClicked = clicked;
                secondClicked.BackColor = Color.LightSkyBlue;
                moves++;
                labelMoves.Text = $"Ходы: {moves}";

                if (firstClicked.Text == secondClicked.Text)
                {
                    firstClicked.Enabled = false;
                    secondClicked.Enabled = false;
                    firstClicked.BackColor = Color.LightGreen;
                    secondClicked.BackColor = Color.LightGreen;

                    int opened = 0;
                    foreach (var b in buttons) if (!b.Enabled) opened++;
                    if (opened == 16)
                        MessageBox.Show($" Победа!Ходов: {moves}", "Memory Match",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                    firstClicked = secondClicked = null;
                }
                else
                {
                    Timer timer = new Timer { Interval = 700 };
                    timer.Tick += (s, _) =>
                    {
                        firstClicked.Text = "?";
                        secondClicked.Text = "?";
                        firstClicked.BackColor = SystemColors.Control;
                        secondClicked.BackColor = SystemColors.Control;
                        firstClicked = secondClicked = null;
                        timer.Stop();
                    };
                    timer.Start();
                }
            }
        }
    }
}