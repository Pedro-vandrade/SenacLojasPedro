namespace SenacLojas.Models
{
    public class Seller
    {
        public  int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public DateTime BirthDate { get; set; }

        public double Salary { get; set; }

        public Department Department { get; set; }

        public List<SalesRecords> Sales { get; set; } = new List<SalesRecords>();
    }
}
