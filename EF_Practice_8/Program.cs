using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using System.Text;
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
IDbConnection? connection = null;
const string connString =
    "Server=localhost;Database=MailingListDB;Trusted_Connection=True;TrustServerCertificate=True;";

bool running = true;
while (running)
{
    Console.WriteLine("\n===== МЕНЮ =====");
    Console.WriteLine("1. Підключитись до бази даних");
    Console.WriteLine("2. Відключитись від бази даних");
    Console.WriteLine("3. Показати дані");
    Console.WriteLine("0. Вихід");
    Console.Write("Вибір: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1": Connect(); break;
        case "2": Disconnect(); break;
        case "3": ShowMenu(); break;
        case "0": running = false; break;
        default: Console.WriteLine("Невірний вибір."); break;
    }
}

if (connection?.State == ConnectionState.Open)
    connection.Close();


void Connect()
{
    try
    {
        connection = new SqlConnection(connString);
        connection.Open();
        Console.WriteLine($"Підключення успішне!");
        Console.WriteLine($"   База даних: {connection.Database}");
        Console.WriteLine($"   Стан: {connection.State}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка підключення: {ex.Message}");
        connection = null;
    }
}

void Disconnect()
{
    if (connection != null && connection.State == ConnectionState.Open)
    {
        connection.Close();
        Console.WriteLine("З'єднання закрито.");
    }
    else
    {
        Console.WriteLine("Немає активного з'єднання.");
    }
}

bool CheckConnection()
{
    if (connection == null || connection.State != ConnectionState.Open)
    {
        Console.WriteLine("Спочатку підключіться до бази даних (пункт 1).");
        return false;
    }
    return true;
}



void ShowMenu()
{
    if (!CheckConnection()) return;

    Console.WriteLine("\n--- Перегляд даних ---");
    Console.WriteLine("1. Усі покупці");
    Console.WriteLine("2. Email усіх покупців");
    Console.WriteLine("3. Список розділів");
    Console.WriteLine("4. Список акційних товарів");
    Console.WriteLine("5. Усі міста");
    Console.WriteLine("6. Усі країни");
    Console.WriteLine("7. Покупці з певного міста");
    Console.WriteLine("8. Покупці з певної країни");
    Console.WriteLine("9. Акції для певної країни");
    Console.Write("Вибір: ");
    var c = Console.ReadLine();

    switch (c)
    {
        case "1": GetAllCustomers(); break;
        case "2": GetAllEmails(); break;
        case "3": GetCategories(); break;
        case "4": GetPromotions(); break;
        case "5": GetCities(); break;
        case "6": GetCountries(); break;
        case "7": GetCustomersByCity(); break;
        case "8": GetCustomersByCountry(); break;
        case "9": GetPromotionsByCountry(); break;
        default: Console.WriteLine("Невірний вибір."); break;
    }
}


void GetAllCustomers()
{
    var sql = @"SELECT c.FullName, c.BirthDate, c.Gender, c.Email,
                        ci.CityName, co.CountryName
                 FROM Customers c
                 JOIN Cities ci ON c.CityId = ci.CityId
                 JOIN Countries co ON ci.CountryId = co.CountryId";

    var result = connection!.Query(sql);
    Console.WriteLine("\n-- Усі покупці --");
    foreach (var r in result)
        Console.WriteLine($"{r.FullName} | {r.BirthDate:d} | {r.Gender} | {r.Email} | {r.CityName}, {r.CountryName}");
}

void GetAllEmails()
{
    var emails = connection!.Query<string>("SELECT Email FROM Customers");
    Console.WriteLine("\n-- Email усіх покупців --");
    foreach (var e in emails) Console.WriteLine(e);
}

void GetCategories()
{
    var cats = connection!.Query<string>("SELECT CategoryName FROM Categories");
    Console.WriteLine("\n-- Список розділів --");
    foreach (var cat in cats) Console.WriteLine(cat);
}

void GetPromotions()
{
    var sql = @"SELECT p.ProductName, cat.CategoryName, co.CountryName,
                        p.StartDate, p.EndDate
                 FROM Promotions p
                 JOIN Categories cat ON p.CategoryId = cat.CategoryId
                 JOIN Countries co ON p.CountryId = co.CountryId";

    var result = connection!.Query(sql);
    Console.WriteLine("\n-- Акційні товари --");
    foreach (var r in result)
        Console.WriteLine($"{r.ProductName} ({r.CategoryName}) - {r.CountryName} [{r.StartDate:d} - {r.EndDate:d}]");
}

void GetCities()
{
    var cities = connection!.Query<string>("SELECT CityName FROM Cities");
    Console.WriteLine("\n-- Усі міста --");
    foreach (var c in cities) Console.WriteLine(c);
}

void GetCountries()
{
    var countries = connection!.Query<string>("SELECT CountryName FROM Countries");
    Console.WriteLine("\n-- Усі країни --");
    foreach (var c in countries) Console.WriteLine(c);
}


void GetCustomersByCity()
{
    Console.Write("Введіть назву міста: ");
    var city = Console.ReadLine();

    var sql = @"SELECT cu.FullName, cu.Email
                 FROM Customers cu
                 JOIN Cities ci ON cu.CityId = ci.CityId
                 WHERE ci.CityName = @City";

    var result = connection!.Query(sql, new { City = city });
    Console.WriteLine($"\n-- Покупці з міста '{city}' --");
    foreach (var r in result)
        Console.WriteLine($"{r.FullName} - {r.Email}");
}

void GetCustomersByCountry()
{
    Console.Write("Введіть назву країни: ");
    var country = Console.ReadLine();

    var sql = @"SELECT cu.FullName, cu.Email
                 FROM Customers cu
                 JOIN Cities ci ON cu.CityId = ci.CityId
                 JOIN Countries co ON ci.CountryId = co.CountryId
                 WHERE co.CountryName = @Country";

    var result = connection!.Query(sql, new { Country = country });
    Console.WriteLine($"\n-- Покупці з країни '{country}' --");
    foreach (var r in result)
        Console.WriteLine($"{r.FullName} - {r.Email}");
}

void GetPromotionsByCountry()
{
    Console.Write("Введіть назву країни: ");
    var country = Console.ReadLine();

    var sql = @"SELECT p.ProductName, cat.CategoryName, p.StartDate, p.EndDate
                 FROM Promotions p
                 JOIN Categories cat ON p.CategoryId = cat.CategoryId
                 JOIN Countries co ON p.CountryId = co.CountryId
                 WHERE co.CountryName = @Country";

    var result = connection!.Query(sql, new { Country = country });
    Console.WriteLine($"\n-- Акції для країни '{country}' --");
    foreach (var r in result)
        Console.WriteLine($"{r.ProductName} ({r.CategoryName}) [{r.StartDate:d} - {r.EndDate:d}]");
}