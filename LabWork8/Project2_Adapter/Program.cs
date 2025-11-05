using Project2_Adapter;
Console.WriteLine("Введите валюту платежа (KZT, USD, EUR):");
var currency = Console.ReadLine()?.ToUpper() ?? "KZT";

var processor = PaymentProcessorFactory.GetPaymentProcessor(currency);

if (processor == null)
{
    Console.WriteLine("Не удалось определить платёжную систему для этой валюты.");
    return;
}

processor.ProcessPayment(500);
processor.RefundPayment(200);

namespace Project2_Adapter
{
    public interface IPaymentProcessor
    {
        void ProcessPayment(double amount);
        double RefundPayment(double amount);
    }

    public class InternalPaymentProcessor : IPaymentProcessor
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Внутренняя оплата: {amount}");
        }

        public double RefundPayment(double amount)
        {
            Console.WriteLine($"Внутренний возврат средств: {amount}");
            return amount;
        }
    }

    public class ExternalPaymentSystemA
    {
        public void MakePayment(double amount)
        {
            Console.WriteLine($"Внешняя оплата A: {amount}");
        }

        public double MakeRefund(double amount)
        {
            Console.WriteLine($"Внешний возврат средств A: {amount}");
            return amount;
        }
    }

    public class ExternalPaymentSystemB
    {
        public void SendPayment(double amount)
        {
            Console.WriteLine($"Внутренняя оплата B: {amount}");
        }

        public double ProcessRefund(double amount)
        {
            Console.WriteLine($"Внутренний возврат средств B: {amount}");
            return amount;
        }
    }

    public class PaymentAdapterA(ExternalPaymentSystemA externalA) : IPaymentProcessor
    {
        public void ProcessPayment(double amount)
        {
            externalA.MakePayment(amount);
        }

        public double RefundPayment(double amount)
        {
            return externalA.MakeRefund(amount);
        }
    }

    public class PaymentAdapterB(ExternalPaymentSystemB externalB) : IPaymentProcessor
    {
        public void ProcessPayment(double amount)
        {
            externalB.SendPayment(amount);
        }

        public double RefundPayment(double amount)
        {
            return externalB.ProcessRefund(amount);
        }
    }
    
    public static class PaymentProcessorFactory
    {
        public static IPaymentProcessor? GetPaymentProcessor(string currency)
        {
            return currency switch
            {
                "KZT" => new InternalPaymentProcessor(),
                "USD" => new PaymentAdapterA(new ExternalPaymentSystemA()),
                "EUR" => new PaymentAdapterB(new ExternalPaymentSystemB()),
                _ => null
            };
        }
    }
}