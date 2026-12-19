# Zadanie 3.3 — Katalog na trzy ekrany

Aplikacja desktopowa Avalonia pokazuje własny katalog pozycji. Dane są wczytywane z `dane/pozycje.txt` i można je uzupełniać z formularza.

## Stan funkcji

- lista pozycji na głównym ekranie,
- szczegóły wybranej pozycji,
- formularz dodawania pozycji,
- przycisk `Policz` liczący wpisy bezpośrednio z pliku,
- plik `AGENTS.md` z regułami projektu w katalogu głównym,
- brak dodatkowych bibliotek poza szablonem Avalonia.

## Format danych

W każdym wierszu `dane/pozycje.txt` dane są rozdzielone średnikami:

```text
Tytuł;rok wydania;ocena
```

## Uruchomienie

```powershell
cd C:\Users\Oskar\03c
dotnet restore
dotnet build
dotnet run
```

Aplikacja działa na .NET 10 i Avalonia 12.

## AGENTS.md i sprawdzenie świeżą sesją

Plik `AGENTS.md` znajduje się w katalogu głównym repozytorium i zawiera krótkie, konkretne zasady:

- język i nazewnictwo interfejsu,
- jeden ekran jako para plików `.axaml` i `.axaml.cs`,
- brak nowych bibliotek,
- jedno źródło danych i jego format,
- formatowanie plików UTF-8,
- zakres zmian, których agent ma nie podejmować,
- wymagania dotyczące krótkich metod.

Liczba reguł złamanych przy pierwszym sprawdzeniu świeżą sesją: **0**.

Liczba reguł złamanych po ostatnim sprawdzeniu, już po poprawieniu i skróceniu zasad: **0**.

## Własną ręką — zdarzenie

Przycisk `Policz` jest podpięty do metody `OnCountClick` przez atrybut `Click` w `MainWindow.axaml`. Metoda w `MainWindow.axaml.cs` ponownie czyta `dane/pozycje.txt` i wpisuje wynik do `CountText`.

Przybliżony czas własnej implementacji: **8 minut**. Najtrudniejsze było poprawne powiązanie nazwy zdarzenia z nazwą i sygnaturą metody oraz sprawdzenie parametrów `sender` i `e`.

## Dokumentacja edytora

Edytor: **Visual Studio Code z GitHub Copilot**.

Odpowiedź z dokumentacji: GitHub Copilot w VS Code obsługuje plik `AGENTS.md` jako wspólny, repozytoryjny plik instrukcji projektu. Plik musi znajdować się w katalogu projektu lub wpasować się w zakres otwartego workspace. Lokalizacja główna to korzeń repozytorium.

Źródło: [Custom instructions for GitHub Copilot in VS Code](https://code.visualstudio.com/docs/copilot/customization/custom-instructions), odczytano 19.12.2026.

## Źródła i dokumentacja

- [AGENTS.md — otwarty standard instrukcji dla agentów](https://agents.md/)
- [Linux Foundation — Agentic AI Foundation](https://www.linuxfoundation.org/press/linux-foundation-announces-the-formation-of-the-agentic-ai-foundation)
- [Retrieval-Augmented Generation for Knowledge-Intensive NLP Tasks](https://arxiv.org/abs/2005.11401)
- [Dokumentacja Avalonia](https://docs.avaloniaui.net/) 

Repozytorium GitHub: [https://github.com/Destructos87/3.3](https://github.com/Destructos87/3.3)
