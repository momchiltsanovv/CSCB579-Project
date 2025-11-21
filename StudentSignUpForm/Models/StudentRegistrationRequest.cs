using System.Collections.Generic;

namespace StudentSignUpForm.Models
{
    /// <summary>
    /// Автор: Момчил Георгиев Цанов, факултетен номер F113172.
    /// DTO обект, който събира всички стойности от потребителския интерфейс за валидиране.
    /// </summary>
    public sealed class StudentRegistrationRequest
    {
        /// <summary>Собствено име.</summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>Бащино име.</summary>
        public string MiddleName { get; set; } = string.Empty;

        /// <summary>Фамилно име.</summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>Имейл за обратна връзка.</summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>Телефонен номер.</summary>
        public string Phone { get; set; } = string.Empty;

        /// <summary>Списък с идентификатори на избраните курсове.</summary>
        public List<string> CourseIds { get; set; } = new();
    }
}

