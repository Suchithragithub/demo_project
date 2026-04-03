using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdminApi.Domain.Entities
{
    [Table("news")]
    public class News
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("newstitle")]
        public string? Newstitle { get; set; }

        [Column("newsDescription")]
        public string? NewsDescription { get; set; }

        [Column("postingDate")]
        public DateTime? PostingDate { get; set; }
    }
}