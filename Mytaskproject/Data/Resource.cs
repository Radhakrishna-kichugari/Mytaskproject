using System.ComponentModel.DataAnnotations.Schema;

namespace Mytaskproject.Data
{
    public class Resource
    {
        public int ResourceId { get; set; }
        public string ResourceName { get; set; }
        public int ProjectId { get; set; }
        [ForeignKey("ProjectId")]
        public PROJECT Project { get; set; }


    }
}
