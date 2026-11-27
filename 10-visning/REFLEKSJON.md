# Arbeidslogg – Visningen: vis data uten å endre dem

## Før koding

Min forventning og begrunnelse:
Forventet at tester skulle bestå, men konsollprogrammet i Program.cs ikke ville vise korrekte verdier
Enkelt og greit begrunnet på at ShowTask() ikke var korrekt implementert.

## Forsøk

Handling / testnavn | Forventet | Faktisk | Hva lærte jeg?
---|---|---|---
modelltester kjørt | fire tester skal bestå | bestått | modellen fungerer
Demo 1 | vise string "Ingen oppdrag." | bestått etter implementering | tomme lister må håndteres eksplisitt
Demo 2 | vise to oppdrag med riktig status | bestått etter implementering | view kan presentere modellens data
Demo 3 | vise samme opplysninger som demo 2 | bestått | visning endrer ikke data

## Etterpå

Hvilke filer endret jeg, og hvorfor?
endret kun MissionView.cs, implementerte ShowTasks() slik at den viser en string "Ingen oppdrag" om tasks tavla er tom, og viser oppdrag med ID, tittel og status for følgende demo oppgaver.

Svar på refleksjonsspørsmålene:
Q: Hvorfor kan alle modelltestene bestå selv om konsollvisningen er feil?
A: De tester funksjonalitet i MissionBoard og MissionTask, denne funksjonaliteten er uavhengig av hva som printes til konsoll via Program eller MissionBoard

Q: Hvorfor skal ShowTasks() bare lese oppdragenes tilstand og ikke endre den?
A: MissionView har ansvar for å vise informasjon, ikke håndtere eller endre den, hvis View hadde begynt å endre oppdragene hadde vi brutt med MVC

Q: Hvorfor får ShowTasks() en liste som argument, i stedet for å opprette sin egen MissionBoard?
A: MissionBoard har ansvar for å håndtere oppdragene, View skal bare motta datene og vise dem.

Q: Hvorfor hører valget mellom tekstene Venter og Fullført hjemme i View, mens selve fullføringen hører hjemme i modellen?
A: Tekstene er kun informative for display, mens selve statusendringen for objektet, av egenskapen, hører hjemme på objektet.
