namespace CompanyApp.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Capacity { get; set; }         
        public List<Employee> Employees { get; set; } = new List<Employee>();
    }
}