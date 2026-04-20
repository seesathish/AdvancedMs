namespace ResponseWrapperLib.Models.Requests.Products
{
    public class CreateImageRequest
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Data { get; set; }
    }
}
