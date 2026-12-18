# Kawaii Sitting

3.0.0 · Ikke udgivet endnu

Vælg mellem 26 positurer til VRChat. Sættene til kvinder og mænd har hver 3 positurer til en stol og 6 til gulvet. De deler 8 positurer til at ligge ned eller bukke.

- [Produktside på BOOTH](https://yunisaki.booth.pm/items/3611536)
- [Ændringshistorik](CHANGELOG.md)

## Opdatering fra tidligere versioner

1. Gem den aktuelle scene, sikkerhedskopiér hele Unity-projektet, og arbejd i en kopi.
2. Hvis du installerede den gamle version direkte på avataren, skal du indtil videre beholde indstillingerne. Lad integrationsprefaben blive på sin plads.
3. Hvis du bruger Kawaii Posing, skal du først opdatere det til version 3.2.1 eller nyere i ALCOM eller VCC.
4. Importér installationsprogrammet som vist nedenfor. Kontrollér produktnavnet i “Overfør fra den tidligere version”. Hvis der er avatardata, skal du også kontrollere, hvor de flyttes hen. Overførslen stopper, hvis der findes tilføjede eller ændrede filer.
5. Kun med dit samtykke flyttes `UserGeneratedData`, hvis mappen findes, til `Assets/UniSakiStudio/KawaiiSitting_UserGeneratedData` for at beskytte dataene. Derefter flyttes den gamle mappe `Assets/UniSakiStudio/KawaiiSitting` og filen `KawaiiSitting.meta` til papirkurven, og den nye version tilføjes. Hvis du annullerer, forbliver de gamle data uændrede.

Den gamle integrationsprefab og den nye har samme GUID. Referencer kan midlertidigt holde op med at virke. Overskriv ikke scener eller prefabs, før installationen er færdig, og de oprindelige placeringer og referencer er gendannet. Tilføj ikke en allerede placeret prefab igen.

**Hvis du installerede den gamle version direkte**, skal du installere den nye pakke, højreklikke på avataren i Hierarchy og vælge “Unisaki Studio” → “Tilføj Kawaii Sitting (kvinde)” eller “Tilføj Kawaii Sitting (mand)”. Gennemgå de viste indstillinger før forberegningen, og bekræft, at de skal fjernes. Hvis du annullerer, føjes værktøjet ikke til avataren.

Dette gælder de gamle indstillinger for Base-laget, menuerne og parametrene. Avataren får tildelt kopier af de nødvendige menuer og parametre. De oprindelige filer bevares.

Hvis det nye værktøj allerede er på plads, kan du fjerne de gamle indstillinger i Inspector for avataren eller Kawaii Sitting. Hvis andre produkter også bruger disse indstillinger, skal du følge anvisningerne på skærmen uden at fjerne alt på én gang.

## Installation

1. Pak den købte ZIP-fil ud, og importér `可愛い座りツール.unitypackage` i Unity. Følg vejledningen for at konfigurere licens og pakker.
2. Højreklik på avataren i Hierarchy, og vælg “Tilføj Kawaii Sitting (kvinde)” eller “Tilføj Kawaii Sitting (mand)” under “Unisaki Studio”. Se en forhåndsvisning af positurerne i Inspector, før du uploader avataren.

Opdater dette produkt og Unisaki Posing System sammen i ALCOM eller VCC.

Unisaki Posing System `^3.3.4`

Kræver Unity 2022.3, VRChat Avatars SDK 3.10.4 eller nyere, Modular Avatar 1.x fra 1.16.2 og NDMF 1.x fra 1.14.8. Opdatér nødvendige pakker sammen i VCC eller ALCOM.

## Grundlæggende spilbetjening

Vælg i Expressions en positur for hver stilling (stol, gulv og liggende). Skift mellem dem ved at ændre hovedets højde. Stole uden handlingen Sit kan også bruges.

| Menu | Positurer |
| --- | --- |
| [Stol] kvinde | Almindelig siddestilling · Ben over kors · Stå på knæ |
| [Gulv] kvinde | Skrædderstilling · Sidde på hælene · Ben strakt ud · Knæ op · Ét knæ op · W-sæde |
| [Stol] mand | Almindelig siddestilling · Ben over kors · Stå på knæ |
| [Gulv] mand | Skrædderstilling · Sidde på hælene · Ben strakt ud · Knæ op · Ét knæ op · Krydsede ankler |
| Sovestillinger | Næsegrus · Buk på knæ · På ryggen · Ligge med krydsede ben · Søstjerne · På maven · Armpude H · Armpude V |

Med låsene til hoved, arme og fødder vælger du, hvilke dele der følger din sporing. Med ”Lås fødder” kan du bevæge hovedet, mens underkroppen beholder sin positur. Hvis du vil spejlvende en positur eller justere dens højde, skal du aktivere de tilsvarende funktioner i Unity på forhånd.

## Hvor indstillingerne findes

| Fane | Vigtigste indstillinger |
| --- | --- |
| Funktioner | Menufunktioner i spillet, Fototilstand, vejrtrækning, ikonbilleder og kontrol af parameterforbrug |
| Positurer | Anvendte positurer, søgning, tilføjelse, omrokering, forhåndsvisning og animationsjustering |
| Avataropsætning | Kropskorrektion, import af den oprindelige holdning og egne bevægelser samt forudindstillinger |

Slå de funktioner til, du har brug for, før du uploader. Punkter med ”Åbn indstillinger” kan vise detaljerede indstillinger nedenunder.

## Visningssprog og offlinedokumentation

Vælg visningssprog med ”Language / 言語” øverst i Inspector. Ét valg gælder både Inspector og den genererede VRChat-menu. Upload avataren igen for at ændre sproget i spillet.

Uden et valg bruges computerens sprog, eller engelsk hvis sproget ikke understøttes. Windows, macOS og Linux understøttes. Det seneste valg gemmes i EditorPrefs og bruges i andre projekter for samme OS-bruger på denne computer. Alle positurværktøjer og avatarer bruger samme sprog. En ændring i et hvilket som helst værktøjs Inspector opdaterer den fælles indstilling; sprogvalg for enkelte avatarer ignoreres. Valget synkroniseres ikke til andre computere. Licenslagringen ændres ikke. Sprogknappen vises kun ved den første installationsbekræftelse, hvis der ikke er gemt et sprog. Senere sprogændringer foretages i Inspector.

[🌐](../index.html)

## Kontrol og justering af positurer

Med ”Forhåndsvisning” ved hver positur under ”Positurer” vises holdningen i Scene. Åbn ”Animationsjustering” for at justere kroppens retning og led, mens du forhåndsviser, og gem derefter resultatet.

Søgning efter positurnavne, tilføjelse af flere animationer og ændring af rækkefølgen foregår også under ”Positurer”. Deaktivér eller slet de positurer, du ikke har brug for.

Den hurtige forhåndsvisning kører ikke byggeprocessen for MA og NDMF, så kontrollér også det endelige resultat, inklusive tøj og andre systemer, efter at avataren er bygget.

### Tilpasning til kropsbygning

Den medfølgende automatiske lemjustering kan bruges, men alle positurer behøver ikke IK. ”Aktivér automatisk justering af lemmer” styrer helheden i animationsjusteringen; ”Aktivér IK til denne positur” styrer den enkelte.

”Indarbejd IK i justeringer” skriver det aktuelle automatiske resultat til en ny justeringsanimation og slår positurens IK fra, så du kan færdiggøre manuelt. Kræver automatisk justering globalt og for posituren samt relevante IK-indstillinger.

### Ikonbilleder til positurer

Slå ”Generér positurikoner” til under ”Funktioner” for at føje billeder af positurerne til spilmenuen. Buildet tager længere tid, fordi billederne skal genereres. Slå ”Reducér ikonstørrelse” til, hvis du vil spare plads. Der genereres ikke positurikoner til Android.

### Fodhøjde og Gulvhøjde

Slå de ønskede punkter til under ”Funktioner > Menufunktioner” i Unity, så føjes de til menuen ”Indstillinger” i VRChat.

- **Fodhøjde**: justerer højden i fodenden, mens hovedets position bevares. Brug den, når fødderne synker ned i gulvet eller svæver, eller når du vil tilpasse højden efter din partner.
- **Gulvhøjde**: flytter hele kroppen, inklusive hovedet, op og ned. 50% er den oprindelige højde, 0% er 3m lavere, og 100% er 3m højere. Sæt værdien tilbage til omkring 50% for at vende tilbage.

### Fototilstand

Du kan flytte din avatar til et sted, hvor du kan se den, justere dens retning og tage billeder.

1. Slå ”Funktioner > Menufunktioner > Fototilstand” til i Unity.
2. Åbn ”Fototilstand” i VRChat, og vælg den ønskede positur under ”Vælg positur”.
3. Med ”Afstand” flytter du avataren op til 3m fremad. Når afstanden er større end 0, vender avataren sig mod dig.
4. Drej den med ”Retning”, og slå om nødvendigt ”Lås fødder” til, når positionen er på plads. Fødderne låses ikke automatisk fra start, så du kan justere positionen først.
5. Tryk på ”Afslut foto”, når du er færdig. Afstand og retning nulstilles, og fodlåsen ophæves.

Hvis du har føjet ”Gestus fra” til menuen, kan du også skifte håndform i Fototilstand.

Hvis du kun ændrer position og retning på din egen skærm, bruges der ingen synkroniserede parametre til Fototilstand. Hvis andre også skal se samme position og retning, skal du slå ”Funktioner > Praktiske funktioner > Synkronisér Fototilstand” til i Unity.

Hvis dit eget hoved skjules, når det kommer tæt på, og gør det svært at fotografere, skal du slå ”Hold hovedet synligt i Fototilstand” til. Det gælder din egen visning, mens du fotograferer, og bagefter vender visningen tilbage til det normale.

### Spejlvend og Gestus fra

- **Spejlvend**: slå ”Funktioner > Menufunktioner > Spejlvend” til, og skift mellem positurens venstre- og højreudgave i VRChat-menuen.
- **Gestus fra**: slå ”Funktioner > Menufunktioner > Gestus fra” til. Når det er aktiveret i VRChat, bevares de fingerstillinger, der er indstillet i posituren, også når du griber om controllerne.

### Reducér forvrængning fra hovedrotation

Slå ”Funktioner > Praktiske funktioner > Reducér forvrængning fra hovedrotation” til. Brug det, når kropsholdningen forvrænges, efter at hovedlåsen er ophævet, fordi hovedets retning afviger fra den oprindelige positur.

## Forberegning

Med ”Opdatér forberegning” gemmes de genererede menuer og animationer, så de kan genbruges, når avataren bygges, og buildet går hurtigere. Også uden forberegning genereres de nødvendige data under det almindelige build.

Når du har ændret positurer eller funktioner, skal du se under ”Kontrollér indstillinger” i Inspector og opdatere forberegningen, hvis du bruger den. At skjule en advarsel opdaterer ikke det genererede resultat.

## Bemærkninger om brug

- Positurlås med fuldkropssporing understøttes ikke.
- Kropsbygning, tøj og avatarændringer kan kræve ekstra tilpasning.
- Særlige Base-lag eller andre positurværktøjer kan integrere uventet. Kontrollér ”Avataropsætning > Integrér sporingslåsninger med andre værktøjer” ved låseproblemer.
- Bevægelse/rotation i Fototilstand og Gulvhøjde korrigerer også standard-/egne bevægelser uden valgt positur. Kontrollér synspunkt og erstattede standardbevægelser i den faktiske VRChat-klient.
- Slå VRChats svajen i stilstand fra påvirker standardanimationen, ikke alle andre årsager til svajen.

Ved fejlrapportering: oplys produkt- og Unisaki Posing System-versioner, Unity/VRChat SDK/Modular Avatar/NDMF-versioner, avatar, trin til genskabelse og Console-fejl.

[https://help.unisakistudio.jp/](https://help.unisakistudio.jp/)

## Brugsbetingelser

Brug først produktet, når du har accepteret brugsbetingelserne, som er udarbejdet med VN3-licensen.

- [日本語 · PDF](../../../Documents/%E5%8F%AF%E6%84%9B%E3%81%84%E5%BA%A7%E3%82%8A%E3%83%84%E3%83%BC%E3%83%AB%E5%88%A9%E7%94%A8%E8%A6%8F%E7%B4%84%EF%BC%88%E6%97%A5%E6%9C%AC%E8%AA%9E%E7%89%88%EF%BC%89.pdf)
- [English · PDF](../../../Documents/KawaiiSettingTermsOfUse%28English%29.pdf)
