using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using StudentSignUpForm.Models;

namespace StudentSignUpForm.Services
{
    /// <summary>
    /// Автор: Момчил Георгиев Цанов, фак. № F113172.
    /// Съдържа бизнес логиката за валидиране и записване на студенти.
    /// </summary>
    public sealed class EnrollmentManager
    {
        private readonly IStudentRepository _repository;
        private readonly CourseCatalog _courseCatalog;

        /// <summary>
        /// Инжектира зависимости за работа с каталога и хранилището.
        /// </summary>
        public EnrollmentManager(IStudentRepository repository, CourseCatalog courseCatalog)
        {
            _repository = repository;
            _courseCatalog = courseCatalog;
        }

        /// <summary>
        /// Регистрира студент чрез заявка от потребителския интерфейс.
        /// </summary>
        public OperationResult RegisterStudent(StudentRegistrationRequest request)
        {
            var validation = Validate(request);
            if (!validation.IsSuccessful)
            {
                return validation;
            }

            var student = new Student(
                request.FirstName.Trim(),
                request.MiddleName.Trim(),
                request.LastName.Trim(),
                $"F{DateTime.UtcNow:yyMMddHHmm}",
                request.Email.Trim(),
                request.Phone.Trim());

            var selectedCourses = request.CourseIds
                .Select(id => _courseCatalog.FindById(id))
                .Where(c => c is not null)
                .Cast<Course>()
                .ToList();

            foreach (var course in selectedCourses)
            {
                student.Courses.Add(course);
            }

            var record = new EnrollmentRecord(student, selectedCourses, DateTime.UtcNow);
            return _repository.Add(record);
        }

        /// <summary>
        /// Връща всички записи за показване в интерфейса.
        /// </summary>
        public IReadOnlyCollection<EnrollmentRecord> GetEnrollments() => _repository.GetAll();

        /// <summary>
        /// Извършва валидация на входните данни.
        /// </summary>
        private OperationResult Validate(StudentRegistrationRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FirstName))
            {
                return OperationResult.Failure("Въведете собствено име.");
            }

            if (string.IsNullOrWhiteSpace(request.LastName))
            {
                return OperationResult.Failure("Въведете фамилно име.");
            }

            if (!IsValidEmail(request.Email))
            {
                return OperationResult.Failure("Въведете валиден имейл.");
            }

            if (_repository.EmailExists(request.Email.Trim()))
            {
                return OperationResult.Failure("Този имейл вече е записан.");
            }

            if (request.CourseIds.Count == 0)
            {
                return OperationResult.Failure("Изберете поне един курс.");
            }

            return OperationResult.Success();
        }

        /// <summary>
        /// Проста проверка за валиден имейл чрез регулярни изрази.
        /// </summary>
        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
        }
    }
}

