using System.Collections.Generic;
using StudentSignUpForm.Models;

namespace StudentSignUpForm.Services
{
    /// <summary>
    /// Автор: Момчил Георгиев Цанов, фак. № F113172.
    /// Контракт, описващ поведението на слой за съхранение на регистрации.
    /// </summary>
    public interface IStudentRepository
    {
        /// <summary>Добавя нов запис за записване.</summary>
        OperationResult Add(EnrollmentRecord record);

        /// <summary>Проверява дали даден имейл вече съществува в системата.</summary>
        bool EmailExists(string email);

        /// <summary>Чете всички записи.</summary>
        IReadOnlyCollection<EnrollmentRecord> GetAll();
    }
}

