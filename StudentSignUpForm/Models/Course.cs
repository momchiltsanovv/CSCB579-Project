using System;

namespace StudentSignUpForm.Models
{
    /// Автор: Момчил Георгиев Цанов, факултетен номер F113172.
    /// Представя учебна дисциплина, която може да се избира от студентите.
    public sealed class Course
    {
        /// Създава нов курс чрез идентификатор, име и кредити.
        public Course(string id, string title, int credits)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Title = title ?? throw new ArgumentNullException(nameof(title));
            Credits = credits;
        }

        /// Уникален идентификатор на курса.
        public string Id { get; }

        /// Заглавие/наименование на курса.
        public string Title { get; }

        /// Брой кредити, които курсът носи.
        public int Credits { get; }

        /// Представя курса в удобен за списъци формат.
        public override string ToString() => $"{Title} ({Credits} кр.)";
    }
}

