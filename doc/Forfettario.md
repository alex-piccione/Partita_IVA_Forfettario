# Guida al Regime Forfettario

Questa guida fornisce una riepilogo delle regole fondamentali del **Regime Forfettario**, il regime naturale di favore per le micro e piccole imprese in Italia.

## Caratteristiche Principali

### 1. Esclusione da IVA e Imposte Indirette
Nel regime forfettario non si addebita l'IVA in fattura. Questo significa che:
- Non si applica l'IVA sulle prestazioni rese.
- Non è possibile detrarre l'IVA sugli acquisti effettuati per la attività professionale.

### 2. Tassazione Semplificata (Imposta Sostitutiva)
Al posto dell'IRPEF, si paga un'unica imposta sostutiva calcolata sulla base del reddito imponibile. L'aliquota dipende dal tipo di attività:
- **5%** per i nuovi enti/professionisti nei primi 5 anni (se rispettano determinati requisiti).
- **15%** per tutte le altre attività.

### 3. Determinazione del Reddito Imponibile
Il reddito non è calcolato sui costi reali sostenuti, ma tramite un **coefficiente di redditività** stabilito dalla legge per ogni categoria di attività.

$$ \text{Reddito Imponibile} = \text{Ricavi Totali} \times \text{Coefficiente di Redditività} $$

Le spese sono stimate forfettariamente attraverso questo coefficiente, eliminando la necessità di tenere una contabilità analitica dei costs.

### 4. Contributi Previdenziali
Oltre all'imposta sostutiva, bisogna considerare i contributi previdenziali obbligatori. Per i professionisti con cassa autonoma o gestioni separate INPS, questi possono essere dedotti dal reddito prima della tassazione se pagati nell'anno d'imposta.

---

## Esempio Pratico: Fatturazione Netta

Uno dei problemi più comuni riguarda la conversione tra importo netto desiderato e importo lordo da fatturare quando si opera con aziende o altri soggetti terzi.

### Caso Studio: Fatturare 300€ Netti

Suponiamo che tu voglia incassare esattamente **300€ netti** come compenso per una prestazione professionale, operando nel regime forfettario con gestione separata INPS.

#### Variabili da considerare:
1.  **Ritenuta d'acconto:** Se lavori verso un soggetto tenitore IVA (azienda), questa potrebbe dover applicare una ritenuta d'acconto (solitamente il 20%) se fossi in regime ordinario, ma nel forfettario **non si applica la ritenuta d'acconto**. Tuttavia, l'importo deve comunque coprire gli oneri sociali.
2.  **Contributi INPS Gestione Separata:** La percentuale varia annualmente (es. circa il 26%). Questi contributi vengono calcolati sul reddito imponibile.

#### Il Calcolo Inverso
Per ottenere un netto garantito, dobbiamo partire dall'idea che il cliente ti pagherà un totale che, dopo aver sottratto i contributi dovuti, lasci tuo quel valore.

Formula inversa:
$$ \text{Netto} = \text{Lordo} \times [1 - C \times I - C \times (1 - I) \times T] $$

Dove:
- $C$ = Coefficiente di Redditività
- $I$ = Aliquota INPS Gestione Separata
- $T$ = Aliquota Imposta Sostitutiva (5% o 15%)

Inversamente:
$$ \text{Lordo} = \frac{\text{Netto}}{[1 - C \times I - C \times (1 - I) \times T]} $$

*(Approfondimento tecnico disponibile nelle implementazioni software del progetto)*
