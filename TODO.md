# TODO

## Backlog

### 🛈 Use Case 1: Informazione
*Stato: ✅ Base implementata*

L'utente consulta l'elenco dei codici ATECO o legge la guida al Regime Forfettario.

- [ ] *(Niente — già funzionante)*

---

###  Use Case 2: Calcolo Forfettario
*Stato: ⚠️ Da sistemare*

L'utente inserisce un **netto giornaliero** (o annuo) e ottiene: Fatturato (lordo), INPS, Imposta Sostitutiva, Netto annuo.

**Problemi attuali:**
- [x] **Fix formula: includere i costi** — `ForfettarioCalculator.generateReport` ignora `AnnualGeneralCosts`. La formula non sottrae i costi dal reddito imponibile.
- [ ] **Rinominare `Report`** → `ForfettarioResult` (il nome "Report" è fuorviante)
- [ ] **Eliminare doppioni** — l'attuale modulo `RalCalculator` calcola in realtà valori **Forfettario** (mal nominato). Dopo aver sistemato `ForfettarioCalculator`, decidere se unificare o eliminare uno dei due.

**UX collegata:**
- [ ] **Aggiungere riga costi nella TUI** — mostrare `Costi annui deducibili` sia nella tabella Risultati che nella tabella Parametri
- [ ] **Settings editor: ESC per uscire** — permettere di cancellare la modifica con ESC
- [ ] **Settings editor: valore corrente** — mostrare `[grey89]Valore corrente: {X}[/]` prima di ogni prompt
- [ ] **Settings editor: preview iniziale** — mostrare una tabella riassuntiva prima di iniziare le modifiche

---

###  Use Case 3: Confronto Forfettario vs Dipendente
*Stato: ❌ Da implementare*

L'utente inserisce uno scenario Forfettario (es. fatturato €65k) e uno scenario dipendente (es. RAL €55k) e confronta i risultati fianco a fianco: netto, contributi pensionistici, tasse.

**Sotto‑componenti:**

- [ ] **Calcolatore RAL dipendente** — da RAL lorda calcolare:
  - INPS lavoratore (~9,19%)
  - INPS datore di lavoro (~23,81%)
  - IRPEF (scaglioni progressivi)
  - Addizionali regionali / comunali
  - Netto annuo
  - TFR
  - Tipo restituito: `RalResult` con tutti i campi sopra
- [ ] **Parametro pensione volontaria** — aggiungere `VoluntaryPensionContribution` a `Settings` (€/anno), mostrato come deduzione extra nel Forfettario
- [ ] **Vista comparativa** — mostrare i due scenari fianco a fianco
- [ ] **Grafici a torta** — due grafici che mostrano: Lordo → deduzioni → Netto per ogni regime
- [ ] **Confronto pensionistico** — evidenziare i contributi totali versati (Forfettario INPS vs Dipendente INPS lav. + ditta)
- [ ] **Compensazione pensione volontaria** — mostrare quanto la pensione volontaria colma il gap

---

### 📄 PDF Output
- [ ] **Auto-apertura PDF** — dopo aver salvato un PDF, aprirlo automaticamente con il visualizzatore di sistema (`xdg-open` su Linux, `open` su macOS, `explorer.exe` su Windows)
- [ ] **Cartella PDF configurabile** — aggiungere `PdfOutputDir: string option` a `Settings`; attualmente hardcoded in tre punti di `Program.fs`

## Done

1. Creazione progetto
2. Setup infrastruttura test
3. Rewrite motore Core
4. Implementazione Calcolatore RAL
5. Configurazione Settings — tipi, validatore, manager
6. Tentativo TUI con Mire (abbandonato — crash runtime)
7. TUI con Spectre.Console — menu, calcolatore, editor settings
8. Merge feat/02 (Settings Config) + feat/04 (Spectre TUI) su main
9. Unificazione calcolatori per usare Settings
10. UI Polish — localizzazione italiana, due tabelle, evidenziazione RAL
11. **Fix convergenza binary search** — upper bound dinamico + epsilon; 4 test di precisione
12. **Flag CLI** — `--daily-net`, `--ateco`, `--years`, `--workdays`, `--costs`, `--prev-fatturato`, `--help`
13. **PDF Export** — QuestPDF per report RAL, codici ATECO e guida regime
14. **Estrazione Settings Editor** — da `Program.fs` a modulo dedicato
15. **UX Polish batch** — colori, label italianizzate (NET → Netto), tariffa oraria