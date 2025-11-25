using System.ComponentModel.DataAnnotations;

namespace SmartWord.Model
{
    public class HistoricoDeRecarga
    {
        public Guid HistoricoDeRecargaId { get; set; }
        [Required(ErrorMessage = "campo Obrigatório")]
        [DataType(DataType.Date)]
        public DateTime DiaDaRecarga { get; set; }
        public string Lugar { get; set; }
        [DataType(DataType.MultilineText)]
        public string Relatório { get; set; }
        public Guid CarroId { get; set; }
        public Carro Carro { get; set; }
    }
}
