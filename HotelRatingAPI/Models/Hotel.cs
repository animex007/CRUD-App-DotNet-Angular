using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelRatingAPI.Models
{
    public class Hotel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int HotelId { get; set; }

        [Required, MaxLength(30)]
        public string HotelName { get; set; } = "";

        [Required, MaxLength(40)]
        public string ContactInfo { get; set; } = "";

        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public DateTime? ModifiedOn { get; set; }

        [Required]
        public int RatingId { get; set; }

        public Rating? Rating { get; set; }
    }
}
