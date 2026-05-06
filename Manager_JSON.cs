using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static The_Hanged_Man.Manager_Audio;

namespace The_Hanged_Man
{
    public class Manager_JSON
    {
        private MainForm mf;
        static string fileName = "data.json";

        public Manager_JSON(MainForm mf)
        {
            this.mf = mf;
        }

        public void LoadJSON()
        {
            //EXAMPLE JSON, Settings key
            /*{
            "Settings": {
                "Difficulty": 3,
                "Audio": {
                    "UI": 0.7,
                    "Background": 0.4
                },
            "Statistics": {
                "TotalWins": 12,
                "TotalLosses": 5
                }
            }*/

            // If file doesn't exist, create it with defaults
            if (!File.Exists(fileName))
            {
                //Default difficulty
                int diff = 3;
                //Default dictionary
                var defaultVolumes = new Dictionary<SoundCategory, float>
                {
                    { SoundCategory.Background, 1.0f },
                    { SoundCategory.UI, 1.0f }
                };
                WriteJSON(diff, defaultVolumes,0,0);
            }
            // If file exists, read and deserialize
            ReadJSON();
        }
        
        //create or overwrite json file
        private void WriteJSON(int difficulty, Dictionary<SoundCategory, float> audioVolumes,int totalWins, int totalLosses)
        {
            // Build the object structure for serialization
            var data = new
            {
                Settings = new
                {
                    Difficulty = difficulty,
                    Audio = audioVolumes.ToDictionary(
                        kvp => kvp.Key.ToString(),
                        kvp => kvp.Value
                    )
                },
                Statistics = new
                {
                    TotalWins = totalWins,
                    TotalLosses = totalLosses
                }
            };

            // Create directory if it doesn't exist, else overwrite changes
            var dir = Path.GetDirectoryName(fileName);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            // Serialize and write to file
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(fileName, json);
        }
        
        //read and update
        private void ReadJSON()
        {
            // Load and parse JSON
            string json = File.ReadAllText(fileName);
            JsonDocument doc = JsonDocument.Parse(json);

            // Settings key
            var settings = doc.RootElement.GetProperty("Settings");

            // Read difficulty - int (from 1 to 6)
            int difficulty = settings.GetProperty("Difficulty").GetInt32();

            // Read audio dictionary
            var audioElement = settings.GetProperty("Audio");
            Dictionary<SoundCategory, float> categoryVolumes = new Dictionary<SoundCategory, float>();

            //Go through all categories and volume floats
            foreach (var property in audioElement.EnumerateObject())
            {
                if (Enum.TryParse(property.Name, out SoundCategory category))
                {
                    categoryVolumes[category] = property.Value.GetSingle();
                }
            }

            //Update
            UpdateInGameValues(difficulty,categoryVolumes);
        }
        public void UpdateInGameValues(int difficulty, Dictionary<SoundCategory, float> categoryVolumes)
        {
            //if difficulty valid
            if (Manager_Difficulty.DifficultyTries.TryGetValue(difficulty, out int tries))
            {
                //update ingame value of tries
                Manager_Difficulty.startTries = tries;
            }
            else
            {
                MessageBox.Show("Unexpected error occured.");
            }

            // if categoryvolumes not empty
            if (categoryVolumes != null && categoryVolumes.Count > 0)
            {
                //update ingame value of audio.categories/volumes
                mf.audio.SetCategoryVolumes(categoryVolumes);
            }
        }


        //update changed difficulty OR audio
        public void UpdateJSettings(int newDifficulty = -1, Dictionary<SoundCategory, float> newAudioVolumes = null)
        {
            //newDifficulty is either new value or -1, meaning audio changed
            //newAudioVolume is either new or null, meaning difficulty changed

            // Read existing JSON
            string json = File.ReadAllText(fileName);
            var doc = JsonDocument.Parse(json);

            // Deserialize settings
            var settingsElement = doc.RootElement.GetProperty("Settings");
            
            //get unchanged difficulty
            float currentDifficulty = settingsElement.GetProperty("Difficulty").GetInt32();
            
            //get unchanged audiovolumes
            var audioElement = settingsElement.GetProperty("Audio");
            var currentAudioVolumes = new Dictionary<SoundCategory, float>();
            foreach (var prop in audioElement.EnumerateObject())
            {
                if (Enum.TryParse(prop.Name, out SoundCategory category))
                {
                    currentAudioVolumes[category] = prop.Value.GetSingle();
                }
            }

            // Deserialize statistics too (to preserve them)
            var statisticsElement = doc.RootElement.GetProperty("Statistics");
            int totalWins = statisticsElement.GetProperty("TotalWins").GetInt32();
            int totalLosses = statisticsElement.GetProperty("TotalLosses").GetInt32();

            // Apply changes for difficulty
            int updatedDifficulty;
            if (newDifficulty == -1) //if not changed, use current
            {
                updatedDifficulty = (int)currentDifficulty;
            }
            else //if changed, change
            {
                updatedDifficulty = newDifficulty;
            }
            //Apply changes for audioVolume (same as above, but with null there is this shortcut)
            var updatedAudio = newAudioVolumes ?? currentAudioVolumes;

            // Save back all data
            WriteJSON(updatedDifficulty, updatedAudio, totalWins, totalLosses);
        }

        //update changed statiwins OR losses count
        public void UpdateJStatistics(int newTotalWins = 0, int newTotalLosses = 0)
        {
            //if value=0 don't change, if value=1 add 1

            // Read existing JSON
            string json = File.ReadAllText(fileName);
            var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // Extract current Settings
            var settingsElement = root.GetProperty("Settings");
            int difficulty = settingsElement.GetProperty("Difficulty").GetInt32();

            var audioElement = settingsElement.GetProperty("Audio");
            var audioVolumes = new Dictionary<SoundCategory, float>();
            foreach (var prop in audioElement.EnumerateObject())
            {
                if (Enum.TryParse(prop.Name, out SoundCategory category))
                {
                    audioVolumes[category] = prop.Value.GetSingle();
                }
            }

            // Extract current Statistics
            var statisticsElement = root.GetProperty("Statistics");
            int currentWins = statisticsElement.GetProperty("TotalWins").GetInt32();
            int currentLosses = statisticsElement.GetProperty("TotalLosses").GetInt32();

            // Apply changes for totalwins and totalloses
            int updatedWins = (int)currentWins + newTotalWins;
            int updatedLosses = (int)currentLosses + newTotalLosses;

            // Save back all data
            WriteJSON(difficulty, audioVolumes, updatedWins, updatedLosses);
        }
    }
}
