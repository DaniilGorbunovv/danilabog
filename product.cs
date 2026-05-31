namespace gorbunovgemo2
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("product")]
    public partial class product
    {
        public int id { get; set; }

        [StringLength(50)]
        public string name_tovar { get; set; }

        public int unit { get; set; }

        [Column(TypeName = "money")]
        public decimal? price { get; set; }

        public int? provider_id { get; set; }

        public int? manufacturer_id { get; set; }

        public int? category_id { get; set; }

        public decimal? count { get; set; }

        public string description { get; set; }

        public string photo { get; set; }

        [StringLength(50)]
        public string article { get; set; }

        public decimal? sale { get; set; }
    }
}
