# Arbeidslogg – Forsyninger: fra krav til testeksempler

## 1. Forventet og faktisk resultat

Fyll inn **Forventet** før du kjører programmet. Etter at du har kjørt alle fem tilfellene, fyller du inn **Faktisk** og om resultatene stemte.

| Inndata | Forventet | Faktisk | Stemte det? |
|---|---|---|---|
| 3 personer, 4 dager | 24 | 24 | ja |
| 0 personer, 4 dager | 0 | 0 | ja |
| 3 personer, 0 dager | 0 | 0 | ja |
| 1 person, 1 dag | 2 | 2 | ja |
| 20 personer, 30 dager | 1200 | 1200 | ja |

Hvordan fant du frem til de forventede resultatene?
Enkelt matte stykke på (antall_personer * 2) * (antall_dager)

## 2. Prøv å innføre en feil

Endre multiplikatoren fra 2 til 3, og kjør programmet på nytt.

**Hvilke tilfeller avslørte feilen?**
Alle tilfeller hvor personer OG dager var større en 0.

**Hvilke tilfeller ga fortsatt riktig resultat?**
Tilfeller hvor personer eller dager var 0

**Hvorfor kan nulltilfellene gi riktig resultat selv om multiplikatoren er feil?**
Fordi uavhengig av hva multiplikatoren er, så vil resultater ganget med 0 alltid gi null.

Husk å endre multiplikatoren tilbake til 2.

## 3. Refleksjon

Hvorfor er det ikke nok at programmet skriver ut et resultat for å avgjøre om en test består?

Fordi vi må også kontrollere resultatet i forhold til kravene.
Et program kan kjøre uten feil og skrive ut et resultat som virker korrekt, selv om beregningen er feil.
Vi bør derfor sammenligne faktisk med forventet resultat.

## 4. Endringer

Hvilke filer endret du, og hvorfor?
Program.cs
- laget Liste for testParams for å simplifisere kjøring og verifisering av alle test cases via en foreach loop

FuelCalculator.cs
- endret multiplikasjonsverdi i henhold til oppgave tekst fra 2 -> 3 for å sjekke hvilke resultater som endrer verdi
- og endret tilbake fra 3 -> 2 etter feil oppførsel var obbservert og kontrollert