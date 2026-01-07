using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000EB RID: 235
	public partial class frm_Xemtonghopchiphi : Form
	{
		// Token: 0x0600169B RID: 5787 RVA: 0x002CA0D0 File Offset: 0x002C82D0
		public frm_Xemtonghopchiphi(bool Khoanoitrutonghop, string idkhoanoitru)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.idkhoanoitru = idkhoanoitru;
			this.Khoanoitrutonghop = Khoanoitrutonghop;
			this.pnlCachthuchienthidulieu.Visible = !Khoanoitrutonghop;
			this.optAll.Checked = true;
			this.InitEvents();
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x002CA154 File Offset: 0x002C8354
		private void InitEvents()
		{
			base.Load += this.frm_Xemtonghopchiphi_Load;
			this.cmdExit.Click += this.cmdExit_Click;
			this.cmdRefresh.Click += this.cmdRefresh_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.optAll.CheckedChanged += this.optAll_CheckedChanged;
			this.optNoitru.CheckedChanged += this.optAll_CheckedChanged;
			this.optNgoaitru.CheckedChanged += this.optAll_CheckedChanged;
		}

		// Token: 0x0600169D RID: 5789 RVA: 0x002CA208 File Offset: 0x002C8408
		private void optAll_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.mv_blnHasloaded)
				{
					string rowFilter = "1=1";
					PropertyLib._ThanhtoanProperties.CachhienthidulieuNoitru = 0;
					if (this.optNoitru.Checked)
					{
						PropertyLib._ThanhtoanProperties.CachhienthidulieuNoitru = 1;
						rowFilter = "noi_tru=1";
					}
					if (this.optNgoaitru.Checked)
					{
						PropertyLib._ThanhtoanProperties.CachhienthidulieuNoitru = 2;
						rowFilter = "noi_tru=0";
					}
					this.m_dtChiPhiThanhtoan.DefaultView.RowFilter = rowFilter;
					this.m_dtChiPhiThanhtoan.AcceptChanges();
					PropertyLib.SaveProperty(PropertyLib._ThanhtoanProperties);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x002CA2C8 File Offset: 0x002C84C8
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.WaitNow(this);
				DataTable dataTable = SPs.NoitruTonghopChiphiRavien(this.objLuotkham.MaLuotkham, new int?((int)this.objLuotkham.IdBenhnhan), new byte?(Utility.Bool2byte(!this.Khoanoitrutonghop)), this.idkhoanoitru).GetDataSet().Tables[0];
				THU_VIEN_CHUNG.CreateXML(dataTable, "noitru_tonghopchiphiravien.XML");
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu cho báo cáo", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "1" || dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "0" || dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "4" || dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "8")
						{
							dataRow["ten_loaidichvu"] = string.Empty;
							dataRow["STT"] = 1;
							dataRow["id_loaidichvu"] = -1;
						}
						else if (dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "2")
						{
							string ma = Utility.sDbnull(dataRow["id_loaidichvu"], -1);
							DmucChung dmucChung = THU_VIEN_CHUNG.LaydoituongDmucChung("LOAIDICHVUCLS", ma);
							if (dmucChung != null)
							{
								dataRow["ten_loaidichvu"] = Utility.sDbnull(dmucChung.Ten);
								dataRow["STT"] = Utility.sDbnull(dmucChung.SttHthi);
							}
						}
						else if (dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "3")
						{
							int keyValue = Utility.Int32Dbnull(dataRow["id_dichvu"], -1);
							DmucThuoc dmucThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(keyValue);
							if (dmucThuoc != null)
							{
								if (dmucThuoc.KieuThuocvattu == "THUOC")
								{
									dataRow["id_loaidichvu"] = 1;
									dataRow["STT"] = 1;
									dataRow["ten_loaidichvu"] = "Thuốc và dịch truyền";
								}
								else
								{
									dataRow["id_loaidichvu"] = 2;
									dataRow["STT"] = 2;
									dataRow["ten_loaidichvu"] = "Vật tư y tế ";
								}
							}
						}
						if (dataRow[KcbThanhtoanChitiet.Columns.IdLoaithanhtoan].ToString() == "5")
						{
							dataRow["id_loaidichvu"] = 1;
							dataRow["STT"] = 1;
							dataRow["ten_loaidichvu"] = "Chi phí thêm  ";
						}
					}
					THU_VIEN_CHUNG.Sapxepthutuin(ref dataTable, true);
					dataTable.DefaultView.Sort = "stt_in ,stt_hthi_dichvu,stt_hthi_chitiet,ten_chitietdichvu";
					dataTable.AcceptChanges();
					Utility.UpdateLogotoDatatable(ref dataTable);
					string pVal = globalVariables.gv_strTenNhanvien;
					if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
					{
						pVal = globalVariables.UserName;
					}
					string text = this.Khoanoitrutonghop ? "noitru_tonghopchiphiravien_theokhoa_dichvu" : "noitru_tonghopchiphiravien_dichvu";
					if (THU_VIEN_CHUNG.IsBaoHiem(this.objLuotkham.IdLoaidoituongKcb))
					{
						text = (this.Khoanoitrutonghop ? "noitru_tonghopchiphiravien_theokhoa" : "noitru_tonghopchiphiravien");
					}
					string text2 = "";
					string path = "";
					ReportDocument report = Utility.GetReport(text, ref text2, ref path);
					if (report != null)
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview(this.baocaO_TIEUDE1.TIEUDE, report, true, dataTable.Rows.Count > 0);
						report.SetDataSource(dataTable);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = text;
						Utility.SetParameterValue(report, "StaffName", pVal);
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
						Utility.SetParameterValue(report, "sTitleReport", this.baocaO_TIEUDE1.TIEUDE);
						Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(DateTime.Now));
						Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				Utility.DefaultNow(this);
			}
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x002CA858 File Offset: 0x002C8A58
		private void cmdRefresh_Click(object sender, EventArgs e)
		{
			this.LoadData();
		}

		// Token: 0x060016A0 RID: 5792 RVA: 0x002CA862 File Offset: 0x002C8A62
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060016A1 RID: 5793 RVA: 0x002CA86C File Offset: 0x002C8A6C
		private void frm_Xemtonghopchiphi_Load(object sender, EventArgs e)
		{
			this.baocaO_TIEUDE1.Init(this.Khoanoitrutonghop ? "noitru_tonghopchiphiravien_theokhoa" : "noitru_tonghopchiphiravien");
			this.LoadData();
			this.mv_blnHasloaded = true;
		}

		// Token: 0x060016A2 RID: 5794 RVA: 0x002CA8A0 File Offset: 0x002C8AA0
		private void LoadData()
		{
			try
			{
				this.m_dtChiPhiThanhtoan = SPs.NoitruTonghopChiphiRavien(this.objLuotkham.MaLuotkham, new int?((int)this.objLuotkham.IdBenhnhan), new byte?(Utility.Bool2byte(!this.Khoanoitrutonghop)), this.idkhoanoitru).GetDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grdThongTinChuaThanhToan, this.m_dtChiPhiThanhtoan, false, true, "trangthai_huy=0" + (PropertyLib._ThanhtoanProperties.Hienthidichvuchuathanhtoan ? " and trangthai_thanhtoan=0" : ""), "");
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x04002635 RID: 9781
		public KcbLuotkham objLuotkham = null;

		// Token: 0x04002636 RID: 9782
		private DataTable m_dtChiPhiThanhtoan = null;

		// Token: 0x04002637 RID: 9783
		private bool Khoanoitrutonghop = true;

		// Token: 0x04002638 RID: 9784
		private bool mv_blnHasloaded = false;

		// Token: 0x04002639 RID: 9785
		private string idkhoanoitru = "-1";
	}
}
