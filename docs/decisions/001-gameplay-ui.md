# 001 — Interfejs rozgrywki

**Status decyzji — przyjęte.**

## Prezentacja

Zachowujemy układ „Stołu kartografa”. Edykty znajdują się po lewej, mapa 11 × 11 pośrodku, a talia i akcje po prawej. Nagłówek pokazuje czas sezonu i monety, dolny pasek wyniki. Docelowy styl łączy drewno, pergamin i malowane tereny z prostymi kwadratami kształtów i poziomym paskiem czasu. Na etapie I korzystamy z istniejących zasobów.

## Lokalizacja

Wybieramy oficjalny pakiet Unity Localization. Polski jest językiem domyślnym i pierwszym kompletnym językiem gry. Kolejne tłumaczenia można dodawać niezależnie od logiki. Zakres etapu I obejmuje instalację pakietu i migrację tekstów. Wersję pakietu dobieramy do edytora projektu i zapisujemy w plikach zależności Unity.

Proponowane kolekcje String Tables to `Common`, `Gameplay`, `Cards`, `Scoring` i `Tutorial`. Teksty z parametrami, np. czas i wynik, korzystają z pełnych szablonów. Odmianę nazw sezonów w przyciskach zapisujemy w tłumaczeniach. Logika przekazuje identyfikator sezonu i wartości liczbowe.

## Wspólna scena

Menu uruchamia rozgrywkę solo lub samouczek w jednej scenie `Gameplay`. Tryb sesji ustala konfigurację początkową, dostępne polecenia i wskazówki. Oba tryby korzystają z tych samych reguł i widoków. [Szczegóły scenariusza](../architecture/tutorial.md).

## Język projektu

Wszystkie własne elementy techniczne otrzymują angielskie nazwy. Zachowujemy nazwę własną `Kartografowie`. Treść polskiej wersji gry i dokumentacja dla zespołu pozostają po polsku. [Zakres migracji](../conventions/naming.md).

## Granice repozytorium

Wersjonujemy dokumentację tekstową. Makiety, nagrania rozgrywki, materiały promocyjne i raporty pozostają poza historią Git. Wybór lokalizacji przygotowuje projekt do dalszego rozwoju. Decyzja o publicznym wydaniu pozostaje otwarta.
