# Kawaii Sitting

3.0.0 · Ikke utgitt ennå

Velg mellom 26 positurer for VRChat. Settene for kvinner og menn har hver 3 positurer for stol og 6 for gulv. De deler 8 positurer for å ligge eller bukke.

- [Produktside på BOOTH](https://yunisaki.booth.pm/items/3611536)
- [Endringslogg](CHANGELOG.md)

## Oppdatering fra eldre versjoner

1. Lagre den gjeldende scenen, sikkerhetskopier hele Unity-prosjektet og arbeid i en kopi.
2. Hvis du installerte den gamle versjonen direkte på avataren, beholder du de gamle innstillingene inntil videre. La integrasjonsprefaben stå på sin opprinnelige plass.
3. Hvis du bruker Kawaii Posing, oppdaterer du det først til 3.2.1 eller nyere i ALCOM eller VCC.
4. Importer installasjonsprogrammet som beskrevet nedenfor. Kontroller produktnavnet i «Overfør fra forrige versjon». Hvis det finnes avatardata, kontrollerer du også hvor de flyttes. Overføringen stopper hvis programmet finner filer som er lagt til eller endret.
5. Bare med ditt samtykke flytter programmet `UserGeneratedData`, hvis mappen finnes, til `Assets/UniSakiStudio/KawaiiSitting_UserGeneratedData` for å ta vare på dataene. Deretter flyttes den gamle mappen `Assets/UniSakiStudio/KawaiiSitting` og filen `KawaiiSitting.meta` til papirkurven før den nye versjonen legges til. Avbryter du, beholdes de gamle dataene uendret.

Den gamle integrasjonsprefaben og den nye har samme GUID. Referanser kan midlertidig slutte å fungere. Ikke overskriv scener eller prefaber før installasjonen er fullført og opprinnelige plasseringer og referanser er gjenopprettet. Ikke legg til en allerede plassert prefab på nytt.

**Hvis du installerte den gamle versjonen direkte**, installerer du den nye pakken, høyreklikker på avataren i Hierarchy og velger “Unisaki Studio” → “Legg til Kawaii Sitting (kvinnelig)” eller “Legg til Kawaii Sitting (mannlig)”. Kontroller innstillingene som vises før forhåndsbyggingen, og bekreft at de skal fjernes. Hvis du avbryter, legges ikke verktøyet til på avataren.

Dette gjelder de gamle innstillingene for Base-laget, menyene og parameterne. Avataren får kopier av de nødvendige menyene og parameterne. Originalfilene beholdes.

Hvis det nye verktøyet allerede er på plass, kan du fjerne de gamle innstillingene i Inspector for avataren eller Kawaii Sitting. Hvis andre produkter bruker de samme innstillingene, følger du veiledningen på skjermen uten å fjerne alt samtidig.

## Installasjon

1. Pakk ut ZIP-filen du kjøpte, og importer `可愛い座りツール.unitypackage` i Unity. Følg veiledningen for å sette opp lisensen og pakkene.
2. Høyreklikk på avataren i Hierarchy og velg “Legg til Kawaii Sitting (kvinnelig)” eller “Legg til Kawaii Sitting (mannlig)” under “Unisaki Studio”. Forhåndsvis positurene i Inspector før du laster opp avataren.

Oppdater dette produktet og Unisaki Posing System sammen i ALCOM eller VCC.

Unisaki Posing System `^3.3.4`

Krever Unity 2022.3, VRChat Avatars SDK 3.10.4 eller nyere, Modular Avatar 1.x fra 1.16.2 og NDMF 1.x fra 1.14.8. Oppdater nødvendige pakker sammen i VCC eller ALCOM.

## Grunnleggende spillkontroller

Velg en positur for hver stilling (stol, gulv og liggende) i Expressions. Bytt mellom dem ved å endre hodehøyden. Stoler uten Sit-handling fungerer også.

| Meny | Positurer |
| --- | --- |
| [Stol] kvinne | Vanlig sittestilling · Kryssede ben · Stå på knærne |
| [Gulv] kvinne | Skredderstilling · Sitte på hælene · Bena ut · Knærne opp · Ett kne opp · W-sitting |
| [Stol] mann | Vanlig sittestilling · Kryssede ben · Stå på knærne |
| [Gulv] mann | Skredderstilling · Sitte på hælene · Bena ut · Knærne opp · Ett kne opp · Kryssede ankler |
| Sovestillinger | Kaster seg ned · Bukke på kne · På ryggen · Ligge med bena i kors · Sjøstjerne · På magen · Armpute H · Armpute V |

Slå låsene for hode, armer og føtter av og på for å velge hvilke kroppsdeler som skal følge sporingen. Med «Lås føtter» kan du bevege hodet mens underkroppen holder posituren. Hvis du vil speilvende en positur eller justere høyden, aktiverer du de tilsvarende funksjonene i Unity på forhånd.

## Hvor innstillingene finnes

| Fane | Viktigste innstillinger |
| --- | --- |
| Funksjoner | Tillegg i spillmenyen, Fotomodus, pust, ikonbilder og kontroll av parameterforbruk |
| Positurer | Positurer som brukes, søk, tillegging, sortering, forhåndsvisning og Animasjonsjustering |
| Avataroppsett | Kroppskorrigering, import av opprinnelig positur og egne bevegelser, forhåndsinnstillinger |

Slå på funksjonene du trenger før du laster opp. Elementer med «Åpne innstillinger» kan vise detaljerte innstillinger under seg.

## Visningsspråk og dokumentasjon uten nett

Velg språk med «Language / 言語» øverst i Inspector. Ett valg styrer både Inspector og den genererte VRChat-menyen. Last opp avataren på nytt for å endre språket i spillet.

Uten valg brukes datamaskinens språk, eller engelsk hvis språket ikke støttes. Windows, macOS og Linux støttes. Siste valg lagres i EditorPrefs og brukes i andre prosjekter for samme OS-bruker på denne maskinen. Alle positurverktøy og avatarer bruker samme språk. En endring i Inspector for et hvilket som helst verktøy oppdaterer den felles innstillingen; språkvalg for enkeltavatarer ignoreres. Det synkroniseres ikke til andre maskiner. Lisenslagringen endres ikke. Språkknappen vises bare ved den første installasjonsbekreftelsen hvis ingen språk er lagret. Senere språkendringer gjøres i Inspector.

[🌐](../index.html)

## Kontrollere og justere positurer

Med «Forhåndsvisning» på hver positur under «Positurer» kan du vise posituren i Scene. Åpne «Animasjonsjustering» for å justere kroppsretning og ledd mens du forhåndsviser, og lagre resultatet.

Søk etter positurnavn, tillegging av flere animasjoner og endring av rekkefølgen gjøres også under «Positurer». Deaktiver eller slett positurer du ikke trenger.

Hurtigforhåndsvisningen kjører ikke byggeprosessen til MA og NDMF, så kontroller også sluttresultatet, inkludert antrekk og andre systemer, etter at avataren er bygget.

### Tilpasning til kroppsbygning

Medfølgende automatisk lemjustering kan brukes, men alle positurer trenger ikke IK. «Aktiver automatisk justering av armer og ben» styrer helheten i animasjonsjusteringen, og «Aktiver IK for denne posituren» styrer enkeltposituren.

«Lagre IK i justeringer» skriver gjeldende automatisk resultat til ny justeringsanimasjon og slår av positurens IK for videre manuelt arbeid. Krever aktiv automatisk justering globalt og for posituren, med relevante IK-innstillinger.

### Ikonbilder for positurer

Slå på «Generer positurikoner» under «Funksjoner» for å legge til bilder av positurene i spillmenyen. Byggingen tar tilsvarende lengre tid fordi bildene må genereres. Slå på «Reduser ikonstørrelsen» hvis du vil spare plass. Positurikoner genereres ikke for Android.

### Fothøyde og Gulvhøyde

Slå på elementene du vil bruke under «Funksjoner > Menyfunksjoner» i Unity, så legges de til i menyen «Innstillinger» i VRChat.

- **Fothøyde**: justerer høyden på fotsiden mens hodets posisjon beholdes. Bruk den når føttene synker ned i eller svever over gulvet, eller når du vil tilpasse høyden til partneren.
- **Gulvhøyde**: flytter hele kroppen, også hodet, opp og ned. 50% er opprinnelig høyde, 0% er 3m lavere og 100% er 3m høyere. Sett verdien tilbake til rundt 50% for å gå tilbake til utgangspunktet.

### Fotomodus

Flytt avataren dit du kan se den, juster retningen og ta bilder.

1. Slå på «Funksjoner > Menyfunksjoner > Fotomodus» i Unity.
2. Åpne «Fotomodus» i VRChat, og velg posituren du vil bruke under «Velg positur».
3. Bruk «Avstand» til å flytte avataren opptil 3m fremover. Når avstanden er større enn 0, vender avataren seg mot deg.
4. Roter den med «Retning», og slå ved behov på «Lås føtter» når posisjonen er riktig. Føttene låses ikke automatisk ved start, så du kan justere posisjonen først.
5. Trykk «Avslutt foto» når du er ferdig. Avstand og retning tilbakestilles, og fotlåsen oppheves.

Hvis du har lagt til «Gester av» i menyen, kan du bytte håndform også i Fotomodus.

Når du bare endrer posisjon og retning på din egen skjerm, brukes ingen synkroniserte parametere for Fotomodus. Hvis andre også skal se samme posisjon og retning, slår du på «Funksjoner > Praktiske funksjoner > Synkroniser Fotomodus» i Unity.

Hvis ditt eget hode skjules når det kommer nær og gjør det vanskelig å ta bilder, slår du på «Behold hodet synlig i Fotomodus». Innstillingen gjelder din egen visning mens du fotograferer, og visningen går tilbake til normalen etterpå.

### Speilvend og Gester av

- **Speilvend**: slå på «Funksjoner > Menyfunksjoner > Speilvend», og bytt venstre og høyre i posituren fra VRChat-menyen.
- **Gester av**: slå på «Funksjoner > Menyfunksjoner > Gester av». Når det er aktivert i VRChat, beholdes fingerformene som er angitt i posituren, også når du griper om kontrollerne.

### Redusere positurforvrengning fra hoderotasjon

Slå på «Funksjoner > Praktiske funksjoner > Reduser positurforvrengning fra hoderotasjon». Bruk det når kroppens positur forvrenges fordi hoderetningen avviker fra den opprinnelige posituren etter at hodelåsen er opphevet.

## Forhåndsbygg

Med «Oppdater forhåndsbygget» lagres de genererte menyene og animasjonene, slik at de kan gjenbrukes når avataren bygges, og byggingen går raskere. Uten forhåndsbygg genereres de nødvendige dataene under den vanlige byggingen.

Når du har endret positurer eller funksjoner, bør du se på «Kontroller innstillinger» i Inspector og oppdatere forhåndsbygget hvis du bruker det. Det genererte resultatet oppdateres ikke selv om du skjuler en advarsel.

## Merknader om bruk

- Positurlås med helkroppssporing støttes ikke.
- Kroppsbygning, klær og avatarendringer kan kreve ekstra tilpasning.
- Spesielle Base-lag og andre positursystemer kan gi uventet samordning. Kontroller «Avataroppsett > Samordne sporingslåser med andre verktøy» ved låseproblemer.
- Fotomodus-bevegelse/rotasjon og Gulvhøyde korrigerer også standard-/egne bevegelser uten valgt positur. Kontroller synspunkt og erstattede standardbevegelser i selve VRChat-klienten.
- Deaktiver VRChats hvilebevegelse påvirker standard hvileanimasjon, ikke alle andre årsaker til svai.

Ved feilrapportering: oppgi produkt-/Unisaki Posing System-versjoner, Unity/VRChat SDK/Modular Avatar/NDMF-versjoner, avatar, trinn for gjenskaping og Console-feil.

[https://help.unisakistudio.jp/](https://help.unisakistudio.jp/)

## Bruksvilkår

Bruk dette produktet først etter at du har godtatt bruksvilkårene, som er utarbeidet med VN3-lisensen.

- [日本語 · PDF](../../../Documents/%E5%8F%AF%E6%84%9B%E3%81%84%E5%BA%A7%E3%82%8A%E3%83%84%E3%83%BC%E3%83%AB%E5%88%A9%E7%94%A8%E8%A6%8F%E7%B4%84%EF%BC%88%E6%97%A5%E6%9C%AC%E8%AA%9E%E7%89%88%EF%BC%89.pdf)
- [English · PDF](../../../Documents/KawaiiSettingTermsOfUse%28English%29.pdf)
