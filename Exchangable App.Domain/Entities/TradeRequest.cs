using Exchangable_App.Domain.Enum;

namespace Exchangable_App.Domain.Entities
{
    public class TradeRequest
    {
        public int Id { get; set; }

        
        public string FromUserId { get; set; }
        public string ToUserId { get; set; }
        public int OfferedItemId { get; set; }
        public int RequestedItemId { get; set; }

        public TradeRequestStatus Status { get; set; }

        
        public User FromUser { get; set; }
        public User ToUser { get; set; }
        public Item OfferedItem { get; set; }
        public Item RequestedItem { get; set; }

        
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
