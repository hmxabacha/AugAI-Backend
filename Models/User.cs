using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AugAI.Models;

namespace AugAI.Models
{
    public class User
    {
        public int Id { get; set; }
        public string userName { get; set; } = string.Empty;

        [Required]
        public string email { get; set; } = string.Empty;

        [Required]
        public string password { get; set; } = string.Empty;

        [ForeignKey("SecurityGroup")]
        public int sqId { get; set; }

        public SecurityGroup? SecurityGroup { get; set; }

        // 👇 Add this line only (won’t break anything)
        public ICollection<FileEntity>? Files { get; set; }
    }
}
