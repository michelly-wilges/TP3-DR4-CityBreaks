using System.ComponentModel.DataAnnotations;
using CityBreaks.Web.Models;
using CityBreaks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CityBreaks.Web.Pages.PropertyManager
{
    public class EditPropertyModel : PageModel
    {
        private readonly IPropertyService _propertyService;

        public EditPropertyModel(IPropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        [BindProperty]
        public EditablePropertyInputModel? Property { get; set; }

        public List<Property> Properties { get; set; } = new();

        public List<SelectListItem> CityOptions { get; set; } = new();

        public string? SuccessMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            await LoadCitiesAsync();

            if (!id.HasValue)
            {
                Properties = await _propertyService.GetAllActiveAsync();
                return Page();
            }

            var property = await _propertyService.FindByIdAsync(id.Value);

            if (property is null || property.DeletedAt != null)
            {
                return NotFound();
            }

            Property = new EditablePropertyInputModel
            {
                Id = property.Id,
                Name = property.Name,
                PricePerNight = property.PricePerNight,
                CityId = property.CityId
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await LoadCitiesAsync();

            if (Property is null)
            {
                return BadRequest();
            }

            var propertyToUpdate = await _propertyService.FindByIdAsync(Property.Id);

            if (propertyToUpdate is null || propertyToUpdate.DeletedAt != null)
            {
                return NotFound();
            }

            if (!await TryUpdateModelAsync(
                propertyToUpdate,
                nameof(Property),
                p => p.Name,
                p => p.PricePerNight,
                p => p.CityId))
            {
                return Page();
            }

            if (!TryValidateModel(Property, nameof(Property)))
            {
                return Page();
            }

            await _propertyService.SaveChangesAsync();
            SuccessMessage = "Propriedade atualizada com sucesso.";

            Property = new EditablePropertyInputModel
            {
                Id = propertyToUpdate.Id,
                Name = propertyToUpdate.Name,
                PricePerNight = propertyToUpdate.PricePerNight,
                CityId = propertyToUpdate.CityId
            };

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

        public class EditablePropertyInputModel
        {
            public int Id { get; set; }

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
