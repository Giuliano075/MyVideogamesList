using System.Security.Principal;
using MyVideogamesList.Models;

namespace MyVideogamesList.Services;

public class CompanyService
{
    private readonly List<Company> _companies = new();
    public Company? SearchCompany(Company comp)
    {
        foreach(var compIndex in _companies)
        {
            if(compIndex.Name == comp.Name)
            {
                return compIndex;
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
        }
        else
        {
            throw new ArgumentException($"{comp.Name} is already in the companies list.", nameof(comp));
        }
    }
    public List<Company> ListCompanies()
    {
        return new List<Company>(_companies);
    }
}
