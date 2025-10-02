using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using bus_park.Context;
using bus_park.Models;
using bus_park.Services;

namespace bus_park
{
    public partial class MainForm : Form
    {
        private readonly busparkContext _context;
        private readonly BusService _busService;
        private readonly DriverService _driverService;
        private readonly RouteService _routeService;
        private readonly BrandService _brandService;
        private readonly VehicleTypeService _vehicleTypeService;
        private readonly FuelTypeService _fuelTypeService;
        private readonly ProfessionService _professionService;
        private readonly TransportationService _transportationService;

        private TabControl tabControl;
        private DataGridView busesDataGridView;
        private DataGridView driversDataGridView;
        private DataGridView routesDataGridView;
        private DataGridView brandsDataGridView;
        private DataGridView vehicleTypesDataGridView;
        private DataGridView fuelTypesDataGridView;
        private DataGridView professionsDataGridView;
        private DataGridView transportationsDataGridView;

        public MainForm()
        {
            InitializeComponent();
            _context = new busparkContext();
            _busService = new BusService(_context);
            _driverService = new DriverService(_context);
            _routeService = new RouteService(_context);
            _brandService = new BrandService(_context);
            _vehicleTypeService = new VehicleTypeService(_context);
            _fuelTypeService = new FuelTypeService(_context);
            _professionService = new ProfessionService(_context);
            _transportationService = new TransportationService(_context);

            InitializeUI();
            LoadAllData();
        }

        private void InitializeUI()
        {
            this.Text = "Управление автобусным парком";
            this.Size = new Size(1000, 600);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(42, 29, 56);
            this.ForeColor = Color.White;

            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl.DrawItem += TabControl_DrawItem;
            this.Controls.Add(tabControl);

            CreateBusesTab();
            CreateDriversTab();
            CreateRoutesTab();
            CreateBrandsTab();
            CreateVehicleTypesTab();
            CreateFuelTypesTab();
            CreateProfessionsTab();
            CreateTransportationsTab();
        }

        private void TabControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(42, 29, 56)), e.Bounds);
            TextRenderer.DrawText(e.Graphics, tabControl.TabPages[e.Index].Text,
                new Font("Segoe UI", 9, FontStyle.Bold),
                e.Bounds, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void CreateBusesTab()
        {
            var tabPage = new TabPage("Автобусы");
            tabPage.BackColor = Color.FromArgb(42, 29, 56);
            tabControl.TabPages.Add(tabPage);

            busesDataGridView = new DataGridView();
            busesDataGridView.Dock = DockStyle.Fill;
            ConfigureDataGridView(busesDataGridView);
            tabPage.Controls.Add(busesDataGridView);

            var buttonsPanel = CreateButtonsPanel();
            tabPage.Controls.Add(buttonsPanel);

            var buttonColor = Color.FromArgb(150, 135, 252);
            var buttonFont = new Font("Segoe UI", 9, FontStyle.Bold);

            var refreshButton = CreateTabButton("Обновить", 20, buttonColor, buttonFont);
            refreshButton.Click += (s, e) => LoadAllData();

            var addButton = CreateTabButton("Добавить", 70, buttonColor, buttonFont);
            addButton.Click += (s, e) =>
            {
                var form = new BusForm(_busService, _brandService, _vehicleTypeService, _fuelTypeService);
                if (form.ShowDialog() == DialogResult.OK) LoadAllData();
            };

            var editButton = CreateTabButton("Редактировать", 120, buttonColor, buttonFont);
            editButton.Click += (s, e) =>
            {
                if (busesDataGridView.SelectedRows.Count == 0) return;
                var selectedId = (int)busesDataGridView.SelectedRows[0].Cells["Id"].Value;
                var busToEdit = _busService.GetBusById(selectedId);
                if (busToEdit != null)
                {
                    var form = new BusForm(_busService, _brandService, _vehicleTypeService, _fuelTypeService, busToEdit);
                    if (form.ShowDialog() == DialogResult.OK) LoadAllData();
                }
            };

            var deleteButton = CreateTabButton("Удалить", 170, buttonColor, buttonFont);
            deleteButton.Click += (s, e) =>
            {
                if (busesDataGridView.SelectedRows.Count == 0) return;
                var selectedId = (int)busesDataGridView.SelectedRows[0].Cells["Id"].Value;
                var busToDelete = _busService.GetBusById(selectedId);
                if (busToDelete != null)
                {
                    if (MessageBox.Show($"Удалить автобус {busToDelete.LicensePlate}?", "Подтверждение",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        _busService.SoftDeleteBus(busToDelete.Id);
                        LoadAllData();
                    }
                }
            };

            var cleanupButton = CreateTabButton("Очистить удаленные", 220, buttonColor, buttonFont);
            cleanupButton.Click += (s, e) =>
            {
                if (MessageBox.Show("Удалить все помеченные автобусы?", "Подтверждение",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _busService.CleanupDeletedBuses();
                    LoadAllData();
                }
            };

            var countButton = CreateTabButton("На маршруте", 270, buttonColor, buttonFont);
            countButton.Click += (s, e) =>
            {
                int count = _busService.GetBusesOnRouteCount();
                MessageBox.Show($"Автобусов на маршруте: {count}", "Статистика",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            buttonsPanel.Controls.AddRange(new Control[] { refreshButton, addButton, editButton, deleteButton, cleanupButton, countButton });
        }

        private void CreateDriversTab()
        {
            var tabPage = new TabPage("Водители");
            tabPage.BackColor = Color.FromArgb(42, 29, 56);
            tabControl.TabPages.Add(tabPage);

            driversDataGridView = new DataGridView();
            driversDataGridView.Dock = DockStyle.Fill;
            ConfigureDataGridView(driversDataGridView);
            tabPage.Controls.Add(driversDataGridView);

            var buttonsPanel = CreateButtonsPanel();
            tabPage.Controls.Add(buttonsPanel);

            var buttonColor = Color.FromArgb(150, 135, 252);
            var buttonFont = new Font("Segoe UI", 9, FontStyle.Bold);

            var refreshButton = CreateTabButton("Обновить", 20, buttonColor, buttonFont);
            refreshButton.Click += (s, e) => LoadAllData();

            var addButton = CreateTabButton("Добавить", 70, buttonColor, buttonFont);
            addButton.Click += (s, e) =>
            {
                var form = new DriverForm(_driverService, _professionService, _busService);
                if (form.ShowDialog() == DialogResult.OK) LoadAllData();
            };

            var editButton = CreateTabButton("Редактировать", 120, buttonColor, buttonFont);
            editButton.Click += (s, e) =>
            {
                if (driversDataGridView.SelectedRows.Count == 0) return;
                var selectedId = (int)driversDataGridView.SelectedRows[0].Cells["Id"].Value;
                var driverToEdit = _driverService.GetDriverById(selectedId);
                if (driverToEdit != null)
                {
                    var form = new DriverForm(_driverService, _professionService, _busService, driverToEdit);
                    if (form.ShowDialog() == DialogResult.OK) LoadAllData();
                }
            };

            var deleteButton = CreateTabButton("Удалить", 170, buttonColor, buttonFont);
            deleteButton.Click += (s, e) =>
            {
                if (driversDataGridView.SelectedRows.Count == 0) return;
                var selectedId = (int)driversDataGridView.SelectedRows[0].Cells["Id"].Value;
                var driverToDelete = _driverService.GetDriverById(selectedId);
                if (driverToDelete != null)
                {
                    if (MessageBox.Show($"Удалить водителя {driverToDelete.LastName}?", "Подтверждение",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        _driverService.DeleteDriver(driverToDelete.Id);
                        LoadAllData();
                    }
                }
            };

            buttonsPanel.Controls.AddRange(new Control[] { refreshButton, addButton, editButton, deleteButton });
        }

        private void CreateRoutesTab()
        {
            var tabPage = new TabPage("Маршруты");
            tabPage.BackColor = Color.FromArgb(42, 29, 56);
            tabControl.TabPages.Add(tabPage);

            routesDataGridView = new DataGridView();
            routesDataGridView.Dock = DockStyle.Fill;
            ConfigureDataGridView(routesDataGridView);
            tabPage.Controls.Add(routesDataGridView);

            var buttonsPanel = CreateButtonsPanel();
            tabPage.Controls.Add(buttonsPanel);

            var buttonColor = Color.FromArgb(150, 135, 252);
            var buttonFont = new Font("Segoe UI", 9, FontStyle.Bold);

            var refreshButton = CreateTabButton("Обновить", 20, buttonColor, buttonFont);
            refreshButton.Click += (s, e) => LoadAllData();

            var addButton = CreateTabButton("Добавить", 70, buttonColor, buttonFont);
            addButton.Click += (s, e) =>
            {
                var form = new RouteForm(_routeService);
                if (form.ShowDialog() == DialogResult.OK) LoadAllData();
            };

            var editButton = CreateTabButton("Редактировать", 120, buttonColor, buttonFont);
            editButton.Click += (s, e) =>
            {
                if (routesDataGridView.SelectedRows.Count == 0) return;
                var selectedId = (int)routesDataGridView.SelectedRows[0].Cells["Id"].Value;
                var routeToEdit = _routeService.GetRouteById(selectedId);
                if (routeToEdit != null)
                {
                    var form = new RouteForm(_routeService, routeToEdit);
                    if (form.ShowDialog() == DialogResult.OK) LoadAllData();
                }
            };

            var deleteButton = CreateTabButton("Удалить", 170, buttonColor, buttonFont);
            deleteButton.Click += (s, e) =>
            {
                if (routesDataGridView.SelectedRows.Count == 0) return;
                var selectedId = (int)routesDataGridView.SelectedRows[0].Cells["Id"].Value;
                var routeToDelete = _routeService.GetRouteById(selectedId);
                if (routeToDelete != null)
                {
                    if (MessageBox.Show($"Удалить маршрут {routeToDelete.RouteNumber}?", "Подтверждение",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        _routeService.DeleteRoute(routeToDelete.Id);
                        LoadAllData();
                    }
                }
            };

            buttonsPanel.Controls.AddRange(new Control[] { refreshButton, addButton, editButton, deleteButton });
        }

        private void CreateBrandsTab()
        {
            var tabPage = new TabPage("Марки");
            tabPage.BackColor = Color.FromArgb(42, 29, 56);
            tabControl.TabPages.Add(tabPage);

            brandsDataGridView = new DataGridView();
            brandsDataGridView.Dock = DockStyle.Fill;
            ConfigureDataGridView(brandsDataGridView);
            tabPage.Controls.Add(brandsDataGridView);

            var buttonsPanel = CreateButtonsPanel();
            tabPage.Controls.Add(buttonsPanel);

            var buttonColor = Color.FromArgb(150, 135, 252);
            var buttonFont = new Font("Segoe UI", 9, FontStyle.Bold);

            var refreshButton = CreateTabButton("Обновить", 20, buttonColor, buttonFont);
            refreshButton.Click += (s, e) => LoadAllData();

            var addButton = CreateTabButton("Добавить", 70, buttonColor, buttonFont);
            addButton.Click += (s, e) =>
            {
                var form = new BrandForm(_brandService);
                if (form.ShowDialog() == DialogResult.OK) LoadAllData();
            };

            var editButton = CreateTabButton("Редактировать", 120, buttonColor, buttonFont);
            editButton.Click += (s, e) =>
            {
                if (brandsDataGridView.SelectedRows.Count == 0) return;
                var selectedId = (int)brandsDataGridView.SelectedRows[0].Cells["Id"].Value;
                var brandToEdit = _brandService.GetBrandById(selectedId);
                if (brandToEdit != null)
                {
                    var form = new BrandForm(_brandService, brandToEdit);
                    if (form.ShowDialog() == DialogResult.OK) LoadAllData();
                }
            };

            var deleteButton = CreateTabButton("Удалить", 170, buttonColor, buttonFont);
            deleteButton.Click += (s, e) =>
            {
                if (brandsDataGridView.SelectedRows.Count == 0) return;
                var selectedId = (int)brandsDataGridView.SelectedRows[0].Cells["Id"].Value;
                var brandToDelete = _brandService.GetBrandById(selectedId);
                if (brandToDelete != null)
                {
                    if (MessageBox.Show($"Удалить марку {brandToDelete.Name}?", "Подтверждение",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        _brandService.DeleteBrand(brandToDelete.Id);
                        LoadAllData();
                    }
                }
            };

            buttonsPanel.Controls.AddRange(new Control[] { refreshButton, addButton, editButton, deleteButton });
        }

        private void CreateVehicleTypesTab()
        {
            var tabPage = new TabPage("Типы ТС");
            tabPage.BackColor = Color.FromArgb(42, 29, 56);
            tabControl.TabPages.Add(tabPage);

            vehicleTypesDataGridView = new DataGridView();
            vehicleTypesDataGridView.Dock = DockStyle.Fill;
            ConfigureDataGridView(vehicleTypesDataGridView);
            tabPage.Controls.Add(vehicleTypesDataGridView);

            var buttonsPanel = CreateButtonsPanel();
            tabPage.Controls.Add(buttonsPanel);

            var buttonColor = Color.FromArgb(150, 135, 252);
            var buttonFont = new Font("Segoe UI", 9, FontStyle.Bold);

            var refreshButton = CreateTabButton("Обновить", 20, buttonColor, buttonFont);
            refreshButton.Click += (s, e) => LoadAllData();

            var addButton = CreateTabButton("Добавить", 70, buttonColor, buttonFont);
            addButton.Click += (s, e) =>
            {
                var form = new VehicleTypeForm(_vehicleTypeService);
                if (form.ShowDialog() == DialogResult.OK) LoadAllData();
            };

            var editButton = CreateTabButton("Редактировать", 120, buttonColor, buttonFont);
            editButton.Click += (s, e) =>
            {
                if (vehicleTypesDataGridView.SelectedRows.Count == 0) return;
                var selectedId = (int)vehicleTypesDataGridView.SelectedRows[0].Cells["Id"].Value;
                var vehicleTypeToEdit = _vehicleTypeService.GetVehicleTypeById(selectedId);
                if (vehicleTypeToEdit != null)
                {
                    var form = new VehicleTypeForm(_vehicleTypeService, vehicleTypeToEdit);
                    if (form.ShowDialog() == DialogResult.OK) LoadAllData();
                }
            };

            var deleteButton = CreateTabButton("Удалить", 170, buttonColor, buttonFont);
            deleteButton.Click += (s, e) =>
            {
                if (vehicleTypesDataGridView.SelectedRows.Count == 0) return;
                var selectedId = (int)vehicleTypesDataGridView.SelectedRows[0].Cells["Id"].Value;
                var vehicleTypeToDelete = _vehicleTypeService.GetVehicleTypeById(selectedId);
                if (vehicleTypeToDelete != null)
                {
                    if (MessageBox.Show($"Удалить тип ТС {vehicleTypeToDelete.Name}?", "Подтверждение",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        _vehicleTypeService.DeleteVehicleType(vehicleTypeToDelete.Id);
                        LoadAllData();
                    }
                }
            };

            buttonsPanel.Controls.AddRange(new Control[] { refreshButton, addButton, editButton, deleteButton });
        }

        private void CreateFuelTypesTab()
        {
            var tabPage = new TabPage("Типы топлива");
            tabPage.BackColor = Color.FromArgb(42, 29, 56);
            tabControl.TabPages.Add(tabPage);

            fuelTypesDataGridView = new DataGridView();
            fuelTypesDataGridView.Dock = DockStyle.Fill;
            ConfigureDataGridView(fuelTypesDataGridView);
            tabPage.Controls.Add(fuelTypesDataGridView);

            var buttonsPanel = CreateButtonsPanel();
            tabPage.Controls.Add(buttonsPanel);

            var buttonColor = Color.FromArgb(150, 135, 252);
            var buttonFont = new Font("Segoe UI", 9, FontStyle.Bold);

            var refreshButton = CreateTabButton("Обновить", 20, buttonColor, buttonFont);
            refreshButton.Click += (s, e) => LoadAllData();

            var addButton = CreateTabButton("Добавить", 70, buttonColor, buttonFont);
            addButton.Click += (s, e) =>
            {
                var form = new FuelTypeForm(_fuelTypeService);
                if (form.ShowDialog() == DialogResult.OK) LoadAllData();
            };

            var editButton = CreateTabButton("Редактировать", 120, buttonColor, buttonFont);
            editButton.Click += (s, e) =>
            {
                if (fuelTypesDataGridView.SelectedRows.Count == 0) return;
                var selectedId = (int)fuelTypesDataGridView.SelectedRows[0].Cells["Id"].Value;
                var fuelTypeToEdit = _fuelTypeService.GetFuelTypeById(selectedId);
                if (fuelTypeToEdit != null)
                {
                    var form = new FuelTypeForm(_fuelTypeService, fuelTypeToEdit);
                    if (form.ShowDialog() == DialogResult.OK) LoadAllData();
                }
            };

            var deleteButton = CreateTabButton("Удалить", 170, buttonColor, buttonFont);
            deleteButton.Click += (s, e) =>
            {
                if (fuelTypesDataGridView.SelectedRows.Count == 0) return;
                var selectedId = (int)fuelTypesDataGridView.SelectedRows[0].Cells["Id"].Value;
                var fuelTypeToDelete = _fuelTypeService.GetFuelTypeById(selectedId);
                if (fuelTypeToDelete != null)
                {
                    if (MessageBox.Show($"Удалить тип топлива {fuelTypeToDelete.Name}?", "Подтверждение",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        _fuelTypeService.DeleteFuelType(fuelTypeToDelete.Id);
                        LoadAllData();
                    }
                }
            };

            buttonsPanel.Controls.AddRange(new Control[] { refreshButton, addButton, editButton, deleteButton });
        }

        private void CreateProfessionsTab()
        {
            var tabPage = new TabPage("Профессии");
            tabPage.BackColor = Color.FromArgb(42, 29, 56);
            tabControl.TabPages.Add(tabPage);

            professionsDataGridView = new DataGridView();
            professionsDataGridView.Dock = DockStyle.Fill;
            ConfigureDataGridView(professionsDataGridView);
            tabPage.Controls.Add(professionsDataGridView);

            var buttonsPanel = CreateButtonsPanel();
            tabPage.Controls.Add(buttonsPanel);

            var buttonColor = Color.FromArgb(150, 135, 252);
            var buttonFont = new Font("Segoe UI", 9, FontStyle.Bold);

            var refreshButton = CreateTabButton("Обновить", 20, buttonColor, buttonFont);
            refreshButton.Click += (s, e) => LoadAllData();

            var addButton = CreateTabButton("Добавить", 70, buttonColor, buttonFont);
            addButton.Click += (s, e) =>
            {
                var form = new ProfessionForm(_professionService);
                if (form.ShowDialog() == DialogResult.OK) LoadAllData();
            };

            var editButton = CreateTabButton("Редактировать", 120, buttonColor, buttonFont);
            editButton.Click += (s, e) =>
            {
                if (professionsDataGridView.SelectedRows.Count == 0) return;
                var selectedId = (int)professionsDataGridView.SelectedRows[0].Cells["Id"].Value;
                var professionToEdit = _professionService.GetProfessionById(selectedId);
                if (professionToEdit != null)
                {
                    var form = new ProfessionForm(_professionService, professionToEdit);
                    if (form.ShowDialog() == DialogResult.OK) LoadAllData();
                }
            };

            var deleteButton = CreateTabButton("Удалить", 170, buttonColor, buttonFont);
            deleteButton.Click += (s, e) =>
            {
                if (professionsDataGridView.SelectedRows.Count == 0) return;
                var selectedId = (int)professionsDataGridView.SelectedRows[0].Cells["Id"].Value;
                var professionToDelete = _professionService.GetProfessionById(selectedId);
                if (professionToDelete != null)
                {
                    if (MessageBox.Show($"Удалить профессию {professionToDelete.Name}?", "Подтверждение",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        _professionService.DeleteProfession(professionToDelete.Id);
                        LoadAllData();
                    }
                }
            };

            buttonsPanel.Controls.AddRange(new Control[] { refreshButton, addButton, editButton, deleteButton });
        }

        private void CreateTransportationsTab()
        {
            var tabPage = new TabPage("Перевозки");
            tabPage.BackColor = Color.FromArgb(42, 29, 56);
            tabControl.TabPages.Add(tabPage);

            transportationsDataGridView = new DataGridView();
            transportationsDataGridView.Dock = DockStyle.Fill;
            ConfigureDataGridView(transportationsDataGridView);
            tabPage.Controls.Add(transportationsDataGridView);

            var buttonsPanel = CreateButtonsPanel();
            tabPage.Controls.Add(buttonsPanel);

            var buttonColor = Color.FromArgb(150, 135, 252);
            var buttonFont = new Font("Segoe UI", 9, FontStyle.Bold);

            var refreshButton = CreateTabButton("Обновить", 20, buttonColor, buttonFont);
            refreshButton.Click += (s, e) => LoadAllData();

            var addButton = CreateTabButton("Добавить", 70, buttonColor, buttonFont);
            addButton.Click += (s, e) =>
            {
                var form = new TransportationForm(_transportationService, _busService, _routeService);
                if (form.ShowDialog() == DialogResult.OK) LoadAllData();
            };

            var editButton = CreateTabButton("Редактировать", 120, buttonColor, buttonFont);
            editButton.Click += (s, e) =>
            {
                if (transportationsDataGridView.SelectedRows.Count == 0) return;
                var selectedId = (int)transportationsDataGridView.SelectedRows[0].Cells["Id"].Value;
                var transportationToEdit = _transportationService.GetTransportationById(selectedId);
                if (transportationToEdit != null)
                {
                    var form = new TransportationForm(_transportationService, _busService, _routeService, transportationToEdit);
                    if (form.ShowDialog() == DialogResult.OK) LoadAllData();
                }
            };

            var deleteButton = CreateTabButton("Удалить", 170, buttonColor, buttonFont);
            deleteButton.Click += (s, e) =>
            {
                if (transportationsDataGridView.SelectedRows.Count == 0) return;
                var selectedId = (int)transportationsDataGridView.SelectedRows[0].Cells["Id"].Value;
                var transportationToDelete = _transportationService.GetTransportationById(selectedId);
                if (transportationToDelete != null)
                {
                    if (MessageBox.Show($"Удалить перевозку от {transportationToDelete.Date.ToShortDateString()}?", "Подтверждение",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        _transportationService.DeleteTransportation(transportationToDelete.Id);
                        LoadAllData();
                    }
                }
            };

            buttonsPanel.Controls.AddRange(new Control[] { refreshButton, addButton, editButton, deleteButton });
        }

        private Panel CreateButtonsPanel()
        {
            var panel = new Panel();
            panel.Dock = DockStyle.Right;
            panel.Width = 180;
            panel.BackColor = Color.FromArgb(42, 29, 56);
            return panel;
        }

        private Button CreateTabButton(string text, int top, Color color, Font font)
        {
            return new Button
            {
                Text = text,
                Location = new Point(10, top),
                Size = new Size(160, 40),
                BackColor = color,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Black,
                Font = font
            };
        }

        private void ConfigureDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.FromArgb(60, 45, 80);
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(60, 45, 80),
                ForeColor = Color.White,
                SelectionBackColor = Color.FromArgb(100, 85, 120),
                SelectionForeColor = Color.White,
                Font = new Font("Segoe UI", 9)
            };
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(42, 29, 56),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter
            };
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersHeight = 35;
            dgv.RowTemplate.Height = 35;
        }

        private void LoadAllData()
        {
            LoadBuses();
            LoadDrivers();
            LoadRoutes();
            LoadBrands();
            LoadVehicleTypes();
            LoadFuelTypes();
            LoadProfessions();
            LoadTransportations();
        }

        private void LoadBuses()
        {
            var buses = _busService.GetAllBuses()
                .Select(b => new
                {
                    b.Id,
                    b.LicensePlate,
                    b.Model,
                    Brand = b.Brand?.Name ?? "N/A",
                    VehicleType = b.VehicleType?.Name ?? "N/A",
                    FuelType = b.FuelType?.Name ?? "N/A",
                    Status = b.Status.ToString(),
                    IsDeleted = b.IsDeleted ? "Удален" : "Активен"
                }).ToList();

            busesDataGridView.DataSource = null;
            busesDataGridView.DataSource = buses;
            busesDataGridView.Columns["Id"].Visible = false;
        }

        private void LoadDrivers()
        {
            var drivers = _driverService.GetAllDrivers()
                .Select(d => new
                {
                    d.Id,
                    d.LastName,
                    d.FirstName,
                    d.MiddleName,
                    Profession = d.Profession?.Name ?? "N/A",
                    Bus = d.Bus?.LicensePlate ?? "Не назначен",
                    d.LicenseNumber
                }).ToList();

            driversDataGridView.DataSource = null;
            driversDataGridView.DataSource = drivers;
            driversDataGridView.Columns["Id"].Visible = false;
        }

        private void LoadRoutes()
        {
            var routes = _routeService.GetAllRoutes()
                .Select(r => new
                {
                    r.Id,
                    r.RouteNumber,
                    r.Name,
                    r.Length,
                    TransportationsCount = r.Transportations?.Count ?? 0
                }).ToList();

            routesDataGridView.DataSource = null;
            routesDataGridView.DataSource = routes;
            routesDataGridView.Columns["Id"].Visible = false;
        }

        private void LoadBrands()
        {
            var brands = _brandService.GetAllBrands()
                .Select(b => new
                {
                    b.Id,
                    b.Name,
                    BusesCount = b.Buses?.Count ?? 0
                }).ToList();

            brandsDataGridView.DataSource = null;
            brandsDataGridView.DataSource = brands;
            brandsDataGridView.Columns["Id"].Visible = false;
        }

        private void LoadVehicleTypes()
        {
            var vehicleTypes = _vehicleTypeService.GetAllVehicleTypes()
                .Select(vt => new
                {
                    vt.Id,
                    vt.Name,
                    BusesCount = vt.Buses?.Count ?? 0
                }).ToList();

            vehicleTypesDataGridView.DataSource = null;
            vehicleTypesDataGridView.DataSource = vehicleTypes;
            vehicleTypesDataGridView.Columns["Id"].Visible = false;
        }

        private void LoadFuelTypes()
        {
            var fuelTypes = _fuelTypeService.GetAllFuelTypes()
                .Select(ft => new
                {
                    ft.Id,
                    ft.Name,
                    ft.Price,
                    BusesCount = ft.Buses?.Count ?? 0
                }).ToList();

            fuelTypesDataGridView.DataSource = null;
            fuelTypesDataGridView.DataSource = fuelTypes;
            fuelTypesDataGridView.Columns["Id"].Visible = false;
        }

        private void LoadProfessions()
        {
            var professions = _professionService.GetAllProfessions()
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    DriversCount = p.Drivers?.Count ?? 0
                }).ToList();

            professionsDataGridView.DataSource = null;
            professionsDataGridView.DataSource = professions;
            professionsDataGridView.Columns["Id"].Visible = false;
        }

        private void LoadTransportations()
        {
            var transportations = _transportationService.GetAllTransportations()
                .Select(t => new
                {
                    t.Id,
                    Date = t.Date.ToString("dd.MM.yyyy"),
                    Bus = t.Bus?.LicensePlate ?? "N/A",
                    Route = t.Route?.RouteNumber ?? "N/A",
                    t.PassengerCount
                }).ToList();

            transportationsDataGridView.DataSource = null;
            transportationsDataGridView.DataSource = transportations;
            transportationsDataGridView.Columns["Id"].Visible = false;
        }
    }
}