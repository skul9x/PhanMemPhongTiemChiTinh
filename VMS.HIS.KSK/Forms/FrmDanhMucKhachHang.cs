using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.KSK.Forms
{
	// Token: 0x02000005 RID: 5
	public partial class FrmDanhMucKhachHang : Form
	{
		// Token: 0x0600000D RID: 13 RVA: 0x00002ACA File Offset: 0x00000CCA
		public FrmDanhMucKhachHang()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002AF8 File Offset: 0x00000CF8
		private void cmdNew_Click(object sender, EventArgs e)
		{
			new FrmThemMoiKhachHang
			{
				txtIdKhachHang = 
				{
					Text = "-1"
				},
				MEnAction = action.Insert,
				dt = this.dtDmucKhachHang
			}.ShowDialog();
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002B38 File Offset: 0x00000D38
		private void cmdEdit_Click(object sender, EventArgs e)
		{
			new FrmThemMoiKhachHang
			{
				txtIdKhachHang = 
				{
					Text = Utility.sDbnull(this.grdkhachhang.GetValue(KskDmucKhachhang.Columns.IdKhachHang), -1)
				},
				MEnAction = action.Update,
				dt = this.dtDmucKhachHang
			}.ShowDialog();
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002B8D File Offset: 0x00000D8D
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Dispose();
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002B98 File Offset: 0x00000D98
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			foreach (GridEXRow row in this.grdkhachhang.GetCheckedRows())
			{
				int idkhachhang = Utility.Int32Dbnull(row.Cells[KskDmucKhachhang.Columns.IdKhachHang].Value);
				new Delete().From(KskDmucKhachhang.Schema).Where(KskDmucKhachhang.Columns.IdKhachHang).IsEqualTo(idkhachhang).Execute();
				row.Delete();
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002C1C File Offset: 0x00000E1C
		private void FrmDanhMucKhachHang_Load(object sender, EventArgs e)
		{
			try
			{
				this.dtDmucKhachHang = new Select().From(KskDmucKhachhang.Schema).ExecuteDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grdkhachhang, this.dtDmucKhachHang, true, true, "", "SttHienThi");
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002CA0 File Offset: 0x00000EA0
		private void FrmDanhMucKhachHang_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Control && e.KeyCode == Keys.N)
			{
				this.cmdNew.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.E)
			{
				this.cmdEdit.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.D)
			{
				this.cmdDelete.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdThoat.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.dtDmucKhachHang = new Select().From(KskDmucKhachhang.Schema).ExecuteDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grdkhachhang, this.dtDmucKhachHang, true, true, "", "SttHienThi");
			}
		}

		// Token: 0x04000003 RID: 3
		private DataTable dtDmucKhachHang = new DataTable();
	}
}
