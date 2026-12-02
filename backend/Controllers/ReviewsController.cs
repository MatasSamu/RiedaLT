using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Data;
using RiedaLT.Api.Models;

namespace RiedaLT.Api.Controllers;

[ApiController]
[Route("api/reviews")]
public class ReviewsController(RiedaLtContext db) : ControllerBase
{
    public record ReviewRequest(int Rating, string? Comment);
    private int CustomerId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private static bool Valid(ReviewRequest request) => request.Rating is >= 1 and <= 5
        && !string.IsNullOrWhiteSpace(request.Comment) && request.Comment.Trim().Length <= 255;

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await db.Set<Atsiliepimas>().AsNoTracking()
        .OrderByDescending(r => r.Data).ThenByDescending(r => r.IdAtsiliepimas)
        .Select(r => new { id = r.IdAtsiliepimas, userId = r.FkKlientasidKlientas,
            userName = r.FkKlientasidKlientasNavigation.Vardas + " " + r.FkKlientasidKlientasNavigation.Pavardė,
            rating = r.Įvertinimas, comment = r.Tekstas, date = r.Data }).ToListAsync());

    [Authorize(Roles = "customer")]
    [HttpPost]
    public async Task<IActionResult> Create(ReviewRequest request)
    {
        if (!Valid(request)) return BadRequest(new { message = "Įvertinimas turi būti 1–5, tekstas – 1–255 simboliai." });
        var review = new Atsiliepimas { FkKlientasidKlientas = CustomerId,
            Tekstas = request.Comment!.Trim(), Įvertinimas = request.Rating, Data = DateTime.Today };
        db.Add(review);
        await db.SaveChangesAsync();
        return Ok(new { id = review.IdAtsiliepimas });
    }

    [Authorize(Roles = "customer")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ReviewRequest request)
    {
        if (!Valid(request)) return BadRequest(new { message = "Įvertinimas turi būti 1–5, tekstas – 1–255 simboliai." });
        var review = await db.Set<Atsiliepimas>().FirstOrDefaultAsync(r => r.IdAtsiliepimas == id && r.FkKlientasidKlientas == CustomerId);
        if (review == null) return NotFound(new { message = "Atsiliepimas nerastas arba negalite jo redaguoti." });
        review.Tekstas = request.Comment!.Trim();
        review.Įvertinimas = request.Rating;
        await db.SaveChangesAsync();
        return Ok(new { message = "Atsiliepimas atnaujintas." });
    }

    [Authorize(Roles = "customer")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var review = await db.Set<Atsiliepimas>().FirstOrDefaultAsync(r => r.IdAtsiliepimas == id && r.FkKlientasidKlientas == CustomerId);
        if (review == null) return NotFound(new { message = "Atsiliepimas nerastas arba negalite jo ištrinti." });
        db.Remove(review);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
