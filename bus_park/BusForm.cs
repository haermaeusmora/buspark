using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using bus_park.Models;
using bus_park.Services;

namespace bus_park
{
    public partial class BusForm : Form
    {
        private readonly BusService _busService;
        private readonly BrandService _brandService;
        private readonly VehicleTypeService _vehicleTypeService;
        private readonly FuelTypeService _fuelTypeService;
        private Bus _bus;

        public BusForm(BusService busService, BrandService brandService,
            VehicleTypeService vehicleTypeService, FuelTypeService fuelTypeService,
            Bus bus = null)
        {
            InitializeComponent();
            _busService = busService;
            _brandService = brandService;
            _vehicleTypeService = vehicleTypeService;
            _fuelTypeService = fuelTypeService;
            _bus = bus;

            InitializeForm();
            LoadComboBoxData();

            if (bus != null)
            {
                licensePlateTextBox.Text = bus.LicensePlate;
                modelTextBox.Text = bus.Model;
                brandComboBox.SelectedValue = bus.BrandId;
                vehicleTypeComboBox.SelectedValue = bus.VehicleTypeId;
                fuelTypeComboBox.SelectedValue = bus.FuelTypeId;
                statusComboBox.SelectedItem = bus.Status.ToString();
            }
            else
            {
                statusComboBox.SelectedIndex = 0;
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

            var licensePlateLabel = new Label
            {
                Text = "Гос. номер:",
                Location = new Point(20, 20),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            licensePlateTextBox = new TextBox
            {
                Location = new Point(controlStartX, 20),
                Size = new Size(250, 25),
                BackColor = controlBackColor,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var modelLabel = new Label
            {
                Text = "Модель:",
                Location = new Point(20, 20 + rowHeight),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            modelTextBox = new TextBox
            {
                Location = new Point(controlStartX, 20 + rowHeight),
                Size = new Size(250, 25),
                BackColor = controlBackColor,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var brandLabel = new Label
            {
                Text = "Марка:",
                Location = new Point(20, 20 + rowHeight * 2),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            brandComboBox = new ComboBox
            {
                Location = new Point(controlStartX, 20 + rowHeight * 2),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = controlBackColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            var vehicleTypeLabel = new Label
            {
                Text = "Тип ТС:",
                Location = new Point(20, 20 + rowHeight * 3),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            vehicleTypeComboBox = new ComboBox
            {
                Location = new Point(controlStartX, 20 + rowHeight * 3),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = controlBackColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            var fuelTypeLabel = new Label
            {
                Text = "Тип топлива:",
                Location = new Point(20, 20 + rowHeight * 4),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            fuelTypeComboBox = new ComboBox
            {
                Location = new Point(controlStartX, 20 + rowHeight * 4),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = controlBackColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            var statusLabel = new Label
            {
                Text = "Статус:",
                Location = new Point(20, 20 + rowHeight * 5),
                Size = new Size(labelWidth, 20),
                Font = labelFont,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            statusComboBox = new ComboBox
            {
                Location = new Point(controlStartX, 20 + rowHeight * 5),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = controlBackColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            statusComboBox.Items.AddRange(Enum.GetNames(typeof(BusStatus)));

            var saveButton = new Button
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

            var cancelButton = new Button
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
                licensePlateLabel, licensePlateTextBox,
                modelLabel, modelTextBox,
                brandLabel, brandComboBox,
                vehicleTypeLabel, vehicleTypeComboBox,
                fuelTypeLabel, fuelTypeComboBox,
                statusLabel, statusComboBox,
                saveButton, cancelButton
            });
        }

        private void LoadComboBoxData()
        {
            brandComboBox.DataSource = _brandService.GetAllBrands();
            brandComboBox.DisplayMember = "Name";
            brandComboBox.ValueMember = "Id";

            vehicleTypeComboBox.DataSource = _vehicleTypeService.GetAllVehicleTypes();
            vehicleTypeComboBox.DisplayMember = "Name";
            vehicleTypeComboBox.ValueMember = "Id";

            fuelTypeComboBox.DataSource = _fuelTypeService.GetAllFuelTypes();
            fuelTypeComboBox.DisplayMember = "Name";
            fuelTypeComboBox.ValueMember = "Id";
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            if (_bus == null)
            {
                _bus = new Bus();
            }

            _bus.LicensePlate = licensePlateTextBox.Text;
            _bus.Model = modelTextBox.Text;
            _bus.BrandId = (int)brandComboBox.SelectedValue;
            _bus.VehicleTypeId = (int)vehicleTypeComboBox.SelectedValue;
            _bus.FuelTypeId = (int)fuelTypeComboBox.SelectedValue;
            _bus.Status = (BusStatus)Enum.Parse(typeof(BusStatus), statusComboBox.SelectedItem.ToString());

            try
            {
                if (_bus.Id == 0)
                {
                    _busService.AddBus(_bus);
                }
                else
                {
                    _busService.UpdateBus(_bus);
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
            if (string.IsNullOrWhiteSpace(licensePlateTextBox.Text))
            {
                MessageBox.Show("Введите гос. номер", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(modelTextBox.Text))
            {
                MessageBox.Show("Введите модель", "Ошибка",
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

        private TextBox licensePlateTextBox;
        private TextBox modelTextBox;
        private ComboBox brandComboBox;
        private ComboBox vehicleTypeComboBox;
        private ComboBox fuelTypeComboBox;
        private ComboBox statusComboBox;
    }
}