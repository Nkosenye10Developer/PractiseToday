using System;

namespace StatePatternPractise
{
    internal partial class Program
    {
        //Concrete States
        public class ReverseState : ICarGearState
        {
            public void Drive(Car car)
            {
                Console.WriteLine("Car is now in Drive mode.");
                car.SetState(new DriveState());
            }

            public void Neutral(Car car)
            {
                Console.WriteLine("Car is now in Neutral mode.");
                car.SetState(new NeutralState());
            }

            public void Park(Car car)
            {
                Console.WriteLine("Car is already in Park mode.");
                car.SetState(new ParkState());
            }

            public void Reverse(Car car)
            {
                Console.WriteLine("Car is now in Reverse mode.");
                car.SetState(new ReverseState());
            }
        }
    }
}
