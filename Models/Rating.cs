using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace app_api.Models
{
    public class Rating
    {
        [Key]
        public int RatingId { get; set; }
        public double Overall { get; set; }
        public double Location { get; set; }
        public double InsideBuilding { get; set; }
        public double InsideRoom { get; set; }
        public double Bowl { get; set; }
        public double Paper { get; set; }
        public double Soap { get; set; }
        public double Dryer { get; set; }
    }
}
