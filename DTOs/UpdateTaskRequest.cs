using System.ComponentModel.DataAnnotations;

namespace TaskManagerAPI.DTOs
{
    public class UpdateTaskRequest
    {

        [Required(ErrorMessage = "O título é obrigatório")]
        [StringLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres")]
        public string Title { get; set; } = string.Empty;
    

    [StringLength(1000, ErrorMessage = "A descrição deve ter no máximo 1000 caracteres")]
        public string Description { get; set; } = string.Empty;
        
        public bool IsCompleted { get; set; }
    }
}
