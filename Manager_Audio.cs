using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace The_Hanged_Man
{
    public class Manager_Audio
    {
        //NUGET INSTALL - NAudio
        private MainForm mf;

        //category is chosen upon use of Play method
        private Dictionary<SoundCategory, List<AudioFileReader>> readersByCategory = new Dictionary<SoundCategory, List<AudioFileReader>>();
        private Dictionary<SoundCategory, List<WaveOutEvent>> playersByCategory = new Dictionary<SoundCategory, List<WaveOutEvent>>();
        private static Dictionary<SoundCategory, float> categoryVolumes = new Dictionary<SoundCategory, float>();
        public enum SoundCategory
        {
            UI, //buttons, sounds & other ui
            Background, //background
        }

        public Manager_Audio(MainForm mf)
        {
            foreach (SoundCategory category in Enum.GetValues(typeof(SoundCategory)))
            {
                readersByCategory[category] = new List<AudioFileReader>();
                playersByCategory[category] = new List<WaveOutEvent>();
            }

            this.mf = mf;
        }
        public void MakeAudioSlider(Panel mainPanel, SoundCategory category, int Y) //Y is a coordinate
        {
            //endeiktiko lbl
            Label lbl = new Label();
            lbl.Text = $"Change the volume of {category} sounds";
            lbl.AutoSize = true;
            lbl.Font = new Font("Reem Kufi", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            lbl.BackColor = Color.Transparent;
            lbl.ForeColor = SystemColors.ActiveCaption;
            mainPanel.Controls.Add(lbl);
            lbl.Location = new Point((mainPanel.Width - lbl.Width) / 2, Y);
            lbl.BringToFront();

            //NuGet Install - Guna.UI2.WinForms
            var slider = new Guna.UI2.WinForms.Guna2TrackBar
            {
                Minimum = 0,
                Maximum = 100,
                Width = 200
            };
            if (categoryVolumes.TryGetValue(category, out float volume))
            {
                slider.Value = (int)(volume * 100);
            }
            slider.Location = new Point((mainPanel.Width - slider.Width) / 2, lbl.Height + 20 + Y);
            
            //handle change in volume
            slider.ValueChanged += (s, e) => {
                //MessageBox.Show((slider.Value).ToString());
                float catVolume = (float)Math.Round(slider.Value / 100f, 2);
                categoryVolumes[category] = catVolume; // update only the one category
                mf.manageJson.UpdateJSettings(newAudioVolumes: categoryVolumes);
                ChangeVolume(category, catVolume);
            };
            
            mainPanel.Controls.Add(slider);
        }

        //Category Volumes handlers
        public void SetCategoryVolumes(Dictionary<SoundCategory, float> categoryVol)
        {
            try
            {
                foreach (var categ in categoryVol)
                {
                    categoryVolumes[categ.Key] = categ.Value;
                }
            }
            catch { MessageBox.Show("Audio not found."); return; }
        }

        //ACTIONS
        public void Play(string relativePath, SoundCategory category)
        {
            try
            {
                var reader = new AudioFileReader(relativePath)
                {
                    Volume = categoryVolumes[category] //float value of category - volume
                };

                var output = new WaveOutEvent();
                output.Init(reader);
                output.Play();

                readersByCategory[category].Add(reader);
                playersByCategory[category].Add(output);
            }
            catch (Exception e)
            {
                MessageBox.Show($"No such file could be played {relativePath}.\n{e}");
                return; 
            }
        }
        public void Stop(SoundCategory category)
        {
            foreach (var player in playersByCategory[category])
            {
                player.Stop();
                player.Dispose();
            }
            playersByCategory[category].Clear();

            foreach (var reader in readersByCategory[category])
            {
                reader.Dispose();
            }
            readersByCategory[category].Clear();
        }
        private void ChangeVolume(SoundCategory category, float volume)
        {
            // Update all players in this category
            if (readersByCategory.TryGetValue(category, out var readers))
            {
                foreach (var reader in readers)
                {
                    reader.Volume = volume; // AudioFileReader has a Volume property
                }
            }
        }
        public void StopAll()
        {
            foreach (var playerList in playersByCategory.Values)
            {
                foreach (var player in playerList)
                {
                    player.Stop();
                    player.Dispose();
                }
                playerList.Clear();
            }

            foreach (var readerList in readersByCategory.Values)
            {
                foreach (var reader in readerList)
                {
                    reader.Dispose();
                }
                readerList.Clear();
            }
        }
    }
}
