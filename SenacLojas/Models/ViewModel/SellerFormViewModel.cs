using System.ComponentModel.DataAnnotations;

namespace SenacLojas.Models.ViewModel
{
    public class SellerFormViewModel
    {
        public Seller Seller { get; set; }
        [Display(Name="Department Name")]


        public String Description { get; set; }


        public String Name { get; set; }

        public List<Seller> Sellers { get; set; } =
            new List<Seller>();

        public List<Department> Departments { get; set; }
    }
}
