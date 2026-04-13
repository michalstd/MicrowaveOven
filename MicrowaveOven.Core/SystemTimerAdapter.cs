using Timer = System.Timers.Timer;

namespace MicrowaveOven.Core
{
    public class SystemTimerAdapter : ITimer
    {
        private readonly Timer _timer;

        public event EventHandler Tick;

        public SystemTimerAdapter(int intervalMs = 1000)
        {
            _timer = new Timer(intervalMs);
            _timer.Elapsed += (s, e) => Tick?.Invoke(this, EventArgs.Empty);
        }

        public void Start() => _timer.Start();
        public void Stop() => _timer.Stop();
    }
}