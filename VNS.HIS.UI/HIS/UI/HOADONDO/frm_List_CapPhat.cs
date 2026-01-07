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
	// Token: 0x020000BB RID: 187
	public partial class frm_List_CapPhat : Form
	{
		// Token: 0x06000F8F RID: 3983 RVA: 0x001E5144 File Offset: 0x001E3344
		public frm_List_CapPhat()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x001E5164 File Offset: 0x001E3364
		private void frm_Log_RedInvoice_Load(object sender, EventArgs e)
		{
			try
			{
				this.LoadTrang_Thai();
				this.Load_NVien();
				this.cmdSearch.PerformClick();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				base.Close();
			}
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x001E51BC File Offset: 0x001E33BC
		private void LoadTrang_Thai()
		{
			DataTable dataTable = new Select(new string[]
			{
				"*"
			}).From(HoadonTrangthai.Schema).Where(HoadonTrangthai.Columns.MessageType).IsEqualTo("CapPhatHD").OrderAsc(new string[]
			{
				HoadonTrangthai.Columns.MessageOrder
			}).ExecuteDataSet().Tables[0];
			DataBinding.BindDataCombobox(this.cboTrang_Thai, dataTable, HoadonTrangthai.Columns.MessageId, HoadonTrangthai.Columns.MessageName, "Chọn", true);
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x001E5240 File Offset: 0x001E3440
		private void Load_NVien()
		{
			DataTable dataTable = new Select(new string[]
			{
				SysUser.Columns.PkSuid,
				"(PK_sUID + isnull(' - ' + sFullName,'')) as User_Info"
			}).From(SysUser.Schema).ExecuteDataSet().Tables[0];
			DataBinding.BindDataCombobox(this.cboStaff, dataTable, SysUser.Columns.PkSuid, "User_Info", "Chọn", true);
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x001E52A4 File Offset: 0x001E34A4
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			try
			{
				this.dtCapPhat = SPs.HoadonLaydanhsachHoadonCapphat(Utility.sDbnull(this.txtSerie_Dau.Text, "NONE"), Utility.sDbnull(this.txtSerie_Cuoi.Text, "NONE"), new bool?(this.chkFromDate.Checked), new DateTime?(this.dtpFromDate.Value.Date), new DateTime?(this.dtpToDate.Value.Date.AddDays(1.0).AddMilliseconds(-1.0)), Utility.sDbnull(this.cboStaff.SelectedValue), new short?(Utility.Int16Dbnull(this.cboTrang_Thai.SelectedValue))).GetDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grdCapPhat, this.dtCapPhat, true, true, "", "", true);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x001E53C4 File Offset: 0x001E35C4
		private void frm_Log_RedInvoice_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Control)
			{
				Keys keyCode = e.KeyCode;
				if (keyCode != Keys.P)
				{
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

		// Token: 0x06000F95 RID: 3989 RVA: 0x001E540D File Offset: 0x001E360D
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Dispose();
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x001E5418 File Offset: 0x001E3618
		private void grdCapPhat_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.grdCapPhat.CurrentRow != null)
				{
					DataTable dataSource = new Select(new string[]
					{
						"*, (Select top 1 lm.Message_Name from L_Message lm where lm.Message_Type = 'TrangThaiInHD' and  lm.Message_ID = TRANG_THAI) as Trang_Thai_Message,(Select top 1 lm.Message_Name from L_Message lm where lm.Message_Type = 'LyDoInHD' and  lm.Message_ID = MA_LDO) as Lydo_Message,(Select top 1 tpi.ten_benhnhan from kcb_danhsach_benhnhan tpi where tpi.id_benhnhan = [HOADON_LOG].id_benhnhan) as ten_benhnhan"
					}).From(HoadonLog.Schema).Where(HoadonLog.Columns.IdCapphat).IsEqualTo(Utility.Int32Dbnull(this.grdCapPhat.GetValue(HoadonLog.Columns.IdCapphat))).OrderDesc(new string[]
					{
						HoadonLog.Columns.IdHdonLog
					}).ExecuteDataSet().Tables[0];
					Utility.SetDataSourceForDataGridEx(this.grdLog, dataSource, true, true, "", "", true);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x001E54F0 File Offset: 0x001E36F0
		private void tsmTachHDon_Click(object sender, EventArgs e)
		{
			try
			{
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình tách hóa đơn");
			}
		}

		// Token: 0x04001A3D RID: 6717
		private DataTable dtCapPhat;
	}
}
