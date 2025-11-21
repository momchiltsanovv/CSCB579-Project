using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentSignUpForm.Models
{
    /// <summary>
    /// Автор: Момчил Георгиев Цанов, факултетен номер F113172.
    /// Класът моделира една регистрация на студент за избран набор от курсове.
    /// </summary>
    public sealed class EnrollmentRecord
    {
        /// <summary>
        /// Конструира регистрация чрез домейн обекти и момент на записване.
        /// </summary>
        public EnrollmentRecord(Student student, IEnumerable<Course> selectedCourses, DateTime registeredOnUtc)
        {
            Student = student ?? throw new ArgumentNullException(nameof(student));
            SelectedCourses = selectedCourses?.ToList() ?? throw new ArgumentNullException(nameof(selectedCourses));
            RegisteredOnUtc = registeredOnUtc;
        }

        /// <summary>Студентът, който се записва.</summary>
        public Student Student { get; }

        /// <summary>Колекция от курсовете, които са заявени.</summary>
        public IReadOnlyCollection<Course> SelectedCourses { get; }

        /// <summary>Момент на регистрация в UTC, използван за отчетност.</summary>
        public DateTime RegisteredOnUtc { get; }
    }
}

