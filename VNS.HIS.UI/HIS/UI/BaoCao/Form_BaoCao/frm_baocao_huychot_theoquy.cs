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
	// Token: 0x02000029 RID: 41
	public partial class frm_baocao_huychot_theoquy : Form
	{
		// Token: 0x0600028E RID: 654 RVA: 0x00050B0C File Offset: 0x0004ED0C
		public frm_baocao_huychot_theoquy(string args)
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
			base.Load += this.frm_baocao_huychot_theoquy_Load;
			this.cmdBaoCao.Click += this.cmdBaoCao_Click;
			base.KeyDown += this.frm_baocao_huychot_theoquy_KeyDown;
			this.txtLoaithuoc._OnSelectionChanged += this.txtLoaithuoc__OnSelectionChanged;
			this.txtLoaithuoc._OnEnterMe += this.txtLoaithuoc__OnEnterMe;
			this.cboKho.SelectedIndexChanged += this.cboKho_SelectedIndexChanged;
			this.chkTheoNhomThuoc.CheckedChanged += this.chkTheoNhomThuoc_CheckedChanged;
			this.optThang.CheckedChanged += this._CheckedChanged;
			this.optQuy.CheckedChanged += this._CheckedChanged;
			this.optNam.CheckedChanged += this._CheckedChanged;
			this.gridEXExporter1.GridEX = this.grdList;
			this.CauHinh();
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00050CF1 File Offset: 0x0004EEF1
		private void _CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00050CF4 File Offset: 0x0004EEF4
		private void modifyTieude()
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				if (this.chkTheoNhomThuoc.Checked)
				{
					this.baocaO_TIEUDE1.Init("thuoc_baocao_huychot_theonhom");
					this.grdList.BringToFront();
				}
				else
				{
					this.baocaO_TIEUDE1.Init("thuoc_baocao_huychot");
					this.grdList.BringToFront();
				}
			}
			else if (this.chkTheoNhomThuoc.Checked)
			{
				this.baocaO_TIEUDE1.Init("vt_baocao_huychot_theonhom");
				this.grdList.BringToFront();
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vt_baocao_huychot_theoquy");
				this.grdList.BringToFront();
			}
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00050DC3 File Offset: 0x0004EFC3
		private void chkTheoNhomThuoc_CheckedChanged(object sender, EventArgs e)
		{
			this.modifyTieude();
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00050DCD File Offset: 0x0004EFCD
		private void txtLoaithuoc__OnEnterMe()
		{
		}

		// Token: 0x06000293 RID: 659 RVA: 0x00050DD0 File Offset: 0x0004EFD0
		private void txtLoaithuoc__OnSelectionChanged()
		{
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00050DD4 File Offset: 0x0004EFD4
		private void cboKho_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.allowChanged)
			{
				this.SelectStock();
			}
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00050DF8 File Offset: 0x0004EFF8
		private void SelectStock()
		{
			if (Utility.Int32Dbnull(this.cboKho.SelectedValue, -1) < 0)
			{
				this._item = null;
			}
			else
			{
				this._item = new Select().From(TDmucKho.Schema).Where(TDmucKho.IdKhoColumn).IsEqualTo(Utility.Int32Dbnull(this.cboKho.SelectedValue)).ExecuteSingle<TDmucKho>();
				this.GetKieuThuocVT();
				this.BindThuocVT();
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00050E7D File Offset: 0x0004F07D
		private void BindThuocVT()
		{
			this.AutocompleteThuoc();
			this.AutocompleteLoaithuoc();
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00050F24 File Offset: 0x0004F124
		private void AutocompleteLoaithuoc()
		{
			DataTable dataTable = null;
			try
			{
				dataTable = new Select().From(DmucLoaithuoc.Schema).ExecuteDataSet().Tables[0];
				if (dataTable != null)
				{
					if (!dataTable.Columns.Contains("ShortCut"))
					{
						dataTable.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[DmucLoaithuoc.TenLoaithuocColumn.ColumnName].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucLoaithuoc.TenLoaithuocColumn.ColumnName].ToString().Trim());
						string text2 = dataRow[DmucLoaithuoc.MaLoaithuocColumn.ColumnName].ToString().Trim();
						string[] array = text.ToLower().Split(new char[]
						{
							' '
						});
						string text3 = "";
						foreach (string text4 in array)
						{
							if (text4.Trim() != "")
							{
								text3 = text3 + text4 + " ";
							}
						}
						text2 += text3;
						foreach (string text4 in array)
						{
							if (text4.Trim() != "")
							{
								text2 += text4.Substring(0, 1);
							}
						}
						dataRow["ShortCut"] = text2;
					}
				}
			}
			catch
			{
			}
			finally
			{
				List<string> autoCompleteList = new List<string>();
				EnumerableRowCollection<string> source = from p in dataTable.AsEnumerable()
				select string.Concat(new string[]
				{
					p[DmucLoaithuoc.IdLoaithuocColumn.ColumnName].ToString(),
					"#",
					p[DmucLoaithuoc.MaLoaithuocColumn.ColumnName].ToString(),
					"@",
					p[DmucLoaithuoc.TenLoaithuocColumn.ColumnName].ToString(),
					"@",
					p.Field("shortcut").ToString()
				});
				autoCompleteList = source.ToList<string>();
				this.txtLoaithuoc.AutoCompleteList = autoCompleteList;
				this.txtLoaithuoc.TextAlign = HorizontalAlignment.Left;
				this.txtLoaithuoc.CaseSensitive = false;
				this.txtLoaithuoc.MinTypedCharacters = 1;
			}
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00051208 File Offset: 0x0004F408
		private void AutocompleteThuoc()
		{
			try
			{
				DataTable dataTable = new Select().From(DmucThuoc.Schema).ExecuteDataSet().Tables[0];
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

		// Token: 0x06000299 RID: 665 RVA: 0x00051284 File Offset: 0x0004F484
		private void GetKieuThuocVT()
		{
			try
			{
				if (this._item != null)
				{
					this.KIEU_THUOC_VT = this._item.KhoThuocVt;
					this.modifyTieude();
				}
				else
				{
					this.KIEU_THUOC_VT = "ALL";
				}
			}
			catch
			{
				this.KIEU_THUOC_VT = "ALL";
			}
		}

		// Token: 0x0600029A RID: 666 RVA: 0x000512F0 File Offset: 0x0004F4F0
		private void CauHinh()
		{
			this.HisDuocProperties = PropertyLib._HisDuocProperties;
		}

		// Token: 0x0600029B RID: 667 RVA: 0x000512FE File Offset: 0x0004F4FE
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00051308 File Offset: 0x0004F508
		private void frm_baocao_huychot_theoquy_Load(object sender, EventArgs e)
		{
			DataTable data;
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.baocaO_TIEUDE1.Init("thuoc_baocao_nhapxuatton_theoquy");
				data = ((this.KieuKho == "ALL") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA() : ((this.KieuKho == "CHAN") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE()));
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vt_baocao_nhapxuatton_theoquy");
				data = ((this.KieuKho == "ALL") ? CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_TATCA() : ((this.KieuKho == "CHAN") ? CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
				{
					"TATCA",
					"NGOAITRU",
					"NOITRU"
				})));
			}
			DataBinding.BindData(this.cboKho, data, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho);
			DataTable dataTable = new Select().From(DmucLoaithuoc.Schema).Where(DmucLoaithuoc.Columns.KieuThuocvattu).IsEqualTo(this.KIEU_THUOC_VT).OrderAsc(new string[]
			{
				DmucLoaithuoc.Columns.SttHthi
			}).ExecuteDataSet().Tables[0];
			this.allowChanged = true;
			this.cboKho_SelectedIndexChanged(this.cboKho, e);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00051470 File Offset: 0x0004F670
		private void cmdBaoCao_Click(object sender, EventArgs e)
		{
			try
			{
				string nhomThuoc = "-1";
				nhomThuoc = this.txtLoaithuoc.MyID.ToString();
				string fromDate = "01/01/2000";
				string toDate = "01/01/2000";
				string text = "1";
				string dieukienbaocao = Utility.FromToDateTime(this.dtFromDate.Text, this.dtToDate.Text);
				if (this.optThang.Checked)
				{
					if (this.cboThang.SelectedIndex < 0)
					{
						Utility.ShowMsg("Bạn phải chọn Tháng báo cáo");
						this.cboThang.Focus();
						return;
					}
					text = this.cboThang.SelectedValue.ToString();
					dieukienbaocao = "Tháng " + text;
					string text2 = text;
					if (text2 != null)
					{
						if (text2 == "2")
						{
							fromDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 1).ToString("dd/MM/yyyy");
							try
							{
								toDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 29).ToString("dd/MM/yyyy");
							}
							catch (Exception ex)
							{
								toDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 28).ToString("dd/MM/yyyy");
							}
							goto IL_29E;
						}
						if (text2 == "4" || text2 == "6" || text2 == "9" || text2 == "11")
						{
							fromDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 1).ToString("dd/MM/yyyy");
							toDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 30).ToString("dd/MM/yyyy");
							goto IL_29E;
						}
					}
					fromDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 1).ToString("dd/MM/yyyy");
					toDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 31).ToString("dd/MM/yyyy");
					IL_29E:;
				}
				else if (this.optQuy.Checked)
				{
					if (this.cboQuy.SelectedIndex < 0)
					{
						Utility.ShowMsg("Bạn phải chọn Quý báo cáo");
						this.cboQuy.Focus();
						return;
					}
					text = this.cboQuy.SelectedValue.ToString();
					dieukienbaocao = "Quý " + text;
					string text2 = text;
					if (text2 != null)
					{
						if (text2 == "1")
						{
							fromDate = new DateTime(this.dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
							toDate = new DateTime(this.dtpNam.Value.Year, 3, 31).ToString("dd/MM/yyyy");
							goto IL_51E;
						}
						if (text2 == "2")
						{
							fromDate = new DateTime(this.dtpNam.Value.Year, 4, 1).ToString("dd/MM/yyyy");
							toDate = new DateTime(this.dtpNam.Value.Year, 6, 30).ToString("dd/MM/yyyy");
							goto IL_51E;
						}
						if (text2 == "3")
						{
							fromDate = new DateTime(this.dtpNam.Value.Year, 7, 1).ToString("dd/MM/yyyy");
							toDate = new DateTime(this.dtpNam.Value.Year, 9, 30).ToString("dd/MM/yyyy");
							goto IL_51E;
						}
						if (text2 == "4")
						{
							fromDate = new DateTime(this.dtpNam.Value.Year, 10, 1).ToString("dd/MM/yyyy");
							toDate = new DateTime(this.dtpNam.Value.Year, 12, 31).ToString("dd/MM/yyyy");
							goto IL_51E;
						}
					}
					fromDate = new DateTime(this.dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
					toDate = new DateTime(this.dtpNam.Value.Year, 12, 31).ToString("dd/MM/yyyy");
					IL_51E:;
				}
				else if (this.optNam.Checked)
				{
					dieukienbaocao = "Năm " + this.dtpNam.Value.Year.ToString();
					fromDate = new DateTime(this.dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
					toDate = new DateTime(this.dtpNam.Value.Year, 12, 31).ToString("dd/MM/yyyy");
				}
				else
				{
					fromDate = this.dtFromDate.Value.ToString("dd/MM/yyyy");
					toDate = this.dtToDate.Value.ToString("dd/MM/yyyy");
				}
				DataTable dataTable = BAOCAO_THUOC.ThuocBaocaohuychot(fromDate, toDate, new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue)), nhomThuoc, new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), Utility.Bool2byte(this.optHuychot.Checked));
				Utility.SetDataSourceForDataGridEx(this.grdList, dataTable, true, true, "1=1", "");
				THU_VIEN_CHUNG.CreateXML(dataTable, "baocao_xuatnhapton_theoquy.xml");
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					thuoc_baocao.Baocaohuychot(dataTable, this.KIEU_THUOC_VT, this.baocaO_TIEUDE1.TIEUDE, dieukienbaocao, this.chkTheoNhomThuoc.Checked);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00051B74 File Offset: 0x0004FD74
		private void frm_baocao_huychot_theoquy_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x0600029F RID: 671 RVA: 0x00051BD9 File Offset: 0x0004FDD9
		private void cmdBaoCao_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00051BDC File Offset: 0x0004FDDC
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

		// Token: 0x060002A1 RID: 673 RVA: 0x00051CEC File Offset: 0x0004FEEC
		private void frm_baocao_huychot_theoquy_KeyDown_1(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00051CEF File Offset: 0x0004FEEF
		private void cmdGetDataDrug_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00051CF4 File Offset: 0x0004FEF4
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

		// Token: 0x060002A4 RID: 676 RVA: 0x00051D7C File Offset: 0x0004FF7C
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

		// Token: 0x060002A5 RID: 677 RVA: 0x00051FD4 File Offset: 0x000501D4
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

		// Token: 0x04000475 RID: 1141
		private HisDuocProperties HisDuocProperties;

		// Token: 0x04000476 RID: 1142
		private string KIEU_THUOC_VT = "THUOC";

		// Token: 0x04000477 RID: 1143
		private TDmucKho _item = null;

		// Token: 0x04000478 RID: 1144
		private bool allowChanged = false;

		// Token: 0x04000479 RID: 1145
		private string KieuKho = "";

		// Token: 0x0400047A RID: 1146
		private DataTable m_dtDrugData = new DataTable();
	}
}
