# Hospital WebAPI

REST API systemu zarządzania szpitalem, zbudowane w **ASP.NET Core Web API** z wykorzystaniem **Entity Framework Core** w podejściu **Database First**. Aplikacja udostępnia endpointy do zarządzania pacjentami i przypisaniami łóżek, oparte na relacyjnej bazie danych MS SQL Server.

## Opis

Projekt realizuje API dla systemu szpitalnego obsługującego pacjentów, przyjęcia (admissions), oddziały (wards), sale (rooms) oraz łóżka (beds) wraz z ich typami i przypisaniami. Model danych odwzorowuje rzeczywiste relacje między encjami — od pacjenta, przez przyjęcie na oddział, po przypisanie konkretnego łóżka na określony okres.

## Model danych

Baza obejmuje m.in. tabele: `Patients`, `Admissions`, `Wards`, `Rooms`, `Beds`, `BedTypes`, `BedAssignments`. Kontekst bazy danych został wygenerowany z istniejącego schematu przy użyciu mechanizmu **scaffolding** z EF Core.

## Funkcjonalności

### Generowanie kontekstu (Database First)
Baza danych tworzona jest ze skryptu `create.sql`, a kontekst EF Core oraz klasy encji generowane są automatycznie operacją scaffold na podstawie istniejącego schematu.

### `GET /api/patients`
Zwraca listę wszystkich pacjentów. Obsługuje opcjonalny parametr zapytania `search`, który filtruje wyniki po imieniu (`FirstName`) i nazwisku (`LastName`) — dopasowanie częściowe realizowane przez `LIKE` z wildcardami.

Przykład: `GET /api/patients?search=an` zwróci pacjentów, których imię lub nazwisko zawiera ciąg „an".

### `POST /api/patients/{pesel}/bedassignments`
Przypisuje pacjentowi łóżko. Serwer wyszukuje łóżko o wskazanym typie, w danym oddziale, które w zadanym przedziale czasu nie jest zajęte. Gdy takie łóżko nie istnieje, zwraca **404** z czytelnym, jednoznacznym komunikatem opisującym przyczynę.

## Technologie

- C# / .NET — ASP.NET Core Web API
- Entity Framework Core (Database First, scaffolding)
- Microsoft SQL Server

## Uruchomienie

1. Utwórz bazę danych przy użyciu skryptu `create.sql`.
2. Skonfiguruj connection string w pliku konfiguracyjnym aplikacji.
3. Uruchom aplikację (`dotnet run`) i korzystaj z endpointów poprzez przeglądarkę, Swagger lub klienta HTTP.
