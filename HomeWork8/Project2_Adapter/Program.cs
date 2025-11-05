IPaymentProcessor payPal = new PayPalPaymentProcessor();
IPaymentProcessor stripePayment = new StripePaymentAdapter(new StripePaymentService());
IPaymentProcessor crypto = new CryptoPayAdapter(new CryptoPayService());

payPal.ProcessPayment(450);
stripePayment.ProcessPayment(320);
crypto.ProcessPayment(190);

public interface IPaymentProcessor
{
    void ProcessPayment(double amount);
}

public class PayPalPaymentProcessor : IPaymentProcessor
{
    public void ProcessPayment(double amount) =>
        Console.WriteLine($"Платежный процесс PayPal: {amount}$");
}

public class StripePaymentService
{
    public void MakeTransaction(double totalAmount) =>
        Console.WriteLine($"Транзакция выполнена Stripe: {totalAmount}$");
}

public class StripePaymentAdapter(StripePaymentService stripePayment) : IPaymentProcessor
{
    public void ProcessPayment(double amount) =>
        stripePayment.MakeTransaction(amount);
}

public class CryptoPayService
{
    public void SendCrypto(double value, string currency) =>
        Console.WriteLine($"Отправлено CryptoPay валюта {value} {currency}");
}

public class CryptoPayAdapter(CryptoPayService cryptoPay) : IPaymentProcessor
{
    public void ProcessPayment(double amount) =>
        cryptoPay.SendCrypto(amount, "USDT");
}