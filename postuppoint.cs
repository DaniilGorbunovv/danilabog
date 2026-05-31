namespace gorbunovgemo2
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("postuppoint")]
    public partial class postuppoint
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public postuppoint()
        {
            order = new HashSet<order>();
        }

        public int id { get; set; }

        [StringLength(50)]
        public string postcode { get; set; }

        [StringLength(50)]
        public string city { get; set; }

        [StringLength(50)]
        public string street { get; set; }

        [StringLength(6)]
        public string building { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<order> order { get; set; }
    }
}
