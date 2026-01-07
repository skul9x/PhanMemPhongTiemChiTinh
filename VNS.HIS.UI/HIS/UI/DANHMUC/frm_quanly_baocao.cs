using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200007B RID: 123
	public partial class frm_quanly_baocao : Form
	{
		// Token: 0x0600083C RID: 2108 RVA: 0x00118008 File Offset: 0x00116208
		public frm_quanly_baocao()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			this.cmdThoat.Click += this.btnExit_Click;
			this.cmdSua.Click += this.cmdSua_Click;
			this.cmdXoa.Click += this.cmdXoa_Click;
			this.grdList.ApplyingFilter += this.grdList_ApplyingFilter;
			this.grdList.DoubleClick += this.grdList_DoubleClick;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x001180E5 File Offset: 0x001162E5
		private void btnExit_Click(object sender, EventArgs e)
		{
			base.Dispose();
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x001180EF File Offset: 0x001162EF
		private void ModifyButtons()
		{
			this.cmdSua.Enabled = Utility.isValidGrid(this.grdList);
			this.cmdXoa.Enabled = Utility.isValidGrid(this.grdList);
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x00118120 File Offset: 0x00116320
		private void LoadDataReport()
		{
			try
			{
				this.dtReport = SPs.DanhmucLaydanhsachbaocaohethong().GetDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grdList, this.dtReport, true, true, "1=1", "stt_nhombaocao,ma_baocao");
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x00118184 File Offset: 0x00116384
		private void frm_quanly_baocao_Load(object sender, EventArgs e)
		{
			this.LoadDataReport();
			this.ModifyButtons();
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x00118198 File Offset: 0x00116398
		private void AddNew()
		{
			try
			{
				new frm_themmoi_baocao
				{
					objReport = new SysReport(),
					m_enAct = action.Insert,
					dt_data = this.dtReport,
					grdList = this.grdList
				}.ShowDialog();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x001181F8 File Offset: 0x001163F8
		private void Edit()
		{
			try
			{
				if (Utility.isValidGrid(this.grdList))
				{
					string keyID = this.grdList.CurrentRow.Cells[SysReport.Columns.MaBaocao].Value.ToString();
					SysReport objReport = new SysReport(keyID);
					new frm_themmoi_baocao
					{
						grdList = this.grdList,
						objReport = objReport,
						dt_data = this.dtReport,
						m_enAct = action.Update
					}.ShowDialog();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x001182DC File Offset: 0x001164DC
		private void Delete()
		{
			try
			{
				frm_quanly_baocao.<>c__DisplayClass2 CS$<>8__locals1 = new frm_quanly_baocao.<>c__DisplayClass2();
				if (Utility.isValidGrid(this.grdList))
				{
					CS$<>8__locals1.lstID = "";
					foreach (GridEXRow gridEXRow in this.grdList.GetCheckedRows())
					{
						string str = gridEXRow.Cells[SysReport.Columns.MaBaocao].Value.ToString();
						frm_quanly_baocao.<>c__DisplayClass2 CS$<>8__locals2 = CS$<>8__locals1;
						CS$<>8__locals2.lstID = CS$<>8__locals2.lstID + "," + str;
					}
					if (CS$<>8__locals1.lstID.Trim() == "")
					{
						CS$<>8__locals1.lstID = this.grdList.CurrentRow.Cells[SysReport.Columns.MaBaocao].Value.ToString();
					}
					if (CS$<>8__locals1.lstID.Length > 0)
					{
						if (SPs.DanhmucXoadanhsachbaocaohethong(CS$<>8__locals1.lstID).Execute() > 0)
						{
							Utility.ShowMsg("Xóa dữ liệu thành công", "Thông báo", MessageBoxIcon.Asterisk);
							CS$<>8__locals1.lstID = "," + CS$<>8__locals1.lstID + ",";
							DataTable dataTable = (from p in this.dtReport.AsEnumerable()
							where !CS$<>8__locals1.lstID.Contains("," + Utility.sDbnull(p[SysReport.Columns.MaBaocao]) + ",")
							select p).CopyToDataTable<DataRow>();
							this.dtReport = dataTable.Copy();
							Utility.SetDataSourceForDataGridEx(this.grdList, this.dtReport, true, true, "1=1", "stt_nhombaocao,ma_baocao");
						}
						else
						{
							Utility.ShowMsg("Xóa dữ liệu không thành công", "Thông báo", MessageBoxIcon.Asterisk);
						}
						this.ModifyButtons();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x001184CC File Offset: 0x001166CC
		private void cmdThemMoi_Click(object sender, EventArgs e)
		{
			this.AddNew();
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x001184D6 File Offset: 0x001166D6
		private void cmdSua_Click(object sender, EventArgs e)
		{
			this.Edit();
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x001184E0 File Offset: 0x001166E0
		private void grdList_DoubleClick(object sender, EventArgs e)
		{
			this.Edit();
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x001184EC File Offset: 0x001166EC
		private void cmdXoa_Click(object sender, EventArgs e)
		{
			if (Utility.AcceptQuestion("Bạn có muốn xóa thông tin bản ghi đang chọn không ?", "Thông báo", true))
			{
				this.Delete();
			}
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00118518 File Offset: 0x00116718
		private void frm_quanly_baocao_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdThoat.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.LoadDataReport();
			}
			if (e.Control && e.KeyCode == Keys.N)
			{
				this.cmdThemMoi.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.E)
			{
				this.cmdSua.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.D)
			{
				this.cmdXoa.PerformClick();
			}
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x001185F2 File Offset: 0x001167F2
		private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyButtons();
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x001185FC File Offset: 0x001167FC
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyButtons();
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x00118606 File Offset: 0x00116806
		private void cmdUpdateXml_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x0011860C File Offset: 0x0011680C
		private void cmdXML_Click(object sender, EventArgs e)
		{
			SysReportCollection sysReportCollection = new Select().From(SysReport.Schema).ExecuteAsCollection<SysReportCollection>();
			DataTable dataTable = sysReportCollection.ToDataTable();
			if (!Directory.Exists(this.PathFolder))
			{
				Directory.CreateDirectory(this.PathFolder);
			}
			string fileName = string.Format("{0}/{1}.xml", this.PathFolder, Utility.sDbnull("SysReportXML"));
			dataTable.WriteXml(fileName);
			Utility.ShowMsg("Xuất dữ liệu thành công", "Thông báo");
		}

		// Token: 0x04000F92 RID: 3986
		private DataTable dtReport;

		// Token: 0x04000F93 RID: 3987
		private string PathFolder = string.Format("{0}/{1}", Application.StartupPath, "System_Report");
	}
}
