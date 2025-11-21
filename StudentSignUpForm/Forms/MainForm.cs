using System;
using System.Linq;
using System.Windows.Forms;
using StudentSignUpForm.Models;
using StudentSignUpForm.Services;

namespace StudentSignUpForm.Forms
{
    /// <summary>
    /// Автор: Момчил Георгиев Цанов, фак. № F113172.
    /// Основна форма, която съчетава потребителския интерфейс и бизнес логиката.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly EnrollmentManager _enrollmentManager;
        private readonly CourseCatalog _courseCatalog;

        /// <summary>
        /// Инициализира формата и зарежда зависимостите.
        /// </summary>
        public MainForm(EnrollmentManager enrollmentManager, CourseCatalog courseCatalog)
        {
            _enrollmentManager = enrollmentManager;
            _courseCatalog = courseCatalog;
            InitializeComponent();
            PopulateCourses();
            RefreshHistory();
        }

        /// <summary>
        /// Зарежда курсовете в CheckedListBox компонента.
        /// </summary>
        private void PopulateCourses()
        {
            clbCourses.Items.Clear();
            foreach (var course in _courseCatalog.GetAll())
            {
                clbCourses.Items.Add(course, false);
            }
        }

        /// <summary>
        /// Събира данните от формата и извиква регистрацията.
        /// </summary>
        private void btnRegister_Click(object sender, EventArgs e)
        {
            var request = new StudentRegistrationRequest
            {
                FirstName = txtFirstName.Text,
                MiddleName = txtMiddleName.Text,
                LastName = txtLastName.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text,
                CourseIds = clbCourses.CheckedItems
                    .Cast<Course>()
                    .Select(c => c.Id)
                    .ToList()
            };

            var result = _enrollmentManager.RegisterStudent(request);

            if (!result.IsSuccessful)
            {
                MessageBox.Show(result.Message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(result.Message, "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearInputs();
            RefreshHistory();
        }

        /// <summary>
        /// Изчиства полетата и маркираните курсове.
        /// </summary>
        private void ClearInputs()
        {
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();

            for (var i = 0; i < clbCourses.Items.Count; i++)
            {
                clbCourses.SetItemChecked(i, false);
            }
        }

        /// <summary>
        /// Бутона за изчистване извиква общия метод за reset.
        /// </summary>
        private void btnClear_Click(object sender, EventArgs e) => ClearInputs();

        /// <summary>
        /// Актуализира списъка с последните регистрации.
        /// </summary>
        private void RefreshHistory()
        {
            lvEnrollments.Items.Clear();

            foreach (var record in _enrollmentManager.GetEnrollments().OrderByDescending(r => r.RegisteredOnUtc))
            {
                var listItem = new ListViewItem(record.RegisteredOnUtc.ToLocalTime().ToString("dd.MM HH:mm"));
                listItem.SubItems.Add(record.Student.GetFullName());
                listItem.SubItems.Add(record.Student.Email);
                listItem.SubItems.Add(string.Join(", ", record.SelectedCourses.Select(c => c.Title)));
                lvEnrollments.Items.Add(listItem);
            }
        }
    }
}

