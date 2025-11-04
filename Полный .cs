using System;
using System.Collections.Generic;
using System.Linq;

// 🔹 Интерфейс отчета
public interface IReport
{
    string Generate();
}

// 🔹 Класс отчета по продажам
public class SalesReport : IReport
{
    public string Generate()
    {
        return "Sales Report:\n- Order #001: $100 (2025-01-01)\n- Order #002: $250 (2025-01-03)\n- Order #003: $150 (2025-01-05)";
    }
}

// 🔹 Класс отчета по пользователям
public class UserReport : IReport
{
    public string Generate()
    {
        return "User Report:\n- John (Joined: 2025-01-01)\n- Alice (Joined: 2025-02-10)\n- Bob (Joined: 2025-03-15)";
    }
}

// 🔹 Абстрактный декоратор
public abstract class ReportDecorator : IReport
{
    protected IReport _report;

    public ReportDecorator(IReport report)
    {
        _report = report;
    }

    public virtual string Generate()
    {
        return _report.Generate();
    }
}

// 🔹 Декоратор фильтрации по дате
public class DateFilterDecorator : ReportDecorator
{
    private DateTime _startDate;
    private DateTime _endDate;

    public DateFilterDecorator(IReport report, DateTime start, DateTime end)
        : base(report)
    {
        _startDate = start;
        _endDate = end;
    }

    public override string Generate()
    {
        return _report.Generate() + $"\n[Filtered by date: {_startDate.ToShortDateString()} - {_endDate.ToShortDateString()}]";
    }
}

// 🔹 Декоратор сортировки
public class SortingDecorator : ReportDecorator
{
    private string _criteria;

    public SortingDecorator(IReport report, string criteria)
        : base(report)
    {
        _criteria = criteria;
    }

    public override string Generate()
    {
        return _report.Generate() + $"\n[Sorted by: {_criteria}]";
    }
}

// 🔹 Декоратор экспорта в CSV
public class CsvExportDecorator : ReportDecorator
{
    public CsvExportDecorator(IReport report) : base(report) { }

    public override string Generate()
    {
        return _report.Generate() + "\n[Exported as CSV]";
    }
}

// 🔹 Декоратор экспорта в PDF
public class PdfExportDecorator : ReportDecorator
{
    public PdfExportDecorator(IReport report) : base(report) { }

    public override string Generate()
    {
        return _report.Generate() + "\n[Exported as PDF]";
    }
}


// 🔹 Интерфейс внутренней службы доставки
public interface IInternalDeliveryService
{
    void DeliverOrder(string orderId);
    string GetDeliveryStatus(string orderId);
}

// 🔹 Внутренняя служба доставки
public class InternalDeliveryService : IInternalDeliveryService
{
    public void DeliverOrder(string orderId)
    {
        Console.WriteLine($"Delivering order {orderId} via Internal Delivery Service...");
    }

    public string GetDeliveryStatus(string orderId)
    {
        return $"Order {orderId} delivered successfully (Internal).";
    }
}

// 🔹 Внешняя служба логистики A
public class ExternalLogisticsServiceA
{
    public void ShipItem(int itemId)
    {
        Console.WriteLine($"Shipping item #{itemId} via External Logistics A...");
    }

    public string TrackShipment(int shipmentId)
    {
        return $"Shipment #{shipmentId} is in transit (External A).";
    }
}

// 🔹 Внешняя служба логистики B
public class ExternalLogisticsServiceB
{
    public void SendPackage(string packageInfo)
    {
        Console.WriteLine($"Sending package: {packageInfo} via External Logistics B...");
    }

    public string CheckPackageStatus(string trackingCode)
    {
        return $"Package {trackingCode} delivered successfully (External B).";
    }
}

// 🔹 Адаптер для ExternalLogisticsServiceA
public class LogisticsAdapterA : IInternalDeliveryService
{
    private ExternalLogisticsServiceA _externalA;

    public LogisticsAdapterA(ExternalLogisticsServiceA service)
    {
        _externalA = service;
    }

    public void DeliverOrder(string orderId)
    {
        int itemId = int.Parse(orderId.Replace("ORD", ""));
        _externalA.ShipItem(itemId);
    }

    public string GetDeliveryStatus(string orderId)
    {
        int shipmentId = int.Parse(orderId.Replace("ORD", ""));
        return _externalA.TrackShipment(shipmentId);
    }
}

// 🔹 Адаптер для ExternalLogisticsServiceB
public class LogisticsAdapterB : IInternalDeliveryService
{
    private ExternalLogisticsServiceB _externalB;

    public LogisticsAdapterB(ExternalLogisticsServiceB service)
    {
        _externalB = service;
    }

    public void DeliverOrder(string orderId)
    {
        _externalB.SendPackage($"Package for Order {orderId}");
    }

    public string GetDeliveryStatus(string orderId)
    {
        return _externalB.CheckPackageStatus($"Track-{orderId}");
    }
}

// 🔹 Фабрика для выбора службы доставки
public static class DeliveryServiceFactory
{
    public static IInternalDeliveryService GetDeliveryService(string type)
    {
        switch (type.ToLower())
        {
            case "internal":
                return new InternalDeliveryService();
            case "a":
                return new LogisticsAdapterA(new ExternalLogisticsServiceA());
            case "b":
                return new LogisticsAdapterB(new ExternalLogisticsServiceB());
            default:
                throw new Exception("Unknown delivery type!");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("========== ☕ ДЕКОРАТОР ==========\n");

        // Базовый отчет по продажам
        IReport report = new SalesReport();

        // Добавляем декораторы
        report = new DateFilterDecorator(report, new DateTime(2025, 1, 1), new DateTime(2025, 1, 5));
        report = new SortingDecorator(report, "Date");
        report = new CsvExportDecorator(report);
        report = new PdfExportDecorator(report);

        Console.WriteLine(report.Generate());
        Console.WriteLine("\n========== 💳 АДАПТЕР ==========\n");

        // Внутренняя доставка
        var internalService = DeliveryServiceFactory.GetDeliveryService("internal");
        internalService.DeliverOrder("ORD1001");
        Console.WriteLine(internalService.GetDeliveryStatus("ORD1001"));

        // Внешняя доставка через систему A
        var serviceA = DeliveryServiceFactory.GetDeliveryService("a");
        serviceA.DeliverOrder("ORD2002");
        Console.WriteLine(serviceA.GetDeliveryStatus("ORD2002"));

        // Внешняя доставка через систему B
        var serviceB = DeliveryServiceFactory.GetDeliveryService("b");
        serviceB.DeliverOrder("ORD3003");
        Console.WriteLine(serviceB.GetDeliveryStatus("ORD3003"));
    }
}
