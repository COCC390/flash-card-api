using System.ComponentModel.DataAnnotations;

namespace flash_card_api.Dtos
{
    public class CreateVocabularyRequest
    {
        [Required]
        [StringLength(100)]
        public string Word { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Meaning { get; set; } = string.Empty;
    }
}
