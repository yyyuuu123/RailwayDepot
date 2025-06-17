using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RailwayDepot.Models
{
    public class Track
    {
        public int Id { get; set; }
        public int Number { get; set; } // Track number (4, 5, 8, 9)
        public List<Wagon> Wagons { get; set; } = new List<Wagon>();
    }
}
