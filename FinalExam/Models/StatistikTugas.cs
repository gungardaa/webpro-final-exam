using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalExam.Models
{
    public class StatistikTugas
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        public int TotalTugas { get; set; }
        public int TugasSelesai { get; set; }
        public int TugasBelum { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
