namespace PersonalDictionary.WebApi.DTO
{
    public class UpdateWordDTO
    {
        public string Text { get; set; } = null!;
        public string? Pronunciation { get; set; }
    }

    public class UpdateMeaningDTO
    {
        public int WordId { get; set; }
        public string PartOfSpeech { get; set; } = null!;
        public string VietnameseMeaning { get; set; } = null!;
        public string? ExampleEnglish { get; set; }
        public string? ExampleVietnamese { get; set; }
    }
}
