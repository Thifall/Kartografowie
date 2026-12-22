# Nazewnictwo techniczne

Angielski obowiązuje we wszystkich własnych elementach projektu, w tym poza UI. Zachowujemy nazwę `Kartografowie`. Teksty wyświetlane graczowi pochodzą z polskich tabel lokalizacyjnych. Dokumentacja projektowa może być po polsku.

| Obszar | Konwencja lub przykład |
|---|---|
| Klasy, metody, właściwości, enumy | `SeasonHeaderView`, `DrawCard`, `CurrentSeason`, `Season.Spring` |
| Interfejsy | `IPlacementValidator` |
| Prywatne pola, również serializowane | `_drawCardButton` |
| Parametry i zmienne lokalne | `selectedTerrain` |
| Zdarzenia i obsługa | `CardDrawn`, `HandleCardDrawn` |
| Sceny | `MainMenu`, `Gameplay`, `Settings` |
| GameObjecty, prefaby, foldery | `GameplayUI`, `PrimaryActionButton`, `EdictSlotA` |
| Karty i reguły | `ForgottenForest`, `ForestWatchRule` |
| Klucze tekstów | `actions.draw_card`, `seasons.spring` |
| Animacje, zdarzenia animacji i parametry | `CoinSpin`, `Spin` |
| Testy, komentarze, XML, logi, etykiety Inspectora | Angielski |
| Gałęzie i commity | `refactor/shared-gameplay-scene`, `refactor: share gameplay scene with tutorial` |

## Migracja

- Najpierw zastępujemy wyszukiwanie po polskich nazwach stabilnymi identyfikatorami lub referencjami. Przykładami są testy korzystające z `GameObject.Find("Akcja")` i `card.name == "Szczeliny"`.
- Zachowujemy GUID przy przenoszeniu assetów, wartości liczbowe enumów i zapisane dane. Stosujemy `FormerlySerializedAs` dla zmienionych nazw pól i `MovedFrom` tam, gdzie wymaga tego serializacja typów.
- Weryfikujemy odwołania w UnityEvents, animacjach, scenach, profilach kompilacji, testach i ścieżkach zasobów. Zmiany wielkości liter sprawdzamy również na systemie rozróżniającym wielkość liter.
- Nie zmieniamy nazw narzuconych przez silnik, pakiety i zewnętrzne API. Nie edytujemy kodu dostawców.

[Słownik rozgrywki](../glossary/gameplay-terminology.md)
