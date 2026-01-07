using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using C1.C1Excel;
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
	// Token: 0x0200004E RID: 78
	public partial class frm_baocaothanhtoanchitiet : Form
	{
		// Token: 0x06000516 RID: 1302 RVA: 0x000AB8A4 File Offset: 0x000A9AA4
		public frm_baocaothanhtoanchitiet(string args)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.args = args;
			this.Initevents();
			this.cmdExit.Click += this.cmdExit_Click;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x000AB9A0 File Offset: 0x000A9BA0
		public frm_baocaothanhtoanchitiet()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.cmdExit.Click += this.cmdExit_Click;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x000ABA94 File Offset: 0x000A9C94
		private void Initevents()
		{
			this.cmdExportToExcel.Click += this.cmdExportToExcel_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_baocaothanhtoanchitiet_Load;
			this.cbokhoa.SelectedIndexChanged += this.cbokhoa_SelectedIndexChanged;
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x000ABB15 File Offset: 0x000A9D15
		private void cbokhoa_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x000ABB18 File Offset: 0x000A9D18
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x000ABB50 File Offset: 0x000A9D50
		private void frm_baocaothanhtoanchitiet_Load(object sender, EventArgs e)
		{
			try
			{
				DataTable dataTable = new Select().From(VDmucDichvucl.Schema).ExecuteDataSet().Tables[0];
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
				this.m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				DataBinding.BindDataCombobox(this.cbokhoa, this.m_dtKhoathucHien, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
				EnumerableRowCollection<DataRow> source = from khoa in this.m_dtKhoathucHien.AsEnumerable()
				where Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) == globalVariables.MA_KHOA_THIEN
				select khoa;
				if (source.Count<DataRow>() > 0)
				{
					this.cbokhoa.SelectedValue = globalVariables.MA_KHOA_THIEN;
				}
				DataTable dataTable2 = new Select().From(DmucDichvuclsChitiet.Schema).Where(DmucDichvuclsChitiet.Columns.TrangThai).IsEqualTo(1).ExecuteDataSet().Tables[0];
				this.txtchitietdichvu.Init(dataTable2, new List<string>
				{
					DmucDichvuclsChitiet.Columns.IdChitietdichvu,
					DmucDichvuclsChitiet.Columns.MaChitietdichvu,
					DmucDichvuclsChitiet.Columns.TenChitietdichvu
				});
				this.txtchitietdichvu.SetId(-1);
				DataTable dataTable3 = THU_VIEN_CHUNG.LaydanhsachBacsi(-1, -1);
				this.m_blnhasLoaded = true;
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi load chức năng!", ex);
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x000ABCF0 File Offset: 0x000A9EF0
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			try
			{
				this.dataSet = SPs.BaocaoThanhtoanChitiet(new DateTime?(this.dtFromDate.Value), new DateTime?(this.dtToDate.Value), this.args, new int?((int)Utility.Int16Dbnull(this.cboDoituongKCB.SelectedValue)), "").GetDataSet();
				this._reportTable = this.dataSet.Tables[0];
				this.dtChitiet = this.dataSet.Tables[1];
				THU_VIEN_CHUNG.CreateXML(this._reportTable, "baocao_thanhtoan_chitiet.XML");
				if (this._reportTable.Rows.Count > 0)
				{
					Utility.SetDataSourceForDataGridEx(this.grdList, this._reportTable, false, true, "1=1", "");
					this.cmdExportToExcel.PerformClick();
				}
				else
				{
					Utility.ShowMsg("Không có dữ liệu tìm kiếm");
					this.grdList.DataSource = null;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi in báo cáo", ex);
			}
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x000ABE18 File Offset: 0x000AA018
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.UpdateLogotoDatatable(ref this._reportTable);
				string text = "baocao_thanhtoan_chitiet";
				string pathExcel = Utility.GetPathExcel(text);
				C1XLBook c1XLBook = new C1XLBook();
				c1XLBook.Load(pathExcel);
				c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
				XLSheet xlsheet = c1XLBook.Sheets[0];
				DataTable reportTable = this._reportTable;
				int num = 1;
				int num2 = 0;
				for (int i = 0; i < reportTable.Rows.Count; i++)
				{
					xlsheet[num, num2].SetValue(Convert.ToInt32(i + 1), HamDungChung.styleDecimalAllBorder(c1XLBook));
					xlsheet[num, num2 + 1].SetValue(Convert.ToString(reportTable.Rows[i]["ma_luotkham"]), HamDungChung.styleStringCenter(c1XLBook));
					xlsheet[num, num2 + 2].SetValue(Convert.ToString(reportTable.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(c1XLBook));
					xlsheet[num, num2 + 3].SetValue(Convert.ToString(reportTable.Rows[i]["TenNguoiMua"]), HamDungChung.styleStringLeft(c1XLBook));
					xlsheet[num, num2 + 4].SetValue(Convert.ToString(reportTable.Rows[i]["MaSoThue"]), HamDungChung.styleStringLeft(c1XLBook));
					xlsheet[num, num2 + 5].SetValue(Convert.ToString(reportTable.Rows[i]["dia_chi"]), HamDungChung.styleStringLeft(c1XLBook));
					xlsheet[num, num2 + 6].SetValue(Convert.ToString(reportTable.Rows[i]["dien_thoai"]), HamDungChung.styleStringLeft(c1XLBook));
					xlsheet[num, num2 + 7].SetValue(Convert.ToString(reportTable.Rows[i]["SoTaiKhoan"]), HamDungChung.styleStringLeft(c1XLBook));
					xlsheet[num, num2 + 8].SetValue(Convert.ToString(reportTable.Rows[i]["NganHang"]), HamDungChung.styleStringLeft(c1XLBook));
					xlsheet[num, num2 + 9].SetValue(Convert.ToString(reportTable.Rows[i]["HinhThucTT"]), HamDungChung.styleStringLeft(c1XLBook));
					long num3 = Utility.Int64Dbnull(reportTable.Rows[i]["id_thanhtoan"]);
					int num4 = num;
					DataRow[] source = this.dtChitiet.Select(" id_thanhtoan = " + num3 + " ");
					if (source.Any<DataRow>())
					{
						DataTable dataTable = source.CopyToDataTable<DataRow>();
						for (int j = 0; j < dataTable.Rows.Count; j++)
						{
							if (j == 0)
							{
								xlsheet[num4, num2 + 10].SetValue(Convert.ToString(dataTable.Rows[j]["MaSanPham"]), HamDungChung.styleStringLeft(c1XLBook));
								xlsheet[num4, num2 + 11].SetValue(Convert.ToString(dataTable.Rows[j]["SanPham"]), HamDungChung.styleStringLeft(c1XLBook));
								xlsheet[num4, num2 + 12].SetValue(Convert.ToString(dataTable.Rows[j]["DonViTinh"]), HamDungChung.styleStringLeft(c1XLBook));
								xlsheet[num4, num2 + 13].SetValue(Convert.ToDecimal(dataTable.Rows[j]["SoLuong"]), HamDungChung.styleDecimalAllBorder(c1XLBook));
								xlsheet[num4, num2 + 14].SetValue(Convert.ToDecimal(dataTable.Rows[j]["DonGia"]), HamDungChung.styleDecimalAllBorder(c1XLBook));
								xlsheet[num4, num2 + 15].SetValue(Convert.ToDecimal(dataTable.Rows[j]["ThanhTien"]), HamDungChung.styleDecimalAllBorder(c1XLBook));
							}
							else
							{
								xlsheet[num4, num2].SetValue(Convert.ToString(""), HamDungChung.styleStringCenter(c1XLBook));
								xlsheet[num4, num2 + 1].SetValue(Convert.ToString(""), HamDungChung.styleStringCenter(c1XLBook));
								xlsheet[num4, num2 + 2].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(c1XLBook));
								xlsheet[num4, num2 + 3].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(c1XLBook));
								xlsheet[num4, num2 + 4].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(c1XLBook));
								xlsheet[num4, num2 + 5].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(c1XLBook));
								xlsheet[num4, num2 + 6].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(c1XLBook));
								xlsheet[num4, num2 + 7].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(c1XLBook));
								xlsheet[num4, num2 + 8].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(c1XLBook));
								xlsheet[num4, num2 + 9].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(c1XLBook));
								xlsheet[num4, num2 + 10].SetValue(Convert.ToString(dataTable.Rows[j]["MaSanPham"]), HamDungChung.styleStringLeft(c1XLBook));
								xlsheet[num4, num2 + 11].SetValue(Convert.ToString(dataTable.Rows[j]["SanPham"]), HamDungChung.styleStringLeft(c1XLBook));
								xlsheet[num4, num2 + 12].SetValue(Convert.ToString(dataTable.Rows[j]["DonViTinh"]), HamDungChung.styleStringLeft(c1XLBook));
								xlsheet[num4, num2 + 13].SetValue(Convert.ToDecimal(dataTable.Rows[j]["SoLuong"]), HamDungChung.styleDecimalAllBorder(c1XLBook));
								xlsheet[num4, num2 + 14].SetValue(Convert.ToDecimal(dataTable.Rows[j]["DonGia"]), HamDungChung.styleDecimalAllBorder(c1XLBook));
								xlsheet[num4, num2 + 15].SetValue(Convert.ToDecimal(dataTable.Rows[j]["ThanhTien"]), HamDungChung.styleDecimalAllBorder(c1XLBook));
								xlsheet[num4, num2 + 16].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(c1XLBook));
								xlsheet[num4, num2 + 17].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(c1XLBook));
								xlsheet[num4, num2 + 18].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(c1XLBook));
								xlsheet[num4, num2 + 19].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(c1XLBook));
								xlsheet[num4, num2 + 20].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(c1XLBook));
							}
							num4++;
						}
					}
					xlsheet[num, num2 + 16].SetValue(Convert.ToDecimal(reportTable.Rows[i]["TongTienSanPham"]), HamDungChung.styleDecimalAllBorder(c1XLBook));
					xlsheet[num, num2 + 17].SetValue(Convert.ToDecimal(reportTable.Rows[i]["BnThanhToan"]), HamDungChung.styleDecimalAllBorder(c1XLBook));
					xlsheet[num, num2 + 18].SetValue(Convert.ToDecimal(reportTable.Rows[i]["BHYTThanhToan"]), HamDungChung.styleDecimalAllBorder(c1XLBook));
					xlsheet[num, num2 + 19].SetValue(Convert.ToDecimal(reportTable.Rows[i]["BnTamUng"]), HamDungChung.styleDecimalAllBorder(c1XLBook));
					xlsheet[num, num2 + 20].SetValue(Convert.ToDecimal(reportTable.Rows[i]["TienHoanLai"]), HamDungChung.styleDecimalAllBorder(c1XLBook));
					num = num4;
				}
				string text2 = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
				string path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
				if (!Directory.Exists(path))
				{
					Directory.CreateDirectory(path);
				}
				c1XLBook.Save(string.Concat(new string[]
				{
					AppDomain.CurrentDomain.BaseDirectory,
					"\\TemplateExcel\\ExportExcel\\",
					text,
					text2,
					".xls"
				}));
				Process.Start(new ProcessStartInfo(string.Concat(new string[]
				{
					AppDomain.CurrentDomain.BaseDirectory,
					"\\TemplateExcel\\ExportExcel\\",
					text,
					text2,
					".xls"
				})));
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x000AC838 File Offset: 0x000AAA38
		private void cmdPrint_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x040008CC RID: 2252
		private readonly string args = "";

		// Token: 0x040008CD RID: 2253
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();

		// Token: 0x040008CE RID: 2254
		public DataTable _reportTable = new DataTable();

		// Token: 0x040008CF RID: 2255
		private DataSet dataSet = new DataSet();

		// Token: 0x040008D0 RID: 2256
		private DataTable dtChitiet = new DataTable();

		// Token: 0x040008D1 RID: 2257
		private bool m_blnhasLoaded;

		// Token: 0x040008D2 RID: 2258
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x040008D3 RID: 2259
		private string reportname = "";

		// Token: 0x040008D4 RID: 2260
		private string tieude = "";

		// Token: 0x040008D5 RID: 2261
		private int _iddichvuchitiet = 0;

		// Token: 0x040008D6 RID: 2262
		private string _mabschidinh = "-1";

		// Token: 0x040008D7 RID: 2263
		private decimal tong_tien;
	}
}
