using UnityEngine;

namespace AeroHockey.UI
{
    public interface IEndMatchHandler
    {
        public void EndMatch(Winner winner);
    }

    public enum Winner
    {
        UpPlayer,
        DownPlayer
    }
}
