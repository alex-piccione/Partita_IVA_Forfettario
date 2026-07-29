# ATECO Codes Reference — Software Developers

This document lists common **ATECO** (Classificazione delle Attività Economiche) codes used by Italian freelancers and Partita IVA holders in the tech/software sector. Each code has an associated **coefficiente di redditività** under Regime Forfettario.

## What is ATECO?

The ATECO code identifies your economic activity type. It determines:
- The **profitability coefficient** applied to your invoiced revenue to calculate taxable income (*reddito imponibile*).
- Eligibility thresholds and any special rules.

Under Regime Forfettario:
```
Reddito Imponibile = Fatturato × Coefficiente Redditività
```

Lower coefficients mean more of your revenue stays as "net" before taxes.

---

## Common Codes for Software Developers

| Code | Description | Coefficiente Redditività | Notes |
|------|-------------|--------------------------|-------|
| **62.01** | Computer programming activities | **67%** | Most common; web dev, app development, consulting |
| **62.02** | Computer consultancy activities | **67%** | IT strategy, architecture, project management |
| **62.03** | Management consultancy with IT focus | **67%** | Digital transformation, ERP implementation |
| **62.09** | Other IT activities not elsewhere classified | **78%** | Niche services like QA testing, data entry automation |
| **63.11** | Data processing, hosting, related activities | **67%** | SaaS platforms, cloud infrastructure, API services |
| **63.12** | Web portals & content publishing | **67%** | Blogging, content sites, digital media |
| **63.99** | Other information service activities | **78%** | Miscellaneous info services without specific code |
| **70.22** | Business and other management consultancy | **67%** | Agile coaching, DevOps advisory, team training |

### Recommended Default: `62.01`

For most freelance software engineers doing coding, web apps, or mobile development, **62.01** at **67%** is the standard choice. This means only 67% of your invoiced amount becomes taxable income.

#### Example: €100k fatturato with code 62.01
- Reddito Imponibile = €100,000 × 0.67 = **€67,000**
- INPS on €67k ≈ €17,420 (at 26%)
- Taxable base after INPS deduction ≈ €49,580
- Substitute tax @ 5% (first 5 years) ≈ **€2,479**

---

## How to Find Your Correct ATECO Code

1. Visit [http://www.adeg.it](https://www.adeg.it) → search "tabella ATECO".
2. Search keywords matching your main activity ("programmazione", "consulenza informatica").
3. Pick the first match that accurately describes >50% of your work.
4. Confirm with a commercialista if unsure — wrong code can trigger audits.

---

## Important Reminders

- You must declare your ATECO code when opening your Partita IVA.
- Changing ATECO mid-year requires a formal communication to Agenzia delle Entrate.
- If you have multiple activities, use the one representing the majority (>50%) of revenues.
- The coefficient applies per year based on your declared ATECO — it does NOT change unless you switch codes.

---

*Last updated: 2025. Coefficients reflect current Ministero dell'Economia guidelines.*
