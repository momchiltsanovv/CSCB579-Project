namespace StudentSignUpForm.Models
{
    /// Автор: Момчил Георгиев Цанов, факултетен номер F113172.
    /// Представя резултат от бизнес операция с флаг за успех и съобщение при грешка.
    public sealed class OperationResult
    {
        private OperationResult(bool success, string message)
        {
            IsSuccessful = success;
            Message = message;
        }

        /// Указва дали операцията е завършила успешно.
        public bool IsSuccessful { get; }

        /// Обяснителен текст за успех или грешка.
        public string Message { get; }

        /// Създава успешен резултат.
        public static OperationResult Success(string message = "Успешно записване.") =>
            new(true, message);

        /// Създава резултат с грешка.
        public static OperationResult Failure(string message) =>
            new(false, message);
    }
}

