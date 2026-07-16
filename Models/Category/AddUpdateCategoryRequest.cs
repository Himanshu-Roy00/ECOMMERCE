namespace E_commerce.Models.Category
{
	public class AddUpdateCategoryRequest
	{
		public int Id { get; set; }
		public string? Name { get; set; }
		public string? Discription { get; set; }
        public string? Image { get; set; }
    }
}
