using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace bus_park.Models
{
    [DataContract]
    [Table("transportations")]
    public class Transportation
    {
        [DataMember]
        [Column("transportation_id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [DataMember]
        [Column("date")]
        [Required]
        public DateTime Date { get; set; }

        [DataMember]
        [Column("passenger_count")]
        public int? PassengerCount { get; set; }

        [DataMember]
        [Column("bus_id")]
        [ForeignKey("Bus")]
        public int BusId { get; set; }

        [DataMember]
        [Column("route_id")]
        [ForeignKey("Route")]
        public int RouteId { get; set; }

        [DataMember]
        public virtual Bus Bus { get; set; }

        [DataMember]
        public virtual Route Route { get; set; }
    }
}
