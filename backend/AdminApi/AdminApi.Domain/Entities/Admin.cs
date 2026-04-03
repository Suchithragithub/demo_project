using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdminApi.Domain.Entities
{
    [Table("admin")]
    public class Admin
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("username")]
        public string? Username { get; set; }

        [Column("password")]
        public string? Password { get; set; }

        [Column("creationDate")]
        public DateTime? CreationDate { get; set; }

        [Column("updationDate")]
        public DateTime? UpdationDate { get; set; }
    }
}