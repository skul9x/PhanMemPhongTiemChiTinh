using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.Baocao
{
	// Token: 0x02000011 RID: 17
	public partial class frm_baocaochidinhCLS : Form
	{
		// Token: 0x060000E7 RID: 231 RVA: 0x0001655C File Offset: 0x0001475C
		public frm_baocaochidinhCLS(string args)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.args = args;
			this.Initevents();
			this.cmdExit.Click += this.cmdExit_Click;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00016644 File Offset: 0x00014844
		private void Initevents()
		{
			this.cmdExportToExcel.Click += this.cmdExportToExcel_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_baocaochidinhCLS_Load;
			base.KeyDown += this.frm_baocaochidinhCLS_KeyDown;
			this.chkChitiet.CheckedChanged += this.chkChitiet_CheckedChanged;
			this.cbokhoa.SelectedIndexChanged += this.cbokhoa_SelectedIndexChanged;
			this.ShowGrid();
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000166F7 File Offset: 0x000148F7
		private void cbokhoa_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000166FA File Offset: 0x000148FA
		private void chkChitiet_CheckedChanged(object sender, EventArgs e)
		{
			this.ShowGrid();
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00016704 File Offset: 0x00014904
		private void ShowGrid()
		{
			if (this.chkChitiet.Checked)
			{
				this.grdChitiet.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_chidinhcls_chitiet");
			}
			else
			{
				this.grdList.BringToFront();
				this.baocaO_TIEUDE1.Init("baocao_chidinhcls_tonghop");
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00016764 File Offset: 0x00014964
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0001679C File Offset: 0x0001499C
		private void frm_baocaochidinhCLS_Load(object sender, EventArgs e)
		{
			try
			{
				DataTable dropDownDataSource = new Select().From(VDmucDichvucl.Schema).ExecuteDataSet().Tables[0];
				this.cboNhomdichvuCLS.DropDownDataSource = dropDownDataSource;
				this.cboNhomdichvuCLS.DropDownDataMember = VDmucDichvucl.Columns.IdDichvu;
				this.cboNhomdichvuCLS.DropDownDisplayMember = VDmucDichvucl.Columns.TenDichvu;
				this.cboNhomdichvuCLS.DropDownValueMember = VDmucDichvucl.Columns.IdDichvu;
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.MaDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
				this.txtNhanvien.Init(CommonLoadDuoc.LAYTHONGTIN_NHANVIEN());
				this.m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				DataBinding.BindDataCombobox(this.cbokhoa, this.m_dtKhoathucHien, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
				EnumerableRowCollection<DataRow> source = from khoa in this.m_dtKhoathucHien.AsEnumerable()
				where Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) == globalVariables.MA_KHOA_THIEN
				select khoa;
				if (source.Count<DataRow>() > 0)
				{
					this.cbokhoa.SelectedValue = globalVariables.MA_KHOA_THIEN;
				}
				DataTable dataTable = new Select().From(DmucDichvuclsChitiet.Schema).Where(DmucDichvuclsChitiet.Columns.TrangThai).IsEqualTo(1).ExecuteDataSet().Tables[0];
				this.txtchitietdichvu.Init(dataTable, new List<string>
				{
					DmucDichvuclsChitiet.Columns.IdChitietdichvu,
					DmucDichvuclsChitiet.Columns.MaChitietdichvu,
					DmucDichvuclsChitiet.Columns.TenChitietdichvu
				});
				this.txtchitietdichvu.SetId(-1);
				DataTable dropDownDataSource2 = THU_VIEN_CHUNG.LaydanhsachBacsi(-1, -1);
				this.cboBacSyChiDinh.DropDownDataSource = dropDownDataSource2;
				this.cboBacSyChiDinh.DropDownDataMember = DmucNhanvien.Columns.IdNhanvien;
				this.cboBacSyChiDinh.DropDownDisplayMember = DmucNhanvien.Columns.TenNhanvien;
				this.cboBacSyChiDinh.DropDownValueMember = DmucNhanvien.Columns.IdNhanvien;
				this.m_blnhasLoaded = true;
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi load chức năng!", ex);
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00016B88 File Offset: 0x00014D88
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			try
			{
				this._mabschidinh = "-1";
				this._iddichvuchitiet = -1;
				if (!string.IsNullOrEmpty(this.cboBacSyChiDinh.Text))
				{
					string[] array = (from chk in this.cboBacSyChiDinh.CheckedValues.AsEnumerable<object>()
					let x = Utility.sDbnull(chk)
					select x).ToArray<string>();
					if (array.Count<string>() > 0)
					{
						this._mabschidinh = string.Join(",", array);
					}
				}
				string nhomdichvu = "-1";
				if (!string.IsNullOrEmpty(this.cboNhomdichvuCLS.Text) && this.cboNhomdichvuCLS.CheckedValues != null)
				{
					string[] array = (from chk in this.cboNhomdichvuCLS.CheckedValues.AsEnumerable<object>()
					let x = Utility.sDbnull(chk)
					select x).ToArray<string>();
					if (array.Count<string>() > 0)
					{
						nhomdichvu = string.Join(",", array);
					}
				}
				if (this.chkChitiet.Checked)
				{
					this._reportTable = BAOCAO_NGOAITRU.BaocaoChidinhclsChitiet(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.sDbnull(this.cboDoituongKCB.SelectedValue, -1), nhomdichvu, this.txtNhanvien.myCode, Utility.sDbnull(this.cbokhoa.SelectedValue, -1), new int?(Utility.Int32Dbnull(this.chkKieuchidinh.SelectedValue, -1)), this.args, this._mabschidinh, new int?(Utility.Int32Dbnull(this.txtchitietdichvu.MyID, -1)));
					THU_VIEN_CHUNG.CreateXML(this._reportTable, "baocao_chidinhcls_chitiet");
					Utility.SetDataSourceForDataGridEx(this.grdChitiet, this._reportTable, false, true, "1=1", "");
					GridEXColumn column = this.grdChitiet.RootTable.Columns["Thanh_Tien"];
					this.tong_tien = Utility.DecimaltoDbnull(this.grdChitiet.GetTotal(column, Janus.Windows.GridEX.AggregateFunction.Sum));
				}
				else
				{
					this._reportTable = BAOCAO_NGOAITRU.BaocaoChidinhclsTonghop(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), Utility.sDbnull(this.cboDoituongKCB.SelectedValue, -1), nhomdichvu, this.txtNhanvien.myCode, Utility.sDbnull(this.cbokhoa.SelectedValue, -1), new int?(Utility.Int32Dbnull(this.chkKieuchidinh.SelectedValue, -1)), this.args);
					THU_VIEN_CHUNG.CreateXML(this._reportTable, "baocao_chidinhcls_tonghop");
					Utility.SetDataSourceForDataGridEx(this.grdList, this._reportTable, false, true, "1=1", "");
					GridEXColumn column = this.grdList.RootTable.Columns["Thanh_Tien"];
					this.tong_tien = Utility.DecimaltoDbnull(this.grdList.GetTotal(column, Janus.Windows.GridEX.AggregateFunction.Sum));
				}
				if (this._reportTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu cho báo cáo", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					string pVal = globalVariables.gv_strTenNhanvien;
					if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
					{
						pVal = globalVariables.UserName;
					}
					string pVal2 = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Nhân viên :{3} - Khoa chỉ định :{4}  - Loại dịch vụ: {5}", new object[]
					{
						this.dtFromDate.Text,
						this.dtToDate.Text,
						(this.cboDoituongKCB.SelectedIndex > 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
						(this.txtNhanvien.myCode != "-1") ? this.txtNhanvien.Text : "Tất cả",
						(this.cbokhoa.SelectedIndex > 0) ? Utility.sDbnull(this.cbokhoa.Text) : "Tất cả",
						(this.cboNhomdichvuCLS.CheckedValues != null) ? Utility.sDbnull(this.cboNhomdichvuCLS.Text) : "Tất cả"
					});
					Utility.UpdateLogotoDatatable(ref this._reportTable);
					string text = this.chkChitiet.Checked ? "baocao_chidinhcls_chitiet" : "baocao_chidinhcls_tonghop";
					ReportDocument report = Utility.GetReport(text, ref this.tieude, ref this.reportname);
					if (report != null)
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview(this.tieude, report, true, this._reportTable.Rows.Count > 0);
						report.SetDataSource(this._reportTable);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(this.reportname);
						frmPrintPreview.mv_sReportCode = text;
						Utility.SetParameterValue(report, "StaffName", pVal);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
						Utility.SetParameterValue(report, "FromDateToDate", pVal2);
						Utility.SetParameterValue(report, "sTitleReport", this.tieude);
						Utility.SetParameterValue(report, "Tongtien_chu", new MoneyByLetter().sMoneyToLetter(this.tong_tien.ToString()));
						Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtNgayInPhieu.Value));
						Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi in báo cáo", ex);
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00017258 File Offset: 0x00015458
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.grdChitiet.RowCount <= 0)
				{
					Utility.ShowMsg("Không có dữ liệu", "Thông báo");
					this.grdChitiet.Focus();
				}
				else
				{
					this.saveFileDialog1.Filter = "Excel File(*.xls)|*.xls";
					this.saveFileDialog1.FileName = string.Format("{0}.xls", this.tieude);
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
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00017374 File Offset: 0x00015574
		private void frm_baocaochidinhCLS_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdPrint.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.cmdExportToExcel.PerformClick();
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000173D9 File Offset: 0x000155D9
		private void cmdPrint_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000173DC File Offset: 0x000155DC
		private void cmdExportToExcel_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x040000C0 RID: 192
		private readonly string args = "";

		// Token: 0x040000C1 RID: 193
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();

		// Token: 0x040000C2 RID: 194
		public DataTable _reportTable = new DataTable();

		// Token: 0x040000C3 RID: 195
		private bool m_blnhasLoaded;

		// Token: 0x040000C4 RID: 196
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x040000C5 RID: 197
		private string reportname = "";

		// Token: 0x040000C6 RID: 198
		private string tieude = "";

		// Token: 0x040000C7 RID: 199
		private int _iddichvuchitiet = 0;

		// Token: 0x040000C8 RID: 200
		private string _mabschidinh = "-1";

		// Token: 0x040000C9 RID: 201
		private decimal tong_tien;
	}
}
