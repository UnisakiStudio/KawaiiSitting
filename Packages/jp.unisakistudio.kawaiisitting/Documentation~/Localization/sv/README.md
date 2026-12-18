# Kawaii Sitting

3.0.0 · Ännu inte utgiven

Välj bland 26 poser för VRChat. De kvinnliga och manliga uppsättningarna har vardera 3 poser för stol och 6 för golv. De delar 8 poser för att ligga ner eller buga.

- [Produktsida på BOOTH](https://yunisaki.booth.pm/items/3611536)
- [Ändringshistorik](CHANGELOG.md)

## Uppdatering från tidigare versioner

1. Spara den aktuella scenen, säkerhetskopiera hela Unity-projektet och arbeta i en kopia.
2. Om du installerade den gamla versionen direkt på avataren ska du tills vidare behålla inställningarna. Låt integrationsprefaben stå kvar på sin plats.
3. Om du använder Kawaii Posing uppdaterar du det först till 3.2.1 eller senare i ALCOM eller VCC.
4. Importera installationsprogrammet enligt nedan. Kontrollera produktnamnet i ”Migrera från föregående version”. Om det finns avatardata kontrollerar du även vart de ska flyttas. Migreringen avbryts om programmet hittar tillagda eller ändrade filer.
5. Först när du godkänner flytten sparas `UserGeneratedData`, om den finns, på `Assets/UniSakiStudio/KawaiiSitting_UserGeneratedData`. Därefter flyttas den gamla mappen `Assets/UniSakiStudio/KawaiiSitting` och filen `KawaiiSitting.meta` till papperskorgen och den nya versionen läggs till. Om du avbryter lämnas dina gamla data oförändrade.

Den gamla integrationsprefaben och den nya har samma GUID. Referenser kan tillfälligt sluta fungera. Skriv inte över scener eller prefaber förrän installationen är klar och ursprungliga placeringar och referenser har återställts. Lägg inte till en redan placerad prefab igen.

**Om du installerade den gamla versionen direkt** installerar du det nya paketet, högerklickar på avataren i Hierarchy och väljer “Unisaki Studio” → “Lägg till Kawaii Sitting (kvinna)” eller “Lägg till Kawaii Sitting (man)”. Granska de inställningar som visas före förberäkningen och bekräfta att de ska tas bort. Om du avbryter läggs verktyget inte till på avataren.

Detta gäller de gamla inställningarna för Base-lagret, menyerna och parametrarna. Avataren får kopior av de menyer och parametrar som behövs. Originalfilerna bevaras.

Om det nya verktyget redan är på plats kan du ta bort de gamla inställningarna i Inspector för avataren eller Kawaii Sitting. Om andra produkter använder samma inställningar följer du anvisningarna på skärmen utan att ta bort allt på en gång.

## Installation

1. Packa upp ZIP-filen du köpt och importera `可愛い座りツール.unitypackage` i Unity. Följ anvisningarna för att konfigurera licens och paket.
2. Högerklicka på avataren i Hierarchy och välj “Lägg till Kawaii Sitting (kvinna)” eller “Lägg till Kawaii Sitting (man)” under “Unisaki Studio”. Förhandsgranska poserna i Inspector innan du laddar upp avataren.

Uppdatera produkten och Unisaki Posing System tillsammans i ALCOM eller VCC.

Unisaki Posing System `^3.3.4`

Kräver Unity 2022.3, VRChat Avatars SDK 3.10.4 eller senare, Modular Avatar 1.x från 1.16.2 och NDMF 1.x från 1.14.8. Uppdatera nödvändiga paket tillsammans i VCC eller ALCOM.

## Grundkontroller i spelet

Välj en pose för varje läge (stol, golv och liggande) i Expressions. Växla mellan dem genom att ändra huvudets höjd. Även stolar utan åtgärden Sit fungerar.

| Meny | Poser |
| --- | --- |
| [Stol] kvinna | Vanligt sittande · Ben i kors · Stå på knä |
| [Golv] kvinna | Skräddarsits · Sitta på hälarna · Ben utsträckta · Knän upp · Ett knä upp · W-sits |
| [Stol] man | Vanligt sittande · Ben i kors · Stå på knä |
| [Golv] man | Skräddarsits · Sitta på hälarna · Ben utsträckta · Knän upp · Ett knä upp · Korsade anklar |
| Sovställningar | Liggande bugning · Buga på knä · På rygg · Ligga med benen i kors · Sjöstjärna · På mage · Armkudde H · Armkudde V |

Med låsen för huvud, armar och fötter väljer du vilka delar som följer din spårning. Med ”Lås fötter” kan du röra huvudet medan underkroppen behåller sin pose. Om du vill spegla en pose eller justera dess höjd aktiverar du motsvarande funktioner i Unity i förväg.

## Var inställningarna finns

| Flik | Viktigaste inställningar |
| --- | --- |
| Funktioner | Menyfunktioner i spelet, Fotoläge, andning, ikonbilder och kontroll av parameteranvändning |
| Poser | Poser som används, sökning, tillägg, omordning, förhandsvisning och animationsjustering |
| Avatarinställningar | Kroppskorrigering, import av ursprunglig hållning och egna rörelser samt förinställningar |

Slå på de funktioner du behöver innan du laddar upp. Poster med ”Öppna inställningar” kan visa detaljerade inställningar under sig.

## Visningsspråk och offlinedokumentation

Välj språk under Language / 言語 överst i Inspector. Samma val styr Inspector och genererade VRChat-menyer. Ladda upp avataren igen för att ändra språk i spelet.

Utan uttryckligt val används datorns språk, annars engelska om språket saknas. Windows, macOS och Linux stöds. Senaste val sparas i EditorPrefs för andra projekt med samma systemanvändare på denna dator. Alla posverktyg och avatarer använder samma språk. En ändring i något verktygs Inspector uppdaterar den gemensamma inställningen; språkval för enskilda avatarer ignoreras. Ingen synkronisering till andra datorer. Licenslagring ändras inte. Språkknappen visas bara vid den första installationsbekräftelsen om inget språk har sparats. Senare språkändringar görs i Inspector.

[🌐](../index.html)

## Kontrollera och justera poser

Med ”Förhandsvisning” vid varje pose under ”Poser” visas hållningen i Scene. Öppna ”Animationsjustering” för att justera kroppens riktning och leder medan du förhandsvisar och sedan spara resultatet.

Sökning på posenamn, tillägg av flera animationer och ändring av ordningen görs också under ”Poser”. Inaktivera eller ta bort poser du inte behöver.

Snabbförhandsvisningen kör inte byggprocessen för MA och NDMF, så kontrollera även slutresultatet, inklusive kläder och andra system, efter att avataren har byggts.

### Anpassning efter kroppsbyggnad

Medföljande automatisk lemanpassning kan användas, men alla poser behöver inte IK. ”Aktivera automatisk justering av lemmar” i animationsjusteringen styr helheten och ”Aktivera IK för den här posen” enskilda poser.

”Baka in IK i justeringar” skriver det aktuella automatiska resultatet till en ny justeringsanimation och stänger av IK för posen, så att du kan fortsätta manuellt. Kräver att automatisk justering är aktiv övergripande och för posen samt att tillämpliga IK-inställningar finns.

### Ikonbilder för poser

Slå på ”Generera poseikoner” under ”Funktioner” för att lägga till bilder av poserna i spelmenyn. Bygget tar längre tid eftersom bilderna ska genereras. Slå på ”Minska ikonstorlek” om du vill spara utrymme. Poseikoner genereras inte för Android.

### Fothöjd och Golvhöjd

Slå på de poster du vill använda under ”Funktioner > Menyfunktioner” i Unity, så läggs de till i menyn ”Inställningar” i VRChat.

- **Fothöjd**: justerar höjden på fotsidan medan huvudets position behålls. Använd den när fötterna sjunker ner i golvet eller svävar, eller när du vill anpassa höjden efter din partner.
- **Golvhöjd**: flyttar hela kroppen, inklusive huvudet, uppåt och nedåt. 50% är ursprunglig höjd, 0% är 3m lägre och 100% är 3m högre. Ställ tillbaka värdet till omkring 50% för att återgå.

### Fotoläge

Du kan flytta avataren till en plats där du ser den, justera dess riktning och ta bilder.

1. Slå på ”Funktioner > Menyfunktioner > Fotoläge” i Unity.
2. Öppna ”Fotoläge” i VRChat och välj önskad pose under ”Välj pose”.
3. Med ”Avstånd” flyttar du avataren upp till 3m framåt. När avståndet är större än 0 vänder sig avataren mot dig.
4. Rotera den med ”Riktning” och slå vid behov på ”Lås fötter” när positionen är rätt. Fötterna låses inte automatiskt från början, så du kan justera positionen först.
5. Tryck på ”Avsluta foto” när du är klar. Avstånd och riktning återställs och fotlåset släpps.

Om du har lagt till ”Gester av” i menyn kan du byta handform även i Fotoläge.

Om du bara ändrar position och riktning på din egen skärm används inga synkroniserade parametrar för Fotoläge. Om andra ska se samma position och riktning slår du på ”Funktioner > Praktiska funktioner > Synkronisera Fotoläge” i Unity.

Om ditt eget huvud döljs när det kommer nära och gör det svårt att fotografera slår du på ”Håll huvudet synligt i Fotoläge”. Det gäller din egen vy medan du fotograferar, och efteråt återgår visningen till det normala.

### Spegla och Gester av

- **Spegla**: slå på ”Funktioner > Menyfunktioner > Spegla” och växla posens vänster- och högersida i VRChat-menyn.
- **Gester av**: slå på ”Funktioner > Menyfunktioner > Gester av”. När det är aktiverat i VRChat behålls fingerställningarna som är inställda i posen även när du greppar handkontrollerna.

### Minska förvrängning från huvudrotation

Slå på ”Funktioner > Praktiska funktioner > Minska förvrängning från huvudrotation”. Använd det när kroppshållningen förvrängs efter att huvudlåset släppts, eftersom huvudets riktning skiljer sig från den ursprungliga posen.

## Förberäkning

Med ”Uppdatera förberäkning” sparas de genererade menyerna och animationerna så att de kan återanvändas när avataren byggs, vilket går snabbare. Även utan förberäkning genereras nödvändiga data vid det vanliga bygget.

När du har ändrat poser eller funktioner kontrollerar du ”Kontrollera inställningar” i Inspector och uppdaterar förberäkningen om du använder den. Att dölja en varning uppdaterar inte det genererade resultatet.

## Att tänka på vid användning

- Poslåsning med helkroppsspårning stöds inte.
- Kroppsform, kläder och avatarändringar kan kräva extra justering.
- Särskilda Base-lager och andra poseverktyg kan ge oväntad integration. Kontrollera även ”Avatarinställningar > Integrera spårningslås med andra verktyg” om låsningen inte fungerar.
- Förflyttning/rotation i Fotoläge och Golvhöjd korrigerar även standardrörelser och egna rörelser när ingen pose är vald. Kontrollera synvinkel och ersatta standardrörelser i den faktiska VRChat-klienten.
- ”Stäng av VRChats stillastående svajning” påverkar standardsvajningen; den stoppar inte all svajning från andra orsaker.

Vid felrapportering: ange produktens och Unisaki Posing Systems versioner, versionerna av Unity, VRChat SDK, Modular Avatar och NDMF, använd avatar, steg för att återskapa felet och Console-fel.

[https://help.unisakistudio.jp/](https://help.unisakistudio.jp/)

## Användarvillkor

Använd produkten först efter att du har godkänt användarvillkoren, som är upprättade med VN3-licensen.

- [日本語 · PDF](../../../Documents/%E5%8F%AF%E6%84%9B%E3%81%84%E5%BA%A7%E3%82%8A%E3%83%84%E3%83%BC%E3%83%AB%E5%88%A9%E7%94%A8%E8%A6%8F%E7%B4%84%EF%BC%88%E6%97%A5%E6%9C%AC%E8%AA%9E%E7%89%88%EF%BC%89.pdf)
- [English · PDF](../../../Documents/KawaiiSettingTermsOfUse%28English%29.pdf)
