namespace Exam_System.Services
{
    public class ServiceResult<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T? Data { get; set; }

        public static ServiceResult<T> Ok(T? Data, string Massage = " ")
        {
            return new ServiceResult<T> { Success = true, Data = Data, Message = Massage };
        }

        public static ServiceResult<T> Fail(string Massage = " ")
        {
            return new ServiceResult<T> { Success = false, Message = Massage };
        }
    }
}
