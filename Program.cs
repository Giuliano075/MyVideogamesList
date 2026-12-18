using MyVideogamesList.Models;
using MyVideogamesList.Services;

// Contador de verificaciones fallidas, se muestra al final.
int failedChecks = 0;

// ------------------------------------------------------------
// COMPANY + COMPANYSERVICE
// ------------------------------------------------------------
Section("Company y CompanyService");

Company santaMonica = new Company(1, "Santa Monica Studio", "Yumi Yang", new DateOnly(1999, 1, 1));
Company sony = new Company(2, "Sony Interactive Entertainment", "Hideaki Nishino", new DateOnly(1993, 11, 16));
Company teamCherry = new Company(3, "Team Cherry", "", new DateOnly(2014, 1, 1));
Company nicalis = new Company(4, "Nicalis", "     ", new DateOnly(2007, 1, 1));

Check("CEO con texto se conserva", sony.Ceo == "Hideaki Nishino");
Check("CEO vacío se guarda como null", teamCherry.Ceo == null);
Check("CEO de solo espacios se guarda como null", nicalis.Ceo == null);

try
{
    Company futureCompany = new Company(5, "Empresa del futuro", null, DateOnly.FromDateTime(DateTime.Today).AddYears(1));
    Check("Fecha de fundación futura lanza excepción", false);
}
catch (ArgumentOutOfRangeException)
{
    Check("Fecha de fundación futura lanza excepción", true);
}

CompanyService companyService = new CompanyService();
companyService.AddCompany(santaMonica);
companyService.AddCompany(sony);
companyService.AddCompany(teamCherry);
companyService.AddCompany(nicalis);

// Mismo nombre que una compañía ya registrada: el servicio debe avisar que ya existe.
Company duplicatedCompany = new Company(6, "Nicalis", "Otro CEO", new DateOnly(2007, 1, 1));
companyService.AddCompany(duplicatedCompany);

Check("SearchCompany encuentra una compañía registrada", companyService.SearchCompany(sony) == sony);
Company unknownCompany = new Company(7, "Nombre inexistente", null, new DateOnly(2000, 1, 1));
Check("SearchCompany devuelve null si no existe", companyService.SearchCompany(unknownCompany) == null);


// ------------------------------------------------------------
// PASSWORDSERVICE
// ------------------------------------------------------------
Section("PasswordService");

PasswordService passwordService = new PasswordService();
string hash1 = passwordService.Hash("miClave123");
string hash2 = passwordService.Hash("miClave123");

Check("Dos hashes de la misma contraseña son distintos (salt)", hash1 != hash2);
Check("Verify con la contraseña correcta da true", passwordService.Verify("miClave123", hash1));
Check("Verify con el segundo hash también da true", passwordService.Verify("miClave123", hash2));
Check("Verify con una contraseña incorrecta da false", !passwordService.Verify("otraClave", hash1));

// ------------------------------------------------------------
// USER
// ------------------------------------------------------------
Section("User");

User player1 = new User("player1", hash1, "player1@example.com");
User player2 = new User("player2", hash2, "player2@example.com");

Check("Username se guarda", player1.Username == "player1");
Check("Email se guarda", player1.Email == "player1@example.com");
Check("RealName es opcional (null por defecto)", player1.RealName == null);

player1.Birthday = new DateOnly(2000, 5, 20);
Check("Birthday válido se guarda", player1.Birthday == new DateOnly(2000, 5, 20));

try
{
    User invalidUsername = new User("   ", hash1, "valido@example.com");
    Check("Username de solo espacios lanza excepción", false);
}
catch (ArgumentException)
{
    Check("Username de solo espacios lanza excepción", true);
}

try
{
    User invalidEmail = new User("player3", hash1, "esto-no-es-un-mail");
    Check("Email con formato inválido lanza excepción", false);
}
catch (ArgumentException)
{
    Check("Email con formato inválido lanza excepción", true);
}

try
{
    player1.Birthday = DateOnly.FromDateTime(DateTime.Today).AddDays(1);
    Check("Birthday futuro lanza excepción", false);
}
catch (ArgumentOutOfRangeException)
{
    Check("Birthday futuro lanza excepción", true);
}

// ------------------------------------------------------------
// VIDEOGAME + CATALOGSERVICE (a través de la interfaz)
// ------------------------------------------------------------
Section("Videogame y CatalogService");

Videogame godOfWar = new Videogame("God of War", santaMonica, sony, 39.99m);
godOfWar.ReleaseDate = new DateOnly(2018, 4, 20);
godOfWar.Genres.Add("Action");
godOfWar.Platforms.Add("PlayStation 4");

Videogame hollowKnight = new Videogame("Hollow Knight", teamCherry, teamCherry, 14.99m);
hollowKnight.Genres.Add("Metroidvania");
hollowKnight.Platforms.Add("PC");

Videogame godmaster = new Videogame("Hollow Knight: Godmaster", teamCherry, teamCherry, 0m);
godmaster.GameType = VideogameType.Dlc;
godmaster.ParentGame = hollowKnight;

Check("Un juego nuevo es de tipo BaseGame por defecto", godOfWar.GameType == VideogameType.BaseGame);
Check("Un DLC referencia a su juego base", godmaster.ParentGame == hollowKnight);

ICatalogService catalog = new CatalogService();
catalog.AddGame(godOfWar);
catalog.AddGame(hollowKnight);
catalog.AddGame(godmaster);

Check("El primer juego agregado recibe Id 1", godOfWar.Id == 1);
Check("El segundo recibe Id 2", hollowKnight.Id == 2);
Check("El tercero recibe Id 3", godmaster.Id == 3);

// Mismo título (en minúsculas) y mismo developer: debe rechazarse.
try
{
    Videogame duplicatedGame = new Videogame("god of war", santaMonica, sony, 19.99m);
    catalog.AddGame(duplicatedGame);
    Check("Juego duplicado (título + developer) lanza excepción", false);
}
catch (ArgumentException)
{
    Check("Juego duplicado (título + developer) lanza excepción", true);
}

// Mismo título pero otro developer: debe aceptarse.
Videogame sameTitleOtherDeveloper = new Videogame("God of War", nicalis, sony, 9.99m);
catalog.AddGame(sameTitleOtherDeveloper);
Check("Mismo título con otro developer se acepta", sameTitleOtherDeveloper.Id == 4);

Check("ListGames devuelve los 4 juegos", catalog.ListGames().Count == 4);

// ListGames devuelve una copia: vaciarla no debe afectar al catálogo.
List<Videogame> listCopy = catalog.ListGames();
listCopy.Clear();
Check("Vaciar la copia de ListGames no afecta al catálogo", catalog.ListGames().Count == 4);

Check("SearchGame encuentra un juego agregado", catalog.SearchGame(godOfWar) == godOfWar);
Videogame neverAdded = new Videogame("Juego sin agregar", nicalis, nicalis, 5m);
Check("SearchGame devuelve null si el juego no fue agregado", catalog.SearchGame(neverAdded) == null);

Console.WriteLine();
Console.WriteLine("Catálogo:");
foreach (Videogame game in catalog.ListGames())
{
    Console.WriteLine($"  [{game.Id}] {game.Title} ({game.GameType}) - {game.Developer.Name} - ${game.Price}");
}

// ------------------------------------------------------------
// USERGAMEENTRY
// ------------------------------------------------------------
Section("UserGameEntry");

UserGameEntry entry1 = new UserGameEntry(player1, godOfWar, GameStatus.Playing, 8);
Check("La entrada guarda estado y puntaje", entry1.StatusEntry == GameStatus.Playing && entry1.Score == 8);

entry1.Review = "   ";
Check("Reseña de solo espacios se guarda como null", entry1.Review == null);
entry1.Review = "Muy buen juego";
Check("Reseña con texto se conserva", entry1.Review == "Muy buen juego");

entry1.StatusEntry = GameStatus.Completed;
Check("El estado puede cambiarse de cualquier estado a cualquier otro", entry1.StatusEntry == GameStatus.Completed);
entry1.StatusEntry = GameStatus.Playing;

try
{
    UserGameEntry scoreTooLow = new UserGameEntry(player1, hollowKnight, GameStatus.Playing, 0);
    Check("Puntaje 0 lanza excepción", false);
}
catch (ArgumentOutOfRangeException)
{
    Check("Puntaje 0 lanza excepción", true);
}

try
{
    entry1.Score = 11;
    Check("Puntaje 11 lanza excepción", false);
}
catch (ArgumentOutOfRangeException)
{
    Check("Puntaje 11 lanza excepción", true);
}

// ------------------------------------------------------------
// USERGAMEENTRYSERVICE
// ------------------------------------------------------------
Section("UserGameEntryService");

UserGameEntryService entryService = new UserGameEntryService();
entryService.AddGameEntry(entry1);
Check("ExistsGameEntry encuentra la entrada agregada", entryService.ExistsGameEntry(entry1));

// Otro objeto, pero mismo usuario y mismo juego: debe contarse como duplicado.
UserGameEntry duplicatedEntry = new UserGameEntry(player1, godOfWar, GameStatus.Dropped, 3);
Check("Una entrada distinta con mismo usuario y juego cuenta como existente", entryService.ExistsGameEntry(duplicatedEntry));
entryService.AddGameEntry(duplicatedEntry);

// Otro usuario con el mismo juego: debe aceptarse.
UserGameEntry entryPlayer2 = new UserGameEntry(player2, godOfWar, GameStatus.PlanToPlay, 7);
entryService.AddGameEntry(entryPlayer2);
Check("Otro usuario puede tener el mismo juego", entryService.ExistsGameEntry(entryPlayer2));


// Borrar usando OTRO objeto con el mismo usuario y juego: debe borrar la entrada guardada.
entryService.DeleteGameEntry(duplicatedEntry);
Check("Después de borrar, la entrada de player1 ya no existe", !entryService.ExistsGameEntry(entry1));
Check("La entrada de player2 sigue existiendo", entryService.ExistsGameEntry(entryPlayer2));

// Borrar algo que ya no está: el servicio debe avisarlo.
entryService.DeleteGameEntry(duplicatedEntry);

// ------------------------------------------------------------
// RESUMEN
// ------------------------------------------------------------
Console.WriteLine();
Console.WriteLine(failedChecks == 0
    ? "Todas las verificaciones pasaron."
    : $"Verificaciones fallidas: {failedChecks}");

// ------------------------------------------------------------
// Métodos auxiliares de este archivo
// ------------------------------------------------------------
void Section(string title)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
}

void Check(string description, bool condition)
{
    if (!condition)
    {
        failedChecks++;
    }
    Console.WriteLine($"[{(condition ? "OK" : "FALLO")}] {description}");
}