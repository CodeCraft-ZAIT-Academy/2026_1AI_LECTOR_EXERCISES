# Opravovanie switch – 30 úloh (AppsLab-014)

Každá úloha je samostatný projekt (`Switch01` … `Switch30`) s programom, ktorý obsahuje chybu. Na začiatku súboru `Program.cs` je komentár s **očakávaným výstupom** – tvojím cieľom je, aby program vypísal presne toto.

## Ako na to
1. Otvor `OpravaSwitch.sln` vo Visual Studiu.
2. V *Solution Explorer* klikni pravým tlačidlom na projekt → **Set as Startup Project** (názov sa zvýrazní tučným písmom).
3. Spusti klávesom **F5** (alebo Ctrl+F5). Visual Studio zostaví **iba** tento projekt.
4. Ak vidíš chybu v *Error List*, prečítaj ju a oprav. Ak program beží, ale výstup nesedí s komentárom, hľadaj logickú chybu (pomôže debugger: F9, F10, okno Locals).
5. Keď výstup sedí, vyber ďalší projekt.

## Pozor
- **Nepoužívaj Build Solution (Ctrl+Shift+B)** – zostavil by všetkých 30 projektov a v Error List by boli chyby zo všetkých úloh. Používaj F5, alebo pravý klik na projekt → *Build*.
- Úlohy 1–15: program sa nespustí (chyba pri kompilácii).
- Úlohy 16–18: program sa zostaví, ale pri behu spadne (výnimka). Pri úlohe 16 VS ukáže aj varovanie CS8509, ktoré na chybu upozorňuje.
- Úlohy 19–30: program beží, ale vypíše zlý výsledok (logická chyba).
- Súvis s lekciou: úloha 21 je bonusová kalkulačka, 22 hodnotenie filmov (cvičenie z lekcie), 23 dni v mesiaci, 18, 28 a 29 sa týkajú `switch` podľa typu a `when`.
- Odpoveď na otázku „prečo nejde vynechať `break`“ je v úlohe 1. V C# je chýbajúci `break` chyba kompilácie (v lekcii je tento detail uvedený nepresne).
