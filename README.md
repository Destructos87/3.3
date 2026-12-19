# Zadanie 3.3 — Katalog na trzy ekrany

Aplikacja desktopowa Avalonia pokazuje katalog pozycji z pliku `dane/pozycje.txt`.

## Ekrany

- lista pozycji,
- szczegóły wybranej pozycji,
- formularz dodawania pozycji.

## Format danych

```text
tytuł;rok;ocena
```

## Uruchomienie

```powershell
cd C:\Users\Oskar\03c
dotnet restore
dotnet run
```

## AGENTS.md i sprawdzenie świeżą sesją

Plik `AGENTS.md` zawiera krótkie zasady projektu. Liczba reguł złamanych przy pierwszym sprawdzeniu świeżą sesją: **do uzupełnienia po pierwszej świeżej rozmowie**.

Liczba reguł złamanych po poprawieniu pliku przy ostatnim sprawdzeniu: **do uzupełnienia po ostatniej świeżej rozmowie**.

## Własną ręką — zdarzenie

Przycisk `Policz` ma obsługę zdarzenia `OnCountClick`. Metoda ponownie czyta plik i wyświetla liczbę wpisów. Dwie próby ręczne: **X minut / najtrudniejsze: podpięcie zdarzenia**.

## Dokumentacja edytora

W tym projekcie używam **Visual Studio Code** z GitHub Copilot. Dokumentacja: [Custom instructions for GitHub Copilot in VS Code](https://code.visualstudio.com/docs/copilot/customization/custom-instructions), odczytano 19.12.2026.

Kod Copilot może odczytywać instrukcje w `AGENTS.md` w folderze projektu? Według opisanej dokumentacji VS Code obsługuje pliki instrukcji agentowych; `AGENTS.md` musi znajdować się w katalogu projektu lub pasującym katalogu roboczym i trafia do agentów obsługujących ten format.

## Źródła

- [AGENTS.md](https://agents.md/)
- [The Linux Foundation — Agentic AI Foundation](https://www.linuxfoundation.org/press/linux-foundation-announces-the-formation-of-the-agentic-ai-foundation)
- [Retrieval-Augmented Generation for Knowledge-Intensive NLP Tasks](https://arxiv.org/abs/2005.11401)
