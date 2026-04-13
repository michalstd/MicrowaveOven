using Xunit;
using MicrowaveOven.Core;

namespace MicrowaveOven.Tests
{
    public class MicrowaveControllerTests
    {
        [Fact]
        public void Start_DoorOpen_ShouldNotStart()
        {
            var hw = new MicrowaveHWMock();
            var timer = new MicrowaveTimerMock();
            var controller = new MicrowaveController(hw, timer);

            hw.OpenDoor();
            hw.PressStart();

            Assert.False(hw.HeaterOn);
        }

        [Fact]
        public void Start_DoorClosed_ShouldStartHeating()
        {
            var hw = new MicrowaveHWMock();
            var timer = new MicrowaveTimerMock();
            var controller = new MicrowaveController(hw, timer);

            hw.CloseDoor();
            hw.PressStart();

            Assert.True(hw.HeaterOn);
        }

        [Fact]
        public void OpeningDoor_ShouldStopHeating()
        {
            var hw = new MicrowaveHWMock();
            var timer = new MicrowaveTimerMock();
            var controller = new MicrowaveController(hw, timer);

            hw.CloseDoor();
            hw.PressStart();

            hw.OpenDoor();

            Assert.False(hw.HeaterOn);
        }

        [Fact]
        public void MultipleStart_ShouldKeepHeatingOn()
        {
            var hw = new MicrowaveHWMock();
            var timer = new MicrowaveTimerMock();
            var controller = new MicrowaveController(hw, timer);

            hw.CloseDoor();

            hw.PressStart();
            hw.PressStart();
            hw.PressStart();

            Assert.True(hw.HeaterOn);
        }

        [Fact]
        public void ClosingDoor_ShouldNotStartHeatingAutomatically()
        {
            var hw = new MicrowaveHWMock();
            var timer = new MicrowaveTimerMock();
            var controller = new MicrowaveController(hw, timer);

            hw.OpenDoor();
            hw.CloseDoor();

            Assert.False(hw.HeaterOn);
        }

        [Fact]
        public void OpeningDoor_WhenNotHeating_ShouldKeepHeaterOff()
        {
            var hw = new MicrowaveHWMock();
            var timer = new MicrowaveTimerMock();
            var controller = new MicrowaveController(hw, timer);

            hw.OpenDoor();

            Assert.False(hw.HeaterOn);
        }

        [Fact]
        public void Start_AfterStopping_ShouldStartAgain()
        {
            var hw = new MicrowaveHWMock();
            var timer = new MicrowaveTimerMock();
            var controller = new MicrowaveController(hw, timer);

            hw.CloseDoor();
            hw.PressStart();

            hw.OpenDoor();
            hw.CloseDoor();

            hw.PressStart();

            Assert.True(hw.HeaterOn);
        }

        [Fact]
        public void Start_WhenAlreadyHeating_ShouldNotTurnOffHeater()
        {
            var hw = new MicrowaveHWMock();
            var timer = new MicrowaveTimerMock();
            var controller = new MicrowaveController(hw, timer);

            hw.CloseDoor();
            hw.PressStart();

            var wasHeating = hw.HeaterOn;

            hw.PressStart();

            Assert.True(wasHeating);
            Assert.True(hw.HeaterOn);
        }

        [Fact]
        public void RapidDoorOpenClose_ShouldNotBreakState()
        {
            var hw = new MicrowaveHWMock();
            var timer = new MicrowaveTimerMock();
            var controller = new MicrowaveController(hw, timer);

            hw.CloseDoor();
            hw.PressStart();

            hw.OpenDoor();
            hw.CloseDoor();
            hw.OpenDoor();

            Assert.False(hw.HeaterOn);
        }

        [Fact]
        public void Heating_ShouldStopAfter60Seconds()
        {
            var hw = new MicrowaveHWMock();
            var timer = new MicrowaveTimerMock();
            var controller = new MicrowaveController(hw, timer);

            hw.CloseDoor();
            hw.PressStart();

            for (int i = 0; i < 60; i++)
            {
                timer.TriggerTick();
            }

            Assert.False(hw.HeaterOn);
        }

        [Fact]
        public void MultipleStart_ShouldExtendHeatingTime()
        {
            var hw = new MicrowaveHWMock();
            var timer = new MicrowaveTimerMock();
            var controller = new MicrowaveController(hw, timer);

            hw.CloseDoor();
            hw.PressStart();
            hw.PressStart();

            for (int i = 0; i < 60; i++)
                timer.TriggerTick();

            Assert.True(hw.HeaterOn);

            for (int i = 0; i < 60; i++)
                timer.TriggerTick();

            Assert.False(hw.HeaterOn);
        }
    }
}