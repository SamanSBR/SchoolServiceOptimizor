using SchoolServiceOptimizor.DomainClasses;
using SchoolServiceOptimizor.DataService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolServiceOptimizor
{
    public class MainForm : Form
    {
        private ApplicationData _data;
        private TabControl mainTabControl;
        private DataGridView driversGridView, studentsGridView, schoolsGridView;
        private Button btnAddDriver, btnEditDriver, btnDeleteDriver;
        private Button btnAddStudent, btnEditStudent, btnDeleteStudent;
        private Button btnAddSchool, btnEditSchool, btnDeleteSchool;
        private Button btnRunOptimization;
        private TextBox resultsTextBox;

        public MainForm()
        {
            InitializeComponent();
            this.Load += MainForm_Load;
            this.FormClosing += MainForm_FormClosing;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            _data = DataService.DataService.LoadData();
            BindData();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DataService.DataService.SaveData(_data);
        }

        private void BindData()
        {
            // Use BindingList for automatic UI updates
            driversGridView.DataSource = new BindingList<Driver>(_data.Drivers);
            studentsGridView.DataSource = new BindingList<Student>(_data.Students);
            schoolsGridView.DataSource = new BindingList<School>(_data.Schools);
        }

        private void RefreshGrids()
        {
            ((BindingList<Driver>)driversGridView.DataSource).ResetBindings();
            ((BindingList<Student>)studentsGridView.DataSource).ResetBindings();
            ((BindingList<School>)schoolsGridView.DataSource).ResetBindings();
        }

        private void InitializeComponent()
        {
            // --- Form Setup ---
            this.Text = "سیستم بهینه‌سازی مسیر";
            this.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 178);
            this.Size = new Size(800, 600);
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            // --- Main Tab Control ---
            mainTabControl = new TabControl { Dock = DockStyle.Fill };

            // --- Tab Pages ---
            var driversTabPage = new TabPage("رانندگان");
            var studentsTabPage = new TabPage("دانش‌آموزان");
            var schoolsTabPage = new TabPage("مدارس");

            // --- Grid Views ---
            driversGridView = CreateGridView();
            studentsGridView = CreateGridView();
            schoolsGridView = CreateGridView();

            // --- Panels for Buttons ---
            var driversPanel = CreateButtonPanel(out btnAddDriver, out btnEditDriver, out btnDeleteDriver, "راننده");
            var studentsPanel = CreateButtonPanel(out btnAddStudent, out btnEditStudent, out btnDeleteStudent, "دانش‌آموز");
            var schoolsPanel = CreateButtonPanel(out btnAddSchool, out btnEditSchool, out btnDeleteSchool, "مدرسه");

            // --- Layout Panels ---
            driversTabPage.Controls.Add(CreateTabLayout(driversGridView, driversPanel));
            studentsTabPage.Controls.Add(CreateTabLayout(studentsGridView, studentsPanel));
            schoolsTabPage.Controls.Add(CreateTabLayout(schoolsGridView, schoolsPanel));

            // --- Add Tabs to Control ---
            mainTabControl.TabPages.AddRange(new[] { driversTabPage, studentsTabPage, schoolsTabPage });

            // --- Optimization and Results Section ---
            var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 150, Padding = new Padding(10) };
            btnRunOptimization = new Button { Text = "اجرای بهینه‌سازی", Dock = DockStyle.Left, Width = 150 };
            resultsTextBox = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, RightToLeft = RightToLeft.No };
            var resultsLabel = new Label { Text = "نتایج تخصیص:", Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleRight };

            var resultsPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(160, 0, 0, 0) };
            resultsPanel.Controls.Add(resultsTextBox);
            resultsPanel.Controls.Add(resultsLabel);

            bottomPanel.Controls.Add(resultsPanel);
            bottomPanel.Controls.Add(btnRunOptimization);

            // --- Add Controls to Form ---
            this.Controls.Add(mainTabControl);
            this.Controls.Add(bottomPanel);

            // --- Event Handlers ---
            btnAddDriver.Click += (s, e) => AddEditItem<Driver>(null);
            btnEditDriver.Click += (s, e) => AddEditItem(driversGridView.CurrentRow?.DataBoundItem as Driver);
            btnDeleteDriver.Click += (s, e) => DeleteItem(driversGridView.CurrentRow?.DataBoundItem as Driver);

            btnAddStudent.Click += (s, e) => AddEditItem<Student>(null);
            btnEditStudent.Click += (s, e) => AddEditItem(studentsGridView.CurrentRow?.DataBoundItem as Student);
            btnDeleteStudent.Click += (s, e) => DeleteItem(studentsGridView.CurrentRow?.DataBoundItem as Student);

            btnAddSchool.Click += (s, e) => AddEditItem<School>(null);
            btnEditSchool.Click += (s, e) => AddEditItem(schoolsGridView.CurrentRow?.DataBoundItem as School);
            btnDeleteSchool.Click += (s, e) => DeleteItem(schoolsGridView.CurrentRow?.DataBoundItem as School);

            btnRunOptimization.Click += BtnRunOptimization_Click;
        }

        // --- UI Helper Methods ---
        private DataGridView CreateGridView() => new DataGridView { Dock = DockStyle.Fill, AutoGenerateColumns = true, AllowUserToAddRows = false, EditMode = DataGridViewEditMode.EditProgrammatically, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
        private TableLayoutPanel CreateTabLayout(Control main, Control side) => new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, ColumnStyles = { new ColumnStyle(SizeType.Percent, 100F), new ColumnStyle(SizeType.Absolute, 120F) }, Controls = { main, side } };
        private FlowLayoutPanel CreateButtonPanel(out Button add, out Button edit, out Button del, string entityName)
        {
            add = new Button { Text = $"افزودن {entityName}", Size = new Size(100, 30) };
            edit = new Button { Text = $"ویرایش {entityName}", Size = new Size(100, 30) };
            del = new Button { Text = $"حذف {entityName}", Size = new Size(100, 30) };
            return new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(10), Controls = { add, edit, del } };
        }

        // --- CRUD Logic ---
        private void AddEditItem<T>(T item) where T : class, new()
        {
            bool isNew = item == null;
            T itemToEdit = isNew ? new T() : item;

            using (var form = new GenericEditorForm<T>(itemToEdit))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    if (isNew)
                    {
                        if (typeof(T) == typeof(Driver)) _data.Drivers.Add(itemToEdit as Driver);
                        else if (typeof(T) == typeof(Student)) _data.Students.Add(itemToEdit as Student);
                        else if (typeof(T) == typeof(School)) _data.Schools.Add(itemToEdit as School);
                    }
                    RefreshGrids();
                }
            }
        }

        private void DeleteItem<T>(T item) where T : class
        {
            if (item == null)
            {
                MessageBox.Show("لطفاً یک مورد را برای حذف انتخاب کنید.", "اطلاع", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("آیا از حذف این مورد اطمینان دارید؟", "تایید حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (item is Driver d) _data.Drivers.Remove(d);
                else if (item is Student s) _data.Students.Remove(s);
                else if (item is School sc) _data.Schools.Remove(sc);
                RefreshGrids();
            }
        }

        // --- Optimization Placeholder ---
        private void BtnRunOptimization_Click(object sender, EventArgs e)
        {
            // TODO: This is where you will call your Python script.
            // 1. Serialize the _data object to a JSON string.
            // 2. Pass this JSON to your Python executable (either via API or command line).
            // 3. Receive the resulting JSON back.
            // 4. Deserialize the result and display it in the resultsTextBox.

            resultsTextBox.Text = "فرآیند بهینه‌سازی در اینجا اجرا می‌شود..." + Environment.NewLine;
            resultsTextBox.AppendText("داده‌های فعلی برای ارسال به اسکریپت پایتون آماده است." + Environment.NewLine);

            // Example of what the output might look like
            resultsTextBox.AppendText(Environment.NewLine + "--- نتایج نمونه ---" + Environment.NewLine);
            resultsTextBox.AppendText("راننده ۱: دانش‌آموز ۱، دانش‌آموز ۳" + Environment.NewLine);
            resultsTextBox.AppendText("راننده ۲: دانش‌آموز ۲، دانش‌آموز ۴" + Environment.NewLine);
        }
    }
}
