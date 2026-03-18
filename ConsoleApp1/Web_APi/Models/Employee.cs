using System.ComponentModel.DataAnnotations.Schema;

namespace Web_APi.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [ForeignKey("dept")]
        public int DepId { get; set; }

        public Department dept { get; set; }
    }
}
