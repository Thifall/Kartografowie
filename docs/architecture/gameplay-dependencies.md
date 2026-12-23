# Zależności prezentacji rozgrywki

Poniższy audyt opisuje stan historyczny. Obecnie `MainMenu` otwiera `Gameplay` w obu trybach. Obiekt `GameplaySession` zawiera DeckManager, SeasonManager i ScoreManager. DeckView, SeasonView i ScoreView łączą te komponenty ze starszymi kontrolkami. Test `SoloCanResolveMovesAndScoreWithoutCanvas` sprawdza niezależność rozgrywki od Canvas.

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
