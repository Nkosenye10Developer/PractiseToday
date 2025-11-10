using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProxyPatternDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ISubject subject = new Proxy();


            subject.Request();
        }

        public interface ISubject
        {
            void Request();
        }

        public class Proxy : ISubject
        {
            private RealSubject _subject;

            

            public void Request()
            {
                if(_subject == null)
                {
                    _subject = new RealSubject();
                }

                _subject.Request();
            }
        }
        public class RealSubject
        {

            public void Request()
            {
                Console.WriteLine("You have gained acces now");
            }
        
        }

    }
}
