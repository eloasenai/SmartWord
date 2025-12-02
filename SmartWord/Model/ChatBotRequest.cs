namespace SmartWord.Model
{
    public class ChatbotRequest
    {
        public int Id { get; set; }  // ← chave primária obrigatória

        public string Pergunta { get; set; } = string.Empty;

        public DateTime Data { get; set; } = DateTime.Now;
    }
}
