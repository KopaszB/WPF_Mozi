🎬 WPF Feladat – Mozi vetítéskezelő alkalmazás
Készíts egy WPF alkalmazást C# nyelven, amely egy MySQL adatbázisban tárolt magyar filmek listáját kezeli.
Az alkalmazás célja egy mozi adminisztrációs felületének létrehozása, ahol a filmek adatai megjeleníthetők, szerkeszthetők és szűrhetők.
________________________________________
📌 Az alkalmazás felépítése
A főablak két részből áll:
1. Bal oldali panel (űrlap + szűrés)
Űrlapmezők
•	Film címe (TextBox)
•	Hossz percben (TextBox)
•	Korhatár (TextBox – vagy ComboBox)
•	Műfaj (TextBox)
Műveleti gombok
•	Hozzáadás
•	Módosítás
•	Törlés
•	Frissítés
Korhatár szerinti szűrés (RadioButton-ok)
A bal oldali panel alján legyen egy külön szűrőszekció:
•	Összes film (alapértelmezett, induláskor ez legyen aktív)
•	KN
•	6
•	12
•	16
•	18
A felhasználó bármely korhatár kategóriára kattintva a DataGrid csak az adott korhatárú filmeket jelenítse meg.
________________________________________
2. Jobb oldali panel: DataGrid
•	A MySQL adatbázisból töltse be a filmeket.
•	A kiválasztott sor adatai automatikusan töltsék be a bal oldali űrlapmezőkbe.
•	A szűrés a DataGrid tartalmára vonatkozzon.
________________________________________
📌 Kötelező funkcionalitások
1. Adatok betöltése a DataGrid-be
•	Induláskor minden film jelenjen meg.
•	Szűrő használatakor csak a megfelelő korhatárú filmek.
2. Új film hozzáadása
•	A bal oldali mezők kitöltése után a „Hozzáadás” gomb rögzítse az új filmet az adatbázisban.
3. Film módosítása
•	A DataGrid-ben kiválasztott film módosítható a mezők segítségével.
4. Film törlése
•	A kiválasztott film eltávolítható az adatbázisból.
5. Adatok frissítése
•	A „Frissítés” gomb visszatölti az összes adatot (elválasztva a szűréstől).
6. Korhatár szűrés rádiógombokkal
•	RadioButton eseményre újratöltődik a DataGrid.
•	„Összes film” opció visszaállítja az eredeti listát.

