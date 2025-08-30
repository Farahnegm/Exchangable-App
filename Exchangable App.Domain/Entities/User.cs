

using Microsoft.AspNetCore.Identity;



namespace Exchangable_App.Domain.Entities
    {
        public class User : IdentityUser
        {
            public string Location { get; set; }   

            // Navigation Property
            public virtual ICollection<Item> Items { get; set; }
        }
    }




