-- Demo rezervacijos ir mokėjimai skirtingais mėnesiais
-- (ataskaitų generavimui: Užimtumo ir Finansinė ataskaitos).
--
-- Laikotarpis: 2026 m. birželis – lapkritis.
-- Skriptą galima vykdyti pakartotinai: pirmiausia ištrinami ankstesni
-- demo įrašai (rezervacijos su numeriu, prasidedančiu 'RLT-DEMO-').
--
-- Reikalinga: bent vienas klientas, bent vienas darbuotojas ir bent
-- vienas automobilis (paleisk `dotnet run -- --seed-demo` ir sukurk automobilį).

USE riedalt;

-- 1. Ankstesnių demo įrašų išvalymas
DELETE m
FROM `mokėjimas` m
JOIN `rezervacija` r
    ON r.`id_Rezervacija` = m.`fk_Rezervacijaid_Rezervacija`
WHERE r.`rezervacijos nr.` LIKE 'RLT-DEMO-%';

DELETE FROM `rezervacija`
WHERE `rezervacijos nr.` LIKE 'RLT-DEMO-%';

-- 2. Esami klientas, darbuotojas ir automobiliai
SET @klientas = (
    SELECT `id_Klientas`
    FROM `klientas`
    WHERE `slaptažodžio maiša` IS NOT NULL
    ORDER BY `id_Klientas`
    LIMIT 1
);

SET @darbuotojas = (
    SELECT `id_Darbuotojas`
    FROM `darbuotojas`
    ORDER BY `pareigos`, `id_Darbuotojas`
    LIMIT 1
);

SET @auto1 = (SELECT `id_Automobilis` FROM `automobilis` ORDER BY `id_Automobilis` LIMIT 1);
SET @auto2 = COALESCE(
    (SELECT `id_Automobilis` FROM `automobilis` ORDER BY `id_Automobilis` LIMIT 1 OFFSET 1),
    @auto1);
SET @auto3 = COALESCE(
    (SELECT `id_Automobilis` FROM `automobilis` ORDER BY `id_Automobilis` LIMIT 1 OFFSET 2),
    @auto1);

-- 3. Rezervacijos
-- būsena: 3 – Įvykdyta, 4 – Atšaukta (į užimtumą neįskaičiuojama)
INSERT INTO `rezervacija`
(
    `pradžia`,
    `pabaiga`,
    `bendra kaina`,
    `rezervacijos nr.`,
    `paėmimo vieta`,
    `grąžinimo vieta`,
    `būsena`,
    `fk_Klientasid_Klientas`,
    `fk_Darbuotojasid_Darbuotojas`,
    `fk_Automobilisid_Automobilis`
)
VALUES
    ('2026-06-03', '2026-06-08',  225.00, 'RLT-DEMO-01', 'Vilnius',  'Vilnius',  3, @klientas, @darbuotojas, @auto1),
    ('2026-06-15', '2026-06-25',  400.00, 'RLT-DEMO-02', 'Kaunas',   'Kaunas',   3, @klientas, @darbuotojas, @auto2),
    ('2026-07-01', '2026-07-15',  770.00, 'RLT-DEMO-03', 'Klaipėda', 'Klaipėda', 3, @klientas, @darbuotojas, @auto3),
    ('2026-07-20', '2026-07-31',  495.00, 'RLT-DEMO-04', 'Vilnius',  'Kaunas',   3, @klientas, @darbuotojas, @auto1),
    ('2026-08-05', '2026-08-12',  280.00, 'RLT-DEMO-05', 'Kaunas',   'Kaunas',   3, @klientas, @darbuotojas, @auto2),
    ('2026-08-10', '2026-08-24',  770.00, 'RLT-DEMO-06', 'Vilnius',  'Vilnius',  3, @klientas, @darbuotojas, @auto3),
    ('2026-08-25', '2026-09-05',  495.00, 'RLT-DEMO-07', 'Klaipėda', 'Vilnius',  3, @klientas, @darbuotojas, @auto1),
    ('2026-09-10', '2026-09-13',  120.00, 'RLT-DEMO-08', 'Kaunas',   'Kaunas',   3, @klientas, @darbuotojas, @auto2),
    ('2026-10-01', '2026-10-21', 1100.00, 'RLT-DEMO-09', 'Vilnius',  'Vilnius',  3, @klientas, @darbuotojas, @auto3),
    ('2026-10-10', '2026-10-17',  315.00, 'RLT-DEMO-10', 'Kaunas',   'Vilnius',  3, @klientas, @darbuotojas, @auto1),
    ('2026-11-02', '2026-11-30', 1120.00, 'RLT-DEMO-11', 'Vilnius',  'Vilnius',  3, @klientas, @darbuotojas, @auto2),
    ('2026-11-05', '2026-11-08',  165.00, 'RLT-DEMO-12', 'Klaipėda', 'Klaipėda', 4, @klientas, @darbuotojas, @auto3);

-- 4. Mokėjimai skirtingais mėnesiais
-- mokėjimo būdas: 1 – el. bankininkystė, 2 – google pay,
--                 3 – apple pay, 4 – bankine kortele
INSERT INTO `mokėjimas`
(
    `mokėjimo nr.`,
    `suma`,
    `data`,
    `mokėjimo būdas`,
    `fk_Rezervacijaid_Rezervacija`,
    `fk_Nuolaidos kodasid_Nuolaidos kodas`
)
SELECT
    p.nr,
    p.suma,
    p.data,
    p.budas,
    r.`id_Rezervacija`,
    NULL
FROM (
              SELECT 9001 AS nr,  225.00 AS suma, DATE('2026-06-02') AS data, 4 AS budas, 'RLT-DEMO-01' AS rez
    UNION ALL SELECT 9002,  400.00, DATE('2026-06-14'), 1, 'RLT-DEMO-02'
    UNION ALL SELECT 9003,  770.00, DATE('2026-06-28'), 2, 'RLT-DEMO-03'
    UNION ALL SELECT 9004,  495.00, DATE('2026-07-19'), 4, 'RLT-DEMO-04'
    UNION ALL SELECT 9005,  280.00, DATE('2026-08-04'), 3, 'RLT-DEMO-05'
    UNION ALL SELECT 9006,  770.00, DATE('2026-08-09'), 4, 'RLT-DEMO-06'
    UNION ALL SELECT 9007,  495.00, DATE('2026-08-24'), 1, 'RLT-DEMO-07'
    UNION ALL SELECT 9008,  120.00, DATE('2026-09-09'), 2, 'RLT-DEMO-08'
    UNION ALL SELECT 9009,  550.00, DATE('2026-09-30'), 4, 'RLT-DEMO-09'
    UNION ALL SELECT 9010,  550.00, DATE('2026-10-21'), 4, 'RLT-DEMO-09'
    UNION ALL SELECT 9011,  315.00, DATE('2026-10-09'), 3, 'RLT-DEMO-10'
    UNION ALL SELECT 9012, 1120.00, DATE('2026-11-01'), 1, 'RLT-DEMO-11'
) p
JOIN `rezervacija` r
    ON r.`rezervacijos nr.` = p.rez;

-- 5. Patikrinimas: mokėjimų suma ir skaičius pagal mėnesius
SELECT
    DATE_FORMAT(m.`data`, '%Y-%m') AS menuo,
    COUNT(*) AS mokejimu_sk,
    SUM(m.`suma`) AS suma,
    ROUND(AVG(m.`suma`), 2) AS vidurkis
FROM `mokėjimas` m
JOIN `rezervacija` r
    ON r.`id_Rezervacija` = m.`fk_Rezervacijaid_Rezervacija`
WHERE r.`rezervacijos nr.` LIKE 'RLT-DEMO-%'
GROUP BY menuo
ORDER BY menuo;
