using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LAB12
{
    public partial class ContactDetails : Form
    {
        public ContactDetails(Contact contact)
        {
            InitializeComponent();

            this.Text = "Подробная информация";
            this.Size = new Size(420, 270);
            this.MaximizeBox = false;

            Label labelTitle = new Label();
            labelTitle.Text = "Информация о контакте";
            labelTitle.Font = new Font("Arial", 12, FontStyle.Bold);
            labelTitle.Location = new Point(30, 25);
            labelTitle.AutoSize = true;

            Label labelName = new Label();
            labelName.Text = "Имя: " + contact.Name;
            labelName.Location = new Point(30, 80);
            labelName.AutoSize = true;

            Label labelCity = new Label();
            labelCity.Text = "Город: " + contact.City;
            labelCity.Location = new Point(30, 120);
            labelCity.AutoSize = true;

            Label labelPhone = new Label();
            labelPhone.Text = "Телефон: " + contact.Phone;
            labelPhone.Location = new Point(30, 160);
            labelPhone.AutoSize = true;

            this.Controls.Add(labelTitle);
            this.Controls.Add(labelName);
            this.Controls.Add(labelCity);
            this.Controls.Add(labelPhone);
        }
    }
}
     