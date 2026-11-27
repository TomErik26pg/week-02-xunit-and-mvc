# Arbeidslogg – Oppskytingspris: forbedre grønn kode

## Før koding

Min forventning og begrunnelse:
Fokus på refaktorering, navngiving av variabler til noe som gir mening og forenkle kode for å unngå gjentakende kalkulasjoner og unødvendige sjekker.

## Forsøk

Handling / testnavn | Forventet | Faktisk | Hva lærte jeg?
---|---|---|---
Kjørte eksisterende tester | 5 tester skulle bestå | alle bestod | opprinnelig implementasjon fungerte som beskrevet
utvidet med 2 (20) passasjer test-cases | 7 tester skulle bestå | alle bestod | testen dekker høyeste tillat antall passasjerer
forbedret variabelnavn | ingen funksjonell endring | alle tester består | tydelige navn gjør koden lettere å forstå
fjernet gjentatt beregning | ingen fuknsjonell endring | alle tester består | grunnpris trenger bare beregnes en gang
endret prioritets prisen til 21 | alle tester med Priority == true vil feile | tre priority relaterte tester feilet | testene oppdaget at prisen var endret
endret prioritets pris tilbake til 20 | alle tester skal bestå | alle tester bestod | opprinnelig funksjonalitet gjenopprettet

## Etterpå

Hvilke filer endret jeg, og hvorfor?
ExerciseTests.cs utvidet med 2 ekstra testtilfeller for å sjekke maks passasjer mengde
LaunchPrice.cs refaktorert til å fjerne unødvendig beregning, forbedre variabelnavn og forenklet sjekk om prioritetspris er relevant eller ikke

Svar på refleksjonsspørsmålene:
Q: Hva ble lettere å forstå etter refaktoreringen?
A: Hvordan grunnprisen beregnes, hva condition er for om prioritetspris blir lagt til, og endring av variabelnavn gjør det mye enklere og forstå hva som er hva.

Q: Hvorfor kjørte du testene mellom endringene?
A: Oppdage eventuelle feil så fort som mulig da en refaktorering ikke skal endre funksjonalitet, så dersom testene hadde begynt å feile ville vi vite at funksjonaliteten var endret.

Q: Hva er forskjellen på å forbedre beregningen og å endre prisregelen?
A: Endre hvordan beregningen utføres uten å endre resultatet. Endring av prisregelen ville endret resultat verdiene vi hadde fått og ville da ikke lenger stemt med forventet inndata i testene våre da den er hardkodet.
Eksemplifisert ved å endre prioritetspris fra 20 -> 21 plutselig forårsaker at 3 tester filer.

Q: Kan en grønn testpakke garantere riktig oppførsel for tilfeller testene ikke undersøker? Hvorfor eller hvorfor ikke?
A: Det kan den ikke, grønne tester viser bare at testtilfelene vi har skrevet fungerer som forventet.
Feil kan fortsatt skje i ulike situasjoner vi ikke har testet, derfor det er viktig å velge testtilfeller som dekker relevante grenser og ulike situasjoner.