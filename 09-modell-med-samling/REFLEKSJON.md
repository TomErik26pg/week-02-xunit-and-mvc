# Arbeidslogg – Oppdragstavlen: test modellen før menyen

## Før koding

Min forventning og begrunnelse:
Forventet at 3 av 4 tester ville kjøre, men siste ville feile da .Complete() ikke var implementert og alltid returnerte false.

## Forsøk

Handling / testnavn | Forventet | Faktisk | Hva lærte jeg?
---|---|---|---
Add_TwoTasks_AssignsIdsAndStoresTitles | oppdrag får ID 1 og 2 | bestått | tavlen gir oppdrag unik ID
Complete_KnownId_CompletesOnlySelectedTask | riktig oppdrag utføres | feilet før implementering | Complete() ikke implementert enda
Complete_UnknownId_DoesNotChangeTasks | ukjent ID gir false | bestått | ukjent ID endrer ikke oppdragene
GetAll_ReturnsCollectionCopy | tømmin av kopi påvirker ikke tavle | bestått | GetAll() gir oss en ny liste
NewBoard_IsEmpty | ny tavle opprettes tom | bestått | nylig opprettet tavle starter uten oppdrag
Complete_SameTaskTwice | begge kall gir true | bestått | oppdrag kan 'fullføres' felere ganger
TwoBoards_HaveIndependentTasks | tavlene har uavhengige tasks | bestått | hver tavle har sin egen håndterin av ID'er
GetAll_ReturnSameTaskObjects | Assert.Same() består | bestått | listen kopieres, men ikke objektene

## Etterpå

Hvilke filer endret jeg, og hvorfor?
MissionBoard.cs implementerte Complete()
ExerciseTests.cs la til 4 nye tester for kontroll av oppdragstavlen

Svar på refleksjonsspørsmålene:
Q: Hvorfor bør MissionBoard bruke MissionTask.Complete() i stedet for å lage sin egen fullføringsregel?
A: MissionTask har allerede ansvaret for å fullføre seg selv, så lar oss unngå repetisjon og enklere å forholde seg til en kilde.

Q: Hva beskytter listekopien fra GetAll() mot, og hva beskytter den ikke mot?
A: Beskytter mot at andre endrer listen direkte, bruk av Clear() på GetAll() endrer ikke tavlens egne liste tømt.
    Beskytter IKKE selve MissionTask-objektene, listene her inneholder referanse til de samme objektene.

Q: Hva er forskjellen mellom å sammenligne verdier med Assert.Equal() og å kontrollere referanseidentitet med Assert.Same()?
A: Equal() kontrollerer om to verdier er samme.
    Same() kontrollerer om to verdier peker på samme objekt (i minnet(?))

Q: Hvorfor bør hver test opprette sin egen MissionBoard?
A: Fordi hver test skal være uavhengig av resultatet fra de andre, ved å opprette ny tavle for hver test har vi en "clean start" og best mulig kontroller over testen.