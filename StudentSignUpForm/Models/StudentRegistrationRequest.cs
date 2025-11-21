using System.Collections.Generic;

namespace StudentSignUpForm.Models
{
    /// Автор: Момчил Георгиев Цанов, факултетен номер F113172.
    /// DTO обект, който събира всички стойности от потребителския интерфейс за валидиране.
    public sealed class StudentRegistrationRequest
    {
        /// Собствено име.
        public string FirstName { get; set; } = string.Empty;

        /// Бащино име.
        public string MiddleName { get; set; } = string.Empty;

        /// Фамилно име.
        public string LastName { get; set; } = string.Empty;

        /// Имейл за обратна връзка.
        public string Email { get; set; } = string.Empty;

        /// Телефонен номер.
        public string Phone { get; set; } = string.Empty;

        /// Списък с идентификатори на избраните курсове.
        public List<string> CourseIds { get; set; } = new();
    }
}

