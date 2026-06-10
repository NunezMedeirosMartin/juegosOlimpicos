using LogicaNegocio.Entidades;
using System.ComponentModel.DataAnnotations;

public class Evento
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del evento es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre del evento no puede exceder los 100 caracteres.")]
    public string Nombre { get; set; }

    [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
    [DataType(DataType.Date, ErrorMessage = "La fecha de inicio debe ser una fecha válida.")]
    [Display(Name = "Fecha de Inicio")]
    public DateTime FechaInicio { get; set; }

    [Required(ErrorMessage = "La fecha de fin es obligatoria.")]
    [DataType(DataType.Date, ErrorMessage = "La fecha de fin debe ser una fecha válida.")]
    [Display(Name = "Fecha de Fin")]

    public DateTime FechaFin { get; set; }

    [Required(ErrorMessage = "La disciplina es obligatoria.")]
    public Disciplina Disciplina { get; set; }

    public List<Atleta> AtletasParticipantes { get; set; }
    public List<PuntajeAtletas> Puntajes { get; set; }

}
