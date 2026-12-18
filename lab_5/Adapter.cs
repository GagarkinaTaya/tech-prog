namespace lab_5;

public interface IPayment
{
    void Pay(double amount);
}

public class ExternalPaymentService
{
    public void MakePayment(double price)
    {
        Console.WriteLine($"оплата абонемента: {price} рублей");
    }
}

public class PaymentAdapter : IPayment
{
    private ExternalPaymentService externalService;

    public PaymentAdapter(ExternalPaymentService externalService)
    {
        this.externalService = externalService;
    }

    public void Pay(double amount)
    {
        externalService.MakePayment(amount);
    }
}