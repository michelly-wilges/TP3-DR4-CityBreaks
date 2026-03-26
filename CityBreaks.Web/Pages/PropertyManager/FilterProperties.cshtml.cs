using System.ComponentModel.DataAnnotations;
using CityBreaks.Web.Models;
using CityBreaks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityBreaks.Web.Pages.PropertyManager
{
    public class FilterPropertiesModel : PageModel
    {
        private readonly IPropertyService _propertyService;

        public FilterPropertiesModel(IPropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        [BindProperty(SupportsGet = true)]
        [Display(Name = "Preço mínimo")]
        public decimal? MinPrice { get; set; }

        [BindProperty(SupportsGet = true)]
        [Display(Name = "Preço máximo")]
        public decimal? MaxPrice { get; set; }

        [BindProperty(SupportsGet = true)]
        [Display(Name = "Nome da cidade")]
        public string? CityName { get; set; }

        [BindProperty(SupportsGet = true)]
        [Display(Name = "Nome da propriedade")]
        public string? PropertyName { get; set; }

        public List<Property> Properties { get; set; } = new();

        public async Task OnGetAsync()
        {
            Properties = await _propertyService.GetFilteredAsync(MinPrice, MaxPrice, CityName, PropertyName);
        }
    }
}
