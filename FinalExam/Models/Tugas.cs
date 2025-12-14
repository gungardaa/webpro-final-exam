using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalExam.Models
{
    public class Tugas
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MataKuliahId { get; set; }

        [ForeignKey("MataKuliahId")]
        public MataKuliah MataKuliah { get; set; }

        [Required]
        [MaxLength(150)]
        public string JudulTugas { get; set; }

        public string Deskripsi { get; set; }

        [Required]
        public DateTime Deadline { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; }

        public string? FilePath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
