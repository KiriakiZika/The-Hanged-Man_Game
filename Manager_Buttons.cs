using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace The_Hanged_Man
{
    //Custom Buttons: Including one Pb and one Label, with event listeners
    public class Manager_Buttons : Panel
    {
        public static MainForm mf;
        int handler = 0;
        PictureBox pb = new PictureBox();
        Label lbl = new Label();

        public Manager_Buttons(Panel mainPanel, int handler, String text, Point loc)
        {
            this.handler = handler;

            //pb : CENTERED IN PANEL
            pb.Parent = this;
            pb.Name = "pb" + handler;
            pb.Location = new Point(0, 0);
            pb.Cursor = System.Windows.Forms.Cursors.Hand;
            if (handler < 3) { pb.Size = new System.Drawing.Size(170, 50); }
            else { pb.Size = new System.Drawing.Size(210, 50); }
            pb.Image = System.Drawing.Image.FromFile("imgs/button.png");
            pb.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            pb.Tag = this;
            this.Controls.Add(pb);
            pb.BringToFront();

            //lbl : CENTERED IN PICTUREBOX
            lbl.Parent = pb;
            lbl.Name = "lbl" + handler;
            lbl.Text = text;
            lbl.AutoSize = true;
            lbl.Location = new Point((pb.Width - lbl.Width) / 2 - lbl.Width / 2 + 27, (pb.Height - lbl.Height) / 2 - 10);
            lbl.Font = new Font("Reem Kufi", 10.8F, FontStyle.Bold);
            lbl.BackColor = Color.Transparent;
            lbl.ForeColor = Color.Black;
            lbl.Tag = this;
            pb.Controls.Add(lbl);
            lbl.BringToFront();

            //ButtonManager Object : HYPERCLASS
            this.Parent = mainPanel;
            this.Name = "p" + handler;
            this.Location = loc;
            this.Size = pb.Size;
            this.BackColor = Color.Transparent;
            mainPanel.Controls.Add(this);
            this.BringToFront();

            pb.MouseHover += new EventHandler(CbHover);
            pb.MouseClick += new MouseEventHandler(CbClick);
            pb.MouseEnter += new EventHandler(CbEnter);
            pb.MouseLeave += new EventHandler(CbLeave);
            lbl.MouseHover += new EventHandler(CbHover);
            lbl.MouseClick += new MouseEventHandler(CbClick);
            lbl.MouseEnter += new EventHandler(CbEnter);
            lbl.MouseLeave += new EventHandler(CbLeave);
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
            if (sender is Control con && con.Tag is Manager_Buttons)
            {
                pb.Image = System.Drawing.Image.FromFile("imgs/button2.png");
            }
        }
        public void CbLeave(object sender, EventArgs e)
        {
            if (sender is Control con && con.Tag is Manager_Buttons)
            {
                pb.Image = System.Drawing.Image.FromFile("imgs/button.png");
            }
        }
        public void CbClick(object sender, EventArgs e)
        {
            if (sender is Control con && con.Tag is Manager_Buttons cb)
            {
                //CHOOSE
                if (cb.handler == 1)
                {
                    mf.ChooseLetter();
                }
                //GUESS
                if (cb.handler == 2)
                {
                    mf.GuessWord();
                }
                //RESTART
                if (cb.handler == 3)
                {
                    mf.Restart();
                }
                //DIFFICULTY
                if (cb.handler == 4)
                {
                    mf.ManageDifficulty();
                }
                //AUDIO
                if (cb.handler == 5)
                {
                    mf.ManageAudio();
                }
            }
        }

        public void Restart()
        {
            mf = null;
        }
    }
}

