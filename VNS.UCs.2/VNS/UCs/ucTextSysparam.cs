using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.UCs
{
	// Token: 0x0200002A RID: 42
	public class ucTextSysparam : UserControl
	{
		// Token: 0x060002E0 RID: 736 RVA: 0x00012AE7 File Offset: 0x00010CE7
		public ucTextSysparam()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00012B14 File Offset: 0x00010D14
		public void Init()
		{
			try
			{
				SysSystemParameter sysSystemParameter = THU_VIEN_CHUNG.Laythamsohethong(this._pName);
				if (sysSystemParameter != null)
				{
					this.txtValue.Text = sysSystemParameter.SValue;
					this.lblDesc.Text = sysSystemParameter.SDesc;
				}
				else
				{
					this._paramName = "UNKNOWN";
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x00012B94 File Offset: 0x00010D94
		// (set) Token: 0x060002E2 RID: 738 RVA: 0x00012B88 File Offset: 0x00010D88
		public string _paramName
		{
			get
			{
				return this._pName;
			}
			set
			{
				this._pName = value;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x00012BBC File Offset: 0x00010DBC
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x00012BAC File Offset: 0x00010DAC
		public string _paramTitle
		{
			get
			{
				return this.lblName.Text;
			}
			set
			{
				this.lblName.Text = value;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x00012BEC File Offset: 0x00010DEC
		// (set) Token: 0x060002E6 RID: 742 RVA: 0x00012BD9 File Offset: 0x00010DD9
		public string _paramValue
		{
			get
			{
				return this.txtValue.Text;
			}
			set
			{
				this.txtValue.Text = value;
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00012C09 File Offset: 0x00010E09
		public void Save()
		{
			THU_VIEN_CHUNG.Capnhatgiatrithamsohethong(this._pName, Utility.DoTrim(this.txtValue.Text));
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00012C28 File Offset: 0x00010E28
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00012C60 File Offset: 0x00010E60
		private void InitializeComponent()
		{
			this.lblName = new Label();
			this.panel1 = new Panel();
			this.txtValue = new TextBox();
			this.lblDesc = new Label();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.lblName.Dock = DockStyle.Left;
			this.lblName.Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.lblName.Location = new Point(0, 0);
			this.lblName.Name = "lblName";
			this.lblName.Size = new Size(265, 27);
			this.lblName.TabIndex = 1;
			this.lblName.Text = "Tham số";
			this.panel1.Controls.Add(this.txtValue);
			this.panel1.Controls.Add(this.lblName);
			this.panel1.Dock = DockStyle.Top;
			this.panel1.Location = new Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new Size(471, 27);
			this.panel1.TabIndex = 4;
			this.txtValue.BorderStyle = BorderStyle.FixedSingle;
			this.txtValue.Dock = DockStyle.Fill;
			this.txtValue.Font = new Font("Arial", 9f, FontStyle.Bold);
			this.txtValue.Location = new Point(265, 0);
			this.txtValue.Name = "txtValue";
			this.txtValue.Size = new Size(206, 21);
			this.txtValue.TabIndex = 3;
			this.lblDesc.Dock = DockStyle.Fill;
			this.lblDesc.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.lblDesc.Location = new Point(0, 27);
			this.lblDesc.Name = "lblDesc";
			this.lblDesc.Size = new Size(471, 35);
			this.lblDesc.TabIndex = 5;
			this.lblDesc.Text = "Tên tuyến BHYT";
			this.lblDesc.TextAlign = ContentAlignment.MiddleLeft;
			base.AutoScaleMode = AutoScaleMode.None;
			base.Controls.Add(this.lblDesc);
			base.Controls.Add(this.panel1);
			base.Name = "ucTextSysparam";
			base.Size = new Size(471, 62);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04000132 RID: 306
		private string _pName = "";

		// Token: 0x04000133 RID: 307
		private IContainer components = null;

		// Token: 0x04000134 RID: 308
		private Label lblName;

		// Token: 0x04000135 RID: 309
		private Panel panel1;

		// Token: 0x04000136 RID: 310
		private TextBox txtValue;

		// Token: 0x04000137 RID: 311
		private Label lblDesc;
	}
}
