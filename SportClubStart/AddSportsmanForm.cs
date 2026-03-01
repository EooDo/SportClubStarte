using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using SportClubStart.Data;
using SportClubStart.Models;

namespace SportClubStart
{
    // Логика формы добавления спортсмена (интерфейс описан в AddSportsmanForm.Designer.cs)
    public partial class AddSportsmanForm : Form
    {
        // Ссылка на БД. В режиме дизайна может быть null.
        private readonly SportClubDatabase _db;

        // Пустой конструктор нужен для отображения в Visual Studio Designer.
        public AddSportsmanForm()
        {
            InitializeComponent();
        }

        // Рабочий конструктор (используется приложением).
        public AddSportsmanForm(SportClubDatabase db) : this()
        {
            _db = db;
        }

        // Кнопка "Сохранить" - проверка полей и добавление спортсмена в БД.
        private void BtnSave_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string parentPhone = txtParentPhone.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName))
                return;
            if (string.IsNullOrWhiteSpace(parentPhone))
                return;
            if (!Regex.IsMatch(parentPhone, @"^\+7 \(\d{3}\) \d{7}$"))
                return;

            if (_db == null)
                return;

            try
            {
                _db.AddSportsman(new Sportsman
                {
                    FullName = fullName,
                    Birthday = dtpBirthday.Value.Date,
                    ParentPhone = parentPhone
                });
            }
            catch
            {
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
