using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.HOADONDO
{
	// Token: 0x020000BD RID: 189
	public partial class frm_Log_RedInvoice : Form
	{
		// Token: 0x06000FB0 RID: 4016 RVA: 0x001E9331 File Offset: 0x001E7531
		public frm_Log_RedInvoice()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x001E9354 File Offset: 0x001E7554
		private void frm_Log_RedInvoice_Load(object sender, EventArgs e)
		{
			try
			{
				this.LoadTrang_Thai();
				this.Load_Lydo();
				this.Load_NVien();
				this.cmdSearch.PerformClick();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				base.Close();
			}
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x001E93B0 File Offset: 0x001E75B0
		private void LoadTrang_Thai()
		{
			DataTable dataTable = new Select(new string[]
			{
				"*"
			}).From(HoadonTrangthai.Schema).Where(HoadonTrangthai.Columns.MessageType).IsEqualTo("TrangThaiInHD").OrderAsc(new string[]
			{
				HoadonTrangthai.Columns.MessageOrder
			}).ExecuteDataSet().Tables[0];
			DataBinding.BindDataCombobox(this.cboTrang_Thai, dataTable, HoadonTrangthai.Columns.MessageId, HoadonTrangthai.Columns.MessageName, "Chọn", true);
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x001E9434 File Offset: 0x001E7634
		private void Load_NVien()
		{
			DataTable dataTable = new Select(new string[]
			{
				SysUser.Columns.PkSuid,
				"(PK_sUID + isnull(' - ' + sFullName,'')) as User_Info"
			}).From(SysUser.Schema).ExecuteDataSet().Tables[0];
			DataBinding.BindDataCombobox(this.cboStaff, dataTable, SysUser.Columns.PkSuid, "User_Info", "Chọn", true);
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x001E9498 File Offset: 0x001E7698
		private void Load_Lydo()
		{
			DataTable dataTable = new Select(new string[]
			{
				"*"
			}).From(HoadonTrangthai.Schema).Where(HoadonTrangthai.Columns.MessageType).IsEqualTo("LyDoInHD").OrderAsc(new string[]
			{
				HoadonTrangthai.Columns.MessageOrder
			}).ExecuteDataSet().Tables[0];
			DataBinding.BindDataCombobox(this.cbo_LyDo, dataTable, HoadonTrangthai.Columns.MessageId, HoadonTrangthai.Columns.MessageName, "Chọn", true);
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x001E951C File Offset: 0x001E771C
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			try
			{
				this.dtList = SPs.HoadonLaythongtinlogs(Utility.sDbnull(this.txtSerie_Dau.Text, "NONE"), Utility.sDbnull(this.txtSerie_Cuoi.Text, "NONE"), new bool?(this.chkFromDate.Checked), new DateTime?(this.dtpFromDate.Value.Date), new DateTime?(this.dtpToDate.Value.Date.AddDays(1.0).AddMilliseconds(-1.0)), Utility.sDbnull(this.cboStaff.SelectedValue), Utility.sDbnull(this.cbo_LyDo.SelectedValue), new short?(Utility.Int16Dbnull(this.cboTrang_Thai.SelectedValue))).GetDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grdList, this.dtList, true, true, "", "", true);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x001E964C File Offset: 0x001E784C
		private void frm_Log_RedInvoice_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Control)
			{
				Keys keyCode = e.KeyCode;
				if (keyCode == Keys.P)
				{
					this.cmdPrintInvoice.PerformClick();
				}
			}
			else
			{
				Keys keyCode = e.KeyCode;
				if (keyCode == Keys.Escape)
				{
					this.cmdThoat.PerformClick();
				}
			}
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x001E96A1 File Offset: 0x001E78A1
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Dispose();
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x001E96AC File Offset: 0x001E78AC
		private void cmdPrintInvoice_Click(object sender, EventArgs e)
		{
			try
			{
				new frm_Print_RedInvoice
				{
					payment_ID = 61,
					dtList = this.dtList
				}.ShowDialog();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x04001A90 RID: 6800
		private DataTable dtList;
	}
}
