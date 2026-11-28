# OneGTMLab.NetRevenueRetention

.NET library and command line tool (nrr). Give it a CSV of each customer's monthly recurring revenue at the start and at the end of a period and it works out net revenue retention (NRR), gross revenue retention (GRR) and logo retention, with expansion, contraction and churn split out. Customers with no revenue at the start (new in the period) are left out on purpose, so they cannot flatter the number.

Part of the [OneGTMLab](https://www.onegtmlab.dev) free GTM tools. Background on the idea: [net revenue retention](https://www.onegtmlab.dev/glossary/net-revenue-retention).

## Install

```
dotnet tool install --global OneGTMLab.NetRevenueRetention
# or as a library: dotnet add package OneGTMLab.NetRevenueRetention
```

## Use

CSV columns: customer, start_mrr, end_mrr. An end_mrr of 0 means the customer churned. Library: Retention.Compute(customers) returns Nrr, Grr and LogoRetention.

```
$ dotnet run --project src/OneGTMLab.NetRevenueRetention -- sample.csv
customers at start    6
starting MRR          18,400
  expansion          +3,000
  contraction        -1,300
  churn              -2,700 (2 customers)
ending MRR            17,400
net revenue retention 94.6%
gross revenue retention 78.3%
logo retention        66.7%
```

## Test

```
dotnet run --project tests
```

Offline, no network calls, no dependencies beyond the language runtime. MIT licensed.
