namespace gorbunovgemo2
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("manufacturer")]
    public partial class manufacturer
    {
        public int id { get; set; }

        [Column("manufacturer")]
        [StringLength(50)]
        public string manufacturer1 { get; set; }
    }
}
