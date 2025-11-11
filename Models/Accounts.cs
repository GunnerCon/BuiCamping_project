using System.Collections.Generic;

namespace ProductAPI.Models
{
    public class Account
    {
        public int Id { get; set; }
         
        // thông tin cá nhân đăng nhập
        public string Username { get; set; } = string.Empty!;
        public string Password { get; set; } = string.Empty!;
        public string Role { get; set; } = "User"; // "User", "Admin"

        // thông tin cá nhân có thể lựa chọn
        // ...

        // entity lien quan
        public List<Order> Orders { get; set; }
        public List<Review> Reviews { get; set; }
        public Cart? Cart { get; set; }
    }
}