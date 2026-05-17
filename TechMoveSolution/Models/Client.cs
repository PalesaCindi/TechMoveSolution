using System.Diagnostics.Contracts;

namespace TechMoveSolution.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ContactDetails { get; set; }
        public string Region { get; set; }
        public ICollection<Contract> Contracts { get; set; }
    }
}
