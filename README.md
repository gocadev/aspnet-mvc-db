# ASP.NET Core MVC Application (.NET Core 3.1)

Ovo je ASP.NET Core MVC projekat razvijen u .NET Core 3.1 radi stabilnosti. Projekat koristi SQL Server bazu podataka i lokalni razvojni server.

---

## 🚀 Tehnologije

- ASP.NET Core MVC 3.1  
- C#  
- Entity Framework Core  
- SQL Server (lokalni)  
- Visual Studio / Visual Studio Code  
- Git & GitHub  

---

## 📦 Struktura projekta
/src 
	/NazivProjekta 
/schema 
	schema.sql 
README.md 
.gitignore


- **src/** – glavni izvorni kod aplikacije  
- **schema/** – SQL šema baze sa podacima
- **appsettings.json** – lokalna konfiguracija (ignorisan u Git-u)  

---

## 🗄️ Baza podataka

Projekat koristi SQL Server bazu.

### Šema baze
U folderu `/schema` nalazi se fajl: schema.sql


Ovaj fajl sadrži **strukturu baze** (tabele, ključeve, indekse), sa podacima.

### Lokalni connection string (primer)

> Napomena: `appsettings.json` je ignorisan u GitHub repozitorijumu radi bezbednosti.

Primer connection stringa za lokalni SQL Server:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=e001985;Trusted_Connection=True;MultipleActiveResultSets=true"
}

Licenca
Ovaj projekat je interni i nije namenjen javnoj distribuciji, osim ako vlasnik ne odluči drugačije.



