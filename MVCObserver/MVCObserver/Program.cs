using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MVCObserver.Program;

namespace MVCObserver
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var model = new Model ();


            var view = new View("The Name of Director");


            var controller = new Controller(view, model);

        }


        public interface IObserver
        {
            void Update(double amount);
        }

        public interface ISubject 
        {
            void Register(IObserver observer);
            void Remove(IObserver observer);

            void Notify();
        
        }



        public class Model : ISubject
        {
            private List<IObserver> _observer = new List<IObserver>();
             private double _amount;


            // public double Amount
            // {
            //     get => amount;
            //     set 
            //     {
            //        amount = value;
            //         Notify();
            //    }
            //}


            public void SetAmount(double amount)
            {
                _amount = amount;
                Notify();
            }


            public void Register(IObserver observer)
            {
                _observer.Add(observer);
            }


            public void Remove(IObserver observer)
            {
                _observer.Remove(observer);
            }


            public void Notify()
            {

                foreach(var obj in _observer)
                {
                    obj.Update(_amount);
                }

            }

        }



        public class View  : IObserver
        {
            private string _name;
        

            public View (string name)
            {
                this._name = name;

            }


            public void Update(double price)
            {
                Console.WriteLine($"{_name} sees new stock price: {price:C}");
            }
        }


        public class Controller
        {
            private View _view;
            private Model _model;



            public Controller(View view ,Model model)
            {
                _view = view;
                _model = model;

            }


            public void SetPayment(double amount)
            {
                _model.SetAmount(amount);


            }


            public void Update(double amount)
            {
                _model.SetAmount(amount);
                _view.Update(amount);
            }
        }
    }
}


