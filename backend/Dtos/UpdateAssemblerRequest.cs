using System.ComponentModel.DataAnnotations;

namespace backend.Dtos
{
    public class UpdateAssemblerRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "assemblerId должен быть > 0")]
        public int AssemblerId { get; set; }
    }
}