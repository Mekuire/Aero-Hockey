using AeroHockey.Puck;
using System;
using UnityEngine;

namespace AeroHockey.Goal
{
    [RequireComponent(typeof(Collider2D))]
    public class GoalTrigger : MonoBehaviour, IGoalTrigger
    {
        public event Action OnGoalScored;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.TryGetComponent(out IPuckInfoProvider puck)) // Проверяем, что в триггер вошла шайба
            {
                OnGoalScored?.Invoke(); // Генерируем событие
            }
        }
    }
}
