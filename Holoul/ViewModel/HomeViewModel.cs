using System.Collections.Generic;
using Holoul.Models;

namespace Holoul.Models
{
    public class HomeViewModel
    {
        public List<Category> Categories { get; set; }
        public int UsersCount { get; set; }
        public int CategoriesCount { get; set; }
    }
}
