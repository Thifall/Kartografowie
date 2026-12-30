# Zależności prezentacji rozgrywki

## Aktualny podział odpowiedzialności

Solo i samouczek korzystają z jednej sceny Gameplay. Menu przekazuje opcjonalny scenariusz. GameplaySession utrzymuje DeckManager, SeasonManager i ScoreManager. Sesja działa też bez Canvas, co sprawdza SoloCanResolveMovesAndScoreWithoutCanvas.

| Dawny obowiązek CartographerDesk lub ukrytego panelu | Właściciel |
|---|---|
| Uruchomienie widoków, nawigacja, przycisk główny i przełączanie okien | GameplayCoordinator |
| Karta, historia, ruiny, zasadzka i wybór kształtu | ExplorationView i CardOptionsView |
| Akcje i stan przycisków | TurnActionsView |
| Dopasowanie kamery, wejście i wyróżnienie ruin | MapViewport, MapInput i BoardAppearance |
| Zegar, postęp i monety | SeasonHeader, CoinCounter i BonusCoinSpin |
| Edykty, wyniki i podsumowania | EdictCard, ScoreBar, SeasonSummary, ScoreRow i SoloSummary |
| Lekcja i jej wskazówki | TutorialScenario i TutorialOverlay |
| Kolory i układ | DeskStyle i DeskLayout |

Usunięto GameplayBindings i adaptery starej prezentacji. Testy używają widocznych kontrolek i stanu sesji. Osobnej sceny samouczka nie było już w profilach ani w katalogu scen przed tym etapem.

## Hierarchia i zależności

- GameplaySession utrzymuje stan sesji. Board zawiera MapLayout, ShapePreview i ShapeSelector. Mapa powstaje po wyborze wariantu, więc koordynator pobiera GridManager dopiero po inicjalizacji planszy.
- GameplayCanvas zawiera GameplayDesk. GameplayCoordinator ma przypisane w Inspectorze referencje do talii, punktacji i podglądu. Jedyny Canvas obsługuje także domyślnie wyłączony TutorialOverlay. Osobne korzenie kamery, światła i EventSystem pozostają usługami sceny.
- W Assets/Prefabs/Desk prefab edyktu przechowuje układ. Instancje różnią się slotem, tekstem podglądu i pozycją. Przyciski dzielą styl DeskButton, a ich instancje przechowują pozycje i etykiety. Okna oraz nakładka mają wyłączone instancje w scenie i aktywne wzorce do edycji. Zmiany wspólne wprowadza się w Prefab Mode.
- Assets/Scripts/Presentation zawiera widoki. Zachowano przestrzeń nazw Scoring.UI ze względu na zgodność typów Unity. Kartografowie jest wspólnym zestawem uruchomieniowym. Widoki odczytują stan sesji, a kod reguł nie odwołuje się do widoków. TestsEditorMode korzysta z UnityEditor wyłącznie w edytorze. TestsPlayMode jest dołączany do kompilacji testowych przez UNITY_INCLUDE_TESTS. Oba zestawy zależą od Kartografowie.

## Archiwalna inwentaryzacja

Stan odniesienia z `0630780`. W scenie `Basic Single Player` obiekt `UI` zawiera widoczny stół i grupę „Powiązania logiki”. Grupa ma przezroczysty CanvasGroup, ale jej skrypty nadal obsługują zdarzenia. W `TutorialScene` analogiczne kontrolki są widoczne.

## Mapa zależności

| Obiekt i elementy podrzędne | Obecne wykorzystanie | Zamiennik lub warunek usunięcia |
|---|---|---|
| SeasonProgressBar, Background, Fill Area, Fill, Handle Slide Area, Handle | SeasonManager.Refresh ustawia Slider i kolor Fill. Pozostałe dzieci obsługują wygląd suwaka. | SeasonProgressView czyta SeasonProgress. Usunąć suwak i jego dekoracje po migracji samouczka. |
| SeasonProgressText, SeasonNameText | SeasonManager zapisuje czas i sezon. | SeasonHeaderView |
| DeckStack | DeckManager.CardStackParent przechowuje CurrentCard i RuinsCard. CartographerDesk przekazuje kliknięcia przez CardUI i przenosi monetę z karty. | DiscoveryCardView, RuinsIndicator i opcje sterowane danymi karty |
| DeckManager, Text (TMP) | Przycisk uruchamia DrawCard. DeckManager ustawia jego stan, napis i kolor. TutorialController i kroki sterują dostępnością. | Zachować logikę talii na osobnym obiekcie. DrawCardView i TutorialController korzystają ze wspólnego polecenia. |
| BottomLeftCornerNavBar, QuitButton, Text (TMP) | UnityEvent wywołuje MenuNavigation.LoadScene. | Widoczne MenuButton i obsługa powrotu do menu |
| EdictsPanel, TopSection, EDICT_A–D | Stałe etykiety slotów | LetterLabel w EdictCard |
| BottomSection, Score Card Panel A–D, Card Name, Description, Reference Image | EdictUI subskrybuje OnScoringRuleAdded. Obraz referencyjny jest dekoracją. | EdictCard i presenter odczytujący reguły ze ScoringContext |
| ScorePanel, SeasonScorePanel ×4, SeasonName, Scores, Edict_1–4 | ScoreUpdater śledzi OnScoreUpdated i odtwarza punkty przy włączeniu. | ScoreBarView oraz wiersze podsumowania |
| Total, Text (TMP) | ScoreManager.TotalScore wyświetla sumę i jest źródłem Canvas oraz fontu dla SoloSummary i stylu stołu. | GameSummaryDialog i styl współdzielony. Odłączyć referencje przed usunięciem. |
| coinTrack, Coin, instancje CoinFilled | CoinTrackerUI odbiera OnCoinAdded. Stół nadal pobiera z niego prefab animowanej monety. | CoinCounterView z własną referencją do prefabu i obsługą pojedynczego obrotu |

## Kanały i testy

- DeckManager → CardDrawEventSO → ShapePreview. TerrainSelectedEventSO i ShapeSelectedEventSO aktualizują wybór. ForceSingleSquareEventSO uruchamia tryb zastępczy. ShapeDrawnEventSO kończy rozpatrywanie i uruchamia naliczanie monet.
- SeasonEndEventSO synchronizuje talię i ScoreManager. Interfejs wyświetla wyniki ze ScoringContext. Sprawdzić kolejność subskrypcji przy ponownym wejściu do sceny.
- BindingTests korzysta ze ścieżek scen, kart i prefabów, nazw serializowanych pól oraz oczekuje czterech SeasonScorePanel. Po zmianie struktury zachować kontrolę liczby slotów i poprawności referencji.
- MenuAndCoinTests sprawdza Main, Settings, TutorialScene i Basic Single Player oraz nazwy TutorialButton, ContinueButton, SettingsButton, PlayButton, Akcja i Kształt N. GameplayTests ładuje scenę solo po nazwie.
- SeasonScenarios zależy od Akcja, Podsumowanie, Rozpocznij lato, SoloSummary, nazw assetów kart i kolejności talii. GameMode.Tutorial wyłącza tasowanie. Oddzielić konfigurację testową od trybu nauki. Asercje wyświetlanych tekstów traktować jako testy prezentacji.
- SoloResultTests weryfikuje polskie tytuły na granicach punktowych. Po lokalizacji zachować niezależną kontrolę progów i tekstów.
