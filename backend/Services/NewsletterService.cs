using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Data;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Models;

namespace RiedaLT.Api.Services;

/// <summary>
/// AKD control class "Naujienlaiškio kūrimo valdiklis": validates, stores
/// and reads newsletters (entity "Naujienlaiškis").
/// </summary>
public sealed class NewsletterService(RiedaLtContext db)
{
    public const int MaxHeaderLength = 255;
    public const int MinTextLength = 10;
    public const int MaxTextLength = 5000;

    // 4: Tikrinti naujienlaiškio duomenų formatą
    public static IReadOnlyList<string> ValidateFormat(
        CreateNewsletterRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Topic) ||
            request.Topic.Trim().Length > MaxHeaderLength)
        {
            errors.Add($"Tema privaloma ir negali viršyti {MaxHeaderLength} simbolių.");
        }

        if (string.IsNullOrWhiteSpace(request.Title) ||
            request.Title.Trim().Length > MaxHeaderLength)
        {
            errors.Add($"Pavadinimas privalomas ir negali viršyti {MaxHeaderLength} simbolių.");
        }

        var textLength = request.Text?.Trim().Length ?? 0;
        if (textLength < MinTextLength || textLength > MaxTextLength)
        {
            errors.Add($"Tekstą turi sudaryti {MinTextLength}–{MaxTextLength} simbolių.");
        }

        return errors;
    }

    // 5: Išsaugoti naujienlaiškį, 6: Grąžinti naujienlaiškio ID
    public async Task<int> SaveAsync(
        CreateNewsletterRequest request,
        int administratorId,
        CancellationToken cancellationToken)
    {
        var newsletter = new Naujienlaiškis
        {
            Tema = request.Topic!.Trim(),
            Pavadinimas = request.Title!.Trim(),
            Tekstas = request.Text!.Trim(),
            Data = DateTime.Today,
            FkDarbuotojasidDarbuotojas = administratorId
        };

        db.Set<Naujienlaiškis>().Add(newsletter);
        await db.SaveChangesAsync(cancellationToken);

        return newsletter.IdNaujienlaiškis;
    }

    /// <summary>Updates an existing newsletter. Returns false when it does not exist.</summary>
    public async Task<bool> UpdateAsync(
        int id,
        CreateNewsletterRequest request,
        CancellationToken cancellationToken)
    {
        var newsletter = await db.Set<Naujienlaiškis>()
            .FirstOrDefaultAsync(
                item => item.IdNaujienlaiškis == id,
                cancellationToken);

        if (newsletter is null)
            return false;

        newsletter.Tema = request.Topic!.Trim();
        newsletter.Pavadinimas = request.Title!.Trim();
        newsletter.Tekstas = request.Text!.Trim();

        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <summary>Deletes a newsletter. Returns false when it does not exist.</summary>
    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var newsletter = await db.Set<Naujienlaiškis>()
            .FirstOrDefaultAsync(
                item => item.IdNaujienlaiškis == id,
                cancellationToken);

        if (newsletter is null)
            return false;

        db.Set<Naujienlaiškis>().Remove(newsletter);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<NewsletterResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var newsletters = await Query()
            .OrderByDescending(item => item.Data)
            .ThenByDescending(item => item.Id)
            .ToListAsync(cancellationToken);

        return newsletters.Select(ToResponse).ToList();
    }

    public async Task<NewsletterResponse?> GetAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var newsletter = await Query()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        return newsletter is null ? null : ToResponse(newsletter);
    }

    private sealed class NewsletterRow
    {
        public int Id { get; init; }
        public string Topic { get; init; } = "";
        public string Title { get; init; } = "";
        public string Text { get; init; } = "";
        public DateTime Data { get; init; }
        public string Author { get; init; } = "";
    }

    private IQueryable<NewsletterRow> Query() =>
        db.Set<Naujienlaiškis>()
            .AsNoTracking()
            .Select(item => new NewsletterRow
            {
                Id = item.IdNaujienlaiškis,
                Topic = item.Tema,
                Title = item.Pavadinimas,
                Text = item.Tekstas,
                Data = item.Data,
                Author = item.FkDarbuotojasidDarbuotojasNavigation.Vardas + " " +
                    item.FkDarbuotojasidDarbuotojasNavigation.Pavardė
            });

    private static NewsletterResponse ToResponse(NewsletterRow row) =>
        new(
            row.Id,
            row.Topic,
            row.Title,
            row.Text,
            DateOnly.FromDateTime(row.Data),
            row.Author);
}
