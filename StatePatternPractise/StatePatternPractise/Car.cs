namespace StatePatternPractise
{
    internal partial class Program
    {
        //Context
        public class Car
        {
            private ICarGearState _currentState;

            public Car()
            {
                _currentState = new ParkState();
            }

            public void SetState(ICarGearState state)
            {
                _currentState = state;
            }

            public void Drive()
            {
                _currentState.Drive(this);
            }

            public void Neutral()
            {
                _currentState.Neutral(this);
            }

            public void Reverse()
            {
                _currentState.Reverse(this);
            }

            public void Park()
            {
                _currentState.Park(this);
            }
        }
    }
}
