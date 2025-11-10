using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorUsingChainOfResponsibility
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ICalculatorBase add = new Add();
            ICalculatorBase substract = new Substract();

            add.SetNext(substract);


            int results = add.HandleRequest(1, 2, 4);
            Console.WriteLine(results);


            Console.ReadLine();






        }


        public interface ICalculatorBase
        {
            ICalculatorBase SetNext(ICalculatorBase next);


            int HandleRequest(int type, int value1, int value2);
        }


        public class Add : ICalculatorBase
        {
            private ICalculatorBase _next;

            public ICalculatorBase SetNext(ICalculatorBase next)
            {
                _next = next;
                return _next;
            }

            public int HandleRequest(int type, int value1, int value2)
            {
                if(type == 1)
                {
                    return value1 + value2;
                }
                else
                {
                    if(_next != null)
                    {
                        _next.HandleRequest(type, value1, value2);  
                    }
                }


                    return 0;
            }
        }


        public class Substract : ICalculatorBase
        {
            private ICalculatorBase _next;

            public ICalculatorBase SetNext(ICalculatorBase next)
            {
                _next = next;
                return _next;
            }

            public int HandleRequest(int type, int value1, int value2)
            {
                if (type == 2)
                {
                    return value1 - value2;
                }
                else
                {
                    if (_next != null)
                    {
                        _next.HandleRequest(type, value1, value2);
                    }
                }


                return 0;
            }
        }



    }
}
