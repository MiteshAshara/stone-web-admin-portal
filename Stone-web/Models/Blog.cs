using System;
using System.ComponentModel.DataAnnotations;

namespace Stone_web.Models
{
    public class Blog
    {
        [Key]
        public int Id { get; set; } 
        
        [Required]
        [Display(Name = "Blog Title")]
        public string Title { get; set; } = "";
        
        [Required]
        [Display(Name = "Blog Content")]
        public string Content { get; set; } = "";
        

        [Display(Name = "Blog Image")]
        public string? ImagePath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public DateTime? UpdatedAt { get; set; } = DateTime.Now;
    }
}
