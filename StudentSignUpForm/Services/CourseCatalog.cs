using System.Collections.Generic;
using StudentSignUpForm.Models;

namespace StudentSignUpForm.Services
{
    /// <summary>
    /// Автор: Момчил Георгиев Цанов, фак. № F113172.
    /// Удобен клас за достъп до наличните курсове, използван от формата.
    /// </summary>
    public sealed class CourseCatalog
    {
        private readonly List<Course> _courses;

        /// <summary>
        /// Конструира каталога с фиктивни курсове без нужда от база данни.
        /// </summary>
        public CourseCatalog()
        {
            _courses = new List<Course>
            {
                new("PIT-101", "Програмиране и технологии", 6),
                new("MAT-204", "Математически анализ", 5),
                new("INF-303", "Информационни системи", 4),
                new("DSN-120", "UX/UI дизайн", 3),
                new("NET-450", ".NET уеб разработка", 5)
            };
        }

        /// <summary>
        /// Връща всички курсове.
        /// </summary>
        public IReadOnlyCollection<Course> GetAll() => _courses.AsReadOnly();

        /// <summary>
        /// Намира курс по идентификатор.
        /// </summary>
        public Course? FindById(string id) => _courses.Find(c => c.Id == id);
    }
}

