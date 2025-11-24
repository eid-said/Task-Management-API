using System.ComponentModel.DataAnnotations;

namespace TaskManagementApi.DTOs
{
    public class CreateTaskDto
    {
        [Required]
        public string Title { get; set; }

        public string Description { get; set; }
    }
}
