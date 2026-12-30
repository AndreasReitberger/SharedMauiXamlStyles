using System.Windows.Input;

namespace AndreasReitberger.Shared.Controls
{
    public class TapAnimationGrid : Grid
    {
        #region Fields

        /// <summary>
        /// Gets or sets the CommandProperty, and it is a bindable property.
        /// </summary>
        public static readonly BindableProperty CommandProperty =
           BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(TapAnimationGrid), null);

        /// <summary>
        /// Gets or sets the CommandParameterProperty, and it is a bindable property.
        /// </summary>
        public static readonly BindableProperty CommandParameterProperty =
            BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(TapAnimationGrid), null);

        /// <summary>
        /// Gets or sets the TappedProperty, and it is a bindable property.
        /// </summary>
        public static readonly BindableProperty TappedProperty =
            BindableProperty.Create(nameof(Tapped), typeof(bool), typeof(TapAnimationGrid), false, BindingMode.TwoWay,
                null, propertyChanged: OnTapped);

        public static readonly BindableProperty IsAnimatedProperty =
            BindableProperty.Create(nameof(IsAnimated), typeof(bool), typeof(TapAnimationGrid), false, BindingMode.TwoWay);

        ICommand? tappedCommand;

        /// <summary>
        /// The running highlight, <c>null</c> if the grid isn't highlighted.
        /// </summary>
        Trigger? highlight;

        #endregion

        #region constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="TapAnimationGrid" /> class.
        /// </summary>
        public TapAnimationGrid() => Initialize();

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the command value.
        /// </summary>
        public ICommand Command
        {
            get => (ICommand)GetValue(CommandProperty);
            set => SetValue(CommandProperty, value);
        }

        /// <summary>
        /// Gets or sets the command parameter value.
        /// </summary>
        public object CommandParameter
        {
            get => GetValue(CommandParameterProperty);
            set => SetValue(CommandParameterProperty, value);
        }

        /// <summary>
        /// Gets or sets the tapped value.
        /// </summary>
        public bool Tapped
        {
            get => (bool)GetValue(TappedProperty);
            set => SetValue(TappedProperty, value);
        }


        public bool IsAnimated
        {
            get => (bool)GetValue(IsAnimatedProperty);
            set => SetValue(IsAnimatedProperty, value);
        }

        /// <summary>
        /// Gets or sets the tapped command.
        /// </summary>
        public ICommand TappedCommand => tappedCommand ??= new Command(() =>
        {
            if (Tapped)
            {
                Tapped = false;
            }
            else
            {
                Tapped = true;
            }
            if (Command?.CanExecute(CommandParameter) == true)
            {
                Command.Execute(CommandParameter);
            }
        });

        #endregion

        #region Methods

        /// <summary>
        /// Invoked when control is initialized.
        /// </summary>
        void Initialize()
        {
            GestureRecognizers.Add(new TapGestureRecognizer
            {
                Command = TappedCommand
            });
        }
        /// <summary>
        /// Invoked when tap on the item.
        /// </summary>
        static async void OnTapped(BindableObject bindable, object oldValue, object newValue)
        {
            TapAnimationGrid grid = (TapAnimationGrid)bindable;
            if (grid.IsAnimated && grid.highlight is null && Application.Current is not null)
            {
                Application.Current.Resources.TryGetValue($"{(Application.Current.RequestedTheme == AppTheme.Light ? "Gray100" : "Gray900")}", out var retVal);
                if (retVal is Color color)
                {
                    // A trigger keeps the original background, even if it comes from a style or a binding.
                    grid.highlight = new Trigger(typeof(TapAnimationGrid))
                    {
                        Property = IsAnimatedProperty,
                        Value = true,
                        Setters = { new Setter { Property = BackgroundProperty, Value = new SolidColorBrush(color) } }
                    };
                    grid.Triggers.Add(grid.highlight);
                    // To make the selected item color changes for 100 milliseconds.
                    await Task.Delay(100);
                    grid.Triggers.Remove(grid.highlight);
                    grid.highlight = null;
                }
            }
        }
        #endregion
    }
}
