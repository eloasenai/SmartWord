namespace SmartWord.Model
{
    public class ChatbotResponse
    {
        public int Id { get; set; }  // ← chave primária obrigatória

        public string Resposta { get; set; } = string.Empty;

        public int RequestId { get; set; }  // ← relacionamento (opcional)
    }
}
