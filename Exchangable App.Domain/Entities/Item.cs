
namespace Exchangable_App.Domain.Entities
{
   public class Item
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string ImageUrl { get; set; }
        public string Condition { get; set; } // New, Used, Like New

        public User User { get; set; }

    }
}
