namespace SenacLojas.Models
{
    public class Department
        // adicionando as propriedades da classe
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        //

        public List<Seller> Sellers { get; set; } = new List<Seller>();

        public decimal TotalSales(DateTime initial, DateTime final)
        {
            return Sellers.Sum(s => s.TotalSales(initial, final));
        }

    }
}
