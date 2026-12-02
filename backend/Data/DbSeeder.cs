using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Models;

namespace RiedaLT.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(RiedaLtContext db)
    {
        var clientHasher = new PasswordHasher<Klientas>();
        var employeeHasher = new PasswordHasher<Darbuotojas>();

        // Testinis klientas
        if (!await db.Set<Klientas>().AnyAsync(
            k => k.ElPaštas == "matas@gmail.com"))
        {
            var klientas = new Klientas
            {
                Vardas = "Testinis",
                Pavardė = "Klientas",
                ElPaštas = "matas@gmail.com",
                Telefonas = "+37060000001",
                GimimoData = new DateTime(2000, 1, 1)
            };

            klientas.SlaptažodžioMaiša =
                clientHasher.HashPassword(klientas, "123456");

            db.Set<Klientas>().Add(klientas);
        }

        // Administratoriaus pareigos
        var adminRole = await db.Set<DarbuotojųPareigos>()
            .FirstAsync(p => p.Name == "Administratorius");

        // Testinis administratorius
        if (!await db.Set<Darbuotojas>().AnyAsync(
            d => d.Elpaštas == "admin@riedalt.lt"))
        {
            var admin = new Darbuotojas
            {
                Vardas = "Testinis",
                Pavardė = "Administratorius",
                TabelioNr = 1001,
                DarboStažas = 2,
                Elpaštas = "admin@riedalt.lt",
                Telefonas = "+37060000002",
                PareigosNavigation = adminRole
            };

            admin.SlaptažodžioMaiša =
                employeeHasher.HashPassword(admin, "Admin123");

            db.Set<Darbuotojas>().Add(admin);
        }

        // Darbuotojo pareigos
        var employeeRole = await db.Set<DarbuotojųPareigos>()
            .FirstAsync(p => p.Name == "Vairuotojas");

        // Testinis darbuotojas
        if (!await db.Set<Darbuotojas>().AnyAsync(
            d => d.Elpaštas == "darbuotojas@riedalt.lt"))
        {
            var darbuotojas = new Darbuotojas
            {
                Vardas = "Testinis",
                Pavardė = "Darbuotojas",
                TabelioNr = 1002,
                DarboStažas = 1,
                Elpaštas = "darbuotojas@riedalt.lt",
                Telefonas = "+37060000003",
                PareigosNavigation = employeeRole
            };

            darbuotojas.SlaptažodžioMaiša =
                employeeHasher.HashPassword(
                    darbuotojas, "Darbuotojas123");

            db.Set<Darbuotojas>().Add(darbuotojas);
        }

        await db.SaveChangesAsync();
    }
}