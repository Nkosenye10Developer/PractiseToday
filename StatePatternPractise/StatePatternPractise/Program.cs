using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatePatternPractise
{
    internal partial class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car();
            car.Drive();
            car.Neutral();
            car.Reverse();
            car.Park();
        }
    }
}
