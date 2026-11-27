# Arbeidslogg – Skill oppskytingsregelen fra konsollen

## Før koding

Min forventning og begrunnelse:
Enkel refaktorering med å skille på ansvarsfordeling for forskjellige klasser/filer.

## Forsøk

Handling / testnavn | Forventet | Faktisk | Hva lærte jeg?
---|---|---|---
Kjører eksisterende tester | en test bør feile | testen med < 50 drivstoff feilet | 
utvidet testtilfeller | fem testtilfeller | fem testtilfeller kjørt |
implementerte CanLaunch() | 5 tester bør bestå | 5 tester bestod |
endret program.cs | konsollen skal bruke modellen | program.cs bruker nå LauncPolicy.CanLaunch() | 
test konsollapplikasjon | tre forventede resultater | resultater samsvaret med forventninger | konsoll applikasjon bruker modellen riktig

## Etterpå

Hvilke filer endret jeg, og hvorfor?
ExerciseTests.cs la til tre testtilfeller for å kontrollere flere kombinasjoner
LaunchPolicy.cs implementerte CanLaunch() så den sjekker fuel og safetyApproved og returnerer en bool
Program.cs erstattet lokale oppskytingsregeln ved nylig introdusert implementering i LaunchPloicy.CanLaunch()

Svar på refleksjonsspørsmålene:
Q: Hvorfor er det enklere å teste LaunchPolicy.CanLaunch() når metoden ikke bruker Console?
A: Metoden kan testes direkt ved å sende inn forskjellige test verdier fortløpende uten å måtte simulere brukerinput eller lese konsollutskrifter.

Q: Hvorfor bør oppskytingsregelen bare finnes ett sted?
A: Unngå duplisering og potensielt drift, trengs bare patches et sted om den skal endres ved senere anledning og reduserer risiko for at forskjellige deler av programmet kan endre opp med forskjellige regler.

Q: Hva er forskjellen på det enhetstestene kontrollerer, og det du kontrollerer når du kjører konsollapplikasjonen?
A: Enhetstestene kontrollerer selve forretningsregelen i LaunchPolicy.CanLaunch(), konsollapplikasjonen kontrollerer også brukerinput blir lest korrekt og at modellen blir kalt med riktige verdier og riktig resultat melding blir skrevet ut.

Q: Hvorfor er det ikke nok å lage egne mapper for Model, View og Controller hvis forretningsreglene fortsatt er blandet med resten av koden?
A: Mappestrukturen i seg selv har ingenting å si på hvordan koden fungerer, det er ansvarsfordelingen i selve koden som er viktig. Om forretningsregelen ligger i en tilfeldig kodefil, f.eks i konsollkoden som den gjorde her, har vi ikke "separation of responsibility", skille mellom ansvarsområdert.
