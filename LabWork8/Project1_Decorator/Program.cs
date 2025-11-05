Console.WriteLine(">>> Меню <<<");

Console.WriteLine("Заказать: " +
                  "\n1-Кофе" +
                  "\n2-Круассаны" +
                  "\n3-Кексы");


var input = Console.ReadLine();

IOrderInfo? food = input switch
{
    "1" => new Coffee(),
    "2" => new Croissant(),
    "3" => new Cupcake(),
    _ => null
};

if (food == null)
{
    Console.WriteLine("Не верный выбор");
    return;
}

bool adding = true;

while (adding)
{
    Console.WriteLine("Добавить к заказу:" +
                      "\n1-Молоко" +
                      "\n2-Сахар" +
                      "\n3-Шоколад" +
                      "\n4-Ваниль" +
                      "\n5-Корица" +
                      "\n0-Не добавлять");

    var decorator = Console.ReadLine();


    switch (decorator)
    {
        case "1":
            food = new MilkDecorator(food);
            break;
        case "2":
            food = new ChocolateDecorator(food);
            break;
        case "3":
            food = new SugarDecorator(food);
            break;
        case "4":
            food = new VanillaDecorator(food);
            break;
        case "5":
            food = new CinnamonDecorator(food);
            break;
        case "0":
            adding = false;
            continue;
        default:
            Console.WriteLine("Нет такого выбора");
            continue;
    }
}
Console.WriteLine($"Ваш заказ: {food.GetDescription()} — {food.GetCost()}тг");





#region Интерфейс клиента

public interface IOrderInfo
{
    double GetCost();
    string GetDescription();
}

public abstract class Order(IOrderInfo orderInfo) : IOrderInfo
{
    public int Id { get; set; }
    public string Name { get; set; }


    public double GetCost()
    {
        return orderInfo.GetCost();
    }

    public string GetDescription()
    {
        return orderInfo.GetDescription();
    }
}

#endregion

#region Клиент

public class Coffee : IOrderInfo
{
    public double GetCost() => 50.0;

    public string GetDescription() => "Кофе";
}

public class Croissant : IOrderInfo
{
    public double GetCost() => 70.0;
    public string GetDescription() => "Круассан";
}

public class Cupcake : IOrderInfo
{
    public double GetCost() => 60.0;
    public string GetDescription() => "Кекс";
}

#endregion

#region Базовый абстрктный декоратор

public abstract class OrderInfoDecorator(IOrderInfo orderInfo) : IOrderInfo
{
    public virtual double GetCost()
    {
        return orderInfo.GetCost();
    }

    public virtual string GetDescription()
    {
        return orderInfo.GetDescription();
    }
}

#endregion

#region Конкретные декораторы

public class MilkDecorator(IOrderInfo orderInfo) : OrderInfoDecorator(orderInfo)
{
    public override double GetCost()
    {
        return base.GetCost() + 10.0;
    }

    public override string GetDescription()
    {
        return base.GetDescription() + ", молоко";
    }
}

public class SugarDecorator(IOrderInfo orderInfo) : OrderInfoDecorator(orderInfo)
{
    public override double GetCost()
    {
        return base.GetCost() + 5.0;
    }

    public override string GetDescription()
    {
        return base.GetDescription() + ", Сахар";
    }
}

public class ChocolateDecorator(IOrderInfo orderInfo) : OrderInfoDecorator(orderInfo)
{
    public override double GetCost()
    {
        return base.GetCost() + 15.0;
    }

    public override string GetDescription()
    {
        return base.GetDescription() + ", Шоколад";
    }
}

public class VanillaDecorator(IOrderInfo orderInfo) : OrderInfoDecorator(orderInfo)
{
    public override double GetCost()
    {
        return base.GetCost() + 20.0;
    }

    public override string GetDescription()
    {
        return base.GetDescription() + ", Ваниль";
    }
}

public class CinnamonDecorator(IOrderInfo orderInfo) : OrderInfoDecorator(orderInfo)
{
    public override double GetCost()
    {
        return base.GetCost() + 25.0;
    }

    public override string GetDescription()
    {
        return base.GetDescription() + ", Корица";
    }
}

#endregion