using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ndb_231230716_de02.Models
{
    [Table("NdbCatalog")]
    public class ndbCatalog
    {
        [Key]
        public int NdbId { get; set; }

        [StringLength(100)]
        public string? NdbCateName { get; set; }

        public int? NdbCatePrice { get; set; }

        public int? NdbCateQty { get; set; }

        [StringLength(150)]
        public string? NdbPicture { get; set; }

        public bool? NdbCateActive { get; set; }

    }
}
