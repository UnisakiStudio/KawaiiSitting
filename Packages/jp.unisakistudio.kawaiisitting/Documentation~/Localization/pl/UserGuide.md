# Kawaii Sitting

3.0.0 · Przed wydaniem

Wybierz jedną z 26 póz do VRChat. Zestawy żeński i męski zawierają po 3 pozy na krześle i 6 na podłodze. Oba zestawy mają 8 wspólnych póz do leżenia i ukłonów.

- [Strona produktu w BOOTH](https://yunisaki.booth.pm/items/3611536)
- [Historia zmian](CHANGELOG.md)

## Aktualizacja ze starszej wersji

1. Zapisz bieżącą scenę, utwórz kopię zapasową całego projektu Unity i pracuj na kopii.
2. Jeśli poprzednią wersję zainstalowano bezpośrednio na awatarze, na razie zachowaj stare ustawienia. Pozostaw prefab integracyjny na miejscu.
3. Jeśli używasz Kawaii Posing, najpierw zaktualizuj je do wersji 3.2.1 lub nowszej przez ALCOM lub VCC.
4. Zaimportuj instalator zgodnie z poniższą instrukcją. W oknie „Migracja z poprzedniej wersji” sprawdź nazwę produktu oraz folder docelowy danych awatara, jeśli takie dane istnieją. Wykrycie dodanych lub zmienionych plików zatrzymuje migrację.
5. Tylko za twoją zgodą instalator przeniesie folder `UserGeneratedData`, jeśli istnieje, do `Assets/UniSakiStudio/KawaiiSitting_UserGeneratedData`, aby zachować dane. Następnie przeniesie stary folder `Assets/UniSakiStudio/KawaiiSitting` i plik `KawaiiSitting.meta` do Kosza i doda nową wersję. Anulowanie pozostawi stare dane bez zmian.

Prefab integracyjny i jego następca mają ten sam GUID. Odwołania mogą tymczasowo nie działać. Nie nadpisuj scen ani prefabów do czasu zakończenia instalacji i przywrócenia pierwotnego rozmieszczenia oraz odwołań. Nie dodawaj ponownie już umieszczonego prefabu.

**Po bezpośredniej instalacji starej wersji** zainstaluj nowy pakiet, kliknij awatar prawym przyciskiem myszy w Hierarchy i wybierz “Unisaki Studio” → “Dodaj Kawaii Sitting (żeński)” lub “Dodaj Kawaii Sitting (męski)”. Przed budowaniem wstępnym sprawdź wyświetlone ustawienia i potwierdź ich usunięcie. Anulowanie zatrzyma dodawanie narzędzia do awatara.

Operacja dotyczy starych ustawień warstwy Base, menu i parametrów. Do awatara zostaną przypisane kopie potrzebnych menu i parametrów. Pliki źródłowe pozostaną bez zmian.

Jeśli nowe narzędzie już dodano, stare ustawienia można usunąć w oknie Inspector awatara lub Kawaii Sitting. Jeśli korzystają z nich również inne produkty, postępuj zgodnie z instrukcjami na ekranie i nie usuwaj wszystkiego naraz.

## Instalacja

1. Rozpakuj zakupiony plik ZIP i zaimportuj `可愛い座りツール.unitypackage` do Unity. Skonfiguruj licencję i pakiety zgodnie z instrukcjami.
2. Kliknij awatar prawym przyciskiem myszy w oknie Hierarchy i w menu “Unisaki Studio” wybierz “Dodaj Kawaii Sitting (żeński)” lub “Dodaj Kawaii Sitting (męski)”. Przed przesłaniem awatara sprawdź podgląd póz w oknie Inspector.

Aktualizuj ten produkt i Unisaki Posing System jednocześnie w ALCOM lub VCC.

Unisaki Posing System `^3.3.4`

Wymagane są Unity 2022.3, VRChat Avatars SDK 3.10.4 lub nowszy, Modular Avatar 1.x w wersji co najmniej 1.16.2 i NDMF 1.x w wersji co najmniej 1.14.8. Zaktualizuj potrzebne pakiety razem w VCC lub ALCOM.

## Podstawowe sterowanie w grze

W menu Expressions wybierz po jednej pozie do siedzenia na krześle, na podłodze i do leżenia. Zmieniaj wysokość głowy, aby je przełączać. Działają też krzesła bez akcji Sit.

| Menu | Pozy |
| --- | --- |
| [Krzesło] kobieta | Zwykły siad · Noga na nogę · Klęk prosty |
| [Podłoga] kobieta | Po turecku · Siad na piętach · Nogi w przód · Kolana do piersi · Jedno kolano w górę · Siad W |
| [Krzesło] mężczyzna | Zwykły siad · Noga na nogę · Klęk prosty |
| [Podłoga] mężczyzna | Po turecku · Siad na piętach · Nogi w przód · Kolana do piersi · Jedno kolano w górę · Skrzyżowane kostki |
| Pozy do snu | Pokłon do ziemi · Ukłon w klęku · Na plecach · Leżąc, noga na nogę · Na rozgwiazdę · Na brzuchu · Poduszka z prawej ręki · Poduszka z lewej ręki |

Przełączając blokady głowy, ramion i stóp, wybierasz, które części ciała mają podążać za śledzeniem. Po włączeniu „Blokuj stopy” możesz poruszać głową, a dolna część ciała zachowuje pozę. Jeśli chcesz odbijać pozę w poziomie lub zmieniać jej wysokość, włącz wcześniej odpowiednie funkcje w Unity.

## Gdzie zmieniać ustawienia

| Karta | Główne ustawienia |
| --- | --- |
| Funkcje | Dodawanie pozycji do menu w grze, tryb zdjęć, oddech, obrazy ikon, sprawdzanie zużycia parametrów |
| Pozy | Używane pozy, wyszukiwanie, dodawanie, zmiana kolejności, podgląd, dostosowywanie animacji |
| Konfiguracja awatara | Korekcja ciała, importowanie oryginalnej postawy i własnych ruchów, presety |

Przed przesłaniem awatara włącz potrzebne funkcje. Przy pozycjach z przyciskiem „Otwórz ustawienia” można wyświetlić poniżej szczegółowe ustawienia.

## Język interfejsu i dokumentacja offline

Wybierz język w polu „Language / 言語” u góry Inspectora. Jeden wybór obejmuje Inspector i generowane menu VRChat. Aby zmienić język w grze, prześlij awatara ponownie.

Jeżeli nie wybrano języka, używany jest język komputera, a dla nieobsługiwanego języka — angielski. Obsługiwane są Windows, macOS i Linux. Ostatni wybór jest zapisywany w EditorPrefs i używany także w innych projektach tego samego użytkownika systemu na tym komputerze. Wszystkie narzędzia do pozowania i awatary używają tego samego języka. Zmiana w Inspectorze dowolnego narzędzia aktualizuje wspólne ustawienie; wybory języka poszczególnych awatarów są ignorowane. Nie jest synchronizowany z innymi komputerami. Sposób przechowywania licencji nie zmienia się. Przycisk języka pojawia się tylko przy pierwszym potwierdzeniu instalacji, gdy nie zapisano języka. Późniejszych zmian dokonuje się w Inspectorze.

[🌐](../index.html)

## Sprawdzanie i dostosowywanie póz

Przycisk „Podgląd” przy każdej pozie na karcie „Pozy” pokazuje postawę w Scene. Po otwarciu „Dostosowywanie animacji” można podczas podglądu dopasować kierunek ciała i stawy, a następnie zapisać wynik.

Na karcie „Pozy” można też wyszukiwać nazwy póz, dodawać wiele animacji naraz i zmieniać kolejność. Niepotrzebne pozy wyłącz lub usuń.

Szybki podgląd nie uruchamia procesu budowania MA i NDMF, dlatego stan końcowy, razem ze strojami i innymi mechanizmami, sprawdź także po zbudowaniu awatara.

### Dopasowanie do budowy ciała

Można użyć dołączonej automatycznej korekcji kończyn, ale nie każda poza wymaga IK. Włącz automatyczną korekcję kończyn w oknie dostosowania animacji przełącza całą funkcję, a Włącz IK tej pozy — pojedynczą pozę.

Wypal IK do korekcji zapisuje bieżący wynik automatyczny w nowej animacji korekcji i wyłącza IK docelowej pozy. Następnie można dopracować ją ręcznie. Funkcja jest dostępna, gdy korekcja ogólna i danej pozy są aktywne i istnieją odpowiednie ustawienia IK.

### Obrazy ikon póz

Po włączeniu „Generuj ikony poz” na karcie „Funkcje” pozycje menu w grze otrzymują obrazy póz. Budowanie trwa dłużej o czas potrzebny na wygenerowanie obrazów. Aby ograniczyć rozmiar, włącz „Zmniejsz rozmiar ikon”. Na platformie Android ikony póz nie są generowane.

### Wysokość stóp i wysokość ziemi

Pozycje włączone w Unity w „Funkcje > Funkcje menu” są dodawane do menu „Ustawienia” w VRChat.

- **Wysokość stóp**: zmienia wysokość po stronie stóp, zachowując położenie głowy. Przydaje się, gdy stopy zapadają się w podłogę lub unoszą nad nią albo gdy chcesz dopasować wysokość do drugiej osoby.
- **Wysokość ziemi**: przesuwa całe ciało razem z głową w górę i w dół. 50% to pierwotna wysokość, 0% to 3m niżej, a 100% to 3m wyżej. Aby wrócić do stanu wyjściowego, ustaw wartość w pobliżu 50%.

### Tryb zdjęć

Możesz przesunąć własnego awatara w miejsce, w którym go widzisz, ustawić jego kierunek i robić zdjęcia.

1. W Unity włącz „Funkcje > Funkcje menu > Tryb zdjęć”.
2. W VRChat otwórz „Tryb zdjęć” i wybierz pozę w „Wybierz pozę”.
3. Suwakiem „Odległość” przesuń awatara do przodu, maksymalnie o 3m. Gdy odległość jest większa od 0, awatar zwraca się w twoją stronę.
4. Obróć go suwakiem „Kierunek”, a po ustaleniu pozycji włącz w razie potrzeby „Blokuj stopy”. Na początku stopy nie są blokowane automatycznie, więc przed zablokowaniem można dopasować pozycję.
5. Po zakończeniu zdjęć naciśnij „Zakończ zdjęcia”. Odległość i kierunek wracają do wartości początkowych, a blokada stóp zostaje zwolniona.

Jeśli do menu dodano „Bez gestów”, kształt dłoni można przełączać także w trybie zdjęć.

Jeśli zmieniasz położenie i kierunek tylko na własnym ekranie, tryb zdjęć nie używa synchronizowanych parametrów. Aby inne osoby widziały to samo położenie i kierunek, włącz w Unity „Funkcje > Udogodnienia > Synchronizuj tryb zdjęć”.

Jeśli głowa własnego awatara znika z bliska i utrudnia robienie zdjęć, włącz „Pokazuj głowę w trybie zdjęć”. Ustawienie działa na twoim ekranie podczas zdjęć, a po ich zakończeniu wraca zwykły sposób wyświetlania.

### Odbicie i Bez gestów

- **Odbicie**: włącz „Funkcje > Funkcje menu > Odbicie”, a potem przełączaj strony pozy w menu VRChat.
- **Bez gestów**: włącz „Funkcje > Funkcje menu > Bez gestów”. Po włączeniu tej opcji w VRChat ułożenie palców ustawione w pozie jest zachowywane także wtedy, gdy ściskasz kontrolery.

### Ograniczanie deformacji pozy przy obrocie głowy

Włącz „Funkcje > Udogodnienia > Ogranicz deformację pozy przy obrocie głowy”. Używaj tej opcji, gdy po zwolnieniu blokady głowy postawa ciała się deformuje, ponieważ kierunek głowy różni się od oryginalnej pozy.

## Budowanie wstępne

„Aktualizuj budowanie wstępne” zapisuje wygenerowane menu i animacje, dzięki czemu podczas budowania awatara można je wykorzystać ponownie i przyspieszyć cały proces. Bez budowania wstępnego potrzebne dane są generowane podczas zwykłego budowania.

Po zmianie póz lub funkcji zajrzyj do sekcji „Sprawdź ustawienia” w Inspectorze i, jeśli korzystasz z budowania wstępnego, zaktualizuj je. Ukrycie ostrzeżenia nie aktualizuje wygenerowanych danych.

## Uwagi dotyczące używania

- Blokada poz podczas pełnego śledzenia ciała nie jest obsługiwana.
- Budowa ciała, ubrania i modyfikacje awatara mogą wymagać dodatkowej korekcji.
- Szczególne warstwy Base i inne mechanizmy zmiany poz nie zawsze łączą się zgodnie z oczekiwaniami. Gdy blokada nie działa, sprawdź „Konfiguracja awatara > Połącz blokady śledzenia z innymi narzędziami”.
- Ruch i obrót trybu zdjęć oraz wysokość ziemi korygują też standardowe i własne ruchy bez wybranej pozy. Sprawdź punkt widzenia i zachowanie zastąpionych standardowych ruchów w samym VRChat.
- Wyłącz kołysanie w spoczynku VRChat dotyczy standardowego ruchu spoczynkowego. Nie zatrzymuje wszelkiego kołysania wynikającego z innych przyczyn.

Zgłaszając błąd, podaj wersje tego produktu i Unisaki Posing System, Unity, VRChat SDK, Modular Avatar i NDMF, używany awatar, kroki odtworzenia i treść błędu Console.

[https://help.unisakistudio.jp/](https://help.unisakistudio.jp/)

## Warunki użytkowania

Z produktu można korzystać po zaakceptowaniu warunków użytkowania przygotowanych na podstawie licencji VN3.

- [日本語 · PDF](../../../Documents/%E5%8F%AF%E6%84%9B%E3%81%84%E5%BA%A7%E3%82%8A%E3%83%84%E3%83%BC%E3%83%AB%E5%88%A9%E7%94%A8%E8%A6%8F%E7%B4%84%EF%BC%88%E6%97%A5%E6%9C%AC%E8%AA%9E%E7%89%88%EF%BC%89.pdf)
- [English · PDF](../../../Documents/KawaiiSettingTermsOfUse%28English%29.pdf)
