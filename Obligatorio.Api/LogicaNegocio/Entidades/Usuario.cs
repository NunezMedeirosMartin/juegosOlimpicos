using System.ComponentModel.DataAnnotations;

public class Usuario
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "Formato de email no válido.")]
    [StringLength(100, ErrorMessage = "El email no puede exceder los 100 caracteres.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "La contraseña debe tener entre 6 y 50 caracteres.")]
    public string Contrasenia { get; set; }

    [Required(ErrorMessage = "El rol es obligatorio.")]
    [StringLength(50, ErrorMessage = "El rol no puede exceder los 50 caracteres.")]
    public string Rol { get; set; }

    public DateTime FechaRegistro { get; set; }

    public string AdminRegistro { get; set; }

    public Usuario() { }

  
}

