namespace flash_card_api.Dtos
{
    public class VocabularyResponse
    {
        public long Id { get; set; }
        public string Word { get; set; } = string.Empty;
        public string Meaning { get; set; } = string.Empty;
    }
}
