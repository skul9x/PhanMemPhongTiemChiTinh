using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000DC RID: 220
	public partial class frm_InPhieudieutri : Form
	{
		// Token: 0x06001470 RID: 5232 RVA: 0x0028DE64 File Offset: 0x0028C064
		public frm_InPhieudieutri()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.cauhinh();
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x0028DED6 File Offset: 0x0028C0D6
		private void InitEvents()
		{
			this.cboKhoanoitru.SelectedIndexChanged += this.cboKhoanoitru_SelectedIndexChanged;
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x0028DEF4 File Offset: 0x0028C0F4
		private void cboKhoanoitru_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnLoaded)
			{
				string idkhoanoitru = Utility.sDbnull(this.cboKhoanoitru.SelectedValue, globalVariables.idKhoatheoMay.ToString());
				bool obj = globalVariables.IsAdmin || (globalVariablesPrivate.objNhanvien != null && Utility.Coquyen("quyen_xemphieudieutricuabacsinoitrukhac"));
				this.m_dtPhieudieutri = new KCB_THAMKHAM().NoitruTimkiemphieudieutriTheoluotkham(Utility.Bool2byte(obj), "01/01/1900", this.objLuotkham.MaLuotkham, (int)this.objLuotkham.IdBenhnhan, idkhoanoitru, 0);
				this._rowFilter = "1=1";
				if (!this.chkHienthiCaDaIn.Checked)
				{
					this._rowFilter = string.Format("{0}={1}", NoitruPhieudieutri.Columns.TthaiIn, 0);
				}
				Utility.SetDataSourceForDataGridEx_Basic(this.grdList, this.m_dtPhieudieutri, false, true, this._rowFilter, NoitruPhieudieutri.Columns.NgayDieutri + " desc");
			}
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x0028DFE4 File Offset: 0x0028C1E4
		private void cauhinh()
		{
			try
			{
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x0028E00C File Offset: 0x0028C20C
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001475 RID: 5237 RVA: 0x0028E018 File Offset: 0x0028C218
		private void frm_InPhieudieutri_Load(object sender, EventArgs e)
		{
			DataBinding.BindDataCombox(this.cboKhoanoitru, THU_VIEN_CHUNG.LaydanhsachKhoanoitruTheoBacsi(globalVariables.UserName, Utility.Bool2byte(globalVariables.IsAdmin), 1), DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Chọn khoa nội trú---", false);
			this.cboKhoanoitru.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoanoitru, globalVariables.idKhoatheoMay.ToString());
			this.m_blnLoaded = true;
			string idkhoanoitru = Utility.sDbnull(this.cboKhoanoitru.SelectedValue, globalVariables.idKhoatheoMay.ToString());
			bool obj = Utility.Coquyen("quyen_xemphieudieutricuabacsinoitrukhac");
			this.m_dtPhieudieutri = new KCB_THAMKHAM().NoitruTimkiemphieudieutriTheoluotkham(Utility.Bool2byte(obj), "01/01/1900", this.objLuotkham.MaLuotkham, (int)this.objLuotkham.IdBenhnhan, idkhoanoitru, 0);
			this._rowFilter = "1=1";
			if (!this.chkHienthiCaDaIn.Checked)
			{
				this._rowFilter = string.Format("{0}={1}", NoitruPhieudieutri.Columns.TthaiIn, 0);
			}
			Utility.SetDataSourceForDataGridEx_Basic(this.grdList, this.m_dtPhieudieutri, false, true, this._rowFilter, NoitruPhieudieutri.Columns.NgayDieutri + " desc");
			this.grdList.MoveFirst();
			this.grdList.CheckAllRecords();
		}

		// Token: 0x06001476 RID: 5238 RVA: 0x0028E154 File Offset: 0x0028C354
		private void chkHienthiCaDaIn_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				this._rowFilter = "1=1";
				if (!this.chkHienthiCaDaIn.Checked)
				{
					this._rowFilter = string.Format("{0}={1}", NoitruPhieudieutri.Columns.TthaiIn, 0);
				}
				this.m_dtPhieudieutri.DefaultView.RowFilter = "1=1";
				this.m_dtPhieudieutri.DefaultView.RowFilter = this._rowFilter;
				this.m_dtPhieudieutri.AcceptChanges();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001477 RID: 5239 RVA: 0x0028E1EC File Offset: 0x0028C3EC
		private void grdList_CellUpdated(object sender, ColumnActionEventArgs e)
		{
		}

		// Token: 0x06001478 RID: 5240 RVA: 0x0028E1EF File Offset: 0x0028C3EF
		private void grdList_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x0028E1F2 File Offset: 0x0028C3F2
		private void cmdInDieuTri_Click(object sender, EventArgs e)
		{
			this.INPHIEU_DIEUTRI();
		}

		// Token: 0x0600147A RID: 5242 RVA: 0x0028E2BC File Offset: 0x0028C4BC
		private void INPHIEU_DIEUTRI()
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					Utility.ShowMsg("Bạn cần chọn ít nhất một phiếu điều trị để in ", "Thông báo", MessageBoxIcon.Asterisk);
				}
				else
				{
					if (this.grdList.GetCheckedRows().Length <= 0)
					{
						this.grdList.CurrentRow.IsChecked = true;
					}
					StringBuilder stringBuilder = new StringBuilder("-1");
					foreach (GridEXRow gridEXRow in this.grdList.GetCheckedRows())
					{
						stringBuilder.Append(",");
						stringBuilder.Append(gridEXRow.Cells[NoitruPhieudieutri.Columns.IdPhieudieutri].Value.ToString());
						gridEXRow.BeginEdit();
						gridEXRow.Cells[NoitruPhieudieutri.Columns.TthaiIn].Value = 1;
						gridEXRow.EndEdit();
					}
					this.grdList.UpdateData();
					this.m_dtPhieudieutri.AcceptChanges();
					DataSet dataSet = new noitru_phieudieutri().NoitruLaythongtinphieudieutriIn(stringBuilder.ToString());
					DataTable dataTable = dataSet.Tables[0];
					THU_VIEN_CHUNG.CreateXML(dataTable, "noitru_phieudieutri");
					using (IEnumerator enumerator = dataTable.Rows.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							DataRow row = (DataRow)enumerator.Current;
							StringBuilder stringBuilder2 = new StringBuilder("");
							if (this.chkInYLenhThuocCLS.Checked)
							{
								List<DataRow> list = (from chidinh in dataSet.Tables[1].AsEnumerable()
								where Utility.Int32Dbnull(chidinh["id_phieudieutri"]) == Utility.Int32Dbnull(row["id_phieudieutri"]) && Utility.Int32Dbnull(chidinh["id_loaithanhtoan"]) == Utility.Int32Dbnull(KieuLoaiThanhToan.CLS)
								select chidinh).ToList<DataRow>();
								if (list.Any<DataRow>())
								{
									foreach (DataRow dataRow in list)
									{
										stringBuilder2.Append("<p>");
										stringBuilder2.Append(string.Format("<b>{0}</b>", Utility.sDbnull(dataRow["TEN"])));
										stringBuilder2.Append(" , ");
										stringBuilder2.Append(Utility.sDbnull(dataRow["SOLUONG"]));
										stringBuilder2.Append("</p>");
									}
								}
								list = (from chidinh in dataSet.Tables[1].AsEnumerable()
								where Utility.Int32Dbnull(chidinh["id_phieudieutri"]) == Utility.Int32Dbnull(row["id_phieudieutri"]) && Utility.Int32Dbnull(chidinh["id_loaithanhtoan"]) == Utility.Int32Dbnull(KieuLoaiThanhToan.Thuoc)
								select chidinh).ToList<DataRow>();
								if (list.Any<DataRow>())
								{
									stringBuilder2.Append("</br>");
									foreach (DataRow dataRow in list)
									{
										stringBuilder2.Append("<p>");
										stringBuilder2.Append(string.Format("<b>{0}</b>", Utility.sDbnull(dataRow["TEN"])));
										stringBuilder2.Append("<span > X</span> ");
										stringBuilder2.Append(Utility.sDbnull(dataRow["SOLUONG"]));
										stringBuilder2.Append(" ");
										stringBuilder2.Append(Utility.sDbnull(dataRow["DONVI"]));
										stringBuilder2.Append("</br>");
										stringBuilder2.Append(string.Format("{0}", dataRow["sDesc"]));
										stringBuilder2.Append("</p>");
									}
								}
								stringBuilder2.Append("</br> ");
								stringBuilder2.Append("</br> ");
								stringBuilder2.Append(string.Format("Người lập y lệnh : {0}", Utility.sDbnull(row["ten_bacsidieutri"])));
								stringBuilder2.Append("</br> ");
								row["YLENH"] = stringBuilder2.ToString();
							}
							else
							{
								stringBuilder2.Append("</br> ");
								stringBuilder2.Append("</br> ");
								stringBuilder2.Append(string.Format("Người lập y lệnh {0}", Utility.sDbnull(row["ten_bacsidieutri"])));
								stringBuilder2.Append("</br> ");
								row["YLENH"] = stringBuilder2.ToString();
							}
						}
					}
					Utility.UpdateLogotoDatatable(ref dataTable);
					dataTable.AcceptChanges();
					frm_InPhieudieutri.InphieuDieuTri(dataTable, this.dtNgayInPhieu.Value);
					foreach (GridEXRow gridEXRow in this.grdList.GetCheckedRows())
					{
						gridEXRow.BeginEdit();
						gridEXRow.Cells[NoitruPhieudieutri.Columns.TthaiIn].Value = 1;
						gridEXRow.EndEdit();
					}
					this.grdList.UpdateData();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x0028E874 File Offset: 0x0028CA74
		public static void InphieuDieuTri(DataTable dtPrint, DateTime ngayin)
		{
			string pVal = "";
			string path = "";
			ReportDocument report = Utility.GetReport("noitru_phieudieutri", ref pVal, ref path);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview("IN PHIẾU ĐIỀU TRỊ", report, true, true);
				report.SetDataSource(dtPrint);
				frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
				frmPrintPreview.mv_sReportCode = "noitru_phieudieutri";
				Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
				Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTime(ngayin));
				Utility.SetParameterValue(report, "sTitleReport", pVal);
				Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
				frmPrintPreview.crptViewer.ReportSource = report;
				frmPrintPreview.ShowDialog();
				frmPrintPreview.Dispose();
			}
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x0028E94C File Offset: 0x0028CB4C
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._NoitruProperties);
			frm_Properties.ShowDialog();
			this.cauhinh();
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x0028E974 File Offset: 0x0028CB74
		private void frm_InPhieudieutri_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F4 || (e.Control && e.KeyCode == Keys.P) || e.KeyCode == Keys.P)
			{
				this.cmdInDieuTri.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
		}

		// Token: 0x04002309 RID: 8969
		private string _rowFilter = "1=1";

		// Token: 0x0400230A RID: 8970
		public DataTable m_dtPhieuDieuTriChonIn = new DataTable();

		// Token: 0x0400230B RID: 8971
		public KcbLuotkham objLuotkham;

		// Token: 0x0400230C RID: 8972
		public DataTable m_dtPhieudieutri = new DataTable();

		// Token: 0x0400230D RID: 8973
		private bool m_blnLoaded = false;
	}
}
