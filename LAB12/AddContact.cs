using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LAB12
{
    public partial class AddContact : Form
    {
        private TextBox textBoxName;
        private TextBox textBoxCity;
        private TextBox textBoxPhone;

        private Button buttonAdd;
        private Button buttonCancel;

        public Contact NewContact { get; private set; }
        public AddContact()
        {
            InitializeComponent();
            this.Text = "Добавление контакта";
            this.Size = new Size(420, 330);

            Label labelName = new Label();
            labelName.Text = "Имя:";
            labelName.Location = new Point(30, 30);
            labelName.AutoSize = true;

            textBoxName = new TextBox();
            textBoxName.Name = "textBoxName";
            textBoxName.Location = new Point(140, 27);
            textBoxName.Width = 220;

            Label labelCity = new Label();
            labelCity.Text = "Город:";
            labelCity.Location = new Point(30, 80);
            labelCity.AutoSize = true;

            textBoxCity = new TextBox();
            textBoxCity.Name = "textBoxCity";
            textBoxCity.Location = new Point(140, 77);
            textBoxCity.Width = 220;

            Label labelPhone = new Label();
            labelPhone.Text = "Телефон:";
            labelPhone.Location = new Point(30, 130);
            labelPhone.AutoSize = true;

            textBoxPhone = new TextBox();
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Location = new Point(140, 127);
            textBoxPhone.Width = 220;

            buttonAdd = new Button();
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Text = "Добавить";
            buttonAdd.Location = new Point(65, 200);
            buttonAdd.Size = new Size(120, 35);
            buttonAdd.Click += buttonAdd_Click;

            buttonCancel = new Button();
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Text = "Отмена";
            buttonCancel.Location = new Point(215, 200);
            buttonCancel.Size = new Size(120, 35);
            buttonCancel.Click += buttonCancel_Click;

            this.Controls.Add(labelName);
            this.Controls.Add(textBoxName);

            this.Controls.Add(labelCity);
            this.Controls.Add(textBoxCity);

            this.Controls.Add(labelPhone);
            this.Controls.Add(textBoxPhone);

            this.Controls.Add(buttonAdd);
            this.Controls.Add(buttonCancel);
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show(
                "Введите имя контакта.",
                "Предупреждение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
                );

                textBoxName.Focus();
                return;
            }

            NewContact = new Contact();

            NewContact.Name = Controls["textBoxName"].Text;
            NewContact.City = Controls["textBoxCity"].Text;
            NewContact.Phone = Controls["textBoxPhone"].Text;

            DialogResult = DialogResult.OK;

            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }
    }