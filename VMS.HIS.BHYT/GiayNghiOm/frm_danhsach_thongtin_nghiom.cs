using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI;
using VMS.HIS.BHYT.Class;
using VNS.HIS.DAL;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VMS.HIS.BHYT.GiayNghiOm
{
	// Token: 0x0200000A RID: 10
	public partial class frm_danhsach_thongtin_nghiom : Form
	{
		// Token: 0x0600005C RID: 92 RVA: 0x00013A34 File Offset: 0x00011C34
		public frm_danhsach_thongtin_nghiom()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00013B2C File Offset: 0x00011D2C
		private void frm_danhsach_thongtin_nghiom_Load(object sender, EventArgs e)
		{
			try
			{
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
				this.m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("ALL", 0);
				DataBinding.BindDataCombobox(this.cboKhoa, this.m_dtKhoathucHien, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
				EnumerableRowCollection<DataRow> source = from khoa in this.m_dtKhoathucHien.AsEnumerable()
				where Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) == globalVariables.MA_KHOA_THIEN
				select khoa;
				if (source.Count<DataRow>() > 0)
				{
					this.cboKhoa.SelectedValue = globalVariables.MA_KHOA_THIEN;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi load chức năng!", ex);
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00013C08 File Offset: 0x00011E08
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00013C3C File Offset: 0x00011E3C
		private void frm_danhsach_thongtin_nghiom_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdInPhieuXN.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.cmdExportToExcel.PerformClick();
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00013CA1 File Offset: 0x00011EA1
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00013CAC File Offset: 0x00011EAC
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				ExcelUtlity.ExportGridEx(this.grdList);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00013CF8 File Offset: 0x00011EF8
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			int trangThai = this.radcapphat.Checked ? 1 : 0;
			DataTable dataTable = this._nghiOm.BaoCaoDanhSachNghiOm(this.dtFromDate.Value, this.dtToDate.Value, globalVariables.MA_KHOA_THIEN, trangThai);
			this.grdList.DataSource = dataTable;
			THU_VIEN_CHUNG.CreateXML(dataTable, "baocao_danhsach_nghiom.xml");
			if (dataTable.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không có dữ liệu để báo cáo", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				string condition = string.Format("Từ ngày {0} đến ngày {1} - Loại báo cáo {2}", this.dtFromDate.Value.ToString("dd/MM/yyyy"), this.dtToDate.Value.ToString("dd/MM/yyyy"), this.radcapphat.Checked ? this.radcapphat.Text : this.radhuy.Text);
				this._nghiOm.InBaoCaoNghiOm(dataTable, "DANH SÁCH NGHỈ ỐM", condition);
			}
		}

		// Token: 0x04000093 RID: 147
		private readonly string thamso = "";

		// Token: 0x04000094 RID: 148
		public DataTable _dtData = new DataTable();

		// Token: 0x04000095 RID: 149
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();

		// Token: 0x04000096 RID: 150
		private bool m_blnhasLoaded = false;

		// Token: 0x04000097 RID: 151
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x04000098 RID: 152
		private string reportname = "";

		// Token: 0x04000099 RID: 153
		private string tieude = "";

		// Token: 0x0400009A RID: 154
		private decimal tong_tien = 0m;

		// Token: 0x0400009B RID: 155
		private NghiOm _nghiOm = new NghiOm();
	}
}
