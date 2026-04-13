namespace MicrowaveOven.Tests
{
    public class MicrowaveTimerMock : Core.ITimer
    {
        public event EventHandler Tick;

        public bool IsRunning { get; private set; }

        public void Start() => IsRunning = true;
        public void Stop() => IsRunning = false;

        public void TriggerTick()
        {
            if (IsRunning)
                Tick?.Invoke(this, EventArgs.Empty);
        }
    }
}