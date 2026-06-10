using LogicaNegocio.Entidades;
using LogicaNegocio.VO.AtletaVO;
using System.ComponentModel.DataAnnotations;

public class Atleta
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre completo no puede exceder los 150 caracteres.")]
    public NombreAtleta NombreCompleto { get; set; }

    [Required(ErrorMessage = "El sexo es obligatorio.")]
    [StringLength(1, ErrorMessage = "El sexo debe ser 'M' (Masculino) o 'F' (Femenino).")]
    [RegularExpression("^[MF]$", ErrorMessage = "El sexo debe ser 'M' (Masculino) o 'F' (Femenino).")]
    public string Sexo { get; set; }

    [Required(ErrorMessage = "El país es obligatorio.")]
    public Pais Pais { get; set; }

    public List<Disciplina> Disciplinas { get; set; } 
    public List<Evento> EventosDelAtleta { get; set; }


}