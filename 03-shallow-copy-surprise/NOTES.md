# Notater

- TODO: Hva skjer med selve listen?
    Ei ny lista med identiske objekter til den originale vert returnert. Dersom sjølve lista var kopiert 
    (List<string> nyLista = drones) ville dette kopiert referanseadressa, og dermed ville endring av eine også påvirka den andre
- TODO: Hva skjer med objektene i listen?
    Referanseadressa til objektene vert kopiert, så om ein endrar noko på eit objekt i kopilista, vil dette også reflekterast i
    originallista, då dei peiker på samme objekt i minne
