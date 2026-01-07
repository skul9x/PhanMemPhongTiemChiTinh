using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Baocao.ThongKe
{
	// Token: 0x0200004C RID: 76
	public partial class FrmTraCuuDanhSachBenhNhanSuDungThuoc : Form
	{
		// Token: 0x06000501 RID: 1281 RVA: 0x000A7DED File Offset: 0x000A5FED
		public FrmTraCuuDanhSachBenhNhanSuDungThuoc()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x000A7E18 File Offset: 0x000A6018
		private void AutocompleteThuoc()
		{
			try
			{
				DataTable dataTable = CommonLoadDuoc.LayThongTinThuoc(this.KieuThuocVt);
				if (dataTable == null)
				{
					this.txtthuoc.dtData = null;
				}
				else
				{
					this.txtthuoc.dtData = dataTable;
					this.txtthuoc.ChangeDataSource();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Loi: " + ex.Message);
			}
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x000A7E98 File Offset: 0x000A6098
		private void FrmTraCuuDanhSachBenhNhanSuDungThuoc_Load(object sender, EventArgs e)
		{
			DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng", true);
			this.AutocompleteThuoc();
			this.grdResult.DataSource = null;
			this.dtFromDate.Value = globalVariables.SysDate;
			this.dtToDate.Value = globalVariables.SysDate;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x000A7EFD File Offset: 0x000A60FD
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			ExcelUtlity.ExportGridEx(this.grdResult);
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x000A7F0C File Offset: 0x000A610C
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Dispose();
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x000A7F18 File Offset: 0x000A6118
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			try
			{
				DataTable dataTable = SPs.ThuocTracuuDanhsachsudung(new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), new int?(Utility.Int32Dbnull(this.cboDoituongKCB.SelectedValue, -1)), new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value)).GetDataSet().Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					this.grdResult.DataSource = dataTable;
					this.cmdExportToExcel.Enabled = true;
				}
				else
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu");
					this.grdResult.DataSource = null;
					this.cmdExportToExcel.Enabled = false;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Loi:" + ex.Message);
				throw;
			}
		}

		// Token: 0x0400089D RID: 2205
		public string KieuThuocVt = "THUOC";
	}
}
