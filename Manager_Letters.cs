using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace The_Hanged_Man
{
    public class Manager_Letters : Panel
    {
        public static MainForm mf; //MainForm instance

        bool editable = false; //can delete=true, cant delete=false
        public bool selected = false;
        public bool coloured = false;

        public PictureBox pb = new PictureBox();
        public Label lbl = new Label();
        public static List<Manager_Letters> wordLetters = new List<Manager_Letters>();
        public static List<Manager_Letters> alphabetLetters = new List<Manager_Letters>();
        
        //CONSTRUCTOR
        public Manager_Letters(Panel parent, Point loc, char letter, bool editable)
        {
            //parent to child relationships
            //parent(from mf)->panel->pb->lbl

            //pb : CENTERED IN THIS (TYPE=PANEL)
            pb.Parent = this;
            pb.Tag = this;
            pb.ImageLocation = "imgs/letter.jpg";
            pb.Location = new Point(0, 0);
            pb.SizeMode = PictureBoxSizeMode.StretchImage;
            if (editable) { pb.Size = new Size(30, 30); }
            else { pb.Size = new Size(35, 40); }
            this.Controls.Add(pb);

            //lbl : CENTERED IN PB
            lbl.Parent = pb;
            lbl.Tag = this;
            lbl.Text = letter.ToString();
            lbl.AutoSize = true;
            if (editable) { lbl.Location = new Point(5, 0); }
            else { lbl.Location = new Point(7, 3); }
            lbl.Font = new Font("Reem Kufi", 10.8F, FontStyle.Bold);
            lbl.BackColor = Color.Transparent;
            lbl.ForeColor = Color.Black;
            pb.Controls.Add(lbl);
            lbl.BringToFront();

            //this = PANEL : HYPERCLASS
            this.Parent = parent;
            this.Location = loc;
            this.Size = pb.Size;
            this.BackColor = Color.Transparent;
            parent.Controls.Add(this);
            this.BringToFront();
            
            this.editable = editable;
            lbl.Visible = true;
            //letter of word
            if (editable)
            {
                wordLetters.Add(this);
                if (lbl.Text.Equals("-")) //if it's -, you dont have to guess
                {
                    Colour("green");
                }
                else { lbl.Visible = false; } //if it's a normal letter, make lbl invisible
            }
            //letter of alphabet
            else
            {
                pb.MouseHover += new EventHandler(CbHover);
                pb.MouseClick += new MouseEventHandler(CbClick);
                pb.MouseEnter += new EventHandler(CbEnter);
                pb.MouseLeave += new EventHandler(CbLeave);
                lbl.MouseHover += new EventHandler(CbHover);
                lbl.MouseClick += new MouseEventHandler(CbClick);
                lbl.MouseEnter += new EventHandler(CbEnter);
                lbl.MouseLeave += new EventHandler(CbLeave);

                alphabetLetters.Add(this);
            }
        }

        //EVENT-LISTENERS
        public void CbHover(object sender, EventArgs e)
        {
            if (sender is Control con && con.Tag is Manager_Buttons)
            {
                mf.audio.Play("audio/buttonhover.mp3", Manager_Audio.SoundCategory.UI);
            }
        }
        public void CbEnter(object sender, EventArgs e)
        {
            if (sender is Control con && con.Tag is Manager_Letters && !selected && !coloured)
            {
                pb.Image = System.Drawing.Image.FromFile("imgs/letter2.jpg");
            }
        }
        public void CbLeave(object sender, EventArgs e)
        {
            if (sender is Control con && con.Tag is Manager_Letters && !selected && !coloured)
            {
                pb.Image = System.Drawing.Image.FromFile("imgs/letter.jpg");
            }
        }
        public void CbClick(object sender, EventArgs e)
        {
            if (sender is Control con && con.Tag is Manager_Letters cb && !coloured)
            {
                selected = !selected;
                if (selected)
                {
                    for (int i = 0; i < alphabetLetters.Count; i++)
                    {
                        if (alphabetLetters[i].selected)
                        {
                            alphabetLetters[i].DeselectLetter();
                        }
                    }
                    SelectLetter();
                }
                else
                {
                    DeselectLetter();
                }
            }
        }

        //ACTIONS
        public void SelectLetter()
        {
            selected = true;
            pb.Image = System.Drawing.Image.FromFile("imgs/letter2.jpg");
        }
        public void DeselectLetter()
        {
            selected = false;
            pb.Image = System.Drawing.Image.FromFile("imgs/letter.jpg");
        }
        public void Colour(string colour)
        {
            editable = false;
            selected = false;
            coloured = true;
            lbl.Visible = true;
            pb.ImageLocation = $"imgs/letter_{colour}.png";
        }

        //HELP METHODS
        public static int FindSelected()
        {
            //Find which one alphabet letter is selected at any given point
            int x = -1;
            for (int i = 0; i < alphabetLetters.Count; i++)
            {
                if (alphabetLetters[i].selected)
                {
                    x = i;
                    break;
                }
            }
            return x;
        }
        public static bool SearchLetterInstances(int x)
        {
            //search word for a letter, find all instances
            bool letterinword = false;
            for (int i = 0; i < wordLetters.Count; i++)
            {
                if (wordLetters[i].lbl.Text.Equals(alphabetLetters[x].lbl.Text))
                {
                    //update word & alphabet letters
                    wordLetters[i].Colour("green");
                    alphabetLetters[x].Colour("green");

                    letterinword = true;
                }
            }
            if (letterinword){ mf.audio.Play("audio/right.mp3", Manager_Audio.SoundCategory.UI); }
            
            return letterinword;
        }
        public static bool WordIsColoured()
        {
            //Check if all letters in word are coloured
            bool allcoloured = true;
            for (int i = 0; i < Manager_Letters.wordLetters.Count; i++)
            {
                if (!Manager_Letters.wordLetters[i].coloured)
                {
                    allcoloured = false;
                }
            }
            return allcoloured;
        }

        public override string ToString()
        {
            return "letter: " + lbl.Text + " editable: " + editable;
        }
        public static void Restart()
        {
            alphabetLetters.Clear();
            wordLetters.Clear();
        }
    }
}
