namespace OnlineShopApplication.Model
{
    internal class User
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserPassword { get; set; } = string.Empty;
        public int OrderId { get; set; }
    }
}
