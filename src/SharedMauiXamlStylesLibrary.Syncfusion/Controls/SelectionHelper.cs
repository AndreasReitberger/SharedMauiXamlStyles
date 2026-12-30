using System.Collections;

namespace AndreasReitberger.Shared.Syncfusion.Controls
{
    internal static class SelectionHelper
    {
        /// <summary>
        /// Changes the selection of a control, so that it holds exactly the given items.
        /// </summary>
        /// <param name="selectedItems">The selected items of the control</param>
        /// <param name="items">The items to select, <c>null</c> clears the selection</param>
        public static void Select(IList? selectedItems, IList? items)
        {
            if (selectedItems is null) return;
            if (items is null || items.Count == 0)
            {
                if (selectedItems.Count > 0)
                    selectedItems.Clear();
                return;
            }
            foreach (object item in selectedItems.Cast<object>().ToList())
                if (!items.Contains(item))
                    selectedItems.Remove(item);
            foreach (object item in items)
                if (!selectedItems.Contains(item))
                    selectedItems.Add(item);
        }
    }
}
