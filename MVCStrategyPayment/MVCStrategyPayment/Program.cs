using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVCStrategyPayment
{
    internal class Program
    {
        static void Main(string[] args)
        {


            var model = new PaymentModel();

            var view = new PaymentView(new CreditCardPayment());

            var controller = new PaymentController(model, view);

            controller.MakePayment(150);

            // Switch strategy to PayPal
            view.SetPayment(new Paypal());
            controller.MakePayment(250);

            // Switch strategy to Bitcoin
            view.SetPayment(new BitCoin());
            controller.MakePayment(350);


        }


        public interface IPaymentStrategy
        {
            void Payment(double amount);

        }


        public class CreditCardPayment : IPaymentStrategy
        {

            public void Payment(double amount)
            {

                Console.WriteLine($"{amount}Payment made using CreditCardPayment ");
            }
        }


        public class Paypal : IPaymentStrategy
        {

            public void Payment(double amount)
            {

                Console.WriteLine($"{amount}Payment made using Paypal ");
            }
        }
        public class BitCoin : IPaymentStrategy
        {

            public void Payment(double amount)
            {

                Console.WriteLine($"{amount}Payment made using BitCoin ");
            }
        }



        public class PaymentModel 
        {


            public double amount { get; set; }
        }


        public class PaymentController
        {
            private PaymentModel _model;
            private PaymentView _view;

            public PaymentController(PaymentModel model , PaymentView view)
            {
                _model = model;
                _view = view;
            }


            public void MakePayment(double amount) { 
              _model.amount = amount;
             _view.DisplayPayment(amount);  
            }

        }


        public class PaymentView
        {
            private IPaymentStrategy _strategy;


            public PaymentView(IPaymentStrategy strategy) 
            {
                _strategy = strategy;
            }



            public void SetPayment (IPaymentStrategy strategy)
            {
                _strategy = strategy;
            }


            public void DisplayPayment (double amount)
            {
                _strategy.Payment(amount);
            }
        }
    }

}
