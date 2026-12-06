# Arbeidslogg – Kontrolleren: koble sammen en hel konsollapp

## Før koding

Min forventning og begrunnelse:
Tester og kode vil fungere fint, men menyvalg 3 vil ikke ha forventet funksjonalitet da implementering ikke er fullført.
Inneholder kun enn så lenge en debug-streng som blir printet til konsoll.

## Forsøk

Handling / testnavn | Forventet | Faktisk | Hva lærte jeg?
---|---|---|---
initial run | alle fire tester består | bestått | modellen fungerte som forventet
menyvalg 3 før implementering | temp string print | temp string i konsoll | funksjonalitet er ikke koblet inn, bare en debug/temp string
menyvalg 2 før oppdrag opprettet | ingen oppdrag | ingen oppdrag | ShowTasks() håndterer tom liste
menyvalg 1 oprett "Sjekk antenne" | oppretter oppdrag 1 | oppdrag opprettet med ID1 | Modellen lagrer oppdrag og tildeler ID automatisk
Menyvalg 2 | oppdrag 1 vises med status "Venter" | vises med riktig status | View henter of viser oppdragene
Menyvalg 3 og skriv ID 1 | Oppdrag 1 fullførest | Oppdrag 1 fullført | Kontrolleren sender iden til modellen
Menyvalg 2 etter fullføring | oppdrag vises med oppdatert status | oppdrag 1 viser status "Fullført" | endring i modell beholdes mellom menyvalg
Menyvalg 3 og skriv 'abc' | Finner ikke oppdrag | oppdrag ikke funnet | Forventer et tall, int.TryParse() sjekker om string kan gjøres om til heltall
Menyvalg 3 og skriv '99' | Finner ikke oppdrag | oppdrag ikke funnet | ID'en finnes så modell returnerer 'false'
Menyvalg 9 | Ukjent menyvalg | ukjent menyvalg | går til default switch case da case 9 ikke er definert
Menyvalg 0 | programmet avsluttes | programmet avsluttes | menyløkke stoppes og program avsluttes
kjøre modelltester | alle tester består | bestått | endringer i kontrolleren påvirket ikke eksisterende funksjonalitet


## Etterpå

Hvilke filer endret jeg, og hvorfor?
Endret MissionController.cs
Implementerte CompleteTask() slik at den leser en ID fra brukeren
Bruker int.TryParse() for å sjekke om mottatt input kan gjøres om til et heltall eller ei

Svar på refleksjonsspørsmålene:
1: Hvorfor er det viktig at Program.cs oppretter MissionBoard bare én gang før menyløkken starter?
Fordi vi ønsker å beholde samme oppdrag gjennom hele programkjøringen.
Hvis vi oppretter et nytt missionboard for hver runde i menyløkka vil oppdragene fra forrige runde forsvinne.
Ved bruk av kun 1 objekt, kan vi legge til, vise, og fullføre de samme oppdragene.

2: Hvorfor bruker vi TryParse før vi kaller MissionBoard.Complete()?
For å kontrollere at brukeren sin input faktisk er et heltall.
MissionBoard.Complete() forventer ID av datatype int, hvis brukeren skriver f.eks bokstaver kan vi gi feedback via en feilmelding i stedet for å sende ugyldig input til modellen.

3: Hvorfor skal kontrolleren ikke selv lete gjennom listen med oppdrag og endre IsCompleted?
Modellen har ansvaret for oppdragene og reglene som gjelder for dem.
Kontrolleren skal bare håndtere brukerens valg og bestemme hvilke metode som skal brukes.

4: Hvorfor kan modelltestene fortsatt være grønne selv om menyvalg 3 ikke fungerer?
Modelltestene bare tester funksjonalitet i MissionBoard, de tester ikke om menyvalgene i kontrolleren er koblet opp korrekt.

5: Hva er ansvaret til Model, View og Controller når brukeren fullfører et oppdrag?
VIEW: Leser IDen fra bruker input og viser meldinger og resultater
CONTROLLER: Mottar bruker input, kontrollerer IDen er gyldig heltall og bestemmer hva som skal skje.
MODEL: Finner oppdraget med riktig ID og endrer statusen til Fullført hvis oppdraget finnes
