using System.ComponentModel.DataAnnotations;
using SnackShack.Api.Auth;
using SnackShack.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace SnackShack.Api.Admin;

/// <summary>
/// What Snack Shack Robbery spends and earns: costs and earnings entered by hand (once, or repeating monthly or yearly, such as
/// the server), month by month. The stores don't tell the API what a subscription paid, so store earnings are entered
/// as payouts arrive; the paid subscriptions counted here are only for reference.
/// </summary>
[ApiController]
[Route("api/admin/finances")]
[Authorize(Policy = AuthPolicies.AdminAccess)]
[Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.Finances)]
public class AdminFinancesController(ApiDbContext db, ServerSettings settings, TimeProvider time) : ControllerBase
{
    [HttpGet]
    public async Task<FinancesResponse> Get([FromQuery] int months = 12, CancellationToken ct = default)
    {
        months = Math.Clamp(months, 3, 36);
        var today = DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime);
        var thisMonth = new DateOnly(today.Year, today.Month, 1);
        var from = thisMonth.AddMonths(-(months - 1));
        var to = thisMonth.AddMonths(1).AddDays(-1);

        var entries = await db.FinanceEntries.AsNoTracking().OrderByDescending(e => e.StartDate).ThenBy(e => e.Name).ToListAsync(ct);

        var byMonth = Enumerable.Range(0, months).Select(i => from.AddMonths(i)).ToDictionary(m => m, _ => (Income: 0m, Expense: 0m));
        var byCategory = new Dictionary<(FinanceKind, string), decimal>();
        foreach (var e in entries)
            foreach (var date in e.Occurrences(from, to))
            {
                var month = new DateOnly(date.Year, date.Month, 1);
                var (income, expense) = byMonth[month];
                byMonth[month] = e.Kind == FinanceKind.Income ? (income + e.Amount, expense) : (income, expense + e.Amount);
                var key = (e.Kind, string.IsNullOrWhiteSpace(e.Category) ? "Other" : e.Category);
                byCategory[key] = byCategory.GetValueOrDefault(key) + e.Amount;
            }

        // What's still running today, as a month's worth: the steady cost (and income) to plan around.
        var running = entries.Where(e => e.Repeat != FinanceRepeat.Once && e.StartDate <= today && (e.EndDate == null || e.EndDate >= today)).ToList();

        return new FinancesResponse(
            Currency: await settings.FinanceCurrencyAsync(ct),
            Months: [.. byMonth.OrderBy(m => m.Key).Select(m => new FinanceMonth(m.Key, m.Value.Income, m.Value.Expense))],
            MonthlyRecurringExpense: running.Where(e => e.Kind == FinanceKind.Expense).Sum(e => e.MonthlyAmount),
            MonthlyRecurringIncome: running.Where(e => e.Kind == FinanceKind.Income).Sum(e => e.MonthlyAmount),
            Categories: [.. byCategory.OrderByDescending(c => c.Value).Select(c => new FinanceCategory(c.Key.Item1, c.Key.Item2, c.Value))],
            PaidSubscriptions: null,
            Entries: [.. entries.Select(Dto)]);
    }

    [HttpPost]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.FinancesEdit)]
    public async Task<ActionResult<FinanceEntryDto>> Create(FinanceEntryRequest request, CancellationToken ct)
    {
        if (Invalid(request) is { } problem)
            return problem;
        var by = await db.Users.Where(u => u.Id == CallerId).Select(u => u.Email).FirstOrDefaultAsync(ct);
        var entry = new FinanceEntry { CreatedBy = by ?? "", CreatedAt = time.GetUtcNow() };
        Apply(entry, request);
        db.FinanceEntries.Add(entry);
        await db.SaveChangesAsync(ct);
        return Dto(entry);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.FinancesEdit)]
    public async Task<ActionResult<FinanceEntryDto>> Update(Guid id, FinanceEntryRequest request, CancellationToken ct)
    {
        if (Invalid(request) is { } problem)
            return problem;
        var entry = await db.FinanceEntries.FindAsync([id], ct);
        if (entry == null)
            return NotFound();
        Apply(entry, request);
        await db.SaveChangesAsync(ct);
        return Dto(entry);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.FinancesEdit)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await db.FinanceEntries.Where(e => e.Id == id).ExecuteDeleteAsync(ct);
        return deleted == 0 ? NotFound() : NoContent();
    }

    /// <summary>The currency all amounts are in. Changing it doesn't convert anything already entered.</summary>
    [HttpPut("currency")]
    [Authorize(Policy = AdminPolicyProvider.Prefix + AdminPermissions.FinancesEdit)]
    public async Task<IActionResult> SetCurrency(FinanceCurrencyRequest request, CancellationToken ct)
    {
        var code = request.Currency.Trim().ToUpperInvariant();
        if (code.Length != 3 || !code.All(char.IsAsciiLetterUpper))
        {
            ModelState.AddModelError(nameof(request.Currency), "Use a three-letter currency code, such as USD or CAD.");
            return ValidationProblem(ModelState);
        }
        await settings.SetFinanceCurrencyAsync(code, ct);
        return NoContent();
    }

    ActionResult? Invalid(FinanceEntryRequest r)
    {
        if (r.Amount <= 0)
            ModelState.AddModelError(nameof(r.Amount), "Enter an amount above zero.");
        if (r.EndDate is { } end && end < r.StartDate)
            ModelState.AddModelError(nameof(r.EndDate), "The end date can't be before the start date.");
        return ModelState.IsValid ? null : ValidationProblem(ModelState);
    }

    void Apply(FinanceEntry e, FinanceEntryRequest r)
    {
        e.Kind = r.Kind;
        e.Name = r.Name.Trim();
        e.Category = r.Category?.Trim() ?? "";
        e.Amount = Math.Round(r.Amount, 2);
        e.Repeat = r.Repeat;
        e.StartDate = r.StartDate;
        e.EndDate = r.Repeat == FinanceRepeat.Once ? null : r.EndDate;
        e.Note = string.IsNullOrWhiteSpace(r.Note) ? null : r.Note.Trim();
        e.UpdatedAt = time.GetUtcNow();
    }

    static FinanceEntryDto Dto(FinanceEntry e) =>
        new(e.Id, e.Kind, e.Name, e.Category, e.Amount, e.Repeat, e.StartDate, e.EndDate, e.Note, e.MonthlyAmount, e.CreatedBy, e.CreatedAt);

    string CallerId => User.FindFirst("sub")?.Value ?? "";
}

public sealed record FinancesResponse(
    string Currency,
    List<FinanceMonth> Months,
    decimal MonthlyRecurringExpense,
    decimal MonthlyRecurringIncome,
    List<FinanceCategory> Categories,
    PaidSubscriptions? PaidSubscriptions,
    List<FinanceEntryDto> Entries);

public sealed record FinanceMonth(DateOnly Month, decimal Income, decimal Expense);

public sealed record FinanceCategory(FinanceKind Kind, string Category, decimal Total);

/// <summary>The kit's subscriptions line. This game sells none, so it's always left out.</summary>
public sealed record PaidSubscriptions(int Monthly, int Yearly);

public sealed record FinanceEntryDto(
    Guid Id,
    FinanceKind Kind,
    string Name,
    string Category,
    decimal Amount,
    FinanceRepeat Repeat,
    DateOnly StartDate,
    DateOnly? EndDate,
    string? Note,
    decimal MonthlyAmount,
    string CreatedBy,
    DateTimeOffset CreatedAt);

public sealed class FinanceEntryRequest
{
    public FinanceKind Kind { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = "";

    [MaxLength(60)]
    public string? Category { get; set; }

    [Range(0.01, 100_000_000)]
    public decimal Amount { get; set; }

    public FinanceRepeat Repeat { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }

    [MaxLength(1000)]
    public string? Note { get; set; }
}

public sealed class FinanceCurrencyRequest
{
    [Required]
    public string Currency { get; set; } = "";
}
