namespace PersonalDictionary.WebApi.DTO
{
    public class WordResponseDTO
    {
        public int Id { get; set; }
        public string Text { get; set; } = null!;
        public string? Pronunciation { get; set; }
        public List<string> Meanings { get; set; } = new();
    }
}