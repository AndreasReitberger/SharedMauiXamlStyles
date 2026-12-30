using Syncfusion.Maui.Inputs;
using System.Collections;
using System.Runtime.CompilerServices;
using SelectionChangedEventArgs = Syncfusion.Maui.Inputs.SelectionChangedEventArgs;

namespace AndreasReitberger.Shared.Syncfusion.Controls
{
    public class MultiSelectAutoComplete : SfAutocomplete
    {
        #region Fields
        /// <summary>
        /// Set while <see cref="SelectedItemsList"/> and the selection of the control are synchronized.
        /// </summary>
        bool isUpdatingSelection;
        #endregion

        #region Bindings
        public static readonly BindableProperty SelectedItemsListProperty =
            BindableProperty.Create(nameof(SelectedItemsList),
                typeof(IList),
                typeof(MultiSelectAutoComplete),
                null,
                BindingMode.TwoWay,
                null,
                OnSelectedItemsListChanged,
                defaultValueCreator: _ => new ArrayList());
        #endregion

        #region Properties
        /// <summary>
        /// Gets or sets the selected items. An empty list or <c>null</c> clears the selection.
        /// </summary>
        public IList SelectedItemsList
        {
            get => (IList)GetValue(SelectedItemsListProperty);
            set => SetValue(SelectedItemsListProperty, value);
        }
        #endregion

        #region Constructor
        public MultiSelectAutoComplete()
        {
            SelectionChanged += OnControlSelectionChanged;
        }
        #endregion

        #region Methods
        void OnControlSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (isUpdatingSelection) return;
            ArrayList list = [];
            if (SelectionMode == AutocompleteSelectionMode.Multiple)
            {
                if (SelectedItems is not null)
                    list.AddRange(SelectedItems);
            }
            else if (SelectedItem is not null)
            {
                list.Add(SelectedItem);
            }
            isUpdatingSelection = true;
            try
            {
                SelectedItemsList = list;
            }
            finally
            {
                isUpdatingSelection = false;
            }
        }

        static void OnSelectedItemsListChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is MultiSelectAutoComplete control)
                control.UpdateSelection(newValue as IList);
        }

        protected override void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            base.OnPropertyChanged(propertyName);
            // The list may be set before the mode, for example by the attribute order in XAML
            if (propertyName == nameof(SelectionMode) && SelectedItemsList is { Count: > 0 } items)
                UpdateSelection(items);
        }

        void UpdateSelection(IList? items)
        {
            if (isUpdatingSelection) return;
            isUpdatingSelection = true;
            try
            {
                if (SelectionMode == AutocompleteSelectionMode.Multiple)
                    SelectionHelper.Select(SelectedItems, items);
                else
                    SelectedItem = items is { Count: > 0 } ? items[0] : null;
            }
            finally
            {
                isUpdatingSelection = false;
            }
        }
        #endregion
    }
}
