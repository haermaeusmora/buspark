using System;
using System.Drawing;
using System.Windows.Forms;
using bus_park.Models;
using bus_park.Services;

namespace bus_park
{
    public partial class RouteForm : Form
    {
        private readonly RouteService _routeService;
        private Route _route;

        private TextBox routeNumberTextBox;
        private TextBox nameTextBox;
        private NumericUpDown lengthNumeric;
        private Button saveButton;
        private Button cancelButton;

        public RouteForm(RouteService routeService, Route route = null)
        {
            _routeService = routeService;
            _route = route;
            InitializeForm();

            if (route != null)
            {
                routeNumberTextBox.Text = route.RouteNumber;
                nameTextBox.Text = route.Name;
                lengthNumeric.Value = route.Length;
            }
        }

        private void InitializeForm()
        {
            this.ClientSize = new Size(450, 250);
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

            var routeNumberLabel = new Label
            {
                Text = "Номер маршрута:",
                Location = new Point(20, 20),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            routeNumberTextBox = new TextBox
            {
                Location = new Point(controlStartX, 20),
                Size = new Size(250, 25),
                BackColor = controlBackColor,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var nameLabel = new Label
            {
                Text = "Название:",
                Location = new Point(20, 20 + rowHeight),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            nameTextBox = new TextBox
            {
                Location = new Point(controlStartX, 20 + rowHeight),
                Size = new Size(250, 25),
                BackColor = controlBackColor,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lengthLabel = new Label
            {
                Text = "Длина (км):",
                Location = new Point(20, 20 + rowHeight * 2),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            lengthNumeric = new NumericUpDown
            {
                Location = new Point(controlStartX, 20 + rowHeight * 2),
                Size = new Size(100, 25),
                Minimum = 0.1m,
                Maximum = 1000,
                DecimalPlaces = 1,
                BackColor = controlBackColor,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            saveButton = new Button
            {
                Text = "Сохранить",
                Location = new Point(controlStartX, 20 + rowHeight * 3),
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
                Location = new Point(controlStartX + 130, 20 + rowHeight * 3),
                Size = new Size(120, 30),
                BackColor = buttonColor,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            cancelButton.Click += CancelButton_Click;

            this.Controls.AddRange(new Control[]
            {
                routeNumberLabel, routeNumberTextBox,
                nameLabel, nameTextBox,
                lengthLabel, lengthNumeric,
                saveButton, cancelButton
            });
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            if (_route == null)
            {
                _route = new Route();
            }

            _route.RouteNumber = routeNumberTextBox.Text;
            _route.Name = nameTextBox.Text;
            _route.Length = lengthNumeric.Value;

            try
            {
                if (_route.Id == 0)
                {
                    _routeService.AddRoute(_route);
                }
                else
                {
                    _routeService.UpdateRoute(_route);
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
            if (string.IsNullOrWhiteSpace(routeNumberTextBox.Text))
            {
                MessageBox.Show("Введите номер маршрута", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Введите название маршрута", "Ошибка",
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