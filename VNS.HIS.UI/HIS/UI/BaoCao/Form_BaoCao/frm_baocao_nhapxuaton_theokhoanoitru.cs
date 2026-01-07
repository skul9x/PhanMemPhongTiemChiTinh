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
	// Token: 0x02000028 RID: 40
	public partial class frm_baocao_nhapxuaton_theokhoanoitru : Form
	{
		// Token: 0x06000279 RID: 633 RVA: 0x0004D9B4 File Offset: 0x0004BBB4
		public frm_baocao_nhapxuaton_theokhoanoitru(string args)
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
			base.Load += this.frm_baocao_nhapxuaton_theokhoanoitru_Load;
			this.cmdBaoCao.Click += this.cmdBaoCao_Click;
			base.KeyDown += this.frm_baocao_nhapxuaton_theokhoanoitru_KeyDown;
			this.txtLoaithuoc._OnSelectionChanged += this.txtLoaithuoc__OnSelectionChanged;
			this.txtLoaithuoc._OnEnterMe += this.txtLoaithuoc__OnEnterMe;
			this.chkTheoNhomThuoc.CheckedChanged += this.chkTheoNhomThuoc_CheckedChanged;
			this.optThang.CheckedChanged += this._CheckedChanged;
			this.optQuy.CheckedChanged += this._CheckedChanged;
			this.optNam.CheckedChanged += this._CheckedChanged;
			this.gridEXExporter1.GridEX = this.grdList;
			this.CauHinh();
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0004DB81 File Offset: 0x0004BD81
		private void _CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0004DB84 File Offset: 0x0004BD84
		private void modifyTieude()
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				if (this.chkTheoNhomThuoc.Checked)
				{
					this.baocaO_TIEUDE1.Init("thuoc_baocao_nhapxuatton_theokhoanoitru_theonhom");
					this.grdList.BringToFront();
				}
				else
				{
					this.baocaO_TIEUDE1.Init("thuoc_baocao_nhapxuatton_theokhoanoitru");
					this.grdList.BringToFront();
				}
			}
			else if (this.chkTheoNhomThuoc.Checked)
			{
				this.baocaO_TIEUDE1.Init("vt_baocao_nhapxuatton_theokhoanoitru_theonhom");
				this.grdList.BringToFront();
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vt_baocao_nhapxuatton_theokhoanoitru");
				this.grdList.BringToFront();
			}
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0004DC53 File Offset: 0x0004BE53
		private void chkTheoNhomThuoc_CheckedChanged(object sender, EventArgs e)
		{
			this.modifyTieude();
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0004DC5D File Offset: 0x0004BE5D
		private void txtLoaithuoc__OnEnterMe()
		{
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0004DC60 File Offset: 0x0004BE60
		private void txtLoaithuoc__OnSelectionChanged()
		{
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0004DC63 File Offset: 0x0004BE63
		private void BindThuocVT()
		{
			this.AutocompleteThuoc();
			this.AutocompleteLoaithuoc();
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0004DD08 File Offset: 0x0004BF08
		private void AutocompleteLoaithuoc()
		{
			DataTable dataTable = null;
			try
			{
				dataTable = new Select().From(DmucLoaithuoc.Schema).Where(DmucLoaithuoc.KieuThuocvattuColumn).IsEqualTo(this.KIEU_THUOC_VT).ExecuteDataSet().Tables[0];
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

		// Token: 0x06000281 RID: 641 RVA: 0x0004E000 File Offset: 0x0004C200
		private void AutocompleteThuoc()
		{
			try
			{
				DataTable dataTable = new Select().From(DmucThuoc.Schema).Where(DmucThuoc.KieuThuocvattuColumn).IsEqualTo(this.KIEU_THUOC_VT).And(DmucThuoc.TrangThaiColumn).IsEqualTo(1).ExecuteDataSet().Tables[0];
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

		// Token: 0x06000282 RID: 642 RVA: 0x0004E0A8 File Offset: 0x0004C2A8
		private void CauHinh()
		{
			this.HisDuocProperties = PropertyLib._HisDuocProperties;
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0004E0B6 File Offset: 0x0004C2B6
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0004E0C0 File Offset: 0x0004C2C0
		private void frm_baocao_nhapxuaton_theokhoanoitru_Load(object sender, EventArgs e)
		{
			DataTable dataTable = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
			this.txtKhoanoitru.Init(dataTable, new List<string>
			{
				DmucKhoaphong.Columns.IdKhoaphong,
				DmucKhoaphong.Columns.MaKhoaphong,
				DmucKhoaphong.Columns.TenKhoaphong
			});
			DataTable dataTable2 = new Select().From(DmucLoaithuoc.Schema).Where(DmucLoaithuoc.Columns.KieuThuocvattu).IsEqualTo(this.KIEU_THUOC_VT).OrderAsc(new string[]
			{
				DmucLoaithuoc.Columns.SttHthi
			}).ExecuteDataSet().Tables[0];
			this.allowChanged = true;
			this.cboThang.SelectedIndex = globalVariables.SysDate.Month - 1;
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0004E17C File Offset: 0x0004C37C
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
				DataTable dataTable = BAOCAO_THUOC.ThuocNoitruBaocaonhapxuattonTheokhoa(fromDate, toDate, new int?(Utility.Int32Dbnull(this.txtKhoanoitru.MyID, -1)), nhomThuoc, new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), this.KIEU_THUOC_VT, new int?(this.chkBiendong.Checked ? 1 : 0));
				Utility.SetDataSourceForDataGridEx(this.grdList, dataTable, true, true, "1=1", "");
				THU_VIEN_CHUNG.CreateXML(dataTable, "baocao_xuatnhapton_theokhoanoitru.xml");
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					thuoc_baocao.BaocaoNhapxuattonTheoKhoanoitru(dataTable, this.KIEU_THUOC_VT, this.baocaO_TIEUDE1.TIEUDE, tondau, toncuoi, this.dtNgayIn.Value, fromDateToDate, this.txtKhoanoitru.Text, this.chkTheoNhomThuoc.Checked);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0004E93C File Offset: 0x0004CB3C
		private void frm_baocao_nhapxuaton_theokhoanoitru_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06000287 RID: 647 RVA: 0x0004E9A1 File Offset: 0x0004CBA1
		private void cmdBaoCao_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0004E9A4 File Offset: 0x0004CBA4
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

		// Token: 0x06000289 RID: 649 RVA: 0x0004EAB4 File Offset: 0x0004CCB4
		private void frm_baocao_nhapxuaton_theokhoanoitru_KeyDown_1(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0004EAB7 File Offset: 0x0004CCB7
		private void cmdGetDataDrug_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0400044E RID: 1102
		private HisDuocProperties HisDuocProperties;

		// Token: 0x0400044F RID: 1103
		private string KIEU_THUOC_VT = "THUOC";

		// Token: 0x04000450 RID: 1104
		private TDmucKho _item = null;

		// Token: 0x04000451 RID: 1105
		private bool allowChanged = false;

		// Token: 0x04000452 RID: 1106
		private string KieuKho = "";

		// Token: 0x04000453 RID: 1107
		private DataTable m_dtDrugData = new DataTable();
	}
}
