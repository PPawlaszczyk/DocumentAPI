# Projekt - Document API

## Wymagania
- .NET SDK 10.0+

## Backend
```bash
cd DocumentAPI.Api
dotnet run
```
# Aplikacja działa na: http://localhost:5000

## Dokumentacja API
- **Swagger UI**: http://localhost:5000/swagger
- **Scalar (Vektor)**: http://localhost:5000/scalar/v1

## Autoryzacja (X-Api-Key)
Zabezpieczenie API bazuje na przesłaniu nagłówka `X-Api-Key`. Klucze zostały zdefiniowane w pliku konfiguracyjnym `appsettings.json` w sekcji `"ApiKeys"`.
Mamy 2 rodzaje dostępu:

1. **Klient lokalny** - Odczytywane z `ApiKeys:LocalClient` Api klucz dla lokalnego użytkownika.
2. **Integrator** - Odczytywane z `ApiKeys:Integrator` Api klucz dla integratora zewnętrznego.

## Endpointy
**Klient lokalny:**
- `GET /api/documents` - Pobranie listy dokumentów.
- `GET /api/documents/{id}` - Pobranie szczegółów dokumentu.
- `POST /api/documents` - Dodanie nowego dokumentu.
- `PUT /api/documents/{id}` - Edycja dokumentu i modyfikacja jego pozycji.
- `GET /api/documents/{id}/integration-status` - Sprawdzenie kiedy dokument został pobrany.

**Integrator:**
- `GET /api/integrator/aggregate` - pobranie zsumowanych i zgrupowanych danych dla systemu zewnętrznego.

## Założenia i decyzje techniczne
- **Współbieżność**: Konflikty przy równoczesnej edycji dokumentu rozwiązano mechanizmem Optimistic Concurrency.
- **Zapis Transakcyjny**: Użyto EF Core, aby zmiany w dokumencie i jego pozycjach zapisywały się lub cofały zawsze grupowo jako jedna transakcja.
- **Seed Danych**: Inicjalizacja bazy danych przy starcie aplikacji. Dane początkowe są wczytywane i deserializowane bezpośrednio z pliku json.

- **Kontrakty API**: Modele danych wejściowych i wyjściowych utworzono jako DTO oddzielając logikę aplikacji od bazy danych.
- **Walidacja**: Walidacja wystepuje w DTO oraz w domenie użyto atrybutów.
- **Obsługa Błędów**: Obsługa wszystkich błędów jest przez Middleware GlobalExceptionHandler.
- **Zasady Biznesowe**: Wymagania takie jak np. brak pustych dokumentów sprawdzane są przez `Document.cs`w Domenie.
- **Rozdzielenie Endpointów**: Utworzono 2 kontrolery z dostępem przy pomocy klucza api.
