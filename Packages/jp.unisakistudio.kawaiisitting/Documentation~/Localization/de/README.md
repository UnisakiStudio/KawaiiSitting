# Kawaii Sitting

3.0.0 · Noch nicht veröffentlicht

Wähle aus 26 Posen für VRChat. Das weibliche und das männliche Set bieten jeweils 3 Stuhlposen und 6 Bodenposen. Sie teilen sich 8 Posen zum Hinlegen oder Verbeugen.

- [BOOTH-Produktseite](https://yunisaki.booth.pm/items/3611536)
- [Änderungsverlauf](CHANGELOG.md)

## Aktualisierung älterer Versionen

1. Speichere die aktuelle Szene, sichere dein gesamtes Unity-Projekt und arbeite mit einer Kopie.
2. Hast du die alte Version direkt dem Avatar hinzugefügt, behalte ihre Einstellungen zunächst bei. Lass ein vorhandenes Integrations-Prefab an seinem Platz.
3. Falls du Kawaii Posing nutzt, aktualisiere es zuerst in ALCOM oder VCC auf 3.2.1 oder höher.
4. Importiere das Installationsprogramm wie unten beschrieben. Prüfe im Dialog „Migration von der Vorversion“ den Produktnamen und bei vorhandenen Avatardaten auch deren Zielordner. Die Migration stoppt, wenn hinzugefügte oder geänderte Dateien gefunden werden.
5. Nur mit deiner Zustimmung wird `UserGeneratedData`, falls vorhanden, zur Sicherung nach `Assets/UniSakiStudio/KawaiiSitting_UserGeneratedData` verschoben. Anschließend verschiebt das Installationsprogramm den alten Ordner `Assets/UniSakiStudio/KawaiiSitting` und die Datei `KawaiiSitting.meta` in den Papierkorb und fügt die neue Version hinzu. Beim Abbrechen bleiben die alten Daten erhalten.

Das bisherige Integrations-Prefab und das neue Prefab haben dieselbe GUID. Verweise können vorübergehend fehlen. Überschreibe Szenen oder Prefabs erst, wenn die Installation abgeschlossen ist und die ursprüngliche Platzierung und alle Verweise wiederhergestellt sind. Füge vorhandene Prefabs nicht erneut hinzu.

**Bei einer Direktinstallation der alten Version** installierst du das neue Paket, klickst in der Hierarchy mit der rechten Maustaste auf den Avatar und wählst “Unisaki Studio” → “Kawaii Sitting (weiblich) hinzufügen” oder “Kawaii Sitting (männlich) hinzufügen”. Prüfe vor der Vorberechnung die angezeigten Einstellungen und bestätige das Entfernen. Beim Abbrechen wird das Tool dem Avatar nicht hinzugefügt.

Betroffen sind die alten Einstellungen des Base-Layers, Menüs und Parameter. Dem Avatar werden Kopien der benötigten Menüs und Parameter zugewiesen. Die Originaldateien bleiben erhalten.

Ist das neue Tool schon vorhanden, kannst du die alten Einstellungen im Inspector des Avatars oder von Kawaii Sitting entfernen. Bei Einstellungen, die auch andere Produkte nutzen, folge den Hinweisen auf dem Bildschirm, ohne alles auf einmal zu entfernen.

## Installation

1. Entpacke die gekaufte ZIP-Datei und importiere `可愛い座りツール.unitypackage` in Unity. Folge den Anweisungen zur Einrichtung der Lizenz und der Pakete.
2. Klicke in der Hierarchy mit der rechten Maustaste auf den Avatar und wähle unter “Unisaki Studio” den Eintrag “Kawaii Sitting (weiblich) hinzufügen” oder “Kawaii Sitting (männlich) hinzufügen”. Prüfe die Posen in der Vorschau im Inspector, bevor du den Avatar hochlädst.

Aktualisiere dieses Produkt und Unisaki Posing System gemeinsam in ALCOM oder VCC.

Unisaki Posing System `^3.3.4`

Benötigt werden Unity 2022.3, VRChat Avatars SDK ab 3.10.4, Modular Avatar 1.x ab 1.16.2 und NDMF 1.x ab 1.14.8. Aktualisiere erforderliche Pakete gemeinsam mit VCC oder ALCOM.

## Grundlegende Bedienung im Spiel

Wähle in Expressions je eine Pose für Stuhl, Boden und Liegen. Ändere die Kopfhöhe, um zwischen den Posen zu wechseln. Das klappt auch auf Stühlen ohne Sit-Aktion.

| Menü | Posen |
| --- | --- |
| [Stuhl] Frau | Einfach sitzen · Beine überschlagen · Aufrecht knien |
| [Boden] Frau | Schneidersitz · Fersensitz · Beine ausgestreckt · Knie angezogen · Ein Knie hoch · W-Sitz |
| [Stuhl] Mann | Einfach sitzen · Beine überschlagen · Aufrecht knien |
| [Boden] Mann | Schneidersitz · Fersensitz · Beine ausgestreckt · Knie angezogen · Ein Knie hoch · Knöchel gekreuzt |
| Schlafposen | Niederwerfung · Kniende Verbeugung · Rückenlage · Liegen, Beine gekreuzt · Seestern · Bauchlage · Armkissen R · Armkissen L |

Mit den Fixierungen für Kopf, Arme und Füße legst du fest, welche Körperteile deinem Tracking folgen. Mit „Füße fixieren“ kannst du den Kopf bewegen, während der Unterkörper seine Pose behält. Wenn du eine Pose spiegeln oder ihre Höhe anpassen möchtest, aktiviere die entsprechenden Funktionen vorher in Unity.

## Wo du Einstellungen findest

| Tab | Wichtigste Einstellungen |
| --- | --- |
| Funktionen | Menüfunktionen im Spiel, Fotomodus, Atmung, Icon-Bilder und Prüfung des Parameterverbrauchs |
| Posen | Verwendete Posen, Suche, Hinzufügen, Sortieren, Vorschau und Animationsanpassung |
| Avatareinrichtung | Körperkorrektur, Übernahme der ursprünglichen Haltung und eigener Bewegungen, Voreinstellungen |

Schalte vor dem Upload die benötigten Funktionen ein. Bei Einträgen mit „Einstellungen öffnen“ lassen sich darunter ausführliche Einstellungen anzeigen.

## Anzeigesprache und Offline-Dokumentation

Wähle die Anzeigesprache oben im Inspector unter „Language / 言語“. Die Auswahl gilt zugleich für den Inspector und die erzeugten VRChat-Menüs. Lade den Avatar erneut hoch, um die Sprache im Spiel zu ändern.

Ohne ausdrückliche Auswahl wird die Computersprache verwendet; nicht unterstützte Sprachen verwenden Englisch. Windows, macOS und Linux werden unterstützt. Die letzte Auswahl wird in EditorPrefs gespeichert und für andere Projekte desselben Betriebssystembenutzers auf diesem Computer wiederverwendet. Alle Posenwerkzeuge und Avatare verwenden dieselbe Sprache. Eine Änderung im Inspector eines beliebigen Werkzeugs aktualisiert die gemeinsame Einstellung; avatarbezogene Sprachauswahlen werden ignoriert. Andere Computer werden nicht synchronisiert. Die Lizenzspeicherung bleibt unverändert. Die Sprachschaltfläche erscheint nur bei der ersten Installationsbestätigung, wenn noch keine Sprache gespeichert ist. Spätere Sprachänderungen erfolgen im Inspector.

[🌐](../index.html)

## Posen prüfen und anpassen

Mit „Vorschau“ bei jeder Pose unter „Posen“ zeigst du die Haltung in der Scene an. Über „Animationsanpassung“ kannst du während der Vorschau Körperausrichtung und Gelenke anpassen und das Ergebnis speichern.

Auch die Suche nach Posennamen, das Hinzufügen mehrerer Animationen und das Ändern der Reihenfolge erledigst du unter „Posen“. Deaktiviere oder lösche Posen, die du nicht brauchst.

Die Schnellvorschau führt den Build von MA und NDMF nicht aus. Prüfe den Endzustand einschließlich Outfits und anderer Gimmicks deshalb auch nach dem Avatar-Build.

### Anpassung an den Körperbau

Die mitgelieferte automatische Anpassung ist nutzbar, aber nicht jede Pose benötigt IK. „Automatische Gliedmaßenanpassung aktivieren“ im Anpassungsfenster gilt insgesamt, „IK für diese Pose aktivieren“ nur einzeln.

„IK in Anpassungen übernehmen“ schreibt das aktuelle automatische Ergebnis in eine neue Anpassungsanimation und deaktiviert die IK der Pose. Danach kannst du manuell verfeinern. Globale und posenspezifische Automatik müssen aktiv und anwendbare IK-Einstellungen vorhanden sein.

### Icon-Bilder der Posen

Mit „Posen-Icons erzeugen“ unter „Funktionen“ erhalten die Einträge im Spielmenü Bilder der Posen. Der Build dauert um die Zeit für die Bilderzeugung länger. Wenn du Speicherplatz sparen möchtest, schalte „Icongröße verringern“ ein. Für Android werden keine Posen-Icons erzeugt.

### Fußhöhe und Bodenhöhe

Schalte in Unity unter „Funktionen > Menüfunktionen“ die gewünschten Einträge ein; sie werden dann dem Menü „Einstellungen“ in VRChat hinzugefügt.

- **Fußhöhe**: Passt die Höhe der Fußseite an, während die Kopfposition erhalten bleibt. Nützlich, wenn die Füße im Boden versinken oder schweben oder wenn du die Höhe an dein Gegenüber angleichen möchtest.
- **Bodenhöhe**: Verschiebt den ganzen Körper einschließlich des Kopfes nach oben oder unten. 50% ist die ursprüngliche Höhe, 0% liegt 3m tiefer und 100% 3m höher. Stelle zum Zurücksetzen wieder etwa 50% ein.

### Fotomodus

Du kannst deinen Avatar an eine Stelle bewegen, an der du ihn siehst, seine Richtung anpassen und Fotos aufnehmen.

1. Schalte in Unity „Funktionen > Menüfunktionen > Fotomodus“ ein.
2. Öffne in VRChat „Fotomodus“ und wähle unter „Pose wählen“ die gewünschte Pose.
3. Mit „Abstand“ bewegst du den Avatar bis zu 3m nach vorn. Ist der Abstand größer als 0, wendet sich der Avatar dir zu.
4. Drehe ihn mit „Richtung“ und schalte bei Bedarf „Füße fixieren“ ein, sobald die Position stimmt. Zu Beginn werden die Füße nicht automatisch fixiert, sodass du die Position vorher anpassen kannst.
5. Drücke nach dem Fotografieren „Foto beenden“. Abstand und Richtung werden zurückgesetzt und die Fußfixierung wird aufgehoben.

Wenn du „Gesten aus“ zum Menü hinzugefügt hast, kannst du die Handform auch im Fotomodus wechseln.

Wenn du Position und Richtung nur auf deinem eigenen Bildschirm änderst, verbraucht der Fotomodus keine synchronisierten Parameter. Sollen auch andere dieselbe Position und Richtung sehen, schalte in Unity „Funktionen > Komfortfunktionen > Fotomodus synchronisieren“ ein.

Wenn dein eigener Kopf ausgeblendet wird, sobald er nahe kommt, und das Fotografieren erschwert, schalte „Kopf im Fotomodus sichtbar halten“ ein. Das gilt für deine eigene Ansicht während des Fotografierens; danach wird wieder die normale Darstellung verwendet.

### Spiegeln und Gesten aus

- **Spiegeln**: Schalte „Funktionen > Menüfunktionen > Spiegeln“ ein und wechsle im VRChat-Menü zwischen linker und rechter Ausführung der Pose.
- **Gesten aus**: Schalte „Funktionen > Menüfunktionen > Gesten aus“ ein. Ist die Option in VRChat aktiv, bleiben die in der Pose festgelegten Fingerhaltungen auch dann erhalten, wenn du die Controller greifst.

### Verformungen durch Kopfdrehung verringern

Schalte „Funktionen > Komfortfunktionen > Verformungen durch Kopfdrehung verringern“ ein. Nützlich, wenn sich beim Lösen der Kopffixierung die Körperhaltung verformt, weil die Kopfrichtung von der ursprünglichen Pose abweicht.

## Vorberechnung

Mit „Vorberechnung aktualisieren“ speicherst du die erzeugten Menüs und Animationen, damit sie beim Avatar-Build wiederverwendet werden und der Build schneller abläuft. Auch ohne Vorberechnung werden die benötigten Daten beim normalen Build erzeugt.

Sieh nach Änderungen an Posen oder Funktionen unter „Einstellungen prüfen“ im Inspector nach und aktualisiere die Vorberechnung, falls du sie verwendest. Das Ausblenden einer Warnung aktualisiert das erzeugte Ergebnis nicht.

## Nutzungshinweise

- Posenfixierung mit Ganzkörper-Tracking wird nicht unterstützt.
- Körperbau, Kleidung und Avataränderungen können weitere Anpassungen erfordern.
- Besondere Base-Layer oder andere Haltungssysteme können sich unerwartet verhalten. Bei Fixierungsproblemen prüfe „Avatareinrichtung > Tracking-Fixierungen mit anderen Werkzeugen integrieren“.
- Fotomodus und Bodenhöhe korrigieren auch normale/eigene Bewegungen ohne gewählte Pose. Prüfe Blickposition und Verhalten ersetzter Standardbewegungen im VRChat-Client.
- „VRChat-Schwanken im Stand deaktivieren“ betrifft Standardleerlauf, nicht sämtliche anderen Bewegungsursachen.

Gib bei Fehlermeldungen die Versionen des Produkts und Unisaki Posing System, Unity, VRChat SDK, Modular Avatar und NDMF, den Avatar, Reproduktionsschritte und die Console-Fehler an.

[https://help.unisakistudio.jp/](https://help.unisakistudio.jp/)

## Nutzungsbedingungen

Verwende dieses Produkt erst, nachdem du den mit der VN3-Lizenz erstellten Nutzungsbedingungen zugestimmt hast.

- [日本語 · PDF](../../../Documents/%E5%8F%AF%E6%84%9B%E3%81%84%E5%BA%A7%E3%82%8A%E3%83%84%E3%83%BC%E3%83%AB%E5%88%A9%E7%94%A8%E8%A6%8F%E7%B4%84%EF%BC%88%E6%97%A5%E6%9C%AC%E8%AA%9E%E7%89%88%EF%BC%89.pdf)
- [English · PDF](../../../Documents/KawaiiSettingTermsOfUse%28English%29.pdf)
