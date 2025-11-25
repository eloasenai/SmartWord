using Microsoft.AspNetCore.Identity;

namespace SmartWord.Model
{
    public class Usuario : IdentityUser
    {
        public Guid UsuarioId { get; set; }
        public int Cpf { get; set; }

    }
}
