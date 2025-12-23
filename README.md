
.NET SDK 8.0 lub nowszy
Dowolna przeglądarka internetowa
Aby sprawdzić, czy masz zainstalowany .NET SDK, uruchom w terminalu:

dotnet --version
Jeśli .NET SDK nie jest zainstalowany, pobierz go z https://dotnet.microsoft.com/download

Instalacja i uruchomienie
Sklonuj lub rozpakuj projekt do wybranego folderu

Otwórz terminal w folderze projektu (gdzie znajduje się plik BibliotekaAPI.csproj)

Przywróć pakiety NuGet (opcjonalne, .NET zrobi to automatycznie przy pierwszym uruchomieniu):

dotnet restore
Uruchom aplikację:

dotnet run
Aplikacja powinna uruchomić się i automatycznie otworzyć w przeglądarce.

Dostęp do aplikacji
Po uruchomieniu aplikacja jest dostępna pod następującymi adresami:

Frontend (strona testowa): http://localhost:5000/index.html
Swagger UI (dokumentacja API): http://localhost:5000/swagger
API (HTTPS): https://localhost:5001
Aplikacja działa na porcie 5000 (HTTP) i 5001 (HTTPS).

Baza danych
Aplikacja używa bazy danych w pamięci (InMemoryDatabase). Oznacza to, że:

 Nie wymaga konfiguracji bazy danych - działa od razu po uruchomieniu
Nie wymaga importu danych - baza jest tworzona automatycznie
Dane są tymczasowe - po zamknięciu aplikacji wszystkie dane są tracone
Przy każdym uruchomieniu baza jest pusta - musisz dodać dane ponownie
Uruchomienie testów jednostkowych
Uruchom aplikację:

dotnet run
Otwórz w przeglądarce:

http://localhost:5000/index.html
Testy uruchomią się automatycznie w przeglądarce.

Zatrzymanie aplikacji
Aby zatrzymać aplikację, naciśnij Ctrl+C w terminalu.

By Przemysław Lipiec
