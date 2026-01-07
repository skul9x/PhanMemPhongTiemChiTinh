using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.GridEX.Export;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x02000126 RID: 294
	public partial class frm_DanhSach_Phoi_BHYT : Form
	{
		// Token: 0x06001F46 RID: 8006 RVA: 0x003D3DA0 File Offset: 0x003D1FA0
		public frm_DanhSach_Phoi_BHYT()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.dtToDate.Value = (this.dtFromDate.Value = globalVariables.SysDate);
			this.txtMaLanKham.LostFocus += this.txtMaLanKham_LostFocus;
			this.txtMaLanKham.KeyDown += this.txtMaLanKham_KeyDown;
			Utility.VisiableGridEx(this.grdList, KcbPhieuDct.Columns.IdPhieuDct, globalVariables.IsAdmin);
		}

		// Token: 0x06001F47 RID: 8007 RVA: 0x003D3E44 File Offset: 0x003D2044
		private void txtMaLanKham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.MalanKam = Utility.sDbnull(this.txtMaLanKham.Text.Trim());
				if (!string.IsNullOrEmpty(this.MalanKam) && this.txtMaLanKham.Text.Length < 8)
				{
					this.MalanKam = Utility.GetYY(globalVariables.SysDate) + Utility.FormatNumberToString(Utility.Int32Dbnull(this.txtMaLanKham.Text, 0), "000000");
					this.txtMaLanKham.Text = this.MalanKam;
					this.txtMaLanKham.Select(this.txtMaLanKham.Text.Length, this.txtMaLanKham.Text.Length);
				}
				if (!string.IsNullOrEmpty(this.txtMaLanKham.Text))
				{
					this.cmdTimKiem.PerformClick();
				}
			}
		}

		// Token: 0x06001F48 RID: 8008 RVA: 0x003D3F48 File Offset: 0x003D2148
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06001F49 RID: 8009 RVA: 0x003D3F7C File Offset: 0x003D217C
		private void frm_DanhSach_Phoi_BHYT_Load(object sender, EventArgs e)
		{
			this.ModifyCommand();
			this.txtMaLanKham.Focus();
			this.txtMaLanKham.SelectAll();
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06001F4A RID: 8010 RVA: 0x003D3FA0 File Offset: 0x003D21A0
		// (set) Token: 0x06001F4B RID: 8011 RVA: 0x003D3FB7 File Offset: 0x003D21B7
		private string MalanKam { get; set; }

		// Token: 0x06001F4C RID: 8012 RVA: 0x003D3FC0 File Offset: 0x003D21C0
		private void txtMaLanKham_LostFocus(object sender, EventArgs eventArgs)
		{
			try
			{
				this.MalanKam = Utility.sDbnull(this.txtMaLanKham.Text.Trim());
				if (!string.IsNullOrEmpty(this.MalanKam) && this.txtMaLanKham.Text.Length < 8)
				{
					this.MalanKam = Utility.GetYY(globalVariables.SysDate) + Utility.FormatNumberToString(Utility.Int32Dbnull(this.txtMaLanKham.Text, 0), "000000");
					this.txtMaLanKham.Text = this.MalanKam;
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001F4D RID: 8013 RVA: 0x003D407C File Offset: 0x003D227C
		private void cmdTimKiem_Click(object sender, EventArgs e)
		{
			this.TimKiemThongTin();
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x003D4088 File Offset: 0x003D2288
		public static StoredProcedure BhytDanhsachInphoiBaohiem(DateTime? FromDate, DateTime? ToDate, int? IsKetThuc, string MaLanKham, int? KieuThanhToan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("BHYT_DANHSACH_INPHOI_BAOHIEM", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@IsKetThuc", IsKetThuc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MaLanKham", MaLanKham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@KieuThanhToan", KieuThanhToan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x003D417C File Offset: 0x003D237C
		private void TimKiemThongTin()
		{
			this.m_dtTimKiem = frm_DanhSach_Phoi_BHYT.BhytDanhsachInphoiBaohiem(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), new int?(this.chkChuaKetThuc.Checked ? 0 : -1), this.txtMaLanKham.Text, new int?(this.radNgoaiTru.Checked ? 0 : 1)).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtTimKiem, true, true, "1=1", "");
			Utility.SetGridEXSortKey(this.grdList, KcbPhieuDct.Columns.IdPhieuDct, Janus.Windows.GridEX.SortOrder.Ascending);
			this.b_Hasloaded = true;
			this.ModifyCommand();
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x003D42B4 File Offset: 0x003D24B4
		private void ModifyCommand()
		{
			if (this.b_Hasloaded)
			{
				EnumerableRowCollection<DataRow> source = from daketthuc in this.m_dtTimKiem.AsEnumerable()
				where Utility.Int32Dbnull(daketthuc["Is_ketThuc"]) == 1
				select daketthuc;
				EnumerableRowCollection<DataRow> source2 = from chuaketthuc in this.m_dtTimKiem.AsEnumerable()
				where Utility.Int32Dbnull(chuaketthuc["Is_ketThuc"]) == 0
				select chuaketthuc;
				Utility.SetMsg(this.lblDaKetThuc, string.Format("Đã kết thúc: {0} ", source.Count<DataRow>()), true);
				Utility.SetMsg(this.lblChuaKetThuc, string.Format("Chưa kết thúc: {0}", source2.Count<DataRow>()), true);
			}
			this.cmdXuatExcel.Enabled = (this.grdList.RowCount > 0);
		}

		// Token: 0x06001F51 RID: 8017 RVA: 0x003D4394 File Offset: 0x003D2594
		private void cmdXuatExcel_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.grdList.RowCount <= 0)
				{
					Utility.ShowMsg("Không có dữ liệu", "Thông báo");
					this.grdList.Focus();
				}
				else
				{
					this.saveFileDialog1.Filter = "Excel File(*.xls)|*.xls";
					this.saveFileDialog1.FileName = string.Format("{0}.xls", "DanhSachInPhoiBHYT");
					if (this.saveFileDialog1.ShowDialog() == DialogResult.OK)
					{
						string fileName = this.saveFileDialog1.FileName;
						FileStream fileStream = new FileStream(fileName, FileMode.Create);
						fileStream.CanWrite.CompareTo(true);
						fileStream.CanRead.CompareTo(true);
						this.gridEXExporter1.Export(fileStream);
						fileStream.Dispose();
					}
					this.saveFileDialog1.Dispose();
					this.saveFileDialog1.Reset();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001F52 RID: 8018 RVA: 0x003D4498 File Offset: 0x003D2698
		private void chkChuaKetThuc_CheckedChanged(object sender, EventArgs e)
		{
			this.TimKiemThongTin();
		}

		// Token: 0x06001F53 RID: 8019 RVA: 0x003D44A4 File Offset: 0x003D26A4
		private void frm_DanhSach_Phoi_BHYT_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F3)
			{
				this.cmdTimKiem.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (e.KeyCode == Keys.F2)
			{
				this.txtMaLanKham.Focus();
				this.txtMaLanKham.SelectAll();
			}
		}

		// Token: 0x06001F54 RID: 8020 RVA: 0x003D4514 File Offset: 0x003D2714
		private void txtMaLanKham_TextChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.txtMaLanKham.Text))
			{
				this.chkByDate.Checked = false;
			}
		}

		// Token: 0x040032ED RID: 13037
		private DataTable m_dtTimKiem = new DataTable();

		// Token: 0x040032EE RID: 13038
		private bool b_Hasloaded = false;
	}
}
