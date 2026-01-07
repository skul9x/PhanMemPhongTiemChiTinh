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
	// Token: 0x02000027 RID: 39
	public partial class frm_baocao_tinhhinhsudung_vacxin : Form
	{
		// Token: 0x0600025C RID: 604 RVA: 0x0004A608 File Offset: 0x00048808
		public frm_baocao_tinhhinhsudung_vacxin(string args)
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
			base.Load += this.frm_baocao_tinhhinhsudung_vacxin_Load;
			this.cmdBaoCao.Click += this.cmdBaoCao_Click;
			base.KeyDown += this.frm_baocao_tinhhinhsudung_vacxin_KeyDown;
			this.cboKho.SelectedIndexChanged += this.cboKho_SelectedIndexChanged;
			this.chkTheoNhomThuoc.CheckedChanged += this.chkTheoNhomThuoc_CheckedChanged;
			this.optThang.CheckedChanged += this._CheckedChanged;
			this.optQuy.CheckedChanged += this._CheckedChanged;
			this.optNam.CheckedChanged += this._CheckedChanged;
			this.gridEXExporter1.GridEX = this.grdList;
			this.CauHinh();
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0004A810 File Offset: 0x00048A10
		private void _CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0004A854 File Offset: 0x00048A54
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

		// Token: 0x0600025F RID: 607 RVA: 0x0004A9C4 File Offset: 0x00048BC4
		private void modifyTieude()
		{
			if (this.chkTheoNhomThuoc.Checked)
			{
				this.baocaO_TIEUDE1.Init("vacxin_baocao_tinhinhsudung_theonhom");
				this.grdList.BringToFront();
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vacxin_baocao_tinhinhsudung");
				this.grdList.BringToFront();
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0004AA24 File Offset: 0x00048C24
		private void chkTheoNhomThuoc_CheckedChanged(object sender, EventArgs e)
		{
			this.modifyTieude();
			this.UpdateGroup();
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0004AA35 File Offset: 0x00048C35
		private void txtLoaithuoc__OnEnterMe()
		{
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0004AA38 File Offset: 0x00048C38
		private void txtLoaithuoc__OnSelectionChanged()
		{
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0004AA3C File Offset: 0x00048C3C
		private void cboKho_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.allowChanged)
			{
				this.SelectStock();
			}
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0004AA60 File Offset: 0x00048C60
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

		// Token: 0x06000265 RID: 613 RVA: 0x0004AAE5 File Offset: 0x00048CE5
		private void BindThuocVT()
		{
			this.AutocompleteThuoc();
			this.AutocompleteLoaithuoc();
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0004AAF8 File Offset: 0x00048CF8
		private void AutocompleteLoaithuoc()
		{
			DataTable dataTable = SPs.ThuocLayDanhmucLoaiThuocTheokho(new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue, -1))).GetDataSet().Tables[0];
			this.txtLoaithuoc.Init(dataTable, new List<string>
			{
				DmucLoaithuoc.Columns.IdLoaithuoc,
				DmucLoaithuoc.Columns.MaLoaithuoc,
				DmucLoaithuoc.Columns.TenLoaithuoc
			});
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0004AB70 File Offset: 0x00048D70
		private void AutocompleteThuoc()
		{
			try
			{
				DataTable dataTable = SPs.ThuocLayDanhmucThuocTheokho(new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue, -1))).GetDataSet().Tables[0];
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

		// Token: 0x06000268 RID: 616 RVA: 0x0004ABFC File Offset: 0x00048DFC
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

		// Token: 0x06000269 RID: 617 RVA: 0x0004AC68 File Offset: 0x00048E68
		private void CauHinh()
		{
			this.HisDuocProperties = PropertyLib._HisDuocProperties;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0004AC76 File Offset: 0x00048E76
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0004AC80 File Offset: 0x00048E80
		private void frm_baocao_tinhhinhsudung_vacxin_Load(object sender, EventArgs e)
		{
			DataTable data;
			if (this.KIEU_THUOC_VT.Contains("THUOC"))
			{
				this.baocaO_TIEUDE1.Init("vacxin_baocao_tinhinhsudung");
				data = ((this.KieuKho == "ALL") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA() : ((this.KieuKho == "CHAN") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE()));
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vt_baocao_tinhinhsudungvacxin");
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

		// Token: 0x0600026C RID: 620 RVA: 0x0004ADE8 File Offset: 0x00048FE8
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
				this.m_dtReport = BAOCAO_THUOC.VacxinBaocaotinhinhsudung(fromDate, toDate, new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue)), nhomThuoc, new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), new int?(this.chkBiendong.Checked ? 1 : 0));
				string defaultViewSort = "stt_hthi_nhom,tenbietduoc";
				Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtReport, true, true, "1=1", defaultViewSort);
				this.UpdateGroup();
				THU_VIEN_CHUNG.CreateXML(this.m_dtReport, "vacxin_baocao_tinhinhsudung.xml");
				if (this.m_dtReport.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					thuoc_baocao.BaocaotinhinhsudungVacxin(this.m_dtReport, this.KIEU_THUOC_VT, this.baocaO_TIEUDE1.TIEUDE, tondau, toncuoi, this.dtNgayIn.Value, fromDateToDate, Utility.sDbnull(this.cboKho.Text), this.chkTheoNhomThuoc.Checked);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0004B5D4 File Offset: 0x000497D4
		private void frm_baocao_tinhhinhsudung_vacxin_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x0600026E RID: 622 RVA: 0x0004B639 File Offset: 0x00049839
		private void cmdBaoCao_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0004B63C File Offset: 0x0004983C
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

		// Token: 0x06000270 RID: 624 RVA: 0x0004B74C File Offset: 0x0004994C
		private void frm_baocao_tinhhinhsudung_vacxin_KeyDown_1(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0004B74F File Offset: 0x0004994F
		private void cmdGetDataDrug_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0004B754 File Offset: 0x00049954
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

		// Token: 0x06000273 RID: 627 RVA: 0x0004B7DC File Offset: 0x000499DC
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

		// Token: 0x06000274 RID: 628 RVA: 0x0004BA34 File Offset: 0x00049C34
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

		// Token: 0x04000423 RID: 1059
		private DataTable m_dtReport = null;

		// Token: 0x04000424 RID: 1060
		private HisDuocProperties HisDuocProperties;

		// Token: 0x04000425 RID: 1061
		private string KIEU_THUOC_VT = "THUOC";

		// Token: 0x04000426 RID: 1062
		private TDmucKho _item = null;

		// Token: 0x04000427 RID: 1063
		private bool allowChanged = false;

		// Token: 0x04000428 RID: 1064
		private string KieuKho = "";

		// Token: 0x04000429 RID: 1065
		private string ma_loaithuoc = "ALL";

		// Token: 0x0400042A RID: 1066
		private string ma_nhomthuoc = "ALL";

		// Token: 0x0400042B RID: 1067
		private DataTable m_dtDrugData = new DataTable();
	}
}
