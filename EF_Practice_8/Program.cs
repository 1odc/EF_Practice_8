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
    Console.WriteLine("\n===== ГОЛОВНЕ МЕНЮ =====");
    Console.WriteLine("1. Підключитись до бази даних");
    Console.WriteLine("2. Відключитись від бази даних");
    Console.WriteLine("3. Перегляд даних (SELECT)");
    Console.WriteLine("4. Додати дані (INSERT)");
    Console.WriteLine("5. Оновити дані (UPDATE)");
    Console.WriteLine("6. Видалити дані (DELETE)");
    Console.WriteLine("0. Вихід");
    Console.Write("Вибір: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1": Connect(); break;
        case "2": Disconnect(); break;
        case "3": ShowMenu(); break;
        case "4": InsertMenu(); break;
        case "5": UpdateMenu(); break;
        case "6": DeleteMenu(); break;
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
    Console.WriteLine("10. Міста певної країни");
    Console.WriteLine("11. Розділи, якими цікавиться певний покупець");
    Console.WriteLine("12. Акційні товари певного розділу");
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
        case "10": GetCitiesByCountry(); break;
        case "11": GetInterestsByCustomer(); break;
        case "12": GetPromotionsByCategory(); break;
        default: Console.WriteLine("Невірний вибір."); break;
    }
}

void GetAllCustomers()
{
    var sql = @"SELECT c.CustomerId, c.FullName, c.BirthDate, c.Gender, c.Email,
                        ci.CityName, co.CountryName
                 FROM Customers c
                 JOIN Cities ci ON c.CityId = ci.CityId
                 JOIN Countries co ON ci.CountryId = co.CountryId";

    var result = connection!.Query(sql);
    Console.WriteLine("\n-- Усі покупці --");
    foreach (var r in result)
        Console.WriteLine($"[{r.CustomerId}] {r.FullName} | {r.BirthDate:d} | {r.Gender} | {r.Email} | {r.CityName}, {r.CountryName}");
}

void GetAllEmails()
{
    var emails = connection!.Query<string>("SELECT Email FROM Customers");
    Console.WriteLine("\n-- Email усіх покупців --");
    foreach (var e in emails) Console.WriteLine(e);
}

void GetCategories()
{
    var cats = connection!.Query("SELECT CategoryId, CategoryName FROM Categories");
    Console.WriteLine("\n-- Список розділів --");
    foreach (var c in cats) Console.WriteLine($"[{c.CategoryId}] {c.CategoryName}");
}

void GetPromotions()
{
    var sql = @"SELECT p.PromotionId, p.ProductName, cat.CategoryName, co.CountryName,
                        p.StartDate, p.EndDate
                 FROM Promotions p
                 JOIN Categories cat ON p.CategoryId = cat.CategoryId
                 JOIN Countries co ON p.CountryId = co.CountryId";

    var result = connection!.Query(sql);
    Console.WriteLine("\n-- Акційні товари --");
    foreach (var r in result)
        Console.WriteLine($"[{r.PromotionId}] {r.ProductName} ({r.CategoryName}) - {r.CountryName} [{r.StartDate:d} - {r.EndDate:d}]");
}

void GetCities()
{
    var cities = connection!.Query("SELECT CityId, CityName FROM Cities");
    Console.WriteLine("\n-- Усі міста --");
    foreach (var c in cities) Console.WriteLine($"[{c.CityId}] {c.CityName}");
}

void GetCountries()
{
    var countries = connection!.Query("SELECT CountryId, CountryName FROM Countries");
    Console.WriteLine("\n-- Усі країни --");
    foreach (var c in countries) Console.WriteLine($"[{c.CountryId}] {c.CountryName}");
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


void GetCitiesByCountry()
{
    Console.Write("Введіть назву країни: ");
    var country = Console.ReadLine();

    var sql = @"SELECT ci.CityName
                 FROM Cities ci
                 JOIN Countries co ON ci.CountryId = co.CountryId
                 WHERE co.CountryName = @Country";

    var result = connection!.Query<string>(sql, new { Country = country });
    Console.WriteLine($"\n-- Міста країни '{country}' --");
    foreach (var c in result) Console.WriteLine(c);
}

void GetInterestsByCustomer()
{
    Console.Write("Введіть Email покупця: ");
    var email = Console.ReadLine();

    var sql = @"SELECT cat.CategoryName
                 FROM CustomerInterests ci
                 JOIN Categories cat ON ci.CategoryId = cat.CategoryId
                 JOIN Customers cu ON ci.CustomerId = cu.CustomerId
                 WHERE cu.Email = @Email";

    var result = connection!.Query<string>(sql, new { Email = email });
    Console.WriteLine($"\n-- Розділи, якими цікавиться покупець ({email}) --");
    foreach (var c in result) Console.WriteLine(c);
}

void GetPromotionsByCategory()
{
    Console.Write("Введіть назву розділу: ");
    var category = Console.ReadLine();

    var sql = @"SELECT p.ProductName, co.CountryName, p.StartDate, p.EndDate
                 FROM Promotions p
                 JOIN Categories cat ON p.CategoryId = cat.CategoryId
                 JOIN Countries co ON p.CountryId = co.CountryId
                 WHERE cat.CategoryName = @Category";

    var result = connection!.Query(sql, new { Category = category });
    Console.WriteLine($"\n-- Акційні товари розділу '{category}' --");
    foreach (var r in result)
        Console.WriteLine($"{r.ProductName} - {r.CountryName} [{r.StartDate:d} - {r.EndDate:d}]");
}

void InsertMenu()
{
    if (!CheckConnection()) return;

    Console.WriteLine("\n--- Додавання даних ---");
    Console.WriteLine("1. Новий покупець");
    Console.WriteLine("2. Нова країна");
    Console.WriteLine("3. Нове місто");
    Console.WriteLine("4. Новий розділ");
    Console.WriteLine("5. Новий акційний товар");
    Console.Write("Вибір: ");
    var c = Console.ReadLine();

    switch (c)
    {
        case "1": InsertCustomer(); break;
        case "2": InsertCountry(); break;
        case "3": InsertCity(); break;
        case "4": InsertCategory(); break;
        case "5": InsertPromotion(); break;
        default: Console.WriteLine("Невірний вибір."); break;
    }
}

void InsertCustomer()
{
    Console.Write("ПІБ: ");
    var fullName = Console.ReadLine();
    Console.Write("Дата народження (yyyy-MM-dd): ");
    var birthDate = Console.ReadLine();
    Console.Write("Стать (M/F): ");
    var gender = Console.ReadLine();
    Console.Write("Email: ");
    var email = Console.ReadLine();
    Console.Write("CityId (подивіться у пункті 'Усі міста'): ");
    var cityId = Console.ReadLine();

    var sql = @"INSERT INTO Customers (FullName, BirthDate, Gender, Email, CityId)
                VALUES (@FullName, @BirthDate, @Gender, @Email, @CityId)";

    try
    {
        var rows = connection!.Execute(sql, new
        {
            FullName = fullName,
            BirthDate = DateTime.Parse(birthDate!),
            Gender = gender,
            Email = email,
            CityId = int.Parse(cityId!)
        });
        Console.WriteLine(rows > 0 ? "Покупця додано." : "Не вдалося додати покупця.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}");
    }
}

void InsertCountry()
{
    Console.Write("Назва країни: ");
    var name = Console.ReadLine();

    try
    {
        var rows = connection!.Execute(
            "INSERT INTO Countries (CountryName) VALUES (@Name)", new { Name = name });
        Console.WriteLine(rows > 0 ? "Країну додано." : "Не вдалося додати країну.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}");
    }
}

void InsertCity()
{
    Console.Write("Назва міста: ");
    var name = Console.ReadLine();
    Console.Write("CountryId (подивіться у пункті 'Усі країни'): ");
    var countryId = Console.ReadLine();

    try
    {
        var rows = connection!.Execute(
            "INSERT INTO Cities (CityName, CountryId) VALUES (@Name, @CountryId)",
            new { Name = name, CountryId = int.Parse(countryId!) });
        Console.WriteLine(rows > 0 ? "Місто додано." : "Не вдалося додати місто.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}");
    }
}

void InsertCategory()
{
    Console.Write("Назва розділу: ");
    var name = Console.ReadLine();

    try
    {
        var rows = connection!.Execute(
            "INSERT INTO Categories (CategoryName) VALUES (@Name)", new { Name = name });
        Console.WriteLine(rows > 0 ? "Розділ додано." : "Не вдалося додати розділ.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}");
    }
}

void InsertPromotion()
{
    Console.Write("Назва товару: ");
    var product = Console.ReadLine();
    Console.Write("CategoryId: ");
    var categoryId = Console.ReadLine();
    Console.Write("CountryId: ");
    var countryId = Console.ReadLine();
    Console.Write("Дата старту (yyyy-MM-dd): ");
    var start = Console.ReadLine();
    Console.Write("Дата кінця (yyyy-MM-dd): ");
    var end = Console.ReadLine();

    var sql = @"INSERT INTO Promotions (ProductName, CategoryId, CountryId, StartDate, EndDate)
                VALUES (@Product, @CategoryId, @CountryId, @Start, @End)";

    try
    {
        var rows = connection!.Execute(sql, new
        {
            Product = product,
            CategoryId = int.Parse(categoryId!),
            CountryId = int.Parse(countryId!),
            Start = DateTime.Parse(start!),
            End = DateTime.Parse(end!)
        });
        Console.WriteLine(rows > 0 ? "Акційний товар додано." : "Не вдалося додати товар.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}");
    }
}
void UpdateMenu()
{
    if (!CheckConnection()) return;

    Console.WriteLine("\n--- Оновлення даних ---");
    Console.WriteLine("1. Покупець");
    Console.WriteLine("2. Країна");
    Console.WriteLine("3. Місто");
    Console.WriteLine("4. Розділ");
    Console.WriteLine("5. Акційний товар");
    Console.Write("Вибір: ");
    var c = Console.ReadLine();

    switch (c)
    {
        case "1": UpdateCustomer(); break;
        case "2": UpdateCountry(); break;
        case "3": UpdateCity(); break;
        case "4": UpdateCategory(); break;
        case "5": UpdatePromotion(); break;
        default: Console.WriteLine("Невірний вибір."); break;
    }
}

void UpdateCustomer()
{
    Console.Write("CustomerId покупця, якого оновлюємо: ");
    var id = Console.ReadLine();
    Console.Write("Новий Email: ");
    var email = Console.ReadLine();

    try
    {
        var rows = connection!.Execute(
            "UPDATE Customers SET Email = @Email WHERE CustomerId = @Id",
            new { Email = email, Id = int.Parse(id!) });
        Console.WriteLine(rows > 0 ? "Дані покупця оновлено." : "Покупця не знайдено.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}");
    }
}

void UpdateCountry()
{
    Console.Write("CountryId: ");
    var id = Console.ReadLine();
    Console.Write("Нова назва країни: ");
    var name = Console.ReadLine();

    try
    {
        var rows = connection!.Execute(
            "UPDATE Countries SET CountryName = @Name WHERE CountryId = @Id",
            new { Name = name, Id = int.Parse(id!) });
        Console.WriteLine(rows > 0 ? "Країну оновлено." : "Країну не знайдено.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}");
    }
}

void UpdateCity()
{
    Console.Write("CityId: ");
    var id = Console.ReadLine();
    Console.Write("Нова назва міста: ");
    var name = Console.ReadLine();

    try
    {
        var rows = connection!.Execute(
            "UPDATE Cities SET CityName = @Name WHERE CityId = @Id",
            new { Name = name, Id = int.Parse(id!) });
        Console.WriteLine(rows > 0 ? "Місто оновлено." : "Місто не знайдено.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}");
    }
}

void UpdateCategory()
{
    Console.Write("CategoryId: ");
    var id = Console.ReadLine();
    Console.Write("Нова назва розділу: ");
    var name = Console.ReadLine();

    try
    {
        var rows = connection!.Execute(
            "UPDATE Categories SET CategoryName = @Name WHERE CategoryId = @Id",
            new { Name = name, Id = int.Parse(id!) });
        Console.WriteLine(rows > 0 ? "Розділ оновлено." : "Розділ не знайдено.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}");
    }
}

void UpdatePromotion()
{
    Console.Write("PromotionId: ");
    var id = Console.ReadLine();
    Console.Write("Нова назва товару: ");
    var product = Console.ReadLine();
    Console.Write("Нова дата кінця (yyyy-MM-dd): ");
    var end = Console.ReadLine();

    var sql = @"UPDATE Promotions SET ProductName = @Product, EndDate = @End
                WHERE PromotionId = @Id";

    try
    {
        var rows = connection!.Execute(sql, new
        {
            Product = product,
            End = DateTime.Parse(end!),
            Id = int.Parse(id!)
        });
        Console.WriteLine(rows > 0 ? "Акційний товар оновлено." : "Товар не знайдено.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}");
    }
}


void DeleteMenu()
{
    if (!CheckConnection()) return;

    Console.WriteLine("\n--- Видалення даних ---");
    Console.WriteLine("1. Покупець");
    Console.WriteLine("2. Країна");
    Console.WriteLine("3. Місто");
    Console.WriteLine("4. Розділ");
    Console.WriteLine("5. Акційний товар");
    Console.Write("Вибір: ");
    var c = Console.ReadLine();

    switch (c)
    {
        case "1": DeleteCustomer(); break;
        case "2": DeleteCountry(); break;
        case "3": DeleteCity(); break;
        case "4": DeleteCategory(); break;
        case "5": DeletePromotion(); break;
        default: Console.WriteLine("Невірний вибір."); break;
    }
}

void DeleteCustomer()
{
    Console.Write("CustomerId покупця для видалення: ");
    var id = Console.ReadLine();

    try
    {
        connection!.Execute("DELETE FROM CustomerInterests WHERE CustomerId = @Id", new { Id = int.Parse(id!) });
        var rows = connection!.Execute("DELETE FROM Customers WHERE CustomerId = @Id", new { Id = int.Parse(id!) });
        Console.WriteLine(rows > 0 ? "Покупця видалено." : "Покупця не знайдено.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}");
    }
}

void DeleteCountry()
{
    Console.Write("CountryId для видалення: ");
    var id = Console.ReadLine();

    try
    {
        var rows = connection!.Execute("DELETE FROM Countries WHERE CountryId = @Id", new { Id = int.Parse(id!) });
        Console.WriteLine(rows > 0 ? "Країну видалено." : "Країну не знайдено.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}. Можливо, на цю країну посилаються міста або акції.");
    }
}

void DeleteCity()
{
    Console.Write("CityId для видалення: ");
    var id = Console.ReadLine();

    try
    {
        var rows = connection!.Execute("DELETE FROM Cities WHERE CityId = @Id", new { Id = int.Parse(id!) });
        Console.WriteLine(rows > 0 ? "Місто видалено." : "Місто не знайдено.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}. Можливо, на це місто посилаються покупці.");
    }
}

void DeleteCategory()
{
    Console.Write("CategoryId для видалення: ");
    var id = Console.ReadLine();

    try
    {
        connection!.Execute("DELETE FROM CustomerInterests WHERE CategoryId = @Id", new { Id = int.Parse(id!) });
        var rows = connection!.Execute("DELETE FROM Categories WHERE CategoryId = @Id", new { Id = int.Parse(id!) });
        Console.WriteLine(rows > 0 ? "Розділ видалено." : "Розділ не знайдено.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}. Можливо, на цей розділ посилаються акції.");
    }
}

void DeletePromotion()
{
    Console.Write("PromotionId для видалення: ");
    var id = Console.ReadLine();

    try
    {
        var rows = connection!.Execute("DELETE FROM Promotions WHERE PromotionId = @Id", new { Id = int.Parse(id!) });
        Console.WriteLine(rows > 0 ? "Акційний товар видалено." : "Товар не знайдено.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}");
    }
}