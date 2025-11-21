using System;

namespace StudentSignUpForm.Models
{
    /// <summary>
    /// Автор: Момчил Георгиев Цанов, факултетен номер F113172.
    /// Представя учебна дисциплина, която може да се избира от студентите.
    /// </summary>
    public sealed class Course
    {
        /// <summary>
        /// Създава нов курс чрез идентификатор, име и кредити.
        /// </summary>
        public Course(string id, string title, int credits)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Title = title ?? throw new ArgumentNullException(nameof(title));
            Credits = credits;
        }

        /// <summary>Уникален идентификатор на курса.</summary>
        public string Id { get; }

        /// <summary>Заглавие/наименование на курса.</summary>
        public string Title { get; }

        /// <summary>Брой кредити, които курсът носи.</summary>
        public int Credits { get; }

        /// <summary>
        /// Представя курса в удобен за списъци формат.
        /// </summary>
        public override string ToString() => $"{Title} ({Credits} кр.)";
    }
}

