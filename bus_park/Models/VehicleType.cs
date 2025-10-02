using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace bus_park.Models
{
    [DataContract]
    [Table("vehicle_types")]
    public class VehicleType
    {
        [DataMember]
        [Column("type_id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [DataMember]
        [Column("name")]
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [DataMember]
        public virtual ICollection<Bus> Buses { get; set; }
    }
}
