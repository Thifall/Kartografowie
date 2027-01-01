# Kartografowie — dokumentacja projektu

| Dokument | Zastosowanie |
|---|---|
| [Decyzje dotyczące interfejsu](decisions/001-gameplay-ui.md) | Kierunek wizualny, języki i podział odpowiedzialności |
| [Scenariusz samouczka](architecture/tutorial.md) | Przebieg sesji, kontrola akcji i testy |
| [Kształty i przymiarka](architecture/shapes.md) | Definicje, opcje kart, grafika i regresja |
| [Zapis partii solo](architecture/sessions.md) | Format, wznawianie, losowanie i diagnostyka |
| [Nazewnictwo](conventions/naming.md) | Reguły dla kodu, edytora i danych |
| [Zasady solo](../ZASADY_SOLO.md) | Reguły i przykłady do testów |

## Gdzie zapisywać materiały

- Plany prac, karty zadań i historia ich realizacji są prowadzone poza repozytorium. Lokalny rejestr znajduje się w `../docs/tasks/`, licząc od katalogu głównego repozytorium.

- W repozytorium pod `docs/` przechowujemy dokumenty tekstowe i diagramy zapisane jako tekst. Dokumentacja powinna być zrozumiała także po sklonowaniu samego repozytorium.
- Lokalna galeria pozostaje w `../docs/makiety/index.html`, licząc od katalogu głównego repozytorium. Obrazy 01–07 pokazują dobieranie, eksplorację, ruiny, zasadzkę, wynik sezonu, kolejny sezon i wynik solo.
- Nowe duże materiały proponujemy przechowywać obok repozytorium w `../media/references/`, `../media/gameplay/` i `../media/showcase/`. Materiały potrzebne do uruchomienia gry pozostają w projekcie Unity.
- Zrzuty kontrolne, logi i raporty testów trafiają do ignorowanego `Reports/` lub do artefaktów CI.

Dokumenty zmieniamy razem z dotyczącym ich kodem. Przy zmianie decyzji zapisujemy powód oraz wskazujemy zastępujący ją dokument.
