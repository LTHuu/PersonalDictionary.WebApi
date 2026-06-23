namespace PersonalDictionary.WebApi.DTO
{
    public class MeaningResponseDTO
    {
        public int Id { get; set; }
        public int WordId { get; set; }
        public string WordText { get; set; } = string.Empty;
        public string PartOfSpeech { get; set; } = null!;
        public string VietnameseMeaning { get; set; } = null!;
        public string? ExampleEnglish { get; set; }
        public string? ExampleVietnamese { get; set; }
    }
}
