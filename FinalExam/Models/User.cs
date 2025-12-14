using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FinalExam.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public ICollection<MataKuliah> MataKuliah { get; set; }
        public StatistikTugas StatistikTugas { get; set; }
    }
}
