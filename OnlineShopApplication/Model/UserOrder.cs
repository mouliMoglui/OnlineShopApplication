namespace OnlineShopApplication.Model
{
    internal class UserOrder
    {
        public int Id { get; set; }
        public string Product { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
