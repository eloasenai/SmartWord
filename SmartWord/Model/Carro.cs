using System.ComponentModel.DataAnnotations;

namespace SmartWord.Model
{
    public class Carro
    {
        public Guid CarroId { get; set; }
        [Required(ErrorMessage = "Campo Modelo Obrigatório")]
        public string? Modelo { get; set; }
        [Required(ErrorMessage = "Campo Marca Obrigatório")]
        public string? Marca { get; set; }
        [Required(ErrorMessage = "Campo Placa Obrigatório")]
        public string? Placa { get; set; }
        [Required(ErrorMessage = "Campo bateria Obrigatório")]
        public double? PersBateria { get; set; } = 0;

        public Guid? UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
    }
}
