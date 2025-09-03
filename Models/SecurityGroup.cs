using Microsoft.AspNetCore.OpenApi;
using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace AugAI.Models
{
    public class SecurityGroup
    {
        [Key]
        public int sqId { get; set; }

        [Required]
        public string groupName { get; set; }
        [Required]
        public string description { get; set; }

        [JsonIgnore]
        //public ICollection<User> Users { get; set; }
        public ICollection<User>? Users { get; set; }

    }
}