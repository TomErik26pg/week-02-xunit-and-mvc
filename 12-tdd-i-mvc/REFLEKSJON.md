# Arbeidslogg – Nytt behov: vis bare ufullførte oppdrag

## Før koding

Min forventning og begrunnelse:
Forventet eksisterende funksjoner skulle fungere, men at GetPending() ikke ville siden metoden ikke er implementert.
En av testene vil feile fordi metoden ikke returnerte riktig liste.

## Forsøk

Handling / testnavn | Forventet | Faktisk | Hva lærte jeg?
---|---|---|---
run initial tests | en test skal feile | en test feilet | eksisterende implementering av GetPending() oppfyller ikke kravene
test A: tom tavle | GetPending() returnerer tom liste | bestått | tom liste er gyldig resultat, selv om metoden ikke er ferdig implementert
test B: to ufullførte oppdrag | begge oppdrag returneres | bestått | metoden finner og returnerer alle oppdrag som ikke er fullført
Implementert GetPending() | bare ufullførte oppdrag ska returneres | bestått, bruker FindAll() til å filtrere | FindAll() lager en ny liste av objektene som passer regelen vi gir FindAll()
test C: alle oppdrag utført | tom liste, men .Count skal være 2 | bestått | filtrering sletter ikke oppdrag fra tavlen
test D: rekkefølge bevares | oppdrag 1 og 3 returneres i rekkefølge | bestått | FindAll() bevarer rekkefølgen når den filtrerer og lager ny liste
test E: resultatlisten er kopi | Clear() skal ikke tømme tavlen | bestått | resultatlisten er egen liste som inneholder referanser til eksisterende oppdragsobjektene
implementert menyvalg 4 | kun ufullførte oppdrag skal vises | bestått, viser oppdrag meg status "Venter" | kontrolleren henter filtrerte oppdrag fra modellen og sender View metode
fullføre oppdrag 1 | oppdrag 1 skal forsvinne fra listen over ufullførte oppdrag | bestått, bare oppdrag 2 vises | filtreringen oppdateres når statusen til et oppdrag endres
fullføre begge oppdrag | ingen oppdrag vises v. menyvalg 4 | bestått, ingen oppdrag vises | filtrering fungerer som forventet
menyvalg 2 | alle oppdrag skal vises | bestått, 2 oppdrag vises med status "Fullført" | menyvalg 2 viser fremdeles alle oppdrag registrert i listen uavhengig av status
kjøre alle 10 modelltester | alle tester skal bestå | alle tester bestått | ny funksjonalitet kan legge til uten å ødelegge eksisterende

## Etterpå

Hvilke filer endret jeg, og hvorfor?
Endret MissionBoard.cs
    implementerte GetPending() ved bruk av FindAll()
    Går igjennom oppdragene og returnere alle med egenskap IsComplete == false

MissionView.cs
la til menyvalg 4 "Vis ufullførte"
    Ingen ytterligere endring var nødvendig enn å koble til ShowTasks()

MissionController.cs
La til case 4 i switch statement
    Når bruker velger "4" henter kontroller oppdragene gjennom _board.GetPending() og sender resultat videre til _view.ShowTasks()

Svar på refleksjonsspørsmålene:
1: Hvorfor skal filtreringen ligge i MissionBoard i stedet for i MissionView?
MissionBoard er modellen og har ansvaret for oppdragene og logikken rundt dem.
View er ansvarlig for å vise informasjonen og skal ikke håndtere avansert logikk.

2: Hvorfor skal GetPending() returnere en ny liste i stedet for å fjerne fullførte oppdrag fra den eksisterende listen?
Vi ønsker fortsatt å beholde alle oppdragene på tavlen, uavhengig av status. Dersom vi hadde fjernet dem hadde menyvalg "2" vis alle oppdrag gitt os feil informasjon.
En ny liste lar oss manipulere ønsket data uten fare for å rote til originale kilden.

3: Hvorfor kan en test for tom tavle bestå selv om GetPending() ennå ikke er implementert riktig?
En uferdig implementering som returnerer en tom liste, i dette tilfellet, kan gi bestått. En tom tavle inneholder ikke noen oppdrag som skal filtreres bort.

4: Hvorfor trengte du ikke skrive en ny ShowTasks()-metode for menyvalg 4?
ShowTasks() tar imot en liste, og viser dem. Den trenger ikke vite status på oppdragene i listen.

5: Hvordan hjalp de eksisterende testene deg med å kontrollere at den nye funksjonaliteten ikke ødela tidligere oppførsel?
Eksisterende tester hjalp ved å kontrollere funksjonalitet som allerede fantes, fortsatt fungerte. Teste blant annet oppdrag kunne opprettes, fullføres, hentes ut, og at GetAll() returnerte en kopi
Ved kjør av alle tester etter endringer kan man lett bekrefte at ny funskjonalitet ikke ødela noe som allerede fungerte.

