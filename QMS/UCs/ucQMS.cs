using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Libs.AppUI;
using VNS.QMS;

namespace QMS.UCs
{
	// Token: 0x0200000C RID: 12
	public class ucQMS : UserControl
	{
		// Token: 0x0600007A RID: 122 RVA: 0x00008BCB File Offset: 0x00006DCB
		public ucQMS()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00008C0B File Offset: 0x00006E0B
		public void Init(DataTable dtBuongkham, DataTable dtSttKham, int id_khoakcb, QMSProperties _QMSProperties, string ma_doituong_kcb)
		{
			this.id_khoakcb = id_khoakcb;
			this.ma_doituong_kcb = ma_doituong_kcb;
			this._QMSProperties = _QMSProperties;
			this.dtBuongkham = dtBuongkham;
			this.dtSttKham = dtSttKham;
			this.InitControl();
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00008C3C File Offset: 0x00006E3C
		public void InitControl()
		{
			try
			{
				int soluotkham = Utility.Int32Dbnull(this.dtSttKham.Compute("SUM(so_luong)", KcbDangkyKcb.Columns.IdKhoakcb + "=" + this.id_khoakcb.ToString()), 0);
				string str = Utility.sDbnull(soluotkham, "0");
				if (Utility.Int32Dbnull(soluotkham, 0) < 10)
				{
					str = Utility.FormatNumberToString(soluotkham, "00");
				}
				UIAction.SetText(this.lblTotal, str);
				this.flowLayoutPanel1.Controls.Clear();
				foreach (object obj in this.dtBuongkham.Rows)
				{
					DataRow dr = (DataRow)obj;
					ucQMSItem _ucQMSItem = new ucQMSItem(Utility.Int32Dbnull(dr[DmucDichvukcb.Columns.IdKhoaphong], 0), Utility.sDbnull(dr[DmucKhoaphong.Columns.MaKhoaphong], "KKB"), Utility.Int32Dbnull(dr[DmucDichvukcb.Columns.IdKieukham], 0), Utility.Int32Dbnull(dr[DmucDichvukcb.Columns.IdPhongkham], 0), Utility.Int32Dbnull(dr[DmucDichvukcb.Columns.IdDichvukcb], 0), Utility.sDbnull(dr["ten_hienthi"]), this._QMSProperties, this.ma_doituong_kcb, 0);
					_ucQMSItem._OnCreatedQMSNumber += this._ucQMSItem__OnCreatedQMSNumber;
					DataRow[] arrDr = this.dtSttKham.Select(string.Concat(new string[]
					{
						KcbDangkyKcb.Columns.IdKhoakcb,
						"=",
						_ucQMSItem.id_KhoaKcb.ToString(),
						" AND ",
						KcbDangkyKcb.Columns.IdPhongkham,
						"=",
						_ucQMSItem.id_phongkham.ToString()
					}));
					DataTable dtSTTKhamItem = this.dtSttKham.Clone();
					if (arrDr.Length > 0)
					{
						dtSTTKhamItem = arrDr.CopyToDataTable<DataRow>();
					}
					_ucQMSItem.Init(dtSTTKhamItem);
					this.flowLayoutPanel1.Controls.Add(_ucQMSItem);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00008EBC File Offset: 0x000070BC
		private void _ucQMSItem__OnCreatedQMSNumber(string MaxNumber)
		{
			DataTable dtSttKham = SPs.QmsLayMaxSTTKham(new int?(this.id_khoakcb), new int?(-1)).GetDataSet().Tables[0];
			int soluotkham = Utility.Int32Dbnull(dtSttKham.Compute("SUM(so_luong)", KcbDangkyKcb.Columns.IdKhoakcb + "=" + this.id_khoakcb.ToString()), 0);
			string svalue;
			if (soluotkham < 10)
			{
				svalue = Utility.FormatNumberToString(soluotkham, "00");
			}
			else
			{
				svalue = soluotkham.ToString();
			}
			UIAction.SetText(this.lblTotal, svalue);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00008F58 File Offset: 0x00007158
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00008F90 File Offset: 0x00007190
		private void InitializeComponent()
		{
			this.panel1 = new Panel();
			this.panel3 = new Panel();
			this.lblTotal = new Label();
			this.label1 = new Label();
			this.panel2 = new Panel();
			this.flowLayoutPanel1 = new FlowLayoutPanel();
			this.panel1.SuspendLayout();
			this.panel3.SuspendLayout();
			this.panel2.SuspendLayout();
			base.SuspendLayout();
			this.panel1.Controls.Add(this.panel3);
			this.panel1.Dock = DockStyle.Right;
			this.panel1.Location = new Point(647, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new Size(377, 768);
			this.panel1.TabIndex = 0;
			this.panel3.Controls.Add(this.lblTotal);
			this.panel3.Controls.Add(this.label1);
			this.panel3.Dock = DockStyle.Top;
			this.panel3.Location = new Point(0, 0);
			this.panel3.Name = "panel3";
			this.panel3.Size = new Size(377, 212);
			this.panel3.TabIndex = 0;
			this.lblTotal.BackColor = Color.White;
			this.lblTotal.BorderStyle = BorderStyle.FixedSingle;
			this.lblTotal.Dock = DockStyle.Fill;
			this.lblTotal.Font = new Font("Arial", 100f, FontStyle.Bold);
			this.lblTotal.Location = new Point(0, 35);
			this.lblTotal.Name = "lblTotal";
			this.lblTotal.Size = new Size(377, 177);
			this.lblTotal.TabIndex = 32;
			this.lblTotal.Text = "1000";
			this.lblTotal.TextAlign = ContentAlignment.MiddleCenter;
			this.label1.BackColor = Color.FromArgb(192, 192, 255);
			this.label1.Dock = DockStyle.Top;
			this.label1.Font = new Font("Arial", 20.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.label1.ForeColor = SystemColors.ControlText;
			this.label1.Location = new Point(0, 0);
			this.label1.Name = "label1";
			this.label1.Size = new Size(377, 35);
			this.label1.TabIndex = 0;
			this.label1.Text = "Tổng số";
			this.label1.TextAlign = ContentAlignment.TopCenter;
			this.panel2.Controls.Add(this.flowLayoutPanel1);
			this.panel2.Dock = DockStyle.Fill;
			this.panel2.Location = new Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new Size(647, 768);
			this.panel2.TabIndex = 1;
			this.flowLayoutPanel1.Dock = DockStyle.Fill;
			this.flowLayoutPanel1.Location = new Point(0, 0);
			this.flowLayoutPanel1.Name = "flowLayoutPanel1";
			this.flowLayoutPanel1.Size = new Size(647, 768);
			this.flowLayoutPanel1.TabIndex = 0;
			base.AutoScaleMode = AutoScaleMode.None;
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.panel1);
			base.Name = "ucQMS";
			base.Size = new Size(1024, 768);
			this.panel1.ResumeLayout(false);
			this.panel3.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0400004F RID: 79
		private QMSProperties _QMSProperties;

		// Token: 0x04000050 RID: 80
		private int id_khoakcb = -1;

		// Token: 0x04000051 RID: 81
		private string ma_doituong_kcb = "ALL";

		// Token: 0x04000052 RID: 82
		private DataTable dtBuongkham = null;

		// Token: 0x04000053 RID: 83
		private DataTable dtSttKham = null;

		// Token: 0x04000054 RID: 84
		private IContainer components = null;

		// Token: 0x04000055 RID: 85
		private Panel panel1;

		// Token: 0x04000056 RID: 86
		private Panel panel2;

		// Token: 0x04000057 RID: 87
		private FlowLayoutPanel flowLayoutPanel1;

		// Token: 0x04000058 RID: 88
		private Panel panel3;

		// Token: 0x04000059 RID: 89
		private Label lblTotal;

		// Token: 0x0400005A RID: 90
		private Label label1;
	}
}
