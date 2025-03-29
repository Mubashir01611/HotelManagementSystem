using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

public class Reviews
{
    [Key]
    public int ReviewID { get; set; }

    [Required, ForeignKey("User")]
    public int UserID { get; set; }
    public Users User { get; set; }

    [Required, ForeignKey("Room")]
    public int RoomID { get; set; }
    public Rooms Room { get; set; }

    [Required, Range(1, 5)]
    public int Rating { get; set; } // 1 to 5 stars

    [MaxLength(500)]
    public string Comment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
