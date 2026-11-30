# BPP na Windowsie — instalator do testów

<p>
  <a href="https://bpp.iplweb.pl/"><img src="installer/assets/logo.png" alt="Bibliografia Publikacji Pracowników" height="72"></a>
  &nbsp;&nbsp;&nbsp;
  <a href="https://bpp.iplweb.pl/"><img src="installer/assets/logo-iplweb.png" alt="IPLweb" height="48"></a>
</p>

**Wypróbuj BPP (Bibliografię Publikacji Pracowników) na zwykłym komputerze
z Windowsem — jednym kliknięciem.** Instalator sam włącza WSL, stawia w nim
Dockera, pobiera obrazy BPP i uruchamia czystą instancję z kreatorem pierwszej
konfiguracji. Nie trzeba znać Linuksa, Dockera ani wiersza poleceń.

Więcej o BPP: **[bpp.iplweb.pl](https://bpp.iplweb.pl/)**

## ⚠️ To jest instalacja do TESTÓW, nie do pracy produkcyjnej

**Do czego służy:**
- obejrzenie i przetestowanie BPP przed decyzją o wdrożeniu,
- szkolenie, pokaz, sprawdzenie importu czy raportów na próbnych danych,
- testy na własnym komputerze, bez serwera i bez działu IT.

**Do czego się NIE nadaje:**
- **prawdziwa bibliografia uczelni** — dane nie mają kopii zapasowych,
  a **odinstalowanie lub instalacja nowszej wersji kasuje je bezpowrotnie**,
- serwer dla wielu użytkowników — BPP działa tylko wtedy, gdy ten komputer
  jest włączony, a BPP uruchomione z Menu Start,
- dostęp z internetu — certyfikat jest wystawiony lokalnie, a konfiguracja
  nastawiona na wygodę testów, nie na bezpieczeństwo.

Do pracy produkcyjnej służy instalacja na serwerze:
[bpp-deploy](https://github.com/iplweb/bpp-deploy) — szczegóły na
[bpp.iplweb.pl](https://bpp.iplweb.pl/).

Sam instalator jest też wczesną wersją: nie jest podpisany cyfrowo i nie
przeszedł jeszcze pełnych testów na Windowsie — problemy zgłaszaj w
[Issues](https://github.com/iplweb/bpp-wsl/issues).

## Pobieranie

**[⬇ Pobierz `BPP-Setup-0.5.0.exe` (najnowsza wersja, ok. 40 KB)](https://github.com/iplweb/bpp-wsl/releases/download/v0.5.0/BPP-Setup-0.5.0.exe)**

Opis i wszystkie pliki najnowszego wydania:
[Releases → latest](https://github.com/iplweb/bpp-wsl/releases/latest),
starsze wersje: [Releases](https://github.com/iplweb/bpp-wsl/releases).

`BPP-Setup-<wersja>.exe` to mały plik (kilkadziesiąt KB). Resztę pobiera sam z tego
samego wydania: program `BPP-<wersja>.exe` (~50 MB) i dystrybucję WSL
`bpp-rootfs-<wersja>.tar.gz` (~170 MB). Sprawdza przy tym sumy kontrolne
SHA-256 wbudowane w instalator.

**Sieć blokuje GitHub?** Pobierz na innym komputerze wszystkie trzy pliki
wydania (`BPP-Setup-…`, `BPP-…`, `bpp-rootfs-…`), połóż je w jednym folderze
i uruchom `BPP-Setup-<wersja>.exe` z tego folderu. Instalator użyje plików
z folderu zamiast je pobierać (sumy kontrolne sprawdza tak samo).

[Polityka prywatności / Privacy policy](PRIVACY.md)

## Wymagania

- Windows 10 22H2 lub Windows 11, **64-bitowy (x64)** — komputery ARM nie są obsługiwane,
- zalecane **8 GB RAM** i **8 GB wolnego miejsca** na dysku. Przy mniejszej ilości
  instalator pokaże ostrzeżenie z przyciskiem **Zainstaluj mimo to**. BPP
  może wtedy działać wolno albo zatrzymać się, gdy zabraknie pamięci lub
  miejsca,
- internet (instalator pobiera ok. 800 MB) — bez serwera proxy,
- wolny port **8443**,
- hasło administratora **tylko wtedy**, gdy trzeba włączyć WSL albo otworzyć
  BPP dla innych komputerów w sieci. Resztę robi zwykły użytkownik.

## Instalacja krok po kroku

1. Pobierz `BPP-Setup-<wersja>.exe` i kliknij go dwukrotnie. Przeczytaj
   licencję MIT oprogramowania BPP i zaznacz jej akceptację (BPP jest
   dostarczane „tak jak jest”, bez gwarancji i bez odpowiedzialności autora).
2. Jeśli Windows pokaże niebieskie okno **„System Windows ochronił ten
   komputer”**, kliknij **Więcej informacji → Uruchom mimo to**. (Pojawia się,
   bo program nie jest jeszcze podpisany.)
3. Kliknij **Zainstaluj**. Instalator pokaże listę pięciu etapów (włączenie
   WSL, aktualizacja WSL, pobranie dystrybucji BPP, instalacja BPP, pierwszy
   start BPP — tworzenie bazy danych od zera i uruchamianie usług) z zaznaczonym bieżącym etapem i paski postępu. Przycisk
   **Pokaż terminal** rozwija czarne okno terminala, w którym widać, co się
   dzieje (także logi usług BPP przy pierwszym starcie); **Ukryj terminal**
   chowa je z powrotem.
   Zanim Windows pokaże własne okno (zgoda administratora, czarne okno
   konsoli), instalator zawsze najpierw mówi, co się zaraz stanie, i czeka na
   **OK**.
4. **Jeśli WSL nie jest włączony**, po **OK** Windows poprosi o zgodę
   administratora (okno UAC z wydawcą *Microsoft Windows*). Postęp włączania
   widać w czarnym oknie konsoli. Potem instalator poprosi o **restart
   komputera**; po ponownym zalogowaniu sam pokaże okno „Witaj w kolejnym
   etapie instalacji BPP” — kliknij w nim **OK**, żeby kontynuować.
5. **Jeśli WSL wymaga aktualizacji** (Windows mówi wtedy „wsl --update”),
   instalator zrobi ją sam — po **OK** w oknie konsoli widać pobieranie, może
   też pojawić się okno administratora. Nie zamykaj tego okna konsoli.
6. Pobieranie obrazów trwa od kilku do kilkunastu minut, zależnie od łącza.
7. Na koniec instalator zapowie, a Windows zapyta o zgodę na **regułę zapory** — zgódź się,
   jeśli BPP ma być widoczne z innych komputerów w sieci. Odmowa nie psuje
   instalacji: BPP będzie wtedy dostępne tylko na tym komputerze.
8. Instalator czeka, aż wstaną wszystkie usługi, i dopiero wtedy pokazuje
   „Gotowe” z klikalnym adresem. Kliknij adres albo **Otwórz BPP**. Ikonka BPP
   jest już wtedy w zasobniku.

Instalację można w każdej chwili przerwać przyciskiem **Anuluj** lub
krzyżykiem i dokończyć później, uruchamiając instalator ponownie.

## Pierwsze uruchomienie

Przeglądarka otworzy `https://localhost:8443/`. Jeśli podczas instalacji
zgodziłeś się w oknie Windows „Ostrzeżenie o zabezpieczeniach” na dodanie
certyfikatu „BPP localhost CA”, Edge i Chrome otworzą stronę bez ostrzeżeń.

Jeśli odmówiłeś, zobaczysz ostrzeżenie o certyfikacie — to normalne, bo
certyfikat jest wystawiony lokalnie. Kliknij **Zaawansowane → Przejdź do
localhost** albo dodaj certyfikat później: menu ikonki BPP → **Dodaj
certyfikat BPP**.

Pojawi się **kreator konfiguracji BPP**. Najpierw załóż konto administratora.
Potem kreator zapyta, czy **utworzyć dane demonstracyjne** — do wyboru jest
motyw (np. polska uczelnia, świat Stanisława Lema, świat Wiedźmina), a postęp
generowania widać na ekranie; z danymi demo uczelnia już jest i kreator kończy
się po generowaniu. Bez nich kreator poprosi o dane Twojej uczelni. Zrób to
od razu — dopóki konta administratora nie ma, kreator może otworzyć każdy
w sieci lokalnej.

Z innych komputerów w sieci BPP jest dostępne pod `https://<nazwa-tego-komputera>.local:8443/`
(np. `https://winbpp.local:8443/`) albo `https://<adres-IP-tego-komputera>:8443/`. Nazwa działa, gdy
składa się z liter bez polskich znaków, cyfr i myślników; w przeciwnym razie zostaje adres IP.

## Codzienne używanie

BPP domyślnie **startuje samo** po zalogowaniu do Windows (pole **Uruchamiaj
BPP po zalogowaniu do Windows** w instalatorze jest zaznaczone). Działa wtedy w
tle, zajmuje kilka GB pamięci RAM i może okresowo spowalniać komputer:
autostart wyłączysz w menu ikonki, a samo BPP zatrzymasz pozycją **Zatrzymaj**. Bez autostartu uruchamiasz BPP
skrótem **BPP** w Menu Start. Po uruchomieniu w zasobniku (obok zegara) pojawia się ikonka z menu:

| Pozycja | Co robi |
|---|---|
| **Dystrybucja WSL / Docker / Usługi / Strona** | cztery linie stanu z kolorową kropką (zielona — działa, żółta — uruchamia się, czerwona — problem), odświeżane co 20 sekund; kliknięcie otwiera logi |
| **Otwórz BPP** | otwiera BPP w przeglądarce |
| **Pokaż logi** | pokazuje dziennik — przydatny przy zgłaszaniu problemów; **Zapisz do pliku…** zapisuje go jako plik tekstowy |
| **Terminal** | otwiera konsolę Linuksa (root) w dystrybucji BPP, w katalogu `/opt/bpp` — do ręcznych napraw (`bpp-ctl compose ps` itd.) |
| **Udostępnij w sieci lokalnej…** | dodaje regułę zapory, gdy wcześniej jej odmówiono |
| **Uruchamiaj po zalogowaniu do Windows** | włącza i wyłącza start BPP razem z Windowsem (dla tego użytkownika) |
| **Uruchom ponownie** | uruchamia jeszcze raz usługi BPP — gdy któraś linia stanu jest czerwona |
| **Zatrzymaj** | wyłącza BPP i zwalnia pamięć |
| **Odinstaluj** | usuwa BPP razem z danymi |

Kropka w rogu samej ikonki pokazuje stan ogólny (najgorszą z czterech linii),
a dymek po najechaniu myszą — co nie działa.

## Odinstalowanie

Menu ikonki → **Odinstaluj** albo **Ustawienia → Aplikacje → BPP**. Program
pyta dwa razy, bo usuwa dane. Na koniec Windows może poprosić o zgodę
administratora dla aplikacji „Network Command Shell” (systemowy `netsh`) — to
usunięcie reguły zapory dodanej przy instalacji; program uprzedza o tym
komunikatem.
**Wszystkie dane testowe zostaną usunięte bezpowrotnie.** Instalacja nowszej
wersji również zaczyna od czystej bazy.

Inne dystrybucje WSL na tym koncie (Ubuntu, Fedora itd.) pozostają nietknięte:
program zatrzymuje i usuwa wyłącznie dystrybucję `BPP`, którą sam założył
w folderze `%LOCALAPPDATA%\BPP\wsl`. Jeśli masz własną dystrybucję o nazwie
`BPP` w innym miejscu, instalator jej nie ruszy — poprosi o zmianę jej nazwy
albo o samodzielne usunięcie.

## Gdy coś nie działa

- **„Port 8443 jest zajęty”** — instalator podpowie, co go używa; jeśli to
  stare BPP, kliknij **Zatrzymaj BPP**.
- **Za mało pamięci/miejsca** — instalator powie, czego brakuje, i pokaże
  przycisk **Zainstaluj mimo to** (BPP może wtedy działać wolno albo zatrzymać
  się z braku pamięci lub miejsca).
- **Usługi BPP nie wstały** („Konfiguracja BPP nie powiodła się”) — kliknij
  **Spróbuj ponownie**. Obrazy, które już się pobrały, nie są pobierane drugi
  raz, więc ponowienie po udanym pobieraniu tylko uruchamia usługi.

### Wysłanie diagnostyki do IPLweb

Na stronie błędu instalatora, w menu ikonki BPP i w oknie logów jest
**Wyślij diagnostykę do IPLweb…**. Program zapisuje na Pulpicie plik
`BPP-diagnostyka-<data>.zip` (logi programu i usług BPP, stan kontenerów,
informacje o komputerze i WSL — **bez haseł**), pokazuje go w Eksploratorze
i otwiera gotową wiadomość do **support@iplweb.pl**. Dołącz plik do
wiadomości i kliknij Wyślij. Jeśli używasz poczty w przeglądarce, wyślij
ten plik na support@iplweb.pl samodzielnie.

### Ręczna obsługa usług

W Wierszu polecenia (cmd) lub PowerShellu:

| Polecenie | Co robi |
|---|---|
| `wsl -d BPP bpp-ctl start` | uruchamia usługi BPP (bez pobierania obrazów) |
| `wsl -d BPP bpp-ctl compose ps` | stan usług |
| `wsl -d BPP bpp-ctl compose logs workerserver` | logi jednej usługi (`appserver`, `workerserver`, `webserver`, `dbserver`, …) |
| `wsl -d BPP bpp-ctl compose up -d` | `docker compose up -d` tego stosu |
| `wsl -d BPP bpp-ctl compose restart workerserver` | restart jednej usługi |
| `wsl -d BPP bpp-ctl diag` | pełny raport diagnostyczny (ten sam, który trafia do ZIP-a) |
| `wsl -d BPP bpp-ctl stop` | zatrzymuje usługi |

Po ręcznym uruchomieniu usług w trakcie instalacji kliknij w instalatorze
**Spróbuj ponownie** — dokończy instalację (skrót w Menu Start, zapora).

## Jak to działa w środku

W WSL powstaje osobna dystrybucja `BPP` (Debian + Docker CE) tylko dla Twojego
konta. Działa w niej 7 kontenerów BPP (aplikacja, baza PostgreSQL, Redis,
zadania w tle, nginx z lokalnym certyfikatem). Program `BPP.exe` w zasobniku
uruchamia i zatrzymuje dystrybucję oraz przekazuje ruch z sieci lokalnej na
port 8443. Szczegóły:
[specyfikacja](docs/superpowers/specs/2026-10-18-bpp-wsl-design.md).

---

# Dla programistów

## Jak zbudować

Budowanie działa na macOS i Linuksie (Windows nie jest potrzebny).

```bash
brew install dotnet            # .NET SDK 10
# Docker z możliwością budowania linux/amd64 (na Apple Silicon: emulacja)
build/build.sh <BPP_IMAGE_TAG> <wersja>
# np.
build/build.sh 202609.1402 0.1.0
# -> dist/BPP-Setup-0.1.0.exe, dist/BPP-0.1.0.exe, dist/bpp-rootfs-0.1.0.tar.gz, dist/SHA256SUMS.txt
```

Wersja ma postać `N.N.N`, opcjonalnie z sufiksem (`0.1.0-rc1`); część
numeryczna trafia do `-p:Version` obu programów, więc instalator i wpis
w „Aplikacje” pokazują właściwą wersję.

Wydanie składa się z trzech plików, powiązanych łańcuchem sum SHA-256:

| Plik | Co to jest |
|---|---|
| `BPP-Setup-<wersja>.exe` | mini instalator, .NET Framework 4.8 (wbudowany w Windows 10/11), kilkadziesiąt KB. Pobiera `BPP-<wersja>.exe`, sprawdza jego wkompilowaną sumę SHA-256 i uruchamia go z `--setup` |
| `BPP-<wersja>.exe` | jeden program: tray **i** instalator (`--setup`), .NET 10, samodzielny, jeden plik. Ma wkompilowany adres i sumę rootfs. Pobiera rootfs po sprawdzeniu wymagań i działającego WSL, ze wznawianiem przerwanego pobierania |
| `bpp-rootfs-<wersja>.tar.gz` | rootfs dystrybucji WSL (Debian + Docker) |

Skrypt: (1) buduje rootfs, (2) publikuje `BPP.exe` z adresem
`https://github.com/<BPP_GITHUB_REPO>/releases/download/v<wersja>/…` i sumą
rootfs (i podpisuje go, jeśli włączone), (3) buduje mini instalator z adresem
i sumą `BPP-<wersja>.exe` (i podpisuje), (4) zapisuje `SHA256SUMS.txt`.
`BPP_GITHUB_REPO` domyślnie to `iplweb/bpp-wsl`. Wszystkie trzy pliki muszą
trafić do wydania `v<wersja>` w tym repo, inaczej mini instalator nie ma skąd
pobrać reszty.

Test bez wydania na GitHubie: połóż obok siebie trzy pliki z `dist/` i
uruchom `BPP-Setup-<wersja>.exe` (pliki obok mini instalatora mają
pierwszeństwo przed pobieraniem). Sam program uruchomisz też bezpośrednio:
`BPP-<wersja>.exe --setup --rootfs <plik.tar.gz>`.

Jeśli `DOTNET_ROOT` nie jest ustawione, a istnieje
`/opt/homebrew/opt/dotnet/libexec`, skrypt użyje go automatycznie.

### Jak wybrać tag obrazów BPP

Tag jest wymagany i przypinany w instalatorze (brak domyślnego `latest`).
Najnowsze tagi z Docker Hub:

```bash
curl -s "https://hub.docker.com/v2/repositories/iplweb/bpp_appserver/tags?page_size=20&ordering=last_updated" \
  | jq -r '.results[].name'
```

Wybierz tag w formacie `RRRRMM.NNNN` (np. `202609.1402`), nie `latest`.

### Testy

```bash
build/test-distro.sh                         # testy bats dystrybucji
bash distro/tests/rootfs-smoke.sh            # smoke obrazu rootfs
export DOTNET_ROOT=/opt/homebrew/opt/dotnet/libexec
dotnet test installer
```

Pełny test end-to-end instalatora wymaga prawdziwego Windowsa x64 —
patrz `docs/windows-checklist.md`.

## Podpisywanie kodu (opcjonalne)

Domyślnie wyłączone. Włącza podpis `dist/BPP-<wersja>.exe` i
`dist/BPP-Setup-<wersja>.exe` przez [jsign](https://github.com/ebourg/jsign)
(uruchamiany w kontenerze, jar przypięty po wersji i SHA-256). `BPP.exe` jest
podpisywany **przed** policzeniem jego sumy SHA-256, wkompilowanej w mini
instalator:

```bash
export BPP_SIGN=1
export BPP_SIGN_KEYSTORE=/ścieżka/do/cert.pfx   # lub URL PKCS#11
export BPP_SIGN_STOREPASS=...
export BPP_SIGN_ALIAS=...
export BPP_SIGN_STORETYPE=PKCS12                # domyślnie PKCS12
build/build.sh 202609.1402 0.1.0
```

Azure Trusted Signing zamiast keystore: `BPP_SIGN_AZURE_ENDPOINT`,
`BPP_SIGN_AZURE_ACCOUNT`, `BPP_SIGN_AZURE_PROFILE`, `BPP_SIGN_AZURE_TOKEN`.
Przy `BPP_SIGN=1` bez wymaganych zmiennych build kończy się błędem.
Podpisać można też gotowy plik ręcznie: `build/sign.sh dist/BPP-Setup-0.1.0.exe`.
(Podpisywanie nie zostało jeszcze przetestowane — brak certyfikatu.)

## Publikacja wydania

Wydania buduje GitHub Actions (`.github/workflows/release.yml`, runner
`ubuntu-latest`): testy, `build/build.sh`, potem trzy pliki wydania
i `SHA256SUMS.txt` trafiają do Releases. Wydanie o wersji `N.N.N` nie jest
oznaczane jako *pre-release* (GitHub pomija takie w `releases/latest`),
a workflow sam poprawia w tym README link „Pobierz” (wiersz zaczynający się
od `**[⬇ Pobierz`) na `BPP-Setup-<wersja>.exe` nowego wydania i wypycha tę
zmianę na gałąź domyślną. Wersja z sufiksem (`0.3.0-rc1`) wychodzi jako
*pre-release* i linku nie zmienia. Szkic (opcja
„szkic”) nie udostępnia plików publicznie, więc mini instalator ze szkicu
niczego nie pobierze. Do testów kładź pliki obok siebie (patrz wyżej).

```bash
git tag v0.1.1 && git push origin v0.1.1      # tag obrazów ze zmiennej repo BPP_IMAGE_TAG
gh variable set BPP_IMAGE_TAG --body 202609.1402   # zmiana tagu obrazów BPP
```

Albo ręcznie: **Actions → release → Run workflow** (wersja, opcjonalnie tag
obrazów, opcja „szkic” do testów).

Istniejącego wydania nie buduje się ponownie: workflow kończy się błędem, gdy
wydanie `v<wersja>` już jest. Ponowny build dałby pliki o innych sumach
SHA-256 niż te wkompilowane w rozdane już `BPP-Setup-<wersja>.exe`. Poprawka
= nowy numer wersji.

## Uwagi bezpieczeństwa

- **BPP nasłuchuje na wszystkich interfejsach, także w sieciach publicznych**,
  dopóki działa (reguła zapory obejmuje profile Prywatny, Domena i Publiczny).
  To świadomy wybór (R9), nie przeoczenie. Bez reguły zapory (odmowa UAC)
  BPP jest dostępne tylko lokalnie.
- Reguła zapory jest **osobna dla każdego konta Windows**: nazywa się
  `BPP (8443) <8 znaków hex>`, gdzie sufiks to pierwsze 8 cyfr SHA-256
  z SID-u użytkownika, który instaluje (liczony w procesie bez uprawnień
  administratora). Odinstalowanie BPP z jednego konta nie usuwa reguły
  drugiego konta na tym samym komputerze.
- Kreator `/setup` jest osiągalny z sieci lokalnej, **dopóki nie powstanie
  konto administratora** — pierwszy, kto go otworzy, ustawia hasło admina.
  Załóż konto od razu po instalacji.
- Certyfikat TLS serwera (ważny 825 dni, odnawiany sam przy starcie BPP na
  30 dni przed końcem) wystawia **lokalne CA „BPP localhost CA”**, tworzone
  raz w dystrybucji (ważne 10 lat). Instalator dodaje to CA do zaufanych
  głównych urzędów certyfikacji **bieżącego konta Windows** (nie całego
  komputera, bez uprawnień administratora) — Windows pyta o zgodę własnym
  oknem. Odinstalowanie usuwa certyfikat (Windows znów pyta o zgodę).
- Klucz prywatny CA leży w dystrybucji (`/opt/bpp/state/ca/ca.key`, tryb
  0600, poza katalogiem montowanym do nginx). CA ma krytyczne ograniczenie
  nazw: z nazw DNS tylko `localhost` i nazwa tego komputera w `.local`
  (adresy IPv4 dowolne), więc nie da się nim wystawić zaufanego certyfikatu
  dla prawdziwej domeny. Po zmianie nazwy komputera CA powstaje od nowa
  i trzeba je dodać ponownie (menu ikonki). Aplikacja Windows
  sprawdza to ograniczenie przed dodaniem certyfikatu.
- Inne komputery w LAN nadal zobaczą ostrzeżenie o certyfikacie — ufa mu
  tylko konto, na którym zainstalowano BPP. Certyfikat CA można pobrać
  poleceniem `wsl -d BPP -u root -- bpp-ctl ca-cert`.
- HSTS jest wyłączony celowo (nginx nie wysyła nagłówka i usuwa ten
  z aplikacji), żeby samopodpisany certyfikat nie blokował przeglądarki
  „na stałe”.
- To wersja testowa: dane żyją w dysku dystrybucji `BPP`; „Odinstaluj”
  usuwa je bezpowrotnie.

## CI

`.github/workflows/build.yml` (runner `windows-latest`, przy każdym pushu
i PR): `dotnet test`, `dotnet build -c Release`, publish `BPP.exe` i smoke —
`BPP.exe --bogus` musi zakończyć się kodem 2 bez UI. Dystrybucja Linuksa nie
jest budowana w tym workflow — robi to `release.yml` (wyżej).

Lista kontrolna ręcznego testu na Windowsie: [docs/windows-checklist.md](docs/windows-checklist.md).

## Licencja

Instalator (to repozytorium): [MIT](LICENSE) — polskie tłumaczenie w
[LICENSE-PL.txt](LICENSE-PL.txt). Oprogramowanie BPP ma własną licencję MIT,
którą instalator pokazuje do akceptacji przed instalacją
([installer/assets/LICENSE-BPP.txt](installer/assets/LICENSE-BPP.txt)).
