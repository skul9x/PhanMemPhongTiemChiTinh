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
	// Token: 0x02000022 RID: 34
	public partial class frm_baocao_nhapxuathuoc : Form
	{
		// Token: 0x060001E0 RID: 480 RVA: 0x0003B870 File Offset: 0x00039A70
		public frm_baocao_nhapxuathuoc(string args)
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
			base.Load += this.frm_baocao_nhapxuathuoc_Load;
			this.cmdBaoCao.Click += this.cmdBaoCao_Click;
			base.KeyDown += this.frm_baocao_nhapxuathuoc_KeyDown;
			this.cboKho.CheckedValuesChanged += this.cboKho_CheckedValuesChanged;
			this.chkTheoNhomThuoc.CheckedChanged += this.chkTheoNhomThuoc_CheckedChanged;
			this.optThang.CheckedChanged += this._CheckedChanged;
			this.optQuy.CheckedChanged += this._CheckedChanged;
			this.optNam.CheckedChanged += this._CheckedChanged;
			this.cboReportType.SelectedIndexChanged += this.cboReportType_SelectedIndexChanged;
			this.gridEXExporter1.GridEX = this.grdList;
			this.CauHinh();
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0003BA41 File Offset: 0x00039C41
		private void cboReportType_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.modifyTieude();
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0003BA84 File Offset: 0x00039C84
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

		// Token: 0x060001E3 RID: 483 RVA: 0x0003BB6A File Offset: 0x00039D6A
		private void _CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0003BB70 File Offset: 0x00039D70
		private void modifyTieude()
		{
			string a = this.cboReportType.SelectedValue.ToString();
			string text;
			if (this.chkTheoNhomThuoc.Checked)
			{
				if (a == "0")
				{
					text = "thuoc_baocao_nhapxuatthuoc_theonhom";
				}
				else if (a == "1")
				{
					text = "thuoc_baocao_nhathuoc_theonhom";
				}
				else
				{
					text = "thuoc_baocao_xuatthuoc_theonhom";
				}
			}
			else if (a == "0")
			{
				text = "thuoc_baocao_nhapxuatthuoc";
			}
			else if (a == "1")
			{
				text = "thuoc_baocao_nhapthuoc";
			}
			else
			{
				text = "thuoc_baocao_xuatthuoc";
			}
			this.baocaO_TIEUDE1.Init(text);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0003BC2E File Offset: 0x00039E2E
		private void chkTheoNhomThuoc_CheckedChanged(object sender, EventArgs e)
		{
			this.modifyTieude();
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0003BC38 File Offset: 0x00039E38
		private void txtLoaithuoc__OnEnterMe()
		{
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0003BC3B File Offset: 0x00039E3B
		private void txtLoaithuoc__OnSelectionChanged()
		{
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0003BC3E File Offset: 0x00039E3E
		private void SelectStock()
		{
			this.GetKieuThuocVT();
			this.BindThuocVT();
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0003BC4F File Offset: 0x00039E4F
		private void BindThuocVT()
		{
			this.AutocompleteThuoc();
			this.AutocompleteLoaithuoc();
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0003BC60 File Offset: 0x00039E60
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

		// Token: 0x060001EB RID: 491 RVA: 0x0003BCC4 File Offset: 0x00039EC4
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

		// Token: 0x060001EC RID: 492 RVA: 0x0003BD3C File Offset: 0x00039F3C
		private void GetKieuThuocVT()
		{
			this.KIEU_THUOC_VT = "THUOC";
			this.modifyTieude();
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0003BD51 File Offset: 0x00039F51
		private void CauHinh()
		{
			this.HisDuocProperties = PropertyLib._HisDuocProperties;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0003BD5F File Offset: 0x00039F5F
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0003BD6C File Offset: 0x00039F6C
		private void frm_baocao_nhapxuathuoc_Load(object sender, EventArgs e)
		{
			this.modifyTieude();
			DataTable dropDownDataSource;
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				dropDownDataSource = ((this.KieuKho == "ALL") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA() : ((this.KieuKho == "CHAN") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE()));
			}
			else
			{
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

		// Token: 0x060001F0 RID: 496 RVA: 0x0003BEFC File Offset: 0x0003A0FC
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
				DataTable dataTable = BAOCAO_THUOC.ThuocBaocaonhapxuatthuoc(fromDate, toDate, this.lstStockID, nhomThuoc, new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), new int?(this.chkBiendong.Checked ? 1 : 0));
				Utility.SetDataSourceForDataGridEx(this.grdList, dataTable, true, true, "1=1", "");
				THU_VIEN_CHUNG.CreateXML(dataTable, "baocao_nhapxuatthuoc.xml");
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					thuoc_baocao.BaocaoNhapxuatThuoc(dataTable, this.cboReportType.SelectedValue.ToString(), this.KIEU_THUOC_VT, this.baocaO_TIEUDE1.TIEUDE, tondau, toncuoi, this.dtNgayIn.Value, fromDateToDate, Utility.sDbnull(this.cboKho.Text), this.chkTheoNhomThuoc.Checked);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0003C6B8 File Offset: 0x0003A8B8
		private void frm_baocao_nhapxuathuoc_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x060001F2 RID: 498 RVA: 0x0003C71D File Offset: 0x0003A91D
		private void cmdBaoCao_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0003C720 File Offset: 0x0003A920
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

		// Token: 0x060001F4 RID: 500 RVA: 0x0003C830 File Offset: 0x0003AA30
		private void frm_baocao_nhapxuathuoc_KeyDown_1(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0003C833 File Offset: 0x0003AA33
		private void cmdGetDataDrug_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0003C838 File Offset: 0x0003AA38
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

		// Token: 0x060001F7 RID: 503 RVA: 0x0003C8C0 File Offset: 0x0003AAC0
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

		// Token: 0x060001F8 RID: 504 RVA: 0x0003CB18 File Offset: 0x0003AD18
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

		// Token: 0x04000358 RID: 856
		private HisDuocProperties HisDuocProperties;

		// Token: 0x04000359 RID: 857
		private string KIEU_THUOC_VT = "THUOC";

		// Token: 0x0400035A RID: 858
		private string lstStockID = "-1";

		// Token: 0x0400035B RID: 859
		private bool allowChanged = false;

		// Token: 0x0400035C RID: 860
		private string KieuKho = "";

		// Token: 0x0400035D RID: 861
		private DataTable m_dtDrugData = new DataTable();
	}
}
