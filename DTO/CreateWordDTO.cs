namespace PersonalDictionary.WebApi.DTO
{
    public class CreateWordDto
    {
        public string Text { get; set; } = null!;
        public string? Pronunciation { get; set; }
        public List<CreateMeaningDto> Meanings { get; set; } = new();
    }

    public class CreateMeaningDto
    {
        public string PartOfSpeech { get; set; } = null!;
        public string VietnameseMeaning { get; set; } = null!;
        public string? ExampleEnglish { get; set; }
        public string? ExampleVietnamese { get; set; }
    }
}