## 1\. Întrebarea

1. Câte evaluări îi trebuie modelului de recomandare? (curba de învățare) · RMSE

## 2\. Rezultatele

Rezultatele afișate de aplicație (pagina Admin, după apăsarea „Reantrenează modelul de recomandare”, pentru fiecare procent din setul de antrenare):

|Configurația|Rezultate|
|-|-|
|C1 — 100% din setul de antrenare|5277 evaluări folosite · RMSE = 0.72|
|C2 — 60% din setul de antrenare|3166 evaluări folosite · RMSE = 0.85|
|C3 — 10% din setul de antrenare|516 evaluări folosite · RMSE = 1.28|

(Setul de test a rămas identic la toate cele 3 rulări, s-a variat doar cât din setul de antrenare a văzut modelul, ca rezultatele să fie direct comparabile.)

## 3\. Concluzia și implementarea

* Configurația aleasă: **C1 (100%)** · de ce: are cel mai mic RMSE dintre toate cele trei (0.72). Curba arată o scădere clară și constantă a erorii pe măsură ce crește volumul de date (1.28 → 0.85 → 0.72). Nu există încă un punct de saturație, deci modelul tot beneficiază de evaluări suplimentare. Cu foarte puține date (10%), eroarea e cu aproape 78% mai mare decât la setul complet, ceea ce arată că recomandările ar fi mult mai slabe pentru o bibliotecă nou-înființată, cu puțini cititori activi.
* Unde este implementată în aplicație: pagina **Admin** (`/Admin`), serviciul **`RecommenderTrainer.TrainAsync(double trainFraction)`** (`Biblioteca/Services/RecommenderTrainer.cs`) și acțiunea **`AdminController.Retrain`** (`Biblioteca/Controllers/AdminController.cs`). Formularul din `Views/Admin/Index.cshtml` are un selector cu cele 3 procente (100% / 60% / 10%), iar după reantrenare pagina afișează câte evaluări s-au folosit și RMSE-ul obținut.

## 4\. Folosirea AI

* Instrumente folosite: Claude.
* La ce pași: am folosit Claude ca să mă ajute exact unde să implementez si la ce metodă se adaugă parametrul `trainFraction`, în `RecommenderTrainer` și `AdminController`. Si să înțeleg ce face efectiv antrenarea împărțirea train/test.

