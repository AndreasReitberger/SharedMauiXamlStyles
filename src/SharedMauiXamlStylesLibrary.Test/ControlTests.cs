using AndreasReitberger.Shared.Controls;
using AndreasReitberger.Shared.Syncfusion.Controls;
using AndreasReitberger.Shared.Syncfusion.Converters;
using AndreasReitberger.Shared.Test.Helpers;
using Syncfusion.Maui.Core;
using Syncfusion.Maui.Inputs;
using System.Collections;
using System.Globalization;

namespace AndreasReitberger.Shared.Test;

public class ControlTests
{
    static readonly string[] items = ["a", "b", "c"];

    [SetUp]
    public void Setup() => TestThemes.UseAll();

    #region EnhancedListView
    static EnhancedListView CreateListView()
    {
        EnhancedListView listView = new()
        {
            ItemsSource = items,
            SelectionMode = global::Syncfusion.Maui.ListView.SelectionMode.Multiple,
        };
        // Set by the platform otherwise
        listView.DataSource!.Source = items;
        return listView;
    }

    [Test]
    public void ListViewAppliesAndClearsTheFilter()
    {
        EnhancedListView listView = CreateListView();
        listView.Filter = new Predicate<object>(item => (string)item == "a");
        Assert.That(listView.DataSource!.DisplayItems, Has.Count.EqualTo(1));
        Assert.That(listView.IsFiltered, Is.True);

        listView.Filter = null;
        Assert.That(listView.DataSource.DisplayItems, Has.Count.EqualTo(3));
        Assert.That(listView.IsFiltered, Is.False);
    }

    [Test]
    public void ListViewIgnoresAnUnknownFilter()
    {
        EnhancedListView listView = CreateListView();
        Assert.That(() => listView.Filter = "x", Throws.Nothing);
        Assert.That(listView.DataSource!.DisplayItems, Has.Count.EqualTo(3));
    }

    [Test]
    public void ListViewSelectsTheItemsOfTheViewModel()
    {
        EnhancedListView listView = CreateListView();
        listView.SelectedItemsList = new ArrayList { "a", "b" };
        Assert.That(listView.SelectedItems, Is.EquivalentTo(new[] { "a", "b" }));
        listView.SelectedItemsList = new ArrayList { "c" };
        Assert.That(listView.SelectedItems, Is.EquivalentTo(new[] { "c" }));
        listView.SelectedItemsList = null!;
        Assert.That(listView.SelectedItems, Is.Empty);
    }
    #endregion

    #region Multi select
    [Test]
    public void ComboBoxSynchronizesTheSelection()
    {
        MultiSelectComboBox comboBox = new() { SelectionMode = ComboBoxSelectionMode.Multiple, ItemsSource = items };
        CheckMultipleSelection(() => comboBox.SelectedItemsList, list => comboBox.SelectedItemsList = list, () => comboBox.SelectedItems!);
    }

    [Test]
    public void AutoCompleteSynchronizesTheSelection()
    {
        MultiSelectAutoComplete autoComplete = new() { SelectionMode = AutocompleteSelectionMode.Multiple, ItemsSource = items };
        CheckMultipleSelection(() => autoComplete.SelectedItemsList, list => autoComplete.SelectedItemsList = list, () => autoComplete.SelectedItems!);
    }

    static void CheckMultipleSelection(Func<IList> get, Action<IList> set, Func<IList> selected)
    {
        set(new ArrayList { "a", "b" });
        Assert.That(selected(), Is.EquivalentTo(new[] { "a", "b" }));

        selected().Remove("a");
        Assert.That(get(), Is.EquivalentTo(new[] { "b" }));

        selected().Clear();
        Assert.That(get(), Is.Empty);

        set(new ArrayList { "c" });
        set(null!);
        Assert.That(selected(), Is.Empty);
    }

    [Test]
    public void ComboBoxSelectsOneItemInSingleMode()
    {
        MultiSelectComboBox comboBox = new() { ItemsSource = items, SelectedItem = "b" };
        Assert.That(comboBox.SelectedItemsList, Is.EquivalentTo(new[] { "b" }));
        comboBox.SelectedItemsList = new ArrayList { "c" };
        Assert.That(comboBox.SelectedItem, Is.EqualTo("c"));
    }

    [Test]
    public void EachControlHasItsOwnSelection()
    {
        Assert.That(new MultiSelectComboBox().SelectedItemsList, Is.Not.SameAs(new MultiSelectComboBox().SelectedItemsList));
        Assert.That(new MultiSelectAutoComplete().SelectedItemsList, Is.Not.SameAs(new MultiSelectAutoComplete().SelectedItemsList));
        Assert.That(new EnhancedListView().SelectedItemsList, Is.Not.SameAs(new EnhancedListView().SelectedItemsList));
    }
    #endregion

    #region TapAnimationGrid
    [Test]
    public async Task TapAnimationGridRestoresItsBackground()
    {
        SolidColorBrush background = new(Microsoft.Maui.Graphics.Colors.Blue);
        TapAnimationGrid grid = new() { IsAnimated = true, Background = background };
        grid.TappedCommand.Execute(null);
        Assert.That(grid.Background, Is.Not.EqualTo(background));

        for (int i = 0; i < 50 && !background.Equals(grid.Background); i++)
            await Task.Delay(100);
        Assert.That(grid.Background, Is.EqualTo(background));
    }

    [TestCase(true, 1)]
    [TestCase(false, 0)]
    public void TapAnimationGridChecksCanExecute(bool canExecute, int expected)
    {
        int count = 0;
        TapAnimationGrid grid = new() { Command = new Command(() => count++, () => canExecute) };
        grid.TappedCommand.Execute(null);
        Assert.That(count, Is.EqualTo(expected));
    }
    #endregion

    [TestCase(true, BadgeIcon.Available)]
    [TestCase(1, BadgeIcon.Available)]
    [TestCase(false, BadgeIcon.Prohibit1)]
    [TestCase(0, BadgeIcon.Prohibit1)]
    [TestCase(null, BadgeIcon.Prohibit1)]
    public void BadgeIconShowsTheState(object? value, BadgeIcon expected) =>
        Assert.That(new BooleanToBadgeIconConverter().Convert(value, typeof(BadgeIcon), null, CultureInfo.InvariantCulture), Is.EqualTo(expected));
}
