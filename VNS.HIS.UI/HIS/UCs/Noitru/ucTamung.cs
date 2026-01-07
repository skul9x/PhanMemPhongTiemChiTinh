using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using MaskedTextBox;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UCs.Noitru
{
	// Token: 0x02000088 RID: 136
	public class ucTamung : UserControl
	{
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000994 RID: 2452 RVA: 0x00136C14 File Offset: 0x00134E14
		// (remove) Token: 0x06000995 RID: 2453 RVA: 0x00136C50 File Offset: 0x00134E50
		public event ucTamung.OnChangedData _OnChangedData;

		// Token: 0x06000996 RID: 2454 RVA: 0x00136C8C File Offset: 0x00134E8C
		public ucTamung()
		{
			this.InitializeComponent();
			this.InitEvents();
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00136D08 File Offset: 0x00134F08
		public void ChangePatients(KcbLuotkham objLuotkham, string maloailydothu)
		{
			this.AllowedChanged = false;
			this.objLuotkham = objLuotkham;
			if (maloailydothu != string.Empty)
			{
				this.txtLydo.LOAI_DANHMUC = maloailydothu;
			}
			this.Init();
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00136D4C File Offset: 0x00134F4C
		private void InitEvents()
		{
			this.grdTamung.SelectionChanged += this.grdTamung_SelectionChanged;
			this.grdTamung.KeyDown += this.grdTamung_KeyDown;
			this.txtSotien._OnTextChanged += this.txtSotien__OnTextChanged;
			this.txtLydo._OnShowData += this.txtLydo__OnShowData;
			this.txtLydo._OnSaveAs += this.txtLydo__OnSaveAs;
			this.cmdthemmoi.Click += this.cmdthemmoi_Click;
			this.cmdSua.Click += this.cmdSua_Click;
			this.cmdxoa.Click += this.cmdxoa_Click;
			this.cmdIn.Click += this.cmdIn_Click;
			this.cmdHuy.Click += this.cmdHuy_Click;
			this.cmdGhi.Click += this.cmdGhi_Click;
			this.cmdConfig.Click += this.cmdConfig_Click;
			this.chkSaveAndPrint.CheckedChanged += this.chkSaveAndPrint_CheckedChanged;
			this.chkPrintPreview.CheckedChanged += this.chkPrintPreview_CheckedChanged;
			foreach (object obj in this.panel2.Controls)
			{
				Control control = (Control)obj;
				control.KeyDown += this.ctrl_KeyDown;
			}
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00136F14 File Offset: 0x00135114
		private void ctrl_KeyDown(object sender, KeyEventArgs e)
		{
			Control ctl = sender as Control;
			if (e.KeyCode == Keys.Return)
			{
				base.SelectNextControl(ctl, true, true, true, true);
			}
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x00136F46 File Offset: 0x00135146
		private void chkPrintPreview_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.PreviewPhieuTamung = this.chkPrintPreview.Checked;
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00136F6A File Offset: 0x0013516A
		private void chkSaveAndPrint_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._NoitruProperties.InsaukhiLuu = this.chkSaveAndPrint.Checked;
			PropertyLib.SaveProperty(PropertyLib._NoitruProperties);
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x00136F90 File Offset: 0x00135190
		private void txtLydo__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtLydo.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLydo.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtLydo.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtLydo.myCode;
					this.txtLydo.Init();
					this.txtLydo.SetCode(myCode);
					this.txtLydo.Focus();
				}
			}
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x0013702C File Offset: 0x0013522C
		private void txtLydo__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLydo.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtLydo.myCode;
				this.txtLydo.Init();
				this.txtLydo.SetCode(myCode);
				this.txtLydo.Focus();
			}
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00137090 File Offset: 0x00135290
		private void grdTamung_KeyDown(object sender, KeyEventArgs e)
		{
			if (Utility.isValidGrid(this.grdTamung) && e.KeyCode == Keys.Delete)
			{
				this.cmdxoa.PerformClick();
			}
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x001370CC File Offset: 0x001352CC
		private void txtSotien__OnTextChanged(string text)
		{
			if (this.AllowedChanged_maskedEdit)
			{
				Utility.SetMsg(this.lblMsg, text, false);
			}
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x001370F8 File Offset: 0x001352F8
		private void cmdGhi_Click(object sender, EventArgs e)
		{
			if (this.isValidData())
			{
				try
				{
					if (this.m_enAct == action.Insert)
					{
						this.objTamung = new NoitruTamung();
						this.objTamung.IdBenhnhan = this.objLuotkham.IdBenhnhan;
						this.objTamung.MaLuotkham = this.objLuotkham.MaLuotkham;
						this.objTamung.IdKhoanoitru = this.objLuotkham.IdKhoanoitru;
						this.objTamung.IdBuonggiuong = this.objLuotkham.IdRavien;
						NoitruTamung noitruTamung = this.objTamung;
						short? num = this.objLuotkham.IdBuong;
						noitruTamung.IdBuong = ((num != null) ? new int?((int)num.GetValueOrDefault()) : null);
						NoitruTamung noitruTamung2 = this.objTamung;
						num = this.objLuotkham.IdGiuong;
						noitruTamung2.IdGiuong = ((num != null) ? new int?((int)num.GetValueOrDefault()) : null);
						this.objTamung.Noitru = new byte?((this.objLuotkham.TrangthaiNoitru <= 0) ? 0 : 1);
						this.objTamung.KieuTamung = new byte?(0);
						this.objTamung.MotaThem = this.txtLydo.Text;
						this.objTamung.IdTnv = new int?(Utility.Int32Dbnull(this.txtNguoithu.MyID, -1));
						this.objTamung.SoTien = new decimal?(Utility.DecimaltoDbnull(this.txtSotien.Text));
						this.objTamung.NgayTamung = new DateTime?(this.dtpNgaythu.Value);
						this.objTamung.TrangThai = 0;
						this.objTamung.IsNew = true;
						if (noitru_TamungHoanung.NoptienTamung(this.objTamung))
						{
							DataRow dataRow = this.m_dtTamung.NewRow();
							Utility.FromObjectToDatarow(this.objTamung, ref dataRow);
							dataRow["sngay_tamung"] = this.dtpNgaythu.Value.ToString("dd/MM/yyyy");
							dataRow["ten_khoanoitru"] = "";
							dataRow["ten_nhanvien"] = this.txtNguoithu.Text;
							this.m_dtTamung.Rows.Add(dataRow);
							this.m_dtTamung.AcceptChanges();
							Utility.GotoNewRowJanus(this.grdTamung, NoitruTamung.Columns.Id, this.objTamung.Id.ToString());
							if (this.chkSaveAndPrint.Checked)
							{
								this.cmdIn_Click(this.cmdIn, e);
							}
							this.m_enAct = action.FirstOrFinished;
						}
					}
					else
					{
						this.objTamung.SoTien = new decimal?(Utility.DecimaltoDbnull(this.txtSotien.Text));
						this.objTamung.NgayTamung = new DateTime?(this.dtpNgaythu.Value);
						this.objTamung.MotaThem = this.txtLydo.Text;
						this.objTamung.IdTnv = new int?(Utility.Int32Dbnull(this.txtNguoithu.MyID, -1));
						this.objTamung.IsNew = false;
						this.objTamung.MarkOld();
						if (noitru_TamungHoanung.NoptienTamung(this.objTamung))
						{
							DataRow row = ((DataRowView)this.grdTamung.CurrentRow.DataRow).Row;
							row[NoitruTamung.Columns.SoTien] = Utility.DecimaltoDbnull(this.txtSotien.Text);
							row[NoitruTamung.Columns.NgayTamung] = this.dtpNgaythu.Value;
							row[NoitruTamung.Columns.MotaThem] = this.txtLydo.Text;
							row[NoitruTamung.Columns.IdTnv] = Utility.Int32Dbnull(this.txtNguoithu.MyID, -1);
							row["sngay_tamung"] = this.dtpNgaythu.Value.ToString("dd/MM/yyyy");
							row["ten_khoanoitru"] = "";
							row["ten_nhanvien"] = this.txtNguoithu.Text;
							this.m_dtTamung.AcceptChanges();
							this.m_enAct = action.FirstOrFinished;
						}
					}
					this.setTongtienStatus();
					this.SetControlStatus();
					if (this._OnChangedData != null)
					{
						this._OnChangedData();
					}
				}
				catch (Exception ex)
				{
				}
				finally
				{
				}
			}
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x001375D0 File Offset: 0x001357D0
		private bool isValidData()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			this.objLuotkham = Utility.getKcbLuotkham(this.objLuotkham.IdBenhnhan, this.objLuotkham.MaLuotkham);
			bool result;
			if (this.objLuotkham == null)
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần chọn Bệnh nhân cần tạm ứng", true);
				result = false;
			}
			else if (this.objLuotkham.TrangthaiNoitru <= 0 && THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_KICHHOAT_TAMUNG_NGOAITRU", true) == "1")
			{
				result = true;
			}
			else if (Utility.Byte2Bool(this.objLuotkham.TthaiThopNoitru) && this.objLuotkham.TrangthaiNoitru == 5)
			{
				Utility.ShowMsg("Bệnh nhân đã hoàn ứng và ra viện nên bạn không thể nộp thêm tiền tạm ứng");
				result = false;
			}
			else if (!THU_VIEN_CHUNG.IsBaoHiem(this.objLuotkham.IdLoaidoituongKcb) && !new noitru_TamungHoanung().DathanhtoanhetNgoaitru(this.objLuotkham.IdBenhnhan, this.objLuotkham.MaLuotkham))
			{
				Utility.SetMsg(this.lblMsg, "Bệnh nhân Dịch vụ chưa thanh toán hết tiền ngoại trú", true);
				result = false;
			}
			else if (Utility.DecimaltoDbnull(this.txtSotien.Text) <= 0m)
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần nhập số tiền tạm ứng >0 ", true);
				this.txtSotien.SelectAll();
				this.txtSotien.Focus();
				result = false;
			}
			else if (Utility.DoTrim(this.txtLydo.Text) == "")
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần nhập lý do thu tiền tạm ứng ", true);
				this.txtLydo.SelectAll();
				this.txtLydo.Focus();
				result = false;
			}
			else if (this.txtNguoithu.MyID.ToString() == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần nhập tên người thu tiền tạm ứng(Có thể xóa trắng và nhập phím cách để ra tất cả các nhân viên trong hệ thống)", true);
				this.txtNguoithu.SelectAll();
				this.txtNguoithu.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x001377FC File Offset: 0x001359FC
		private void cmdHuy_Click(object sender, EventArgs e)
		{
			this.m_enAct = action.FirstOrFinished;
			this.SetControlStatus();
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x00137810 File Offset: 0x00135A10
		private void cmdIn_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.objLuotkham == null)
				{
					Utility.ShowMsg("Bạn cần chọn bệnh nhân in phiếu tạm ứng");
				}
				else if (this.grdTamung.GetDataRows().Count<GridEXRow>() <= 0)
				{
					Utility.ShowMsg("Bạn cần chọn phiếu tạm ứng muốn in");
				}
				else
				{
					if (!Utility.isValidGrid(this.grdTamung))
					{
						this.grdTamung.MoveFirst();
					}
					DataTable dataTable = noitru_TamungHoanung.NoitruInphieutamung(Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdTamung, NoitruTamung.Columns.Id), -1));
					THU_VIEN_CHUNG.CreateXML(dataTable, "noitru_phieutamung.xml");
					if (dataTable.Rows.Count <= 0)
					{
						Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Exclamation);
					}
					else
					{
						string text = "";
						string path = "";
						ReportDocument report = Utility.GetReport("noitru_phieutamung", ref text, ref path);
						if (report != null)
						{
							MoneyByLetter moneyByLetter = new MoneyByLetter();
							frmPrintPreview frmPrintPreview = new frmPrintPreview(text, report, true, dataTable.Rows.Count > 0);
							Utility.UpdateLogotoDatatable(ref dataTable);
							report.SetDataSource(dataTable);
							frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
							frmPrintPreview.mv_sReportCode = "noitru_phieutamung";
							Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
							Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
							Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
							Utility.SetParameterValue(report, "TelePhone", globalVariables.Branch_Phone);
							Utility.SetParameterValue(report, "sMoneyLetter", moneyByLetter.sMoneyToLetter(Utility.Int32Dbnull(dataTable.Compute("SUM(so_tien)", "1=1"), 0).ToString()));
							Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(DateTime.Now));
							Utility.SetParameterValue(report, "sTitleReport", text);
							Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
							frmPrintPreview.crptViewer.ReportSource = report;
							if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewPhieuTamung))
							{
								frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
								frmPrintPreview.ShowDialog();
							}
							else
							{
								frmPrintPreview.addTrinhKy_OnFormLoad();
								report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
								report.PrintToPrinter(frmPrintPreview.getPrintNumber, false, 0, 0);
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x00137AB8 File Offset: 0x00135CB8
		private void cmdxoa_Click(object sender, EventArgs e)
		{
			this.Xoatamung();
			this.m_enAct = action.FirstOrFinished;
			this.SetControlStatus();
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00137AD0 File Offset: 0x00135CD0
		private void Xoatamung()
		{
			if (this.isValidXoatamung())
			{
				try
				{
					if (Utility.AcceptQuestion("Bạn có chắc chắn muốn xóa dòng tạm ứng đang chọn này hay không?", "Xác nhận", true))
					{
						if (this.objTamung != null)
						{
							frm_Chondanhmucdungchung frm_Chondanhmucdungchung = new frm_Chondanhmucdungchung("LYDOHUYTAMUNG", "Hủy tiền tạm ứng", "Chọn lý do hủy tiền tạm ứng...", "Lý do hủy");
							frm_Chondanhmucdungchung.ShowDialog();
							if (!frm_Chondanhmucdungchung.m_blnCancel)
							{
								if (noitru_TamungHoanung.XoaTienTamung(this.objTamung, this.grdTamung.GetDataRows().Length - 1 > 0, frm_Chondanhmucdungchung.ten))
								{
									Utility.SetMsg(this.lblMsg, string.Format("Xóa tạm ứng {0} thành công", this.txtSotien.Text), false);
									DataRow currentDataRow = Utility.getCurrentDataRow(this.grdTamung);
									if (currentDataRow != null)
									{
										this.m_dtTamung.Rows.Remove(currentDataRow);
										this.m_dtTamung.AcceptChanges();
									}
								}
							}
							this.SetControlStatus();
						}
						else
						{
							Utility.SetMsg(this.lblMsg, string.Format("Bạn cần chọn dòng tạm ứng cần xóa", new object[0]), true);
						}
					}
					if (this._OnChangedData != null)
					{
						this._OnChangedData();
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x00137C34 File Offset: 0x00135E34
		private bool isValidXoatamung()
		{
			this.objLuotkham = Utility.getKcbLuotkham(this.objLuotkham.IdBenhnhan, this.objLuotkham.MaLuotkham);
			bool result;
			if (this.objLuotkham == null)
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần chọn Bệnh nhân cần tạm ứng", true);
				result = false;
			}
			else if (this.objTamung.TrangThai == 1)
			{
				Utility.SetMsg(this.lblMsg, "Đã hoàn ứng cho phần tạm ứng đang chọn nên bạn không thể hủy tạm ứng", true);
				result = false;
			}
			else if (this.objLuotkham.TrangthaiNoitru <= 0 && THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_KICHHOAT_TAMUNG_NGOAITRU", true) == "1")
			{
				result = true;
			}
			else if (this.objLuotkham.TrangthaiNoitru == 6)
			{
				Utility.ShowMsg("Bệnh nhân đã xuất viện nên bạn không thể hủy tiền tạm ứng");
				result = false;
			}
			else if (this.objLuotkham.TrangthaiNoitru == 5)
			{
				Utility.ShowMsg("Bệnh nhân đã được tài chính duyệt nên bạn không thể hủy tiền tạm ứng");
				result = false;
			}
			else if (this.objLuotkham.TrangthaiNoitru == 4)
			{
				Utility.ShowMsg("Bệnh nhân đã được tổng hợp xuất viện nên bạn không thể hủy tiền tạm ứng");
				result = false;
			}
			else if (this.objLuotkham.NgayThanhtoan == null)
			{
				Utility.ShowMsg("Bệnh nhân đã được thanh toán bạn không thể hủy tiền tạm ứng được");
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00137D90 File Offset: 0x00135F90
		private void cmdSua_Click(object sender, EventArgs e)
		{
			if (this.objTamung != null && this.objTamung.TrangThai == 1)
			{
				Utility.ShowMsg("Đã hoàn ứng cho phần tạm ứng đang chọn nên bạn không thể sửa tạm ứng");
			}
			else
			{
				this.m_enAct = action.Update;
				this.AllowedChanged_maskedEdit = true;
				this.SetControlStatus();
			}
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x00137DE4 File Offset: 0x00135FE4
		public void Themmoi()
		{
			if (this.objLuotkham == null)
			{
				Utility.ShowMsg("Bạn cần chọn bệnh nhân cần nộp tiền tạm ứng");
			}
			else if (Utility.Byte2Bool(this.objLuotkham.TthaiThopNoitru) && this.objLuotkham.TrangthaiNoitru == 5)
			{
				Utility.ShowMsg("Bệnh nhân đã hoàn ứng và ra viện nên bạn không thể nộp thêm tiền tạm ứng");
			}
			else
			{
				this.m_enAct = action.Insert;
				this.AllowedChanged_maskedEdit = true;
				this.SetControlStatus();
			}
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x00137E5E File Offset: 0x0013605E
		private void cmdthemmoi_Click(object sender, EventArgs e)
		{
			this.Themmoi();
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x00137E68 File Offset: 0x00136068
		private void SetControlStatus()
		{
			try
			{
				this.grdTamung.Enabled = false;
				this.AllowedChanged = false;
				switch (this.m_enAct)
				{
				case action.Insert:
					Utility.DisabledTextBox(this.txtID);
					this.dtpNgaythu.Enabled = true;
					this.txtSotien.Enabled = true;
					this.txtLydo.Enabled = true;
					this.txtNguoithu.Enabled = true;
					this.objTamung = null;
					this.dtpNgaythu.Value = globalVariables.SysDate;
					this.txtSotien.Text = "0";
					this.txtLydo.SetCode("-1");
					this.txtNguoithu.SetCode("-1");
					this.cmdthemmoi.Enabled = false;
					this.cmdSua.Enabled = false;
					this.cmdxoa.Enabled = false;
					this.cmdGhi.Enabled = true;
					this.cmdHuy.Enabled = true;
					this.cmdGhi.BringToFront();
					this.cmdHuy.BringToFront();
					this.AllowedChanged = false;
					this.txtID.Text = "Tự sinh";
					this.cmdHuy.Text = "Hủy";
					this.txtSotien.Focus();
					break;
				case action.Update:
					Utility.DisabledTextBox(this.txtID);
					this.dtpNgaythu.Enabled = true;
					this.txtLydo.Enabled = true;
					this.txtNguoithu.Enabled = true;
					this.txtSotien.Enabled = true;
					this.cmdthemmoi.Enabled = false;
					this.cmdSua.Enabled = false;
					this.cmdxoa.Enabled = false;
					this.cmdGhi.Enabled = true;
					this.cmdHuy.Enabled = true;
					this.cmdGhi.BringToFront();
					this.cmdHuy.BringToFront();
					this.cmdHuy.Text = "Hủy";
					this.AllowedChanged = false;
					this.txtSotien.Focus();
					break;
				case action.FirstOrFinished:
					this.AllowedChanged_maskedEdit = false;
					this.grdTamung.Enabled = true;
					this.AllowedChanged = true;
					Utility.DisabledTextBox(this.txtID);
					this.dtpNgaythu.Enabled = false;
					this.txtLydo.Enabled = false;
					this.txtNguoithu.Enabled = false;
					this.txtSotien.Enabled = false;
					this.cmdGhi.Enabled = false;
					this.cmdHuy.Enabled = false;
					this.cmdGhi.SendToBack();
					this.cmdHuy.SendToBack();
					this.cmdHuy.Text = "Thoát";
					this.AllowedChanged = true;
					this.grdTamung_SelectionChanged(this.grdTamung, new EventArgs());
					this.cmdthemmoi.Focus();
					break;
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				this.grdTamung.Enabled = true;
				this.setTongtienStatus();
			}
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x001381B0 File Offset: 0x001363B0
		private void grdTamung_SelectionChanged(object sender, EventArgs e)
		{
			if (this.AllowedChanged)
			{
				this.FillData();
			}
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x001381D4 File Offset: 0x001363D4
		private void FillData()
		{
			try
			{
				if (!Utility.isValidGrid(this.grdTamung))
				{
					this.objTamung = null;
					this.dtpNgaythu.Value = globalVariables.SysDate;
					this.txtSotien.Text = "0";
					this.txtLydo.SetCode("-1");
					this.txtNguoithu.SetCode("-1");
				}
				else
				{
					this.objTamung = ReadOnlyRecord<NoitruTamung>.FetchByID(Utility.Int32Dbnull(this.grdTamung.GetValue(NoitruTamung.Columns.Id)));
					if (this.objTamung == null)
					{
						this.dtpNgaythu.Value = globalVariables.SysDate;
						this.txtSotien.Text = "0";
						this.txtLydo.SetCode("-1");
						this.txtNguoithu.SetCode("-1");
					}
					else
					{
						this.objTamung.IsNew = false;
						this.objTamung.MarkOld();
						this.dtpNgaythu.Value = this.objTamung.NgayTamung.Value;
						this.txtSotien.Text = this.objTamung.SoTien.ToString();
						this.txtLydo._Text = this.objTamung.MotaThem;
						this.txtNguoithu.SetId(this.objTamung.IdTnv);
					}
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x001383A0 File Offset: 0x001365A0
		public void Init()
		{
			this.LoadConfig();
			this.LayLichsuTamung();
			this.AutoCompleteTextBox();
			this.m_enAct = action.FirstOrFinished;
			this.SetControlStatus();
			this.ModifyCommand();
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x001383CD File Offset: 0x001365CD
		private void AutoCompleteTextBox()
		{
			this.txtLydo.Init();
			this.AutoCompleteTextBox_nguoithu();
			this.txtNguoithu.SetId(globalVariables.gv_intIDNhanvien);
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x001383FC File Offset: 0x001365FC
		private void AutoCompleteTextBox_nguoithu()
		{
			DataTable dataTable = SPs.DmucLaydanhsachTnv().GetDataSet().Tables[0];
			this.txtNguoithu.Init(dataTable, new List<string>
			{
				DmucNhanvien.Columns.IdNhanvien,
				DmucNhanvien.Columns.MaNhanvien,
				DmucNhanvien.Columns.TenNhanvien
			});
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x00138458 File Offset: 0x00136658
		private void ModifyCommand()
		{
			bool flag = this.objLuotkham != null;
			bool flag2 = Utility.isValidGrid(this.grdTamung);
			this.cmdSua.Enabled = (flag && flag2);
			this.cmdxoa.Enabled = (flag && flag2);
			this.cmdIn.Enabled = (flag && flag2);
			this.cmdthemmoi.Enabled = flag;
			this.cmdGhi.Enabled = (this.m_enAct != action.FirstOrFinished);
			this.cmdHuy.Enabled = this.cmdGhi.Enabled;
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x001384F8 File Offset: 0x001366F8
		private void setTongtienStatus()
		{
			try
			{
				if (this.m_dtTamung != null)
				{
					this.lblTongtien.Text = "Tổng tiền: " + new MoneyByLetter().sMoneyToLetter(Utility.sDbnull(this.m_dtTamung.Compute("SUM(so_tien)", "1=1"), "0"));
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x00138574 File Offset: 0x00136774
		private void LayLichsuTamung()
		{
			try
			{
				this.m_dtTamung = new KCB_THAMKHAM().NoitruTimkiemlichsuNoptientamung(this.objLuotkham.MaLuotkham, Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan, 0), 0, -1, (this.objLuotkham.TrangthaiNoitru > 0) ? 1 : 0);
				Utility.SetDataSourceForDataGridEx_Basic(this.grdTamung, this.m_dtTamung, false, true, "1=1", NoitruTamung.Columns.NgayTamung + " desc");
				this.grdTamung.MoveFirst();
				if (this.grdTamung.GetDataRows().Length <= 0)
				{
					this.objTamung = null;
					this.dtpNgaythu.Value = globalVariables.SysDate;
					this.txtSotien.Text = "0";
					this.txtLydo.SetCode("-1");
					this.txtNguoithu.SetId(globalVariables.gv_intIDNhanvien);
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				this.AllowedChanged = true;
				this.setTongtienStatus();
				this.ShowLSuTamung();
			}
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x001386AC File Offset: 0x001368AC
		private void ShowLSuTamung()
		{
			if (this.objLuotkham != null)
			{
				this.grdTamung.Width = 0;
			}
			else
			{
				this.grdTamung.Width = 425;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x001386EC File Offset: 0x001368EC
		// (set) Token: 0x060009B5 RID: 2485 RVA: 0x00138703 File Offset: 0x00136903
		private string MaLuotkham { get; set; }

		// Token: 0x060009B6 RID: 2486 RVA: 0x0013870C File Offset: 0x0013690C
		private void frm_Quanlytamung_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
			else if (e.KeyCode == Keys.N && e.Control)
			{
				this.cmdthemmoi.PerformClick();
			}
			else if (e.KeyCode == Keys.S && e.Control)
			{
				this.cmdGhi.PerformClick();
			}
			else if (e.KeyCode == Keys.U && e.Control)
			{
				this.cmdSua.PerformClick();
			}
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x001387B4 File Offset: 0x001369B4
		private void LoadConfig()
		{
			this.chkPrintPreview.Checked = PropertyLib._MayInProperties.PreviewPhieuTamung;
			this.chkSaveAndPrint.Checked = PropertyLib._NoitruProperties.InsaukhiLuu;
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x001387E4 File Offset: 0x001369E4
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._NoitruProperties);
			frm_Properties.ShowDialog();
			this.LoadConfig();
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x0013880B File Offset: 0x00136A0B
		private void cmdIn_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x00138810 File Offset: 0x00136A10
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x00138848 File Offset: 0x00136A48
		private void InitializeComponent()
		{
			this.components = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(ucTamung));
			GridEXLayout gridEXLayout = new GridEXLayout();
			this.panel2 = new Panel();
			this.chkPrintPreview = new CheckBox();
			this.chkSaveAndPrint = new CheckBox();
			this.lblMsg = new Label();
			this.cmdSua = new UIButton();
			this.cmdthemmoi = new UIButton();
			this.label4 = new Label();
			this.label3 = new Label();
			this.label6 = new Label();
			this.txtNguoithu = new AutoCompleteTextbox();
			this.cmdGhi = new UIButton();
			this.txtLydo = new AutoCompleteTextbox_Danhmucchung();
			this.label5 = new Label();
			this.txtSotien = new global::MaskedTextBox.MaskedTextBox();
			this.dtpNgaythu = new CalendarCombo();
			this.txtID = new EditBox();
			this.cmdIn = new UIButton();
			this.cmdHuy = new UIButton();
			this.cmdxoa = new UIButton();
			this.lblTongtien = new Label();
			this.cmdConfig = new UIButton();
			this.grdTamung = new GridEX();
			this.panel2.SuspendLayout();
			((ISupportInitialize)this.grdTamung).BeginInit();
			base.SuspendLayout();
			this.panel2.BackColor = SystemColors.Control;
			this.panel2.Controls.Add(this.chkPrintPreview);
			this.panel2.Controls.Add(this.chkSaveAndPrint);
			this.panel2.Controls.Add(this.lblMsg);
			this.panel2.Controls.Add(this.cmdSua);
			this.panel2.Controls.Add(this.cmdthemmoi);
			this.panel2.Controls.Add(this.label4);
			this.panel2.Controls.Add(this.label3);
			this.panel2.Controls.Add(this.label6);
			this.panel2.Controls.Add(this.txtNguoithu);
			this.panel2.Controls.Add(this.txtLydo);
			this.panel2.Controls.Add(this.label5);
			this.panel2.Controls.Add(this.txtSotien);
			this.panel2.Controls.Add(this.dtpNgaythu);
			this.panel2.Controls.Add(this.txtID);
			this.panel2.Controls.Add(this.cmdIn);
			this.panel2.Controls.Add(this.cmdHuy);
			this.panel2.Controls.Add(this.cmdxoa);
			this.panel2.Controls.Add(this.cmdGhi);
			this.panel2.Dock = DockStyle.Top;
			this.panel2.Location = new Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new Size(737, 163);
			this.panel2.TabIndex = 10;
			this.chkPrintPreview.AutoSize = true;
			this.chkPrintPreview.Location = new Point(190, 87);
			this.chkPrintPreview.Name = "chkPrintPreview";
			this.chkPrintPreview.Size = new Size(108, 17);
			this.chkPrintPreview.TabIndex = 12;
			this.chkPrintPreview.TabStop = false;
			this.chkPrintPreview.Text = "Xem trước khi in?";
			this.chkPrintPreview.UseVisualStyleBackColor = true;
			this.chkSaveAndPrint.AutoSize = true;
			this.chkSaveAndPrint.Location = new Point(82, 87);
			this.chkSaveAndPrint.Name = "chkSaveAndPrint";
			this.chkSaveAndPrint.Size = new Size(77, 17);
			this.chkSaveAndPrint.TabIndex = 11;
			this.chkSaveAndPrint.TabStop = false;
			this.chkSaveAndPrint.Text = "Lưu và In?";
			this.chkSaveAndPrint.UseVisualStyleBackColor = true;
			this.lblMsg.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.lblMsg.Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.lblMsg.Location = new Point(6, 105);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new Size(721, 20);
			this.lblMsg.TabIndex = 35;
			this.lblMsg.Text = "Msg";
			this.lblMsg.TextAlign = ContentAlignment.MiddleCenter;
			this.cmdSua.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.cmdSua.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.cmdSua.Image = (Image)componentResourceManager.GetObject("cmdSua.Image");
			this.cmdSua.Location = new Point(485, 130);
			this.cmdSua.Name = "cmdSua";
			this.cmdSua.Size = new Size(76, 26);
			this.cmdSua.TabIndex = 12;
			this.cmdSua.Text = "Sửa";
			this.cmdSua.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdthemmoi.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.cmdthemmoi.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.cmdthemmoi.Image = (Image)componentResourceManager.GetObject("cmdthemmoi.Image");
			this.cmdthemmoi.Location = new Point(401, 130);
			this.cmdthemmoi.Name = "cmdthemmoi";
			this.cmdthemmoi.Size = new Size(76, 26);
			this.cmdthemmoi.TabIndex = 11;
			this.cmdthemmoi.Text = "Thêm";
			this.cmdthemmoi.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.label4.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label4.Location = new Point(221, 9);
			this.label4.Name = "label4";
			this.label4.Size = new Size(56, 20);
			this.label4.TabIndex = 27;
			this.label4.Text = "Số tiền";
			this.label4.TextAlign = ContentAlignment.MiddleRight;
			this.label3.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label3.Location = new Point(7, 9);
			this.label3.Name = "label3";
			this.label3.Size = new Size(69, 20);
			this.label3.TabIndex = 26;
			this.label3.Text = "Ngày thu";
			this.label3.TextAlign = ContentAlignment.MiddleRight;
			this.label6.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label6.ForeColor = Color.Red;
			this.label6.Location = new Point(4, 32);
			this.label6.Name = "label6";
			this.label6.Size = new Size(72, 20);
			this.label6.TabIndex = 25;
			this.label6.Text = "Lý do";
			this.label6.TextAlign = ContentAlignment.MiddleRight;
			this.txtNguoithu._backcolor = SystemColors.Control;
			this.txtNguoithu._Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtNguoithu._TextAlign = HorizontalAlignment.Left;
			this.txtNguoithu.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.txtNguoithu.AutoCompleteList = (List<string>)componentResourceManager.GetObject("txtNguoithu.AutoCompleteList");
			this.txtNguoithu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNguoithu.CaseSensitive = false;
			this.txtNguoithu.CompareNoID = true;
			this.txtNguoithu.DefaultCode = "-1";
			this.txtNguoithu.DefaultID = "-1";
			this.txtNguoithu.Drug_ID = null;
			this.txtNguoithu.ExtraWidth = 0;
			this.txtNguoithu.FillValueAfterSelect = false;
			this.txtNguoithu.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtNguoithu.Location = new Point(82, 56);
			this.txtNguoithu.MaxHeight = 289;
			this.txtNguoithu.MinTypedCharacters = 2;
			this.txtNguoithu.MyCode = "-1";
			this.txtNguoithu.MyID = "-1";
			this.txtNguoithu.MyText = "";
			this.txtNguoithu.Name = "txtNguoithu";
			this.txtNguoithu.RaiseEvent = true;
			this.txtNguoithu.RaiseEventEnter = true;
			this.txtNguoithu.RaiseEventEnterWhenEmpty = true;
			this.txtNguoithu.SelectedIndex = -1;
			this.txtNguoithu.Size = new Size(645, 21);
			this.txtNguoithu.splitChar = '@';
			this.txtNguoithu.splitCharIDAndCode = '#';
			this.txtNguoithu.TabIndex = 10;
			this.txtNguoithu.TakeCode = false;
			this.txtNguoithu.txtMyCode = null;
			this.txtNguoithu.txtMyCode_Edit = null;
			this.txtNguoithu.txtMyID = null;
			this.txtNguoithu.txtMyID_Edit = null;
			this.txtNguoithu.txtMyName = null;
			this.txtNguoithu.txtMyName_Edit = null;
			this.txtNguoithu.txtNext = this.cmdGhi;
			this.cmdGhi.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.cmdGhi.Enabled = false;
			this.cmdGhi.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.cmdGhi.Image = (Image)componentResourceManager.GetObject("cmdGhi.Image");
			this.cmdGhi.Location = new Point(569, 130);
			this.cmdGhi.Name = "cmdGhi";
			this.cmdGhi.Size = new Size(76, 26);
			this.cmdGhi.TabIndex = 13;
			this.cmdGhi.Text = "Ghi";
			this.cmdGhi.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.txtLydo._backcolor = SystemColors.Control;
			this.txtLydo._Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtLydo._TextAlign = HorizontalAlignment.Left;
			this.txtLydo.AddValues = true;
			this.txtLydo.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.txtLydo.AutoCompleteList = (List<string>)componentResourceManager.GetObject("txtLydo.AutoCompleteList");
			this.txtLydo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLydo.CaseSensitive = false;
			this.txtLydo.CompareNoID = true;
			this.txtLydo.DefaultCode = "\"\"";
			this.txtLydo.DefaultID = "-1";
			this.txtLydo.Drug_ID = null;
			this.txtLydo.ExtraWidth = 0;
			this.txtLydo.FillValueAfterSelect = false;
			this.txtLydo.LOAI_DANHMUC = "LYDOTAMUNG";
			this.txtLydo.Location = new Point(82, 31);
			this.txtLydo.MaxHeight = 300;
			this.txtLydo.MinTypedCharacters = 2;
			this.txtLydo.MyCode = "-1";
			this.txtLydo.MyID = "-1";
			this.txtLydo.Name = "txtLydo";
			this.txtLydo.RaiseEvent = false;
			this.txtLydo.RaiseEventEnter = false;
			this.txtLydo.RaiseEventEnterWhenEmpty = false;
			this.txtLydo.SelectedIndex = -1;
			this.txtLydo.Size = new Size(645, 20);
			this.txtLydo.splitChar = '@';
			this.txtLydo.splitCharIDAndCode = '#';
			this.txtLydo.TabIndex = 9;
			this.txtLydo.TakeCode = false;
			this.txtLydo.txtMyCode = null;
			this.txtLydo.txtMyCode_Edit = null;
			this.txtLydo.txtMyID = null;
			this.txtLydo.txtMyID_Edit = null;
			this.txtLydo.txtMyName = null;
			this.txtLydo.txtMyName_Edit = null;
			this.txtLydo.txtNext = this.txtNguoithu;
			this.label5.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label5.ForeColor = Color.Red;
			this.label5.Location = new Point(8, 59);
			this.label5.Name = "label5";
			this.label5.Size = new Size(66, 20);
			this.label5.TabIndex = 20;
			this.label5.Text = "Người thu";
			this.label5.TextAlign = ContentAlignment.MiddleRight;
			this.txtSotien.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.txtSotien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtSotien.Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtSotien.Location = new Point(283, 7);
			this.txtSotien.Masked = Mask.Digit;
			this.txtSotien.Name = "txtSotien";
			this.txtSotien.Size = new Size(444, 21);
			this.txtSotien.TabIndex = 8;
			this.txtSotien.TextAlign = HorizontalAlignment.Center;
			this.dtpNgaythu.CustomFormat = "dd/MM/yyyy";
			this.dtpNgaythu.DateFormat = DateFormat.Custom;
			this.dtpNgaythu.DropDownCalendar.Name = "";
			this.dtpNgaythu.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.dtpNgaythu.Location = new Point(82, 7);
			this.dtpNgaythu.Name = "dtpNgaythu";
			this.dtpNgaythu.ReadOnly = true;
			this.dtpNgaythu.ShowUpDown = true;
			this.dtpNgaythu.Size = new Size(133, 21);
			this.dtpNgaythu.TabIndex = 7;
			this.txtID.Location = new Point(6, 16);
			this.txtID.Name = "txtID";
			this.txtID.Size = new Size(31, 20);
			this.txtID.TabIndex = 33;
			this.txtID.TabStop = false;
			this.txtID.Visible = false;
			this.cmdIn.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.cmdIn.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.cmdIn.Image = (Image)componentResourceManager.GetObject("cmdIn.Image");
			this.cmdIn.Location = new Point(651, 130);
			this.cmdIn.Name = "cmdIn";
			this.cmdIn.Size = new Size(76, 26);
			this.cmdIn.TabIndex = 14;
			this.cmdIn.Text = "In phiếu";
			this.cmdIn.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdIn.Click += this.cmdIn_Click_1;
			this.cmdHuy.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.cmdHuy.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.cmdHuy.Image = (Image)componentResourceManager.GetObject("cmdHuy.Image");
			this.cmdHuy.ImageSize = new Size(20, 20);
			this.cmdHuy.Location = new Point(651, 130);
			this.cmdHuy.Name = "cmdHuy";
			this.cmdHuy.Size = new Size(76, 26);
			this.cmdHuy.TabIndex = 16;
			this.cmdHuy.Text = "Hủy";
			this.cmdHuy.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdxoa.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.cmdxoa.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.cmdxoa.Image = (Image)componentResourceManager.GetObject("cmdxoa.Image");
			this.cmdxoa.Location = new Point(569, 130);
			this.cmdxoa.Name = "cmdxoa";
			this.cmdxoa.Size = new Size(76, 26);
			this.cmdxoa.TabIndex = 13;
			this.cmdxoa.Text = "Xóa";
			this.cmdxoa.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.lblTongtien.Dock = DockStyle.Bottom;
			this.lblTongtien.Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.lblTongtien.ForeColor = Color.FromArgb(0, 0, 192);
			this.lblTongtien.Location = new Point(0, 528);
			this.lblTongtien.Name = "lblTongtien";
			this.lblTongtien.Size = new Size(737, 24);
			this.lblTongtien.TabIndex = 37;
			this.lblTongtien.Text = "Tổng tiền:";
			this.lblTongtien.TextAlign = ContentAlignment.MiddleCenter;
			this.cmdConfig.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.cmdConfig.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.cmdConfig.Image = (Image)componentResourceManager.GetObject("cmdConfig.Image");
			this.cmdConfig.ImageSize = new Size(24, 24);
			this.cmdConfig.Location = new Point(700, 528);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new Size(34, 24);
			this.cmdConfig.TabIndex = 38;
			this.cmdConfig.TabStop = false;
			this.cmdConfig.Visible = false;
			this.cmdConfig.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.grdTamung.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
			this.grdTamung.BackColor = SystemColors.Control;
			this.grdTamung.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc thông tin tiền tạm ứng</FilterRowInfoText></LocalizableData>";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdTamung_DesignTimeLayout.LayoutString");
			this.grdTamung.DesignTimeLayout = gridEXLayout;
			this.grdTamung.Dock = DockStyle.Fill;
			this.grdTamung.FilterMode = FilterMode.Automatic;
			this.grdTamung.FilterRowFormatStyle.BackColor = Color.FromArgb(192, 255, 192);
			this.grdTamung.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
			this.grdTamung.FlatBorderColor = SystemColors.Control;
			this.grdTamung.FocusCellFormatStyle.BackColor = Color.FromArgb(0, 192, 192);
			this.grdTamung.FocusCellFormatStyle.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold);
			this.grdTamung.FocusCellFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
			this.grdTamung.Font = new Font("Arial", 8.5f);
			this.grdTamung.GridLineColor = SystemColors.Control;
			this.grdTamung.GroupByBoxVisible = false;
			this.grdTamung.HideSelection = HideSelection.Highlight;
			this.grdTamung.Location = new Point(0, 163);
			this.grdTamung.Name = "grdTamung";
			this.grdTamung.RecordNavigator = true;
			this.grdTamung.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdTamung.Size = new Size(737, 365);
			this.grdTamung.TabIndex = 39;
			this.grdTamung.TabStop = false;
			this.grdTamung.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdTamung.TotalRowPosition = TotalRowPosition.BottomFixed;
			this.grdTamung.TreeLineColor = SystemColors.Control;
			this.grdTamung.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.grdTamung);
			base.Controls.Add(this.cmdConfig);
			base.Controls.Add(this.lblTongtien);
			base.Controls.Add(this.panel2);
			base.Name = "ucTamung";
			base.Size = new Size(737, 552);
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			((ISupportInitialize)this.grdTamung).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04001147 RID: 4423
		private action m_enAct = action.FirstOrFinished;

		// Token: 0x04001148 RID: 4424
		private bool AllowedChanged = false;

		// Token: 0x04001149 RID: 4425
		private bool AllowedChanged_maskedEdit = false;

		// Token: 0x0400114A RID: 4426
		private NoitruTamung objTamung = null;

		// Token: 0x0400114B RID: 4427
		private DataTable m_dtTimKiembenhNhan = new DataTable();

		// Token: 0x0400114C RID: 4428
		public TrangthaiNoitru _TrangthaiNoitru = TrangthaiNoitru.NoiTru;

		// Token: 0x0400114D RID: 4429
		public bool callfromMenu = true;

		// Token: 0x0400114E RID: 4430
		public KcbLuotkham objLuotkham = null;

		// Token: 0x0400114F RID: 4431
		private DataTable m_dtKhoaNoiTru = new DataTable();

		// Token: 0x04001150 RID: 4432
		public DataTable m_dtTamung = null;

		// Token: 0x04001151 RID: 4433
		private IContainer components = null;

		// Token: 0x04001152 RID: 4434
		private Panel panel2;

		// Token: 0x04001153 RID: 4435
		private CheckBox chkPrintPreview;

		// Token: 0x04001154 RID: 4436
		private CheckBox chkSaveAndPrint;

		// Token: 0x04001155 RID: 4437
		private Label lblMsg;

		// Token: 0x04001156 RID: 4438
		private UIButton cmdSua;

		// Token: 0x04001157 RID: 4439
		private UIButton cmdthemmoi;

		// Token: 0x04001158 RID: 4440
		private Label label4;

		// Token: 0x04001159 RID: 4441
		private Label label3;

		// Token: 0x0400115A RID: 4442
		private Label label6;

		// Token: 0x0400115B RID: 4443
		private AutoCompleteTextbox txtNguoithu;

		// Token: 0x0400115C RID: 4444
		private UIButton cmdGhi;

		// Token: 0x0400115D RID: 4445
		private AutoCompleteTextbox_Danhmucchung txtLydo;

		// Token: 0x0400115E RID: 4446
		private Label label5;

		// Token: 0x0400115F RID: 4447
		private global::MaskedTextBox.MaskedTextBox txtSotien;

		// Token: 0x04001160 RID: 4448
		private CalendarCombo dtpNgaythu;

		// Token: 0x04001161 RID: 4449
		private EditBox txtID;

		// Token: 0x04001162 RID: 4450
		private UIButton cmdIn;

		// Token: 0x04001163 RID: 4451
		private UIButton cmdHuy;

		// Token: 0x04001164 RID: 4452
		private UIButton cmdxoa;

		// Token: 0x04001165 RID: 4453
		private Label lblTongtien;

		// Token: 0x04001166 RID: 4454
		private UIButton cmdConfig;

		// Token: 0x04001167 RID: 4455
		public GridEX grdTamung;

		// Token: 0x02000089 RID: 137
		// (Invoke) Token: 0x060009BD RID: 2493
		public delegate void OnChangedData();
	}
}
