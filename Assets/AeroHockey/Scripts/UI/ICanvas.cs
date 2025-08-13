using System.Collections.Generic;

namespace AeroHockey.UI
{
    public interface ICanvas
    {
        public IReadOnlyList<UIWindow> UIWindows { get; }
    }
}
