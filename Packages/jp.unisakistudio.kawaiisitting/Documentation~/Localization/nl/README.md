# Kawaii Sitting

3.0.0 · Nog niet uitgebracht

Kies uit 26 houdingen voor VRChat. De vrouwelijke en mannelijke sets bevatten elk 3 stoelhoudingen en 6 houdingen op de grond. Ze delen 8 houdingen om te liggen of te buigen.

- [BOOTH-productpagina](https://yunisaki.booth.pm/items/3611536)
- [Wijzigingsgeschiedenis](CHANGELOG.md)

## Bijwerken vanaf oudere versies

1. Sla de huidige scène op, maak een back-up van het hele Unity-project en werk in een kopie.
2. Heb je de oude versie rechtstreeks op de avatar geïnstalleerd, laat de oude instellingen dan voorlopig staan. Laat ook de integratieprefab op zijn plaats.
3. Gebruik je Kawaii Posing, werk dit dan eerst via ALCOM of VCC bij naar versie 3.2.1 of hoger.
4. Importeer het installatieprogramma zoals hieronder beschreven. Controleer in ‘Migreren van de vorige versie’ de productnaam en, als er avatargegevens zijn, ook de doelmap. De migratie stopt als er toegevoegde of gewijzigde bestanden worden gevonden.
5. Alleen met jouw toestemming verplaatst het programma de map `UserGeneratedData`, als die bestaat, naar `Assets/UniSakiStudio/KawaiiSitting_UserGeneratedData` om de gegevens te bewaren. Vervolgens verplaatst het de oude map `Assets/UniSakiStudio/KawaiiSitting` en het bijbehorende bestand `KawaiiSitting.meta` naar de Prullenbak en voegt het de nieuwe versie toe. Bij annuleren blijven de oude gegevens intact.

De oude integratieprefab en de nieuwe prefab hebben dezelfde GUID. Verwijzingen kunnen tijdelijk wegvallen. Overschrijf geen scènes of prefabs totdat de installatie klaar is en de oorspronkelijke plaatsing en verwijzingen zijn hersteld. Voeg een al geplaatste prefab niet opnieuw toe.

**Bij een rechtstreekse installatie van de oude versie** installeer je het nieuwe pakket, klik je met rechts op de avatar in de Hierarchy en kies je “Unisaki Studio” → “Kawaii Sitting (vrouw) toevoegen” of “Kawaii Sitting (man) toevoegen”. Controleer vóór de voorberekening de getoonde instellingen en bevestig de verwijdering. Als je annuleert, wordt de tool niet aan de avatar toegevoegd.

Dit betreft de oude instellingen van de Base-laag, de menu’s en de parameters. De avatar krijgt kopieën van de benodigde menu’s en parameters. De originele bestanden blijven intact.

Heb je de nieuwe tool al geplaatst, dan kun je de oude instellingen verwijderen in de Inspector van de avatar of van Kawaii Sitting. Gebruiken andere producten dezelfde instellingen, volg dan de aanwijzingen op het scherm en verwijder niet alles tegelijk.

## Installatie

1. Pak het gekochte ZIP-bestand uit en importeer `可愛い座りツール.unitypackage` in Unity. Volg de instructies om de licentie en pakketten in te stellen.
2. Klik in de Hierarchy met de rechtermuisknop op de avatar en kies “Kawaii Sitting (vrouw) toevoegen” of “Kawaii Sitting (man) toevoegen” onder “Unisaki Studio”. Bekijk de houdingen in de Inspector voordat je de avatar uploadt.

Werk dit product en Unisaki Posing System samen bij in ALCOM of VCC.

Unisaki Posing System `^3.3.4`

Vereist: Unity 2022.3, VRChat Avatars SDK 3.10.4+, Modular Avatar 1.x vanaf 1.16.2 en NDMF 1.x vanaf 1.14.8. Werk benodigde pakketten samen bij met VCC/ALCOM.

## Basisbediening in het spel

Kies in Expressions een houding voor op een stoel, op de grond en voor het liggen. Verander de hoogte van je hoofd om te wisselen. Ook stoelen zonder Sit-actie werken.

| Menu | Poses |
| --- | --- |
| [Stoel] Vrouw | Gewoon zitten · Benen gekruist · Rechtop knielen |
| [Vloer] Vrouw | Kleermakerszit · Op de hielen zitten · Benen gestrekt · Knieën omhoog · Eén knie omhoog · W-zit |
| [Stoel] Man | Gewoon zitten · Benen gekruist · Rechtop knielen |
| [Vloer] Man | Kleermakerszit · Op de hielen zitten · Benen gestrekt · Knieën omhoog · Eén knie omhoog · Enkels gekruist |
| Slaaphoudingen | Ter aarde · Knielend buigen · Op de rug · Liggen, benen gekruist · Zeester · Op de buik · Armkussen R · Armkussen L |

Schakel de vergrendeling van hoofd, armen en voeten om en bepaal zo welke lichaamsdelen je tracking volgen. Met Voeten vast kun je je hoofd bewegen terwijl de voetkant de pose behoudt. Wil je een pose spiegelen of de hoogte ervan aanpassen, schakel dan vooraf de bijbehorende functies in Unity in.

## Waar instellen

| Tabblad | Belangrijkste instellingen |
| --- | --- |
| Functies | Menufuncties voor in het spel, Fotomodus, ademhaling, pictogramafbeeldingen en controle van het parameterverbruik |
| Poses | Te gebruiken poses, zoeken, toevoegen, volgorde wijzigen, voorbeeld en animatieaanpassing |
| Avatarinstellingen | Lichaamscorrectie, overnemen van de oorspronkelijke houding en eigen bewegingen, voorinstellingen |

Schakel de functies die je nodig hebt in voordat je uploadt. Bij onderdelen met Instellingen openen kun je daaronder gedetailleerde instellingen tonen.

## Weergavetaal en offline documentatie

Kies de taal bij Language / 言語 boven in de Inspector. Eén keuze geldt voor de Inspector en de gegenereerde VRChat-menu’s. Upload de avatar opnieuw om de taal in het spel te veranderen.

Zonder expliciete keuze wordt de computertaal gebruikt; niet-ondersteunde talen gebruiken Engels. Windows, macOS en Linux worden ondersteund. De laatste keuze wordt in EditorPrefs bewaard voor andere projecten van dezelfde systeemgebruiker op deze computer. Alle posehulpmiddelen en avatars gebruiken dezelfde taal. Een wijziging in de Inspector van een hulpmiddel werkt de gedeelde voorkeur bij; taalkeuzes per avatar worden genegeerd. Er is geen synchronisatie met andere computers. Licenties blijven op dezelfde manier opgeslagen. De taalknop verschijnt alleen bij de eerste installatiebevestiging als er nog geen taal is opgeslagen. Latere taalwijzigingen gebeuren in de Inspector.

[🌐](../index.html)

## Poses controleren en aanpassen

Met Voorbeeld bij elke pose in Poses toon je de houding in de Scene. Open Animatieaanpassing om tijdens het voorbeeld de lichaamsrichting en de gewrichten aan te passen en het resultaat op te slaan.

Zoeken op posenaam, meerdere animaties toevoegen en de volgorde wijzigen doe je ook in Poses. Schakel poses die je niet nodig hebt uit of verwijder ze.

Het snelle voorbeeld voert de build van MA en NDMF niet uit; controleer het eindresultaat, inclusief kleding en andere systemen, daarom ook na de avatarbuild.

### Aanpassen aan lichaamsbouw

Automatische aanpassing is meegeleverd, maar niet elke pose heeft IK nodig. Globaal schakel je Automatische ledemaataanpassing inschakelen, individueel IK voor deze pose inschakelen.

IK in aanpassingen vastleggen maakt een nieuwe animatie van het resultaat en zet IK uit voor handmatige afwerking. Globale en pose-aanpassing moeten actief zijn met toepasbare regels.

### Pictogramafbeeldingen van poses

Zet Posepictogrammen genereren onder Functies aan om afbeeldingen van de poses aan het menu in het spel toe te voegen. De build duurt langer door het genereren van de afbeeldingen. Zet Pictogramgrootte verminderen aan om ruimte te besparen. Voor Android worden geen posepictogrammen gegenereerd.

### Voethoogte en Vloerhoogte

Zet in Unity onder Functies > Menufuncties de gewenste onderdelen aan om ze aan het menu Instellingen in VRChat toe te voegen.

- **Voethoogte**: past de hoogte van de voetkant aan met behoud van de hoofdpositie. Gebruik dit als de voeten in de vloer zakken of erboven zweven, of om de hoogte op je partner af te stemmen.
- **Vloerhoogte**: verplaatst het hele lichaam, inclusief het hoofd, omhoog en omlaag. 50% is de oorspronkelijke hoogte, 0% is 3m lager en 100% is 3m hoger. Zet de waarde terug rond 50% om de oorspronkelijke hoogte te herstellen.

### Fotomodus

Verplaats je avatar naar een plek waar je hem kunt zien, pas de richting aan en maak foto’s.

1. Zet in Unity Functies > Menufuncties > Fotomodus aan.
2. Open in VRChat Fotomodus en kies bij Pose kiezen de gewenste pose.
3. Verplaats de avatar met Afstand tot maximaal 3m naar voren. Is de afstand groter dan 0, dan kijkt de avatar naar je toe.
4. Draai de avatar met Richting en zet, zodra de positie goed is, indien nodig Voeten vast aan. De voeten worden bij de start niet automatisch vastgezet, zodat je eerst de positie kunt aanpassen.
5. Druk op Foto afsluiten als je klaar bent met fotograferen. Afstand en richting worden hersteld en de voeten worden weer losgelaten.

Als je Gebaren uit aan het menu hebt toegevoegd, kun je ook in Fotomodus van handvorm wisselen.

Als je positie en richting alleen op je eigen scherm wijzigt, worden er geen gesynchroniseerde parameters voor Fotomodus gebruikt. Wil je dat anderen dezelfde positie en richting zien, zet dan in Unity Functies > Gemaksfuncties > Fotomodus synchroniseren aan.

Verdwijnt je eigen hoofd wanneer het dichtbij komt en maakt dat fotograferen lastig, zet dan Hoofd zichtbaar houden in Fotomodus aan. Dit geldt voor je eigen scherm tijdens het fotograferen; daarna keert de normale weergave terug.

### Spiegelen en Gebaren uit

- **Spiegelen**: zet Functies > Menufuncties > Spiegelen aan en wissel in het VRChat-menu links en rechts van de pose om.
- **Gebaren uit**: zet Functies > Menufuncties > Gebaren uit aan. Als je dit in VRChat inschakelt, blijven de vingerstanden van de pose behouden, ook wanneer je de controllers vastpakt.

### Vervorming van de pose door hoofdrotatie beperken

Zet Functies > Gemaksfuncties > Vervorming door hoofdrotatie verminderen aan. Gebruik dit wanneer de lichaamshouding bij het uitschakelen van Hoofd vast vervormt doordat de nekrichting afwijkt van de oorspronkelijke pose.

## Voorberekening

Met Voorberekening bijwerken sla je de gegenereerde menu’s en animaties op, zodat de avatarbuild ze kan hergebruiken en sneller klaar is. Ook zonder voorberekening worden de benodigde gegevens tijdens de gewone build gegenereerd.

Bekijk na het wijzigen van poses of functies Instellingen controleren in de Inspector en werk de voorberekening bij als je die gebruikt. Een waarschuwing verbergen werkt het gegenereerde resultaat niet bij.

## Gebruiksnotities

- Geen vergrendeling met volledige lichaamstracking.
- Bouw, kleding en wijzigingen kunnen meer aanpassing vragen.
- Speciale Base en andere systemen kunnen conflicteren; controleer Avatarinstellingen > Trackingvergrendelingen met andere gereedschappen integreren.
- Fotomodus/vloer corrigeren ook normale/eigen beweging zonder pose. Controleer blik en vervangingen in VRChat.
- Standaardwiegen uitschakelen betreft alleen standaardrust, niet iedere oorzaak.

Geef product/systeem, Unity, SDK, Modular Avatar, NDMF, avatar, stappen en Console-fout bij meldingen.

[https://help.unisakistudio.jp/](https://help.unisakistudio.jp/)

## Gebruiksvoorwaarden

Gebruik dit product alleen als je akkoord gaat met de gebruiksvoorwaarden, die met de VN3-licentie zijn opgesteld.

- [日本語 · PDF](../../../Documents/%E5%8F%AF%E6%84%9B%E3%81%84%E5%BA%A7%E3%82%8A%E3%83%84%E3%83%BC%E3%83%AB%E5%88%A9%E7%94%A8%E8%A6%8F%E7%B4%84%EF%BC%88%E6%97%A5%E6%9C%AC%E8%AA%9E%E7%89%88%EF%BC%89.pdf)
- [English · PDF](../../../Documents/KawaiiSettingTermsOfUse%28English%29.pdf)
