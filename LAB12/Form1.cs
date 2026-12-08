using System.ComponentModel;

namespace LAB12
{
    public partial class Form1 : Form
    {
        private BindingList<Contact> contacts;
        private BindingSource bindingSource;

        private DataGridView dataGridViewContacts;

        private Button buttonAdd;
        private Button buttonDetails;
        private Button buttonDelete;

        private Label labelStatus;

        public Form1()
        {
            InitializeComponent();
            this.Text = "Мои контакты";
            this.Size = new Size(820, 500);

            contacts = new BindingList<Contact>();

            contacts.Add(new Contact
            {
                Name = "Анна",
                City = "Минск",
                Phone = "+375 (29) 111-11-11"
            });

            contacts.Add(new Contact
            {
                Name = "Иван",
                City = "Гродно",
                Phone = "+375 (33) 222-22-22"
            });

            contacts.Add(new Contact
            {
                Name = "Мария",
                City = "Брест",
                Phone = "+375 (25) 333-33-33"
            });
            dataGridViewContacts = new DataGridView();

            dataGridViewContacts.Name = "dataGridViewContacts";
            dataGridViewContacts.Location = new Point(20, 20);
            dataGridViewContacts.Size = new Size(760, 300);

            dataGridViewContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridViewContacts.MultiSelect = false;

            dataGridViewContacts.ReadOnly = true;

            dataGridViewContacts.AllowUserToDeleteRows = false;

            dataGridViewContacts.AutoGenerateColumns = true;

            bindingSource = new BindingSource();
            bindingSource.DataSource = contacts;
            dataGridViewContacts.DataSource = bindingSource;

            buttonAdd = new Button();

            buttonAdd.Name = "buttonAdd";
            buttonAdd.Text = "Добавить";
            buttonAdd.Location = new Point(20, 345);
            buttonAdd.Size = new Size(140, 40);

            buttonAdd.Click += buttonAdd_Click;
            buttonDetails = new Button();

            buttonDetails.Name = "buttonDetails";
            buttonDetails.Text = "Подробности";
            buttonDetails.Location = new Point(180, 345);
            buttonDetails.Size = new Size(140, 40);

            buttonDetails.Click += buttonDetails_Click;
            buttonDelete = new Button();

            buttonDelete.Name = "buttonDelete";
            buttonDelete.Text = "Удалить";
            buttonDelete.Location = new Point(340, 345);
            buttonDelete.Size = new Size(140, 40);

            buttonDelete.Click += buttonDelete_Click;
            labelStatus = new Label();

            labelStatus.Name = "labelStatus";
            labelStatus.Text = "Готово. Количество контактов: " + contacts.Count;

            labelStatus.Location = new Point(20, 410);
            labelStatus.AutoSize = true;

            this.Controls.Add(dataGridViewContacts);
            this.Controls.Add(buttonAdd);
            this.Controls.Add(buttonDetails);
            this.Controls.Add(buttonDelete);
            this.Controls.Add(labelStatus);
        }
        private Contact GetSelectedContact()
        {
            if (dataGridViewContacts.CurrentRow == null)
            {
                return null;
            }

            Contact selectedContact = dataGridViewContacts.CurrentRow.DataBoundItem as Contact;

            return selectedContact;
        }
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            AddContact addForm = new AddContact();

            if (addForm.ShowDialog() == DialogResult.OK)
            {
                Contact newContact = addForm.NewContact;

                if (newContact != null)
                {
                    contacts.Add(newContact);

                    labelStatus.Text = "Контакт успешно добавлен. Количество контактов: " + contacts.Count;

                    MessageBox.Show(
                        "Новый контакт успешно добавлен!",
                        "Добавление контакта",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
        }
        private void buttonDetails_Click(object sender, EventArgs e)
        {
            Contact selectedContact = GetSelectedContact();

            if (selectedContact == null)
            {
                MessageBox.Show(
                    "Сначала выберите контакт из списка.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            ContactDetails detailsForm = new ContactDetails(selectedContact);
            detailsForm.Show();
            labelStatus.Text = "Открыта подробная информация о контакте: " + selectedContact.Name;
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            Contact selectedContact = GetSelectedContact();

            if (selectedContact == null)
            {
                MessageBox.Show(
                    "Выберите контакт, который необходимо удалить.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            DialogResult result = MessageBox.Show(
                "Вы действительно хотите удалить контакт "
                + selectedContact.Name + "?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                contacts.Remove(selectedContact);

                labelStatus.Text =
                    "Контакт удалён. Количество контактов: "
                    + contacts.Count;

                MessageBox.Show(
                    "Контакт успешно удалён!",
                    "Удаление",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else
            {
                labelStatus.Text = "Удаление контакта отменено.";
            }
        }
    }
} 
