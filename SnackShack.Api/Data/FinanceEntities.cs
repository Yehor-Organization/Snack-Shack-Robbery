namespace SnackShack.Api.Data;

/// <summary>Money in or out, as the admin's Finances tab counts it.</summary>
public enum FinanceKind
{
    Expense,
    Income,
}

/// <summary>How often a <see cref="FinanceEntry"/> happens: once on its date, or every month or year from it.</summary>
public enum FinanceRepeat
{
    Once,
    Monthly,
    Yearly,
}

/// <summary>
/// A cost or an earning an admin entered (finance_entries): the server, a store's developer fee, a payout. A repeating
/// one counts on its start date's day every month or year until its end date (none: still going). Amounts are in the
/// Finances tab's one currency (<see cref="ServerSettings.FinanceCurrencyAsync"/>).
/// </summary>
public class FinanceEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public FinanceKind Kind { get; set; }
    public string Name { get; set; } = "";
    /// <summary>A free-form group such as Hosting, Stores, Stores or Marketing, for totals by category.</summary>
    public string Category { get; set; } = "";
    public decimal Amount { get; set; }
    public FinanceRepeat Repeat { get; set; }
    public DateOnly StartDate { get; set; }
    /// <summary>A repeating entry's last date (cancelled); null while it still goes on. Unused for Once.</summary>
    public DateOnly? EndDate { get; set; }
    public string? Note { get; set; }
    public string CreatedBy { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    /// <summary>The dates in [from, to] this entry is paid or received on.</summary>
    public IEnumerable<DateOnly> Occurrences(DateOnly from, DateOnly to)
    {
        var stop = Repeat == FinanceRepeat.Once ? StartDate : EndDate ?? to;
        var last = stop < to ? stop : to;
        for (var i = 0; ; i++)
        {
            var date = Repeat switch
            {
                FinanceRepeat.Monthly => StartDate.AddMonths(i),
                FinanceRepeat.Yearly => StartDate.AddYears(i),
                _ => StartDate,
            };
            if (date > last || (Repeat == FinanceRepeat.Once && i > 0))
                yield break;
            if (date >= from)
                yield return date;
        }
    }

    /// <summary>What it comes to a month on average while it runs: a yearly amount over 12, 0 for a one-off.</summary>
    public decimal MonthlyAmount => Repeat switch
    {
        FinanceRepeat.Monthly => Amount,
        FinanceRepeat.Yearly => Math.Round(Amount / 12m, 2),
        _ => 0m,
    };
}
