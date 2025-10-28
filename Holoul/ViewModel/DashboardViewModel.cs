using Holoul.Areas.Identity.Data;
using Holoul.Models;

namespace Holoul.ViewModel
{
    public class DashboardViewModel
    {
        public List<FeedBack> Feedbacks { get; set; }
        public List<HoloulUser> LatestUsers { get; set; }

        public int TotalUsers { get; set; }
        public int TotalFeedbacks { get; set; }
    }

}
