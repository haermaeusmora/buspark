using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using bus_park.Models;
using bus_park.Services;

namespace bus_park
{
    public partial class DriverForm : Form
    {
        private readonly DriverService _driverService;
        private readonly ProfessionService _professionService;
        private readonly BusService _busService;
        private Driver _driver;

        private TextBox lastNameTextBox;
        private TextBox firstNameTextBox;
        private TextBox middleNameTextBox;
        private TextBox licenseTextBox;
        private ComboBox professionComboBox;
        private ComboBox busComboBox;
        private Button saveButton;
        private Button cancelButton;

        public DriverForm(DriverService driverService, ProfessionService professionService, BusService busService, Driver driver = null)
        {
            _driverService = driverService;
            _professionService = professionService;
            _busService = busService;
            _driver = driver;

            InitializeForm();
            LoadComboBoxData();

            if (driver != null)
            {
                lastNameTextBox.Text = driver.LastName;
                firstNameTextBox.Text = driver.FirstName;
                middleNameTextBox.Text = driver.MiddleName;
                licenseTextBox.Text = driver.LicenseNumber;
                professionComboBox.SelectedValue = driver.ProfessionId;
                busComboBox.SelectedValue = driver.BusId;
            }
        }

        private void InitializeForm()
        {
            this.ClientSize = new Size(450, 350);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(42, 29, 56);
            this.ForeColor = Color.White;

            Color controlBackColor = Color.FromArgb(60, 45, 80);
            Color buttonColor = Color.FromArgb(150, 135, 252);
            Font labelFont = new Font("Segoe UI", 9, FontStyle.Regular);
            int labelWidth = 140;
            int controlStartX = 160;
            int rowHeight = 40;

            var lastNameLabel = new Label
            {
                Text = "Фамилия:",
                Location = new Point(20, 20),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            lastNameTextBox = new TextBox
            {
                Location = new Point(controlStartX, 20),
                Size = new Size(250, 25),
                BackColor = controlBackColor,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var firstNameLabel = new Label
            {
                Text = "Имя:",
                Location = new Point(20, 20 + rowHeight),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            firstNameTextBox = new TextBox
            {
                Location = new Point(controlStartX, 20 + rowHeight),
                Size = new Size(250, 25),
                BackColor = controlBackColor,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var middleNameLabel = new Label
            {
                Text = "Отчество:",
                Location = new Point(20, 20 + rowHeight * 2),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            middleNameTextBox = new TextBox
            {
                Location = new Point(controlStartX, 20 + rowHeight * 2),
                Size = new Size(250, 25),
                BackColor = controlBackColor,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var licenseLabel = new Label
            {
                Text = "Номер удостоверения:",
                Location = new Point(20, 20 + rowHeight * 3),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            licenseTextBox = new TextBox
            {
                Location = new Point(controlStartX, 20 + rowHeight * 3),
                Size = new Size(250, 25),
                BackColor = controlBackColor,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var professionLabel = new Label
            {
                Text = "Профессия:",
                Location = new Point(20, 20 + rowHeight * 4),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            professionComboBox = new ComboBox
            {
                Location = new Point(controlStartX, 20 + rowHeight * 4),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = controlBackColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            var busLabel = new Label
            {
                Text = "Автобус:",
                Location = new Point(20, 20 + rowHeight * 5),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            busComboBox = new ComboBox
            {
                Location = new Point(controlStartX, 20 + rowHeight * 5),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = controlBackColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            saveButton = new Button
            {
                Text = "Сохранить",
                Location = new Point(controlStartX, 20 + rowHeight * 6),
                Size = new Size(120, 30),
                BackColor = buttonColor,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            saveButton.Click += SaveButton_Click;

            cancelButton = new Button
            {
                Text = "Отмена",
                Location = new Point(controlStartX + 130, 20 + rowHeight * 6),
                Size = new Size(120, 30),
                BackColor = buttonColor,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            cancelButton.Click += CancelButton_Click;

            this.Controls.AddRange(new Control[]
            {
                lastNameLabel, lastNameTextBox,
                firstNameLabel, firstNameTextBox,
                middleNameLabel, middleNameTextBox,
                licenseLabel, licenseTextBox,
                professionLabel, professionComboBox,
                busLabel, busComboBox,
                saveButton, cancelButton
            });
        }

        private void LoadComboBoxData()
        {
            professionComboBox.DataSource = _professionService.GetAllProfessions();
            professionComboBox.DisplayMember = "Name";
            professionComboBox.ValueMember = "Id";

            busComboBox.DataSource = _busService.GetAllBuses(false)
                .Select(b => new { b.Id, Display = $"{b.LicensePlate} ({b.Model})" })
                .ToList();
            busComboBox.DisplayMember = "Display";
            busComboBox.ValueMember = "Id";
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            if (_driver == null)
            {
                _driver = new Driver();
            }

            _driver.LastName = lastNameTextBox.Text;
            _driver.FirstName = firstNameTextBox.Text;
            _driver.MiddleName = middleNameTextBox.Text;
            _driver.LicenseNumber = licenseTextBox.Text;
            _driver.ProfessionId = (int)professionComboBox.SelectedValue;
            _driver.BusId = (int)busComboBox.SelectedValue;

            try
            {
                if (_driver.Id == 0)
                {
                    _driverService.AddDriver(_driver);
                }
                else
                {
                    _driverService.UpdateDriver(_driver);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(lastNameTextBox.Text))
            {
                MessageBox.Show("Введите фамилию", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(firstNameTextBox.Text))
            {
                MessageBox.Show("Введите имя", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(licenseTextBox.Text))
            {
                MessageBox.Show("Введите номер удостоверения", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}