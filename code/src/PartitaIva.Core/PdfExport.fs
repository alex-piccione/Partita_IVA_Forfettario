module PartitaIva.Core.PdfExport

open System
open System.IO
open QuestPDF.Fluent
open QuestPDF.Helpers
open QuestPDF.Infrastructure
open PartitaIva.Core.RalCalculator

// Set license once at module init
do QuestPDF.Settings.License <- LicenseType.Community

// ------------------------------------------------------------------
// ATECO data
// ------------------------------------------------------------------

type private AtecoEntry = {
    Code        : string
    Description : string
    Coefficient : decimal
}

let private atecoEntries : AtecoEntry list = [
    { Code = "62.01"; Description = "Computer programming activities"; Coefficient = 0.67m }
    { Code = "62.02"; Description = "Computer consultancy activities"; Coefficient = 0.67m }
    { Code = "62.03"; Description = "Management consultancy with IT focus"; Coefficient = 0.67m }
    { Code = "62.09"; Description = "Other IT activities not elsewhere classified"; Coefficient = 0.78m }
    { Code = "62.10"; Description = "Software development, IT consulting"; Coefficient = 0.67m }
    { Code = "62.11"; Description = "Software development (generic)"; Coefficient = 0.67m }
    { Code = "62.12"; Description = "Web development"; Coefficient = 0.67m }
    { Code = "62.13"; Description = "System integration"; Coefficient = 0.67m }
    { Code = "62.14"; Description = "IT project management"; Coefficient = 0.67m }
    { Code = "62.15"; Description = "IT quality assurance"; Coefficient = 0.67m }
    { Code = "62.19"; Description = "Other IT consulting"; Coefficient = 0.67m }
    { Code = "62.20"; Description = "Hosting and related services"; Coefficient = 0.67m }
    { Code = "62.29"; Description = "Other software consultancy"; Coefficient = 0.67m }
    { Code = "62.30"; Description = "Computer facilities management"; Coefficient = 0.67m }
    { Code = "62.39"; Description = "Other IT services"; Coefficient = 0.67m }
    { Code = "63.11"; Description = "Data processing, hosting, cloud"; Coefficient = 0.67m }
    { Code = "63.12"; Description = "Web portals and content publishing"; Coefficient = 0.67m }
    { Code = "63.19"; Description = "Other web/info services"; Coefficient = 0.67m }
    { Code = "63.21"; Description = "Data entry services"; Coefficient = 0.67m }
    { Code = "63.29"; Description = "Other information activities"; Coefficient = 0.67m }
    { Code = "63.99"; Description = "Other information service activities n.e.c."; Coefficient = 0.78m }
]

/// Public ATECO entry for console display
[<CLIMutable>]
type AtecoDisplayEntry = {
    Code        : string
    Description : string
    Coefficient : decimal
}

let atecoEntriesForDisplay () : AtecoDisplayEntry list =
    atecoEntries |> List.map (fun e -> {
        Code = e.Code
        Description = e.Description
        Coefficient = e.Coefficient
    })

// ------------------------------------------------------------------
// Style helpers
// ------------------------------------------------------------------

let private headerStyle (container: IContainer) =
    container
        .BorderBottom(1.0f)
        .PaddingVertical(5.0f)
        .DefaultTextStyle(fun t ->
            t.SemiBold().FontSize(10.0f).FontColor(Colors.Black))

let private cellStyle (container: IContainer) =
    container
        .BorderBottom(0.5f)
        .BorderColor(Colors.Grey.Lighten2)
        .PaddingVertical(4.0f)
        .DefaultTextStyle(fun t ->
            t.FontSize(9.0f).FontColor(Colors.Black))

let private titleStyle (container: IContainer) =
    container
        .PaddingBottom(10.0f)
        .DefaultTextStyle(fun t ->
            t.SemiBold().FontSize(18.0f).FontColor(Colors.Blue.Medium))

let private subtitleStyle (container: IContainer) =
    container
        .PaddingBottom(6.0f)
        .DefaultTextStyle(fun t ->
            t.FontSize(11.0f).FontColor(Colors.Grey.Darken1))

let private bodyStyle (container: IContainer) =
    container
        .PaddingBottom(4.0f)
        .DefaultTextStyle(fun t ->
            t.FontSize(10.0f).FontColor(Colors.Black))

let private disclaimerStyle (container: IContainer) =
    container
        .DefaultTextStyle(fun t ->
            t.FontSize(8.0f).FontColor(Colors.Grey.Darken2).Italic())

// ------------------------------------------------------------------
// RAL report
// ------------------------------------------------------------------

let saveRalReport (res: RalResult) (settings: Settings) (outputPath: string) : unit =
    let coeff   = SettingsValidator.resolveCoefficient settings.AtecoCode
    let inps    = SettingsValidator.resolveInpsRate settings.YearsOfPartitaIva
    let taxRate = SettingsValidator.resolveSubstituteTaxRate settings.YearsOfPartitaIva

    let thresholdText =
        if res.BelowThreshold then "Sì (sotto 85.000 EUR)" else "No (sopra 85.000 EUR)"

    Document.Create(fun doc ->
        doc.Page(fun page ->
            page.Size(PageSizes.A4) |> ignore
            page.Margin(2.0f, Unit.Centimetre) |> ignore
            page.DefaultTextStyle(fun t -> t.FontFamily("Arial")) |> ignore

            page.Header().Element(titleStyle).Text("Calcolo Forfettario") |> ignore

            let now = DateTime.Now.ToString("dd/MM/yyyy HH:mm")

            page.Content().Column(fun col ->
                col.Item().Element(subtitleStyle).Text($"Generato il {now}") |> ignore

                // ---- Results table ----
                col.Item().PaddingTop(10.0f).Element(bodyStyle).Text("Risultati") |> ignore
                col.Item().Table(fun table ->
                    table.ColumnsDefinition(fun cols ->
                        cols.RelativeColumn(2.0f) |> ignore
                        cols.RelativeColumn(1.0f) |> ignore
                    ) |> ignore

                    table.Header(fun h ->
                        h.Cell().Element(headerStyle).Text("Voce") |> ignore
                        h.Cell().Element(headerStyle).AlignRight().Text("Valore") |> ignore
                    ) |> ignore

                    let addRow (label: string) (value: string) =
                        table.Cell().Element(cellStyle).Text(label) |> ignore
                        table.Cell().Element(cellStyle).AlignRight().Text(value) |> ignore

                    let dailyNet = res.InputDailyNet |> Option.defaultValue 0m

                    addRow "Netto Giornaliero" $"{dailyNet:F2} EUR"
                    addRow "Lordo Giornaliero" $"{res.DailyGross:F2} EUR"
                    addRow "Lordo Annuo (Fatturato)" $"{res.AnnualGross:F2} EUR"
                    addRow "Reddito Imponibile" $"{res.RedditoImponibile:F2} EUR"
                    addRow "Contributi INPS" $"{res.InpsContributions:F2} EUR"
                    addRow "Costi annui configurati" $"{settings.AnnualGeneralCosts:F2} EUR"
                    addRow "Costi dedotti (effettivi)" $"{res.CostsDeduction:F2} EUR"
                    addRow "Imposta Sostitutiva" $"{res.SubstituteTax:F2} EUR"
                    addRow "Netto Annuo" $"{res.AnnualNet:F2} EUR"
                    addRow "Sotto soglia 85k EUR" thresholdText
                ) |> ignore

                // ---- Config table ----
                col.Item().PaddingTop(15.0f).Element(bodyStyle).Text("Parametri di calcolo") |> ignore
                col.Item().Table(fun table ->
                    table.ColumnsDefinition(fun cols ->
                        cols.RelativeColumn(2.0f) |> ignore
                        cols.RelativeColumn(1.0f) |> ignore
                    ) |> ignore

                    table.Header(fun h ->
                        h.Cell().Element(headerStyle).Text("Parametro") |> ignore
                        h.Cell().Element(headerStyle).AlignRight().Text("Valore") |> ignore
                    ) |> ignore

                    let addRow (label: string) (value: string) =
                        table.Cell().Element(cellStyle).Text(label) |> ignore
                        table.Cell().Element(cellStyle).AlignRight().Text(value) |> ignore

                    addRow "Giorni lavorativi/anno" $"{settings.EffectiveWorkdaysPerYear}"
                    addRow "Codice ATECO" settings.AtecoCode
                    addRow "Coefficiente redditivita" $"{coeff:P0}"
                    addRow "Aliquota INPS" $"{inps:P0}"
                    addRow "Aliquota Sostitutiva" $"{taxRate:P0}"
                ) |> ignore

                // Disclaimer
                col.Item().PaddingTop(20.0f).Element(disclaimerStyle).Text(
                    "Disclaimer: Il presente documento è una simulazione generata a scopo informativo. " +
                    "I valori calcolati non costituiscono consulenza fiscale. " +
                    "Si raccomanda di verificare ogni dato con un commercialista abilitato."
                ) |> ignore
            ) |> ignore
        ) |> ignore
    ).GeneratePdf(outputPath)

// ------------------------------------------------------------------
// ATECO reference
// ------------------------------------------------------------------

let saveAtecoCodes (outputPath: string) : unit =
    Document.Create(fun doc ->
        doc.Page(fun page ->
            page.Size(PageSizes.A4) |> ignore
            page.Margin(2.0f, Unit.Centimetre) |> ignore
            page.DefaultTextStyle(fun t -> t.FontFamily("Arial")) |> ignore

            page.Header().Element(titleStyle).Text("Codici ATECO — Regime Forfettario") |> ignore

            page.Content().Column(fun col ->
                col.Item().Element(subtitleStyle).Text(
                    "Elenco dei codici ATECO per sviluppatori software") |> ignore

                col.Item().PaddingTop(10.0f).Table(fun table ->
                    table.ColumnsDefinition(fun cols ->
                        cols.ConstantColumn(55.0f) |> ignore
                        cols.RelativeColumn() |> ignore
                        cols.ConstantColumn(80.0f) |> ignore
                    ) |> ignore

                    table.Header(fun h ->
                        h.Cell().Element(headerStyle).Text("Codice") |> ignore
                        h.Cell().Element(headerStyle).Text("Descrizione") |> ignore
                        h.Cell().Element(headerStyle).AlignRight().Text("Coeff.") |> ignore
                    ) |> ignore

                    for entry in atecoEntries do
                        table.Cell().Element(cellStyle).Text(entry.Code) |> ignore
                        table.Cell().Element(cellStyle).Text(entry.Description) |> ignore
                        table.Cell().Element(cellStyle).AlignRight().Text(
                            $"{entry.Coefficient:P0}") |> ignore
                ) |> ignore

                col.Item().PaddingTop(20.0f).Element(bodyStyle).Text(
                    "Il coefficiente di redditività determina la percentuale del fatturato " +
                    "che diventa reddito imponibile. Un coefficiente più basso è più vantaggioso."
                ) |> ignore

                col.Item().PaddingTop(10.0f).Element(disclaimerStyle).Text(
                    "Fonte: Ministero dell'Economia — coefficienti in vigore per il Regime Forfettario."
                ) |> ignore
            ) |> ignore
        ) |> ignore
    ).GeneratePdf(outputPath)

// ------------------------------------------------------------------
// Regime Forfettario info
// ------------------------------------------------------------------

let saveRegimeInfo (outputPath: string) : unit =
    Document.Create(fun doc ->
        doc.Page(fun page ->
            page.Size(PageSizes.A4) |> ignore
            page.Margin(2.0f, Unit.Centimetre) |> ignore
            page.DefaultTextStyle(fun t -> t.FontFamily("Arial")) |> ignore

            page.Header().Element(titleStyle).Text("Regime Forfettario — Guida rapida") |> ignore

            page.Content().Column(fun col ->
                col.Item().Element(subtitleStyle).Text("Cos'è il Regime Forfettario?") |> ignore

                col.Item().Element(bodyStyle).Text(
                    "Il Regime Forfettario è un regime fiscale agevolato per persone fisiche che " +
                    "esercitano attività di impresa, arte o professione in modo abituale. " +
                    "È caratterizzato da una tassazione sostitutiva ridotta e da esenzione IVA."
                ) |> ignore

                col.Item().PaddingTop(8.0f).Element(subtitleStyle).Text(
                    "Requisiti di accesso") |> ignore
                col.Item().Element(bodyStyle).Text(
                    "- Ricavi/compensi non superiori a 85.000 EUR annui\n" +
                    "- Spese per lavoro dipendente non superiori a 20.000 EUR annui\n" +
                    "- Non aver sostenuto spese per beni strumentali > 20.000 EUR nell'anno precedente\n" +
                    "- Non partecipare a società di persone, SRL trasparenti o associazioni"
                ) |> ignore

                col.Item().PaddingTop(8.0f).Element(subtitleStyle).Text(
                    "Come funziona il calcolo") |> ignore
                col.Item().Element(bodyStyle).Text(
                    "1. Fatturato annuo (lordo incassato)\n" +
                    "2. Reddito imponibile = Fatturato × Coefficiente redditività\n" +
                    "3. Contributi INPS = Reddito imponibile × Aliquota INPS (26% Gestione Separata)\n" +
                    "4. Base imponibile = Reddito imponibile − INPS − Costi deducibili\n" +
                    "5. Imposta sostitutiva = Base imponibile × Aliquota sostitutiva\n" +
                    "6. Netto annuo = Fatturato − INPS − Imposta sostitutiva"
                ) |> ignore

                col.Item().PaddingTop(8.0f).Element(subtitleStyle).Text(
                    "Aliquote sostitutive") |> ignore
                col.Item().Element(bodyStyle).Text(
                    "- Primi 5 anni di attività: 5%\n" +
                    "- Dal 6° anno in poi: 15%\n\n" +
                    "L'aliquota si applica sulla base imponibile (reddito al netto di INPS e costi), " +
                    "NON sul fatturato lordo."
                ) |> ignore

                col.Item().PaddingTop(8.0f).Element(subtitleStyle).Text(
                    "Soglia degli 85.000 EUR") |> ignore
                col.Item().Element(bodyStyle).Text(
                    "Il fatturato annuo non deve superare 85.000 EUR. Se superato, si esce dal Regime " +
                    "Forfettario e si applica il regime ordinario IVA con tassazione IRPEF progressiva."
                ) |> ignore

                col.Item().PaddingTop(20.0f).Element(disclaimerStyle).Text(
                    "Disclaimer: Questa guida è puramente informativa. " +
                    "Per una consulenza personalizzata, consultare un commercialista."
                ) |> ignore
            ) |> ignore
        ) |> ignore
    ).GeneratePdf(outputPath)