namespace _246k_37.Models
{
    public class ApiResponse<T>
    {
        // Признак успешного выполнения операции
        public bool Success { get; set; }

        // Сообщение для клиента
        public string Message { get; set; } = "";

        // Полезные данные; для ссылочных типов могут отсутствовать
        public T? Data { get; set; }

        // Формирует успешный ответ с данными
        public static ApiResponse<T> Ok(T data, string message)
        {
            return new ApiResponse<T>
            { Success = true, Message = message, Data = data };
        }

        // Формирует ответ об ошибке (для ссылочных T Data = null)
        public static ApiResponse<T> Fail(string message)
        {
            return new ApiResponse<T>
            { Success = false, Message = message, Data = default };
        }

    }
}
