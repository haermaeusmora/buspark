using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using bus_park.Models;
using bus_park.Services;

namespace bus_park
{
    public partial class TransportationForm : Form
    {
        private readonly TransportationService _transportationService;
        private readonly BusService _busService;
        private readonly RouteService _routeService;
        private Transportation _transportation;

        private DateTimePicker datePicker;
        private NumericUpDown passengerCountNumeric;
        private ComboBox busComboBox;
        private ComboBox routeComboBox;
        private Button saveButton;
        private Button cancelButton;

        public TransportationForm(TransportationService transportationService,
            BusService busService, RouteService routeService,
            Transportation transportation = null)
        {
            _transportationService = transportationService;
            _busService = busService;
            _routeService = routeService;
            _transportation = transportation;
            InitializeForm();
            LoadComboBoxData();

            if (transportation != null)
            {
                datePicker.Value = transportation.Date;
                passengerCountNumeric.Value = transportation.PassengerCount ?? 0;
                busComboBox.SelectedValue = transportation.BusId;
                routeComboBox.SelectedValue = transportation.RouteId;
            }
            else
            {
                datePicker.Value = DateTime.Now;
            }
        }

        private void InitializeForm()
        {
            this.ClientSize = new Size(450, 300);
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

            var dateLabel = new Label
            {
                Text = "Дата:",
                Location = new Point(20, 20),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            datePicker = new DateTimePicker
            {
                Location = new Point(controlStartX, 20),
                Size = new Size(250, 25),
                Format = DateTimePickerFormat.Short,
                BackColor = controlBackColor,
                ForeColor = Color.White
            };

            var passengerLabel = new Label
            {
                Text = "Кол-во пассажиров:",
                Location = new Point(20, 20 + rowHeight),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            passengerCountNumeric = new NumericUpDown
            {
                Location = new Point(controlStartX, 20 + rowHeight),
                Size = new Size(100, 25),
                Minimum = 0,
                Maximum = 1000,
                BackColor = controlBackColor,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var busLabel = new Label
            {
                Text = "Автобус:",
                Location = new Point(20, 20 + rowHeight * 2),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            busComboBox = new ComboBox
            {
                Location = new Point(controlStartX, 20 + rowHeight * 2),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = controlBackColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            var routeLabel = new Label
            {
                Text = "Маршрут:",
                Location = new Point(20, 20 + rowHeight * 3),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            routeComboBox = new ComboBox
            {
                Location = new Point(controlStartX, 20 + rowHeight * 3),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = controlBackColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            saveButton = new Button
            {
                Text = "Сохранить",
                Location = new Point(controlStartX, 20 + rowHeight * 4),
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
                Location = new Point(controlStartX + 130, 20 + rowHeight * 4),
                Size = new Size(120, 30),
                BackColor = buttonColor,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            cancelButton.Click += CancelButton_Click;

            this.Controls.AddRange(new Control[]
            {
                dateLabel, datePicker,
                passengerLabel, passengerCountNumeric,
                busLabel, busComboBox,
                routeLabel, routeComboBox,
                saveButton, cancelButton
            });
        }

        private void LoadComboBoxData()
        {
            busComboBox.DataSource = _busService.GetAllBuses(false)
                .Select(b => new { b.Id, Display = $"{b.LicensePlate} ({b.Model})" })
                .ToList();
            busComboBox.DisplayMember = "Display";
            busComboBox.ValueMember = "Id";

            routeComboBox.DataSource = _routeService.GetAllRoutes()
                .Select(r => new { r.Id, Display = $"{r.RouteNumber} - {r.Name}" })
                .ToList();
            routeComboBox.DisplayMember = "Display";
            routeComboBox.ValueMember = "Id";
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            if (_transportation == null)
            {
                _transportation = new Transportation();
            }

            _transportation.Date = datePicker.Value;
            _transportation.PassengerCount = passengerCountNumeric.Value > 0 ? (int?)passengerCountNumeric.Value : null;
            _transportation.BusId = (int)busComboBox.SelectedValue;
            _transportation.RouteId = (int)routeComboBox.SelectedValue;

            try
            {
                if (_transportation.Id == 0)
                {
                    _transportationService.AddTransportation(_transportation);
                }
                else
                {
                    _transportationService.UpdateTransportation(_transportation);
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
            if (busComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите автобус", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (routeComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите маршрут", "Ошибка",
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