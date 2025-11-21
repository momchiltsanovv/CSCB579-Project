namespace StudentSignUpForm.Models
{
    /// <summary>
    /// Автор: Момчил Георгиев Цанов, факултетен номер F113172.
    /// Представя резултат от бизнес операция с флаг за успех и съобщение при грешка.
    /// </summary>
    public sealed class OperationResult
    {
        private OperationResult(bool success, string message)
        {
            IsSuccessful = success;
            Message = message;
        }

        /// <summary>Указва дали операцията е завършила успешно.</summary>
        public bool IsSuccessful { get; }

        /// <summary>Обяснителен текст за успех или грешка.</summary>
        public string Message { get; }

        /// <summary>Създава успешен резултат.</summary>
        public static OperationResult Success(string message = "Успешно записване.") =>
            new(true, message);

        /// <summary>Създава резултат с грешка.</summary>
        public static OperationResult Failure(string message) =>
            new(false, message);
    }
}

