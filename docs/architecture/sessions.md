# Zapis partii solo

Grę z zapisem uruchamia menu główne. Bezpośrednie otwarcie Gameplay w edytorze oraz samouczek pozostają poza zapisem. W menu wybierz „Kontynuuj” lub „Zobacz wyniki”. Informacje o postępie i błędach są widoczne po najechaniu lub zaznaczeniu przycisku klawiaturą.

## Dane

Plik UTF-8 znajduje się w `Application.persistentDataPath/Saves/session.json`. Jeden slot przechowuje jeden stan. Plik roboczy `session.json.tmp` służy wyłącznie do podmiany. Nie jest źródłem wznowienia.

| Dane | Źródło i znaczenie |
|---|---|
| saveFormatVersion, rulesVersion, randomAlgorithmVersion | Niezależne wersje schematu, reguł i losowania. Zmiana tekstu lub grafiki nie wymaga zmiany wersji. |
| seed, deckState | Wewnętrzny seed oraz stan generatora talii. Mapę i edykty odtwarza się z przypisanych ID. |
| map, assisted, board | Wariant, tryb i 121 terenów, indeks y × 11 + x od lewego dolnego rogu. Ruiny wynikają z mapy. |
| phase, season, elapsed, currentCard | Stan tury. O końcu partii decyduje Finished. Czas może przekroczyć limit sezonu. |
| drawn, remaining, ambushPool | Uporządkowane identyfikatory kart. Dwa egzemplarze ruin mają to samo ID. |
| requiresRuins, forcedSquare | Ograniczenia ruchu. Po wznowieniu wybór terenu i kształtu jest domyślny. Pozycja, obrót i odbicie nie są zapisywane. |
| edicts, awards | Kolejność A–D oraz źródła monet. Dla monety z karty mountain ma wartość −1. |
| history, score | Plansze, suma i liczba monet po każdym sezonie. Rozbicie punktów powstaje z planszy i odpowiedniej części listy nagród. Po zakończeniu score zawiera wynik po korekcie solo. |

## Granice i diagnostyka

Zapis następuje po inicjalizacji, dobraniu karty lub ruin, rozpatrzeniu ruchu albo zasadzki oraz rozliczeniu sezonu. Przy przerwaniu animacji obowiązuje ostatni stabilny zapis. Wyniki pozostają do powrotu do menu. Nowa gra wymaga potwierdzenia po wyborze trybu, o ile istnieje poprzedni zapis.

Przy problemach sprawdź wynik SessionSlot.Read. Missing oznacza brak pliku, Damaged błąd danych, Incompatible nieobsługiwaną wersję, Unavailable problem z dostępem. Zachowaj plik do diagnostyki przed świadomym zastąpieniem. Nie wysyłaj zapisów do repozytorium.

Po zmianach mechaniki uruchom osobno testy generatora i scenariusz RepeatedSeedsIgnorePresentationRandomness. Przy zmianach formatu sprawdź SessionJsonTests, SessionSlotTests i scenariusze wznowienia w Play Mode. Korzystaj z osobnego katalogu testowego. Po zmianie składu talii lub map zweryfikuj SessionValidation oraz powiązania katalogu ze sceną.
