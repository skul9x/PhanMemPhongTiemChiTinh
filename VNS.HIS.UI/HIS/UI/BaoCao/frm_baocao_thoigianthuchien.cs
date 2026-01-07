using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.Baocao
{
	// Token: 0x02000051 RID: 81
	public partial class frm_baocao_thoigianthuchien : Form
	{
		// Token: 0x06000539 RID: 1337 RVA: 0x000B222C File Offset: 0x000B042C
		public frm_baocao_thoigianthuchien(string sThamSo)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.thamso = sThamSo;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x000B22FC File Offset: 0x000B04FC
		private void Initevents()
		{
			base.KeyDown += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			base.Load += this.frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x000B238C File Offset: 0x000B058C
		private void frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load(object sender, EventArgs eventArgs)
		{
			try
			{
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
				this.m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				DataBinding.BindDataCombobox(this.cboKhoa, this.m_dtKhoathucHien, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
				EnumerableRowCollection<DataRow> source = from khoa in this.m_dtKhoathucHien.AsEnumerable()
				where Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) == globalVariables.MA_KHOA_THIEN
				select khoa;
				if (source.Count<DataRow>() > 0)
				{
					this.cboKhoa.SelectedValue = globalVariables.MA_KHOA_THIEN;
				}
				DataTable dataTable = new Select().From(DmucKhoaphong.Schema).ExecuteDataSet().Tables[0];
				this.txtPhongkham.Init(dataTable, new List<string>
				{
					DmucDichvuclsChitiet.Columns.IdChitietdichvu,
					DmucDichvuclsChitiet.Columns.MaChitietdichvu,
					DmucDichvuclsChitiet.Columns.TenChitietdichvu
				});
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi load chức năng!", ex);
			}
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x000B24D0 File Offset: 0x000B06D0
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x000B2504 File Offset: 0x000B0704
		private void frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x0600053E RID: 1342 RVA: 0x000B2569 File Offset: 0x000B0769
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x000B2574 File Offset: 0x000B0774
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

		// Token: 0x06000540 RID: 1344 RVA: 0x000B25C0 File Offset: 0x000B07C0
		private void cmdInPhieuXN_Click(object sender, EventArgs e)
		{
			this._dtData = SPs.SpBaoCaoThongKeThoiGianKham(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), new int?((int)Utility.Int16Dbnull(this.cboDoituongKCB.SelectedValue, -1)), new int?((int)Utility.Int16Dbnull(this.txtPhongkham.MyID, -1)), this.thamso).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdList, this._dtData, false, true, "1=1", "");
			THU_VIEN_CHUNG.CreateXML(this._dtData, "baocao_thongke_danhsach_benhnhan.XML");
			if (this._dtData.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo theo điều kiện bạn chọn", "Thông báo", MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x000B26A0 File Offset: 0x000B08A0
		private void cboKhoa_ThucHien_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x000B26A3 File Offset: 0x000B08A3
		private void label4_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x000B26A6 File Offset: 0x000B08A6
		private void txtNhanvientiepdon_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x000B26A9 File Offset: 0x000B08A9
		private void txtLoaikham_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x04000926 RID: 2342
		private readonly string thamso = "";

		// Token: 0x04000927 RID: 2343
		public DataTable _dtData = new DataTable();

		// Token: 0x04000928 RID: 2344
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();

		// Token: 0x04000929 RID: 2345
		private bool m_blnhasLoaded = false;

		// Token: 0x0400092A RID: 2346
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x0400092B RID: 2347
		private string reportname = "";

		// Token: 0x0400092C RID: 2348
		private string tieude = "";

		// Token: 0x0400092D RID: 2349
		private decimal tong_tien = 0m;
	}
}
