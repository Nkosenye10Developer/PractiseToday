namespace StatePatternPractise
{
    internal partial class Program
    {
        //StateBase
        public interface ICarGearState
        {
            void Neutral(Car car);
            void Drive(Car car);
            void Reverse(Car car);
            void Park(Car car);


        }
    }
}
