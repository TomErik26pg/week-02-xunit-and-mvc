# Arbeidslogg – Lastestabel: LIFO og forventede unntak

## Før koding

Min forventning og begrunnelse:
Forventet stabel skulle følge LIFO (last in, first out)
Siste element som blir lagt til blir også første element som tas ut

## Forsøk

Handling / testnavn | Forventet | Faktisk | Hva lærte jeg?
---|---|---|---
Pop empty stack | InvalidOperationException | fail with exception | program used wrong exception
Push "A" and "B" | count = 2 | count = 2 | push adds elements
first.Pop() | remove B | B removed | stack follows LIFO
second.Pop() | remove A | A removed | oldest element removed last
.Pop() on empty stack | count = 0 | count = 0 | Count does not change if .Pop() is rejected
Push C after emptying stack | add C | C is added | stack can be reused
.Push(7) and .Pop() | 7 is added | 7 is added | generic classes can be used with different data types

## Etterpå

Hvilke filer endret jeg, og hvorfor?
CargoStack.cs endret Pop() metoden så den sjekker om stabelen er tom før forsøker å hente element
    Hvis stabelen er tom kaster den InvalidOperationException.

Endret ExerciseTests.cs, la til tester for å sjekke LIFO, datatyper og gjenbruk av stabelen


Svar på refleksjonsspørsmålene:
Q: Hvorfor ville det vært feil å endre testen slik at den forventer det utilsiktede unntaket?
A: Fordi testen skal kontrollere at programmet fungerer slik oppgaven krever.
    Endring av test til å godta feil unntak skjuler feilen i programmet i stedet for å rette.

Q: Hvorfor bruker vi Assert.Throws i stedet for Assert.Equal når vi tester et forventet unntak?
A: .Throws brukes for å kontrollere at en metode kaster bestemt unntak.
    .Equal brukes for å sammenligne verdier, når vi tester .Pop() avvises en tom stabel, må derfor bruke .Throws.

Q: Hva viser testene med CargoStack<string> og CargoStack<int> om generiske klasser?
A: At generiske klasser kan brukes med flere datatyper, trenger ikke lage egen klasse for string eller int.
