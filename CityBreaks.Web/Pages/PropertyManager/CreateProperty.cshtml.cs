using System.ComponentModel.DataAnnotations;
using CityBreaks.Web.Models;
using CityBreaks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CityBreaks.Web.Pages.PropertyManager
{
    public class CreatePropertyModel : PageModel
    {
        private readonly IPropertyService _propertyService;

        public CreatePropertyModel(IPropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        [BindProperty]
        public CreatePropertyInputModel Input { get; set; } = new();

        public List<SelectListItem> CityOptions { get; set; } = new();

        public string? SuccessMessage { get; set; }

        public async Task OnGetAsync()
        {
            await LoadCitiesAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await LoadCitiesAsync();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var property = new Property
            {
                Name = Input.Name,
                PricePerNight = Input.PricePerNight,
                CityId = Input.CityId
            };

            await _propertyService.AddAsync(property);

            ModelState.Clear();
            Input = new();
            SuccessMessage = "Propriedade cadastrada com sucesso.";

            await LoadCitiesAsync();
            return Page();
        }

        private async Task LoadCitiesAsync()
        {
            var cities = await _propertyService.GetCitiesAsync();

            CityOptions = cities
                .Select(city => new SelectListItem
                {
                    Value = city.Id.ToString(),
                    Text = city.Name
                })
                .ToList();
        }

        public class CreatePropertyInputModel
        {
            [Required(ErrorMessage = "Informe o nome da propriedade.")]
            [Display(Name = "Nome")]
            public string Name { get; set; } = string.Empty;

            [Required(ErrorMessage = "Informe o preço por noite.")]
            [Range(0.01, 999999, ErrorMessage = "Informe um preço maior que zero.")]
            [Display(Name = "Preço por noite")]
            public decimal PricePerNight { get; set; }

            [Required(ErrorMessage = "Selecione uma cidade.")]
            [Display(Name = "Cidade")]
            public int CityId { get; set; }
        }
    }
}
