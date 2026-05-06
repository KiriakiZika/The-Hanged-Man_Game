using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace The_Hanged_Man
{
    public class Manager_Difficulty : Panel
    {
        public static int startTries;
        //mainform creates buttons for difficulty with hard-coded numbers!
        public static readonly Dictionary<int, int> DifficultyTries = new Dictionary<int, int>
        {
            { 1, 26 }, // FUN
            { 2, 15 }, // EASY
            { 3, 10 }, // DEFAULT
            { 4, 5 },  // HARD
            { 5, 2 },  // EXTREME
            { 6, 0 }   // IMPOSSIBLE
        };

        public static MainForm mf;
        int diffLevel = 0; //1 to 6: difficulty level
        PictureBox pb = new PictureBox();
        Label lbl = new Label();

        public Manager_Difficulty(Panel mainPanel, int handler, String text, String fileName, Point loc)
        {
            this.diffLevel = handler;

            //pb : CENTERED IN PANEL
            pb.Parent = this;
            pb.Name = "pb" + handler;
            pb.Location = new Point(0, 40);
            pb.Cursor = System.Windows.Forms.Cursors.Hand;
            pb.Size = new System.Drawing.Size(60,60);
            pb.Image = System.Drawing.Image.FromFile(fileName);
            pb.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Controls.Add(pb);
            pb.BringToFront();

            //lbl : CENTERED ON TOP OF PICTUREBOX
            lbl.Parent = this;
            lbl.Name = "lbl" + handler;
            lbl.Text = text;
            lbl.AutoSize = true;
            Font = new Font("Reem Kufi", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            lbl.BackColor = Color.Transparent;
            lbl.ForeColor = SystemColors.ActiveCaption;
            this.Controls.Add(lbl);
            lbl.Location = new Point((pb.Width - lbl.Width) / 2, 0);
            lbl.BringToFront();

            //DifficultyManager Object : HYPERCLASS
            this.Parent = mainPanel;
            this.Name = "p" + handler;
            this.Location = loc;
            this.Size = new Size(60,100);
            this.BackColor = Color.Transparent;
            mainPanel.Controls.Add(this);
            this.BringToFront();

            pb.MouseHover += new EventHandler(CbHover);
            pb.MouseClick += new MouseEventHandler(CbClick);
        }

        //EVENT-LISTENERS
        public void CbHover(object sender, EventArgs e)
        {
            mf.audio.Play("audio/buttonhover.mp3", Manager_Audio.SoundCategory.UI);
        }
        public void CbClick(object sender, EventArgs e)
        {
            if (DifficultyTries.TryGetValue(diffLevel, out int tries))
            {
                startTries = tries;
                mf.manageJson.UpdateJSettings(newDifficulty: diffLevel);
                mf.Restart();
            }
            else
            {
                MessageBox.Show("Unexpected error occured.");
            }
        }
    }
}
