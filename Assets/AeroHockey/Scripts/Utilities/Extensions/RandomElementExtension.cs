using System;
using System.Collections.Generic;
using System.Linq;

namespace AeroHockey.Extensions
{
    public static class RandomElementExtension
    {
        private static readonly Random _random = new();

        /// <summary>
        /// Получить случайный элемент из коллекции.
        /// </summary>
        /// <typeparam name="T">Тип элементов коллекции.</typeparam>
        /// <param name="collection">Коллекция, из которой нужно получить случайный элемент.</param>
        /// <returns>Случайный элемент из коллекции.</returns>
        /// <exception cref="InvalidOperationException">Выбрасывается, если коллекция пуста.</exception>
        public static T GetRandomElement<T>(this IEnumerable<T> collection)
        {
            // Преобразуем коллекцию в массив
            var array = collection.ToArray();

            if (array.Length == 0)
            {
                throw new InvalidOperationException("Невозможно получить элемент из пустой коллекции.");
            }
            else if (array.Length == 1)
            {
                return array[0];
            }

            // Возвращаем случайный элемент
            return array[_random.Next(array.Length)];
        }
    }
}
