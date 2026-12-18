# Kawaii Sitting

3.0.0 · Dosud nevydáno

Vyberte si z 26 póz pro VRChat. Ženská i mužská sada obsahují po 3 pózách na židli a 6 na podlaze. Sdílejí dalších 8 póz pro ležení a úklony.

- [Stránka produktu na BOOTH](https://yunisaki.booth.pm/items/3611536)
- [Historie změn](CHANGELOG.md)

## Aktualizace ze starší verze

1. Uložte aktuální scénu, zálohujte celý projekt Unity a pracujte s kopií.
2. Pokud jste starou verzi nainstalovali přímo na avatara, zatím zachovejte její nastavení. Integrační prefab ponechte na místě.
3. Používáte-li Kawaii Posing, nejprve ho v ALCOM nebo VCC aktualizujte na verzi 3.2.1 nebo novější.
4. Importujte instalační program podle pokynů níže. V okně „Přechod z předchozí verze“ zkontrolujte název produktu. Pokud máte data avatara, zkontrolujte i cílovou složku. Při zjištění přidaných nebo změněných souborů se přenos zastaví.
5. Pouze s vaším souhlasem program uloží složku `UserGeneratedData`, pokud existuje, do `Assets/UniSakiStudio/KawaiiSitting_UserGeneratedData`. Poté přesune starou složku `Assets/UniSakiStudio/KawaiiSitting` a soubor `KawaiiSitting.meta` do koše a přidá novou verzi. Při zrušení zůstanou původní data beze změny.

Starý integrační prefab a nový prefab mají stejný GUID. Odkazy mohou dočasně přestat fungovat. Nepřepisujte scény ani prefaby, dokud instalace neskončí a neobnoví se původní umístění a odkazy. Již umístěný prefab znovu nepřidávejte.

**Po přímé instalaci staré verze** nainstalujte nový balíček, klikněte pravým tlačítkem na avatara v Hierarchy a vyberte “Unisaki Studio” → “Přidat Kawaii Sitting (žena)” nebo “Přidat Kawaii Sitting (muž)”. Před předgenerováním zkontrolujte zobrazená nastavení a potvrďte jejich odebrání. Pokud akci zrušíte, nástroj se k avatarovi nepřidá.

Operace se týká starého nastavení vrstvy Base, nabídek a parametrů. Avatarovi se přiřadí kopie potřebných nabídek a parametrů. Původní soubory zůstanou zachovány.

Pokud už je nový nástroj na místě, můžete stará nastavení odebrat v okně Inspector avatara nebo Kawaii Sitting. Používají-li je i jiné produkty, postupujte podle pokynů na obrazovce a neodebírejte vše najednou.

## Instalace

1. Rozbalte zakoupený soubor ZIP a importujte `可愛い座りツール.unitypackage` do Unity. Podle pokynů nastavte licenci a balíčky.
2. V okně Hierarchy klikněte pravým tlačítkem na avatara a v nabídce “Unisaki Studio” vyberte “Přidat Kawaii Sitting (žena)” nebo “Přidat Kawaii Sitting (muž)”. Před nahráním avatara si prohlédněte náhled póz v okně Inspector.

Tento produkt a Unisaki Posing System aktualizujte společně v ALCOM nebo VCC.

Unisaki Posing System `^3.3.4`

Požadováno je Unity 2022.3, VRChat Avatars SDK 3.10.4 nebo novější, Modular Avatar 1.x od 1.16.2 a NDMF 1.x od 1.14.8. Aktualizujte potřebné balíčky společně přes VCC nebo ALCOM.

## Základní ovládání ve hře

V nabídce Expressions vyberte po jedné póze pro sezení na židli, na podlaze a pro ležení. Přepínejte mezi nimi změnou výšky hlavy. Fungují i židle bez akce Sit.

| Nabídka | Pózy |
| --- | --- |
| [Židle] žena | Běžný sed · Noha přes nohu · Vysoký klek |
| [Podlaha] žena | Turecký sed · Sed na patách · Nohy vpřed · Kolena k hrudi · Jedno koleno vzhůru · Sed W |
| [Židle] muž | Běžný sed · Noha přes nohu · Vysoký klek |
| [Podlaha] muž | Turecký sed · Sed na patách · Nohy vpřed · Kolena k hrudi · Jedno koleno vzhůru · Zkřížené kotníky |
| Polohy při spánku | Poklona k zemi · Úklona vkleče · Na zádech · Vleže, noha přes nohu · Hvězdice · Na břiše · Pravá paže pod hlavou · Levá paže pod hlavou |

Přepínáním zámků hlavy, paží a nohou určíte, které části těla sledují váš pohyb. Se zapnutou položkou „Zamknout nohy“ můžete hýbat hlavou, zatímco dolní část těla drží pózu. Chcete-li pózu zrcadlit nebo upravit její výšku, zapněte předem příslušné funkce v Unity.

## Umístění nastavení

| Karta | Hlavní nastavení |
| --- | --- |
| Funkce | Položky herní nabídky, režim focení, dýchání, obrázky ikon a kontrola spotřeby parametrů |
| Pózy | Používané pózy, hledání, přidávání, řazení, náhled a úprava animace |
| Nastavení avatara | Korekce těla, import původní pózy a vlastních pohybů, předvolby |

Před nahráním zapněte funkce, které potřebujete. U položek s tlačítkem „Otevřít nastavení“ lze pod nimi zobrazit podrobná nastavení.

## Jazyk rozhraní a offline dokumentace

Vyberte jazyk v poli „Language / 言語“ nahoře v Inspectoru. Jedna volba řídí Inspector i vytvářenou nabídku VRChat. Pro změnu jazyka ve hře avatara znovu nahrajte.

Pokud jazyk není vybrán, použije se jazyk počítače; nepodporované jazyky přejdou na angličtinu. Podporovány jsou Windows, macOS a Linux. Poslední volba se ukládá do EditorPrefs a používá se i v dalších projektech stejného uživatele OS na tomto počítači. Všechny nástroje pro pózování a avataři používají stejný jazyk. Změna v Inspectoru kteréhokoli nástroje aktualizuje společné nastavení; volby jazyka jednotlivých avatarů se ignorují. Mezi počítači se nesynchronizuje. Způsob ukládání licencí se nemění. Tlačítko jazyka se zobrazí pouze při prvním potvrzení instalace, pokud ještě není uložen žádný jazyk. Pozdější změny jazyka se provádějí v Inspectoru.

[🌐](../index.html)

## Kontrola a úprava póz

Tlačítkem „Náhled“ u každé pózy na kartě „Pózy“ zobrazíte pózu ve Scene. Po otevření položky „Úprava animace“ můžete během náhledu upravit směr těla a klouby a výsledek uložit.

Hledání podle názvu pózy, přidání více animací a změnu pořadí provedete rovněž na kartě „Pózy“. Nepotřebné pózy vypněte nebo odstraňte.

Zjednodušený náhled nespouští sestavení MA a NDMF, proto konečný stav včetně oblečení a dalších systémů zkontrolujte také po sestavení avatara.

### Přizpůsobení proporcím

Přiloženou automatickou korekci končetin lze použít, ale ne všechny pózy potřebují IK. Zapnout automatickou korekci končetin v okně Úprava animace přepíná celou funkci, Zapnout IK této pózy jednotlivou pózu.

Zapéct IK do korekcí zapíše aktuální automatický výsledek do nové korekční animace a vypne IK cílové pózy. Poté lze výsledek dokončit ručně. Funkce je dostupná při zapnuté celkové i individuální korekci a použitelném nastavení IK.

### Obrázky ikon póz

Zapnutím položky „Generovat ikony póz“ na kartě „Funkce“ přidáte do herní nabídky obrázky póz. Sestavení se prodlouží o dobu potřebnou k vytvoření obrázků. Chcete-li ušetřit místo, zapněte „Zmenšit velikost ikon“. Pro Android se ikony póz negenerují.

### Výška chodidel a výška podlahy

Položky, které v Unity zapnete v části „Funkce > Funkce nabídky“, se přidají do nabídky „Nastavení“ ve VRChat.

- **Výška chodidel**: upravuje výšku na straně nohou při zachování polohy hlavy. Použijte ji, když se chodidla boří do podlahy nebo se nad ní vznášejí, nebo když chcete výšku sladit s partnerem.
- **Výška podlahy**: posouvá celé tělo včetně hlavy nahoru a dolů. 50% je původní výška, 0% je o 3m níže a 100% o 3m výše. Pro návrat nastavte hodnotu zpět přibližně na 50%.

### Režim focení

Svého avatara můžete přesunout tam, kde na něj vidíte, upravit jeho směr a fotit.

1. V Unity zapněte „Funkce > Funkce nabídky > Režim focení“.
2. Ve VRChat otevřete „Režim focení“ a v položce „Vybrat pózu“ zvolte požadovanou pózu.
3. Položkou „Vzdálenost“ posunete avatara až o 3m dopředu. Je-li vzdálenost větší než 0, avatar se otočí k vám.
4. Položkou „Směr“ avatara otočte a po nastavení polohy podle potřeby zapněte „Zamknout nohy“. Na začátku se nohy nezamykají automaticky, takže polohu můžete upravit ještě před zamknutím.
5. Po dokončení stiskněte „Ukončit focení“. Vzdálenost a směr se vrátí zpět a zámek nohou se uvolní.

Pokud jste do nabídky přidali „Gesta vyp.“, můžete tvar rukou přepínat i v režimu focení.

Pokud polohu a směr měníte jen na vlastní obrazovce, synchronizované parametry režimu focení se nepoužívají. Chcete-li stejnou polohu a směr ukázat i ostatním, zapněte v Unity „Funkce > Usnadnění > Synchronizovat režim focení“.

Pokud se vaše vlastní hlava při přiblížení skrývá a ztěžuje focení, zapněte „Ponechat hlavu viditelnou v režimu focení“. Nastavení platí pro váš vlastní pohled během focení a po jeho ukončení se zobrazení vrátí do běžného stavu.

### Zrcadlit a Gesta vyp.

- **Zrcadlit**: zapněte „Funkce > Funkce nabídky > Zrcadlit“ a levou a pravou stranu pózy přepínejte v nabídce VRChat.
- **Gesta vyp.**: zapněte „Funkce > Funkce nabídky > Gesta vyp.“. Po zapnutí ve VRChat zůstane zachován tvar prstů nastavený v póze, i když stisknete ovladače.

### Omezení deformace pózy při otočení hlavy

Zapněte „Funkce > Usnadnění > Omezit deformaci pózy při otočení hlavy“. Použijte tuto funkci, když se po odemknutí hlavy póza těla deformuje, protože se směr hlavy liší od původní pózy.

## Předgenerování

Tlačítkem „Aktualizovat předgenerování“ uložíte vygenerované nabídky a animace, aby je bylo možné znovu použít při sestavení avatara a zpracování se zrychlilo. I bez předgenerování se potřebná data vytvoří při běžném sestavení.

Po změně póz nebo funkcí se podívejte v Inspectoru na část „Kontrola nastavení“ a předgenerování aktualizujte, pokud je používáte. Skrytím varování se vygenerovaný výsledek neaktualizuje.

## Poznámky k používání

- Zamykání póz při celotělovém sledování není podporováno.
- Proporce, oblečení a úpravy avatara mohou vyžadovat další doladění.
- Zvláštní vrstvy Base a jiné systémy změny póz se nemusejí spojit podle očekávání. Pokud zámky nefungují, ověřte „Nastavení avatara > Propojit zámky sledování s dalšími nástroji“.
- Pohyb a otáčení režimu focení i výška podlahy korigují také výchozí a vlastní pohyby bez vybrané pózy. Ověřte pohled a chování po nahrazení výchozích pohybů přímo ve VRChat.
- Vypnout pohupování VRChat v klidu se týká výchozího klidového pohybu. Nezastavuje veškeré pohupování z jiných příčin.

Při hlášení chyby uveďte verze tohoto produktu a Unisaki Posing System, Unity, VRChat SDK, Modular Avatar a NDMF, použitého avatara, kroky k reprodukci a text chyby Console.

[https://help.unisakistudio.jp/](https://help.unisakistudio.jp/)

## Podmínky použití

Tento produkt používejte až po odsouhlasení podmínek použití, které byly vytvořeny pomocí licence VN3.

- [日本語 · PDF](../../../Documents/%E5%8F%AF%E6%84%9B%E3%81%84%E5%BA%A7%E3%82%8A%E3%83%84%E3%83%BC%E3%83%AB%E5%88%A9%E7%94%A8%E8%A6%8F%E7%B4%84%EF%BC%88%E6%97%A5%E6%9C%AC%E8%AA%9E%E7%89%88%EF%BC%89.pdf)
- [English · PDF](../../../Documents/KawaiiSettingTermsOfUse%28English%29.pdf)
