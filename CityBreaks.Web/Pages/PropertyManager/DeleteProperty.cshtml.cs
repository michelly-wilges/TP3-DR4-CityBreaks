using CityBreaks.Web.Models;
using CityBreaks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityBreaks.Web.Pages.PropertyManager
{
    public class DeletePropertyModel : PageModel
    {
        private readonly IPropertyService _propertyService;

        public DeletePropertyModel(IPropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        [BindProperty]
        public Property? Property { get; set; }

        public List<Property> Properties { get; set; } = new();

        public string? SuccessMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (!id.HasValue)
            {
                Properties = await _propertyService.GetAllActiveAsync();
                return Page();
            }

            Property = await _propertyService.GetDetailsByIdAsync(id.Value);

            if (Property is null || Property.DeletedAt != null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Property is null)
            {
                return BadRequest();
            }

            await _propertyService.DeleteAsync(Property.Id);
            SuccessMessage = "Propriedade marcada como excluída com sucesso.";
            Properties = await _propertyService.GetAllActiveAsync();
            Property = null;

            return Page();
        }
    }
}
