namespace gorbunovgemo2
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class product_in_order
    {
        public int id { get; set; }

        public int order_id { get; set; }

        public int? product_id { get; set; }

        public int count { get; set; }
    }
}
