using System;
using System.Drawing;
using System.Windows.Forms;
using bus_park.Models;
using bus_park.Services;

namespace bus_park
{
    public partial class FuelTypeForm : Form
    {
        private readonly FuelTypeService _fuelTypeService;
        private FuelType _fuelType;

        private TextBox nameTextBox;
        private NumericUpDown priceNumeric;
        private Button saveButton;
        private Button cancelButton;

        public FuelTypeForm(FuelTypeService fuelTypeService, FuelType fuelType = null)
        {
            _fuelTypeService = fuelTypeService;
            _fuelType = fuelType;
            InitializeForm();

            if (fuelType != null)
            {
                nameTextBox.Text = fuelType.Name;
                priceNumeric.Value = fuelType.Price;
            }
        }

        private void InitializeForm()
        {
            this.ClientSize = new Size(450, 200);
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

            var nameLabel = new Label
            {
                Text = "Тип топлива:",
                Location = new Point(20, 20),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            nameTextBox = new TextBox
            {
                Location = new Point(controlStartX, 20),
                Size = new Size(250, 25),
                BackColor = controlBackColor,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var priceLabel = new Label
            {
                Text = "Цена (руб/л):",
                Location = new Point(20, 20 + rowHeight),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            priceNumeric = new NumericUpDown
            {
                Location = new Point(controlStartX, 20 + rowHeight),
                Size = new Size(100, 25),
                Minimum = 0.01m,
                Maximum = 1000,
                DecimalPlaces = 2,
                BackColor = controlBackColor,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            saveButton = new Button
            {
                Text = "Сохранить",
                Location = new Point(controlStartX, 20 + rowHeight * 2),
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
                Location = new Point(controlStartX + 130, 20 + rowHeight * 2),
                Size = new Size(120, 30),
                BackColor = buttonColor,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            cancelButton.Click += CancelButton_Click;

            this.Controls.AddRange(new Control[]
            {
                nameLabel, nameTextBox,
                priceLabel, priceNumeric,
                saveButton, cancelButton
            });
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            if (_fuelType == null)
            {
                _fuelType = new FuelType();
            }

            _fuelType.Name = nameTextBox.Text;
            _fuelType.Price = priceNumeric.Value;

            try
            {
                if (_fuelType.Id == 0)
                {
                    _fuelTypeService.AddFuelType(_fuelType);
                }
                else
                {
                    _fuelTypeService.UpdateFuelType(_fuelType);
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
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Введите тип топлива", "Ошибка",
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