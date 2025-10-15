namespace Meet.Models
{
    public class Friendship
    {
        public int FriendshipID { get; set; }
        public int User1ID { get; set; }
        public int User2ID { get; set; }
        public string Status { get; set; } = "Pending"; // 'Pending', 'Accepted', 'Blocked'
        public int ActionUserID { get; set; } // ID của người thực hiện hành động gần nhất
        public DateTime? DateEstablished { get; set; }

        // Navigation Properties
        public User User1 { get; set; } = null!;
        public User User2 { get; set; } = null!;

        public User ActionUser { get; set; } = null!;
    }
}
