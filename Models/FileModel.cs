using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AugAI.Models
{
    public class FileEntity
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }  // FK to User

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string FileUrl { get; set; }

        [MaxLength(100)]
        public string? FileType { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.Now;

        // Navigation
        public User? User { get; set; }
    }
}
