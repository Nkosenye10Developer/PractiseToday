using System;

namespace StatePatternPractise
{
    internal partial class Program
    {
        //Concrete States
        public class NeutralState : ICarGearState
        {
            public void Drive(Car car)
            {
                Console.WriteLine("Car is now in Drive mode.");
            }

            public void Neutral(Car car)
            {
                Console.WriteLine("Car is now in Neutral mode.");
            }

            public void Park(Car car)
            {
                Console.WriteLine("Car is already in Park mode.");
            }

            public void Reverse(Car car)
            {
                Console.WriteLine("Car is now in Reverse mode.");
            }
        }
    }
}
