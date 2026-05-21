using ConsoleApp.Menus;
using ConsoleApp.Models;
using ConsoleApp.Services;

// Sæt HttpClient op med base URL til API'et
var httpClient = new HttpClient
{
    BaseAddress = new Uri("https://localhost:50711/")
};

var customerService = new CustomerApiService(httpClient);


//Kører menu
var menu = new MainMenu(new List<MenuParent>()
{
    new CustomerMenu(customerService)
});
await menu.ShowAsync();


// ── OPRET ────────────────────────────────────────────────────────────────────
Console.WriteLine("Opretter customer...");

var newCustomer = new CustomerModel
{
    FirstName = "Anders",
    LastName  = "Andersen",
    Email     = "anders@andersen.dk",
    HomeAddress = new AddressModel
    {
        StreetLine1 = "Hovedgaden 1",
        City        = "København",
        PostalCode  = "1000",
        Country     = "Danmark",
        State       = "Sjælland"
    }
};

var created = await customerService.CreateAsync(newCustomer);
Console.WriteLine($"Oprettet: {created?.FirstName} {created?.LastName} (Id: {created?.Id})");

// ── HENT ─────────────────────────────────────────────────────────────────────
Console.WriteLine("\nHenter customer...");

var fetched = await customerService.GetByIdAsync(created!.Id);
Console.WriteLine($"Hentet: {fetched?.FirstName} {fetched?.LastName} - {fetched?.Email}");
Console.WriteLine($"Adresse: {fetched?.HomeAddress.StreetLine1}, {fetched?.HomeAddress.City}");

// ── SLET ─────────────────────────────────────────────────────────────────────
Console.WriteLine("\nSletter customer...");

await customerService.DeleteAsync(created.Id);
Console.WriteLine($"Customer med Id {created.Id} er slettet.");

// ── VERIFICER ────────────────────────────────────────────────────────────────
Console.WriteLine("\nVerificerer sletning...");

var deleted = await customerService.GetByIdAsync(created.Id);
Console.WriteLine(deleted is null
    ? "Bekræftet — customer findes ikke længere."
    : "Noget gik galt — customer eksisterer stadig!");


Console.ReadKey();
