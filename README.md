# Lab3 – Šunų registras

C# (.NET Framework 4.7.2) konsolinė programa, skirta registruoti šunis, sekti jų skiepus ir atrinkti šunis pagal veislę.

## Ką daro programa

1. Nuskaito šunis iš `Dogs.csv` (pasikartojantys ID praleidžiami).
2. Išrikiuoja šunis pagal lytį, o jei lytis sutampa, pagal veislę. Atspausdina surikiuotą ir pradinį sąrašus.
3. Nuskaito skiepų datas iš `Vaccinations.csv` ir kiekvienam šuniui įrašo naujausią skiepo datą.
4. Atrenka šunis, kuriems reikia skiepų (paskutinis skiepas senesnis nei 1 metai arba šuo neskiepytas).
5. Paprašo įvesti veislę ir atspausdina tos veislės šunis, kuriuos reikia skiepyti.

## Klasės

| Failas | Paskirtis |
|---|---|
| `Dog.cs` | šuo: ID, vardas, veislė, gimimo data, lytis, paskutinio skiepo data; skaičiuojamos savybės `Age` ir `RequiresVaccination`; palyginimas `CompareTo` |
| `Gender.cs` | lyties sąrašas (`Male`, `Female`) |
| `DogsContainer.cs` | savas dinaminis masyvas šunims: `Add`, `Get`, `Insert`, `RemoweAt`, `contains`, `sort`, `Intersect` |
| `DogsRegister.cs` | registras: filtravimas pagal veislę ir skiepus, seniausio šuns paieška, skiepų atnaujinimas |
| `Vaccination.cs` | skiepas: šuns ID ir data; perkrauti operatoriai `<` ir `>` palyginimui su data |
| `InOutUtils.cs` | failų skaitymas ir lentelės spausdinimas |
| `Program.cs` | `Main` |

## Duomenų failai

**`Dogs.csv`** – `ID;vardas;veislė;gimimo data;lytis`
```
123;Reksas;Buldogas;2014-01-01;Male
```

**`Vaccinations.csv`** – `šuns ID;skiepo data`
```
123;2026-07-24
```

## Kaip paleisti

1. Atidaryti `Lab3.Exercise.Register.sln` su Visual Studio.
2. Paleisti (F5). Duomenų failai kompiliuojant automatiškai nukopijuojami į `bin\Debug`.
3. Paprašius įvesti veislę, pvz. `Taksas`.
