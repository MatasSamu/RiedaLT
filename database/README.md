# RiedaLT – duomenų bazės paruošimas

## Reikalingos programos

- MySQL Server 8.4
- MySQL Workbench
- .NET 10 SDK
- Visual Studio Code
- Git

## 1. Duomenų bazės sukūrimas

Prisijungti prie vietinio MySQL serverio per MySQL Workbench.

Atidaryti `database/riedalt.sql` ir įvykdyti visą SQL skriptą.

**Dėmesio:** skriptas skirtas pradinei instaliacijai. Pakartotinai jį paleidus bus ištrintos esamos lentelės ir jų duomenys.

## 2. Backend konfigūravimas

Terminale pereiti į backend katalogą:

`cd backend`

Atkurti projekto paketus:

`dotnet restore`

Nustatyti vietinės duomenų bazės prisijungimą:

`dotnet user-secrets set "ConnectionStrings:RiedaLT" "Server=localhost;Port=3306;Database=riedalt;User=root;Password=TAVO_SLAPTAZODIS;"`

Vietoje TAVO_SLAPTAZODIS įrašyti savo MySQL slaptažodį.

Slaptažodžių nekelti į GitHub.

## 3. Backend paleidimas

`dotnet run`

## 4. Administravimo funkcijų paruošimas

Naujos duomenų bazės lauką jau turi iš `database/riedalt.sql`. Jei duomenų bazė
sukurta anksčiau, MySQL Workbench pasirink `riedalt` schemą ir vieną kartą
įvykdyk šią užklausą:

```sql
ALTER TABLE `nuolaidos_kodas`
ADD COLUMN `maksimalus panaudojimų skaičius` int DEFAULT NULL;
```

Ataskaitų generavimui ir peržiūrai reikalingi papildomi `ataskaita` lentelės
laukai. Jei duomenų bazė sukurta anksčiau, vieną kartą įvykdyk:

```sql
ALTER TABLE `ataskaita`
ADD COLUMN `laikotarpio pradžia` date DEFAULT NULL,
ADD COLUMN `laikotarpio pabaiga` date DEFAULT NULL,
ADD COLUMN `turinys` longtext COLLATE utf8mb4_unicode_ci;
```

Naujienlaiškio tekstas gali būti ilgesnis nei 255 simboliai (iki 5000).
Jei duomenų bazė sukurta anksčiau, vieną kartą įvykdyk:

```sql
ALTER TABLE `naujienlaiškis`
MODIFY COLUMN `tekstas` text COLLATE utf8mb4_unicode_ci NOT NULL;
```

`riedalt.sql` yra skirtas pradinei instaliacijai ir pakartotinai jį paleidus
esami duomenys bus ištrinti.

Demo aplinkoje darbuotojo ir administratoriaus paskyras sukurti vieną kartą:

`dotnet run -- --seed-demo`

Baigus seederio darbą sustabdyti backend su `Ctrl + C` ir paleisti įprastai su `dotnet run`.
Darbuotojas gali valdyti automobilius, o administratorius – kurti, peržiūrėti ir išjungti
nuolaidų kodus. Abiejų puslapių pakeitimai išsaugomi MySQL duomenų bazėje. Automobilio
pašalinti negalima, jei prie jo yra susietų rezervacijų istorija.

API užklausų pavyzdžiai pateikti faile `backend/management-api.http`.

## 5. Duomenų bazės testavimas

Naršyklėje atidaryti:

- http://localhost:5037/api/db-test/data

Pirmasis adresas turi grąžinti connected: true, antrasis – penkias rezervacijų būsenas.

## 6. Duomenų bazės struktūra

- 21 lentelė
- 22 išoriniai raktai
- 11 AUTO_INCREMENT laukų
- UTF-8 lietuviškų simbolių palaikymas
- Entity Framework Core Database First

Kiekvienas komandos narys naudoja savo vietinę duomenų bazę. C# modeliai ir DbContext jau sugeneruoti, todėl papildomai jų generuoti nereikia.

Ateityje DB struktūros pakeitimai turi būti suderinti su komanda ir atvaizduoti Magic diagramose.
