using AeroHockey.Bat;
using Newtonsoft.Json;
using System;
using System.Reflection;

namespace AeroHockey.Data
{
    [Serializable]
    public class PlayerData
    {
        public float musicVolume = 1f;
        public float sfxVolume = 1f;
        public bool vibroEnabled = true;
        public bool particlesEnabled = true;

        public GameType currentGameType;

        public int fieldSetupIndex = 0;
        public int firstBatVariationIndex = 0;
        public int secondBatVariationIndex = 1;
        public int puckVariationIndex = 2;

        public void Copy(PlayerData playerData)
        {
            // Reflection
            foreach (FieldInfo field in typeof(PlayerData).GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
            {
                field.SetValue(this, field.GetValue(playerData));
            }
        }

        public override bool Equals(object obj)
        {
            if (obj is PlayerData other)
            {
                string json1 = JsonConvert.SerializeObject(this);
                string json2 = JsonConvert.SerializeObject(other);

                return json1.Equals(json2, StringComparison.Ordinal);
            }

            return false;
        }

        public override int GetHashCode()
        {
            return JsonConvert.SerializeObject(this).GetHashCode();
        }
    }
}
