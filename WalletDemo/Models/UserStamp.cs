using System.ComponentModel.DataAnnotations;

namespace WalletDemo.Models
{
    public class UserStamp
    {
        [Key]
        public string UserId { get; set; }
        public int StampCount { get; set; }
    }
}