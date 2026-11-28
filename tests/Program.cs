using OneGTMLab.NetRevenueRetention;
var fail = 0;
void Check(string name, bool ok) { Console.WriteLine((ok ? "ok   " : "FAIL ") + name); if (!ok) fail++; }
bool Near(double a, double b) => Math.Abs(a - b) < 1e-9;
var r = Retention.Compute(new[]
{
    new Customer("a", 100, 150), new Customer("b", 100, 60), new Customer("c", 100, 0), new Customer("d", 100, 100), new Customer("new", 0, 500),
});
Check("new customers left out", r.Customers == 4 && Near(r.StartMrr, 400));
Check("split", Near(r.Expansion, 50) && Near(r.Contraction, 40) && Near(r.Churn, 100) && r.Churned == 1);
Check("end mrr", Near(r.EndMrr, 310));
Check("nrr", Near(r.Nrr, 310.0 / 400));
Check("grr", Near(r.Grr, 260.0 / 400));
Check("logo retention", Near(r.LogoRetention, 0.75));
Check("grr never above 100%", Retention.Compute(new[] { new Customer("x", 10, 99) }).Grr <= 1);
Check("empty gives zero", Retention.Compute(Array.Empty<Customer>()).Nrr == 0);
Check("parse csv", Retention.ParseCsv("customer,start_mrr,end_mrr\nA,10,12.5\n").Count == 1);
Check("missing column", Throws(() => Retention.ParseCsv("customer,start_mrr\nA,1\n")));
Check("non numeric", Throws(() => Retention.ParseCsv("customer,start_mrr,end_mrr\nA,x,1\n")));
Check("negative", Throws(() => Retention.Compute(new[] { new Customer("n", -1, 1) })));
static bool Throws(Action a) { try { a(); return false; } catch (ArgumentException) { return true; } }
return fail;
