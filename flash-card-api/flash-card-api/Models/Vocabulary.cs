namespace flash_card_api.Models
{
    public class Vocabulary
    {
        public long Id { get; set; }
        public string Word { get; set; } = String.Empty;
        public string Meaning { get; set; } = String.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
