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
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000023 RID: 35
	public partial class frm_baocao_xuatthuoc_khoanoitru : Form
	{
		// Token: 0x060001FD RID: 509 RVA: 0x0003ECE0 File Offset: 0x0003CEE0
		public frm_baocao_xuatthuoc_khoanoitru(string args)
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
			base.Load += this.frm_baocao_xuatthuoc_khoanoitru_Load;
			this.cmdBaoCao.Click += this.cmdBaoCao_Click;
			base.KeyDown += this.frm_baocao_xuatthuoc_khoanoitru_KeyDown;
			this.cboKho.CheckedValuesChanged += this.cboKho_CheckedValuesChanged;
			this.chkTheoNhomThuoc.CheckedChanged += this.chkTheoNhomThuoc_CheckedChanged;
			this.cboKhoalinh.CheckedValuesChanged += this.cboKhoalinh_CheckedValuesChanged;
			this.optThang.CheckedChanged += this._CheckedChanged;
			this.optQuy.CheckedChanged += this._CheckedChanged;
			this.optNam.CheckedChanged += this._CheckedChanged;
			this.cboReportType.SelectedIndexChanged += this.cboReportType_SelectedIndexChanged;
			this.gridEXExporter1.GridEX = this.grdList;
			this.CauHinh();
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0003EED4 File Offset: 0x0003D0D4
		private void cboReportType_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.modifyTieude();
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0003EF18 File Offset: 0x0003D118
		private void cboKhoalinh_CheckedValuesChanged(object sender, EventArgs e)
		{
			if (this.allowChanged)
			{
				if (this.cboKhoalinh.CheckedItems == null || this.cboKhoalinh.CheckedItems.Count<object>() <= 0)
				{
					this.lstIDKhoa = "-1";
				}
				else
				{
					string[] array = (from chk in this.cboKhoalinh.CheckedValues.AsEnumerable<object>()
					let x = Utility.sDbnull(chk)
					select x).ToArray<string>();
					if (array != null && array.Count<string>() > 0)
					{
						this.lstIDKhoa = string.Join(",", array);
					}
				}
			}
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0003F030 File Offset: 0x0003D230
		private void cboKho_CheckedValuesChanged(object sender, EventArgs e)
		{
			if (this.allowChanged)
			{
				if (this.cboKho.CheckedItems == null || this.cboKho.CheckedItems.Count<object>() <= 0)
				{
					this.lstIdKhoxuat = "-1";
				}
				else
				{
					string[] array = (from chk in this.cboKho.CheckedValues.AsEnumerable<object>()
					let x = Utility.sDbnull(chk)
					select x).ToArray<string>();
					if (array != null && array.Count<string>() > 0)
					{
						this.lstIdKhoxuat = string.Join(",", array);
					}
				}
				this.SelectStock();
			}
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0003F116 File Offset: 0x0003D316
		private void _CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0003F11C File Offset: 0x0003D31C
		private void modifyTieude()
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				if (this.cboReportType.SelectedIndex == 1)
				{
					this.baocaO_TIEUDE1.Init("thuoc_baocao_xuatthuocnoitru_tonghop");
					this.grdList.BringToFront();
				}
				else
				{
					this.baocaO_TIEUDE1.Init("thuoc_baocao_xuatthuocnoitru");
					this.grdList.BringToFront();
				}
			}
			else if (this.cboReportType.SelectedIndex == 1)
			{
				this.baocaO_TIEUDE1.Init("thuoc_baocao_xuatthuocnoitru_tonghop");
				this.grdList.BringToFront();
			}
			else
			{
				this.baocaO_TIEUDE1.Init("thuoc_baocao_xuatthuocnoitru");
				this.grdList.BringToFront();
			}
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0003F1F1 File Offset: 0x0003D3F1
		private void chkTheoNhomThuoc_CheckedChanged(object sender, EventArgs e)
		{
			this.modifyTieude();
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0003F1FB File Offset: 0x0003D3FB
		private void txtLoaithuoc__OnEnterMe()
		{
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0003F1FE File Offset: 0x0003D3FE
		private void txtLoaithuoc__OnSelectionChanged()
		{
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0003F201 File Offset: 0x0003D401
		private void SelectStock()
		{
			this.GetKieuThuocVT();
			this.BindThuocVT();
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0003F212 File Offset: 0x0003D412
		private void BindThuocVT()
		{
			this.AutocompleteThuoc();
			this.AutocompleteLoaithuoc();
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0003F224 File Offset: 0x0003D424
		private void AutocompleteLoaithuoc()
		{
			DataTable dataTable = SPs.ThuocLayDanhmucLoaiThuocTheoDanhmucKho(this.lstIdKhoxuat).GetDataSet().Tables[0];
			this.txtLoaithuoc.Init(dataTable, new List<string>
			{
				DmucLoaithuoc.Columns.IdLoaithuoc,
				DmucLoaithuoc.Columns.MaLoaithuoc,
				DmucLoaithuoc.Columns.TenLoaithuoc
			});
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0003F288 File Offset: 0x0003D488
		private void AutocompleteThuoc()
		{
			try
			{
				DataTable dataTable = SPs.ThuocLayDanhmucThuocTheoDanhmucKho(this.lstIdKhoxuat).GetDataSet().Tables[0];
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

		// Token: 0x0600020A RID: 522 RVA: 0x0003F300 File Offset: 0x0003D500
		private void GetKieuThuocVT()
		{
			this.KIEU_THUOC_VT = "THUOC";
			this.modifyTieude();
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0003F315 File Offset: 0x0003D515
		private void CauHinh()
		{
			this.HisDuocProperties = PropertyLib._HisDuocProperties;
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0003F323 File Offset: 0x0003D523
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0003F330 File Offset: 0x0003D530
		private void frm_baocao_xuatthuoc_khoanoitru_Load(object sender, EventArgs e)
		{
			DataTable dropDownDataSource;
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.baocaO_TIEUDE1.Init("thuoc_baocao_xuatthuocnoitru");
				dropDownDataSource = ((this.KieuKho == "ALL") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA() : ((this.KieuKho == "CHAN") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE()));
			}
			else
			{
				this.baocaO_TIEUDE1.Init("thuoc_baocao_xuatthuocnoitru");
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
			DataTable dropDownDataSource2 = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
			this.cboKhoalinh.DropDownDataSource = dropDownDataSource2;
			this.cboKhoalinh.DropDownDataMember = DmucKhoaphong.Columns.IdKhoaphong;
			this.cboKhoalinh.DropDownDisplayMember = DmucKhoaphong.Columns.TenKhoaphong;
			this.cboKhoalinh.DropDownValueMember = DmucKhoaphong.Columns.IdKhoaphong;
			DataTable dataTable = new Select().From(DmucLoaithuoc.Schema).Where(DmucLoaithuoc.Columns.KieuThuocvattu).IsEqualTo(this.KIEU_THUOC_VT).OrderAsc(new string[]
			{
				DmucLoaithuoc.Columns.SttHthi
			}).ExecuteDataSet().Tables[0];
			this.allowChanged = true;
			this.cboKho_CheckedValuesChanged(this.cboKho, e);
			this.cboKhoalinh_CheckedValuesChanged(this.cboKhoalinh, e);
			this.cboThang.SelectedIndex = globalVariables.SysDate.Month - 1;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0003F534 File Offset: 0x0003D734
		private void cmdBaoCao_Click(object sender, EventArgs e)
		{
			try
			{
				string nhomThuoc = this.txtLoaithuoc.MyID.ToString();
				string fromDateToDate = Utility.FromToDateTime(this.dtFromDate.Text, this.dtToDate.Text);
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
					string text2 = "Tồn đầu tháng " + text;
					string text3 = "Tồn cuối tháng " + text;
					fromDateToDate = "Tháng " + text;
					string text4 = text;
					if (text4 != null)
					{
						if (text4 == "2")
						{
							fromDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 1).ToString("dd/MM/yyyy");
							toDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 29).ToString("dd/MM/yyyy");
							goto IL_282;
						}
						if (text4 == "4" || text4 == "6" || text4 == "9" || text4 == "11")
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
					string text2 = "Tồn đầu quý " + text;
					string text3 = "Tồn cuối quý " + text;
					fromDateToDate = "Quý " + text;
					string text4 = text;
					if (text4 != null)
					{
						if (text4 == "1")
						{
							fromDate = new DateTime(this.dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
							toDate = new DateTime(this.dtpNam.Value.Year, 3, 31).ToString("dd/MM/yyyy");
							goto IL_51C;
						}
						if (text4 == "2")
						{
							fromDate = new DateTime(this.dtpNam.Value.Year, 4, 1).ToString("dd/MM/yyyy");
							toDate = new DateTime(this.dtpNam.Value.Year, 6, 30).ToString("dd/MM/yyyy");
							goto IL_51C;
						}
						if (text4 == "3")
						{
							fromDate = new DateTime(this.dtpNam.Value.Year, 7, 1).ToString("dd/MM/yyyy");
							toDate = new DateTime(this.dtpNam.Value.Year, 9, 30).ToString("dd/MM/yyyy");
							goto IL_51C;
						}
						if (text4 == "4")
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
					string text2 = "Tồn " + this.dtpNam.Value.AddYears(-1).Year.ToString();
					string text3 = "Tồn " + this.dtpNam.Value.Year.ToString();
					fromDate = new DateTime(this.dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
					toDate = new DateTime(this.dtpNam.Value.Year, 12, 31).ToString("dd/MM/yyyy");
				}
				else
				{
					string text2 = "Tồn đầu " + this.dtFromDate.Value.ToString("dd/MM/yyyy");
					string text3 = "Tồn cuối " + this.dtToDate.Value.ToString("dd/MM/yyyy");
					fromDate = this.dtFromDate.Value.ToString("dd/MM/yyyy");
					toDate = this.dtToDate.Value.ToString("dd/MM/yyyy");
				}
				DataTable dataTable;
				if (this.cboReportType.SelectedIndex == 0)
				{
					dataTable = BAOCAO_THUOC.ThuocBaocaoXuatthuockhoaNoitruTonghop(fromDate, toDate, this.lstIdKhoxuat, this.lstIDKhoa, nhomThuoc, new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), new byte?(Utility.Bool2byte(this.cboReportType.SelectedValue.ToString() != "0")));
				}
				else
				{
					dataTable = BAOCAO_THUOC.ThuocBaocaoXuatthuockhoaNoitru(fromDate, toDate, this.lstIdKhoxuat, this.lstIDKhoa, nhomThuoc, new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), new byte?(Utility.Bool2byte(this.cboReportType.SelectedValue.ToString() != "0")));
				}
				Utility.SetDataSourceForDataGridEx(this.grdList, dataTable, true, true, "1=1", "");
				THU_VIEN_CHUNG.CreateXML(dataTable, "baocao_xuatnhapton_theoquy.xml");
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					thuoc_baocao.BaocaoXuatthuoctheoKhoaNoitru(dataTable, this.cboReportType.SelectedValue.ToString(), this.KIEU_THUOC_VT, this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate, (Utility.sDbnull(this.cboKho.Text) == "") ? "Tất cả" : Utility.sDbnull(this.cboKho.Text), (Utility.sDbnull(this.cboKhoalinh.Text) == "") ? "Tất cả" : Utility.sDbnull(this.cboKhoalinh.Text), this.chkTheoNhomThuoc.Checked);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0003FDC8 File Offset: 0x0003DFC8
		private void frm_baocao_xuatthuoc_khoanoitru_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06000210 RID: 528 RVA: 0x0003FE2D File Offset: 0x0003E02D
		private void cmdBaoCao_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0003FE30 File Offset: 0x0003E030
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

		// Token: 0x06000212 RID: 530 RVA: 0x0003FF40 File Offset: 0x0003E140
		private void frm_baocao_xuatthuoc_khoanoitru_KeyDown_1(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0003FF43 File Offset: 0x0003E143
		private void cmdGetDataDrug_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0003FF48 File Offset: 0x0003E148
		private void cboThang_SelectedValueChanged(object sender, EventArgs e)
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

		// Token: 0x06000215 RID: 533 RVA: 0x0003FFD0 File Offset: 0x0003E1D0
		private void cboQuy_SelectedValueChanged(object sender, EventArgs e)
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

		// Token: 0x06000216 RID: 534 RVA: 0x00040228 File Offset: 0x0003E428
		private void dtpNam_ValueChanged(object sender, EventArgs e)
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

		// Token: 0x04000382 RID: 898
		private HisDuocProperties HisDuocProperties;

		// Token: 0x04000383 RID: 899
		private string KIEU_THUOC_VT = "THUOC";

		// Token: 0x04000384 RID: 900
		private string lstIdKhoxuat = "-1";

		// Token: 0x04000385 RID: 901
		private string lstIDKhoa = "-1";

		// Token: 0x04000386 RID: 902
		private bool allowChanged = false;

		// Token: 0x04000387 RID: 903
		private string KieuKho = "";

		// Token: 0x04000388 RID: 904
		private DataTable m_dtDrugData = new DataTable();
	}
}
