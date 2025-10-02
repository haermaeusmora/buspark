using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace bus_park.Models
{
    [DataContract]
    [Table("buses")]
    public class Bus
    {
        [DataMember]
        [Column("bus_id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [DataMember]
        [Column("license_plate")]
        [Required]
        [StringLength(20)]
        public string LicensePlate { get; set; }

        [DataMember]
        [Column("model")]
        [Required]
        [StringLength(50)]
        public string Model { get; set; }

        [DataMember]
        [Column("brand_id")]
        [ForeignKey("Brand")]
        public int BrandId { get; set; }

        [DataMember]
        [Column("vehicle_type_id")]
        [ForeignKey("VehicleType")]
        public int VehicleTypeId { get; set; }

        [DataMember]
        [Column("fuel_type_id")]
        [ForeignKey("FuelType")]
        public int FuelTypeId { get; set; }

        [DataMember]
        [Column("status")]
        [Required]
        public BusStatus Status { get; set; } = BusStatus.InPark;

        [DataMember]
        [Column("is_deleted")]
        public bool IsDeleted { get; set; } = false;

        [DataMember]
        public virtual Brand Brand { get; set; }

        [DataMember]
        public virtual VehicleType VehicleType { get; set; }

        [DataMember]
        public virtual FuelType FuelType { get; set; }

        [DataMember]
        public virtual ICollection<Driver> Drivers { get; set; } = new List<Driver>();

        [DataMember]
        public virtual ICollection<Transportation> Transportations { get; set; } = new List<Transportation>();
    }

    public enum BusStatus
    {
        InPark,
        OnRoute,
        InRepair,
        Decommissioned
    }
}
