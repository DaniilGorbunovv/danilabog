namespace gorbunovgemo2
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("order")]
    public partial class order
    {
        public int id { get; set; }

        [Column(TypeName = "date")]
        public DateTime? creation_date { get; set; }

        [Column(TypeName = "date")]
        public DateTime? delivery_date { get; set; }

        public int? pickuppoint_id { get; set; }

        public int user_id { get; set; }

        [StringLength(4)]
        public string code { get; set; }

        public int status_id { get; set; }

        public virtual postuppoint postuppoint { get; set; }

        public virtual status status { get; set; }

        public virtual users users { get; set; }
    }
}
