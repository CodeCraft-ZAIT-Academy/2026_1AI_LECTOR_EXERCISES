# Switch – učebné pomôcky (AppsLab-014)

Solution s funkčnými ukážkami na **výklad** príkazu `switch`: `case`, `break`, `default`, viac hodnôt v jednej vetve, `switch` nad textom, switch výraz (`=>`, `_`) a (ako bonus) `switch` podľa typu. Nie sú to úlohy na opravovanie – sú určené na premietanie a upravovanie naživo.

Predpoklad: žiaci poznajú premenné, `Console.ReadLine`, reťazce a podmienky (`if`, `else if`). V ukážkach sa **nepoužívajú** cykly, polia, metódy ani triedy (tie prídu neskôr). Výnimka: ukážka 18 je bonus s triedami a patrí až do témy OOP.

## Ako s tým pracovať
1. Otvor `SwitchUkazky.sln` vo Visual Studiu.
2. Pravý klik na projekt v *Solution Explorer* → **Set as Startup Project**, spusti **F5** (alebo Ctrl+F5).
3. V každom `Program.cs` je na začiatku komentár: čo ukázať a čo zmeniť naživo (*Skús zmeniť*). Pri výklade zmeň hodnotu, spusti znova a nechaj žiakov tipovať výsledok **pred** spustením.
4. Interaktívne ukážky (10, 14) si pýtajú vstup z klávesnice.
5. Ukážku 19 použi aj na ladenie (breakpoint F9, krokovanie F10).

Build Solution (Ctrl+Shift+B) funguje – všetky projekty sa zostavia.

## Dôležitá poznámka k lekcii
Lekcia AppsLab-014 píše, že ak vynecháte `break`, „vykonajú sa všetky príkazy `case` až po najbližší `break`“. To platí v C, C++ a Jave, ale **nie v C#**. V C# je chýbajúci `break` **chyba kompilácie** (CS0163 „Control cannot fall through from one case label to another“, pri poslednom `case` CS8070). Preto žiaci nemôžu „prepadnúť“ do ďalšieho `case`. Zdieľanie vetvy sa robí tak, že viac `case` je pod sebou **bez príkazov** medzi nimi (ukážka 4). Zápis `case 1, 2:` v C# nefunguje (ukážka 15).

## Odporúčané poradie

| # | Projekt | Čo ukazuje | Poznámka k výkladu |
|---|---|---|---|
| 1 | `Ukazka01_PrvySwitch` | Prvý switch (dni v týždni) | Premenná v `switch (...)` sa porovná s každým `case`. Vykoná sa ten, ktorý sa zhoduje, a `break` vyskočí zo `switch`. Žiaci tipujú výstup pred spustením. |
| 2 | `Ukazka02_Default` | Vetva default (žiadny case nesedí) | `default` sa vykoná, keď sa nezhoduje žiadny `case`. Je to ako `else` pri `if`. Je voliteľný, ale odporúča sa. |
| 3 | `Ukazka03_ViacPrikazov` | Viac príkazov v case a povinný break | V jednom `case` môže byť viac príkazov. Každý `case` musí skončiť `break`. Pozor: lekcia tvrdí, že bez `break` sa vykoná aj ďalší `case`, no v C# je to chyba kompilácie CS0163 (pri poslednom `case` CS8070). |
| 4 | `Ukazka04_ViacCase` | Viac hodnôt pre jednu vetvu (dni v mesiaci) | Viac `case` pod sebou (bez príkazov medzi nimi) zdieľa jednu vetvu. Tu je to užitočné pri dňoch v mesiaci. Žiaci často píšu `case 1, 3, 5:`, čo v C# nefunguje. |
| 5 | `Ukazka05_Retazec` | switch nad textom (dni v týždni) | Príklad z lekcie: `switch` funguje aj s textom. `case "Sobota":` a `case "Nedela":` pod sebou dajú vetvu pre víkend. |
| 6 | `Ukazka06_VelkeMale` | Veľké a malé písmená v textovom switch | `switch` nad textom rozlišuje veľké a malé písmená. Riešenie: `command.ToLower()`. Spája to lekciu o reťazcoch s `switch`. |
| 7 | `Ukazka07_IfAleboSwitch` | if alebo switch? (semafor a teplota) | Rovnaký program raz s `if / else if` a raz so `switch`. `switch` je prehľadnejší, keď sa jedna premenná porovnáva s konkrétnymi hodnotami. Na rozsahy (`>=`, `<`) treba `if`. |
| 8 | `Ukazka08_SwitchVyraz` | Switch výraz (priradenie hodnoty) | Switch výraz (od C# 8) vráti hodnotu: `=>` namiesto `case ... break`, `_` namiesto `default`, čiarky medzi vetvami a bodkočiarka na konci. |
| 9 | `Ukazka09_PrevodnikMesiacov` | Prevodník mesiacov (bonusové cvičenie 4) | Bonusové cvičenie z lekcie: číslo mesiaca na názov. Rovnaké riešenie klasickým `switch` aj switch výrazom, výsledok je rovnaký. |
| 10 | `Ukazka10_Kalkulacka` | Kalkulačka (bonusové cvičenie 1, interaktívna) | Bonusové cvičenie z lekcie: operátor ako text. Pri delení vnorený `if` (delenie nulou). Neznámy operátor ide do `default`. |
| 11 | `Ukazka11_HodnotenieFilmov` | Hodnotenie filmov (cvičenie z lekcie) | Cvičenie z lekcie (v lekcii je to metóda `GetRatingDescription`, tu bez metódy). Klasický `switch` aj switch výraz, rovnaký výsledok. |
| 12 | `Ukazka12_Tvary` | Rozpoznávanie tvarov (bonusové cvičenie 2) | Bonusové cvičenie z lekcie. `switch` nevie rozsahy (`> 10`), preto sa v `default` použije `if`. Dobrá ukážka spojenia `switch` a `if`. |
| 13 | `Ukazka13_Kompas` | Smer kompasu (bonusové cvičenie 3) | Bonusové cvičenie z lekcie. `switch` nad číslami, ktoré nejdú po jednom (0, 90, 180, 270). Ostatné hodnoty idú do `default`. |
| 14 | `Ukazka14_VyberPostavy` | Výber postavy do hry (interaktívna) | Herný príklad: hráč zadá číslo a `switch` nastaví viac premenných naraz. Vhodné ako motivácia a na vlastné rozšírenie. |
| 15 | `Ukazka15_Pasce` | Galéria pascí (správne riešenia a chybné varianty) | Správny kód je aktívny, chybná verzia je v komentári aj s kódom chyby. Odkomentujte chybu a nechajte žiakov prečítať hlásenie kompilátora. |
| 16 | `Ukazka16_TypSwitch` | switch podľa typu (object, when) | Bonus (je v lekcii): `case int n`, `case string s` a `when`. Tu s vstavanými typmi, takže netreba triedy. Premenná `value` je typu `object`. |
| 17 | `Ukazka17_Rozsahy` | Bonus: rozsahy a „or“ v switch (nad rámec lekcie) | Mimo lekcie, len pre rýchlejších žiakov: `>=`, `and`, `or` priamo vo `switch`. Zhodnotenie podľa bodov nahrádza dlhý reťazec `if / else if`. |
| 18 | `Ukazka18_TypSwitchTriedy` | Bonus: switch podľa typu s triedami (až po triedach) | Príklad z lekcie s `Circle` a `Rectangle`. Vyžaduje triedy a vlastnosti, preto až po téme OOP. Dobrý most k polymorfizmu. |
| 19 | `Ukazka19_LadenieSwitch` | Krokovanie switch v debuggeri (textovka) | Prejdite program klávesom F10. Debugger preskočí všetky nezhodné `case` a ide rovno na ten, ktorý sedí. Pozor na vnorený `switch`. |

## Návrh ako rozdeliť hodinu
- **Základ (1–3):** `switch`, `case`, `break`, `default`, viac príkazov v `case` – 20 minút.
- **Viac hodnôt a text (4–6):** `case` pod sebou, `switch` nad textom, veľké a malé písmená – 20 minút.
- **if alebo switch (7):** kedy ktorý použiť – 10 minút.
- **Switch výraz (8, 9):** `=>` a `_` – 15 minút.
- **Cvičenia z lekcie (10–13):** kalkulačka, hodnotenie filmov, tvary, kompas – podľa času (žiaci to zvyčajne radi píšu sami).
- **Hra a pasce (14, 15):** výber postavy, galéria chýb – 15 minút.
- **Bonusy (16–18):** `switch` podľa typu, rozsahy a `or`, triedy – iba pre rýchlejších žiakov.
- **Ladenie (19):** krokovanie `switch` – 10 minút.

## Odpovede k ukážke 19 (ladenie)
- STOP 1: šípka skočí rovno na prvý príkaz v `case 1:`, teda `Console.WriteLine("Si v kuchyni.")`. Vetvy `case 2` a `default` debugger vôbec nenavštívi.
- STOP 2: vnútorný `switch (action)` skočí na `Console.WriteLine("Otvoril si chladnicku.")`. Vetvy `"zavri"` a `default` sa preskočia. Po jeho `break` ide šípka na `break` vonkajšieho `case 1`, potom na `Console.WriteLine("Koniec kola.")`.
- STOP 3: preskočili sa `case 2`, vonkajší `default`, vetva `"zavri"` a vnútorný `default`. Zmeň `room` na 2 (vypíše sa *Si v obyvacke.*) a na 3 (vypíše sa *Si niekde inde.*), vnútorný `switch` sa potom vôbec nespustí.
- V okne *Locals* sú `room = 1` a `action = "otvor"`.

## Poznámky
- Výstupy programov sú zámerne bez diakritiky (konzola vo Windows by inak mohla ukázať zlé znaky).
- Ukážky 16 až 18 idú nad rámec lekcie (`when`, `or`, `>=`, `switch` podľa typu). Lekcia z nich uvádza iba `switch` podľa typu (a v ukážke 18 aj triedy).
- Ukážka 10 (kalkulačka) pri delení vypíše desatinné číslo s čiarkou alebo bodkou podľa nastavenia Windows.
- Ukážky 10, 11, 12 a 13 sú bonusové cvičenia a cvičenie z lekcie. Nezdieľajte ich so žiakmi skôr, než ich sami skúsia.

Nadväzuje: `OpravaSwitch` (30 pokazených programov na opravovanie). Predchádzajúce: `PodmienkyUkazky`.
