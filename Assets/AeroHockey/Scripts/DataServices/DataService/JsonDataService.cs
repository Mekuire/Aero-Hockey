using Newtonsoft.Json;
using System;
using System.IO;
using UnityEngine;

namespace AeroHockey.Data
{
    public class JsonDataService : IDataService
    {
        public T Load<T>(string relativePath)
        {
            string dataPath = Application.persistentDataPath + relativePath;

            if (!File.Exists(dataPath))
            {
                Debug.Log($"[{nameof(JsonDataService)}] Cannot load file at {dataPath}. File does not exist.");
                throw new FileNotFoundException($"{dataPath} does not exist");
            }

            try
            {
                T loadedData = JsonConvert.DeserializeObject<T>(File.ReadAllText(dataPath));

                return loadedData;
            }
            catch (Exception e)
            {
                Debug.LogError($"[{nameof(JsonDataService)}] Failed to load data due to: {e.Message} {e.StackTrace}");
                throw e;
            }
        }

        public bool Save<T>(T data, string relativePath)
        {
            string dataPath = Application.persistentDataPath + relativePath;

            try
            {
                if (File.Exists(dataPath))
                {
                    Debug.Log($"[{nameof(JsonDataService)}] File Exists. Deleting old and writing a new one.");

                    File.Delete(dataPath);
                }
                else
                {
                    Debug.Log($"[{nameof(JsonDataService)}] Writing file for the first time.");
                }

                using FileStream stream = File.Create(dataPath);
                stream.Close();

                string serializedJsonObject = JsonConvert.SerializeObject(data);

                File.WriteAllText(dataPath, serializedJsonObject);

                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[{nameof(JsonDataService)}] Unable to save data due to: {e}");

                return false;
            }
        }
    }
}
