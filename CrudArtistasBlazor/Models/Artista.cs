using System.ComponentModel.DataAnnotations;

namespace CrudArtistasBlazor.Models;

public class Artista
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime? FechaNacimiento { get; set; }

    [Required, StringLength(80)]
    public string PaisOrigen { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string Genero { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Biografia { get; set; }

    // Para entrevista: MUY práctico guardar URL/ruta de la foto (más fácil que varbinary)
    [StringLength(500)]
    public string? FotoUrl { get; set; }
}
