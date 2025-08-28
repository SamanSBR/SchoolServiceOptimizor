using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolServiceOptimizor
{
    public class GenericEditorForm<T> : Form where T : class
    {
        private T _item;
        private PropertyGrid propertyGrid;
        private Button btnSave, btnCancel;

        public GenericEditorForm(T item)
        {
            _item = item;
            InitializeComponent();
            propertyGrid.SelectedObject = _item;
        }

        private void InitializeComponent()
        {
            this.Text = "ویرایش اطلاعات";
            this.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 178);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(400, 300);
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            propertyGrid = new PropertyGrid { Dock = DockStyle.Fill };

            btnSave = new Button { Text = "ذخیره", DialogResult = DialogResult.OK, Width = 100 };
            btnCancel = new Button { Text = "لغو", DialogResult = DialogResult.Cancel, Width = 100 };

            var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(5) };
            buttonPanel.Controls.AddRange(new Control[] { btnCancel, btnSave });

            this.Controls.Add(propertyGrid);
            this.Controls.Add(buttonPanel);

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }
    }
}
