# Arbeidslogg – Oppdragskort: første Red–Green–Refactor

## Før koding

Min forventning og begrunnelse:
Syntes TDD virker litt bakvendt, føles unaturlig å skrive tester for funksjonalitet som ikke eksisterer ennå.
Forstår dog at meningen er å definere forventet oppførsel før implementasjonen skrives.

## Forsøk

Handling / testnavn | Forventet | Faktisk | Hva lærte jeg?
---|---|---|---
Constructor_PreservesDataAndStartsIncomplete | Riktig ID, tittel og IsCompleted == false | bestod | constructor fungerer som forventet
Complete_SetsIsCompletedToTrue | IsCompleted == true | Feilet, verdien var fortsatt false | Testen viste at Complete() manglet fullstend implementasjon
Implementerte Complete() | forrige test skulle nå bestå | testen bestod | måtte bare sette IsCompleted = true
Complete_CalledTwice | Oppdrag forblir utført, ID og tittel forblir uendret | test bestod | gjentatte kall til Complete() påvirker ikke noe negativt

## Etterpå

Hvilke filer endret jeg, og hvorfor?
ExerciseTests.cs la til to tester for fullføring og gjentatt fullføring.
MissionTask.cs implementerte Complete() etter sjekk av rød test.

Svar på refleksjonsspørsmålene:
Q: Hvorfor skrev du fullføringstesten før du implementerte Complete()?
A: Definere hva metoden skal gjøre, testen fungerer som dokumentasjon/beskrivelse av forventet oppførsel.

Q: Hvorfor var det positivt at testen først feilet?
A: Viser at testen faktisk kontrollerte funksjonaliteten som manglet, og vi kunne da mer sikkert vite hva som måtte rettes opp.

Q: Hvorfor er det å implementere Complete() en funksjonsendring og ikke refaktorering?
A: Refaktorering er å endre eksisterende kode uten å endre funksjonalitet, her la vi til ny funksjonalitet (uten å endre eksisterende kode da det var ingen).

Q: Hvorfor trenger du ikke nødvendigvis endre koden i Refactor-fasen?
A: Koden er allerede enkel og leselig, refaktorering skal hjelpe til med å gjøre kode forståelig og ikke utføres for å utføres.
