using System.ComponentModel.DataAnnotations;

public class Pais
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del país es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre del país no puede exceder los 100 caracteres.")]
    public string Nombre { get; set; }

    [Required(ErrorMessage = "La cantidad de habitantes es obligatoria.")]
    [Range(1, int.MaxValue, ErrorMessage = "La cantidad de habitantes debe ser un número positivo.")]
    public int CantHabitantes { get; set; }

    [Required(ErrorMessage = "El nombre del delegado es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre del delegado no puede exceder los 100 caracteres.")]
    public string NombreDelegado { get; set; }

    [Required(ErrorMessage = "El teléfono del delegado es obligatorio.")]
    [Phone(ErrorMessage = "El formato del teléfono no es válido.")]
    [StringLength(15, ErrorMessage = "El teléfono del delegado no puede exceder los 15 caracteres.")]
    public string TelefonoDelegado { get; set; }
}