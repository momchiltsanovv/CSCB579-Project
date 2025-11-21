using System;
using System.Collections.Generic;

namespace StudentSignUpForm.Models
{
    /// Автор: Момчил Георгиев Цанов, факултетен номер F113172.
    /// Класът представлява домейн модел на студент, поддържащ основните лични данни
    /// и абстракция за заявените учебни дисциплини.
    public sealed class Student
    {
        /// Инициализира нов студент, като гарантира, че всички ключови полета са попълнени.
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

        /// Собствено име на студента.
        public string FirstName { get; }

        /// Бащино име на студента (може да бъде празно).
        public string MiddleName { get; }

        /// Фамилно име на студента.
        public string LastName { get; }

        /// Факултетен номер, чрез който студентът е еднозначно идентифициран.
        public string FacultyNumber { get; }

        /// Служебен имейл за обратна връзка.
        public string Email { get; }

        /// Телефон за спешна комуникация.
        public string PhoneNumber { get; }

        /// Колекция от курсове, които студентът е избрал.
        public List<Course> Courses { get; }

        /// Комбинира имената на студента в четим низ.
        public string GetFullName() =>
            string.IsNullOrWhiteSpace(MiddleName)
                ? $"{FirstName} {LastName}"
                : $"{FirstName} {MiddleName} {LastName}";
    }
}

