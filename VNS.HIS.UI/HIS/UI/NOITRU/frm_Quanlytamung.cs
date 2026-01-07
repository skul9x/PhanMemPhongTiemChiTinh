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
using MaskedTextBox;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000D8 RID: 216
	public partial class frm_Quanlytamung : Form
	{
		// Token: 0x1400000C RID: 12
		// (add) Token: 0x0600141C RID: 5148 RVA: 0x0028520C File Offset: 0x0028340C
		// (remove) Token: 0x0600141D RID: 5149 RVA: 0x00285248 File Offset: 0x00283448
		public event frm_Quanlytamung.OnChangedData _OnChangedData;

		// Token: 0x0600141E RID: 5150 RVA: 0x00285284 File Offset: 0x00283484
		public frm_Quanlytamung()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.LoadConfig();
			this.InitEvents();
			this.dtToDate.Value = (this.dtFromDate.Value = globalVariables.SysDate);
			Utility.VisiableGridEx(this.grdList, "ID", globalVariables.IsAdmin);
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x0028534C File Offset: 0x0028354C
		private void InitEvents()
		{
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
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
			this.cmdTimKiem.Click += this.cmdTimKiem_Click;
			this.cmdConfig.Click += this.cmdConfig_Click;
			this.chkSaveAndPrint.CheckedChanged += this.chkSaveAndPrint_CheckedChanged;
			this.chkPrintPreview.CheckedChanged += this.chkPrintPreview_CheckedChanged;
		}

		// Token: 0x06001420 RID: 5152 RVA: 0x002854DA File Offset: 0x002836DA
		private void chkPrintPreview_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.PreviewPhieuTamung = this.chkPrintPreview.Checked;
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x002854FE File Offset: 0x002836FE
		private void chkSaveAndPrint_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._NoitruProperties.InsaukhiLuu = this.chkSaveAndPrint.Checked;
			PropertyLib.SaveProperty(PropertyLib._NoitruProperties);
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x00285524 File Offset: 0x00283724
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

		// Token: 0x06001423 RID: 5155 RVA: 0x002855C0 File Offset: 0x002837C0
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

		// Token: 0x06001424 RID: 5156 RVA: 0x00285624 File Offset: 0x00283824
		private void grdTamung_KeyDown(object sender, KeyEventArgs e)
		{
			if (Utility.isValidGrid(this.grdTamung) && e.KeyCode == Keys.Delete)
			{
				this.cmdxoa.PerformClick();
			}
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x00285660 File Offset: 0x00283860
		private void txtSotien__OnTextChanged(string text)
		{
			if (this.AllowedChanged_maskedEdit)
			{
				Utility.SetMsg(this.lblMsg, text, false);
			}
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x0028568C File Offset: 0x0028388C
		private void cmdGhi_Click(object sender, EventArgs e)
		{
			if (this.isValidData())
			{
				try
				{
					if (this.m_enAct == action.Insert)
					{
						this.objTamung = new NoitruTamung();
						this.objTamung.IdBenhnhan = (long)Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
						this.objTamung.MaLuotkham = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
						this.objTamung.IdKhoanoitru = new short?(Utility.Int16Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdKhoanoitru)));
						this.objTamung.IdBuonggiuong = new long?((long)Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdRavien)));
						this.objTamung.IdBuong = new int?(Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBuong)));
						this.objTamung.IdGiuong = new int?(Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdGiuong)));
						this.objTamung.KieuTamung = new byte?(0);
						this.objTamung.Noitru = new byte?(1);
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
							dataRow["ten_khoanoitru"] = Utility.sDbnull(this.grdList.GetValue("ten_khoanoitru"));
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
							row["ten_khoanoitru"] = Utility.sDbnull(this.grdList.GetValue("ten_khoanoitru"));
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

		// Token: 0x06001427 RID: 5159 RVA: 0x00285B7C File Offset: 0x00283D7C
		private bool isValidData()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			this.objLuotkham = Utility.getKcbLuotkhamFromGrid(this.grdList);
			bool result;
			if (this.objLuotkham == null)
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần chọn Bệnh nhân cần tạm ứng", true);
				result = false;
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

		// Token: 0x06001428 RID: 5160 RVA: 0x00285D62 File Offset: 0x00283F62
		private void cmdHuy_Click(object sender, EventArgs e)
		{
			this.m_enAct = action.FirstOrFinished;
			this.SetControlStatus();
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x00285D74 File Offset: 0x00283F74
		private void cmdIn_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.grdList.GetDataRows().Count<GridEXRow>() <= 0)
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

		// Token: 0x0600142A RID: 5162 RVA: 0x00286020 File Offset: 0x00284220
		private void cmdxoa_Click(object sender, EventArgs e)
		{
			this.Xoatamung();
			this.m_enAct = action.FirstOrFinished;
			this.SetControlStatus();
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x00286038 File Offset: 0x00284238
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

		// Token: 0x0600142C RID: 5164 RVA: 0x0028619C File Offset: 0x0028439C
		private bool isValidXoatamung()
		{
			return true;
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x002861AF File Offset: 0x002843AF
		private void cmdSua_Click(object sender, EventArgs e)
		{
			this.m_enAct = action.Update;
			this.AllowedChanged_maskedEdit = true;
			this.SetControlStatus();
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x002861C8 File Offset: 0x002843C8
		private void cmdthemmoi_Click(object sender, EventArgs e)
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

		// Token: 0x0600142F RID: 5167 RVA: 0x00286244 File Offset: 0x00284444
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

		// Token: 0x06001430 RID: 5168 RVA: 0x0028658C File Offset: 0x0028478C
		private void grdTamung_SelectionChanged(object sender, EventArgs e)
		{
			if (this.AllowedChanged)
			{
				this.FillData();
			}
		}

		// Token: 0x06001431 RID: 5169 RVA: 0x002865B0 File Offset: 0x002847B0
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

		// Token: 0x06001432 RID: 5170 RVA: 0x0028677C File Offset: 0x0028497C
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x00286786 File Offset: 0x00284986
		private void frm_Quanlytamung_Load(object sender, EventArgs e)
		{
			this.AutoCompleteTextBox();
			this.InitData();
			this.fillSearchData();
			this.TimKiemThongTin();
			this.SetControlStatus();
			this.ModifyCommand();
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x002867B4 File Offset: 0x002849B4
		private void fillSearchData()
		{
			try
			{
				if (this.objLuotkham != null)
				{
					this.txtPatientCode.Text = this.objLuotkham.MaLuotkham;
					this.txtPatientName.Clear();
					this.chkByDate.Checked = false;
					this.cboKhoaChuyenDen.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x00286828 File Offset: 0x00284A28
		private void InitData()
		{
			this.m_dtKhoaNoiTru = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
			DataBinding.BindDataCombobox(this.cboKhoaChuyenDen, this.m_dtKhoaNoiTru, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "", true);
			string rowFilter = "1=1";
			this.m_dtKhoaNoiTru.DefaultView.RowFilter = rowFilter;
			this.m_dtKhoaNoiTru.AcceptChanges();
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x0028688D File Offset: 0x00284A8D
		private void AutoCompleteTextBox()
		{
			this.txtLydo.Init();
			this.AutoCompleteTextBox_nguoithu();
			this.txtNguoithu.SetId(globalVariables.gv_intIDNhanvien);
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x00286940 File Offset: 0x00284B40
		private void AutoCompleteTextBox_nguoithu()
		{
			DataTable dataTable = SPs.DmucLaydanhsachTnv().GetDataSet().Tables[0];
			try
			{
				if (dataTable != null)
				{
					if (!dataTable.Columns.Contains("ShortCut"))
					{
						dataTable.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[DmucNhanvien.Columns.TenNhanvien].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucNhanvien.Columns.TenNhanvien].ToString().Trim());
						string text2 = dataRow[DmucNhanvien.Columns.MaNhanvien].ToString().Trim();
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
					List<string> autoCompleteList = new List<string>();
					EnumerableRowCollection<string> source = from p in dataTable.AsEnumerable()
					select string.Concat(new string[]
					{
						p[DmucNhanvien.Columns.IdNhanvien].ToString(),
						"#",
						p[DmucNhanvien.Columns.MaNhanvien].ToString(),
						"@",
						p[DmucNhanvien.Columns.TenNhanvien].ToString(),
						"@",
						p["shortcut"].ToString()
					});
					autoCompleteList = source.ToList<string>();
					this.txtNguoithu.AutoCompleteList = autoCompleteList;
					this.txtNguoithu.TextAlign = HorizontalAlignment.Left;
					this.txtNguoithu.CaseSensitive = false;
					this.txtNguoithu.MinTypedCharacters = 1;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
			}
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x00286C10 File Offset: 0x00284E10
		private void cmdTimKiem_Click(object sender, EventArgs e)
		{
			this.TimKiemThongTin();
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x00286C1C File Offset: 0x00284E1C
		private void ModifyCommand()
		{
			bool flag = Utility.isValidGrid(this.grdList);
			bool flag2 = Utility.isValidGrid(this.grdTamung);
			this.cmdSua.Enabled = (flag && flag2);
			this.cmdxoa.Enabled = (flag && flag2);
			this.cmdIn.Enabled = (flag && flag2);
			this.cmdthemmoi.Enabled = flag;
			this.cmdGhi.Enabled = (this.m_enAct != action.FirstOrFinished);
			this.cmdHuy.Enabled = this.cmdGhi.Enabled;
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x00286CBC File Offset: 0x00284EBC
		private void TimKiemThongTin()
		{
			this.m_dtTimKiembenhNhan = SPs.NoitruTimkiembenhnhan(new int?(Utility.Int32Dbnull(this.cboKhoaChuyenDen.SelectedValue)), this.txtPatientCode.Text, new int?(1), this.chkByDate.Checked ? this.dtFromDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", string.Empty, new short?(Utility.Int16Dbnull(-1)), new int?(-1), new int?(0)).GetDataSet().Tables[0];
			this._rowFilter = "1=1";
			Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtTimKiembenhNhan, true, true, this._rowFilter, "");
			this.AllowedChanged = true;
			this.grdList.MoveFirst();
			if (this.grdList.GetDataRows().Length <= 0)
			{
				Utility.SetMsg(this.lblMsg, "", false);
				this.lblTongtien.Text = "Tổng tiền:";
			}
			this.ModifyCommand();
		}

		// Token: 0x0600143B RID: 5179 RVA: 0x00286E04 File Offset: 0x00285004
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x0600143C RID: 5180 RVA: 0x00286E38 File Offset: 0x00285038
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			this.LayLichsuTamung();
			this.m_enAct = action.FirstOrFinished;
			this.SetControlStatus();
			this.ModifyCommand();
		}

		// Token: 0x0600143D RID: 5181 RVA: 0x00286E58 File Offset: 0x00285058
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

		// Token: 0x0600143E RID: 5182 RVA: 0x00286ED4 File Offset: 0x002850D4
		private void LayLichsuTamung()
		{
			try
			{
				this.objLuotkham = Utility.getKcbLuotkhamFromGrid(this.grdList);
				this.m_dtTamung = new KCB_THAMKHAM().NoitruTimkiemlichsuNoptientamung(Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham)), Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan)), 0, -1, 1);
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
				this.setTongtienStatus();
				this.ShowLSuTamung();
			}
		}

		// Token: 0x0600143F RID: 5183 RVA: 0x00287004 File Offset: 0x00285204
		private void ShowLSuTamung()
		{
			if (!Utility.isValidGrid(this.grdList) || this.grdTamung.GetDataRows().Length <= 1)
			{
				this.grdTamung.Width = 0;
			}
			else
			{
				this.grdTamung.Width = 425;
			}
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x0028705C File Offset: 0x0028525C
		private void txtPatientCode_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.LoadMaLanKham();
				this.chkByDate.Checked = false;
				this.cmdTimKiem.PerformClick();
			}
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x002870A0 File Offset: 0x002852A0
		private void LoadMaLanKham()
		{
			this.MaLuotkham = Utility.sDbnull(this.txtPatientCode.Text.Trim());
			if (!string.IsNullOrEmpty(this.MaLuotkham) && this.txtPatientCode.Text.Length < 8)
			{
				this.MaLuotkham = Utility.AutoFullPatientCode(this.txtPatientCode.Text);
				this.txtPatientCode.Text = this.MaLuotkham;
				this.txtPatientCode.Select(this.txtPatientCode.Text.Length, this.txtPatientCode.Text.Length);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06001442 RID: 5186 RVA: 0x0028714C File Offset: 0x0028534C
		// (set) Token: 0x06001443 RID: 5187 RVA: 0x00287163 File Offset: 0x00285363
		private string MaLuotkham { get; set; }

		// Token: 0x06001444 RID: 5188 RVA: 0x0028716C File Offset: 0x0028536C
		private void frm_Quanlytamung_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
			else if (e.KeyCode == Keys.F3)
			{
				this.cmdTimKiem.PerformClick();
			}
			else if (e.KeyCode == Keys.Escape)
			{
				if (this.m_enAct == action.FirstOrFinished)
				{
					base.Close();
				}
				else
				{
					this.cmdHuy.PerformClick();
				}
			}
			else if (e.KeyCode == Keys.F2)
			{
				this.txtPatientCode.Focus();
				this.txtPatientCode.SelectAll();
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

		// Token: 0x06001445 RID: 5189 RVA: 0x002872A6 File Offset: 0x002854A6
		private void LoadConfig()
		{
			this.chkPrintPreview.Checked = PropertyLib._MayInProperties.PreviewPhieuTamung;
			this.chkSaveAndPrint.Checked = PropertyLib._NoitruProperties.InsaukhiLuu;
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x002872D8 File Offset: 0x002854D8
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._NoitruProperties);
			frm_Properties.ShowDialog();
			this.LoadConfig();
		}

		// Token: 0x04002294 RID: 8852
		private action m_enAct = action.FirstOrFinished;

		// Token: 0x04002295 RID: 8853
		private bool AllowedChanged = false;

		// Token: 0x04002296 RID: 8854
		private bool AllowedChanged_maskedEdit = false;

		// Token: 0x04002297 RID: 8855
		private NoitruTamung objTamung = null;

		// Token: 0x04002298 RID: 8856
		private DataTable m_dtTimKiembenhNhan = new DataTable();

		// Token: 0x04002299 RID: 8857
		public TrangthaiNoitru _TrangthaiNoitru = TrangthaiNoitru.NoiTru;

		// Token: 0x0400229A RID: 8858
		public bool callfromMenu = true;

		// Token: 0x0400229B RID: 8859
		public KcbLuotkham objLuotkham = null;

		// Token: 0x0400229C RID: 8860
		private DataTable m_dtKhoaNoiTru = new DataTable();

		// Token: 0x0400229D RID: 8861
		private string _rowFilter = "1=1";

		// Token: 0x0400229E RID: 8862
		private DataTable m_dtTamung = null;

		// Token: 0x020000D9 RID: 217
		// (Invoke) Token: 0x0600144B RID: 5195
		public delegate void OnChangedData();
	}
}
