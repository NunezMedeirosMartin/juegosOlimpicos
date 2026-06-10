using System.ComponentModel.DataAnnotations;

public class Disciplina
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre de la disciplina es obligatorio.")]
    [StringLength(50, MinimumLength = 10, ErrorMessage = "El nombre de la disciplina debe tener un largo de entre 10 y 50 caracteres.")]
    public string Nombre { get; set; }

    [Required(ErrorMessage = "El codigo de la disciplina es obligatorio.")]
    public string Codigo { get; set; }

    [Required(ErrorMessage = "El año de integración es obligatorio.")]
    public int AnioIntegracion { get; set; }
    public List<Atleta> Atletas { get; set; }
    
    public List<Evento> Eventos { get; set; }
}