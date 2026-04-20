namespace ResponseWrapperLib.Models.Requests.Products
{
    public class UpdateProductRequest
    {
        public int Id { get; set; }
        public int BrandId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int ReOrderThreshHold { get; set; }
        public int Quantity { get; set; }
    }
}
