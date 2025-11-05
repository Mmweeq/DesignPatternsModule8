﻿Console.WriteLine("Выберите тип отчета: 1 - Sales, 2 - Users");
string? type = Console.ReadLine();

IReport report = type == "1" ? new SalesReport() : new UserReport();

Console.WriteLine("Добавить сортировку? (y/n)");
if (Console.ReadLine()?.ToLower() == "y")
    report = new SortingDecorator(report);

Console.WriteLine("Добавить фильтр по дате? (y/n)");
if (Console.ReadLine()?.ToLower() == "y")
    report = new DateFilterDecorator(report);

Console.WriteLine("Добавить фильтр по сумме продаж (минимум)? (введите число или пропустите)");
string? amountInput = Console.ReadLine();
if (decimal.TryParse(amountInput, out decimal amount))
    report = new SalesFilterDecorator(report, amount);

Console.WriteLine("Добавить фильтр по характеристике пользователя (введите текст или пропустите)");
string? characteristic = Console.ReadLine();
if (!string.IsNullOrWhiteSpace(characteristic))
    report = new UsersFilterDecorator(report, characteristic);

Console.WriteLine("Экспортировать в PDF? (y/n)");
if (Console.ReadLine()?.ToLower() == "y")
    report = new PdfExportDecorator(report);

Console.WriteLine("\n=== Итоговый отчет ===");
Console.WriteLine(report.Generate());
public interface IReport
{
    string Generate();
}

#region Классы отчетов

public class SalesReport : IReport
{
    public string Generate()
    {   
        return "Salses Report Data";
    }
}

public class UserReport : IReport
{
    public string Generate()
    {
        return "User Report Data";
    }
}

#endregion


#region Декораторы

public abstract class ReportDecorator(IReport report) : IReport
{
    public virtual string Generate()
    {
        return report.Generate();
    }
}

public class DateFilterDecorator(IReport report) : ReportDecorator(report)
{
    public override string Generate()
    {
        return base.Generate() + ", Report with date filter";
    }
}

public class SortingDecorator(IReport report) : ReportDecorator(report)
{
    public override string Generate()
    {
        return base.Generate() + $", Sorted report";
    }
}

public class CsvExportDecorator(IReport report) : ReportDecorator(report)
{
    public override string Generate()
    {
        return base.Generate() + ", Csv Export";
    }
}

public class PdfExportDecorator(IReport report) : ReportDecorator(report)
{
    public override string Generate()
    {
        return base.Generate() + ", Pdf Export";
    }
}

public class SalesFilterDecorator(IReport report, decimal minAmount) : ReportDecorator(report)
{
    public override string Generate()
    {
        return base.Generate() + $", Filtered by sales amount >= {minAmount}";
    }
}

public class UsersFilterDecorator(IReport report, string characteristic) : ReportDecorator(report)
{
    public override string Generate()
    {
        return base.Generate() + $", Filtered by users with characteristic: {characteristic}";
    }
}



#endregion