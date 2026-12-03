using System.Security.AccessControl;
using MyVideogamesList.Models;
using MyVideogamesList.Services;

Company TeamCherry = new Company("Team Cherry", "" ,2014);
Company Sony = new Company("Sony Interactive Entertainment", "Hideaki Nishino", 1993);
Company Nicalis = new Company("Nicalis", "     ",2007);

Sony.Id = 2;

CompanyService CompServ = new CompanyService();

CompServ.AddCompany(Sony);
CompServ.AddCompany(TeamCherry);
CompServ.AddCompany(Nicalis);

CompServ.ShowCompanies();
