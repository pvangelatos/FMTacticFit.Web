# ⚽ FM Tactic Fit Analyzer

ASP.NET Core web application που αναλύει Football Manager scouting reports
και βρίσκει τον καλύτερο παίκτη για κάθε θέση της τακτικής σου.

---

## 🚀 Features

- Upload HTML scouting report (υποστηρίζει 500+ παίκτες)
- Επιλογή τακτικής (4-3-3, 4-2-3-1, 3-5-2)
- Flexible position matching (π.χ. MC μπορεί να παίξει DM)
- Top N υποψήφιοι ανά θέση με visual fit score
- Color coding: 🟢 85+ / 🟡 70-84 / 🔴 <70

---

## 🛠️ Tech Stack

- ASP.NET Core 10 / Razor Pages
- Bootstrap 5
- HtmlAgilityPack
- System.Text.Json
- LINQ

---

## 📁 Project Structure
```
FMTacticFit.Web/
├── Analytics/        # TacticFitCalculator, RoleWeights
├── Exceptions/       # Custom exception handling
├── Models/           # Player, Tactic, TacticPosition, PlayerFit
├── Parsers/          # HTML & JSON parsers
├── Pages/            # Razor Pages (Index, Results)
├── Utilities/        # Logger
├── tactics/          # JSON tactic definitions
└── wwwroot/          # Static files
```

---

## ▶️ How to Run
```bash
git clone https://github.com/YOUR_USERNAME/FMTacticFit.Web
cd FMTacticFit.Web
dotnet run
```

Άνοιξε τον browser στο `http://localhost:5200`

---

## 🗂️ Tactic Files

Οι τακτικές ορίζονται σε JSON files στον φάκελο `tactics/`:
```json
{
  "Name": "4-3-3 Attack",
  "Formation": "4-3-3",
  "Positions": [
    { "PositionCode": "ST", "Role": "Striker", "Label": "Striker" },
    ...
  ]
}
```

Μπορείς να προσθέσεις δικές σου τακτικές χωρίς αλλαγές στον κώδικα.

---

## 📊 Supported Roles

| Role | Key Attributes |
|---|---|
| Goalkeeper | Positioning, Concentration, Decisions |
| Full Back | Tackling, Crossing, Pace, Stamina |
| Centre Back | Marking, Tackling, Heading, Positioning |
| Ball Winning Mid | Tackling, Marking, Stamina, Aggression |
| Advanced Playmaker | Passing, Vision, Decisions, Technique |
| Winger | Pace, Dribbling, Crossing, Acceleration |
| Striker | Finishing, Off The Ball, Composure, Pace |

---

## 🗺️ Roadmap

- [ ] Blazor UI version
- [ ] Smart assignment (αποφυγή διπλοανάθεσης)
- [ ] Custom role builder
- [ ] Export αποτελεσμάτων σε PDF

---

## 👤 Author

Panagiotis Vangelatos— Career changer from Military Logistics to Software Development.

## 🔗 Related Projects

- [FM StatHub](https://github.com/pvangelatos/FMStatHub) — Console version
- [FM StatHub Web](https://github.com/pvangelatos/FMStatHub.Web) — Web analytics
