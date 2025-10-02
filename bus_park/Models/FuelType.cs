using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace bus_park.Models
{
    [DataContract]
    [Table("fuel_types")]
    public class FuelType
    {
        [DataMember]
        [Column("fuel_id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [DataMember]
        [Column("name")]
        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [DataMember]
        [Column("price")]
        [Required]
        public decimal Price { get; set; }

        [DataMember]
        public virtual ICollection<Bus> Buses { get; set; }
    }
}
