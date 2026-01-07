using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung
{
	// Token: 0x02000081 RID: 129
	public partial class frm_LogInfo : Form
	{
		// Token: 0x060008E8 RID: 2280 RVA: 0x00124C82 File Offset: 0x00122E82
		public frm_LogInfo()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x00124CA4 File Offset: 0x00122EA4
		private void LaydanhsachNhanvien()
		{
			try
			{
				DataTable dataTable = THU_VIEN_CHUNG.LaydanhsachBacsi(-1, -1);
				this.txtNhanvien.Init(dataTable, new List<string>
				{
					DmucNhanvien.Columns.IdNhanvien,
					DmucNhanvien.Columns.MaNhanvien,
					DmucNhanvien.Columns.TenNhanvien
				});
				if (globalVariables.gv_intIDNhanvien <= 0)
				{
					this.txtNhanvien.SetId(-1);
				}
				else
				{
					this.txtNhanvien.SetId(globalVariables.gv_intIDNhanvien);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x00124D5C File Offset: 0x00122F5C
		private void frm_LogInfo_Load(object sender, EventArgs e)
		{
			try
			{
				this.LaydanhsachNhanvien();
				this.dtpFromDate.Value = DateTime.Now;
				this.dtpToDate.Value = DateTime.Now;
				this.cboLogAction.SelectedIndex = 0;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x00124DD0 File Offset: 0x00122FD0
		private void cmdSearchLog_Click(object sender, EventArgs e)
		{
			try
			{
				this.grdLogInfomation.DataSource = null;
				DataTable dataTable = SPs.SpGetTLogInfomation(new DateTime?(this.dtpFromDate.Value), new DateTime?(this.dtpToDate.Value), new int?(Utility.Int32Dbnull(this.cboLogAction.SelectedValue, -1)), Utility.sDbnull(this.txtNhanvien.MyCode, "-1")).GetDataSet().Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					this.grdLogInfomation.DataSource = dataTable;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				GC.Collect();
			}
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x00124EC0 File Offset: 0x001230C0
		private void frm_LogInfo_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F3)
			{
				this.cmdSearchLog.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdViewLog.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x00124F25 File Offset: 0x00123125
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x00124F2F File Offset: 0x0012312F
		private void cmdViewLog_Click(object sender, EventArgs e)
		{
			ExcelUtlity.ExportGridEx(this.grdLogInfomation);
		}
	}
}
