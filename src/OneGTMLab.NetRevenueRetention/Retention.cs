using System.Globalization;

namespace OneGTMLab.NetRevenueRetention;

/// <summary>One customer's recurring revenue at the start and at the end of the period.</summary>
public sealed record Customer(string Name, double StartMrr, double EndMrr);

/// <summary>Net and gross revenue retention for the customers who were paying at the start of the period.</summary>
public sealed record Result(int Customers, int Churned, double StartMrr, double Expansion, double Contraction, double Churn, double EndMrr)
{
    /// <summary>End revenue from the starting customers divided by their start revenue.</summary>
    public double Nrr => StartMrr == 0 ? 0 : EndMrr / StartMrr;
    /// <summary>Like NRR but without expansion: it can never go above 100%.</summary>
    public double Grr => StartMrr == 0 ? 0 : (StartMrr - Contraction - Churn) / StartMrr;
    public double LogoRetention => Customers == 0 ? 0 : (double)(Customers - Churned) / Customers;
}

public static class Retention
{
    /// <summary>Compute from customers. Customers with a start MRR of 0 (new in the period) are left out on purpose.</summary>
    public static Result Compute(IEnumerable<Customer> customers)
    {
        int n = 0, churned = 0;
        double start = 0, exp = 0, con = 0, churn = 0, end = 0;
        foreach (var c in customers)
        {
            if (c.StartMrr < 0 || c.EndMrr < 0) throw new ArgumentException($"negative MRR for {c.Name}");
            if (c.StartMrr == 0) continue;
            n++;
            start += c.StartMrr;
            end += c.EndMrr;
            if (c.EndMrr == 0) { churned++; churn += c.StartMrr; }
            else if (c.EndMrr > c.StartMrr) exp += c.EndMrr - c.StartMrr;
            else if (c.EndMrr < c.StartMrr) con += c.StartMrr - c.EndMrr;
        }
        return new Result(n, churned, start, exp, con, churn, end);
    }

    /// <summary>Parse CSV text with the columns customer, start_mrr, end_mrr.</summary>
    public static List<Customer> ParseCsv(string text)
    {
        var lines = text.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).ToList();
        if (lines.Count == 0) throw new ArgumentException("empty input");
        var head = lines[0].Split(',').Select(h => h.Trim()).ToList();
        int Idx(string n) { var i = head.IndexOf(n); if (i < 0) throw new ArgumentException($"missing column: {n}"); return i; }
        int ci = Idx("customer"), si = Idx("start_mrr"), ei = Idx("end_mrr");
        var list = new List<Customer>();
        foreach (var l in lines.Skip(1))
        {
            var f = l.Split(',').Select(x => x.Trim()).ToArray();
            if (!double.TryParse(f[si], NumberStyles.Float, CultureInfo.InvariantCulture, out var s) ||
                !double.TryParse(f[ei], NumberStyles.Float, CultureInfo.InvariantCulture, out var e))
                throw new ArgumentException($"non-numeric MRR for {f[ci]}");
            list.Add(new Customer(f[ci], s, e));
        }
        return list;
    }

    public static string Format(Result r)
    {
        string P(double v) => (v * 100).ToString("0.0", CultureInfo.InvariantCulture) + "%";
        string M(double v) => v.ToString("N0", CultureInfo.InvariantCulture);
        return string.Join("\n", new[]
        {
            $"customers at start    {r.Customers}",
            $"starting MRR          {M(r.StartMrr)}",
            $"  expansion          +{M(r.Expansion)}",
            $"  contraction        -{M(r.Contraction)}",
            $"  churn              -{M(r.Churn)} ({r.Churned} customers)",
            $"ending MRR            {M(r.EndMrr)}",
            $"net revenue retention {P(r.Nrr)}",
            $"gross revenue retention {P(r.Grr)}",
            $"logo retention        {P(r.LogoRetention)}",
        }) + "\n";
    }
}
