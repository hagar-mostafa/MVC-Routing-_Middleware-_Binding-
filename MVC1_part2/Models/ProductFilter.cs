using Microsoft.AspNetCore.Authentication;
using System.Reflection.Metadata;

namespace MVC1_part2.Models
{
    public class ProductFilter
    {
        public string? Term { get; set; }
        public decimal MinPrice { get; set; }
        public int? page { get; set; }
    }
}
