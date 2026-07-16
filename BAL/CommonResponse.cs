namespace E_commerce.BAL
{
	public class CommonResponse<T>
	{
		public int Code { get; set; }
		public bool Status { get; set; }

		public string? Message { get; set; }

		public List<T> Data { get; set; }
	}
}
