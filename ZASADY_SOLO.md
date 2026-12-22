# Kartografowie — reguły do testów solo

Źródłem jest [instrukcja polskiego wydawcy Ogry Games](https://ogrygames.com/downloads/Kartografowie%20zasady%20web.pdf), edycja podstawowa. Korekty odczytane przez właściciela z prawych dolnych rogów 16 kart w jego polskim egzemplarzu. W kolumnie „próby” podano układy testowe z RuleTests.Score w kolejności zero, dodatni, brzeg. Dla Polnego stawu podano ID w PolnyStawTests. Wartości oczekiwane są stałymi w testach.

## Macierz kart i testów KART-06, KART-14

Pierwsze cztery wiersze to lasy, kolejne cztery pola i woda (s. 10), następnie wioski i pozostałe karty (s. 11). Nazwa klasy to również identyfikator testu parametryzowanego. W każdej próbie ukośnik oddziela rzędy, od dołu. L = las, G = góra, P = pole, W = woda, V = wioska, X = wąwóz, M = potwór, R = wolna ruina, F = pole na ruinie, kropka = puste.

| Karta i klasa | Obliczenie i przykład | Korekta | Próby |
|---|---|---:|---|
| Leśna warta · LesnaWarta | Las na brzegu daje 1, także w rogu | 25 | .../.L./... · .L./.../... · L.L/.../... |
| Leśna wieża · LesnaWieza | Las bez wolnego boku daje 1, brzeg zamyka bok | 17 | L. · .P./WLX/.G. · LP/G. |
| Zagajnik · Zagajnik | Po 1 za linię poziomą i pionową zawierającą las. Jeden las daje 2 | 22 | G · L · LL./..L |
| Górskie ostępy · GorskieOstepy | Każda góra połączona lasem z inną daje 3, trzy połączone dają 9 | 18 | GL · GLLG · GLGLG |
| Polny staw · PolnyStaw | Każda komórka P lub W z sąsiadem przeciwnego typu daje 1. PWP daje 3 | 24 | T06 · T04 · T07 |
| Złoty spichlerz · ZlotySpichlerz | W przy ruinach daje 1 łącznie, F daje 3. FW daje 4 | 20 | PR · F · RWR |
| Dolina magów · DolinaMagow | W przy górach daje 2 łącznie, P daje 1. GWG daje 2 | 22 | G./.W · GW · GWG |
| Rozległe nabrzeże · RozlegleNabrzeze | Odizolowana grupa W albo P z dala od brzegu i przeciwnego typu daje 3 | 27 | P./.W · .../.W./... · ..../.PW./.... |
| Kolonia · Kolonia | Grupa przynajmniej sześciu V daje 8, dwie dają 16 | 16 | VVVVV · VVVVVV · VVVVVV.VVVVVV |
| Żyzne równiny · ZyzneRowniny | 3 za grupę V z przynajmniej trzema różnymi typami sąsiadów | 21 | .W./PVP/.W. · .W./PVL/... · .W../PVVL/.M.. |
| Wielkie miasto · WielkieMiasto | Rozmiar największej grupy V bez kontaktu z górami. VVVG.V daje 1 | 16 | VVG · VV.V · VVVG.V |
| Umocnienia · Umocnienia | Druga pozycja w malejącym szeregu wielkości razy 2. Dwie szóstki dają 12 | 20 | . · grupy 8/5/2 · grupy 6/6 |
| Pogranicze · Pogranicze | 6 za ukończoną linię poziomą lub pionową. Przecięcie dwóch daje 12 | 24 | G./.M · GX/.. · GX/M. |
| Trakt handlowy · TraktHandlowy | 3 za pełną przekątną od lewej do dołu, także za sam dolny lewy róg | 24 | ../G. · .G/G. · GG/G. |
| Utracone włości · UtraconeWlosci | 3 razy bok największego wypełnionego kwadratu. Bok 2 daje 6 | 24 | ../.. · GG/GX · GGG/G.G/GGG |
| Kryjówki · Kryjowki | Izolowane wolne pole daje 1, także wolna ruina | 20 | .. · GGG/GRG/GGG · .G/G. |

## Rozstrzygnięcia

- S. 4, KART-11. Stronę A lub B wybiera gracz. Obecne losowanie wariantu pozostaje odrębną różnicą do rozważenia, poza zakresem zmiany edyktów. Wybiera się po jednej regule z każdej grupy i losowo rozdziela je między litery. Pary to AB, BC, CD, DA.
- S. 6–7, KART-03 i 10. Figury można obracać i odbijać. Przy braku ruchu stosujemy kwadrat 1×1 i wybór jednego z pięciu terenów rysowanych jak na karcie Szczeliny. Góry i wąwozy nie są opcjami. Zasadzka po ruinach nie zużywa wymogu. Przy pełnej planszy ruch kończy się bez malowania, co jest techniczną obsługą braku wolnego pola.
- S. 9–11, KART-07–09. Sąsiedztwo jest ortogonalne. Liczą się komórki, nie liczba ich kontaktów. Wypełnienie ruin nie usuwa flagi. Dwie góry przy jednej komórce i dwie ruiny przy jednej wodzie to testy syntetyczne na podstawie współrzędnych map A i B. Remisy 6/6, 8/5/5, 8/8/3 dają odpowiednio 12, 10 i 16 zgodnie z [wyjaśnieniem dla Shieldgate](https://rules.dized.com/game/wZDAsR8KQNKOu2HOO0wn2A/lFYzButiQlSFWsyT8Bq5dA/shieldgate).
- S. 12, KART-02. Zasadzka zachowuje orientację. Każdy obwód zaczyna się we wskazanym rogu. Po obejściu czterech boków przechodzimy o jedno pole do środka. Jeśli brak dopasowania, pomijamy kartę. Przy równorzędnych przesunięciach obowiązuje kolejność komórek w prefabie.
- S. 12, KART-13. Od sumy czterech sezonów odejmujemy raz sumę czterech korekt. Przykład dla Leśnej warty, Polnego stawu, Kolonii i Pogranicza daje 25 + 24 + 16 + 24 = 89. Progi włącznie od góry: 30 Legendarny Kartograf, 20 Mistrz Kartografii, 10 Wędrowny Topograf, 0 Aplikant Geodeta, −5 Amator Hobbysta, −10 Nieudolny Asystent, −20 Gryzmolący Niezdara, −30 Poplamiony Ochlapus. Poniżej −30 tabela nie podaje tytułu. UI pokazuje „Bez tytułu”.
