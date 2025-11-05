double sum = 0;
var mainFlag = false;
while (!mainFlag)
{
    Console.WriteLine(">> Меню <<" +
                      "\n1 - Чай - 5 баксов" +
                      "\n2 - Espresso - 10 баксов" +
                      "\n0 - Выход");
    
    var input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
    {
        Console.WriteLine("Ввод не может быть пустым");
        continue;
    }

    IBeverage beverage;
    switch (input)
    {
        case "1":
            beverage = new Tea();
            break;
        case "2":
            beverage = new Espresso();
            break;
        case "0":
            mainFlag = true;
            continue;
        default:
            Console.WriteLine("Выберите другой заказ!");
            continue;
    }

    if (!IsWantsCondiments())
    {
        Console.WriteLine("Без добавок");
        sum += beverage.Cost();
        Console.WriteLine($"Стоимость заказа: {beverage.Cost()} баксов\n");
        continue;
    }

    var subFlag = false;
    while (!subFlag)
    {
        Console.WriteLine("Добавки:" +
                          "\n1 - Лимон - 0.2 цента" +
                          "\n2 - Сахар - 0.5 цент" +
                          "\n3 - Молоко - 1 доллар" +
                          "\n4 - Шоколад - 1.5 доллара" +
                          "\n0 - Выход");
        var additions = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(additions))
        {
            Console.WriteLine("Ввод не может быть пустым");
            continue;
        }

        switch (additions)
        {
            case "1":
                beverage = new Lemon(beverage);
                beverage.Create();
                break;
            case "2":
                beverage = new Sugar(beverage);
                beverage.Create();
                break;
            case "3":
                beverage = new Milk(beverage);
                beverage.Create();
                break;
            case "4":
                beverage = new Chocolate(beverage);
                beverage.Create();
                break;
            case "0":
                sum += beverage.Cost();
                Console.WriteLine($"Стоимость заказа: {beverage.Cost()} баксов\n");
                subFlag = true;
                break;
            default:
                Console.WriteLine("Нет такой добавки");
                break;
        }
    }
}

Console.WriteLine($"Общая стоимость заказа: {sum} баксов");
return;

bool IsWantsCondiments()
{
    while (true)
    {
        Console.WriteLine("\n1 - Включить добавки" +
                          "\n2 - Без добавок");
        var input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input))
            return input == "1";

        Console.WriteLine("Повторите попытку!");
    }
}

#region интерфейс определяющий поведение напитков

public interface IBeverage
{
    void Create();
    double Cost();
}

#endregion


#region Конкретные напитки

public class Tea : IBeverage
{
    public void Create()
    {
        Console.WriteLine("Заваривания чая");
    }

    public double Cost()
    {
        return 5;
    }
}

public class Espresso : IBeverage
{
    public void Create()
    {
        Console.WriteLine("Приготовление Espresso");
    }

    public double Cost()
    {
        return 10;
    }
}

#endregion


#region Базовый декортор

public abstract class BeverageDecorator(IBeverage beverage) : IBeverage
{
    public virtual void Create()
    {
        beverage.Create();
    }

    public virtual double Cost()
    {
        return beverage.Cost();
    }
}

#endregion

#region Конкретный декораторы

public class Lemon(IBeverage beverage) : BeverageDecorator(beverage)
{
    public override void Create()
    {
        base.Create();
        Console.WriteLine("лимон ");
    }

    public override double Cost()
    {
        return base.Cost() + 0.2;
    }
}

public class Sugar(IBeverage beverage) : BeverageDecorator(beverage)
{
    public override void Create()
    {
        base.Create();
        Console.WriteLine("сахар ");
    }

    public override double Cost()
    {
        return base.Cost() + 0.5;
    }
}

public class Milk(IBeverage beverage) : BeverageDecorator(beverage)
{
    public override void Create()
    {
        base.Create();
        Console.WriteLine("молоко ");
    }

    public override double Cost()
    {
        return base.Cost() + 1;
    }
}

public class Chocolate(IBeverage beverage) : BeverageDecorator(beverage)
{
    public override void Create()
    {
        base.Create();
        Console.WriteLine("шоколад ");
    }

    public override double Cost()
    {
        return base.Cost() + 1.5;
    }
}

#endregion