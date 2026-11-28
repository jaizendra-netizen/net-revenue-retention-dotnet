using OneGTMLab.NetRevenueRetention;

if (args.Length == 0 || args[0] is "-h" or "--help")
{
    Console.Error.WriteLine("usage: nrr customers.csv\nCSV columns: customer, start_mrr, end_mrr (end_mrr 0 = churned; start_mrr 0 = new in the period, left out). More: https://www.onegtmlab.dev/glossary/net-revenue-retention");
    return 2;
}
try
{
    Console.Write(Retention.Format(Retention.Compute(Retention.ParseCsv(File.ReadAllText(args[0])))));
    return 0;
}
catch (Exception e) when (e is ArgumentException or IOException)
{
    Console.Error.WriteLine("error: " + e.Message);
    return 1;
}
