using UnityEngine;

namespace AeroHockey.Resource
{
    public class ResourceLoader
    {
        /// <summary>
        /// Загружает ассет из папки Resources по указанному пути.
        /// </summary>
        /// <typeparam name="T">Тип ассета, который необходимо загрузить.</typeparam>
        /// <param name="path">Путь к ассету относительно папки Resources.</param>
        /// <returns>Загруженный ассет типа T, либо null, если ассет не найден.</returns>
        public T LoadAsset<T>(string path) where T : Object
        {
            // Используем Resources.Load для загрузки ассета.
            T asset = Resources.Load<T>(path);

            if (asset == null)
            {
                Debug.LogError($"[ResourceLoader] Не удалось загрузить ассет по пути: {path}");
            }

            return asset;
        }
    }
}
