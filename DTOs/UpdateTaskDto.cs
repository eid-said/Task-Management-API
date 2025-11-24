using System.ComponentModel.DataAnnotations;

namespace TaskManagementApi.DTOs
{
    public class UpdateTaskDto
    {
        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public bool IsCompleted { get; set; }
    }
}
