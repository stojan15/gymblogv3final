🏋️ GymBlog SRB
Aplikacija za praćenje treninga, ishrane i makrosa — razvijena u ASP.NET MVC 5 sa Entity Framework Code First pristupom.
---
📋 Opis projekta
GymBlog je web aplikacija namenjena fitness entuzijastima koji žele da prate svoje treninge i ishranu na jednom mestu. Korisnici se mogu registrovati, prijaviti, objavljivati postove o treninzima, lajkovati tuđe postove i pratiti dnevni unos makronutrijenata (kalorije, proteini, ugljeni hidrati).
---
🚀 Funkcionalnosti
Registracija i prijava korisnika putem ASP.NET Identity
Kreiranje, pregled, izmena i brisanje postova o treninzima (CRUD)
Upload slike uz svaki post
Lajkovanje postova
Pretraga i sortiranje postova po datumu ili broju lajkova
Paginacija — prikazuje se 5 postova po stranici
Dnevni makro tracker — unos kalorija, proteina i ugljenih hidrata
Dinamički progres barovi koji prikazuju dnevni status makrosa
Zaštita stranica — nelogovani korisnici ne mogu pristupiti sadržaju
---
🛠️ Tehnologije
Tehnologija	Verzija
ASP.NET MVC	5
Entity Framework	6.5.2
ASP.NET Identity	2.x
SQL Server (LocalDB)	-
Bootstrap	3.x
jQuery + Unobtrusive Validation	-
C# / .NET Framework	4.7.2
---
⚙️ Pokretanje projekta
Preduslovi
Visual Studio 2019 ili noviji
SQL Server LocalDB (dolazi uz Visual Studio)
.NET Framework 4.7.2
Koraci
Kloniraj repozitorijum
```bash
   git clone https://github.com/tvoj-username/gymblog.git
   cd gymblog
   ```
Otvori projekat u Visual Studio
Otvori `gymblog1.sln`
Podesi konekcioni string u `Web.config`
```xml
   <connectionStrings>
     <add name="DefaultConnection"
          connectionString="Data Source=(LocalDb)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\gymblog.mdf;Initial Catalog=gymblog;Integrated Security=True"
          providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```
Pokreni migracije u Package Manager Console
```bash
   Update-Database
   ```
Pokreni aplikaciju
Pritisni `F5` ili klikni IIS Express dugme
Aplikacija se otvara na `https://localhost:PORT/Account/Login`
Registruj nalog i počni da koristiš aplikaciju
---
🗄️ Struktura baze podataka
Tabela	Opis
`Posts`	Postovi o treninzima
`Comments`	Komentari na postove
`Likes`	Lajkovi na postove
`Tags`	Tagovi za kategorisanje
`PostTags`	Veza između postova i tagova
`MacroTrackers`	Dnevni unos makronutrijenata
`AspNetUsers`	Korisnici (Identity)
`AspNetRoles`	Uloge korisnika
---
📁 Struktura projekta
```
gymblog1/
├── Controllers/
│   ├── Post1Controller.cs      # Glavne akcije (Index, Create, Edit, Delete, Stats...)
│   └── AccountController.cs   # Login, Register, Logout
├── Models/
│   ├── Post.cs                 # Model posta
│   ├── Comment.cs              # Model komentara
│   ├── Like.cs                 # Model lajka
│   ├── Tag.cs                  # Model taga
│   ├── MacroTracker.cs         # Model makro trackera
│   ├── PostService.cs          # Servis klasa za Post operacije
│   ├── IdentityModels.cs       # ApplicationUser i ApplicationDbContext
│   └── AccountViewModels.cs    # LoginViewModel, RegisterViewModel
├── Views/
│   ├── Post1/
│   │   ├── Index.cshtml        # Početna stranica sa listom postova
│   │   ├── Create.cshtml       # Kreiranje posta
│   │   ├── Edit.cshtml         # Izmena posta
│   │   ├── Delete.cshtml       # Brisanje posta
│   │   ├── Details.cshtml      # Detalji posta
│   │   ├── Stats.cshtml        # Unos makrosa
│   │   └── TeretanaBlog.cshtml # Blog stranica
│   ├── Account/
│   │   ├── Login.cshtml        # Prijava
│   │   └── Register.cshtml     # Registracija
│   └── Shared/
│       └── _Layout.cshtml      # Glavni layout
├── Migrations/                 # EF migracije
├── App_Start/
│   ├── IdentityConfig.cs       # ApplicationUserManager, SignInManager
│   ├── RouteConfig.cs          # Rutiranje
│   └── BundleConfig.cs         # JS/CSS bundlovi
└── Startup.cs                  # OWIN konfiguracija
```
---
👤 Autor
Ime: Stojkovic Mihajlo
Grupa: B
Predmet: WebProg
Godina: 2026
