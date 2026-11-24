# Arbeidslogg – Første xUnit-test og Arrange–Act–Assert

## Før koding

Min forventning og begrunnelse:
Forventer test består da ved gjennomlesing av kode ser alt korrekt ut og sum skal bli 24 som forventet.
2 enheter per person, 3 personer over 4 dager
(2 * 3) * 4 = 24

## Forsøk

|Handling / testnavn | Forventet | Faktisk | Hva lærte jeg?
|---|---|---|---
| (3, 4) | 24 | 24 | Standardberegning fungerer
| (0, 4) | 0 | 0 | null verdi gir korrekt resultat da; (any_int) * 0 == 0
| (1, 1) | 2 | 2 | beregning fungerer også for minimumsverdi

## Etterpå

Hvilke filer endret jeg, og hvorfor?
ExerciseTests.cs
- la til to nye tester som etterspurt i oppgaveteksten

FuelCalculator.cs
- endret multiplikasjonsverdien fra 2 -> 3 for å sjekke om testene ville returnere sammen resultat, det gjorde de ikke
- endet multiplikasjonsverdien tilbake til 2 <- 3 for å bekrefte at testene da ville bestå igjen

Svar på refleksjonsspørsmålene:
Når feilen ble innført i FuelCalculator.cs ville ikke lenger 2 av 3 tester passere, da funksjonaliteten og verdien til selve metoden ble endret. Ettersom forventet verdi i testene er hardkodet int og baserer seg på regelen om 2 enheter per pers, vil ikke tester som ikke har 0 verdig passere dersom produksjonskoden i FuelCalculator.cs endres.
Når denne ble endret feilet 2 av testene, eneste som fortsatt passerte er den som ganger med 0 og da forventer 0, så vil alltid passere.
Endret endring av multiplikasjonsverdien tilbake til 2 passerte alle 3 tester igjen, da funksjonalitet er tilbake til det den originalt var når vi skrev testene.
