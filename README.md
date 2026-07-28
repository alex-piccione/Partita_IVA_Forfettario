# Partita IVA — Calcolatore Regime Forfettario

Strumento interattivo da terminale per calcolare e confrontare la convenienza del **Regime Forfettario** italiano.

## Cosa fa

Tre casi d'uso principali:

### 1. Informazione
- Consulta l'elenco dei **codici ATECO** con coefficienti di redditività
- Leggi la **guida al Regime Forfettario** (requisiti, aliquote, soglie)

### 2. Calcolo Forfettario
Partendo da un **netto giornaliero desiderato**, calcola:
- **Fatturato (lordo)** annuo e giornaliero necessario
- **Reddito imponibile** (fatturato × coefficiente ATECO)
- **Contributi INPS** (26% Gestione Separata)
- **Imposta sostitutiva** (5% primi 5 anni, 15% dal 6°)
- **Netto annuo** risultante
- Verifica soglia €85.000

### 3. Confronto Forfettario vs Dipendente (in arrivo)
Confronta una Partita IVA in Regime Forfettario con un rapporto di lavoro dipendente:
- **Grafici a torta** — ripartizione di fatturato/RAL in deduzioni e netto
- **Confronto pensionistico** — contributi INPS versati (lavoratore + ditta per il dipendente)
- **Piano pensionistico volontario** — aggiungi un contributo volontario al Forfettario per compensare

## Parametri configurabili

| Parametro | Descrizione |
|---|---|
| Anni di attività | Determina aliquota sostitutiva (5% / 15%) |
| Codice ATECO | Determina coefficiente di redditività |
| Giorni lavorativi/anno | Per annualizzare la tariffa giornaliera |
| Fatturato anno precedente | Per eventuali regole di continuità |
| Costi annui deducibili | Spese generali deducibili dal reddito imponibile |
| Contributo pensionistico volontario *(in arrivo)* | Per compensare la minor contribuzione INPS |

## Tecnologie

- **Linguaggio:** F# (.NET)
- **Terminale UI:** Spectre.Console
- **PDF Export:** QuestPDF
- **Test:** NUnit + Unquote

## Come eseguire

```bash
cd code
dotnet run
```

**CLI (non interattivo):**
```bash
dotnet run -- --daily-net 150 --years 3 --ateco 62.01
```