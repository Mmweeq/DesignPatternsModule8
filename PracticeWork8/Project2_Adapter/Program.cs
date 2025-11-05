﻿using Project2_Adapter;

Console.WriteLine("=== Выбор службы доставки ===");
Console.WriteLine("1. Внутренняя служба (DECK)");
Console.WriteLine("2. DHL (через адаптер A)");
Console.WriteLine("3. FedEx (через адаптер B)");

Console.Write("Введите номер службы: ");
var input = Console.ReadLine();

var serviceType = input switch
{
    "1" => "DECK",
    "2" => "DHL",
    "3" => "FedEx",
    _ => "DECK"
};

var deliveryService = DeliveryServiceFactory.GetDeliveryService(serviceType);

if (deliveryService == null)
{
    Console.WriteLine("Ошибка: неизвестная служба доставки.");
    return;
}

Console.WriteLine($"\n--- Работа со службой: {serviceType} ---");

var orderId = 1;
deliveryService.Delivery(orderId);

var status = deliveryService.GetDeliveryStatus(orderId);

Console.WriteLine($"Результат: заказ {(status ? "доставлен" : "в пути")}.");


namespace Project2_Adapter
{
    public class Order
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool StatusOrder { get; set; }
    }

    public interface IInternalDeliveryService
    {
        void Delivery(int orderId);
        bool GetDeliveryStatus(int orderId);
    }

    public class InternalDeliveryService(Order order) : IInternalDeliveryService
    {
        public void Delivery(int orderId)
        {
            Console.WriteLine(orderId == order.Id
                ? $"Доставка заказа: {order.Id}"
                : "Заказ не найден во внутренней системе.");
        }

        public bool GetDeliveryStatus(int orderId)
        {
            if (orderId != order.Id)
            {
                Console.WriteLine("Неверный ID заказа!");
                return false;
            }

            Console.WriteLine($"Статус доставки заказа: {order.StatusOrder}");
            return order.StatusOrder;
        }
    }

    public class ExternalLogisticsServiceA
    {
        public void ShipItem(int itemId)
        {
            Console.WriteLine($"Отправлен товар {itemId}");
        }

        public string TrackShipment(int itemId)
        {
            return $"Статус отправления {itemId}";
        }
    }

    public class ExternalLogisticsServiceB
    {
        public void SendPackage(string packageInfo)
        {
            Console.WriteLine($"Отправка посылки: {packageInfo}");   
        }

        public string ChackPacketStatus(string packageInfo)
        {
            return $"Посылка {packageInfo} в пути";
        }
    }

    public class LogisticAdapterA(ExternalLogisticsServiceA externalLogisticsA) : IInternalDeliveryService
    {
        public void Delivery(int orderId)
        {
            externalLogisticsA.ShipItem(orderId);
        }

        public bool GetDeliveryStatus(int orderId)
        {
            var status = externalLogisticsA.TrackShipment(orderId);
            Console.WriteLine(status);
            return status.Contains("доставляется");
        }
    }

    public class LogisticsAdapterB(ExternalLogisticsServiceB externalLogisticsServiceB) : IInternalDeliveryService
    {
        public void Delivery(int orderId)
        {
            externalLogisticsServiceB.SendPackage(orderId.ToString());
        }

        public bool GetDeliveryStatus(int orderId)
        {
            var status = externalLogisticsServiceB.ChackPacketStatus(orderId.ToString());
            externalLogisticsServiceB.SendPackage(status);
            return status.Contains("в пути");
        }
    }

    public static class DeliveryServiceFactory
    {
        public static IInternalDeliveryService? GetDeliveryService(string serviceType)
        {
            return serviceType switch
            {
                "DHL" => new LogisticAdapterA(new ExternalLogisticsServiceA()),
                "FedEx" => new LogisticsAdapterB(new ExternalLogisticsServiceB()),
                "DECK" => new InternalDeliveryService(new Order
                {
                    Id = 1, Name = "Ноутбук", StatusOrder = true
                }),
                _ => null
            };
        }
    }
}
