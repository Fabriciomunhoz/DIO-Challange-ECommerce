using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceChallange.Entities
{
    [Table("User")]
    public class User
    {
        [Column("ID")]
        [Key]
        public int ID { get; set; }
        [Column("LOGIN")]
        public string LOGIN { get; set; }
        [Column("NAME")]
        public string NAME { get; set; }
        [Column("PASSWORD")]
        public string PASSWORD { get; set; }
        [Column("EMAIL")]
        public string EMAIL { get; set; }

    }
}
