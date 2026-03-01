using System;
using System.Windows.Forms;
using SportClubStart.Data;
using SportClubStart.Models;

namespace SportClubStart
{
    // Логика формы добавления тренера (интерфейс описан в AddCoachForm.Designer.cs)
    public partial class AddCoachForm : Form
    {
        // Ссылка на БД. В режиме дизайна может быть null.
        private readonly SportClubDatabase _db;

        // Пустой конструктор нужен Visual Studio Designer,
        // чтобы форма открывалась на поверхности дизайна и элементы были видны.
        public AddCoachForm()
        {
            InitializeComponent();
        }

        // Рабочий конструктор, который вызывается из MainForm.
        public AddCoachForm(SportClubDatabase db) : this()
        {
            _db = db;
        }

        // Кнопка "Сохранить" - проверяет ввод и добавляет тренера в БД.
        private void BtnSave_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string sportType = txtSportType.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName))
                return;
            if (string.IsNullOrWhiteSpace(sportType))
                return;

            // В дизайнере БД нет - просто выходим, чтобы не было ошибки.
            if (_db == null)
                return;

            try
            {
                _db.AddCoach(new Coach
                {
                    FullName = fullName,
                    SportType = sportType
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
