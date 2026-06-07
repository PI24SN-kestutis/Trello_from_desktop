# Trello Desktop

Windows Forms aplikacija, skirta Trello lentų valdymui iš darbastalio: lentų, sąrašų ir kortelių peržiūrai, kūrimui, redagavimui, trynimui, archyvavimui bei atsarginių kopijų (JSON) eksportui ir importui.

## Pagrindinės galimybės

- Prisijungimas prie Trello per API Key ir Token.
- Lentų įkėlimas bei filtravimas (įtraukiant archyvuotas).
- Lentų kūrimas, pervadinimas, trynimas ir archyvavimas.
- Sąrašų kūrimas, pervadinimas, trynimas ir archyvavimas.
- Kortelių kūrimas, redagavimas, trynimas, archyvavimas ir perkėlimas tarp sąrašų.
- Drag-and-drop kortelių perkėlimas tarp sąrašų.
- Lentos eksportas į JSON atsarginę kopiją.
- JSON atsarginės kopijos importas kaip nauja Trello lenta.
- Etikečių (labels) atkūrimas importo metu.

## Technologijos

- .NET 9 (`net9.0-windows`)
- Windows Forms
- `System.Text.Json`

## Reikalavimai

- Windows OS
- .NET SDK 9.0+
- Trello paskyra
- Trello API raktas (`API Key`) ir prieigos žetonas (`Token`)

## Kaip paleisti

1. Atsidarykite projekto aplanką.
2. Atstatykite priklausomybes ir sukompiliuokite projektą:

```bash
dotnet restore
dotnet build
```

3. Paleiskite aplikaciją:

```bash
dotnet run --project TrelloDesktop.csproj
```

## Pirmas naudojimas

1. Paleidus aplikaciją atsidarykite nustatymus (`Settings`).
2. Įveskite Trello `API Key` ir `Token`.
3. Spauskite lentų įkėlimo mygtuką (`Load Boards`).
4. Pasirinkite lentą, tada sąrašą, ir tvarkykite korteles.

## Eksportas ir importas

- Eksportas sukuria JSON failą su lentos struktūra (sąrašais, kortelėmis, etiketėmis ir kita metainformacija).
- Importas sukuria naują lentą Trello paskyroje pagal JSON atsarginę kopiją.
- Importo metu sugeneruojama ataskaita apie sukurtus objektus ir galimas klaidas.

## Projekto struktūra (trumpai)

- `Form1` - pagrindinė vartotojo sąsaja ir veiksmų valdymas.
- `TrelloClient` - žemo lygio integracija su Trello API.
- `BoardExportService` - lentos eksportas į backup modelį.
- `BoardImportService` - backup importas į naują lentą.
- `BackupJsonService` - backup JSON skaitymas/rašymas.
- `CredentialsStore` - API prisijungimo duomenų saugojimas.

## Svarbios pastabos

- Ši aplikacija veikia su jūsų Trello duomenimis. Naudokite atsargiai (ypač trynimo/archyvavimo veiksmus).
- Rekomenduojama periodiškai daryti atsargines kopijas prieš didesnius pakeitimus.

## Licencija

Šis projektas skirtas **mokymosi tikslams**.

Naudojimas, platinimas ar pritaikymas komerciniam naudojimui nėra numatytas be aiškaus autoriaus leidimo.