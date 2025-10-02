using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace bus_park.Models
{
    [DataContract]
    [Table("routes")]
    public class Route
    {
        [DataMember]
        [Column("route_id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [DataMember]
        [Column("route_number")]
        [Required]
        [StringLength(50)]
        public string RouteNumber { get; set; }

        [DataMember]
        [Column("length")]
        [Required]
        public decimal Length { get; set; }

        [DataMember]
        [Column("name")]
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        
        [DataMember]
        public virtual ICollection<Transportation> Transportations { get; set; }
    }
}
