using CityBreaks.Web.Models;

namespace CityBreaks.Web.Services
{
    public interface IPropertyService
    {
        Task<List<City>> GetCitiesAsync();
        Task<List<Property>> GetAllActiveAsync();
        Task<Property?> FindByIdAsync(int id);
        Task<Property?> GetDetailsByIdAsync(int id);
        Task AddAsync(Property property);
        Task DeleteAsync(int id);
        Task<List<Property>> GetFilteredAsync(decimal? minPrice, decimal? maxPrice, string? cityName, string? propertyName);
        Task SaveChangesAsync();
    }
}
