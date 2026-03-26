using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityBreaks.Web.Pages
{
    public class ExerciseMenuItem
    {
        public int Number { get; set; }
        public string Title { get; set; } = "";
        public string Page { get; set; } = "";
    }

    public class IndexModel : PageModel
    {
        public List<ExerciseMenuItem> Exercises { get; } = new()
        {
            new() { Number = 1,  Title = "Criar DbContext e configurar SQLite",        Page = "/Index" },
            new() { Number = 2,  Title = "Entidade Country e primeira migration",       Page = "/Index" },
            new() { Number = 3,  Title = "Relacionamento Country → City (1:N)",         Page = "/Index" },
            new() { Number = 4,  Title = "Entidade Property vinculada a City",          Page = "/Index" },
            new() { Number = 5,  Title = "Fluent API — configurações de colunas",       Page = "/Index" },
            new() { Number = 6,  Title = "Seed Data — dados iniciais no banco",         Page = "/Index" },
            new() { Number = 7,  Title = "Listagem de cidades na Index",                Page = "/Index" },
            new() { Number = 8,  Title = "Detalhes da cidade por parâmetro na URL",     Page = "/CityManager/CityDetails" },
            new() { Number = 9,  Title = "Formulário para cadastrar propriedade",       Page = "/PropertyManager/CreateProperty" },
            new() { Number = 10, Title = "Editar propriedade com TryUpdateModelAsync",  Page = "/PropertyManager/EditProperty" },
            new() { Number = 11, Title = "Soft Delete — exclusão lógica",               Page = "/PropertyManager/DeleteProperty" },
            new() { Number = 12, Title = "Filtros dinâmicos com IQueryable",            Page = "/PropertyManager/FilterProperties" },
        };
    }
}