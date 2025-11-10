using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorChainOfResponsibility
{
    internal class Program
    {
        static void Main(string[] args)
        {


            ICalculatorBase add = new Add();
            ICalculatorBase substract = new Substract();
            ICalculatorBase divide = new Divide();
            ICalculatorBase multiply = new Multiply();



            add.SetNext(substract);
            substract.SetNext(divide);
            divide.SetNext(multiply);

            int value1 = 5;
            int value2 = 5;
            int value3 = 20;
            int value4 = 10;

            int result = add.Handle(1, value1, value2);
            Console.WriteLine($"{value1} + {value2} = {result}");
            int resultSubstract1 = substract.Handle(2, value3, value4);
            Console.WriteLine($"{value3} - {value4} = {resultSubstract1}");

            Console.ReadLine();



        }



        public interface ICalculatorBase
        {
            ICalculatorBase SetNext(ICalculatorBase next);


            int Handle(int type, int value1 , int value2);
        }



        public class Add : ICalculatorBase
        {
            private ICalculatorBase _next;


            public ICalculatorBase SetNext(ICalculatorBase next)
            {
                _next = next;
                return _next;
            }

            public int Handle(int type, int value1, int value2)
            {

                if (type == 1)
                {
                    return value1 + value2;
                }
                else
                {
                    if (_next != null)
                    {
                        return _next.Handle(type, value1, value2);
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

            public int Handle(int type, int value1, int value2)
            {

                if (type == 2)
                {
                    return value1 - value2;
                }
                else
                {
                    if (_next != null)
                    {
                        return _next.Handle(type, value1, value2);
                    }
                }
                return 0;
            }
        }


        public class Multiply : ICalculatorBase
        {
            private ICalculatorBase _next;


            public ICalculatorBase SetNext(ICalculatorBase next)
            {
                _next = next;
                return _next;
            }

            public int Handle(int type, int value1, int value2)
            {

                if (type == 3)
                {
                    return value1 * value2;
                }
                else
                {
                    if (_next != null)
                    {
                        return _next.Handle(type, value1, value2);


                    }
                }
                return 0;
            }
        }


        public class Divide : ICalculatorBase
        {
            private ICalculatorBase _next;


            public ICalculatorBase SetNext(ICalculatorBase next)
            {
                _next = next;
                return _next;
            }

            public int Handle(int type, int value1, int value2)
            {

                if (type == 4)
                {
                   return value1 / value2;
                }
                else if(_next  != null)
                {
                    return _next.Handle(type, value1, value2);
                }
                return 0;
            }
        }
    }
}
