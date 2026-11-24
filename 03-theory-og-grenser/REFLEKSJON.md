# Arbeidslogg – Setereservasjon: Theory og grensetilfeller

## Før koding

Min forventning og begrunnelse:
Forventer at reservasjonen godkjennes om ønskede seter er større enn 0 og ikke overstiger tilgjengelige

## Forsøk

| Testtilfelle | Forventet | Faktisk | Hva lærte jeg? |
|---|---|---|---|
| (1, 4) | true | true | bestilling mindre enn tilgjengelig godkjennes |
| (4, 4) | true | false | fant grensefeilen, sjekk var "mindre enn", ikke "mindre enn eller lik" |
| (5, 4) | false | false | ønsket reservasjon større enn tilgjengelig blir avvist |
| (0, 4) | false | false | ingen reservasjon blir avvist |
| (-1, 4) | false | false | negativ reservasjon blir avvist |
| (1, 0) | false | false | ingen ledig seter blir avvist |

## Etterpå

Hvilke filer endret jeg, og hvorfor?
ExerciseTests.cs
- utvidet esksisterende [Theory] med InlineData for å dekke ytterligere tilfeller

Svar på refleksjonsspørsmålene:
