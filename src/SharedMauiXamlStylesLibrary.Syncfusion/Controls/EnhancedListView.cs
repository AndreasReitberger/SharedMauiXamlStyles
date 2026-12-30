using AndreasReitberger.Shared.Syncfusion.Events;
using Syncfusion.Maui.DataSource;
using Syncfusion.Maui.ListView;
using System.Collections;
using System.Windows.Input;

namespace AndreasReitberger.Shared.Syncfusion.Controls
{
    public partial class EnhancedListView : SfListView
    {
        #region Fields

        /// <summary>
        /// Gets or sets the text value used to search.
        /// </summary>
        //SortDescriptor? defaultSortDescriptor;

        /// <summary>
        /// Set while <see cref="SelectedItemsList"/> and the selection of the list view are synchronized.
        /// </summary>
        bool isUpdatingSelection;
        #endregion

        #region Bindings

        public static readonly BindableProperty SelectedItemsListProperty =
            BindableProperty.Create(nameof(SelectedItemsList), typeof(IList), typeof(EnhancedListView), null, BindingMode.TwoWay, null, OnSelectionChanged, defaultValueCreator: _ => new ArrayList());

        /// <summary>
        /// Gets or sets the text value used to search.
        /// </summary>
        public static readonly BindableProperty SearchTextProperty =
            BindableProperty.Create(nameof(SearchText), typeof(string), typeof(EnhancedListView), string.Empty, BindingMode.TwoWay, null, OnSearchTextChanged);

        public static readonly BindableProperty FilterProperty =
            BindableProperty.Create(nameof(Filter), typeof(object), typeof(EnhancedListView), null, BindingMode.TwoWay, null, OnFilterChanged);

        /// <summary>
        /// Same as <see cref="FilterProperty"/>, kept for compatibility.
        /// </summary>
        public static readonly BindableProperty FilterObjectProperty = FilterProperty;

        public static readonly BindableProperty IsFilteredProperty =
            BindableProperty.Create(nameof(IsFiltered), typeof(bool), typeof(EnhancedListView), false, BindingMode.OneWay, null);

        /// <summary>
        /// Same as <see cref="IsFilteredProperty"/>, kept for compatibility.
        /// </summary>
        public static readonly BindableProperty IsFilterProperty = IsFilteredProperty;

        public static readonly BindableProperty DefaultSortDescriptorProperty =
            BindableProperty.Create(nameof(DefaultSortDescriptor), typeof(SortDescriptor), typeof(EnhancedListView), null, BindingMode.TwoWay, null, OnDefaultSortDescriptorChanged);

        public static readonly BindableProperty CurrentPageProperty =
           BindableProperty.Create(nameof(CurrentPage), typeof(int), typeof(EnhancedListView), 0);

        public static readonly BindableProperty FilterCommandProperty =
            BindableProperty.Create(nameof(FilterCommand), typeof(ICommand), typeof(EnhancedListView), null);

        public static readonly BindableProperty FilterCommandParameterProperty =
            BindableProperty.Create(nameof(FilterCommandParameter), typeof(object), typeof(EnhancedListView), null);

        public static readonly BindableProperty OnFilterChangedCommandProperty =
            BindableProperty.Create(nameof(OnFilterChangedCommand), typeof(ICommand), typeof(EnhancedListView), null);

        public static readonly BindableProperty OnFilterChangedCommandParameterProperty =
            BindableProperty.Create(nameof(OnFilterChangedCommandParameter), typeof(object), typeof(EnhancedListView), null);

        public static readonly BindableProperty SortCommandProperty =
            BindableProperty.Create(nameof(SortCommand), typeof(ICommand), typeof(EnhancedListView), null);

        public static readonly BindableProperty SortCommandParameterProperty =
            BindableProperty.Create(nameof(SortCommandParameter), typeof(object), typeof(EnhancedListView), null);

        public static readonly BindableProperty ClearFilterCommandProperty =
            BindableProperty.Create(nameof(ClearFilterCommand), typeof(ICommand), typeof(EnhancedListView), null);

        public static readonly BindableProperty ClearFilterCommandParameterProperty =
            BindableProperty.Create(nameof(ClearFilterCommandParameter), typeof(object), typeof(EnhancedListView), null);

        public static readonly BindableProperty ValueBackCommandProperty =
            BindableProperty.Create(nameof(ValueBackCommand), typeof(ICommand), typeof(EnhancedListView), null);

        public static readonly BindableProperty ValueNextCommandProperty =
            BindableProperty.Create(nameof(ValueNextCommand), typeof(ICommand), typeof(EnhancedListView), null);

        #endregion

        #region Property

        public IList SelectedItemsList
        {
            get => (IList)GetValue(SelectedItemsListProperty);
            set => SetValue(SelectedItemsListProperty, value);
        }
        /// <summary>
        /// Gets or sets the text value used to search.
        /// </summary>
        public string SearchText
        {
            get { return (string)GetValue(SearchTextProperty); }
            set { SetValue(SearchTextProperty, value); }
        }
        /// <summary>
        /// Gets or sets the filter. A <see cref="Predicate{T}"/> or <see cref="Func{T, TResult}"/> is applied to the items,
        /// for other objects override <see cref="ApplyFilter(object?)"/>.
        /// </summary>
        public object? Filter
        {
            get { return GetValue(FilterProperty); }
            set { SetValue(FilterProperty, value); }
        }
        public bool IsFiltered
        {
            get { return (bool)GetValue(IsFilteredProperty); }
            set { SetValue(IsFilteredProperty, value); }
        }
        public SortDescriptor? DefaultSortDescriptor
        {
            get { return (SortDescriptor)GetValue(DefaultSortDescriptorProperty); }
            set { SetValue(DefaultSortDescriptorProperty, value); }
        }
        public int CurrentPage
        {
            get { return (int)GetValue(CurrentPageProperty); }
            set { SetValue(CurrentPageProperty, value); }
        }
        public ICommand? FilterCommand
        {
            get { return (ICommand)GetValue(FilterCommandProperty); }
            set { SetValue(FilterCommandProperty, value); }
        }
        public object? FilterCommandParameter
        {
            get { return GetValue(FilterCommandParameterProperty); }
            set { SetValue(FilterCommandParameterProperty, value); }
        }
        public ICommand? OnFilterChangedCommand
        {
            get { return (ICommand)GetValue(OnFilterChangedCommandProperty); }
            set { SetValue(OnFilterChangedCommandProperty, value); }
        }
        public object? OnFilterChangedCommandParameter
        {
            get { return GetValue(OnFilterChangedCommandParameterProperty); }
            set { SetValue(OnFilterChangedCommandParameterProperty, value); }
        }
        public ICommand? SortCommand
        {
            get { return (ICommand)GetValue(SortCommandProperty); }
            set { SetValue(SortCommandProperty, value); }
        }
        public object? SortCommandParameter
        {
            get { return GetValue(SortCommandParameterProperty); }
            set { SetValue(SortCommandParameterProperty, value); }
        }
        public ICommand? ClearFilterCommand
        {
            get { return (ICommand)GetValue(ClearFilterCommandProperty); }
            set { SetValue(ClearFilterCommandProperty, value); }
        }
        public object? ClearFilterCommandParameter
        {
            get { return GetValue(ClearFilterCommandParameterProperty); }
            set { SetValue(ClearFilterCommandParameterProperty, value); }
        }
        public ICommand? ValueNextCommand
        {
            get { return (ICommand)GetValue(ValueNextCommandProperty); }
            set { SetValue(ValueNextCommandProperty, value); }
        }
        public ICommand? ValueBackCommand
        {
            get { return (ICommand)GetValue(ValueBackCommandProperty); }
            set { SetValue(ValueBackCommandProperty, value); }
        }
        #endregion

        #region Method
        void ItemSelect_SelectionChanged(object? sender, ItemSelectionChangedEventArgs e)
        {
            if (isUpdatingSelection) return;
            ArrayList list = SelectedItemsList is IList current ? new(current) : [];
            // Add new items
            if (e?.AddedItems is not null)
                foreach (var item in e.AddedItems)
                    if (!list.Contains(item))
                        list.Add(item);

            // Remove items
            if (e?.RemovedItems is not null)
                foreach (var item in e.RemovedItems)
                    if (list.Contains(item))
                        list.Remove(item);
            // Update list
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

        static void OnSelectionChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is EnhancedListView listView)
                listView.UpdateSelectedItems(newValue as IList);
        }

        /// <summary>
        /// Selects exactly the items of the given list.
        /// </summary>
        /// <param name="items">The items to select, <c>null</c> clears the selection</param>
        void UpdateSelectedItems(IList? items)
        {
            if (isUpdatingSelection || SelectedItems is null) return;
            isUpdatingSelection = true;
            try
            {
                if (items is null || items.Count == 0)
                {
                    if (SelectedItems.Count > 0)
                        SelectedItems.Clear();
                    return;
                }
                foreach (object item in SelectedItems.ToList())
                    if (!items.Contains(item))
                        SelectedItems.Remove(item);
                foreach (object item in items)
                    if (!SelectedItems.Contains(item))
                        SelectedItems.Add(item);
            }
            finally
            {
                isUpdatingSelection = false;
            }
        }

        /// <summary>
        /// Invoked when the search text is changed.
        /// </summary>
        /// <param name="bindable">The SfListView</param>
        /// <param name="oldValue">The old value</param>
        /// <param name="newValue">The new value</param>
        /**/
        static void OnFilterChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is not EnhancedListView listView) return;
            try
            {
                listView.ApplyFilter(newValue);
                listView.OnFilterChanged(new EnhancedListViewFilterChangedEventArgs());
                if (listView.OnFilterChangedCommand?.CanExecute(listView.OnFilterChangedCommandParameter) is true)
                    listView.OnFilterChangedCommand?.Execute(listView.OnFilterChangedCommandParameter);
            }
            catch (Exception exc)
            {
                Console.WriteLine($"Exception: {exc?.Message}");
            }
        }

        /// <summary>
        /// Applies the filter to the data source.
        /// </summary>
        /// <param name="filter">The new filter, <c>null</c> shows all items</param>
        protected virtual void ApplyFilter(object? filter)
        {
            if (DataSource is null) return;
            Predicate<object>? predicate = filter switch
            {
                null => _ => true,
                Predicate<object> p => p,
                Func<object, bool> f => new Predicate<object>(f),
                _ => null,
            };
            // Unknown filter objects are handled by derived controls
            if (predicate is null) return;
            IsFiltered = filter is not null;
            DataSource.Filter = predicate;
            DataSource.RefreshFilter();
        }

        static void OnSearchTextChanged(BindableObject bindable, object oldValue, object newValue)
        {
            //var listView = bindable as EnhancedListView;
            return;
        }

        static void OnDefaultSortDescriptorChanged(BindableObject bindable, object oldValue, object newValue)
        {
            try
            {
                if (bindable is not EnhancedListView listView) return;
                if (newValue != null && listView.DataSource != null)
                {
                    listView.DefaultSortDescriptor = (SortDescriptor)newValue;
                    listView.DataSource.SortDescriptors.Clear();
                    if (listView.DefaultSortDescriptor != null)
                        listView.DataSource.SortDescriptors.Add(listView.DefaultSortDescriptor);

                    listView.DataSource.Refresh();
                    //listView.DataSource.RefreshFilter();
                    // Refresh causes exception if LayoutBase is GridLayout
                    if (listView?.ItemsLayout?.GetType() == typeof(LinearLayout))
                        listView.RefreshView();
                }
            }
            catch (Exception exc)
            {
                Console.WriteLine($"Exception: {exc?.Message}");
            }
        }

        #endregion

        #region Constructor
        public EnhancedListView()
        {
            //Filter = null;
            DefaultSortDescriptor = null;

            SelectionChanged -= ItemSelect_SelectionChanged;
            SelectionChanged += ItemSelect_SelectionChanged;

            PropertyChanged -= SearchableListView_PropertyChanged;
            PropertyChanged += SearchableListView_PropertyChanged;
            //SelectionChanged += ItemSelect_SelectionChanged;
        }

        void SearchableListView_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            EnhancedListView? listView = (EnhancedListView?)sender;
            if (e == null) return;
            string? propertyName = e.PropertyName;
            if (!string.IsNullOrEmpty(propertyName))
            {
                if (listView != null)
                {
                    switch (propertyName)
                    {
                        case nameof(ItemsSource):
                            // clear selection on source change
                            listView.SelectedItemsList = new ArrayList();
                            if (listView.DataSource != null && DefaultSortDescriptor != null)
                            {
                                listView.DataSource.SortDescriptors.Clear();
                                listView.DataSource.SortDescriptors.Add(DefaultSortDescriptor);
                                listView.DataSource.Refresh();

                            }
                            break;
                        case nameof(DataSource):
                            if (listView.DataSource != null && DefaultSortDescriptor != null)
                            {
                                listView.DataSource.SortDescriptors.Clear();
                                listView.DataSource.SortDescriptors.Add(DefaultSortDescriptor);
                                listView.DataSource.Refresh();
                            }
                            if (listView.Filter is not null)
                                listView.ApplyFilter(listView.Filter);
                            break;
                        default:
                            break;
                    }
                }
            }
        }
        #endregion

        #region Event Handlers
        public event EventHandler<EnhancedListViewFilterChangedEventArgs>? FilterChanged;
        protected virtual void OnFilterChanged(EnhancedListViewFilterChangedEventArgs e)
        {
            FilterChanged?.Invoke(this, e);
        }
        #endregion
    }
}
