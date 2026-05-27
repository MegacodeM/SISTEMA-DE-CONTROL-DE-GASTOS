using Microsoft.AspNetCore.Identity;

namespace ControlGastos.Infrastructure.Data;

public class ApplicationUser : IdentityUser
{
    public string? NombreCompleto { get; set; }
}
