using System.Drawing.Printing;

namespace TrialApp
{
    public partial class Form1 : Form
    {
        // D E V E L O P E D    B Y    M U S T A F A W I P E D //

        // G I T H U B . C O M /  M U S T A F A W I P E D / B O M B - G A M E

        // H T T P S : / / M U S T A F A W I P E D . M E

        public Form1()
        {
            InitializeComponent();
        }

        SortedList<string, Button> buttons = new SortedList<string, Button>();

        SortedList<String, String> bombs = new SortedList<String, String>();

        bool gameStatus = false;
        int point = 0;
        int counter = 0;
        int bombCount = 5;
        int foundedBombCount = 0;
        bool isBombFoundVisibility = true;

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 1; i <= 35; i++)
            {
                string buttonName = "w" + i.ToString() + "Btn";
                Control[] found = this.Controls.Find(buttonName, true);
                if (found.Length > 0 && found[0] is Button btn)
                {
                    buttons.Add(i.ToString(), btn);
                }
            }
            bombCountLbl.Text = "Bomba Sayýsý: " + bombCount.ToString();
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            if (gameStatus)
            {
                DialogResult result = MessageBox.Show("Oyunu bitirmek istediðine emin misin?", "BOMB GAME", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    finishGame();
                }

                return;
            }

            gameStatus = true;
            gameBox.Enabled = true;
            btnBaslat.Text = "Oyunu Bitir";


            for (int i = 0; i < bombCount; i++)
            {
                addRandomNumber();
            }

            MessageBox.Show("Oyun baþladý!", "Bomb Game", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void addRandomNumber()
        {
            Random random = new Random();

            while (true)
            {
                int number = random.Next(1, 36);
                if (!bombs.ContainsKey(number.ToString()))
                {
                    bombs.Add(number.ToString(), "bomb");
                    break;
                }
            }
        }

        private void finishGame()
        {
            MessageBox.Show("Oyun istatistiði:\nPuan: " + point + "\nAdým: " + counter, "BOMB GAME", MessageBoxButtons.OK, MessageBoxIcon.Information);
            for (int i = 1; i <= buttons.Count; i++)
            {
                buttons[i.ToString()].BackColor = Color.White;
            }
            point = 0;
            bombs.Clear();
            counter = 0;
            gameBox.Enabled = false;
            gameStatus = false;
            btnBaslat.Text = "Baþlat";
            foundedBombCount = 0;
            foundedBombsLbl.Text = "Bulunan Bombalar:";
        }

        private void wClick(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (btn.BackColor == Color.Green)
            {
                return;
            }

            string number = btn.Text.Substring(1);

            counter++;

            if (bombs.ContainsKey(number.ToString()))
            {
                btn.BackColor = Color.Red;
                finishGame();

            }
            else
            {
                if (int.TryParse(number, out int btnNumber))
                {
                    List<int> doItGreen = new List<int>();
                    btn.BackColor = Color.Green;
                    point++;

                    doItGreen.Add(btnNumber - 1);
                    doItGreen.Add(btnNumber + 1);
                    doItGreen.Add(btnNumber + 4);
                    doItGreen.Add(btnNumber + 5);
                    doItGreen.Add(btnNumber + 6);
                    doItGreen.Add(btnNumber - 4);
                    doItGreen.Add(btnNumber - 5);
                    doItGreen.Add(btnNumber - 6);

                    for (int i = 0; i < doItGreen.Count; i++)
                    {
                        if (doItGreen[i] > 0 && doItGreen[i] < 36 && !bombs.ContainsKey(doItGreen[i].ToString()))
                        {
                            buttons[doItGreen[i].ToString()].BackColor = Color.Green;
                            point++;
                        }
                        if (doItGreen[i] > 0 && doItGreen[i] < 36 && bombs.ContainsKey(doItGreen[i].ToString()))
                        {
                            if (!foundedBombsLbl.Text.Contains(buttons[doItGreen[i].ToString()].Text) && isBombFoundVisibility)
                            {
                                foundedBombsLbl.Text += " " + buttons[doItGreen[i].ToString()].Text;
                                foundedBombCount++;
                                buttons[doItGreen[i].ToString()].BackColor = Color.IndianRed;
                            }
                        }
                    }

                    if (foundedBombCount == bombCount)
                    {
                        MessageBox.Show("Tebrikler! Oyunu baþarýyla bitirdiniz!", "BOMB GAME", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        finishGame();
                    }
                }
            }

        }

        private void ayarlarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (gameStatus)
            {
                MessageBox.Show("Oyun baþladýktan sonra ayarlar açýlmaz.", "BOMB GAME", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (SettingsForm frm = new SettingsForm())
            {
                if(frm.ShowDialog() == DialogResult.OK)
                {
                    bombCount = frm.bombCount;
                    bombCountLbl.Text = "Bomba Sayýsý: " + bombCount;
                    isBombFoundVisibility = frm.bombVisibility;
                    foundedBombsLbl.Visible = frm.bombVisibility;
                }
            }
        }
    }
}
