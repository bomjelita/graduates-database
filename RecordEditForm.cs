using System;
using System.Drawing;
using System.Windows.Forms;

namespace GraduatesDatabase
{
    public class RecordEditForm : Form
    {
        private TextBox txtName, txtYear, txtDest, txtInst, txtCom;
        public GraduateRecord Record { get; private set; }

        public RecordEditForm() : this(null) { }

        public RecordEditForm(GraduateRecord existing)
        {
            this.Text = existing == null ? "Добавить выпускника" : "Редактировать запись";
            this.Size = new Size(450, 350);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            int y = 20;
            txtName = AddField("ФИО выпускника:", ref y, 150, 220, existing?.FullName);
            txtYear = AddField("Год выпуска (например, 2026):", ref y, 150, 220, existing?.GraduationYear);
            txtDest = AddField("Направление (Колледж/Школа/Работа):", ref y, 150, 220, existing?.Destination);
            txtInst = AddField("Название учреждения:", ref y, 150, 220, existing?.Institution);
            txtCom = AddField("Примечание:", ref y, 150, 220, existing?.Comment);

            var btnOk = new Button { Text = "ОК", DialogResult = DialogResult.None, Location = new Point(120, y + 10), Size = new Size(80, 30) };
            var btnCancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Location = new Point(220, y + 10), Size = new Size(80, 30) };
            btnOk.Click += BtnOk_Click;

            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);
            this.CancelButton = btnCancel;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("ФИО обязательно для заполнения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            int yearParsed;
            if (!int.TryParse(txtYear.Text.Trim(), out yearParsed) || yearParsed < 2000 || yearParsed > 2035)
            {
                MessageBox.Show("Некорректный год выпуска. Введите число от 2000 до 2035.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtYear.Focus();
                return;
            }

            // Оптимизация 1: Проверка учреждения
            if (string.IsNullOrWhiteSpace(txtInst.Text))
            {
                MessageBox.Show("Название учреждения или работодателя обязательно для формирования отчетности!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtInst.Focus();
                return;
            }

            Record = new GraduateRecord
            {
                FullName = txtName.Text.Trim(),
                GraduationYear = txtYear.Text.Trim(),
                Destination = txtDest.Text.Trim(),
                Institution = txtInst.Text.Trim(),
                Comment = txtCom.Text.Trim()
            };
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private TextBox AddField(string label, ref int y, int labelWidth, int inputWidth, string value)
        {
            var lbl = new Label { Text = label, Location = new Point(10, y + 3), AutoSize = true };
            var txt = new TextBox { Location = new Point(labelWidth + 15, y), Size = new Size(inputWidth, 20), Text = value ?? "" };
            this.Controls.Add(lbl);
            this.Controls.Add(txt);
            y += 35;
            return txt;
        }
    }
}