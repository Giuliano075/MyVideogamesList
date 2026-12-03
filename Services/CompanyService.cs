using System.Security.Principal;
using MyVideogamesList.Models;

namespace MyVideogamesList.Services;

public class CompanyService
{
    private readonly List<Company> _companies = new();
    public Company? SearchCompany(Company comp)
    {
        for(int i = 0; i < _companies.Count; i++)
        {
            if(comp.Name == _companies[i].Name)
            {
                return _companies[i];
            }
        }
        return null;
    }
    public void AddCompany(Company comp)
    {
        Company? foundCompany = SearchCompany(comp);
        if (foundCompany == null)
        {
            _companies.Add(comp);
            Console.WriteLine($"{comp.Name} was added to the list.");
        }
        else
        {
            Console.WriteLine($"{comp.Name} is already in the companies list.");
        }
    }
    public void ShowCompanies()
    {
        foreach (var company in _companies)
        {
            Console.WriteLine("----------------------------------");
            Console.WriteLine($"ID: {company.Id}");
            Console.WriteLine($"Name: {company.Name}");
            Console.WriteLine($"CEO: {company.Ceo ?? "(unknown)"}");
            Console.WriteLine($"Foundation Year: {company.FoundationYear}");
        }
    }
}
