using System.ComponentModel.DataAnnotations;

namespace Mytaskproject.Data
{
    public class PROJECT
    {
        [Key]
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public int ProjectYear { get; set; }
        public string ProjectDescription { get; set; }
    }
}
