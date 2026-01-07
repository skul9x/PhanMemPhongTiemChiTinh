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

namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000030 RID: 48
	public partial class frm_baocao_nhapthuoctheoNhacungcap : Form
	{
		// Token: 0x06000312 RID: 786 RVA: 0x00061FA4 File Offset: 0x000601A4
		public frm_baocao_nhapthuoctheoNhacungcap(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
			base.KeyPreview = true;
			this.dtNgayIn.Value = (this.dtFromDate.Value = (this.dtToDate.Value = globalVariables.SysDate));
			this.txtLoaithuoc._OnSelectionChanged += this.txtLoaithuoc__OnSelectionChanged;
			this.txtLoaithuoc._OnEnterMe += this.txtLoaithuoc__OnEnterMe;
			base.KeyDown += this.frm_baocao_nhapthuoctheoNhacungcap_KeyDown;
			this.chkPhieuvay.CheckedChanged += this.chkPhieuvay_CheckedChanged;
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00062080 File Offset: 0x00060280
		private void chkPhieuvay_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkPhieuvay.Checked)
			{
				if (this.KIEU_THUOC_VT == "THUOC")
				{
					this.baocaO_TIEUDE1.Init("thuoc_baocao_vaythuoc");
				}
				else
				{
					this.baocaO_TIEUDE1.Init("vt_baocao_vayvattu");
				}
			}
			else if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.baocaO_TIEUDE1.Init("thuoc_baocao_nhapkho_theonhacungcap");
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vt_baocao_nhapkho_theonhacungcap");
			}
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0006211C File Offset: 0x0006031C
		private void txtLoaithuoc__OnEnterMe()
		{
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0006211F File Offset: 0x0006031F
		private void txtLoaithuoc__OnSelectionChanged()
		{
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00062124 File Offset: 0x00060324
		private void frm_baocao_nhapthuoctheoNhacungcap_Load(object sender, EventArgs e)
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.baocaO_TIEUDE1.Init("thuoc_baocao_nhapkho_theonhacungcap");
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vt_baocao_nhapkho_theonhacungcap");
			}
			this.txtNhacungcap.Init();
			DataBinding.BindData(this.cboKho, (this.KIEU_THUOC_VT == "THUOC") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA() : CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_TATCA(), TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho);
			this.AutocompleteThuoc();
			this.AutocompleteLoaithuoc();
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00062250 File Offset: 0x00060450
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

		// Token: 0x06000318 RID: 792 RVA: 0x00062548 File Offset: 0x00060748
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

		// Token: 0x06000319 RID: 793 RVA: 0x000625F0 File Offset: 0x000607F0
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600031A RID: 794 RVA: 0x000625FC File Offset: 0x000607FC
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00062630 File Offset: 0x00060830
		private void cmdBaoCao_Click(object sender, EventArgs e)
		{
			try
			{
				string text = Utility.DoTrim(this.txtNhacungcap.myCode);
				if (text == "")
				{
					text = "ALL";
				}
				DataTable dataTable = BAOCAO_THUOC.ThuocBaocaoThuoctheonhacungcap(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue)), text, this.KIEU_THUOC_VT, Utility.Bool2byte(this.chkPhieuvay.Checked));
				Utility.SetDataSourceForDataGridEx(this.grdList, dataTable, true, true, "1=1", "");
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					string fromDateToDate = Utility.FromToDateTime(this.dtFromDate.Text, this.dtToDate.Text);
					thuoc_baocao.baocao_nhapthuoctheo_nhacungcap(dataTable, (this.KIEU_THUOC_VT == "THUOC") ? "thuoc_baocao_nhapkho_theonhacungcap" : "vt_baocao_nhapkho_theonhacungcap", this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600031C RID: 796 RVA: 0x000627A8 File Offset: 0x000609A8
		private void frm_baocao_nhapthuoctheoNhacungcap_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x0600031D RID: 797 RVA: 0x00062810 File Offset: 0x00060A10
		private void cmdExportToExcel_Click(object sender, EventArgs e)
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

		// Token: 0x0400056F RID: 1391
		private DataTable m_dtDataNhaCungCap = new DataTable();

		// Token: 0x04000570 RID: 1392
		private string KIEU_THUOC_VT = "THUOC";
	}
}
