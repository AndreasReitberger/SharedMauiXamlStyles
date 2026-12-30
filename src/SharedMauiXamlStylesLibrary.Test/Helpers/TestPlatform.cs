using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Dispatching;

namespace AndreasReitberger.Shared.Test.Helpers;

/// <summary>
/// The services that MAUI needs to create controls without a platform. Everything runs on the calling thread.
/// </summary>
static class TestPlatform
{
    public static void Initialize()
    {
        DispatcherProvider.SetCurrent(new TestDispatcherProvider());
#pragma warning disable CS0612, CS0618 // The font sizes of the library use the named sizes
        DependencyService.Register<IFontNamedSizeService, TestFontNamedSizeService>();
#pragma warning restore CS0612, CS0618
    }

    sealed class TestDispatcherProvider : IDispatcherProvider
    {
        readonly TestDispatcher dispatcher = new();
        public IDispatcher? GetForCurrentThread() => dispatcher;
    }

    sealed class TestDispatcher : IDispatcher
    {
        public bool IsDispatchRequired => false;
        public bool Dispatch(Action action)
        {
            action();
            return true;
        }
        public bool DispatchDelayed(TimeSpan delay, Action action) => Dispatch(action);
        public IDispatcherTimer CreateTimer() => new TestTimer();
    }

    sealed class TestTimer : IDispatcherTimer
    {
        public TimeSpan Interval { get; set; }
        public bool IsRepeating { get; set; }
        public bool IsRunning { get; private set; }
        public event EventHandler? Tick { add { } remove { } }
        public void Start() => IsRunning = true;
        public void Stop() => IsRunning = false;
    }

#pragma warning disable CS0612, CS0618
    sealed class TestFontNamedSizeService : IFontNamedSizeService
    {
        public double GetNamedSize(NamedSize size, Type targetElementType, bool useOldSizes) => 14;
    }
#pragma warning restore CS0612, CS0618
}
