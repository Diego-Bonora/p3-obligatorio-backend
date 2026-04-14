using System.ComponentModel.DataAnnotations;

namespace AppWeb.Models.User;

public record VMLogin
{
    //[Required(ErrorMessage = "El usuario es obligatorio")]  
    public string Username { get; set; }
    
   // [Required(ErrorMessage = "La contraseña es obligatoria")]
    public string Password { get; set; }
    
    
}