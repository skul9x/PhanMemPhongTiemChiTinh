using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.UCs
{
	// Token: 0x02000018 RID: 24
	public class ucTextSysparam : UserControl
	{
		// Token: 0x0600013D RID: 317 RVA: 0x0000795C File Offset: 0x00005B5C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00007994 File Offset: 0x00005B94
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
			this.lblName.Size = new Size(214, 27);
			this.lblName.TabIndex = 1;
			this.lblName.Text = "Tên tham số hệ thống";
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
			this.txtValue.Location = new Point(214, 0);
			this.txtValue.Name = "txtValue";
			this.txtValue.Size = new Size(257, 21);
			this.txtValue.TabIndex = 3;
			this.lblDesc.Dock = DockStyle.Fill;
			this.lblDesc.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.lblDesc.Location = new Point(0, 27);
			this.lblDesc.Name = "lblDesc";
			this.lblDesc.Size = new Size(471, 35);
			this.lblDesc.TabIndex = 5;
			this.lblDesc.Text = "Tên tuyến BHYT";
			this.lblDesc.TextAlign = ContentAlignment.MiddleLeft;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.lblDesc);
			base.Controls.Add(this.panel1);
			base.Name = "ucTextSysparam";
			base.Size = new Size(471, 62);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00007C83 File Offset: 0x00005E83
		public ucTextSysparam()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00007CA8 File Offset: 0x00005EA8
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

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00007D28 File Offset: 0x00005F28
		// (set) Token: 0x06000141 RID: 321 RVA: 0x00007D1C File Offset: 0x00005F1C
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

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00007D50 File Offset: 0x00005F50
		// (set) Token: 0x06000143 RID: 323 RVA: 0x00007D40 File Offset: 0x00005F40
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

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00007D80 File Offset: 0x00005F80
		// (set) Token: 0x06000145 RID: 325 RVA: 0x00007D6D File Offset: 0x00005F6D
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

		// Token: 0x06000147 RID: 327 RVA: 0x00007D9D File Offset: 0x00005F9D
		public void Save()
		{
			THU_VIEN_CHUNG.Capnhatgiatrithamsohethong(this._pName, Utility.DoTrim(this.txtValue.Text));
		}

		// Token: 0x04000079 RID: 121
		private IContainer components = null;

		// Token: 0x0400007A RID: 122
		private Label lblName;

		// Token: 0x0400007B RID: 123
		private Panel panel1;

		// Token: 0x0400007C RID: 124
		private TextBox txtValue;

		// Token: 0x0400007D RID: 125
		private Label lblDesc;

		// Token: 0x0400007E RID: 126
		private string _pName = "";
	}
}
