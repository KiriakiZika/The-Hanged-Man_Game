using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace The_Hanged_Man
{
    public partial class MainForm : Form
    {
        //IMPORTANT COMPONENTS
        String word = ""; //word that the player has to guess
        int triesRemaining; //tries remaining for player, when tries<0 -> lose

        //MANAGER CLASSES COMPONENTS
        Panel panel2 = new Panel(); //manage difficulty
        Panel panel3 = new Panel(); //manage audio
        public Manager_Audio audio;
        public Manager_JSON manageJson;

        bool backbtn_state; //true=>game, false=>settings
        bool guessing = false; //false:main menu-picking letters, true:guessing word
        public List<TextBox> lettersToGuess = new List<TextBox>();
        
        //CONSTRUCTOR
        public MainForm()
        {
            InitializeComponent();
            audio = new Manager_Audio(this);
            manageJson = new Manager_JSON(this);
            manageJson.LoadJSON(); //Loads prefered settings

            //Managers get the instance to MainForm
            Manager_Buttons.mf = this;
            Manager_Difficulty.mf = this;
            Manager_Letters.mf = this;
            audio.Play("audio/OverThePines.mp3", Manager_Audio.SoundCategory.Background);

            //GUI
            panelMain.Visible = true;
            panelSettings.Visible = false;
            
            if (ChooseWord(""))
            {
                //MessageBox.Show(word.ToString());
            }
            else
            {
                Restart();
            }

            triesRemaining = Manager_Difficulty.startTries; //this will decrement
            MainMenu();
            SettingsMenu();
        }

        //CONSTRUCTOR HELPER CLASSES: 1+2+3
        private bool ChooseWord(string costumWord)
        {
            if (!costumWord.Equals("")) { word = costumWord.ToUpper(); return true; }

            //Picks random word from dictionary
            try
            {
                string filePath = "language/englishwords.json";
                string json = File.ReadAllText(filePath);

                // Step 1: parse outer JSON (string wrapper)
                string innerJson = JsonSerializer.Deserialize<string>(json);

                // Step 2: parse the actual dictionary
                Dictionary<string, string> words = JsonSerializer.Deserialize<Dictionary<string, string>>(innerJson);

                // Step 3: pick random word
                Random rnd = new Random();
                int randomKey = rnd.Next(1, words.Count + 1);
                word = words[randomKey.ToString()].ToUpper();

                return true;
            }
            catch
            {
                CostumMessageBox(false,"Can't find the file with the dictionary.");
                return false;
            }
        }
        private void MainMenu()
        {
            BackColor = ColorTranslator.FromHtml("#003346");

            //MAIN PANEL
            panelMain.Location = new Point(0, 0);
            panelMain.Size = this.ClientSize;

            //3/5
            //TRIESLABEL + PANEL W LETTERS OF WORD
            SetTries(); //default tries=10
            labelTries.Location = new Point(7, 8);
            pictureBoxSettings.Location = new Point(this.ClientSize.Width - pictureBoxSettings.Width - 10, 10);

            panelLetters.Size = new Size(word.Length * 37 + 10, label1.Height + 65);
            for (int i = 0; i < word.Length; i++)
            {
                new Manager_Letters(panelLetters, new Point(i * 37 + 10, panelLetters.Height - 35), word[i], true);
                //MessageBox.Show(word[i].ToString());
            }
            panelLetters.Location = new Point((this.ClientSize.Width - panelLetters.Width) / 2, 50 + labelTries.Height);
            label1.Location = new Point((this.panelLetters.Width - label1.Width) / 2, 0);
            label2.Visible = false;
            label2.Location = new Point((this.panelLetters.Width - label2.Width) / 2, 25);


            //2/5
            //ALPHABET
            panelAlphabet.Size = new Size(3 * this.ClientSize.Width / 5 + 20, 2 * this.ClientSize.Height / 5 - 27);
            panelAlphabet.Location = new Point(15, 2 * this.ClientSize.Width / 5);
            String alphabet_per_row = "QWERTYUIOP";
            for (int i = 0; i < alphabet_per_row.Length; i++)
            {
                new Manager_Letters(panelAlphabet, new Point(i * 40, 0), alphabet_per_row[i], false);
            }
            alphabet_per_row = "ASDFGHJKL";
            for (int i = 0; i < alphabet_per_row.Length; i++)
            {
                new Manager_Letters(panelAlphabet, new Point(i * 43 + 6, 45), alphabet_per_row[i], false);
            }
            alphabet_per_row = "ZXCVBNM";
            for (int i = 0; i < alphabet_per_row.Length; i++)
            {
                new Manager_Letters(panelAlphabet, new Point(i * 43 + 48, 45 * 2), alphabet_per_row[i], false);
            }

            //MAIN GAME BUTTONS
            panelButtons.Size = new Size(2 * this.ClientSize.Width / 5 - 20, panelAlphabet.Height);
            panelButtons.Location = new Point(panelAlphabet.Location.X + panelAlphabet.Width, panelAlphabet.Location.Y);
            Point loc1 = new Point((panelButtons.Width - 50) / 2 - 60, (panelButtons.Height - 50) / 2 - 50 / 2 - 5);
            Point loc2 = new Point(loc1.X, (panelButtons.Height - 50) / 2 + 50 / 2 + 5);
            new Manager_Buttons(panelButtons, 1, "CHOOSE LETTER", loc1);
            new Manager_Buttons(panelButtons, 2, "GUESS WORD", loc2);
        }
        private void SettingsMenu()
        {
            //SETTINGS BUTTONS
            Manager_Buttons mb1 = new Manager_Buttons(panelSettings, 3, "RESTART GAME", new Point(0, 0));
            Manager_Buttons mb2 = new Manager_Buttons(panelSettings, 4, "MANAGE DIFFICULTY", new Point(0, 0));
            Manager_Buttons mb3 = new Manager_Buttons(panelSettings, 5, "MANAGE AUDIO", new Point(0, 0));
            mb1.Location = new Point((this.ClientSize.Width - mb1.Width) / 2, 100);
            mb2.Location = new Point((this.ClientSize.Width - mb2.Width) / 2, 170);
            mb3.Location = new Point((this.ClientSize.Width - mb3.Width) / 2, 240);

            //MANAGE DIFFICULTY
            panel2.Size = new Size(this.ClientSize.Width / 2 + 100, this.ClientSize.Height / 2);
            panel2.Location = new Point(0, 0);
            panel2.BackColor = ColorTranslator.FromHtml("#003346");
            panelSettings.Controls.Add(panel2);

            new Manager_Difficulty(panel2, 1, "26", "imgs/fun.png", new Point(0, 20));
            new Manager_Difficulty(panel2, 2, "15", "imgs/easy.png", new Point(70, 20));
            new Manager_Difficulty(panel2, 3, "10", "imgs/default.png", new Point(140, 20));
            new Manager_Difficulty(panel2, 4, "5", "imgs/hard.png", new Point(210, 20));
            new Manager_Difficulty(panel2, 5, "2", "imgs/extreme.png", new Point(280, 20));
            new Manager_Difficulty(panel2, 6, "0", "imgs/impossible.png", new Point(350, 20));

            //MANAGE AUDIO
            panel3.Size = new Size(2*this.ClientSize.Width/3, 2*this.ClientSize.Height/3);
            panel3.Location = new Point(0, 0);
            panel3.BackColor = ColorTranslator.FromHtml("#003346");
            panelSettings.Controls.Add(panel3);

            audio.MakeAudioSlider(panel3, Manager_Audio.SoundCategory.UI, 20);
            audio.MakeAudioSlider(panel3, Manager_Audio.SoundCategory.Background, 130);
        }
        
        
        //"CHOOSE LETTER" BUTTON
        public void ChooseLetter()
        {
            //FIND WHICH LETTER IS SELECTED
            int alphabetLetterIndexSelected = Manager_Letters.FindSelected();
            if (alphabetLetterIndexSelected == -1) {
                CostumMessageBox(false, "Select a letter first!"); return; 
            }

            //guess if it's correct
            if (!guessing)
            {
                //IF LETTER NOT IN WORD
                if (!Manager_Letters.SearchLetterInstances(alphabetLetterIndexSelected))
                {
                    triesRemaining--;
                    SetTries();
                    Manager_Letters.alphabetLetters[alphabetLetterIndexSelected].Colour("red");
                    audio.Play("audio/wrong.mp3", Manager_Audio.SoundCategory.UI);
                }
                //ELSE - IF LETTER IN WORD
                //SearchLetterInstances(x) colours the letters
                //right audio plays inside method
            }

            //don't guess if it's correct (cuz you only guess if final word is correct)
            else
            {
                //FIND WHICH WORD LETTER IS FOCUSED
                int wordLetterIndexFocused = -1;
                for (int i = 0; i < lettersToGuess.Count; i++)
                {
                    if (lettersToGuess[i].Focused)
                    {
                        lettersToGuess[i].Text = Manager_Letters.alphabetLetters[alphabetLetterIndexSelected].lbl.Text;
                        wordLetterIndexFocused = i;
                        break;
                    }
                }
                if (lettersToGuess.Count == - 1) {
                    CostumMessageBox(false, "Select a position first!"); return; 
                }
                //if its not the last - focus the next textbox for easy use
                else if (wordLetterIndexFocused < lettersToGuess.Count - 1)
                {
                    lettersToGuess[wordLetterIndexFocused + 1].Focus();
                }
            }
        }
       
        //"GUESS WORD" BUTTON
        public void GuessWord()
        {
            //IF ALL LETTERS ARE FOUND -> WIN
            if (Manager_Letters.WordIsColoured()) { WinGame(); }

            //pressed guess for the 1st time -> ready for player input
            if (lettersToGuess.Count == 0)
            {
                guessing = true;
                label2.Visible = true;
                GuesserTextBoxes();
            }
            //pressed guess for the 2nd time -> guess if input is correct
            else
            {
                guessing = false;
                label2.Visible = false;
                
                //IF A LETTER IS NOT GUESSED -> BREAK
                if (!TextBoxesAreFilled())
                {
                    MessageBox.Show("Guess all the letters!");
                    audio.Play("audio/wrong.mp3", Manager_Audio.SoundCategory.UI);
                    DisposeTextBoxes();
                    return;
                }

                //IF ALL LETTERS ARE GUESSED
                String guessedWord = GetGuessedWord();
                //MessageBox.Show(guessedWord);
                
                //CORRECT GUESS
                if (guessedWord.Equals(word)) { WinGame(); }
                //INCORRECT GUESS
                else
                {
                    audio.Play("audio/wrong.mp3", Manager_Audio.SoundCategory.UI);
                    MessageBox.Show("Wrong guess :(");
                    triesRemaining--;
                    SetTries();
                    DisposeTextBoxes();
                }
            }
        }


        //HELPER METHODS
        private void GuesserTextBoxes()
        {
            //creates a textbox on top of every unfound letter in word
            for (int i = 0; i < Manager_Letters.wordLetters.Count; i++)
            {
                if (!Manager_Letters.wordLetters[i].coloured)
                {
                    TextBox tb = new TextBox()
                    {
                        Name = i.ToString(),
                        Font = new Font("Reem Kufi", 10.8F, FontStyle.Bold),
                        TextAlign = HorizontalAlignment.Center,
                        Size = Manager_Letters.wordLetters[i].Size,
                        Location = Manager_Letters.wordLetters[i].Location,
                        Enabled = true,
                        MaxLength = 1 //only one char at a time
                    };
                    panelLetters.Controls.Add(tb);
                    tb.BringToFront();
                    if (lettersToGuess.Count == 0) { tb.Focus(); }
                    lettersToGuess.Add(tb);
                }
            }
        }
        private bool TextBoxesAreFilled()
        {
            bool isFilled = true;
            for (int i = 0; i < lettersToGuess.Count; i++)
            {
                if (lettersToGuess[i].Text.Equals(""))
                {
                    isFilled = false;
                }
            }
            return isFilled;
        }
        private string GetGuessedWord()
        {
            string guessedWord = ""; //word player guessed

            //add all found letters
            for (int i = 0; i < Manager_Letters.wordLetters.Count; i++)
            {
                if (Manager_Letters.wordLetters[i].coloured)
                {
                    guessedWord += Manager_Letters.wordLetters[i].lbl.Text;
                }
            }

            //add all guessed letters
            for (int i = 0; i < lettersToGuess.Count; i++)
            {
                int positionInWord = int.Parse(lettersToGuess[i].Name);
                guessedWord = guessedWord.Insert(positionInWord, lettersToGuess[i].Text);
            }
            return guessedWord.ToUpper();
        }
        private void DisposeTextBoxes()
        {
            for (int i = 0; i < lettersToGuess.Count; i++)
            {
                lettersToGuess[i].Dispose();
            }
            lettersToGuess.Clear();
        }
        private void CostumMessageBox(bool isGood,string msg)
        {
            //Form : wrapper
            Form costumForm = new Form();
            costumForm.Text = "Message";
            costumForm.Size = new Size(300, 150);
            costumForm.StartPosition = FormStartPosition.CenterScreen;
            costumForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            costumForm.MaximizeBox = false;
            costumForm.MinimizeBox = false;
            costumForm.BackColor = isGood ? ColorTranslator.FromHtml("#31D843") : ColorTranslator.FromHtml("#D37573");
            
            //Label with msg
            Label lbl = new Label();
            lbl.Text = msg;
            lbl.Font = new Font("Reem Kufi", 10.8F, FontStyle.Bold);
            lbl.AutoSize = false;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.Dock = DockStyle.Fill;
            lbl.ForeColor = Color.Black;
            costumForm.Controls.Add(lbl);

            // Show as dialog
            costumForm.ShowDialog();
        }

        
        //SETTINGS SCREEEN
        private void pictureBoxSettings_Click(object sender, EventArgs e)
        {
            panelMain.Visible = false;
            panelSettings.Visible = true;

            //-----------SETTINGS SCREEN---------------------------------------------------------------
            panelSettings.BackColor = ColorTranslator.FromHtml("#003346");

            //MAIN PANEL
            panelSettings.Location = new Point(0, 0);
            panelSettings.Size = this.ClientSize;
            labelTitle.Text = "SETTINGS";
            labelTitle.Location = new Point((panelSettings.Width - labelTitle.Width) / 2,7);
            buttonBack.Location = new Point(panelSettings.Width - 40, 7);

            backbtn_state = true; //true=>game, false=>settings
            panel2.Visible = false;
            panel3.Visible = false;

            panel2.Location = new Point((panelSettings.Width-panel2.Width) / 2, (panelSettings.Height - panel2.Height) / 2);
            panel3.Location = new Point((panelSettings.Width-panel3.Width) / 2, (panelSettings.Height - panel3.Height) / 2);
        }

        //WIN/LOSE CONDITIONS
        private void SetTries()
        {
            if (triesRemaining < 0) { LoseGame(); }
            labelTries.Text = "TRIES LEFT: " + triesRemaining;
        }
        private void WinGame()
        {
            manageJson.UpdateJStatistics(newTotalWins:1);
            audio.Play("audio/win.mp3", Manager_Audio.SoundCategory.UI);
            CostumMessageBox(true, "CORRECT! YOU WON!");
            Restart();
        }
        private void LoseGame()
        {
            manageJson.UpdateJStatistics(newTotalLosses: 1);
            audio.Play("audio/wrong.mp3", Manager_Audio.SoundCategory.UI);
            CostumMessageBox(false, $"OUT OF TRIES.\nThe word was {word.ToLower()}");
            Restart();
        }

        //SETTINGS BUTTONS
        public void Restart()
        {
            audio.StopAll();
            Manager_Letters.Restart();
            MainForm f = new MainForm();
            this.Hide();
            f.ShowDialog();
            this.Close();
        }
        public void ManageDifficulty()
        {
            panel2.Visible = true;
            panel2.BringToFront();
            backbtn_state = false;
            labelTitle.Text = "HOW MANY TRIES:";
            labelTitle.Location = new Point((panelSettings.Width - labelTitle.Width) / 2, 7);
        }
        public void ManageAudio()
        {
            panel3.Visible = true;
            panel3.BringToFront();
            backbtn_state = false;
            labelTitle.Text = "MANAGE AUDIO:";
            labelTitle.Location = new Point((panelSettings.Width - labelTitle.Width) / 2, 7);
        }

        //BACK TO GAME
        private void buttonBack_Click(object sender, EventArgs e)
        {
            if (backbtn_state) //go to game
            {
                panelMain.Visible = true;
                panelSettings.Visible = false;
            }
            else //go to settings
            {
                pictureBoxSettings_Click(this, e);
            }
        }
    }
}
