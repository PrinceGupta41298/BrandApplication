namespace Product.API.Domains
{
    public class ApiResponseModel
    {
           public bool IsSuccess { get; set; }

            public List<string> Errors { get; set; }

            public object Result { get; set; }

            public string ErrorCode { get; set; }
        
    }
}
