# Samouczek we wspólnej scenie

**Status — wdrożone w scenie `Gameplay`.** Menu przekazuje konfigurację raz. Bezpośrednie otwarcie sceny uruchamia solo.

## Konfiguracja w edytorze

W scenie `MainMenu` komponent `MenuNavigation` ma referencję do [FirstDraw](../../Assets/Data/FirstDraw.asset). Lekcja używa mapy o indeksie 0, reguł Forest Watch, Field Pond, Colony i Borderlands oraz karty Farmland. Identyfikator oczekiwanej karty to `farmland`. Zmiana tekstu w tabeli nie zmienia przebiegu lekcji.

Przycisk akcji i spacja wywołują to samo polecenie. Wskazówki przechodzi się przyciskiem kontynuacji. Menu pozostaje dostępne przez cały czas. W scenariuszach testowych wywołanie `DeckManager.UseOrderedDeck` przed `Start` przekazuje własną kolejność bez włączania samouczka.

## Jak zagwarantować stały przebieg

Samo wyświetlenie nakładki nie zapewni powtarzalnej partii. Potrzebne są trzy mechanizmy.

1. `SessionConfig` określa tryb sesji przed inicjalizacją mapy, kart i edyktów. Dla solo wybiera zwykłe losowanie. Dla samouczka wskazuje `TutorialScenario` ze stałym wariantem mapy, przypisaniem edyktów i kolejnością kart, w tym ewentualnych zasadzek. Bezpośrednie otwarcie sceny w edytorze domyślnie uruchamia solo.
2. `TutorialController` udostępnia listę dozwolonych poleceń dla aktualnego kroku. Przycisk, skrót klawiaturowy i kliknięcie mapy trafiają do tego samego miejsca sprawdzania poleceń. Wspólna logika gry nadal sprawdza legalność ruchu. Podświetlenie kontrolki jedynie pomaga graczowi.
3. `TutorialOverlay` wyświetla tłumaczenie i wskazuje kontrolkę przez stabilną referencję. Krok zmienia się po potwierdzonym zdarzeniu gry lub po użyciu przycisku kontynuacji w kroku informacyjnym.

Definicja scenariusza zawiera dane początkowe. Bieżący numer kroku, talia robocza i subskrypcje należą do konkretnej sesji. Zakończenie, przerwanie i restart zwalniają te zasoby. Kolejna partia solo nie dziedziczy ograniczeń samouczka.

## Przykład migracji obecnego samouczka

| Krok | Dozwolona akcja gracza | Warunek przejścia |
|---|---|---|
| `Welcome` | `Continue` | Gracz zamknął powitanie |
| `ExplainDraw` | `Continue` | Gracz przeczytał wskazówkę |
| `DrawFirstCard` | `DrawCard` | Gra zgłosiła `CardDrawn` z oczekiwanym identyfikatorem |
| `Complete` | `Continue` | Powrót do menu i zwolnienie sesji |

Wyjście do menu jest dostępne w każdym kroku. W przyszłym kroku dotyczącym ruchu można ograniczyć cel do wskazanych współrzędnych. Scenariusz musi przejść walidację z rzeczywistymi regułami gry.

## Testy odbioru

- Dwukrotne uruchomienie samouczka daje identyczną mapę, edykty i pierwszą kartę.
- Próba dobrania przed właściwym krokiem przyciskiem lub skrótem nie zmienia talii ani czasu.
- Podwójne kliknięcie nie dobiera dwóch kart i nie pomija kroku.
- Błędna karta lub odrzucony ruch nie kończy kroku. Błąd konfiguracji można zdiagnozować po identyfikatorze kroku.
- Po wyjściu w połowie samouczka i po jego ukończeniu można rozpocząć zwykłą partię bez nakładki i blokad.
- Testy pełnej partii na obu mapach nadal przechodzą. Usunięcie starej sceny następuje dopiero po weryfikacji menu i buildu.
