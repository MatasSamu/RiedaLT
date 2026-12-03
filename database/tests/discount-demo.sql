USE riedalt;

INSERT INTO `nuolaidos_kodas`
(
    `kodas`,
    `galiojimo pradžia`,
    `galiojimo pabaiga`,
    `aktyvus`,
    `tipas`,
    `fk_Darbuotojasid_Darbuotojas`,
    `nuolaidos dydis`
)
SELECT
    'RLT-TEST10',
    CURDATE(),
    DATE_ADD(CURDATE(), INTERVAL 30 DAY),
    1,
    2,
    d.`id_Darbuotojas`,
    10
FROM `darbuotojas` d
WHERE NOT EXISTS (
    SELECT 1
    FROM `nuolaidos_kodas`
    WHERE `kodas` = 'RLT-TEST10'
)
ORDER BY d.`id_Darbuotojas`
LIMIT 1;

SELECT *
FROM `nuolaidos_kodas`
WHERE `kodas` = 'RLT-TEST10';