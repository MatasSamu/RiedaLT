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

## 4. Duomenų bazės testavimas

Naršyklėje atidaryti:

- http://localhost:5037/api/db-test
- http://localhost:5037/api/db-test/data

Pirmasis adresas turi grąžinti connected: true, antrasis – penkias rezervacijų būsenas.

## 5. Duomenų bazės struktūra

- 21 lentelė
- 22 išoriniai raktai
- 11 AUTO_INCREMENT laukų
- UTF-8 lietuviškų simbolių palaikymas
- Entity Framework Core Database First

Kiekvienas komandos narys naudoja savo vietinę duomenų bazę. C# modeliai ir DbContext jau sugeneruoti, todėl papildomai jų generuoti nereikia.

Ateityje DB struktūros pakeitimai turi būti suderinti su komanda ir atvaizduoti Magic diagramose.