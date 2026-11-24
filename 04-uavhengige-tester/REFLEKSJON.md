# Arbeidslogg – Lasterom: test tilstand uten testrekkefølge

## Før koding

Min forventning og begrunnelse:
Forventet lasterom kun kan holde 2 enheter, ytterligere forsøk ville bare returnere false

## Forsøk

Handling / testnavn | Forventet | Faktisk | Hva lærte jeg?
---|---|---|---
Constructor_StartsEmpty | count = 0 | bestått | nytt konstruert objekt starter tomt
Constructor_AddsFood |  count = 1 | bestått | bay.TryAdd("mat") fungerer for å legge til 1 element
Constructor_DoubleTryAdd | count = 2 | bestått | bay.TryAdd() fungerer to ganger på rad
Constructor_FailTryAddThrice | TryAdd() gir false etter 2 true, count forblir = 2 | bestått | tredje tryAdd blir avslått
Constructor_DoubleBayCheck | bayOne count = 1, bayTwo count = 0 | bestått | lasterommene har uavhengig tilstand, er unike objekter

## Etterpå

Hvilke filer endret jeg, og hvorfor?
ExerciseTests.cs
- la til fire ekstra tester i henhold til README.md 
- test av .TryAdd(), .Count, skille mellom to nylig skapte lasterom objekter etc

Svar på refleksjonsspørsmålene:
Q: Hvorfor må testen for tredje innlegging selv legge inn de to første enhetene?
A: hver test er uavhengig og oppretter sin egen starttilstand

Q: Hvorfor er det viktig å kontrollere både returverdien fra TryAdd og verdien av Count?
A: kontrollere både at innleggingen avvises og at innholdet ikke endres

Q: Hva kan gå galt hvis alle testene deler samme static CargoBay-objekt?
A: testene vil påvirke hverandre, så resultatet avhenger av hvilken rekkefølge de kjøres

kjørte både alle testene og én test alene med --filter
Solo test bestod, og alle fem testene består ved vanlig kjøring