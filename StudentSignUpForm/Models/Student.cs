using System;
using System.Collections.Generic;

namespace StudentSignUpForm.Models
{
    /// <summary>
    /// Автор: Момчил Георгиев Цанов, факултетен номер F113172.
    /// Класът представлява домейн модел на студент, поддържащ основните лични данни
    /// и абстракция за заявените учебни дисциплини.
    /// </summary>
    public sealed class Student
    {
        /// <summary>
        /// Инициализира нов студент, като гарантира, че всички ключови полета са попълнени.
        /// </summary>
        public Student(string firstName, string middleName, string lastName, string facultyNumber,
            string email, string phoneNumber)
        {
            FirstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
            MiddleName = middleName ?? string.Empty;
            LastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
            FacultyNumber = facultyNumber ?? throw new ArgumentNullException(nameof(facultyNumber));
            Email = email ?? throw new ArgumentNullException(nameof(email));
            PhoneNumber = phoneNumber ?? string.Empty;
            Courses = new List<Course>();
        }

        /// <summary>Собствено име на студента.</summary>
        public string FirstName { get; }

        /// <summary>Бащино име на студента (може да бъде празно).</summary>
        public string MiddleName { get; }

        /// <summary>Фамилно име на студента.</summary>
        public string LastName { get; }

        /// <summary>Факултетен номер, чрез който студентът е еднозначно идентифициран.</summary>
        public string FacultyNumber { get; }

        /// <summary>Служебен имейл за обратна връзка.</summary>
        public string Email { get; }

        /// <summary>Телефон за спешна комуникация.</summary>
        public string PhoneNumber { get; }

        /// <summary>Колекция от курсове, които студентът е избрал.</summary>
        public List<Course> Courses { get; }

        /// <summary>
        /// Комбинира имената на студента в четим низ.
        /// </summary>
        public string GetFullName() =>
            string.IsNullOrWhiteSpace(MiddleName)
                ? $"{FirstName} {LastName}"
                : $"{FirstName} {MiddleName} {LastName}";
    }
}

