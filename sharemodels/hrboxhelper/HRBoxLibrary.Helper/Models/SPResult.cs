namespace HRBoxLibrary.Helper.Models
{
    public class RestResult<T>
    {
        public bool isSuccessful { get; set; } = false;
        public string errorMessage { get; set; } = null;
        public T data { get; set; } = default;
    }
    
    public class ServiceResult<T>
    {
        public bool isSuccessful { get; set; } = false;
        public string errorMessage { get; set; } = null;
        public T data { get; set; } = default;
    }


    public class SPResult<T>
    {
        public bool isSuccessful { get; set; } = false;
        public string errorMessage { get; set; } = null;
        public T data { get; set; } = default;
    }
    public class SPResult<T, G>
    {
        public bool isSuccessful { get; set; } = false;
        public string errorMessage { get; set; } = null;
        public List<T> dataT { get; set; } = default;
        public G dataG { get; set; } = default;
    }

    public class SPResult
    {
        public bool isSuccessful { get; set; } = false;
        public string errorMessage { get; set; } = null;
    }
}
