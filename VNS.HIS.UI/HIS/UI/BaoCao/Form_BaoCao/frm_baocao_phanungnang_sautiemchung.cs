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
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000025 RID: 37
	public partial class frm_baocao_phanungnang_sautiemchung : Form
	{
		// Token: 0x06000229 RID: 553 RVA: 0x00044018 File Offset: 0x00042218
		public frm_baocao_phanungnang_sautiemchung(string args)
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
			this.ma_loaithuoc = args.Split(new char[]
			{
				'-'
			})[2];
			this.ma_nhomthuoc = args.Split(new char[]
			{
				'-'
			})[3];
			this.dtNgayIn.Value = (this.dtFromDate.Value = (this.dtToDate.Value = (this.dtpNam.Value = globalVariables.SysDate)));
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_baocao_phanungnang_sautiemchung_Load;
			this.cmdBaoCao.Click += this.cmdBaoCao_Click;
			base.KeyDown += this.frm_baocao_phanungnang_sautiemchung_KeyDown;
			this.txtLoaithuoc._OnSelectionChanged += this.txtLoaithuoc__OnSelectionChanged;
			this.txtLoaithuoc._OnEnterMe += this.txtLoaithuoc__OnEnterMe;
			this.chkTheoNhomThuoc.CheckedChanged += this.chkTheoNhomThuoc_CheckedChanged;
			this.optThang.CheckedChanged += this._CheckedChanged;
			this.optQuy.CheckedChanged += this._CheckedChanged;
			this.optNam.CheckedChanged += this._CheckedChanged;
			this.txtGioitinh._OnShowData += this.txtGioitinh__OnShowData;
			this.gridEXExporter1.GridEX = this.grdList;
			this.CauHinh();
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00044250 File Offset: 0x00042450
		private void txtGioitinh__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtGioitinh.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtGioitinh.myCode;
				this.txtGioitinh.Init();
				this.txtGioitinh.SetCode(myCode);
				this.txtGioitinh.Focus();
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x000442B3 File Offset: 0x000424B3
		private void _CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00044440 File Offset: 0x00042640
		private void UpdateGroup()
		{
			try
			{
				if (this.m_dtReport != null && this.m_dtReport.Columns.Count > 0)
				{
					var enumerable = from x in this.m_dtReport.AsEnumerable()
					group x by x.Field("tennhom") into g
					select new
					{
						Key = g.Key,
						Count = g.Count<DataRow>()
					};
					if (this.chkTheoNhomThuoc.Checked)
					{
						if (this.grdList.RootTable.Groups.Count <= 0)
						{
							GridEXColumn column = this.grdList.RootTable.Columns["tennhom"];
							GridEXGroup group = new GridEXGroup(column);
							this.grdList.RootTable.Groups.Add(group);
						}
					}
					else
					{
						GridEXColumn column = this.grdList.RootTable.Columns["tennhom"];
						GridEXGroup group = new GridEXGroup(column);
						this.grdList.RootTable.Groups.Clear();
					}
					this.grdList.UpdateData();
					this.grdList.Refresh();
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x000445B0 File Offset: 0x000427B0
		private void modifyTieude()
		{
			if (this.chkTheoNhomThuoc.Checked)
			{
				this.baocaO_TIEUDE1.Init("vacxin_baocao_phanungnang_sautiemchung_theonhom");
				this.grdList.BringToFront();
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vacxin_baocao_phanungnang_sautiemchung");
				this.grdList.BringToFront();
			}
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00044610 File Offset: 0x00042810
		private void chkTheoNhomThuoc_CheckedChanged(object sender, EventArgs e)
		{
			this.modifyTieude();
			this.UpdateGroup();
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00044621 File Offset: 0x00042821
		private void txtLoaithuoc__OnEnterMe()
		{
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00044624 File Offset: 0x00042824
		private void txtLoaithuoc__OnSelectionChanged()
		{
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00044627 File Offset: 0x00042827
		private void BindThuocVT()
		{
			this.AutocompleteThuoc();
			this.AutocompleteLoaithuoc();
		}

		// Token: 0x06000232 RID: 562 RVA: 0x000446CC File Offset: 0x000428CC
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

		// Token: 0x06000233 RID: 563 RVA: 0x000449C4 File Offset: 0x00042BC4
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

		// Token: 0x06000234 RID: 564 RVA: 0x00044A6C File Offset: 0x00042C6C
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

		// Token: 0x06000235 RID: 565 RVA: 0x00044AD8 File Offset: 0x00042CD8
		private void CauHinh()
		{
			this.HisDuocProperties = PropertyLib._HisDuocProperties;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00044AE6 File Offset: 0x00042CE6
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00044AF0 File Offset: 0x00042CF0
		private void frm_baocao_phanungnang_sautiemchung_Load(object sender, EventArgs e)
		{
			this.txtGioitinh.Init();
			if (this.KIEU_THUOC_VT.Contains("THUOC"))
			{
				this.baocaO_TIEUDE1.Init("vacxin_baocao_phanungnang_sautiemchung");
				if (!(this.KieuKho == "ALL"))
				{
					DataTable dataTable = (this.KieuKho == "CHAN") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE();
				}
				else
				{
					CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA();
				}
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vacxin_baocao_phanungnang_sautiemchung");
				if (!(this.KieuKho == "ALL"))
				{
					if (!(this.KieuKho == "CHAN"))
					{
						CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
						{
							"TATCA",
							"NGOAITRU",
							"NOITRU"
						});
					}
					else
					{
						CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
					}
				}
				else
				{
					CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_TATCA();
				}
			}
			DataTable dataTable2 = new Select().From(DmucLoaithuoc.Schema).Where(DmucLoaithuoc.Columns.KieuThuocvattu).IsEqualTo(this.KIEU_THUOC_VT).OrderAsc(new string[]
			{
				DmucLoaithuoc.Columns.SttHthi
			}).ExecuteDataSet().Tables[0];
			this.allowChanged = true;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00044C40 File Offset: 0x00042E40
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
				this.m_dtReport = BAOCAO_THUOC.VacxinBaocaoPhanungnangSautiemchung(fromDate, toDate, Utility.DoTrim(this.txtTenBN.Text), new byte?(Utility.ByteDbnull(this.txtGioitinh.myCode, 3)), nhomThuoc, new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)));
				string defaultViewSort = "stt_hthi_loaithuoc,tenthuoc_bietduoc";
				Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtReport, true, true, "1=1", defaultViewSort);
				this.UpdateGroup();
				THU_VIEN_CHUNG.CreateXML(this.m_dtReport, "vacxin_baocao_phanungnang_sautiemchung.xml");
				if (this.m_dtReport.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					thuoc_baocao.BaocaoPhanungnangSautiemchung(this.m_dtReport, this.dtNgayIn.Value, fromDateToDate, this.chkTheoNhomThuoc.Checked);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x000453F0 File Offset: 0x000435F0
		private void frm_baocao_phanungnang_sautiemchung_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x0600023A RID: 570 RVA: 0x00045455 File Offset: 0x00043655
		private void cmdBaoCao_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00045458 File Offset: 0x00043658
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

		// Token: 0x0600023C RID: 572 RVA: 0x00045568 File Offset: 0x00043768
		private void frm_baocao_phanungnang_sautiemchung_KeyDown_1(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0004556B File Offset: 0x0004376B
		private void cmdGetDataDrug_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x040003CD RID: 973
		private DataTable m_dtReport = null;

		// Token: 0x040003CE RID: 974
		private HisDuocProperties HisDuocProperties;

		// Token: 0x040003CF RID: 975
		private string KIEU_THUOC_VT = "THUOC";

		// Token: 0x040003D0 RID: 976
		private TDmucKho _item = null;

		// Token: 0x040003D1 RID: 977
		private bool allowChanged = false;

		// Token: 0x040003D2 RID: 978
		private string KieuKho = "";

		// Token: 0x040003D3 RID: 979
		private string ma_loaithuoc = "ALL";

		// Token: 0x040003D4 RID: 980
		private string ma_nhomthuoc = "ALL";

		// Token: 0x040003D5 RID: 981
		private DataTable m_dtDrugData = new DataTable();
	}
}
