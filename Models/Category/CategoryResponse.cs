namespace E_commerce.Models.Category
{
	public class CategoryResponse
	{
		public int Id { get; set; }
		public string? Name { get; set; }
		public string? CreatedDate { get; set; }
		public string? UpdatedDate { get; set; }
		public string? Discription { get; set; }
		public int IsActive { get; set; }
        public string? Image { get; set; }
    }
}
