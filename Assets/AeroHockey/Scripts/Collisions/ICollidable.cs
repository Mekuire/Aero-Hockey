namespace AeroHockey.Collisions
{
    /// <summary>
    /// Інтерфейс для зіткнення з об'єктом
    /// </summary>
    public interface ICollidable
    {
        /// <summary>
        /// Метод взаємодії з зіткнувшимся об'єктом
        /// </summary>
        /// <param name="collideData"></param>
        public void Collide(CollideInfo collideData);
    }
}
