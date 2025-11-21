using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentSignUpForm.Models
{
    /// Автор: Момчил Георгиев Цанов, факултетен номер F113172.
    /// Класът моделира една регистрация на студент за избран набор от курсове.
    public sealed class EnrollmentRecord
    {
        /// Конструира регистрация чрез домейн обекти и момент на записване.
        public EnrollmentRecord(Student student, IEnumerable<Course> selectedCourses, DateTime registeredOnUtc)
        {
            Student = student ?? throw new ArgumentNullException(nameof(student));
            SelectedCourses = selectedCourses?.ToList() ?? throw new ArgumentNullException(nameof(selectedCourses));
            RegisteredOnUtc = registeredOnUtc;
        }

        /// Студентът, който се записва.
        public Student Student { get; }

        /// Колекция от курсовете, които са заявени.
        public IReadOnlyCollection<Course> SelectedCourses { get; }

        /// Момент на регистрация в UTC, използван за отчетност.
        public DateTime RegisteredOnUtc { get; }
    }
}

