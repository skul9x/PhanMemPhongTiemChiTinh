using System;
using System.Collections.Generic;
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
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.Baocao;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.HIS.UI.Forms.Dungchung;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x0200002A RID: 42
	public partial class frm_baocao_nhapxuaton_theoquy : Form
	{
		// Token: 0x060002A9 RID: 681 RVA: 0x00054090 File Offset: 0x00052290
		public frm_baocao_nhapxuaton_theoquy(string args)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KieuKho = args.Split(new char[]
			{
				'-'
			})[0];
			this.KIEU_THUOC_VT = args.Split(new char[]
			{
				'-'
			})[1];
			this.dtNgayIn.Value = (this.dtFromDate.Value = (this.dtToDate.Value = (this.dtpNam.Value = globalVariables.SysDate)));
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_baocao_nhapxuaton_theoquy_Load;
			this.cmdBaoCao.Click += this.cmdBaoCao_Click;
			base.KeyDown += this.frm_baocao_nhapxuaton_theoquy_KeyDown;
			this.cboKho.CheckedValuesChanged += this.cboKho_CheckedValuesChanged;
			this.chkTheoNhomThuoc.CheckedChanged += this.chkTheoNhomThuoc_CheckedChanged;
			this.optThang.CheckedChanged += this._CheckedChanged;
			this.optQuy.CheckedChanged += this._CheckedChanged;
			this.optNam.CheckedChanged += this._CheckedChanged;
			this.cboReportType.SelectedIndexChanged += this.cboReportType_SelectedIndexChanged;
			this.gridEXExporter1.GridEX = this.grdList;
			this.CauHinh();
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00054264 File Offset: 0x00052464
		private void cboReportType_SelectedIndexChanged(object sender, EventArgs e)
		{
			string a = this.cboReportType.SelectedValue.ToString();
			string text;
			if (this.chkTheoNhomThuoc.Checked)
			{
				if (a == "0")
				{
					text = "thuoc_baocao_nhapxuatton_theoquy_theonhom";
				}
				else if (a == "1")
				{
					text = "thuoc_baocao_nhap_theoquy_theonhom";
				}
				else
				{
					text = "thuoc_baocao_xuat_theoquy_theonhom";
				}
			}
			else if (a == "0")
			{
				text = "thuoc_baocao_nhapxuatton_theoquy";
			}
			else if (a == "1")
			{
				text = "thuoc_baocao_nhap_theoquy_theonhom";
			}
			else
			{
				text = "thuoc_baocao_xuat_theoquy_theonhom";
			}
			this.baocaO_TIEUDE1.Init(text);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0005435C File Offset: 0x0005255C
		private void cboKho_CheckedValuesChanged(object sender, EventArgs e)
		{
			if (this.allowChanged)
			{
				if (this.cboKho.CheckedItems == null || this.cboKho.CheckedItems.Count<object>() <= 0)
				{
					this.lstStockID = "-1";
				}
				else
				{
					string[] array = (from chk in this.cboKho.CheckedValues.AsEnumerable<object>()
					let x = Utility.sDbnull(chk)
					select x).ToArray<string>();
					if (array != null && array.Count<string>() > 0)
					{
						this.lstStockID = string.Join(",", array);
					}
				}
				this.SelectStock();
			}
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00054442 File Offset: 0x00052642
		private void _CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00054448 File Offset: 0x00052648
		private void modifyTieude()
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				if (this.chkTheoNhomThuoc.Checked)
				{
					this.baocaO_TIEUDE1.Init("thuoc_baocao_nhapxuatton_theoquy_theonhom");
					this.grdList.BringToFront();
				}
				else
				{
					this.baocaO_TIEUDE1.Init("thuoc_baocao_nhapxuatton_theoquy");
					this.grdList.BringToFront();
				}
				if (this.chkBangCanDoi.Checked)
				{
					this.baocaO_TIEUDE1.Init("thuoc_baocao_bangcandoi");
					this.grdbangcandoi.BringToFront();
				}
			}
			else
			{
				if (this.chkTheoNhomThuoc.Checked)
				{
					this.baocaO_TIEUDE1.Init("vt_baocao_nhapxuatton_theoquy_theonhom");
					this.grdList.BringToFront();
				}
				else
				{
					this.baocaO_TIEUDE1.Init("vt_baocao_nhapxuatton_theoquy");
					this.grdList.BringToFront();
				}
				if (this.chkBangCanDoi.Checked)
				{
					this.baocaO_TIEUDE1.Init("thuoc_baocao_bangcandoi");
					this.grdbangcandoi.BringToFront();
				}
			}
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0005457F File Offset: 0x0005277F
		private void chkTheoNhomThuoc_CheckedChanged(object sender, EventArgs e)
		{
			this.modifyTieude();
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00054589 File Offset: 0x00052789
		private void txtLoaithuoc__OnEnterMe()
		{
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0005458C File Offset: 0x0005278C
		private void txtLoaithuoc__OnSelectionChanged()
		{
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0005458F File Offset: 0x0005278F
		private void SelectStock()
		{
			this.GetKieuThuocVT();
			this.BindThuocVT();
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x000545A0 File Offset: 0x000527A0
		private void BindThuocVT()
		{
			this.AutocompleteThuoc();
			this.AutocompleteLoaithuoc();
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x000545B4 File Offset: 0x000527B4
		private void AutocompleteLoaithuoc()
		{
			DataTable dataTable = SPs.ThuocLayDanhmucLoaiThuocTheoDanhmucKho(this.lstStockID).GetDataSet().Tables[0];
			this.txtLoaithuoc.Init(dataTable, new List<string>
			{
				DmucLoaithuoc.Columns.IdLoaithuoc,
				DmucLoaithuoc.Columns.MaLoaithuoc,
				DmucLoaithuoc.Columns.TenLoaithuoc
			});
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00054618 File Offset: 0x00052818
		private void AutocompleteThuoc()
		{
			try
			{
				DataTable dataTable = SPs.ThuocLayDanhmucThuocTheoDanhmucKho(this.lstStockID).GetDataSet().Tables[0];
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
			catch
			{
			}
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00054690 File Offset: 0x00052890
		private void GetKieuThuocVT()
		{
			this.KIEU_THUOC_VT = "THUOC";
			this.modifyTieude();
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x000546A5 File Offset: 0x000528A5
		private void CauHinh()
		{
			this.HisDuocProperties = PropertyLib._HisDuocProperties;
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x000546B3 File Offset: 0x000528B3
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x000546C0 File Offset: 0x000528C0
		private void frm_baocao_nhapxuaton_theoquy_Load(object sender, EventArgs e)
		{
			DataTable dropDownDataSource;
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.baocaO_TIEUDE1.Init("thuoc_baocao_nhapxuatton_theoquy");
				dropDownDataSource = ((this.KieuKho == "ALL") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA() : ((this.KieuKho == "CHAN") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE()));
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vt_baocao_nhapxuatton_theoquy");
				dropDownDataSource = ((this.KieuKho == "ALL") ? CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_TATCA() : ((this.KieuKho == "CHAN") ? CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
				{
					"TATCA",
					"NGOAITRU",
					"NOITRU"
				})));
			}
			this.cboKho.DropDownDataSource = dropDownDataSource;
			this.cboKho.DropDownDataMember = TDmucKho.Columns.IdKho;
			this.cboKho.DropDownDisplayMember = TDmucKho.Columns.TenKho;
			this.cboKho.DropDownValueMember = TDmucKho.Columns.IdKho;
			DataTable dataTable = new Select().From(DmucLoaithuoc.Schema).Where(DmucLoaithuoc.Columns.KieuThuocvattu).IsEqualTo(this.KIEU_THUOC_VT).OrderAsc(new string[]
			{
				DmucLoaithuoc.Columns.SttHthi
			}).ExecuteDataSet().Tables[0];
			this.allowChanged = true;
			this.cboKho_CheckedValuesChanged(this.cboKho, e);
			this.cboThang.SelectedIndex = globalVariables.SysDate.Month - 1;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00054868 File Offset: 0x00052A68
		private void cmdBaoCao_Click(object sender, EventArgs e)
		{
			try
			{
				string nhomThuoc = this.txtLoaithuoc.MyID.ToString();
				string fromDateToDate = Utility.FromToDateTime(this.dtFromDate.Text, this.dtToDate.Text);
				string tondau;
				string toncuoi;
				string fromDate;
				string toDate;
				if (this.optThang.Checked)
				{
					if (this.cboThang.SelectedIndex < 0)
					{
						Utility.ShowMsg("Bạn phải chọn Tháng báo cáo");
						this.cboThang.Focus();
						return;
					}
					string text = this.cboThang.SelectedValue.ToString();
					tondau = "Tồn đầu tháng " + text;
					toncuoi = "Tồn cuối tháng " + text;
					fromDateToDate = "Tháng " + text;
					string text2 = text;
					if (text2 != null)
					{
						if (text2 == "2")
						{
							fromDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 1).ToString("dd/MM/yyyy");
							toDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 29).ToString("dd/MM/yyyy");
							goto IL_282;
						}
						if (text2 == "4" || text2 == "6" || text2 == "9" || text2 == "11")
						{
							fromDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 1).ToString("dd/MM/yyyy");
							toDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 30).ToString("dd/MM/yyyy");
							goto IL_282;
						}
					}
					fromDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 1).ToString("dd/MM/yyyy");
					toDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 31).ToString("dd/MM/yyyy");
					IL_282:;
				}
				else if (this.optQuy.Checked)
				{
					if (this.cboQuy.SelectedIndex < 0)
					{
						Utility.ShowMsg("Bạn phải chọn Quý báo cáo");
						this.cboQuy.Focus();
						return;
					}
					string text = this.cboQuy.SelectedValue.ToString();
					tondau = "Tồn đầu quý " + text;
					toncuoi = "Tồn cuối quý " + text;
					fromDateToDate = "Quý " + text;
					string text2 = text;
					if (text2 != null)
					{
						if (text2 == "1")
						{
							fromDate = new DateTime(this.dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
							toDate = new DateTime(this.dtpNam.Value.Year, 3, 31).ToString("dd/MM/yyyy");
							goto IL_51C;
						}
						if (text2 == "2")
						{
							fromDate = new DateTime(this.dtpNam.Value.Year, 4, 1).ToString("dd/MM/yyyy");
							toDate = new DateTime(this.dtpNam.Value.Year, 6, 30).ToString("dd/MM/yyyy");
							goto IL_51C;
						}
						if (text2 == "3")
						{
							fromDate = new DateTime(this.dtpNam.Value.Year, 7, 1).ToString("dd/MM/yyyy");
							toDate = new DateTime(this.dtpNam.Value.Year, 9, 30).ToString("dd/MM/yyyy");
							goto IL_51C;
						}
						if (text2 == "4")
						{
							fromDate = new DateTime(this.dtpNam.Value.Year, 10, 1).ToString("dd/MM/yyyy");
							toDate = new DateTime(this.dtpNam.Value.Year, 12, 31).ToString("dd/MM/yyyy");
							goto IL_51C;
						}
					}
					fromDate = new DateTime(this.dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
					toDate = new DateTime(this.dtpNam.Value.Year, 12, 31).ToString("dd/MM/yyyy");
					IL_51C:;
				}
				else if (this.optNam.Checked)
				{
					fromDateToDate = "Năm " + this.dtpNam.Value.Year.ToString();
					tondau = "Tồn " + this.dtpNam.Value.AddYears(-1).Year.ToString();
					toncuoi = "Tồn " + this.dtpNam.Value.Year.ToString();
					fromDate = new DateTime(this.dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
					toDate = new DateTime(this.dtpNam.Value.Year, 12, 31).ToString("dd/MM/yyyy");
				}
				else
				{
					tondau = "Tồn đầu " + this.dtFromDate.Value.ToString("dd/MM/yyyy");
					toncuoi = "Tồn cuối " + this.dtToDate.Value.ToString("dd/MM/yyyy");
					fromDate = this.dtFromDate.Value.ToString("dd/MM/yyyy");
					toDate = this.dtToDate.Value.ToString("dd/MM/yyyy");
				}
				if (this.radCandoikho.Checked)
				{
					DataTable dataTable = BAOCAO_THUOC.ThuocBaocaonhapxuattontheokho(fromDate, toDate, this.lstStockID, nhomThuoc, new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), new int?(this.chkBiendong.Checked ? 1 : 0));
					Utility.SetDataSourceForDataGridEx(this.grdbangcandoi, dataTable, true, true, "1=1", "");
					THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_baocao_bangcandoi.xml");
					if (dataTable.Rows.Count <= 0)
					{
						Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Exclamation);
						return;
					}
					thuoc_baocao.Baocao_thuoc_bangcandoi(dataTable, this.cboReportType.SelectedValue.ToString(), this.KIEU_THUOC_VT, this.baocaO_TIEUDE1.TIEUDE, tondau, toncuoi, this.dtNgayIn.Value, fromDateToDate, Utility.sDbnull(this.cboKho.Text), this.chkTheoNhomThuoc.Checked);
				}
				if (this.radXuatnhapton.Checked)
				{
					DataTable dataTable = BAOCAO_THUOC.ThuocBaocaonhapxuatton(fromDate, toDate, this.lstStockID, nhomThuoc, new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), new int?(this.chkBiendong.Checked ? 1 : 0));
					Utility.SetDataSourceForDataGridEx(this.grdList, dataTable, true, true, "1=1", "");
					THU_VIEN_CHUNG.CreateXML(dataTable, "baocao_xuatnhapton_theoquy.xml");
					if (dataTable.Rows.Count <= 0)
					{
						Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Exclamation);
						return;
					}
					thuoc_baocao.BaocaoNhapxuattonTheoquy(dataTable, this.cboReportType.SelectedValue.ToString(), this.KIEU_THUOC_VT, this.baocaO_TIEUDE1.TIEUDE, tondau, toncuoi, this.dtNgayIn.Value, fromDateToDate, Utility.sDbnull(this.cboKho.Text), this.chkTheoNhomThuoc.Checked);
				}
				if (this.radBienbankiemke.Checked)
				{
					DataTable dataTable = BAOCAO_THUOC.ThuocBaocaonhapxuatton(fromDate, toDate, this.lstStockID, nhomThuoc, new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), new int?(this.chkBiendong.Checked ? 1 : 0));
					Utility.SetDataSourceForDataGridEx(this.grdList, dataTable, true, true, "1=1", "");
					THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_bienban_kiemkethuoc.xml");
					if (dataTable.Rows.Count <= 0)
					{
						Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Exclamation);
					}
					else
					{
						string fromDateToDate2 = string.Format("Thuộc kho :{0} - Thuốc: {1}", string.IsNullOrEmpty(this.cboKho.Text) ? "Tất cả" : this.cboKho.Text, string.IsNullOrEmpty(this.txtthuoc.Text) ? "Tất cả" : this.txtthuoc.Text);
						thuoc_baocao.Bienbankiemkethuoc(dataTable, this.KIEU_THUOC_VT, this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate2, this.cboKho.Text, 30);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00055294 File Offset: 0x00053494
		private void frm_baocao_nhapxuaton_theoquy_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdBaoCao.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.cmdExportToExcel.PerformClick();
			}
		}

		// Token: 0x060002BB RID: 699 RVA: 0x000552FC File Offset: 0x000534FC
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.grdList.RowCount <= 0)
				{
					Utility.ShowMsg("Không có dữ liệu để xuất file excel", "Thông báo");
				}
				else
				{
					this.gridEXExporter1.GridEX = this.grdList;
					this.saveFileDialog1.Filter = "Excel File(*.xls)|*.xls";
					this.saveFileDialog1.FileName = string.Format("{0}.xls", this.baocaO_TIEUDE1.TIEUDE);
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

		// Token: 0x060002BC RID: 700 RVA: 0x0005540C File Offset: 0x0005360C
		private void frm_baocao_nhapxuaton_theoquy_KeyDown_1(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0005540F File Offset: 0x0005360F
		private void cmdGetDataDrug_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00055414 File Offset: 0x00053614
		private void cboThang_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.optThang.Checked)
			{
				object selectedValue = this.cboThang.SelectedValue;
				DateTime value = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(selectedValue), 1);
				this.dtFromDate.Value = value;
				DateTime value2 = value.AddMonths(1).AddDays(-1.0);
				this.dtToDate.Value = value2;
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0005549C File Offset: 0x0005369C
		private void cboQuy_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.optQuy.Checked)
			{
				DateTime value = default(DateTime);
				DateTime value2 = default(DateTime);
				string text = Utility.sDbnull(this.cboQuy.SelectedValue);
				if (text != null)
				{
					if (text == "1")
					{
						value = new DateTime(this.dtpNam.Value.Year, 1, 1);
						this.dtFromDate.Value = value;
						value2 = new DateTime(this.dtpNam.Value.Year, 3, 31);
						this.dtToDate.Value = value2;
						goto IL_24A;
					}
					if (text == "2")
					{
						value = new DateTime(this.dtpNam.Value.Year, 4, 1);
						this.dtFromDate.Value = value;
						value2 = new DateTime(this.dtpNam.Value.Year, 6, 30);
						this.dtToDate.Value = value2;
						goto IL_24A;
					}
					if (text == "3")
					{
						value = new DateTime(this.dtpNam.Value.Year, 7, 1);
						this.dtFromDate.Value = value;
						value2 = new DateTime(this.dtpNam.Value.Year, 9, 30);
						this.dtToDate.Value = value2;
						goto IL_24A;
					}
					if (text == "4")
					{
						value = new DateTime(this.dtpNam.Value.Year, 10, 1);
						this.dtFromDate.Value = value;
						value2 = new DateTime(this.dtpNam.Value.Year, 12, 31);
						this.dtToDate.Value = value2;
						goto IL_24A;
					}
				}
				value = new DateTime(this.dtpNam.Value.Year, 1, 1);
				this.dtFromDate.Value = value;
				value2 = new DateTime(this.dtpNam.Value.Year, 12, 31);
				this.dtToDate.Value = value2;
				IL_24A:;
			}
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x000556F4 File Offset: 0x000538F4
		private void optNam_CheckedChanged(object sender, EventArgs e)
		{
			if (this.optNam.Checked)
			{
				DateTime value = this.dtpNam.Value;
				DateTime value2 = new DateTime(this.dtpNam.Value.Year, 1, 1);
				this.dtFromDate.Value = value2;
				DateTime value3 = new DateTime(this.dtpNam.Value.Year, 12, 31);
				this.dtToDate.Value = value3;
			}
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0005577A File Offset: 0x0005397A
		private void chkBangCanDoi_CheckedChanged(object sender, EventArgs e)
		{
			this.modifyTieude();
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00055784 File Offset: 0x00053984
		private void grdbangcandoi_FormattingRow(object sender, RowLoadEventArgs e)
		{
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00055787 File Offset: 0x00053987
		private void dtNgayIn_ValueChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0005578C File Offset: 0x0005398C
		private void cmdtpkiemke_Click(object sender, EventArgs e)
		{
			if (this.lstStockID.Length > 0)
			{
				string[] array = this.lstStockID.Split(new char[]
				{
					','
				});
				new frmDanhSachKiemKe("KIEMKE")
				{
					IdKho = Convert.ToInt32(array[0])
				}.ShowDialog();
			}
		}

		// Token: 0x0400049E RID: 1182
		private HisDuocProperties HisDuocProperties;

		// Token: 0x0400049F RID: 1183
		private string KIEU_THUOC_VT = "THUOC";

		// Token: 0x040004A0 RID: 1184
		private string lstStockID = "-1";

		// Token: 0x040004A1 RID: 1185
		private bool allowChanged = false;

		// Token: 0x040004A2 RID: 1186
		private string KieuKho = "";

		// Token: 0x040004A3 RID: 1187
		private DataTable m_dtDrugData = new DataTable();
	}
}
