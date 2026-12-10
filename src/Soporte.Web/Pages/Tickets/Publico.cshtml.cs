using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Soporte.Abstracciones.DTOs;
using Soporte.Web.Servicios;

namespace Soporte.Web.Pages.Tickets;

[AllowAnonymous]
public class PublicoModel : PageModel
{
    private readonly ITicketsApiServicio _ticketsApi;
    private readonly ICatalogosApiServicio _catalogosApi;

    public PublicoModel(ITicketsApiServicio ticketsApi, ICatalogosApiServicio catalogosApi)
    {
        _ticketsApi = ticketsApi;
        _catalogosApi = catalogosApi;
    }

    [BindProperty]
    public CrearTicketPublicoDto Ticket { get; set; } = new();

    public IReadOnlyList<SelectListItem> Categorias { get; private set; } = Array.Empty<SelectListItem>();
    public string? MensajeError { get; private set; }
    public TicketPublicoConfirmacionDto? Confirmacion { get; private set; }

    public async Task OnGetAsync()
    {
        await CargarCategoriasAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await CargarCategoriasAsync();
            return Page();
        }

        var resultado = await _ticketsApi.CrearPublicoAsync(Ticket);

        if (!resultado.Exito)
        {
            MensajeError = resultado.Mensaje ?? "No se pudo registrar el ticket. Intentá nuevamente.";
            await CargarCategoriasAsync();
            return Page();
        }

        Confirmacion = resultado.Datos;
        return Page();
    }

    private async Task CargarCategoriasAsync()
    {
        var resultado = await _catalogosApi.ListarCategoriasAsync();
        if (resultado.Exito && resultado.Datos is not null)
        {
            Categorias = resultado.Datos
                .Select(c => new SelectListItem(c.Nombre, c.Id.ToString()))
                .ToList();
        }
    }
}
