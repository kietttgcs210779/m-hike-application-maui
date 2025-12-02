using SQLite;

namespace mHikeApplication.Models
{
    [Table("hikes")]
    public class Hike
	{
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [MaxLength(100)]
        public string Name { get; set; }

        //Core attributes for the hike
        [MaxLength(200)]
        public string Location { get; set; }
        public DateTime Date { get; set; }
        public bool ParkingAvailable { get; set; }
        public double Length { get; set; }
        [MaxLength(50)]
        public string Difficulty { get; set; }

        // Optional fields
        public string? Description { get; set; }
        public int? Rating { get; set; }
        public string? CoverPhotoPath { get; set; }
        public bool IsFavorite { get; set; }
    }
}
