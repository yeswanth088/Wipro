using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [ForeignKey("categ")]
        public int CategId {  get; set; }
        public Category? categ { get; set; }
    }
}
