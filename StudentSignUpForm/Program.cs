using System;
using System.Windows.Forms;
using StudentSignUpForm.Forms;
using StudentSignUpForm.Services;

namespace StudentSignUpForm
{
    /// <summary>
    /// Автор: Момчил Георгиев Цанов, фак. № F113172.
    /// Точка на вход за WinForms приложението.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Конфигурира зависимостите и стартира основната форма.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var courseCatalog = new CourseCatalog();
            var repository = new InMemoryStudentRepository();
            var manager = new EnrollmentManager(repository, courseCatalog);

            Application.Run(new MainForm(manager, courseCatalog));
        }
    }
}