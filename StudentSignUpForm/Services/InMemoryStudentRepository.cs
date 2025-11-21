using System.Collections.Generic;
using System.Linq;
using StudentSignUpForm.Models;

namespace StudentSignUpForm.Services
{
    /// <summary>
    /// Автор: Момчил Георгиев Цанов, фак. № F113172.
    /// Елементарна in-memory имплементация на хранилище за демонстрационни цели.
    /// </summary>
    public sealed class InMemoryStudentRepository : IStudentRepository
    {
        private readonly List<EnrollmentRecord> _records = new();

        /// <summary>
        /// Съхранява нов запис и връща резултат, който сигнализира за успех.
        /// </summary>
        public OperationResult Add(EnrollmentRecord record)
        {
            _records.Add(record);
            return OperationResult.Success("Студентът е записан успешно.");
        }

        /// <summary>
        /// Проверява дали в системата вече има регистрация с този имейл.
        /// </summary>
        public bool EmailExists(string email) =>
            _records.Any(r => r.Student.Email == email);

        /// <summary>
        /// Връща всички налични регистрации като неизменяема колекция.
        /// </summary>
        public IReadOnlyCollection<EnrollmentRecord> GetAll() => _records.AsReadOnly();
    }
}

