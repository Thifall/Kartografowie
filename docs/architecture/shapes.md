# Geometria kształtów i przymiarka

## Sprawdzenie danych

1. Wybierz definicję w `Assets/Data/Shapes`. Inspector pokazuje pola i punkt obrotu. Punkt obrotu może leżeć w przerwie między polami. Kolejność pól określa kolejność malowania.
2. Na karcie w `Assets/Data/Cards` sprawdź `Options`. Pierwsza opcja jest domyślna. `Grants Coin` dotyczy jednej opcji, nawet gdy inna karta używa tej samej definicji. Ruiny mają pustą listę. Zastępcze 1×1 pochodzi z `ShapeSelector.SingleDefinition` i nie przyznaje premii karty.
3. Po zmianie kolejności zachowaj identyfikatory opcji. Do nowej opcji przypisz definicję w Inspectorze. Po zapisie uruchom testy Edit Mode. `ShapeOptionTests` sprawdza kolejność i premie, a `ShapeAssetTests` porównuje współrzędne z niezależnym wzorcem.
4. `ShapeBaseline` i `ShapeMappingTests` przechowują układy i mapowanie 19 historycznych nazw na 18 identyfikatorów. Dwie wersje Threeway Short współdzielą geometrię. Zmieniaj wzorzec wyłącznie po niezależnej weryfikacji reguł i danych źródłowych.

## Grafika

Sprite i materiał zmieniaj na `Assets/Prefabs/ShapeCell.prefab`. Kolory i przezroczystość ustaw w `ShapeView.prefab`. Zachowaj skalę głównego obiektu równą jeden. Dekoracje dodawaj jako osobne dzieci. Przymiarka ponownie wykorzystuje komórki. Miniatura w `CardOptionsView` pokazuje orientację karty niezależnie od R i F.

## Sprawdzenie rozgrywki

Uruchom Play Mode tests. `FourSeasonsBothMapsTwice` sprawdza obie mapy w obu trybach. `ForecastMatchesCommittedMoveWithoutMutatingTheSession` zmienia pozycję, obrót i skalę widoku podczas przymiarki. Prognoza oraz zatwierdzenie korzystają z pól wyznaczonych przez `ShapeMove`. Przy zmianie animacji sprawdź także wybór drugiej opcji, ukrycie przymiarki i odtworzenie samouczka z testu.
