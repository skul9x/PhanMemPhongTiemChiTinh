using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.Common.Layouts;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using Janus.Windows.UI.Tab;
using MaskedTextBox;
using NLog;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.Forms.NGOAITRU;
using VNS.Libs;
using VNS.Properties;
using VNS.UCs;
using VNS.UI.QMS;

namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000CB RID: 203
	public partial class frm_KCB_Thamkham_Tiemchung : BaseForm
	{
		// Token: 0x060011D0 RID: 4560 RVA: 0x0022F244 File Offset: 0x0022D444
		public frm_KCB_Thamkham_Tiemchung(string sThamso)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			this.Args = sThamso;
			this.log = LogManager.GetCurrentClassLogger();
			List<string> list = sThamso.Split(new char[]
			{
				';'
			}).ToList<string>();
			foreach (string text in list)
			{
				this.kieukham = this.kieukham + "," + text.Split(new char[]
				{
					'-'
				})[1];
			}
			this.dtInput_Date.Value = (this.dtpCreatedDate.Value = (this.dtNgayNhapVien.Value = globalVariables.SysDate));
			this.dtFromDate.Value = globalVariables.SysDate;
			this.dtToDate.Value = globalVariables.SysDate;
			this.LoadLaserPrinters();
			this.CauHinhQMS();
			this.CauHinhThamKham();
			this.txtIdKhoaNoiTru.Visible = (this.txtPatientDept_ID.Visible = globalVariables.IsAdmin);
			this.InitEvents();
		}

		// Token: 0x060011D1 RID: 4561 RVA: 0x0022F63C File Offset: 0x0022D83C
		private void InitEvents()
		{
			base.FormClosing += this.frm_LAOKHOA_Add_TIEPDON_BN_FormClosing;
			base.Load += this.frm_KCB_Thamkham_Tiemchung_Load;
			base.KeyDown += this.frm_KCB_Thamkham_Tiemchung_KeyDown;
			this.txtSoKham.LostFocus += this.txtSoKham_LostFocus;
			this.txtSoKham.Click += this.txtSoKham_Click;
			this.txtSoKham.KeyDown += this.txtSoKham_KeyDown;
			this.cmdSearch.Click += this.cmdSearch_Click;
			this.radChuaKham.CheckedChanged += this.radChuaKham_CheckedChanged;
			this.radDaKham.CheckedChanged += this.radDaKham_CheckedChanged;
			this.txtPatient_Code.KeyDown += this.txtPatient_Code_KeyDown;
			this.grdList.ColumnButtonClick += this.grdList_ColumnButtonClick;
			this.grdList.KeyDown += this.grdList_KeyDown;
			this.grdList.DoubleClick += this.grdList_DoubleClick;
			this.grdList.MouseClick += this.grdList_MouseClick;
			this.grdPresDetail.UpdatingCell += this.grdPresDetail_UpdatingCell;
			this.cmdSave.Click += this.cmdSave_Click;
			this.cmdChuyenVien.Click += this.cmdChuyenVien_Click;
			this.cmdCauHinh.Click += this.cmdCauHinh_Click;
			this.cboLaserPrinters.SelectedIndexChanged += this.cboLaserPrinters_SelectedIndexChanged;
			this.cboA4Donthuoc.SelectedIndexChanged += this.cboA4_SelectedIndexChanged;
			this.cboPrintPreviewDonthuoc.SelectedIndexChanged += this.cboPrintPreview_SelectedIndexChanged;
			this.cmdCreateNewPres.Click += this.cmdCreateNewPres_Click;
			this.cmdUpdatePres.Click += this.cmdUpdatePres_Click;
			this.cmdDeletePres.Click += this.cmdDeletePres_Click;
			this.cmdPrintPres.Click += this.cmdPrintPres_Click;
			this.mnuDelDrug.Click += this.mnuDelDrug_Click;
			this.mnuDelVTTH.Click += this.mnuDelVTTH_Click;
			this.cmdThamkhamConfig.Click += this.cmdThamkhamConfig_Click;
			this.cmdUnlock.Click += this.cmdUnlock_Click;
			this.cmdChuyenPhong.Click += this.cmdChuyenPhong_Click;
			this.txtKet_Luan._OnShowData += this.txtKet_Luan__OnShowData;
			this.txtChongchidinhkhac._OnShowData += this.txtChongchidinhkhac__OnShowData;
			this.txtHuongdieutri._OnShowData += this.txtHuongdieutri__OnShowData;
			this.txtKet_Luan._OnSaveAs += this.txtKet_Luan__OnSaveAs;
			this.txtChongchidinhkhac._OnSaveAs += this.txtChongchidinhkhac__OnSaveAs;
			this.txtHuongdieutri._OnSaveAs += this.txtHuongdieutri__OnSaveAs;
			this.cmdThemphieuVT.Click += this.cmdThemphieuVT_Click;
			this.cmdSuaphieuVT.Click += this.cmdSuaphieuVT_Click;
			this.cmdXoaphieuVT.Click += this.cmdXoaphieuVT_Click;
			this.cmdInphieuVT.Click += this.cmdInphieuVT_Click;
			this.cmdLuuChandoan.Click += this.cmdLuuChandoan_Click;
			this.txtPhanungSautiem._OnShowData += this.txtPhanungSautiem__OnShowData;
			this.chkKPL_All.CheckedChanged += this.chkKPL_All_CheckedChanged;
			this.chkKPL_Daochon.CheckedChanged += this.chkKPL_Daochon_CheckedChanged;
			this.chkKL_All.CheckedChanged += this.chkKL_All_CheckedChanged;
			this.chkKL_Daochon.CheckedChanged += this.chkKL_Daochon_CheckedChanged;
			this.chkKPL1.CheckedChanged += this._CheckedChanged;
			this.chkKPL2.CheckedChanged += this._CheckedChanged;
			this.chkKPL3.CheckedChanged += this._CheckedChanged;
			this.chkKPL4.CheckedChanged += this._CheckedChanged;
			this.chkKPL5.CheckedChanged += this._CheckedChanged;
			this.chkKPL6.CheckedChanged += this._CheckedChanged;
			this.chkKPL7.CheckedChanged += this._CheckedChanged;
			this.chkKPL8.CheckedChanged += this._CheckedChanged;
			this.chkKL2.CheckedChanged += this._CheckedChanged;
			this.chkKL3.CheckedChanged += this._CheckedChanged;
			this.chkPhanungVacxin.CheckedChanged += this.chkPhanungVacxin_CheckedChanged;
			this.txtVacxin._OnEnterMe += this.txtVacxin__OnEnterMe;
			this.cmdDatiem.Click += this.cmdDatiem_Click;
			this.cmdChuatiem.Click += this.cmdChuatiem_Click;
			this.chkMuithu.CheckedChanged += this.chkMuithu_CheckedChanged;
			this.chkHennhaclai.CheckedChanged += this.chkHennhaclai_CheckedChanged;
			this.cmdInbangke.Click += this.cmdInbangke_Click;
			this.txtKQ._OnShowData += this.txtKQ__OnShowData;
			this.txtLydotiem._OnShowData += this.txtLydotiem__OnShowData;
			this.chkNgaytiem.CheckedChanged += this.chkNgaytiem_CheckedChanged;
			this.cmdKecongtiem.Click += this.cmdKecongtiem_Click;
			this.cmdInbangke_1.Click += this.cmdInbangke_1_Click;
			this.cmdLapphieuhenTC.Click += this.cmdLapphieuhenTC_Click;
		}

		// Token: 0x060011D2 RID: 4562 RVA: 0x0022FCB4 File Offset: 0x0022DEB4
		private void cmdLapphieuhenTC_Click(object sender, EventArgs e)
		{
			if (this.objBenhnhan != null && this.objLuotkham != null && this.objkcbdangky != null)
			{
				new frm_KCB_Lapphieuhen_Tiemchung
				{
					objLuotkham = this.objLuotkham,
					objBN = this.objBenhnhan
				}.ShowDialog();
			}
		}

		// Token: 0x060011D3 RID: 4563 RVA: 0x0022FD0A File Offset: 0x0022DF0A
		private void cmdInbangke_1_Click(object sender, EventArgs e)
		{
			this.cmdInbangke_Click(this.cmdInbangke, e);
		}

		// Token: 0x060011D4 RID: 4564 RVA: 0x0022FD1C File Offset: 0x0022DF1C
		private void LayCongtiem()
		{
			this.m_dtCongtiem = new Select().From(KcbChidinhcl.Schema).Where(KcbChidinhcl.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(KcbChidinhcl.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(KcbChidinhcl.Columns.KieuChidinh).IsEqualTo(4).ExecuteDataSet().Tables[0];
			if (this.m_dtCongtiem != null && this.m_dtCongtiem.Rows.Count > 0)
			{
				this.errorProvider1.Clear();
			}
			else
			{
				this.errorProvider1.SetError(this.cmdKecongtiem, "Chú ý: Chưa kê khai công tiêm chủng");
			}
		}

		// Token: 0x060011D5 RID: 4565 RVA: 0x0022FDEC File Offset: 0x0022DFEC
		private void cmdKecongtiem_Click(object sender, EventArgs e)
		{
			if (this.m_dtChitietDonthuoc != null && this.m_dtChitietDonthuoc.Rows.Count <= 0)
			{
				Utility.ShowMsg("Chú ý: Bạn nên kê vắc xin tiêm trước khi kê công tiêm chủng");
			}
			DataRow[] array = this.m_dtCongtiem.Select("1=1");
			if (array.Length <= 0)
			{
				this.ThemCongtiem();
			}
			else
			{
				this.CapnhatCongtiem(Utility.Int64Dbnull(array[0]["id_chidinh"], 0));
			}
		}

		// Token: 0x060011D6 RID: 4566 RVA: 0x0022FE70 File Offset: 0x0022E070
		private void ThemCongtiem()
		{
			try
			{
				frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("CONGTIEM", 4);
				frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-100";
				frm_KCB_CHIDINH_CLS.AutoAddAfterCheck = true;
				frm_KCB_CHIDINH_CLS.Exam_ID = Utility.Int32Dbnull(this.txtExam_ID.Text);
				frm_KCB_CHIDINH_CLS.objLuotkham = this.objLuotkham;
				frm_KCB_CHIDINH_CLS.objBenhnhan = this.objBenhnhan;
				frm_KCB_CHIDINH_CLS.objPhieudieutriNoitru = null;
				frm_KCB_CHIDINH_CLS.m_eAction = action.Insert;
				frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-1";
				frm_KCB_CHIDINH_CLS.HosStatus = 0;
				frm_KCB_CHIDINH_CLS.ShowDialog();
				if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
				{
					this.LayCongtiem();
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.txtPatient_Code.Focus();
				this.txtPatient_Code.SelectAll();
			}
		}

		// Token: 0x060011D7 RID: 4567 RVA: 0x0022FF58 File Offset: 0x0022E158
		private void CapnhatCongtiem(long idChidinh)
		{
			try
			{
				frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("CONGTIEM", 4);
				frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-100";
				frm_KCB_CHIDINH_CLS.AutoAddAfterCheck = true;
				frm_KCB_CHIDINH_CLS.Exam_ID = Utility.Int32Dbnull(this.txtExam_ID.Text);
				frm_KCB_CHIDINH_CLS.objLuotkham = this.objLuotkham;
				frm_KCB_CHIDINH_CLS.objBenhnhan = this.objBenhnhan;
				frm_KCB_CHIDINH_CLS.objPhieudieutriNoitru = null;
				frm_KCB_CHIDINH_CLS.m_eAction = action.Update;
				frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = idChidinh.ToString();
				frm_KCB_CHIDINH_CLS.HosStatus = 0;
				frm_KCB_CHIDINH_CLS.ShowDialog();
				if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
				{
					this.LayCongtiem();
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.txtPatient_Code.Focus();
				this.txtPatient_Code.SelectAll();
			}
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x00230040 File Offset: 0x0022E240
		private void chkNgaytiem_CheckedChanged(object sender, EventArgs e)
		{
			this.dtpNgaysudung.Enabled = this.chkNgaytiem.Checked;
			if (this.chkNgaytiem.Checked)
			{
				this.dtpNgaysudung.Focus();
			}
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x00230084 File Offset: 0x0022E284
		private void txtLydotiem__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLydotiem.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtLydotiem.myCode;
				this.txtLydotiem.Init();
				this.txtLydotiem.SetCode(myCode);
				this.txtLydotiem.Focus();
			}
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x002300E8 File Offset: 0x0022E2E8
		private void txtKQ__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtKQ.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtKQ.myCode;
				this.txtKQ.Init();
				this.txtKQ.SetCode(myCode);
				this.txtKQ.Focus();
			}
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x0023014C File Offset: 0x0022E34C
		private void cmdInbangke_Click(object sender, EventArgs e)
		{
			if (this._kcbChandoanKetluan == null)
			{
				Utility.ShowMsg("Bạn cần lưu thông tin khám phân loại và phải kê đơn vắc xin trước khi thực hiện in bảng kê trước tiêm chủng");
			}
			else if (this._kcbChandoanKetluan != null && this.objLuotkham != null && this.objkcbdangky != null)
			{
				DataTable dataTable = this._KCB_THAMKHAM.KcbTiemchungInbangketruocTiemchung(new long?(this.objLuotkham.IdBenhnhan), this.objLuotkham.MaLuotkham, new long?(this._kcbChandoanKetluan.IdKham), new long?(-1L), new int?(-1));
				THU_VIEN_CHUNG.CreateXML(dataTable, "thamkham_tiemchung_bangketruoctiemchung.xml");
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo theo điều kiện bạn chọn", "Thông báo", MessageBoxIcon.Asterisk);
				}
				else
				{
					string text = "";
					string path = "";
					Utility.UpdateLogotoDatatable(ref dataTable);
					int num = Utility.Int32Dbnull((this.objLuotkham.NgayTiepdon - Convert.ToDateTime(this.objBenhnhan.NgaySinh)).TotalDays);
					if (Utility.sDbnull(this.objBenhnhan.SoTiemchungQg, "") != "")
					{
						Utility.CreateBarcodeData(ref dataTable, this.objBenhnhan.SoTiemchungQg);
					}
					else
					{
						Utility.CreateBarcodeData(ref dataTable, this.objLuotkham.MaLuotkham);
					}
					Dotuoi dotuoi = 0;
					if (num > 30)
					{
						dotuoi = 2;
					}
					string text2 = (dotuoi == null) ? "thamkham_Inbangketruoctiemchung_tresosinh" : "thamkham_Inbangketruoctiemchung_nguoilon";
					ReportDocument report = Utility.GetReport(text2, ref text, ref path);
					if (report != null)
					{
						string text3 = globalVariables.gv_strTenNhanvien;
						if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
						{
							text3 = globalVariables.UserName;
						}
						try
						{
							frmPrintPreview frmPrintPreview = new frmPrintPreview(text, report, true, dataTable.Rows.Count > 0);
							report.SetDataSource(dataTable);
							frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
							frmPrintPreview.mv_sReportCode = text2;
							Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
							Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
							Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
							Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
							Utility.SetParameterValue(report, "sTitleReport", text);
							Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
							Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, this.objLuotkham.NgayTiepdon));
							frmPrintPreview.crptViewer.ReportSource = report;
							frmPrintPreview.ShowDialog();
						}
						catch (Exception ex)
						{
							Utility.CatchException(ex);
						}
					}
				}
			}
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x00230438 File Offset: 0x0022E638
		private void chkHennhaclai_CheckedChanged(object sender, EventArgs e)
		{
			this.dtpHennhaclai.Enabled = this.chkHennhaclai.Checked;
			if (this.chkHennhaclai.Checked)
			{
				this.dtpHennhaclai.Focus();
			}
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x0023047C File Offset: 0x0022E67C
		private void chkMuithu_CheckedChanged(object sender, EventArgs e)
		{
			this.txtMuithu.Enabled = this.chkMuithu.Checked;
			this.txtMuithu.ReadOnly = !this.chkMuithu.Checked;
			if (this.chkMuithu.Checked)
			{
				this.txtMuithu.Focus();
			}
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x002304DC File Offset: 0x0022E6DC
		private void cmdChuatiem_Click(object sender, EventArgs e)
		{
			try
			{
				this._KCB_THAMKHAM.DanhdautrangthaiTiem(this.objChitiet, this.objkcbdangky.IdKham, false);
				if (this.objChitiet != null)
				{
					this.objChitiet.DaDung = new byte?(0);
					DataRow[] array = this.m_dtChitietDonthuoc.Select(KcbDonthuocChitiet.Columns.IdChitietdonthuoc + "=" + this.objChitiet.IdChitietdonthuoc.ToString());
					if (array.Length > 0)
					{
						array[0][KcbDonthuocChitiet.Columns.DaDung] = 0;
						this.m_dtChitietDonthuoc.AcceptChanges();
					}
				}
				else
				{
					foreach (object obj in this.m_dtChitietDonthuoc.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow[KcbDonthuocChitiet.Columns.DaDung] = 0;
					}
					this.m_dtChitietDonthuoc.AcceptChanges();
				}
				this.ModifyButtonTiemChung();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x0023063C File Offset: 0x0022E83C
		private void cmdDatiem_Click(object sender, EventArgs e)
		{
			try
			{
				this._KCB_THAMKHAM.DanhdautrangthaiTiem(this.objChitiet, this.objkcbdangky.IdKham, true);
				if (this.objChitiet != null)
				{
					this.objChitiet.DaDung = new byte?(1);
					DataRow[] array = this.m_dtChitietDonthuoc.Select(KcbDonthuocChitiet.Columns.IdChitietdonthuoc + "=" + this.objChitiet.IdChitietdonthuoc.ToString());
					if (array.Length > 0)
					{
						array[0][KcbDonthuocChitiet.Columns.DaDung] = 1;
						this.m_dtChitietDonthuoc.AcceptChanges();
					}
				}
				else
				{
					foreach (object obj in this.m_dtChitietDonthuoc.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow[KcbDonthuocChitiet.Columns.DaDung] = 1;
					}
					this.m_dtChitietDonthuoc.AcceptChanges();
				}
				this.ModifyButtonTiemChung();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060011E0 RID: 4576 RVA: 0x0023079C File Offset: 0x0022E99C
		private void Luurieng()
		{
			if (!this.chkPhanungVacxin.Checked)
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần chọn vắc xin cần lưu riêng", true);
				this.chkPhanungVacxin.Focus();
			}
			else if (this.chkPhanungVacxin.Checked && this.objChitiet == null)
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần chọn vắc xin cần lưu riêng", true);
				this.txtVacxin.Focus();
			}
			else if (Utility.Int32Dbnull(this.txtMuithu.Text, -1) <= 0)
			{
				Utility.SetMsg(this.lblMsg, "Số mũi phải lớn hơn hoặc bằng 1", true);
				this.txtMuithu.Focus();
			}
			else if (this.objChitiet != null)
			{
				this.objChitiet.PhanungSautiem = this.txtPhanungSautiem.myCode;
				this.objChitiet.Xutri = this.txtHuongdieutri.myCode;
				this.objChitiet.KetluanNguyennhan = this.txtKet_Luan.myCode;
				this.objChitiet.NgaySudung = new DateTime?(this.dtpNgaysudung.Value);
				this.objChitiet.LydoTiemchung = this.txtLydotiem.myCode;
				this.objChitiet.KetQua = this.txtKQ.myCode;
				this.objChitiet.MuiThu = new byte?(Utility.ByteDbnull(this.txtMuithu.Text, 1));
				if (this.chkHennhaclai.Checked)
				{
					this.objChitiet.NgayhenMuiketiep = new DateTime?(this.dtpHennhaclai.Value);
				}
				else
				{
					this.objChitiet.NgayhenMuiketiep = null;
				}
				this.objChitiet.NguoiTiem = new short?(Utility.Int16Dbnull(this.txtNguoitiem.MyID, -1));
				this._KCB_THAMKHAM.LuuHoibenhvaChandoan(null, this.objChitiet, true);
			}
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x002309AC File Offset: 0x0022EBAC
		private void txtVacxin__OnEnterMe()
		{
			try
			{
				this.errorProvider1.Clear();
				if (this.chkPhanungVacxin.Checked)
				{
					this.objChitiet = ReadOnlyRecord<KcbDonthuocChitiet>.FetchByID(Utility.sDbnull(this.txtVacxin.MyID, "-1"));
					if (this.objChitiet != null)
					{
						this.txtPhanungSautiem.SetCode(this.objChitiet.PhanungSautiem);
						this.txtHuongdieutri.SetCode(this.objChitiet.Xutri);
						this.txtKet_Luan.SetCode(this.objChitiet.KetluanNguyennhan);
						this.txtKQ.SetCode(this.objChitiet.KetQua);
						this.txtMuithu.Text = Utility.sDbnull(this.objChitiet.MuiThu);
						this.txtNguoitiem.SetId(this.objChitiet.NguoiTiem);
						this.txtLydotiem.SetCode(this.objChitiet.LydoTiemchung);
						this.chkMuithu.Enabled = (this.chkPhanungVacxin.Checked && this.objChitiet != null);
						this.chkHennhaclai.Enabled = (this.chkNgaytiem.Enabled = this.chkMuithu.Enabled);
						this.chkHennhaclai.Checked = (this.chkHennhaclai.Enabled && this.objChitiet.NgayhenMuiketiep != null);
						if (this.chkHennhaclai.Checked)
						{
							if (this.objChitiet.NgayhenMuiketiep != null)
							{
								this.dtpHennhaclai.Value = this.objChitiet.NgayhenMuiketiep.Value;
							}
							else
							{
								this.dtpHennhaclai.Value = globalVariables.SysDate;
							}
						}
						this.dtpNgaysudung.Value = this.objChitiet.NgaySudung.Value;
						this.cmdChuatiem.Enabled = Utility.Byte2Bool(this.objChitiet.DaDung);
						this.cmdDatiem.Enabled = !this.cmdChuatiem.Enabled;
						this.pnlPhanungsautiem.Enabled = this.cmdChuatiem.Enabled;
						if (!this.pnlPhanungsautiem.Enabled)
						{
							this.errorProvider1.SetError(this.chkPhanungVacxin, "Cần phát vắc xin cho Bệnh nhân và đánh dấu trạng thái Đã tiêm trước khi thực hiện nhập liệu thông tin phản ứng sau tiêm chủng");
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x00230C54 File Offset: 0x0022EE54
		private void chkPhanungVacxin_CheckedChanged(object sender, EventArgs e)
		{
			this.code1 = this.txtPhanungSautiem.myCode;
			this.code2 = this.txtHuongdieutri.myCode;
			this.code3 = this.txtKQ.myCode;
			this.code4 = this.txtKet_Luan.myCode;
			this.errorProvider1.Clear();
			this.txtVacxin.Enabled = this.chkPhanungVacxin.Checked;
			this.chkMuithu.Enabled = this.chkPhanungVacxin.Checked;
			this.dtpHennhaclai.Enabled = this.chkPhanungVacxin.Checked;
			this.txtNguoitiem.Enabled = this.chkPhanungVacxin.Checked;
			this.txtLydotiem.Enabled = this.txtNguoitiem.Enabled;
			this.chkNgaytiem.Enabled = this.chkMuithu.Enabled;
			this.txtVacxin.Focus();
			this.txtVacxin.SelectAll();
			if (!this.chkPhanungVacxin.Checked)
			{
				this.objChitiet = null;
				if (this._kcbChandoanKetluan != null)
				{
					this.txtPhanungSautiem.SetCode(this._kcbChandoanKetluan.PhanungSautiemchung);
					this.txtHuongdieutri.SetCode(this._kcbChandoanKetluan.HuongDieutri);
					this.txtKet_Luan.SetCode(this._kcbChandoanKetluan.KetluanNguyennhan);
					this.txtKQ.SetCode(this._kcbChandoanKetluan.Ketluan);
				}
				this.ModifyButtonTiemChung();
			}
			else
			{
				this.objChitiet = ReadOnlyRecord<KcbDonthuocChitiet>.FetchByID(Utility.sDbnull(this.txtVacxin.MyID, "-1"));
				if (this.objChitiet != null)
				{
					this.txtPhanungSautiem.SetCode(this.objChitiet.PhanungSautiem);
					this.txtHuongdieutri.SetCode(this.objChitiet.Xutri);
					this.txtKet_Luan.SetCode(this.objChitiet.KetluanNguyennhan);
					this.txtKQ.SetCode(this.objChitiet.KetQua);
					this.txtMuithu.Text = Utility.sDbnull(this.objChitiet.MuiThu);
					this.txtNguoitiem.SetId(this.objChitiet.NguoiTiem);
					this.txtLydotiem.SetCode(this.objChitiet.LydoTiemchung);
					this.chkMuithu.Enabled = (this.chkPhanungVacxin.Checked && this.objChitiet != null);
					this.chkHennhaclai.Checked = (this.chkHennhaclai.Enabled = this.chkMuithu.Enabled);
					if (this.chkHennhaclai.Checked && this.objChitiet.NgayhenMuiketiep != null)
					{
						this.dtpHennhaclai.Value = this.objChitiet.NgayhenMuiketiep.Value;
					}
					this.dtpNgaysudung.Value = this.objChitiet.NgaySudung.Value;
					this.cmdChuatiem.Enabled = Utility.Byte2Bool(this.objChitiet.DaDung);
					this.cmdDatiem.Enabled = !this.cmdChuatiem.Enabled;
					this.pnlPhanungsautiem.Enabled = this.cmdChuatiem.Enabled;
					if (!this.pnlPhanungsautiem.Enabled)
					{
						this.errorProvider1.SetError(this.chkPhanungVacxin, "Cần phát vắc xin cho Bệnh nhân và đánh dấu trạng thái Đã tiêm trước khi thực hiện nhập liệu thông tin phản ứng sau tiêm chủng");
					}
				}
				else
				{
					this.txtPhanungSautiem.SetCode("-1");
					this.txtHuongdieutri.SetCode("-1");
					this.txtKQ.SetCode("-1");
					this.txtKet_Luan.SetCode("-1");
					this.chkHennhaclai.Checked = false;
					this.cmdChuatiem.Enabled = (this.cmdDatiem.Enabled = (this.pnlPhanungsautiem.Enabled = false));
				}
			}
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x00231078 File Offset: 0x0022F278
		private void _CheckedChanged(object sender, EventArgs e)
		{
			bool flag = this.chkKPL1.Checked || this.chkKPL2.Checked || this.chkKPL3.Checked || this.chkKPL4.Checked || this.chkKPL5.Checked || this.chkKPL6.Checked || this.chkKPL7.Checked || this.chkKPL8.Checked || this.chkKPL9.Checked;
			bool flag2 = this.chkKL2.Checked || this.chkKL3.Checked;
			this.chkKL1.Enabled = (!flag && !flag2);
			this.chkKL1.Checked = (!flag && !flag2 && this.chkKL1.Checked);
			this.errorProvider1.Clear();
			if (this.grdPresDetail.GetDataRows().Length > 0 && ((UICheckBox)sender).Checked)
			{
				((UICheckBox)sender).Checked = false;
				this.errorProvider1.SetError(this.cmdLuuChandoan, "Đã có đơn vắc xin nên không cho phép đánh dấu các điều kiện không đủ điều kiện tiêm chủng");
			}
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x002311AC File Offset: 0x0022F3AC
		private void chkKL_Daochon_CheckedChanged(object sender, EventArgs e)
		{
			this.chkKL1.Checked = !this.chkKL1.Checked;
			this.chkKL2.Checked = !this.chkKL2.Checked;
			this.chkKL3.Checked = !this.chkKL3.Checked;
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x00231208 File Offset: 0x0022F408
		private void chkKL_All_CheckedChanged(object sender, EventArgs e)
		{
			this.chkKL1.Checked = (this.chkKL2.Checked = (this.chkKL3.Checked = this.chkKL_All.Checked));
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x0023124C File Offset: 0x0022F44C
		private void chkKPL_Daochon_CheckedChanged(object sender, EventArgs e)
		{
			this.chkKPL1.Checked = !this.chkKPL1.Checked;
			this.chkKPL2.Checked = !this.chkKPL2.Checked;
			this.chkKPL3.Checked = !this.chkKPL3.Checked;
			this.chkKPL4.Checked = !this.chkKPL4.Checked;
			this.chkKPL5.Checked = !this.chkKPL5.Checked;
			this.chkKPL6.Checked = !this.chkKPL6.Checked;
			this.chkKPL7.Checked = !this.chkKPL7.Checked;
			this.chkKPL8.Checked = !this.chkKPL8.Checked;
			this.chkKPL9.Checked = !this.chkKPL9.Checked;
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x00231344 File Offset: 0x0022F544
		private void chkKPL_All_CheckedChanged(object sender, EventArgs e)
		{
			this.chkKPL1.Checked = (this.chkKPL2.Checked = (this.chkKPL3.Checked = (this.chkKPL4.Checked = (this.chkKPL5.Checked = (this.chkKPL6.Checked = (this.chkKPL7.Checked = (this.chkKPL8.Checked = (this.chkKPL9.Checked = this.chkKPL_All.Checked))))))));
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x002313E4 File Offset: 0x0022F5E4
		private void txtPhanungSautiem__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtPhanungSautiem.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtPhanungSautiem.myCode;
				this.txtPhanungSautiem.Init();
				this.txtPhanungSautiem.SetCode(myCode);
				this.txtPhanungSautiem.Focus();
			}
		}

		// Token: 0x060011E9 RID: 4585 RVA: 0x00231448 File Offset: 0x0022F648
		private void txtChongchidinhkhac__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtChongchidinhkhac.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtChongchidinhkhac.myCode;
				this.txtChongchidinhkhac.Init();
				this.txtChongchidinhkhac.SetCode(myCode);
				this.txtChongchidinhkhac.Focus();
			}
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x002314AC File Offset: 0x0022F6AC
		private void cmdChuyenVien_Click(object sender, EventArgs e)
		{
			frm_chuyenvien frm_chuyenvien = new frm_chuyenvien();
			frm_chuyenvien.txtMaluotkham.Text = this.objLuotkham.MaLuotkham;
			frm_chuyenvien.txtChandoan1.Text = "KHÔNG";
			frm_chuyenvien.txtdauhieucls._Text = "KHÔNG";
			frm_chuyenvien.txtHuongdieutri._Text = "KHÔNG";
			frm_chuyenvien.txtketquaCls.Text = "KHÔNG";
			frm_chuyenvien.txtThuocsudung.Text = "KHÔNG";
			frm_chuyenvien.txtTrangthainguoibenh._Text = this.txtPhanungSautiem.Text;
			frm_chuyenvien.txtMaluotkham_KeyDown(frm_chuyenvien.txtMaluotkham, new KeyEventArgs(Keys.Return));
			frm_chuyenvien.ShowDialog();
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x00231560 File Offset: 0x0022F760
		private void cmdLuuChandoan_Click(object sender, EventArgs e)
		{
			if (this.chkPhanungVacxin.Checked)
			{
				this.Luurieng();
			}
			else
			{
				this._KCB_THAMKHAM.LuuHoibenhvaChandoan(this.TaoDulieuChandoanKetluan(), null, true);
			}
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x002315A0 File Offset: 0x0022F7A0
		private void grdPresDetail_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			if (Utility.isValidGrid(this.grdPresDetail))
			{
				if (e.Column.Key == "stt_in")
				{
					long num = Utility.Int64Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, 0);
					if (num > -1L)
					{
						new KCB_KEDONTHUOC().Capnhatchidanchitiet(num, KcbDonthuocChitiet.Columns.SttIn, e.Value.ToString());
					}
					this.grdPresDetail.UpdateData();
				}
				if (e.Column.Key == "mota_them_chitiet")
				{
					long num = Utility.Int64Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, 0);
					if (num > -1L)
					{
						new KCB_KEDONTHUOC().Capnhatchidanchitiet(num, KcbDonthuocChitiet.Columns.MotaThem, e.Value.ToString());
					}
					this.grdPresDetail.UpdateData();
				}
			}
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x002316BC File Offset: 0x0022F8BC
		private void mnuDelVTTH_Click(object sender, EventArgs e)
		{
			if (this.IsValidDeleteSelectedVTTH())
			{
				this.PerformActionDeleteSelectedVTTH();
				this.ModifyCommmands();
			}
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x002316E4 File Offset: 0x0022F8E4
		private void cmdXoaphieuVT_Click(object sender, EventArgs e)
		{
			if (this.CheckPatientSelected())
			{
				if (this.IsValidVTTH_delete())
				{
					this.PerformActionDeleteVTTH();
					this.ModifyCommmands();
				}
			}
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x00231718 File Offset: 0x0022F918
		private void cmdInphieuVT_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdVTTH))
			{
				int presId = Utility.Int32Dbnull(this.grdVTTH.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
				this.PrintPres(presId, "PHIẾU VẬT TƯ NGOÀI GÓI");
			}
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x0023175C File Offset: 0x0022F95C
		private void cmdSuaphieuVT_Click(object sender, EventArgs e)
		{
			if (this.CheckPatientSelected())
			{
				if (this.cmdSuaphieuVT.Enabled)
				{
					this.SuaphieuVattu();
				}
			}
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x00231790 File Offset: 0x0022F990
		private void cmdThemphieuVT_Click(object sender, EventArgs e)
		{
			if (this.CheckPatientSelected())
			{
				if (this.cmdThemphieuVT.Enabled)
				{
					this.ThemphieuVattu();
				}
			}
		}

		// Token: 0x060011F2 RID: 4594 RVA: 0x002317C4 File Offset: 0x0022F9C4
		private void ThemphieuVattu()
		{
			try
			{
				frm_KCB_KeVacxin_Tiemchung frm_KCB_KeVacxin_Tiemchung = new frm_KCB_KeVacxin_Tiemchung("VT");
				frm_KCB_KeVacxin_Tiemchung.em_Action = action.Insert;
				frm_KCB_KeVacxin_Tiemchung.objLuotkham = this.objLuotkham;
				frm_KCB_KeVacxin_Tiemchung.objBenhnhan = this.objBenhnhan;
				frm_KCB_KeVacxin_Tiemchung._KcbChandoanKetluan = this._kcbChandoanKetluan;
				frm_KCB_KeVacxin_Tiemchung.dt_ICD = this.dt_ICD;
				frm_KCB_KeVacxin_Tiemchung.id_kham = Utility.Int32Dbnull(this.txtExam_ID.Text);
				frm_KCB_KeVacxin_Tiemchung.objPhieudieutriNoitru = null;
				frm_KCB_KeVacxin_Tiemchung.txtPatientCode.Text = Utility.sDbnull(this.objLuotkham.MaLuotkham);
				frm_KCB_KeVacxin_Tiemchung.txtPatientID.Text = Utility.sDbnull(this.objLuotkham.IdBenhnhan);
				frm_KCB_KeVacxin_Tiemchung.txtPres_ID.Text = "-1";
				frm_KCB_KeVacxin_Tiemchung.noitru = 0;
				frm_KCB_KeVacxin_Tiemchung.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
				frm_KCB_KeVacxin_Tiemchung.ShowDialog();
				if (!frm_KCB_KeVacxin_Tiemchung.m_blnCancel)
				{
					if (frm_KCB_KeVacxin_Tiemchung._KcbChandoanKetluan != null)
					{
						this._kcbChandoanKetluan = frm_KCB_KeVacxin_Tiemchung._KcbChandoanKetluan;
					}
					this.Laythongtinchidinhngoaitru();
					Utility.GotoNewRowJanus(this.grdVTTH, KcbDonthuoc.Columns.IdDonthuoc, Utility.sDbnull(frm_KCB_KeVacxin_Tiemchung.txtPres_ID.Text));
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
			finally
			{
				this.ModifyCommmands();
				this.txtPatient_Code.Focus();
				this.txtPatient_Code.SelectAll();
			}
		}

		// Token: 0x060011F3 RID: 4595 RVA: 0x00231964 File Offset: 0x0022FB64
		private void SuaphieuVattu()
		{
			try
			{
				if (this.CheckPatientSelected())
				{
					if (Utility.isValidGrid(this.grdVTTH))
					{
						KcbLuotkham kcbLuotkham = this.objLuotkham;
						if (kcbLuotkham != null)
						{
							int num = Utility.Int32Dbnull(this.grdVTTH.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
							if (this.Donthuoc_DangXacnhan(num))
							{
								Utility.ShowMsg("Phiếu vật tư này đang ở trạng thái đã duyệt cho Bệnh nhân nên không thể chỉnh sửa. Đề nghị quay lại hỏi bộ phận cấp phát vật tư tại phòng vật tư");
							}
							else
							{
								KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema.TableName).Where(KcbDonthuocChitiet.TrangthaiThanhtoanColumn.ColumnName).IsEqualTo(1).And(KcbDonthuocChitiet.IdDonthuocColumn.ColumnName).IsEqualTo(num).ExecuteAsCollection<KcbDonthuocChitietCollection>();
								if (kcbDonthuocChitietCollection.Count > 0)
								{
									Utility.ShowMsg("Phiếu vật tư bạn đang chọn sửa đã được thanh toán. Muốn sửa lại Phiếu vật tư Bạn cần phải liên hệ với bộ phận Thanh toán để hủy thanh toán và Bộ phận cấp vật tư để hủy xác nhận Phiếu vật tư tại kho vật tư");
								}
								else
								{
									KcbDonthuoc kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(num);
									if (kcbDonthuoc != null)
									{
										frm_KCB_KeVacxin_Tiemchung frm_KCB_KeVacxin_Tiemchung = new frm_KCB_KeVacxin_Tiemchung("VT");
										frm_KCB_KeVacxin_Tiemchung.em_Action = action.Update;
										frm_KCB_KeVacxin_Tiemchung._KcbChandoanKetluan = this._kcbChandoanKetluan;
										frm_KCB_KeVacxin_Tiemchung.dt_ICD = this.dt_ICD;
										frm_KCB_KeVacxin_Tiemchung.noitru = 0;
										frm_KCB_KeVacxin_Tiemchung.objLuotkham = this.objLuotkham;
										frm_KCB_KeVacxin_Tiemchung.objBenhnhan = this.objBenhnhan;
										frm_KCB_KeVacxin_Tiemchung.id_kham = Utility.Int32Dbnull(this.txtExam_ID.Text);
										frm_KCB_KeVacxin_Tiemchung.objPhieudieutriNoitru = null;
										frm_KCB_KeVacxin_Tiemchung.txtPatientCode.Text = Utility.sDbnull(this.objLuotkham.MaLuotkham);
										frm_KCB_KeVacxin_Tiemchung.txtPatientID.Text = Utility.sDbnull(this.objLuotkham.IdBenhnhan);
										frm_KCB_KeVacxin_Tiemchung.txtPres_ID.Text = Utility.sDbnull(kcbDonthuoc.IdDonthuoc);
										frm_KCB_KeVacxin_Tiemchung.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
										frm_KCB_KeVacxin_Tiemchung.ShowDialog();
										if (!frm_KCB_KeVacxin_Tiemchung.m_blnCancel)
										{
											if (frm_KCB_KeVacxin_Tiemchung._KcbChandoanKetluan != null)
											{
												this._kcbChandoanKetluan = frm_KCB_KeVacxin_Tiemchung._KcbChandoanKetluan;
											}
											this.Laythongtinchidinhngoaitru();
											Utility.GotoNewRowJanus(this.grdVTTH, KcbDonthuocChitiet.Columns.IdDonthuoc, Utility.sDbnull(frm_KCB_KeVacxin_Tiemchung.txtPres_ID.Text));
										}
									}
								}
							}
						}
					}
				}
			}
			catch
			{
			}
			finally
			{
				this.ModifyCommmands();
			}
		}

		// Token: 0x060011F4 RID: 4596 RVA: 0x00231BEC File Offset: 0x0022FDEC
		private void PerformActionDeleteVTTH()
		{
			string text = "";
			int num = Utility.Int32Dbnull(this.grdVTTH.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
			if (this.Donthuoc_DangXacnhan(num))
			{
				Utility.ShowMsg("Phiếu vật tư này đang ở trạng thái đã duyệt cho Bệnh nhân nên không thể chỉnh sửa. Đề nghị quay lại hỏi bộ phận cấp phát vật tư tại phòng vật tư");
			}
			else
			{
				KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema.TableName).Where(KcbDonthuocChitiet.TrangthaiThanhtoanColumn.ColumnName).IsEqualTo(1).And(KcbDonthuocChitiet.IdDonthuocColumn.ColumnName).IsEqualTo(num).ExecuteAsCollection<KcbDonthuocChitietCollection>();
				if (kcbDonthuocChitietCollection.Count > 0)
				{
					Utility.ShowMsg("Phiếu vật tư bạn đang chọn sửa đã được thanh toán. Muốn sửa lại Phiếu vật tư Bạn cần phải liên hệ với bộ phận Thanh toán để hủy thanh toán và Bộ phận cấp vật tư để hủy xác nhận Phiếu vật tư tại kho vật tư");
				}
				else
				{
					List<int> list = new List<int>();
					foreach (GridEXRow gridEXRow in this.grdVTTH.GetCheckedRows())
					{
						string str = "";
						int id_thuoc = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, 0m);
						decimal don_gia = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, 0m);
						int idDonthuoc = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value, 0m);
						List<int> idChitietVTTH = this.GetIdChitietVTTH(idDonthuoc, id_thuoc, don_gia, ref str);
						text = text + "," + str;
						list.AddRange(idChitietVTTH);
						gridEXRow.Delete();
						this.grdVTTH.UpdateData();
					}
					this._KCB_KEDONTHUOC.XoaChitietDonthuoc(text);
					this.XoaVTTHKhoiBangDulieu(list);
					this.m_dtVTTH.AcceptChanges();
				}
			}
		}

		// Token: 0x060011F5 RID: 4597 RVA: 0x00231DF4 File Offset: 0x0022FFF4
		private void XoaVTTHKhoiBangDulieu(List<int> lstIdChitietDonthuoc)
		{
			try
			{
				DataRow[] array = (from q in this.m_dtVTTH.Select("1=1").AsEnumerable<DataRow>()
				where lstIdChitietDonthuoc.Contains(Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc]))
				select q).ToArray<DataRow>();
				for (int i = 0; i <= array.Length - 1; i++)
				{
					this.m_dtVTTH.Rows.Remove(array[i]);
				}
				this.m_dtVTTH.AcceptChanges();
			}
			catch
			{
			}
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x00231EE0 File Offset: 0x002300E0
		private List<int> GetIdChitietVTTH(int IdDonthuoc, int id_thuoc, decimal don_gia, ref string s)
		{
			DataRow[] array = this.m_dtVTTH.Select(string.Concat(new string[]
			{
				KcbDonthuocChitiet.Columns.IdDonthuoc,
				"=",
				IdDonthuoc.ToString(),
				" AND ",
				KcbDonthuocChitiet.Columns.IdThuoc,
				"=",
				id_thuoc.ToString(),
				"AND ",
				KcbDonthuocChitiet.Columns.DonGia,
				"=",
				don_gia.ToString()
			}));
			List<int> result;
			if (array.Length > 0)
			{
				IEnumerable<string> source = (from q in array.AsEnumerable<DataRow>()
				select Utility.sDbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<string>();
				s = string.Join(",", source.ToArray<string>());
				IEnumerable<int> source2 = (from q in array.AsEnumerable<DataRow>()
				select Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<int>();
				result = source2.ToList<int>();
			}
			else
			{
				result = new List<int>();
			}
			return result;
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x0023200C File Offset: 0x0023020C
		private bool IsValidVTTH_delete()
		{
			bool flag = false;
			bool result;
			if (this.grdVTTH.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn một bản ghi thực hiện việc xóa thông tin Vật tư tiêu hao ", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdVTTH.Focus();
				result = false;
			}
			else
			{
				foreach (GridEXRow gridEXRow in this.grdVTTH.GetCheckedRows())
				{
					if (!Utility.Coquyen("quyen_suadonthuoc") && !(Utility.sDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.NguoiTao].Value, "") == globalVariables.UserName))
					{
						Utility.ShowMsg("Trong các VTTH bạn chọn xóa, có một số VTTH được kê bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các VTTH do chính bạn kê để thực hiện xóa");
						return false;
					}
				}
				KcbLuotkham kcbLuotkham = Utility.getKcbLuotkham(Utility.Int64Dbnull(this.txtPatient_ID.Text, 0), this.m_strMaLuotkham);
				if (kcbLuotkham == null)
				{
					Utility.ShowMsg("Bạn phải chọn Bệnh nhân hoặc bệnh nhân không tồn tại!", "Thông báo", MessageBoxIcon.Exclamation);
					this.txtPatient_Code.Focus();
					result = false;
				}
				else if (kcbLuotkham != null && Utility.Int32Dbnull(kcbLuotkham.TrangthaiNoitru, -1) >= 1)
				{
					Utility.ShowMsg("Bệnh nhân đã được điều trị nội trú. Bạn chỉ có thể xem thông tin và không được phép làm các công việc liên quan đến ngoại trú", "Thông báo");
					this.cmdSave.Focus();
					result = false;
				}
				else
				{
					foreach (GridEXRow gridEXRow in this.grdVTTH.GetCheckedRows())
					{
						if (gridEXRow.RowType == RowType.Record)
						{
							int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
							int num2 = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1);
							KcbDonthuocChitiet kcbDonthuocChitiet = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).ExecuteSingle<KcbDonthuocChitiet>();
							if (kcbDonthuocChitiet != null)
							{
								if (Utility.Byte2Bool(kcbDonthuocChitiet.TrangthaiThanhtoan))
								{
									Utility.ShowMsg("Bản ghi đã thanh toán, Bạn không thể xóa thông tin được ", "Thông báo", MessageBoxIcon.Exclamation);
									flag = true;
									break;
								}
								if (Utility.Byte2Bool(kcbDonthuocChitiet.TrangThai))
								{
									Utility.ShowMsg("Bản ghi đã xác nhận, Bạn không thể xóa thông tin được ", "Thông báo", MessageBoxIcon.Exclamation);
									flag = true;
									break;
								}
							}
						}
					}
					if (flag)
					{
						this.grdVTTH.Focus();
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x002322C8 File Offset: 0x002304C8
		private bool IsValidDeleteSelectedVTTH()
		{
			bool flag = false;
			bool result;
			if (this.grdVTTH.RowCount <= 0 || this.grdVTTH.CurrentRow.RowType != RowType.Record)
			{
				Utility.ShowMsg("Bạn phải chọn một VTTH để xóa ", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdVTTH.Focus();
				result = false;
			}
			else if (Utility.Coquyen("quyen_suadonthuoc") || Utility.sDbnull(this.grdVTTH.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.NguoiTao].Value, "") == globalVariables.UserName)
			{
				KcbLuotkham kcbLuotkham = Utility.getKcbLuotkham(Utility.Int64Dbnull(this.txtPatient_ID.Text, 0), this.m_strMaLuotkham);
				if (kcbLuotkham == null)
				{
					Utility.ShowMsg("Bạn phải chọn Bệnh nhân hoặc bệnh nhân không tồn tại!", "Thông báo", MessageBoxIcon.Exclamation);
					this.txtPatient_Code.Focus();
					result = false;
				}
				else if (kcbLuotkham != null && Utility.Int32Dbnull(kcbLuotkham.TrangthaiNoitru, -1) >= 1)
				{
					Utility.ShowMsg("Bệnh nhân đã được điều trị nội trú. Bạn chỉ có thể xem thông tin và không được phép làm các công việc liên quan đến ngoại trú", "Thông báo");
					this.cmdSave.Focus();
					result = false;
				}
				else
				{
					if (this.grdVTTH.CurrentRow.RowType == RowType.Record)
					{
						int num = Utility.Int32Dbnull(this.grdVTTH.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
						int num2 = Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1);
						SqlQuery sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).And(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1);
						if (sqlQuery.GetRecordCount() > 0)
						{
							flag = true;
						}
					}
					if (flag)
					{
						Utility.ShowMsg("Vật tư tiêu hao đang chọn xóa đã được thanh toán, Bạn không thể xóa thông tin được ", "Thông báo", MessageBoxIcon.Exclamation);
						this.grdVTTH.Focus();
						result = false;
					}
					else
					{
						if (this.grdVTTH.CurrentRow.RowType == RowType.Record)
						{
							int num = Utility.Int32Dbnull(this.grdVTTH.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
							int num2 = Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1);
							SqlQuery sqlQuery = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).And(KcbDonthuocChitiet.Columns.TrangThai).IsEqualTo(1);
							if (sqlQuery.GetRecordCount() > 0)
							{
								flag = true;
							}
						}
						if (flag)
						{
							Utility.ShowMsg("Vật tư tiêu hao đang chọn xóa đã được được xác nhận nên bạn không thể xóa thông tin được ", "Thông báo", MessageBoxIcon.Exclamation);
							this.grdVTTH.Focus();
							result = false;
						}
						else
						{
							result = true;
						}
					}
				}
			}
			else
			{
				Utility.ShowMsg("VTTH đang chọn xóa được kê bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các VTTH do chính bạn kê để thực hiện xóa");
				result = false;
			}
			return result;
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x00232628 File Offset: 0x00230828
		private void PerformActionDeleteSelectedVTTH()
		{
			try
			{
				int num = Utility.Int32Dbnull(this.grdVTTH.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value, -1);
				int idChitietdonthuoc = Utility.Int32Dbnull(this.grdVTTH.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
				int num2 = Utility.Int32Dbnull(this.grdVTTH.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1);
				this._KCB_KEDONTHUOC.XoaChitietDonthuoc(idChitietdonthuoc);
				this.grdVTTH.CurrentRow.Delete();
				this.grdVTTH.UpdateData();
				this.m_dtVTTH.AcceptChanges();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message + "-->Bạn nên dùng chức năng xóa vắc xin bằng cách chọn vắc xin và sử dụng nút xóa vắc xin");
			}
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x00232720 File Offset: 0x00230920
		private void txtHuongdieutri__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtHuongdieutri.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtHuongdieutri.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtHuongdieutri.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtHuongdieutri.myCode;
					this.txtHuongdieutri.Init();
					this.txtHuongdieutri.SetCode(myCode);
					this.txtHuongdieutri.Focus();
				}
			}
		}

		// Token: 0x060011FB RID: 4603 RVA: 0x002327BC File Offset: 0x002309BC
		private void txtChongchidinhkhac__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtChongchidinhkhac.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtChongchidinhkhac.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtChongchidinhkhac.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtChongchidinhkhac.myCode;
					this.txtChongchidinhkhac.Init();
					this.txtChongchidinhkhac.SetCode(myCode);
					this.txtChongchidinhkhac.Focus();
				}
			}
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x00232858 File Offset: 0x00230A58
		private void txtKet_Luan__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtKet_Luan.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtKet_Luan.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtKet_Luan.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtKet_Luan.myCode;
					this.txtKet_Luan.Init();
					this.txtKet_Luan.SetCode(myCode);
					this.txtKet_Luan.Focus();
				}
			}
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x002328F4 File Offset: 0x00230AF4
		private void txtHuongdieutri__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtHuongdieutri.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtHuongdieutri.myCode;
				this.txtHuongdieutri.Init();
				this.txtHuongdieutri.SetCode(myCode);
				this.txtHuongdieutri.Focus();
			}
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x00232958 File Offset: 0x00230B58
		private void txtKet_Luan__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtKet_Luan.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtKet_Luan.myCode;
				this.txtKet_Luan.Init();
				this.txtKet_Luan.SetCode(myCode);
				this.txtKet_Luan.Focus();
			}
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x002329BC File Offset: 0x00230BBC
		private void cmdChuyenPhong_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				if (this.objkcbdangky == null)
				{
					Utility.ShowMsg("Bạn cần chọn bệnh nhân trước khi thực hiện chuyển phòng khám", "");
				}
				else
				{
					frm_ChuyenPhongkham frm_ChuyenPhongkham = new frm_ChuyenPhongkham(this.Args);
					frm_ChuyenPhongkham.objDangkyKcb_Cu = this.objkcbdangky;
					frm_ChuyenPhongkham.MA_DTUONG = this.objkcbdangky.MaDoituongkcb;
					frm_ChuyenPhongkham.dongia = this.objkcbdangky.DonGia;
					frm_ChuyenPhongkham.txtPhonghientai.Text = this.txtPhongkham.Text;
					frm_ChuyenPhongkham.ShowDialog();
					if (!frm_ChuyenPhongkham.m_blnCancel)
					{
						Utility.SetMsg(this.lblMsg, "Chuyển phòng khám thành công. Mời bạn chọn bệnh nhân khác để thăm khám", false);
						DataRow[] array = this.m_dtDanhsachbenhnhanthamkham.Select("id_kham=" + this.objkcbdangky.IdKham.ToString());
						if (array.Length > 0)
						{
							array[0]["ten_phongkham"] = frm_ChuyenPhongkham.cboKieuKham.Text;
							array[0]["id_phongkham"] = frm_ChuyenPhongkham.objDichvuKCB.IdPhongkham;
							this.m_dtDanhsachbenhnhanthamkham.AcceptChanges();
						}
						string rowFilter = "id_phongkham=" + Utility.Int32Dbnull(this.cboPhongKhamNgoaiTru.SelectedValue, -1).ToString();
						if (Utility.Int32Dbnull(this.cboPhongKhamNgoaiTru.SelectedValue, -1) > -1)
						{
							this.m_dtDanhsachbenhnhanthamkham.DefaultView.RowFilter = "1=1";
							this.m_dtDanhsachbenhnhanthamkham.DefaultView.RowFilter = rowFilter;
						}
						else
						{
							this.GetData();
						}
						this.txtPatient_Code.Focus();
						this.txtPatient_Code.SelectAll();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x00232BDC File Offset: 0x00230DDC
		private void UpdateDatatable()
		{
		}

		// Token: 0x06001201 RID: 4609 RVA: 0x00232BDF File Offset: 0x00230DDF
		private void cmdUnlock_Click(object sender, EventArgs e)
		{
			this.Unlock();
		}

		// Token: 0x06001202 RID: 4610 RVA: 0x00232BEC File Offset: 0x00230DEC
		private void cmdThamkhamConfig_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._ThamKhamProperties);
			frm_Properties.ShowDialog();
			this.CauHinhThamKham();
		}

		// Token: 0x06001203 RID: 4611 RVA: 0x00232C14 File Offset: 0x00230E14
		private void CauHinhThamKham()
		{
			if (PropertyLib._ThamKhamProperties != null)
			{
				this.cboA4Donthuoc.Text = ((PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4) ? "A4" : "A5");
				this.cboPrintPreviewDonthuoc.SelectedIndex = (PropertyLib._MayInProperties.PreviewInDonthuoc ? 0 : 1);
				this.cboLaserPrinters.Text = PropertyLib._MayInProperties.TenMayInBienlai;
				this.cmdPrintPres.Visible = PropertyLib._ThamKhamProperties.ChophepIndonthuoc;
				this.grdList.Height = ((PropertyLib._ThamKhamProperties.ChieucaoluoidanhsachBenhnhan <= 0) ? 0 : PropertyLib._ThamKhamProperties.ChieucaoluoidanhsachBenhnhan);
				this.grpSearch.Height = (PropertyLib._ThamKhamProperties.AntimkiemNangcao ? 0 : 145);
			}
		}

		// Token: 0x06001204 RID: 4612 RVA: 0x00232CEC File Offset: 0x00230EEC
		private void grdList_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.HienthithongtinBn();
			}
		}

		// Token: 0x06001205 RID: 4613 RVA: 0x00232D14 File Offset: 0x00230F14
		private void grdList_MouseClick(object sender, MouseEventArgs e)
		{
			if (PropertyLib._ThamKhamProperties.ViewAfterClick && !this._buttonClick)
			{
				this.HienthithongtinBn();
			}
			this._buttonClick = false;
		}

		// Token: 0x06001206 RID: 4614 RVA: 0x00232D4A File Offset: 0x00230F4A
		private void cboPrintPreview_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.PreviewInDonthuoc = (this.cboPrintPreviewDonthuoc.SelectedIndex == 0);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x06001207 RID: 4615 RVA: 0x00232D71 File Offset: 0x00230F71
		private void cboA4_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.CoGiayInDonthuoc = ((this.cboA4Donthuoc.SelectedIndex == 0) ? Papersize.A4 : Papersize.A5);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x00232D9C File Offset: 0x00230F9C
		private void grdList_DoubleClick(object sender, EventArgs e)
		{
			this.HienthithongtinBn();
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06001209 RID: 4617 RVA: 0x00232DA8 File Offset: 0x00230FA8
		// (set) Token: 0x0600120A RID: 4618 RVA: 0x00232DC0 File Offset: 0x00230FC0
		private int SplitterDistance
		{
			get
			{
				return this.Distance;
			}
			set
			{
				this.Distance = value;
			}
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x00232DE0 File Offset: 0x00230FE0
		private void showOnMonitor2()
		{
			try
			{
				Screen[] allScreens = Screen.AllScreens;
				IEnumerable<Screen> source = from mh in Screen.AllScreens
				select mh;
				if (source.Count<Screen>() >= 2)
				{
					this.objSoKham = new frm_DanhSachKham();
					if (!this.CheckOpened(this.objSoKham.Name))
					{
						this.objSoKham.FormBorderStyle = FormBorderStyle.None;
						this.objSoKham.Left = allScreens[1].Bounds.Width;
						this.objSoKham.Top = allScreens[1].Bounds.Height;
						this.objSoKham.StartPosition = FormStartPosition.CenterScreen;
						this.objSoKham.Location = allScreens[1].Bounds.Location;
						Point location = new Point(allScreens[1].Bounds.Location.X, allScreens[1].Bounds.Location.Y);
						this.objSoKham.Location = location;
						this.objSoKham.WindowState = FormWindowState.Maximized;
						this.objSoKham.Show();
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600120C RID: 4620 RVA: 0x00232F50 File Offset: 0x00231150
		private void ShowScreen()
		{
			try
			{
				if (PropertyLib._HISQMSProperties != null)
				{
					if (PropertyLib._HISQMSProperties.IsQMS)
					{
						this.showOnMonitor2();
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600120D RID: 4621 RVA: 0x00232FA0 File Offset: 0x002311A0
		private bool CheckOpened(string name)
		{
			FormCollection openForms = Application.OpenForms;
			foreach (object obj in openForms)
			{
				Form form = (Form)obj;
				if (form.Text == name)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600120E RID: 4622 RVA: 0x00233028 File Offset: 0x00231228
		private void frm_LAOKHOA_Add_TIEPDON_BN_FormClosing(object sender, FormClosingEventArgs e)
		{
			try
			{
				Utility.FreeLockObject(this.m_strMaLuotkham);
				if (this.objSoKham != null && !this.CheckOpened(this.objSoKham.Name))
				{
					this.objSoKham.Close();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600120F RID: 4623 RVA: 0x0023308C File Offset: 0x0023128C
		private void CauHinhQMS()
		{
			if (PropertyLib._HISQMSProperties.IsQMS)
			{
				this.ShowScreen();
			}
		}

		// Token: 0x06001210 RID: 4624 RVA: 0x002330B4 File Offset: 0x002312B4
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.SearchPatient();
		}

		// Token: 0x06001211 RID: 4625 RVA: 0x00233104 File Offset: 0x00231304
		private void InitData()
		{
			try
			{
				this.m_dtKhoaNoiTru = (from p in globalVariables.gv_dtKhoaPhong.AsEnumerable()
				where p[DmucKhoaphong.Columns.KieuKhoaphong].Equals("KHOA") && p[DmucKhoaphong.Columns.NoitruNgoaitru].Equals("NOI")
				select p).CopyToDataTable<DataRow>();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001212 RID: 4626 RVA: 0x00233168 File Offset: 0x00231368
		private void SearchPatient()
		{
			try
			{
				this.ClearControl();
				this.m_strMaLuotkham = "";
				this.objkcbdangky = null;
				this.objBenhnhan = null;
				this.objLuotkham = null;
				if (this.m_dtChitietDonthuoc != null)
				{
					this.m_dtChitietDonthuoc.Clear();
				}
				DateTime value = this.dtFromDate.Value;
				DateTime value2 = this.dtToDate.Value;
				int soPhieu = -1;
				int status;
				if (!string.IsNullOrEmpty(this.txtSoKham.Text))
				{
					soPhieu = Utility.Int32Dbnull(this.txtSoKham.Text, -1);
					status = -1;
				}
				else
				{
					status = (this.radChuaKham.Checked ? 0 : 1);
				}
				this.m_dtDanhsachbenhnhanthamkham = this._KCB_THAMKHAM.LayDSachBnhanThamkhamTiemchung((!this.chkByDate.Checked) ? globalVariables.SysDate.AddDays(-7.0) : value, (!this.chkByDate.Checked) ? globalVariables.SysDate : value2, this.txtTenBN.Text, status, soPhieu, Utility.Int32Dbnull(this.cboPhongKhamNgoaiTru.SelectedValue, -1), this.kieukham, globalVariables.MA_KHOA_THIEN);
				if (!this.m_dtDanhsachbenhnhanthamkham.Columns.Contains("MAUSAC"))
				{
					this.m_dtDanhsachbenhnhanthamkham.Columns.Add("MAUSAC", typeof(int));
				}
				Utility.SetDataSourceForDataGridEx_Basic(this.grdList, this.m_dtDanhsachbenhnhanthamkham, true, true, "", KcbDangkyKcb.Columns.SttKham);
				this.cmdUnlock.Visible = false;
				this.ModifyCommmands();
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001213 RID: 4627 RVA: 0x00233334 File Offset: 0x00231534
		private void AddAutoComplete_m_strMaLuotkham()
		{
			try
			{
				DataTable dataTable = new Select(new string[]
				{
					KcbDangkyKcb.MaLuotkhamColumn.ColumnName
				}).From(KcbDangkyKcb.Schema).Distinct().Where(KcbDangkyKcb.Columns.TrangthaiThanhtoan).IsEqualTo(1).ExecuteDataSet().Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.namesCollection_m_strMaLuotkham.Add(dataRow[KcbLuotkham.Columns.MaLuotkham].ToString());
				}
				this.txtPatient_Code.AutoCompleteMode = AutoCompleteMode.Suggest;
				this.txtPatient_Code.AutoCompleteSource = AutoCompleteSource.CustomSource;
				this.txtPatient_Code.AutoCompleteCustomSource = this.namesCollection_m_strMaLuotkham;
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy danh sách mã lần khám");
			}
		}

		// Token: 0x06001214 RID: 4628 RVA: 0x0023347C File Offset: 0x0023167C
		private void LaydanhsachbacsiChidinh()
		{
			try
			{
				this.txtBacsi.Init(globalVariables.gv_dtDmucNhanvien, new List<string>
				{
					DmucNhanvien.Columns.IdNhanvien,
					DmucNhanvien.Columns.MaNhanvien,
					DmucNhanvien.Columns.TenNhanvien
				});
				if (globalVariables.gv_intIDNhanvien <= 0)
				{
					this.txtBacsi.SetId(-1);
				}
				else
				{
					this.txtBacsi.SetId(globalVariables.gv_intIDNhanvien);
				}
				DataTable dataTable = (from p in globalVariables.gv_dtDmucNhanvien.AsEnumerable()
				where p[DmucNhanvien.Columns.MaLoainhanvien].Equals("NGUOITIEM")
				select p).CopyToDataTable<DataRow>();
				this.txtNguoitiem.Init(dataTable, new List<string>
				{
					DmucNhanvien.Columns.IdNhanvien,
					DmucNhanvien.Columns.MaNhanvien,
					DmucNhanvien.Columns.TenNhanvien
				});
				this.txtNguoitiem.SetCode(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEMCHUNG_MANHANVIEN_MACDINH", false));
				if (this.txtNguoitiem.MyCode == "-1" && globalVariables.gv_intIDNhanvien > 0)
				{
					this.txtNguoitiem.SetId(globalVariables.gv_intIDNhanvien);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001215 RID: 4629 RVA: 0x002335F0 File Offset: 0x002317F0
		private void ModifyCommmands()
		{
			try
			{
				this.cmdPrintPres.Enabled = !string.IsNullOrEmpty(this.m_strMaLuotkham);
				this.cmdSave.Enabled = !string.IsNullOrEmpty(this.m_strMaLuotkham);
				this.cmdPrintPres.Enabled = (Utility.isValidGrid(this.grdPresDetail) && !string.IsNullOrEmpty(this.m_strMaLuotkham));
				this.tabDiagInfo.Enabled = !string.IsNullOrEmpty(this.m_strMaLuotkham);
				this.cmdPrintPres.Enabled = (this.cmdDeletePres.Enabled = (this.cmdUpdatePres.Enabled = (Utility.isValidGrid(this.grdPresDetail) && !string.IsNullOrEmpty(this.m_strMaLuotkham))));
				this.cmdInphieuVT.Enabled = (this.cmdXoaphieuVT.Enabled = (this.cmdSuaphieuVT.Enabled = (Utility.isValidGrid(this.grdVTTH) && !string.IsNullOrEmpty(this.m_strMaLuotkham))));
				this.cmdInbangke.Enabled = (this._kcbChandoanKetluan != null && this.grdPresDetail.GetDataRows().Length > 0);
				this.chkDaThucHien.Visible = this.chkDaThucHien.Checked;
				if (this.objLuotkham.Locked == 1 || this.objLuotkham.TrangthaiNoitru >= 1)
				{
					this.cmdCreateNewPres.Enabled = (this.cmdUpdatePres.Enabled = (this.cmdDeletePres.Enabled = (this.cmdThemphieuVT.Enabled = (this.cmdSuaphieuVT.Enabled = (this.cmdXoaphieuVT.Enabled = false)))));
				}
				else
				{
					this.cmdCreateNewPres.Enabled = !string.IsNullOrEmpty(this.m_strMaLuotkham);
					this.cmdThemphieuVT.Enabled = !string.IsNullOrEmpty(this.m_strMaLuotkham);
				}
				this.ctxDelDrug.Enabled = this.cmdUpdatePres.Enabled;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001216 RID: 4630 RVA: 0x0023383C File Offset: 0x00231A3C
		private void ModifyButtonTiemChung()
		{
			this.chkPhanungVacxin.Enabled = (this.m_dtChitietDonthuoc != null && this.m_dtChitietDonthuoc.Rows.Count > 0);
			if (this.chkPhanungVacxin.Checked)
			{
				this.cmdDatiem.Enabled = (this.objChitiet != null && Utility.Byte2Bool(this.objChitiet.TrangThai));
				this.cmdChuatiem.Enabled = (this.objChitiet != null && Utility.Byte2Bool(this.objChitiet.DaDung));
				this.pnlPhanungsautiem.Enabled = (this.objChitiet != null && Utility.Byte2Bool(this.objChitiet.DaDung));
			}
			else
			{
				this.cmdDatiem.Enabled = (this.m_dtChitietDonthuoc != null && this.m_dtChitietDonthuoc.Select("trangthai_chitiet=1").Length > 0);
				this.cmdChuatiem.Enabled = (this.m_dtChitietDonthuoc != null && this.m_dtChitietDonthuoc.Select("da_dung=1").Length > 0);
				this.pnlPhanungsautiem.Enabled = (this.m_dtChitietDonthuoc != null && this.m_dtChitietDonthuoc.Select("da_dung=1").Length > 0);
			}
			if (!this.pnlPhanungsautiem.Enabled)
			{
				this.errorProvider1.SetError(this.chkPhanungVacxin, "Cần phát vắc xin cho Bệnh nhân và đánh dấu trạng thái Đã tiêm trước khi thực hiện nhập liệu thông tin phản ứng sau tiêm chủng");
			}
		}

		// Token: 0x06001217 RID: 4631 RVA: 0x002339B8 File Offset: 0x00231BB8
		private void Laythongtinchidinhngoaitru()
		{
			this.errorProvider1.Clear();
			this.LayCongtiem();
			this.ds = this._KCB_THAMKHAM.LaythongtinCLSVaThuoc(Utility.Int32Dbnull(this.txtPatient_ID.Text, -1), Utility.sDbnull(this.m_strMaLuotkham, ""), Utility.Int32Dbnull(this.txtExam_ID.Text));
			this.m_dtChitietDonthuoc = this.ds.Tables[1];
			this.m_dtVTTH = this.ds.Tables[2];
			this.ModifyButtonTiemChung();
			this.txtVacxin.Init(this.m_dtChitietDonthuoc, new List<string>
			{
				KcbDonthuocChitiet.Columns.IdChitietdonthuoc,
				KcbDonthuocChitiet.Columns.IdThuoc,
				DmucThuoc.Columns.TenThuoc
			});
			this.m_dtDonthuocChitiet_View = this.m_dtChitietDonthuoc.Clone();
			foreach (object obj in this.m_dtChitietDonthuoc.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["CHON"] = 0;
				DataRow[] array = this.m_dtDonthuocChitiet_View.Select(string.Concat(new string[]
				{
					KcbDonthuocChitiet.Columns.IdThuoc,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.IdThuoc], "-1"),
					"AND ",
					KcbDonthuocChitiet.Columns.DonGia,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia], "-1")
				}));
				if (array.Length <= 0)
				{
					this.m_dtDonthuocChitiet_View.ImportRow(dataRow);
				}
				else
				{
					array[0][KcbDonthuocChitiet.Columns.SoLuong] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong], 0) + Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong], 0);
					array[0]["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]);
					array[0]["TT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu]));
					array[0]["TT_BHYT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BhytChitra]);
					array[0]["TT_BN"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
					array[0]["TT_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
					array[0]["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
					array[0][KcbDonthuocChitiet.Columns.SttIn] = Math.Min(Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SttIn], 0), Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SttIn], 0));
					this.m_dtDonthuocChitiet_View.AcceptChanges();
				}
			}
			Utility.SetDataSourceForDataGridEx(this.grdPresDetail, this.m_dtDonthuocChitiet_View, false, true, "", KcbDonthuocChitiet.Columns.SttIn);
			this.m_dtVTTHChitiet_View = this.m_dtVTTH.Clone();
			foreach (object obj2 in this.m_dtVTTH.Rows)
			{
				DataRow dataRow = (DataRow)obj2;
				dataRow["CHON"] = 0;
				DataRow[] array = this.m_dtVTTHChitiet_View.Select(string.Concat(new string[]
				{
					KcbDonthuocChitiet.Columns.IdThuoc,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.IdThuoc], "-1"),
					"AND ",
					KcbDonthuocChitiet.Columns.DonGia,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia], "-1")
				}));
				if (array.Length <= 0)
				{
					this.m_dtVTTHChitiet_View.ImportRow(dataRow);
				}
				else
				{
					array[0][KcbDonthuocChitiet.Columns.SoLuong] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong], 0) + Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong], 0);
					array[0]["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]);
					array[0]["TT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu]));
					array[0]["TT_BHYT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BhytChitra]);
					array[0]["TT_BN"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
					array[0]["TT_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
					array[0]["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
					array[0][KcbDonthuocChitiet.Columns.SttIn] = Math.Min(Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SttIn], 0), Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SttIn], 0));
					this.m_dtVTTHChitiet_View.AcceptChanges();
				}
			}
			Utility.SetDataSourceForDataGridEx(this.grdVTTH, this.m_dtVTTHChitiet_View, false, true, "", KcbDonthuocChitiet.Columns.SttIn);
		}

		// Token: 0x06001218 RID: 4632 RVA: 0x002341E8 File Offset: 0x002323E8
		private void Get_DanhmucChung()
		{
			this.txtPhanungSautiem.Init();
			this.txtHuongdieutri.Init();
			this.txtKet_Luan.Init();
			this.txtKQ.Init();
			this.txtLydotiem.Init();
			this.txtChongchidinhkhac.Init();
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x00234240 File Offset: 0x00232440
		private void frm_KCB_Thamkham_Tiemchung_Load(object sender, EventArgs e)
		{
			try
			{
				this.AllowTextChanged = false;
				this.Get_DanhmucChung();
				bool flag = THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEMCHUNG_TUDONGDANHDAU_TRANGTHAISUDUNG", "0", false) == "1";
				this.cmdDatiem.Visible = (this.cmdChuatiem.Visible = !flag);
				DataTable gv_dtNhomInCLS = globalVariables.gv_dtNhomInCLS;
				this.Load_DSach_ICD();
				this.LoadPhongkhamngoaitru();
				this.LaydanhsachbacsiChidinh();
				this.SearchPatient();
				this.AllowTextChanged = true;
				this.hasLoaded = true;
				this.InitData();
				this.ClearControl();
			}
			catch
			{
			}
			finally
			{
				this.ModifyCommmands();
				this.txtPatient_Code.Focus();
				this.txtPatient_Code.Select();
			}
		}

		// Token: 0x0600121A RID: 4634 RVA: 0x00234320 File Offset: 0x00232520
		private void LoadTrangTraiIn()
		{
			try
			{
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy trạng thái in");
			}
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x00234354 File Offset: 0x00232554
		private void Load_DSach_ICD()
		{
			try
			{
				this.dt_ICD = globalVariables.gv_dtDmucBenh;
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy danh sách ICD");
			}
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x00234394 File Offset: 0x00232594
		private void LoadPhongkhamngoaitru()
		{
			DataBinding.BindDataCombobox(this.cboPhongKhamNgoaiTru, THU_VIEN_CHUNG.DmucLaydanhsachCacphongkhamTheoBacsi(globalVariables.UserName, new short?(globalVariables.idKhoatheoMay), new byte?(Utility.Bool2byte(globalVariables.IsAdmin)), new byte?(0), this.Args.Split(new char[]
			{
				'-'
			})[1]), DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Chọn phòng khám---", false);
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x00234401 File Offset: 0x00232601
		private void cboDoctorAssign_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x00234404 File Offset: 0x00232604
		private void ClearControl()
		{
			try
			{
				this.grdPresDetail.DataSource = null;
				this.txtReg_ID.Text = "";
				this.txtPatientDept_ID.Clear();
				this.txtIdKhoaNoiTru.Clear();
				this.txtKhoaNoiTru.Clear();
				foreach (object obj in this.pnlPatientInfor.Controls)
				{
					Control control = (Control)obj;
					if (control is EditBox)
					{
						((EditBox)control).Clear();
					}
					else if (control is MaskedEditBox)
					{
						control.Text = "";
					}
					else if (control is AutoCompleteTextbox)
					{
						((AutoCompleteTextbox)control)._Text = "";
					}
					else if (control is TextBox)
					{
						((TextBox)control).Clear();
					}
				}
				foreach (object obj2 in this.pnlThongtinBNKCB.Controls)
				{
					Control control = (Control)obj2;
					if (control is EditBox)
					{
						((EditBox)control).Clear();
					}
					else if (control is MaskedEditBox)
					{
						control.Text = "";
					}
					else if (control is AutoCompleteTextbox)
					{
						((AutoCompleteTextbox)control)._Text = "";
					}
					else if (control is TextBox)
					{
						((TextBox)control).Clear();
					}
				}
				foreach (object obj3 in this.pnlKetluan.Controls)
				{
					Control control = (Control)obj3;
					if (control is EditBox)
					{
						((EditBox)control).Clear();
					}
					else if (control is MaskedEditBox)
					{
						control.Text = "";
					}
					else if (control is AutoCompleteTextbox)
					{
						((AutoCompleteTextbox)control)._Text = "";
					}
					else if (control is TextBox)
					{
						((TextBox)control).Clear();
					}
				}
				foreach (object obj4 in this.pnlother.Controls)
				{
					Control control = (Control)obj4;
					if (control is EditBox)
					{
						((EditBox)control).Clear();
					}
					else if (control is MaskedEditBox)
					{
						control.Text = "";
					}
					else if (control is AutoCompleteTextbox)
					{
						((AutoCompleteTextbox)control)._Text = "";
					}
					else if (control is TextBox)
					{
						((TextBox)control).Clear();
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x00234878 File Offset: 0x00232A78
		private void GetData()
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				if (Utility.isValidGrid(this.grdList))
				{
					bool flag = THU_VIEN_CHUNG.Laygiatrithamsohethong("KHAMCHEO_CACKHOA", "0", true) == "1";
					this.chkPhanungVacxin.Checked = false;
					this.txtVacxin.SetId("-1");
					string text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham), "");
					this.m_strMaLuotkham = text;
					if (Utility.CheckLockObject(this.m_strMaLuotkham, "Thăm khám", "TK"))
					{
						int num = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
						this.objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(text).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(num).ExecuteSingle<KcbLuotkham>();
						this.objBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(this.objLuotkham.IdBenhnhan);
						this.isRoom = false;
						if (this.objLuotkham != null)
						{
							string text2 = Utility.sDbnull(this.grdList.GetValue("ten_khoaphong"), "");
							this.cmdChuyenPhong.Visible = (this.objLuotkham.TrangthaiNoitru == 0);
							int num2 = Utility.Int32Dbnull(this.grdList.GetValue("hien_thi"), 0);
							if (num2 == 0)
							{
								Utility.ShowMsg("Bệnh nhân " + this.objBenhnhan.TenBenhnhan + " CHƯA NỘP TIỀN KHÁM trong khi thuộc đối tượng khám chữa bệnh CẦN THANH TOÁN TRƯỚC KHI VÀO PHÒNG KHÁM.\nYêu cầu Bệnh nhân đi NỘP TIỀN KHÁM TRƯỚC");
								this.objLuotkham = null;
								this.objBenhnhan = null;
								this.m_strMaLuotkham = "";
							}
							else if (!flag && globalVariables.MA_KHOA_THIEN != this.objLuotkham.MaKhoaThuchien)
							{
								Utility.ShowMsg(string.Concat(new string[]
								{
									"Bệnh nhân này được tiếp đón và chỉ định khám cho khoa ",
									text2,
									". Trong khi máy bạn đang cấu hình khám chữa bệnh cho khoa ",
									globalVariablesPrivate.objKhoaphong.TenKhoaphong,
									"\nHệ thống không cho phép khám chéo giữa các khoa. Đề nghị liên hệ Bộ phận IT trong đơn vị để được trợ giúp"
								}));
								this.objLuotkham = null;
								this.objBenhnhan = null;
								this.m_strMaLuotkham = "";
							}
							else
							{
								this.ClearControl();
								this.txt_idchidinhphongkham.Text = Utility.sDbnull(this.grdList.GetValue(KcbDangkyKcb.Columns.IdKham));
								this.objkcbdangky = ReadOnlyRecord<KcbDangkyKcb>.FetchByID(Utility.Int32Dbnull(this.txt_idchidinhphongkham.Text));
								DataRow dataRow = (from p in globalVariables.gv_dtDmucNhanvien.AsEnumerable()
								where p[DmucNhanvien.Columns.UserName].Equals(this.objLuotkham.NguoiKetthuc)
								select p).FirstOrDefault<DataRow>();
								string text3 = this.objLuotkham.NguoiKetthuc;
								if (dataRow != null)
								{
									text3 = Utility.sDbnull(dataRow["ten_nhanvien"], "");
								}
								this.pnlDonthuoc.Enabled = true;
								if (this.objkcbdangky != null)
								{
									this.cmdUnlock.Visible = (this.objLuotkham.TrangthaiNoitru == 0 && this.objLuotkham.Locked.ToString() == "1");
									this.cmdUnlock.Enabled = (this.cmdUnlock.Visible && (Utility.Coquyen("quyen_mokhoa_tatca") || this.objLuotkham.NguoiKetthuc == globalVariables.UserName));
									if (!this.cmdUnlock.Enabled)
									{
										this.toolTip1.SetToolTip(this.cmdUnlock, string.Concat(new string[]
										{
											"Bạn không có quyền mở khóa Bệnh nhân này. Đề nghị liên hệ ",
											text3,
											"(",
											this.objLuotkham.NguoiKetthuc,
											" - Là người khóa BN này) để được họ mở khóa. Hoặc liên hệ Quản trị hệ thống"
										}));
									}
									else
									{
										this.toolTip1.SetToolTip(this.cmdUnlock, "Nhấn vào đây để mở khóa cho bệnh nhân đang chọn(Phím tắt Ctrl+U). Điều kiện là chỉ mở khóa đối với đối tượng Dịch vụ. Muốn mở khóa đối tượng BHYT thì cần liên lạc với bộ phận thanh toán hủy in phôi BHYT");
									}
									this.cmdChuyenVien.Enabled = (this.objkcbdangky.TrangThai == 1);
									DataTable dataTable = this._KCB_THAMKHAM.LayThongtinBenhnhanKCB(this.objLuotkham.MaLuotkham, Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan, -1), Utility.Int32Dbnull(this.txt_idchidinhphongkham.Text));
									if (dataTable.Rows.Count > 0)
									{
										DataRow dataRow2 = dataTable.Rows[0];
										if (dataRow2 != null)
										{
											this.dtInput_Date.Value = Convert.ToDateTime(dataRow2[KcbLuotkham.Columns.NgayTiepdon]);
											this.txtExam_ID.Text = Utility.sDbnull(this.grdList.GetValue(KcbDangkyKcb.Columns.IdKham));
											this.Exam_ID = Utility.Int32Dbnull(this.txtExam_ID.Text, -1);
											this.txtGioitinh.Text = Utility.sDbnull(this.grdList.GetValue(KcbDanhsachBenhnhan.Columns.GioiTinh), "");
											this.txt_idchidinhphongkham.Text = Utility.sDbnull(this.grdList.GetValue(KcbDangkyKcb.Columns.IdKham));
											this.lblSOkham.Text = Utility.sDbnull(this.grdList.GetValue(KcbDangkyKcb.Columns.SttKham));
											this.txtPatient_Name.Text = Utility.sDbnull(dataRow2[KcbDanhsachBenhnhan.Columns.TenBenhnhan], "");
											this.txtPatient_ID.Text = Utility.sDbnull(dataRow2[KcbDanhsachBenhnhan.Columns.IdBenhnhan], "");
											this.txtPatient_Code.Text = Utility.sDbnull(dataRow2[KcbLuotkham.Columns.MaLuotkham], "");
											this.txtDiaChi.Text = Utility.sDbnull(dataRow2[KcbDanhsachBenhnhan.Columns.DiaChi], "");
											this.txtDiachiBHYT.Text = Utility.sDbnull(dataRow2[KcbDanhsachBenhnhan.Columns.DiachiBhyt], "");
											this.txtObjectType_Name.Text = Utility.sDbnull(dataRow2[DmucDoituongkcb.Columns.TenDoituongKcb], "");
											this.txtSoBHYT.Text = Utility.sDbnull(dataRow2[KcbLuotkham.Columns.MatheBhyt], "");
											this.txtBHTT.Text = Utility.sDbnull(dataRow2[KcbLuotkham.Columns.PtramBhyt], "0");
											this.txtHanTheBHYT.Text = Utility.sDbnull(dataRow2[KcbLuotkham.Columns.NgayketthucBhyt], "");
											this.dtpNgayhethanBHYT.Text = Utility.sDbnull(dataRow2[KcbLuotkham.Columns.NgayketthucBhyt], globalVariables.SysDate.ToString("dd/MM/yyyy"));
											this.txtTuoi.Text = Utility.sDbnull(Utility.Int32Dbnull(globalVariables.SysDate.Year) - this.objBenhnhan.NgaySinh.Value.Year);
											this.SetLableChecked();
											if (this.objkcbdangky != null)
											{
												this.txtReg_ID.Text = Utility.sDbnull(this.objkcbdangky.IdKham);
												this.dtpCreatedDate.Value = Convert.ToDateTime(this.objkcbdangky.NgayDangky);
												this.txtDepartment_ID.Text = Utility.sDbnull(this.objkcbdangky.IdPhongkham);
												DataRow dataRow3 = (from p in globalVariables.gv_dtDmucPhongban.AsEnumerable()
												where p[DmucKhoaphong.Columns.IdKhoaphong].Equals(this.objkcbdangky.IdPhongkham)
												select p).FirstOrDefault<DataRow>();
												if (dataRow3 != null)
												{
													this.txtPhongkham.Text = Utility.sDbnull(dataRow3["ten_khoaphong"], "");
												}
												this.txtTenDvuKham.Text = Utility.sDbnull(this.objkcbdangky.TenDichvuKcb);
												this.txtNguoiTiepNhan.Text = Utility.sDbnull(this.objkcbdangky.NguoiTao);
												if (Utility.Int16Dbnull(this.objkcbdangky.IdBacsikham, -1) != -1)
												{
													this.txtBacsi.SetId(Utility.sDbnull(this.objkcbdangky.IdBacsikham, -1));
												}
												else
												{
													this.txtBacsi.SetId(globalVariables.gv_intIDNhanvien);
												}
												this.chkDaThucHien.Checked = (Utility.Int32Dbnull(this.objkcbdangky.TrangThai) == 1);
											}
											this._kcbChandoanKetluan = new Select().From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.Columns.IdKham).IsEqualTo(this.objkcbdangky.IdKham).ExecuteSingle<KcbChandoanKetluan>();
											if (this._kcbChandoanKetluan != null)
											{
												this.txtKQ.SetCode(this._kcbChandoanKetluan.Ketluan);
												this.txtKet_Luan.SetCode(this._kcbChandoanKetluan.KetluanNguyennhan);
												this.txtHuongdieutri.SetCode(this._kcbChandoanKetluan.HuongDieutri);
												this.txtPhanungSautiem.SetCode(this._kcbChandoanKetluan.PhanungSautiemchung);
												this.txtChongchidinhkhac.SetCode(this._kcbChandoanKetluan.ChongchidinhKhac);
												this.chkKPL1.Checked = Utility.Byte2Bool(this._kcbChandoanKetluan.KPL1);
												this.chkKPL2.Checked = Utility.Byte2Bool(this._kcbChandoanKetluan.KPL2);
												this.chkKPL3.Checked = Utility.Byte2Bool(this._kcbChandoanKetluan.KPL3);
												this.chkKPL4.Checked = Utility.Byte2Bool(this._kcbChandoanKetluan.KPL4);
												this.chkKPL5.Checked = Utility.Byte2Bool(this._kcbChandoanKetluan.KPL5);
												this.chkKPL6.Checked = Utility.Byte2Bool(this._kcbChandoanKetluan.KPL6);
												this.chkKPL7.Checked = Utility.Byte2Bool(this._kcbChandoanKetluan.KPL7);
												this.chkKPL8.Checked = Utility.Byte2Bool(this._kcbChandoanKetluan.KPL8);
												this.chkKPL9.Checked = Utility.Byte2Bool(this._kcbChandoanKetluan.KPL9);
												this.chkKPL10.Checked = Utility.Byte2Bool(this._kcbChandoanKetluan.KPL10);
												this.chkKPL11.Checked = Utility.Byte2Bool(this._kcbChandoanKetluan.KPL11);
												this.chkKL1.Checked = Utility.Byte2Bool(this._kcbChandoanKetluan.KL1);
												this.chkKL2.Checked = Utility.Byte2Bool(this._kcbChandoanKetluan.KL2);
												this.chkKL3.Checked = Utility.Byte2Bool(this._kcbChandoanKetluan.KL3);
												this.txtCannang.Text = Utility.sDbnull(this._kcbChandoanKetluan.Cannang);
												this.txtChieucao.Text = Utility.sDbnull(this._kcbChandoanKetluan.Chieucao);
												this.txtNhietDo.Text = Utility.sDbnull(this._kcbChandoanKetluan.Nhietdo);
												this.txtibm.Text = Utility.sDbnull(this._kcbChandoanKetluan.ChisoIbm);
												this.txtlydosangloc._Text = Utility.sDbnull(this._kcbChandoanKetluan.LydoSangloc);
												this.txtketquahbsag._Text = Utility.sDbnull(this._kcbChandoanKetluan.KetquaHbsag);
											}
											else
											{
												this.txtKQ.SetCode("-1");
												this.txtKet_Luan.SetCode("-1");
												this.txtHuongdieutri.SetCode("-1");
												this.txtPhanungSautiem.SetCode("-1");
												this.chkKPL1.Checked = false;
												this.chkKPL2.Checked = false;
												this.chkKPL3.Checked = false;
												this.chkKPL4.Checked = false;
												this.chkKPL5.Checked = false;
												this.chkKPL6.Checked = false;
												this.chkKPL7.Checked = false;
												this.chkKPL8.Checked = false;
												this.chkKPL9.Checked = false;
												this.chkKPL10.Checked = false;
												this.chkKPL11.Checked = false;
												this.chkKL1.Checked = false;
												this.chkKL2.Checked = false;
												this.chkKL3.Checked = false;
												this.txtChanDoanKemTheo.Text = "";
												this.txtChongchidinhkhac.SetCode("-1");
												this.txtCannang.Text = "";
												this.txtChieucao.Text = "";
												this.txtNhietDo.Text = "";
												this.txtibm.Text = "";
												this.txtlydosangloc.Text = "";
												this.txtketquahbsag.Text = "";
											}
											this.Laythongtinchidinhngoaitru();
										}
									}
									this.cmdKETTHUC.Enabled = true;
								}
								else
								{
									this.ClearControl();
									this.cmdKETTHUC.Enabled = false;
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
			finally
			{
				this.ModifyCommmands();
			}
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x00235650 File Offset: 0x00233850
		private void SetLableChecked()
		{
			int num = Utility.Int32Dbnull((this.objLuotkham.NgayTiepdon - Convert.ToDateTime(this.objBenhnhan.NgaySinh)).TotalDays);
			Dotuoi dotuoi = 0;
			if (num > 30)
			{
				dotuoi = 2;
			}
			if (dotuoi == 0)
			{
				this.chkKPL1.Text = "1. Tình trạng sức khỏe chưa ổn định";
				this.chkKPL2.Text = "2. Sốt/Hạ thân nhiệt (Sốt: nhiệt độ ≥ 37,5°C; Hạ thân nhiệt: nhiệt độ ≤ 35,5°C)";
				this.chkKPL3.Text = "3. Khóc bé hoặc không khóc được";
				this.chkKPL4.Text = "4. Da, môi không hồng";
				this.chkKPL5.Text = "5. Bú kém hoặc bỏ bú";
				this.chkKPL6.Text = "6. Tuổi thai < 34 tuần";
				this.chkKPL7.Text = "7. Trẻ < 2000 g";
				this.chkKPL8.Text = "8. Các chống chỉ định khác, nếu có ghi rõ:";
				this.chkKPL9.Visible = false;
				this.lblketqua.Visible = (this.txtketquahbsag.Visible = (this.chkKPL10.Visible = true));
			}
			else
			{
				this.chkKPL1.Text = "1. Sốc, phản ứng nặng sau lần tiêm chủng trước";
				this.chkKPL2.Text = "2. Đang mắc bệnh cấp tính hoặc bệnh mạn tính tiến triển*";
				this.chkKPL3.Text = "3. Đang hoặc mới kết thúc đợt điều trị corticoid liều cao (tương đương prednison >2mg/kg/ngày), hóa trị, xạ trị, gammaglobulin**";
				this.chkKPL4.Text = "4. Sốt/Hạ thân nhiệt (sốt: nhiệt độ ≥ 37,5°C; Hạ thân nhiệt: nhiệt độ ≤ 35,5°C)";
				this.chkKPL5.Text = "5. Nghe tim bất thường* * *";
				this.chkKPL6.Text = "6. Nhịp thở, nghe phổi bất thường";
				this.chkKPL7.Text = "7. Tri giác bất thường (li bì hoặc kích thích)";
				this.chkKPL8.Text = "8. Cân nặng < 2000g";
				this.chkKPL9.Visible = true;
				this.lblketqua.Visible = (this.txtketquahbsag.Visible = (this.chkKPL10.Visible = false));
				this.chkKPL9.Text = "9. Các chống chỉ định/tạm hoãn khác, nếu có ghi rõ:";
			}
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x00235858 File Offset: 0x00233A58
		private void ModifyByLockStatus(byte lockstatus)
		{
			this.cmdCreateNewPres.Enabled = !Utility.isTrue(lockstatus);
			this.cmdUpdatePres.Enabled = (this.grdPresDetail.RowCount > 0 && !Utility.isTrue(lockstatus));
			this.cmdDeletePres.Enabled = (this.grdPresDetail.RowCount > 0 && !Utility.isTrue(lockstatus));
			this.cmdPrintPres.Enabled = (this.grdPresDetail.RowCount > 0 && !string.IsNullOrEmpty(this.m_strMaLuotkham));
			this.ctxDelDrug.Enabled = this.cmdUpdatePres.Enabled;
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x0023590C File Offset: 0x00233B0C
		private string GetTenBenh(string MaBenh)
		{
			string result = "";
			DataRow[] array = globalVariables.gv_dtDmucBenh.Select(string.Format(DmucBenh.Columns.MaBenh + "='{0}'", MaBenh));
			if (array.GetLength(0) > 0)
			{
				result = Utility.sDbnull(array[0][DmucBenh.Columns.TenBenh], "");
			}
			return result;
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x00235970 File Offset: 0x00233B70
		private void HienthithongtinBn()
		{
			try
			{
				Utility.FreeLockObject(this.m_strMaLuotkham);
				if (Utility.isValidGrid(this.grdList))
				{
					this.AllowTextChanged = false;
					this.GetData();
					this.chkKPL1.Focus();
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
			finally
			{
				this.setChanDoan();
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x00235A0C File Offset: 0x00233C0C
		private void grdList_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			try
			{
				if (e.Column.Key == "cmdCHONBN")
				{
					Utility.FreeLockObject(this.m_strMaLuotkham);
					this._buttonClick = true;
					GridEXColumn gridEXColumn = this.grdList.RootTable.Columns[KcbDangkyKcb.Columns.SttKham];
					this.grdList.Col = gridEXColumn.Position;
					this.HienthithongtinBn();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x00235A9C File Offset: 0x00233C9C
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x00235AA8 File Offset: 0x00233CA8
		private void Unlock()
		{
			try
			{
				if (this.objLuotkham != null)
				{
					KcbPhieuDct kcbPhieuDct = new Select().From(KcbPhieuDct.Schema).Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(KcbPhieuDct.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).ExecuteSingle<KcbPhieuDct>();
					if (kcbPhieuDct != null)
					{
						Utility.ShowMsg("Bệnh nhân này thuộc đối tượng BHYT đã được in phôi. Bạn cần liên hệ bộ phận thanh toán hủy in phôi để mở khóa bệnh nhân");
					}
					else
					{
						new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.Locked).EqualTo(0).Set(KcbLuotkham.Columns.TrangthaiNgoaitru).EqualTo(0).Set(KcbLuotkham.Columns.NguoiKetthuc).EqualTo(string.Empty).Set(KcbLuotkham.Columns.NgayKetthuc).EqualTo(null).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).Execute();
						this.objLuotkham.Locked = 0;
						this.objLuotkham.TrangthaiNgoaitru = new byte?(0);
						this.cmdUnlock.Visible = (this.objLuotkham.Locked.ToString() == "1");
						this.GetData();
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x00235C40 File Offset: 0x00233E40
		private void frm_KCB_Thamkham_Tiemchung_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.Control && e.KeyCode == Keys.P)
			{
				this.cmdPrintPres_Click(this.cmdPrintPres, new EventArgs());
			}
			if (e.Control & e.KeyCode == Keys.F)
			{
				this.cmdSearch.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (e.Control && e.KeyCode == Keys.U)
			{
				this.Unlock();
			}
			if (e.Control && e.KeyCode == Keys.F5)
			{
			}
			if (e.KeyCode == Keys.F11 && PropertyLib._AppProperties.ShowActiveControl)
			{
				Utility.ShowMsg(base.ActiveControl.Name);
			}
			if (e.KeyCode == Keys.F6)
			{
				this.txtPatient_Code.SelectAll();
				this.txtPatient_Code.Focus();
			}
			else
			{
				if (e.KeyCode == Keys.F1)
				{
					this.tabDiagInfo.SelectedTab = this.tabPageChanDoan;
					this.chkKPL1.Focus();
				}
				if (e.KeyCode == Keys.F2)
				{
				}
				if (e.KeyCode == Keys.F3)
				{
					this.tabDiagInfo.SelectedTab = this.tabPageChidinhThuoc;
					if (this.grdPresDetail.RowCount <= 0)
					{
						this.cmdCreateNewPres.Focus();
						this.cmdCreateNewPres_Click(this.cmdCreateNewPres, new EventArgs());
					}
					else
					{
						this.cmdUpdatePres.Focus();
						this.cmdUpdatePres_Click(this.cmdUpdatePres, new EventArgs());
					}
				}
				if (e.KeyCode == Keys.F4)
				{
					if (this.tabDiagInfo.SelectedTab == this.tabPageChidinhThuoc)
					{
						this.cmdPrintPres.PerformClick();
					}
				}
				if (e.Control && e.KeyCode == Keys.S)
				{
					this.cmdSave.PerformClick();
				}
				if (e.Control && e.KeyCode == Keys.N)
				{
					this.cmdCreateNewPres_Click(this.cmdCreateNewPres, new EventArgs());
				}
			}
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x00235ECC File Offset: 0x002340CC
		private void txtSoKham_LostFocus(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.txtSoKham.Text))
			{
				this.chkByDate.Checked = false;
				this.cmdSearch.PerformClick();
			}
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x00235F09 File Offset: 0x00234109
		private void txtSoKham_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x00235F0C File Offset: 0x0023410C
		private void cmdClear_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			this.dtFromDate.Value = (this.dtToDate.Value = globalVariables.SysDate);
			this.txtSoKham.Clear();
			this.txtTenBN.Clear();
			this.radChuaKham.Checked = true;
		}

		// Token: 0x0600122B RID: 4651 RVA: 0x00235F60 File Offset: 0x00234160
		private void txtSoKham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdSearch.PerformClick();
			}
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x00235F8B File Offset: 0x0023418B
		private void grdAssignDetail_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyCommmands();
		}

		// Token: 0x0600122D RID: 4653 RVA: 0x00235F98 File Offset: 0x00234198
		private void txtPatient_Code_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				DataTable dataTable = new DataTable();
				if (e.KeyCode == Keys.Return)
				{
					Utility.FreeLockObject(this.m_strMaLuotkham);
					string text = Utility.AutoFullPatientCode(this.txtPatient_Code.Text);
					this.ClearControl();
					this.txtPatient_Code.Text = text;
					if (this.grdList.RowCount > 0 && PropertyLib._ThamKhamProperties.Timtrenluoi)
					{
						DataRow[] array = this.m_dtDanhsachbenhnhanthamkham.Select(KcbLuotkham.Columns.MaLuotkham + "='" + text + "'");
						if (array.Length > 0)
						{
							string a = this.radChuaKham.Checked ? "0" : "1";
							string text2 = Utility.sDbnull(array[0][KcbDangkyKcb.Columns.TrangThai], "0");
							if (a != text2)
							{
								if (text2 == "1")
								{
									this.radDaKham.Checked = true;
								}
								else
								{
									this.radChuaKham.Checked = true;
								}
							}
							this.AllowTextChanged = false;
							Utility.GotoNewRowJanus(this.grdList, KcbLuotkham.Columns.MaLuotkham, text);
							if (Utility.isValidGrid(this.grdList))
							{
								this.grdList_DoubleClick(this.grdList, new EventArgs());
							}
							return;
						}
					}
					dataTable = this._KCB_THAMKHAM.TimkiemBenhnhan(this.txtPatient_Code.Text, Utility.Int32Dbnull(this.cboPhongKhamNgoaiTru.SelectedValue, -1), 0, 0);
					DataRow[] array2 = dataTable.Select(KcbLuotkham.Columns.MaLuotkham + "='" + text + "'");
					if (array2.GetLength(0) <= 0)
					{
						if (dataTable.Rows.Count > 1)
						{
							frm_DSACH_BN_TKIEM frm_DSACH_BN_TKIEM = new frm_DSACH_BN_TKIEM(this.Args);
							frm_DSACH_BN_TKIEM.MaLuotkham = this.txtPatient_Code.Text;
							frm_DSACH_BN_TKIEM.dtPatient = dataTable;
							frm_DSACH_BN_TKIEM.ShowDialog();
							if (!frm_DSACH_BN_TKIEM.has_Cancel)
							{
								this.txtPatient_Code.Text = frm_DSACH_BN_TKIEM.MaLuotkham;
							}
						}
					}
					else
					{
						this.txtPatient_Code.Text = text;
					}
					DataTable dataTable2 = this._KCB_THAMKHAM.TimkiemThongtinBenhnhansaukhigoMaBN(this.txtPatient_Code.Text, Utility.Int32Dbnull(this.cboPhongKhamNgoaiTru.SelectedValue, -1), globalVariables.MA_KHOA_THIEN);
					this.grdList.DataSource = null;
					this.grdList.DataSource = dataTable2;
					if (dataTable2.Rows.Count > 0)
					{
						this.grdList.MoveToRowIndex(0);
						this.grdList.CurrentRow.BeginEdit();
						this.grdList.CurrentRow.Cells["MAUSAC"].Value = 1;
						this.grdList.CurrentRow.EndEdit();
						this.AllowTextChanged = false;
						this.GetData();
						this.txtPatient_Code.SelectAll();
					}
					else
					{
						string text3 = this.txtPatient_Code.Text;
						this.m_strMaLuotkham = "";
						this.objLuotkham = null;
						this.objkcbdangky = null;
						this.objBenhnhan = null;
						this.ClearControl();
						this.txtPatient_Code.Text = text3;
						this.txtPatient_Code.SelectAll();
					}
					this.chkKPL1.Focus();
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin bệnh nhân");
			}
			finally
			{
				this.ModifyCommmands();
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x00236380 File Offset: 0x00234580
		private void cmdKETTHUC_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.AcceptQuestion("Bạn có chắn chắn muốn kết thúc lần khám của bệnh nhân không", "Xác nhận", true))
				{
					int num = new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.Locked).EqualTo(1).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.txtPatient_Code.Text).Execute();
					if (num > 0)
					{
						DataRow[] array = this.m_dtDanhsachbenhnhanthamkham.Select("id_kham=" + this.txtReg_ID.Text);
						if (array.Length > 0)
						{
							array[0]["Locked"] = 1;
						}
						Utility.ShowMsg("Đã cập nhật thông tin thành công");
						this.tabDiagInfo.Enabled = false;
					}
					else
					{
						Utility.ShowMsg("Chưa lưu được thông tin vào cơ sở dữ liệu");
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lưu thông tin");
			}
			finally
			{
				this.ModifyCommmands();
			}
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x002364A0 File Offset: 0x002346A0
		private void radChuaKham_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				int num = this.radChuaKham.Checked ? 0 : 1;
				this.m_dtDanhsachbenhnhanthamkham.DefaultView.RowFilter = "1=1";
				this.m_dtDanhsachbenhnhanthamkham.DefaultView.RowFilter = "trang_thai=" + num;
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x0023651C File Offset: 0x0023471C
		private void radDaKham_CheckedChanged(object sender, EventArgs e)
		{
			this.cmdSearch_Click(this.cmdSearch, e);
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x00236530 File Offset: 0x00234730
		private void mnuDelDrug_Click(object sender, EventArgs e)
		{
			if (this.IsValidDeleteSelectedDrug())
			{
				this.PerformActionDeleteSelectedDrug();
				this.ModifyCommmands();
			}
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x00236558 File Offset: 0x00234758
		private void cboLaserPrinters_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.SaveDefaultPrinter();
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x00236564 File Offset: 0x00234764
		private void LoadLaserPrinters()
		{
			if (string.IsNullOrEmpty(PropertyLib._MayInProperties.TenMayInBienlai))
			{
				PropertyLib._MayInProperties.TenMayInBienlai = Utility.GetDefaultPrinter();
				this.m_strDefaultLazerPrinterName = Utility.sDbnull(PropertyLib._MayInProperties.TenMayInBienlai);
			}
			if (PropertyLib._ThamKhamProperties != null)
			{
				try
				{
					this.cboLaserPrinters.Items.Clear();
					for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
					{
						string item = PrinterSettings.InstalledPrinters[i];
						this.cboLaserPrinters.Items.Add(item);
					}
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
				finally
				{
					this.m_strDefaultLazerPrinterName = Utility.sDbnull(PropertyLib._MayInProperties.TenMayInBienlai);
					this.cboLaserPrinters.Text = this.m_strDefaultLazerPrinterName;
				}
			}
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x00236664 File Offset: 0x00234864
		private void SaveDefaultPrinter()
		{
			try
			{
				PropertyLib._MayInProperties.TenMayInBienlai = Utility.sDbnull(this.cboLaserPrinters.Text);
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lưu trạng thái-->" + ex.Message);
			}
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x002366C8 File Offset: 0x002348C8
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._HISQMSProperties);
			frm_Properties.ShowDialog();
			this.CauHinhQMS();
		}

		// Token: 0x06001236 RID: 4662 RVA: 0x002366EF File Offset: 0x002348EF
		private void txtNhietDo_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x00236A34 File Offset: 0x00234C34
		private void txtKhoaNoiTru_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				if (!string.IsNullOrEmpty(this.txtKhoaNoiTru.Text))
				{
					DataRow dataRow = (from DataRow khoa in this.m_dtKhoaNoiTru.AsEnumerable()
					let y = Utility.sDbnull(khoa[DmucKhoaphong.Columns.TenKhoaphong])
					let z = Utility.sDbnull(khoa[DmucKhoaphong.Columns.IdKhoaphong])
					where Utility.Int32Dbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) == Utility.Int32Dbnull(this.txtKhoaNoiTru.Text)
					select khoa).FirstOrDefault<DataRow>();
					if (dataRow != null)
					{
						this.txtKhoaNoiTru.Text = Utility.sDbnull(dataRow[DmucKhoaphong.Columns.TenKhoaphong]);
						this.txtIdKhoaNoiTru.Text = Utility.sDbnull(dataRow[DmucKhoaphong.Columns.IdKhoaphong]);
						this.cmdSave.Focus();
					}
					else
					{
						this.TimKiemKhoaNoiTru();
					}
				}
				else
				{
					this.TimKiemKhoaNoiTru();
				}
			}
			if (e.KeyCode == Keys.F3)
			{
				this.TimKiemKhoaNoiTru();
			}
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x00236B8C File Offset: 0x00234D8C
		private void TimKiemKhoaNoiTru()
		{
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x00236C08 File Offset: 0x00234E08
		private void txtDeparmentID_TextChanged(object sender, EventArgs e)
		{
			EnumerableRowCollection<string> source = from khoa in this.m_dtKhoaNoiTru.AsEnumerable()
			let y = Utility.sDbnull(khoa[DmucKhoaphong.Columns.TenKhoaphong])
			where Utility.Int32Dbnull(khoa[DmucKhoaphong.Columns.IdKhoaphong]) == Utility.Int32Dbnull(this.txtIdKhoaNoiTru.Text)
			select y;
			if (source.Any<string>())
			{
				this.txtKhoaNoiTru.Text = Utility.sDbnull(source.FirstOrDefault<string>());
			}
			else
			{
				this.txtKhoaNoiTru.Text = string.Empty;
			}
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x00236CF0 File Offset: 0x00234EF0
		private bool ExistsDonThuoc()
		{
			bool result;
			try
			{
				string a = THU_VIEN_CHUNG.Laygiatrithamsohethong("KE_NHIEU_DON", "N", true);
				KcbDonthuocCollection kcbDonthuocCollection = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.MaLuotkhamColumn).IsEqualTo(Utility.sDbnull(this.objLuotkham.MaLuotkham)).ExecuteAsCollection<KcbDonthuocCollection>();
				IEnumerable<KcbDonthuoc> source = from p in kcbDonthuocCollection
				where p.IdKham == (long)this.Exam_ID
				select p;
				if (this.objLuotkham.MaDoituongKcb == "BHYT")
				{
					if (a == "Y" && source.Count<KcbDonthuoc>() <= 0)
					{
						result = false;
					}
					else if (a == "N" && kcbDonthuocCollection.Count > 0 && source.Count<KcbDonthuoc>() <= 0)
					{
						Utility.ShowMsg("Chú ý: Bệnh nhân này thuộc đối tượng BHYT và đã được kê đơn vắc xin tại phòng khám khác. Bạn cần trao đổi với bộ phận khác để được cấu hình kê đơn vắc xin tại nhiều phòng khác khác nhau với đối tượng BHYT này", "Thông báo");
						result = false;
					}
					else
					{
						result = (kcbDonthuocCollection.Count > 0);
					}
				}
				else if (source.Count<KcbDonthuoc>() > 0)
				{
					if (source.FirstOrDefault<KcbDonthuoc>().TrangthaiThanhtoan == 0)
					{
						result = true;
					}
					else
					{
						result = false;
					}
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi kiểm tra số lượng đơn vắc xin của lần khám\n" + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x00236E70 File Offset: 0x00235070
		private bool CheckPatientSelected()
		{
			bool result;
			if (this.objLuotkham == null)
			{
				Utility.ShowMsg("Bạn phải chọn Bệnh nhân trước khi thực hiện các công việc chỉ định Thăm khám, CLS, Kê đơn");
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x00236EA4 File Offset: 0x002350A4
		private bool KiemtraDudieukienTiemchung()
		{
			bool flag = this.chkKPL1.Checked || this.chkKPL2.Checked || this.chkKPL3.Checked || this.chkKPL4.Checked || this.chkKPL5.Checked || this.chkKPL6.Checked || this.chkKPL7.Checked || this.chkKPL8.Checked;
			bool flag2 = this.chkKL2.Checked || this.chkKL3.Checked;
			bool @checked = this.chkKL1.Checked;
			bool flag3 = @checked && !flag && !flag2;
			bool result;
			if (this._kcbChandoanKetluan == null)
			{
				this.cmdLuuChandoan_Click(this.cmdLuuChandoan, new EventArgs());
				result = (@checked && !flag && !flag2);
			}
			else
			{
				this.cmdLuuChandoan_Click(this.cmdLuuChandoan, new EventArgs());
				result = (@checked && !flag && !flag2);
			}
			return result;
		}

		// Token: 0x0600123D RID: 4669 RVA: 0x00236FBC File Offset: 0x002351BC
		private void cmdCreateNewPres_Click(object sender, EventArgs e)
		{
			if (!this.KiemtraDudieukienTiemchung())
			{
				Utility.ShowMsg("Bạn đang đánh dấu Bệnh nhân có dấu hiệu chưa đủ điều kiện để tiêm chủng nên hệ thống không cho phép bạn kê Vắc xin tiêm cho Bệnh nhân\nMời bạn kiểm tra lại");
				this.tabDiagInfo.SelectedTab = this.tabPageChanDoan;
			}
			else if (this.CheckPatientSelected())
			{
				if (this.cmdCreateNewPres.Enabled)
				{
					if (!this.ExistsDonThuoc())
					{
						this.ThemMoiDonThuoc();
					}
					else
					{
						this.UpdateDonThuoc();
					}
				}
			}
		}

		// Token: 0x0600123E RID: 4670 RVA: 0x00237030 File Offset: 0x00235230
		private void ThemMoiDonThuoc()
		{
			try
			{
				frm_KCB_KeVacxin_Tiemchung frm_KCB_KeVacxin_Tiemchung = new frm_KCB_KeVacxin_Tiemchung("THUOC");
				frm_KCB_KeVacxin_Tiemchung.em_Action = action.Insert;
				frm_KCB_KeVacxin_Tiemchung.objLuotkham = this.objLuotkham;
				frm_KCB_KeVacxin_Tiemchung.objBenhnhan = this.objBenhnhan;
				frm_KCB_KeVacxin_Tiemchung._KcbChandoanKetluan = this._kcbChandoanKetluan;
				frm_KCB_KeVacxin_Tiemchung.dt_ICD = this.dt_ICD;
				frm_KCB_KeVacxin_Tiemchung.id_kham = Utility.Int32Dbnull(this.txtExam_ID.Text);
				frm_KCB_KeVacxin_Tiemchung.objRegExam = ReadOnlyRecord<KcbDangkyKcb>.FetchByID(Utility.Int32Dbnull(this.txtReg_ID.Text));
				frm_KCB_KeVacxin_Tiemchung.txtPatientCode.Text = Utility.sDbnull(this.objLuotkham.MaLuotkham);
				frm_KCB_KeVacxin_Tiemchung.txtPatientID.Text = Utility.sDbnull(this.objLuotkham.IdBenhnhan);
				frm_KCB_KeVacxin_Tiemchung.txtPres_ID.Text = "-1";
				frm_KCB_KeVacxin_Tiemchung.noitru = 0;
				frm_KCB_KeVacxin_Tiemchung.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
				frm_KCB_KeVacxin_Tiemchung.ShowDialog();
				if (!frm_KCB_KeVacxin_Tiemchung.m_blnCancel)
				{
					if (frm_KCB_KeVacxin_Tiemchung._KcbChandoanKetluan != null)
					{
						this._kcbChandoanKetluan = frm_KCB_KeVacxin_Tiemchung._KcbChandoanKetluan;
					}
					this.Laythongtinchidinhngoaitru();
					Utility.GotoNewRowJanus(this.grdPresDetail, KcbDonthuoc.Columns.IdDonthuoc, Utility.sDbnull(frm_KCB_KeVacxin_Tiemchung.txtPres_ID.Text));
					THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Thêm mới vắc xin của bệnh nhân có mã lượt khám là: {0}, và mã bệnh nhân là {1}", this.objLuotkham.MaLuotkham, this.objLuotkham.IdBenhnhan), action.Insert, "UI");
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
			finally
			{
				this.ModifyCommmands();
				this.txtPatient_Code.Focus();
				this.txtPatient_Code.SelectAll();
			}
		}

		// Token: 0x0600123F RID: 4671 RVA: 0x00237220 File Offset: 0x00235420
		private void setChanDoan()
		{
		}

		// Token: 0x06001240 RID: 4672 RVA: 0x00237228 File Offset: 0x00235428
		private void cmdUpdatePres_Click(object sender, EventArgs e)
		{
			if (this.cmdUpdatePres.Enabled)
			{
				this.UpdateDonThuoc();
			}
		}

		// Token: 0x06001241 RID: 4673 RVA: 0x00237250 File Offset: 0x00235450
		private bool Donthuoc_DangXacnhan(int pres_id)
		{
			KcbDonthuoc kcbDonthuoc = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.IdDonthuocColumn).IsEqualTo(pres_id).And(KcbDonthuoc.TrangThaiColumn).IsEqualTo(1).ExecuteSingle<KcbDonthuoc>();
			return kcbDonthuoc != null;
		}

		// Token: 0x06001242 RID: 4674 RVA: 0x002372B0 File Offset: 0x002354B0
		private void UpdateDonThuoc()
		{
			try
			{
				if (this.grdPresDetail.CurrentRow != null && this.grdPresDetail.CurrentRow.RowType == RowType.Record)
				{
					if (this.objLuotkham != null)
					{
						int num = Utility.Int32Dbnull(this.grdPresDetail.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
						if (this.Donthuoc_DangXacnhan(num))
						{
							Utility.ShowMsg("Đơn vắc xin này đang ở trạng thái đã duyệt cho Bệnh nhân nên không thể chỉnh sửa. Đề nghị quay lại hỏi bộ phận cấp phát vắc xin để hủy vắc xin trước khi cập nhật");
						}
						else
						{
							KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema.TableName).Where(KcbDonthuocChitiet.TrangthaiThanhtoanColumn.ColumnName).IsEqualTo(1).And(KcbDonthuocChitiet.IdDonthuocColumn.ColumnName).IsEqualTo(num).ExecuteAsCollection<KcbDonthuocChitietCollection>();
							if (kcbDonthuocChitietCollection.Count > 0)
							{
								Utility.ShowMsg("Đơn vắc xin bạn đang chọn sửa đã được thanh toán. Muốn sửa lại đơn vắc xin Bạn cần phải liên hệ với bộ phận Thanh toán để hủy thanh toán và Bộ phận cấp vắc xin để hủy xác nhận đơn vắc xin tại kho vắc xin");
							}
							else if (!this.KiemtraDudieukienTiemchung())
							{
								Utility.ShowMsg("Bạn đang đánh dấu Bệnh nhân có dấu hiệu chưa đủ điều kiện để tiêm chủng nên hệ thống không cho phép bạn cập nhật Vắc xin tiêm cho Bệnh nhân\nMời bạn kiểm tra lại");
							}
							else
							{
								KcbDonthuoc kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(num);
								if (kcbDonthuoc != null)
								{
									frm_KCB_KeVacxin_Tiemchung frm_KCB_KeVacxin_Tiemchung = new frm_KCB_KeVacxin_Tiemchung("THUOC");
									frm_KCB_KeVacxin_Tiemchung.em_Action = action.Update;
									frm_KCB_KeVacxin_Tiemchung._KcbChandoanKetluan = this._kcbChandoanKetluan;
									frm_KCB_KeVacxin_Tiemchung.dt_ICD = this.dt_ICD;
									frm_KCB_KeVacxin_Tiemchung.noitru = 0;
									frm_KCB_KeVacxin_Tiemchung.objLuotkham = this.objLuotkham;
									frm_KCB_KeVacxin_Tiemchung.objBenhnhan = this.objBenhnhan;
									frm_KCB_KeVacxin_Tiemchung.id_kham = Utility.Int32Dbnull(this.txtExam_ID.Text);
									frm_KCB_KeVacxin_Tiemchung.objRegExam = ReadOnlyRecord<KcbDangkyKcb>.FetchByID(Utility.Int32Dbnull(this.txtReg_ID.Text));
									frm_KCB_KeVacxin_Tiemchung.txtPatientCode.Text = Utility.sDbnull(this.objLuotkham.MaLuotkham);
									frm_KCB_KeVacxin_Tiemchung.txtPatientID.Text = Utility.sDbnull(this.objLuotkham.IdBenhnhan);
									frm_KCB_KeVacxin_Tiemchung.txtPres_ID.Text = Utility.sDbnull(kcbDonthuoc.IdDonthuoc);
									frm_KCB_KeVacxin_Tiemchung.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
									frm_KCB_KeVacxin_Tiemchung.ShowDialog();
									if (!frm_KCB_KeVacxin_Tiemchung.m_blnCancel)
									{
										if (frm_KCB_KeVacxin_Tiemchung._KcbChandoanKetluan != null)
										{
											this._kcbChandoanKetluan = frm_KCB_KeVacxin_Tiemchung._KcbChandoanKetluan;
										}
										this.Laythongtinchidinhngoaitru();
										Utility.GotoNewRowJanus(this.grdPresDetail, KcbDonthuocChitiet.Columns.IdDonthuoc, Utility.sDbnull(frm_KCB_KeVacxin_Tiemchung.txtPres_ID.Text));
										THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Sửa vắc xin của có mã lượt khám là: {0}, và mã bệnh nhân là {1}", this.objLuotkham.MaLuotkham, this.objLuotkham.IdBenhnhan), action.Delete, "UI");
									}
								}
							}
						}
					}
				}
			}
			catch
			{
			}
			finally
			{
				this.ModifyCommmands();
			}
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x002375E8 File Offset: 0x002357E8
		private List<int> GetIdChitiet(int IdDonthuoc, int id_thuoc, decimal don_gia, ref string s)
		{
			DataRow[] array = this.m_dtChitietDonthuoc.Select(string.Concat(new string[]
			{
				KcbDonthuocChitiet.Columns.IdDonthuoc,
				"=",
				IdDonthuoc.ToString(),
				" AND ",
				KcbDonthuocChitiet.Columns.IdThuoc,
				"=",
				id_thuoc.ToString(),
				"AND ",
				KcbDonthuocChitiet.Columns.DonGia,
				"=",
				don_gia.ToString()
			}));
			List<int> result;
			if (array.Length > 0)
			{
				IEnumerable<string> source = (from q in array.AsEnumerable<DataRow>()
				select Utility.sDbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<string>();
				s = string.Join(",", source.ToArray<string>());
				IEnumerable<int> source2 = (from q in array.AsEnumerable<DataRow>()
				select Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<int>();
				result = source2.ToList<int>();
			}
			else
			{
				result = new List<int>();
			}
			return result;
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x00237748 File Offset: 0x00235948
		private void DeletefromDatatable(List<int> lstIdChitietDonthuoc)
		{
			try
			{
				DataRow[] array = (from q in this.m_dtChitietDonthuoc.Select("1=1").AsEnumerable<DataRow>()
				where lstIdChitietDonthuoc.Contains(Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc]))
				select q).ToArray<DataRow>();
				for (int i = 0; i <= array.Length - 1; i++)
				{
					this.m_dtChitietDonthuoc.Rows.Remove(array[i]);
				}
				this.m_dtChitietDonthuoc.AcceptChanges();
			}
			catch
			{
			}
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x002377EC File Offset: 0x002359EC
		private void PerformActionDeletePres()
		{
			try
			{
				string text = "";
				string text2 = "";
				List<int> list = new List<int>();
				foreach (GridEXRow gridEXRow in this.grdPresDetail.GetCheckedRows())
				{
					string str = "";
					int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, 0m);
					int idDonthuoc = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value, 0m);
					decimal don_gia = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, 0m);
					List<int> idChitiet = this.GetIdChitiet(idDonthuoc, num, don_gia, ref str);
					text = text + "," + str;
					text2 = text2 + "," + num;
					list.AddRange(idChitiet);
					gridEXRow.Delete();
					this.grdPresDetail.UpdateData();
				}
				this._KCB_KEDONTHUOC.XoaChitietDonthuoc(text);
				this.DeletefromDatatable(list);
				this.m_dtChitietDonthuoc.AcceptChanges();
				THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Xóa vắc xin {2} của có mã lượt khám là: {0}, và mã bệnh nhân là {1}", this.objLuotkham.MaLuotkham, this.objLuotkham.IdBenhnhan, text2), action.Delete, "UI");
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x002379A8 File Offset: 0x00235BA8
		private void PerformActionDeleteSelectedDrug()
		{
			try
			{
				int num = Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value, -1);
				int idChitietdonthuoc = Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
				int num2 = Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1);
				this._KCB_KEDONTHUOC.XoaChitietDonthuoc(idChitietdonthuoc);
				this.grdPresDetail.CurrentRow.Delete();
				this.grdPresDetail.UpdateData();
				this.m_dtChitietDonthuoc.AcceptChanges();
				THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Xóa vắc xin có mã là: {0} - đơn thuôc: {3} của bệnh nhân có mã lần khám: {1} và mã bệnh nhân là: {2}", new object[]
				{
					Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1),
					this.objLuotkham.MaLuotkham,
					this.objLuotkham.IdBenhnhan,
					Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value, -1)
				}), action.Delete, "UI");
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message + "-->Bạn nên dùng chức năng xóa vắc xin bằng cách chọn vắc xin và sử dụng nút xóa vắc xin");
			}
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x00237B60 File Offset: 0x00235D60
		private bool KiemtraThuocTruockhixoa()
		{
			bool flag = false;
			bool result;
			if (this.grdPresDetail.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn một bản ghi thực hiện việc xóa thông tin vắc xin ", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdPresDetail.Focus();
				result = false;
			}
			else
			{
				foreach (GridEXRow gridEXRow in this.grdPresDetail.GetCheckedRows())
				{
					if (Utility.sDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.NguoiTao].Value, "") != globalVariables.UserName)
					{
						Utility.ShowMsg("Trong các vắc xin bạn chọn xóa, có một số vắc xin được kê bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các vắc xin do chính bạn kê để thực hiện xóa");
						return false;
					}
				}
				foreach (GridEXRow gridEXRow in this.grdPresDetail.GetCheckedRows())
				{
					if (gridEXRow.RowType == RowType.Record)
					{
						int keyValue = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
						int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1);
						KcbDonthuocChitiet kcbDonthuocChitiet = ReadOnlyRecord<KcbDonthuocChitiet>.FetchByID(keyValue);
						if (kcbDonthuocChitiet != null && (Utility.Byte2Bool(kcbDonthuocChitiet.TrangthaiThanhtoan) || Utility.Byte2Bool(kcbDonthuocChitiet.TrangThai)))
						{
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					Utility.ShowMsg("Một số thuốc bạn chọn đã thanh toán hoặc đã phát thuốc cho Bệnh nhân nên bạn không được phép xóa. Mời bạn kiểm tra lại ", "Thông báo", MessageBoxIcon.Exclamation);
					this.grdPresDetail.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x00237D24 File Offset: 0x00235F24
		private bool IsValidDeleteSelectedDrug()
		{
			bool flag = false;
			KcbLuotkham kcbLuotkham = Utility.getKcbLuotkham(Utility.Int64Dbnull(this.txtPatient_ID.Text, 0), this.m_strMaLuotkham);
			bool result;
			if (kcbLuotkham == null)
			{
				Utility.ShowMsg("Bạn phải chọn Bệnh nhân hoặc bệnh nhân không tồn tại!", "Thông báo", MessageBoxIcon.Exclamation);
				this.txtPatient_Code.Focus();
				result = false;
			}
			else if (kcbLuotkham != null && Utility.Int32Dbnull(kcbLuotkham.TrangthaiNoitru, -1) >= 1)
			{
				Utility.ShowMsg("Bệnh nhân đã được điều trị nội trú. Bạn chỉ có thể xem thông tin và không được phép làm các công việc liên quan đến ngoại trú", "Thông báo");
				this.cmdSave.Focus();
				result = false;
			}
			else if (this.grdPresDetail.RowCount <= 0 || this.grdPresDetail.CurrentRow.RowType != RowType.Record)
			{
				Utility.ShowMsg("Bạn phải chọn một vắc xin để xóa ", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdPresDetail.Focus();
				result = false;
			}
			else if (Utility.Coquyen("quyen_suadonthuoc") || Utility.sDbnull(this.grdPresDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.NguoiTao].Value, "") == globalVariables.UserName)
			{
				if (this.grdPresDetail.CurrentRow.RowType == RowType.Record)
				{
					int keyValue = Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
					KcbDonthuocChitiet kcbDonthuocChitiet = ReadOnlyRecord<KcbDonthuocChitiet>.FetchByID(keyValue);
					if (kcbDonthuocChitiet != null && (Utility.Byte2Bool(kcbDonthuocChitiet.TrangthaiThanhtoan) || Utility.Byte2Bool(kcbDonthuocChitiet.TrangThai)))
					{
						flag = true;
					}
				}
				if (flag)
				{
					Utility.ShowMsg("Một số thuốc bạn chọn đã thanh toán hoặc đã phát thuốc cho Bệnh nhân nên bạn không được phép xóa. Mời bạn kiểm tra lại ", "Thông báo", MessageBoxIcon.Exclamation);
					this.grdPresDetail.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			else
			{
				Utility.ShowMsg("vắc xin đang chọn xóa được kê bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các vắc xin do chính bạn kê để thực hiện xóa");
				result = false;
			}
			return result;
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x00237F40 File Offset: 0x00236140
		private void cmdDeletePres_Click(object sender, EventArgs e)
		{
			if (this.KiemtraThuocTruockhixoa())
			{
				this.PerformActionDeletePres();
				this.ModifyCommmands();
			}
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x00237F68 File Offset: 0x00236168
		private void cmdPrintPres_Click(object sender, EventArgs e)
		{
			try
			{
				int presId = Utility.Int32Dbnull(this.grdPresDetail.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
				this.PrintPres(presId, "");
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600124B RID: 4683 RVA: 0x00237FB4 File Offset: 0x002361B4
		private void PrintPres(int presId, string forcedTitle)
		{
			DataTable dataTable = this._KCB_KEDONTHUOC.LaythongtinDonthuoc_In(presId);
			Utility.AddColumToDataTable(ref dataTable, "BarCode", typeof(byte[]));
			Utility.Int32Dbnull(this.grdPresDetail.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
			string text = "";
			string value = "";
			Utility.CreateBarcodeData(ref dataTable, presId.ToString());
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["chan_doan"] = ((Utility.sDbnull(dataRow["chan_doan"]).Trim() == "") ? text : (Utility.sDbnull(dataRow["chan_doan"]) + ";" + text));
				dataRow["ma_icd"] = value;
			}
			dataTable.AcceptChanges();
			Utility.UpdateLogotoDatatable(ref dataTable);
			string text2 = "A5";
			if (PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4)
			{
				text2 = "A4";
			}
			ReportDocument reportDocument = new ReportDocument();
			string text3 = "";
			string path = "";
			string text4 = text2;
			string mv_sReportCode;
			if (text4 != null)
			{
				if (text4 == "A5")
				{
					mv_sReportCode = "thamkham_InDonthuocA5";
					reportDocument = Utility.GetReport("thamkham_InDonthuocA5", ref text3, ref path);
					goto IL_1BB;
				}
				if (text4 == "A4")
				{
					mv_sReportCode = "thamkham_InDonthuocA4";
					reportDocument = Utility.GetReport("thamkham_InDonthuocA4", ref text3, ref path);
					goto IL_1BB;
				}
			}
			mv_sReportCode = "thamkham_InDonthuocA5";
			reportDocument = Utility.GetReport("thamkham_InDonthuocA5", ref text3, ref path);
			IL_1BB:
			if (reportDocument != null)
			{
				if (Utility.DoTrim(forcedTitle).Length > 0)
				{
					text3 = forcedTitle;
				}
				Utility.WaitNow(this);
				ReportDocument reportDocument2 = reportDocument;
				frmPrintPreview frmPrintPreview = new frmPrintPreview("IN ĐƠN vắc xin BỆNH NHÂN", reportDocument2, true, true);
				try
				{
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = mv_sReportCode;
					reportDocument2.SetDataSource(dataTable);
					Utility.SetParameterValue(reportDocument2, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(reportDocument2, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(reportDocument2, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(reportDocument2, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(reportDocument2, "ReportTitle", "ĐƠN vắc xin");
					Utility.SetParameterValue(reportDocument2, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
					Utility.SetParameterValue(reportDocument2, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = reportDocument2;
					if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInDonthuoc))
					{
						frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
						frmPrintPreview.ShowDialog();
						this.cboLaserPrinters.Text = PropertyLib._MayInProperties.TenMayInBienlai;
					}
					else
					{
						frmPrintPreview.addTrinhKy_OnFormLoad();
						reportDocument2.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
						reportDocument2.PrintToPrinter(1, false, 0, 0);
					}
					Utility.DefaultNow(this);
				}
				catch (Exception ex)
				{
					Utility.DefaultNow(this);
				}
			}
		}

		// Token: 0x0600124C RID: 4684 RVA: 0x0023834C File Offset: 0x0023654C
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.PerformAction();
		}

		// Token: 0x0600124D RID: 4685 RVA: 0x00238358 File Offset: 0x00236558
		private string GetDanhsachBenhphu()
		{
			StringBuilder stringBuilder = new StringBuilder("");
			string result;
			try
			{
				result = stringBuilder.ToString();
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x00238398 File Offset: 0x00236598
		private KcbChandoanKetluan TaoDulieuChandoanKetluan()
		{
			KcbChandoanKetluan result;
			try
			{
				if (this._kcbChandoanKetluan == null)
				{
					this._kcbChandoanKetluan = new KcbChandoanKetluan();
					this._kcbChandoanKetluan.IsNew = true;
				}
				else
				{
					this._kcbChandoanKetluan.IsNew = false;
					this._kcbChandoanKetluan.MarkOld();
				}
				this._kcbChandoanKetluan.IdKham = Utility.Int64Dbnull(this.txtExam_ID.Text, -1);
				this._kcbChandoanKetluan.MaLuotkham = Utility.sDbnull(this.m_strMaLuotkham, "");
				this._kcbChandoanKetluan.IdBenhnhan = Utility.Int64Dbnull(this.txtPatient_ID.Text, "-1");
				this._kcbChandoanKetluan.MabenhChinh = this.objLuotkham.MabenhChinh;
				this._kcbChandoanKetluan.Nhommau = "";
				this._kcbChandoanKetluan.Nhietdo = this.txtNhietDo.Text;
				this._kcbChandoanKetluan.TrieuchungBandau = this.objLuotkham.TrieuChung;
				this._kcbChandoanKetluan.Huyetap = "";
				this._kcbChandoanKetluan.Mach = "";
				this._kcbChandoanKetluan.Nhiptim = "";
				this._kcbChandoanKetluan.Nhiptho = "";
				this._kcbChandoanKetluan.Chieucao = this.txtChieucao.Text;
				this._kcbChandoanKetluan.Cannang = this.txtCannang.Text;
				this._kcbChandoanKetluan.LydoSangloc = this.txtlydosangloc.Text;
				this._kcbChandoanKetluan.KetquaHbsag = this.txtketquahbsag.Text;
				this._kcbChandoanKetluan.ChisoIbm = new decimal?(Utility.DecimaltoDbnull(this.txtibm.Text, 0));
				this._kcbChandoanKetluan.HuongDieutri = this.txtHuongdieutri.myCode.Trim();
				this._kcbChandoanKetluan.SongayDieutri = new short?(0);
				this._kcbChandoanKetluan.Ketluan = this.txtKQ.myCode;
				this._kcbChandoanKetluan.KetluanNguyennhan = this.txtKet_Luan.myCode;
				this._kcbChandoanKetluan.PhanungSautiemchung = this.txtPhanungSautiem.myCode;
				this._kcbChandoanKetluan.ChongchidinhKhac = Utility.sDbnull(this.txtChongchidinhkhac.myCode);
				this._kcbChandoanKetluan.KPL1 = new byte?(Utility.Bool2byte(this.chkKPL1.Checked));
				this._kcbChandoanKetluan.KPL2 = new byte?(Utility.Bool2byte(this.chkKPL2.Checked));
				this._kcbChandoanKetluan.KPL3 = new byte?(Utility.Bool2byte(this.chkKPL3.Checked));
				this._kcbChandoanKetluan.KPL4 = new byte?(Utility.Bool2byte(this.chkKPL4.Checked));
				this._kcbChandoanKetluan.KPL5 = new byte?(Utility.Bool2byte(this.chkKPL5.Checked));
				this._kcbChandoanKetluan.KPL6 = new byte?(Utility.Bool2byte(this.chkKPL6.Checked));
				this._kcbChandoanKetluan.KPL7 = new byte?(Utility.Bool2byte(this.chkKPL7.Checked));
				this._kcbChandoanKetluan.KPL8 = new byte?(Utility.Bool2byte(this.chkKPL8.Checked));
				this._kcbChandoanKetluan.KPL9 = new byte?(Utility.Bool2byte(this.chkKPL9.Checked));
				this._kcbChandoanKetluan.KPL10 = new byte?(Utility.Bool2byte(this.chkKPL10.Checked));
				this._kcbChandoanKetluan.KPL11 = new byte?(Utility.Bool2byte(this.chkKPL11.Checked));
				this._kcbChandoanKetluan.KL1 = new byte?(Utility.Bool2byte(this.chkKL1.Checked));
				this._kcbChandoanKetluan.KL2 = new byte?(Utility.Bool2byte(this.chkKL2.Checked));
				this._kcbChandoanKetluan.KL3 = new byte?(Utility.Bool2byte(this.chkKL3.Checked));
				if (Utility.Int16Dbnull(this.txtBacsi.MyID, -1) > 0)
				{
					this._kcbChandoanKetluan.IdBacsikham = Utility.Int16Dbnull(this.txtBacsi.MyID, -1);
				}
				else
				{
					this._kcbChandoanKetluan.IdBacsikham = globalVariables.gv_intIDNhanvien;
				}
				this._kcbChandoanKetluan.MabenhPhu = this.objLuotkham.MabenhPhu;
				if (this.objkcbdangky != null)
				{
					this._kcbChandoanKetluan.IdKhoanoitru = new int?(Utility.Int32Dbnull(this.objkcbdangky.IdKhoakcb, -1));
					this._kcbChandoanKetluan.IdPhongkham = new int?(Utility.Int32Dbnull(this.objkcbdangky.IdPhongkham, -1));
					DmucKhoaphong dmucKhoaphong = ReadOnlyRecord<DmucKhoaphong>.FetchByID(Utility.Int32Dbnull(this.objkcbdangky.IdPhongkham, -1));
					if (dmucKhoaphong != null)
					{
						this._kcbChandoanKetluan.TenPhongkham = Utility.sDbnull(dmucKhoaphong.TenKhoaphong, "");
					}
				}
				else
				{
					this._kcbChandoanKetluan.IdKhoanoitru = new int?((int)globalVariables.idKhoatheoMay);
					this._kcbChandoanKetluan.IdPhongkham = new int?((int)globalVariables.idKhoatheoMay);
				}
				this._kcbChandoanKetluan.IdKham = (long)Utility.Int32Dbnull(this.txt_idchidinhphongkham.Text, -1);
				this._kcbChandoanKetluan.NgayTao = this.dtpCreatedDate.Value;
				this._kcbChandoanKetluan.NguoiTao = globalVariables.UserName;
				this._kcbChandoanKetluan.NgayChandoan = this.dtpCreatedDate.Value;
				this._kcbChandoanKetluan.Chandoan = this.objLuotkham.ChanDoan;
				this._kcbChandoanKetluan.ChandoanKemtheo = this.objLuotkham.ChandoanKemtheo;
				this._kcbChandoanKetluan.IdPhieudieutri = new long?(-1L);
				this._kcbChandoanKetluan.Noitru = 0;
				result = this._kcbChandoanKetluan;
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600124F RID: 4687 RVA: 0x002389F4 File Offset: 0x00236BF4
		private bool IsValidData()
		{
			Utility.SetMsg(this.lblMsg, "", false);
			bool result;
			if (Utility.Int32Dbnull(this.txtBacsi.MyID, -1) <= 0)
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần chọn bác sĩ khám trước khi kết thúc khám ngoại trú cho Bệnh nhân", true);
				this.txtBacsi.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtPatient_Code.Text))
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn Bệnh nhân để thực hiện thăm khám", true);
				this.txtPatient_Code.Focus();
				result = false;
			}
			else
			{
				KcbLuotkham kcbLuotkham = Utility.getKcbLuotkham(Utility.Int64Dbnull(this.txtPatient_ID.Text, 0), this.m_strMaLuotkham);
				if (kcbLuotkham == null)
				{
					Utility.ShowMsg("Bạn phải chọn Bệnh nhân hoặc bệnh nhân không tồn tại!", "Thông báo", MessageBoxIcon.Exclamation);
					this.txtPatient_Code.Focus();
					result = false;
				}
				else if (kcbLuotkham != null && Utility.Int32Dbnull(kcbLuotkham.TrangthaiNoitru, -1) >= 2)
				{
					Utility.ShowMsg("Bệnh nhân đã được điều trị nội trú. Bạn chỉ có thể xem thông tin và không được phép làm các công việc liên quan đến ngoại trú", "Thông báo");
					this.cmdSave.Focus();
					result = false;
				}
				else if (Utility.DoTrim(this.txtKQ.Text) == "" && this.chkKL1.Checked)
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần nhập kết quả tiêm chủng cho bệnh nhân", true);
					this.tabDiagInfo.SelectedTab = this.tabPageChanDoan;
					this.txtKQ.Focus();
					result = false;
				}
				else
				{
					this.chkDaThucHien.Checked = true;
					this.chkDaThucHien.Visible = this.chkDaThucHien.Checked;
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001250 RID: 4688 RVA: 0x00238C38 File Offset: 0x00236E38
		private void PerformAction()
		{
			try
			{
				if (this.IsValidData())
				{
					this.objkcbdangky.TrangThai = new byte?(this.chkDaThucHien.Checked ? 1 : 0);
					DataRow[] array = this.m_dtDanhsachbenhnhanthamkham.Select("id_kham=" + this.txtReg_ID.Text);
					if (array.Length > 0)
					{
						array[0]["trang_thai"] = (this.chkDaThucHien.Checked ? 1 : 0);
					}
					this.objkcbdangky.IdBacsikham = new short?(Utility.Int16Dbnull(this.txtBacsi.MyID, -1));
					if (!THU_VIEN_CHUNG.IsBaoHiem(this.objLuotkham.IdLoaidoituongKcb.Value))
					{
						this.objLuotkham.NguoiKetthuc = (this.chkDaThucHien.Checked ? globalVariables.UserName : "");
						if (this.chkDaThucHien.Checked)
						{
							this.objLuotkham.NgayKetthuc = new DateTime?(globalVariables.SysDate);
						}
						else
						{
							this.objLuotkham.NgayKetthuc = null;
						}
						this.objLuotkham.Locked = (this.chkDaThucHien.Checked ? 1 : 0);
						this.objLuotkham.TrangthaiNgoaitru = new byte?(this.objLuotkham.Locked);
					}
					ActionResult actionResult = this._KCB_THAMKHAM.UpdateExamInfo(this.TaoDulieuChandoanKetluan(), this.objkcbdangky, this.objLuotkham);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							IEnumerable<GridEXRow> source = from kham in this.grdList.GetDataRows()
							where kham.RowType == RowType.Record && Utility.Int32Dbnull(kham.Cells[KcbDangkyKcb.Columns.IdKham].Value) == Utility.Int32Dbnull(this.txt_idchidinhphongkham.Text)
							select kham;
							if (source.Count<GridEXRow>() > 0)
							{
								GridEXRow gridEXRow = source.FirstOrDefault<GridEXRow>();
								gridEXRow.Cells[KcbDangkyKcb.Columns.TrangThai].Value = new byte?(this.chkDaThucHien.Checked ? 1 : 0);
								gridEXRow.Cells[KcbLuotkham.Columns.NguoiKetthuc].Value = globalVariables.UserName;
								gridEXRow.Cells[KcbLuotkham.Columns.NgayKetthuc].Value = globalVariables.SysDate;
								this.grdList.UpdateData();
								Utility.GotoNewRowJanus(this.grdList, KcbDangkyKcb.Columns.IdKham, Utility.sDbnull(this.txt_idchidinhphongkham.Text));
							}
							this.chkDaThucHien.Checked = true;
							int num = this.radChuaKham.Checked ? 0 : 1;
							if (num == 0)
							{
								this.m_dtDanhsachbenhnhanthamkham.DefaultView.RowFilter = "1=1";
								this.m_dtDanhsachbenhnhanthamkham.DefaultView.RowFilter = "trang_thai=" + num;
							}
							if (this.objLuotkham.Locked == 1 && this.objLuotkham.TrangthaiNoitru <= 0)
							{
								this.cmdUnlock.Visible = true;
								this.cmdUnlock.Enabled = true;
							}
							DataRow dataRow = (from p in globalVariables.gv_dtDmucNhanvien.AsEnumerable()
							where p[DmucNhanvien.Columns.UserName].Equals(this.objLuotkham.NguoiKetthuc)
							select p).FirstOrDefault<DataRow>();
							string text = this.objLuotkham.NguoiKetthuc;
							if (dataRow != null)
							{
								text = Utility.sDbnull(dataRow["ten_nhanvien"], "");
							}
							if (!this.cmdUnlock.Enabled)
							{
								this.toolTip1.SetToolTip(this.cmdUnlock, string.Concat(new string[]
								{
									"Bạn không có quyền mở khóa Bệnh nhân này. Đề nghị liên hệ ",
									text,
									"(",
									this.objLuotkham.NguoiKetthuc,
									" - Là người khóa BN này) để được họ mở khóa. Hoặc liên hệ Quản trị hệ thống"
								}));
							}
							else
							{
								this.toolTip1.SetToolTip(this.cmdUnlock, "Nhấn vào đây để mở khóa cho bệnh nhân đang chọn(Phím tắt Ctrl+U). Điều kiện là chỉ mở khóa đối với đối tượng Dịch vụ. Muốn mở khóa đối tượng BHYT thì cần liên lạc với bộ phận thanh toán hủy in phôi BHYT");
							}
							if (this.objLuotkham.TrangthaiNoitru == 0 && this.txtHuongdieutri.myCode.ToUpper() == THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_MAHUONGDIEUTRI_CHUYENVIEN", false).ToUpper())
							{
								this.cmdChuyenVien_Click(this.cmdChuyenVien, new EventArgs());
							}
						}
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá lưu thông tin ", "Thông báo lỗi", MessageBoxIcon.Hand);
					}
					this.ModifyCommmands();
				}
			}
			catch (Exception ex)
			{
				this.log.Error(ex.ToString());
			}
		}

		// Token: 0x06001251 RID: 4689 RVA: 0x00239108 File Offset: 0x00237308
		private void nmrSongayDT_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return || e.KeyCode == Keys.Tab)
			{
				this.dtNgayNhapVien.Focus();
			}
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x00239144 File Offset: 0x00237344
		private void dtNgayNhapVien_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return || e.KeyCode == Keys.Tab)
			{
				this.txtKhoaNoiTru.Focus();
				this.txtKhoaNoiTru.SelectAll();
			}
		}

		// Token: 0x06001253 RID: 4691 RVA: 0x0023918B File Offset: 0x0023738B
		private void cmdTimKiemKhoaNoiTru_Click(object sender, EventArgs e)
		{
			this.TimKiemKhoaNoiTru();
		}

		// Token: 0x06001254 RID: 4692 RVA: 0x00239198 File Offset: 0x00237398
		private void chkKPL8_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkKPL8.Checked)
			{
				this.txtChongchidinhkhac.Enabled = true;
			}
			else
			{
				this.txtChongchidinhkhac.Enabled = false;
			}
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x002391D6 File Offset: 0x002373D6
		private void chkKL1_EnabledChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x002391D9 File Offset: 0x002373D9
		private void frm__OnActionSuccess()
		{
			this.UpdateGroup();
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x00239224 File Offset: 0x00237424
		private void UpdateGroup()
		{
			try
			{
				var source = from x in this.m_dtDanhsachbenhnhanthamkham.AsEnumerable()
				group x by x.Field("ma_doituong_kcb") into g
				select new
				{
					Key = g.Key,
					Count = g.Count<DataRow>()
				};
				if (source.Count() >= 2)
				{
					if (this.grdList.RootTable.Groups.Count <= 0)
					{
						GridEXColumn column = this.grdList.RootTable.Columns["ma_doituong_kcb"];
						GridEXGroup gridEXGroup = new GridEXGroup(column);
						gridEXGroup.GroupPrefix = "Nhóm đối tượng KCB: ";
						this.grdList.RootTable.Groups.Add(gridEXGroup);
					}
				}
				else
				{
					GridEXColumn column = this.grdList.RootTable.Columns["ma_doituong_kcb"];
					GridEXGroup gridEXGroup = new GridEXGroup(column);
					this.grdList.RootTable.Groups.Clear();
				}
				this.grdList.UpdateData();
				this.grdList.Refresh();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x00239384 File Offset: 0x00237584
		private void cmdNewPatient_Click(object sender, EventArgs e)
		{
			try
			{
				frm_KCB_DANGKY frm_KCB_DANGKY = new frm_KCB_DANGKY(this.Args);
				frm_KCB_DANGKY.MEnAction = action.Insert;
				frm_KCB_DANGKY.m_dtPatient = this.m_dtDanhsachbenhnhanthamkham;
				this.myTrace.FunctionID = globalVariables.FunctionID;
				this.myTrace.FunctionName = globalVariables.FunctionName;
				frm_KCB_DANGKY.myTrace = this.myTrace;
				frm_KCB_DANGKY.grdList = this.grdList;
				frm_KCB_DANGKY.ShowDialog();
				if (!frm_KCB_DANGKY.MBlnCancel)
				{
					this.UpdateGroup();
					this.grdList_DoubleClick(sender, e);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x00239428 File Offset: 0x00237628
		private void txtCannang_Leave(object sender, EventArgs e)
		{
			if (Utility.DecimaltoDbnull(this.txtChieucao.Text, 0) > 0m && Utility.DecimaltoDbnull(this.txtChieucao.Text, 0) > 0m)
			{
				this.txtibm.Text = Utility.sDbnull((Utility.DecimaltoDbnull(this.txtCannang.Text, 0) / (Utility.DecimaltoDbnull(this.txtChieucao.Text, 0) / 100m * (Utility.DecimaltoDbnull(this.txtChieucao.Text, 0) / 100m))).ToString("N"));
			}
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x0023950C File Offset: 0x0023770C
		private void txtChieucao_Leave(object sender, EventArgs e)
		{
			if (Utility.DecimaltoDbnull(this.txtChieucao.Text, 0) > 0m && Utility.DecimaltoDbnull(this.txtChieucao.Text, 0) > 0m)
			{
				this.txtibm.Text = Utility.sDbnull((Utility.DecimaltoDbnull(this.txtCannang.Text, 0) / (Utility.DecimaltoDbnull(this.txtChieucao.Text, 0) / 100m * (Utility.DecimaltoDbnull(this.txtChieucao.Text, 0) / 100m))).ToString("N"));
			}
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x002395F0 File Offset: 0x002377F0
		private void chkKPL9_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkKPL9.Checked)
			{
				this.txtChongchidinhkhac.Enabled = true;
			}
			else
			{
				this.txtChongchidinhkhac.Enabled = false;
			}
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x00239630 File Offset: 0x00237830
		private void chkKPL10_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkKPL10.Checked)
			{
				this.txtketquahbsag.Enabled = true;
			}
			else
			{
				this.txtketquahbsag.Enabled = false;
			}
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x00239670 File Offset: 0x00237870
		private void chkKPL11_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkKPL11.Checked)
			{
				this.txtlydosangloc.Enabled = true;
			}
			else
			{
				this.txtlydosangloc.Enabled = false;
			}
		}

		// Token: 0x04001E02 RID: 7682
		private KCB_THAMKHAM _KCB_THAMKHAM = new KCB_THAMKHAM();

		// Token: 0x04001E03 RID: 7683
		private KCB_KEDONTHUOC _KCB_KEDONTHUOC = new KCB_KEDONTHUOC();

		// Token: 0x04001E04 RID: 7684
		private KCB_CHIDINH_CANLAMSANG _KCB_CHIDINH_CANLAMSANG = new KCB_CHIDINH_CANLAMSANG();

		// Token: 0x04001E05 RID: 7685
		private DMUC_CHUNG _DMUC_CHUNG = new DMUC_CHUNG();

		// Token: 0x04001E06 RID: 7686
		private readonly string FileName = string.Format("{0}/{1}", Application.StartupPath, "SplitterDistanceThamKham.txt");

		// Token: 0x04001E07 RID: 7687
		private readonly MoneyByLetter MoneyByLetter = new MoneyByLetter();

		// Token: 0x04001E08 RID: 7688
		private readonly Logger log;

		// Token: 0x04001E09 RID: 7689
		private readonly AutoCompleteStringCollection namesCollection = new AutoCompleteStringCollection();

		// Token: 0x04001E0A RID: 7690
		private readonly AutoCompleteStringCollection namesCollectionBenhChinh = new AutoCompleteStringCollection();

		// Token: 0x04001E0B RID: 7691
		private readonly AutoCompleteStringCollection namesCollectionBenhPhu = new AutoCompleteStringCollection();

		// Token: 0x04001E0C RID: 7692
		private readonly AutoCompleteStringCollection namesCollectionKetLuan = new AutoCompleteStringCollection();

		// Token: 0x04001E0D RID: 7693
		private readonly AutoCompleteStringCollection namesCollection_m_strMaLuotkham = new AutoCompleteStringCollection();

		// Token: 0x04001E0E RID: 7694
		private readonly string strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\DefaultPrinter_PhieuHoaSinh.txt";

		// Token: 0x04001E0F RID: 7695
		private bool AllowTextChanged;

		// Token: 0x04001E10 RID: 7696
		private bool _buttonClick = false;

		// Token: 0x04001E11 RID: 7697
		private int Distance = 488;

		// Token: 0x04001E12 RID: 7698
		private int Exam_ID = -1;

		// Token: 0x04001E13 RID: 7699
		public KcbLuotkham objLuotkham = null;

		// Token: 0x04001E14 RID: 7700
		public KcbDanhsachBenhnhan objBenhnhan = null;

		// Token: 0x04001E15 RID: 7701
		private KcbDangkyKcb objkcbdangky = null;

		// Token: 0x04001E16 RID: 7702
		private bool Selected;

		// Token: 0x04001E17 RID: 7703
		private string TEN_BENHPHU = "";

		// Token: 0x04001E18 RID: 7704
		private bool hasMorethanOne = true;

		// Token: 0x04001E19 RID: 7705
		private string _rowFilter = "1=1";

		// Token: 0x04001E1A RID: 7706
		private bool b_Hasloaded;

		// Token: 0x04001E1B RID: 7707
		private DataSet ds = new DataSet();

		// Token: 0x04001E1C RID: 7708
		private DataTable dt_ICD = new DataTable();

		// Token: 0x04001E1D RID: 7709
		private bool hasLoaded;

		// Token: 0x04001E1E RID: 7710
		private DataTable m_dtVTTH = new DataTable();

		// Token: 0x04001E1F RID: 7711
		private DataTable m_dtDoctorAssign;

		// Token: 0x04001E20 RID: 7712
		private DataTable m_dtKhoaNoiTru = new DataTable();

		// Token: 0x04001E21 RID: 7713
		private DataTable m_dtChitietDonthuoc = new DataTable();

		// Token: 0x04001E22 RID: 7714
		private DataTable m_dtDonthuocChitiet_View = new DataTable();

		// Token: 0x04001E23 RID: 7715
		private DataTable m_dtVTTHChitiet_View = new DataTable();

		// Token: 0x04001E24 RID: 7716
		private DataTable m_dtReport = new DataTable();

		// Token: 0x04001E25 RID: 7717
		private DataTable m_hdt = new DataTable();

		// Token: 0x04001E26 RID: 7718
		private DataTable m_kl;

		// Token: 0x04001E27 RID: 7719
		private string m_strDefaultLazerPrinterName = "";

		// Token: 0x04001E28 RID: 7720
		private string m_strMaLuotkham = "";

		// Token: 0x04001E29 RID: 7721
		private DataTable m_dtDanhsachbenhnhanthamkham = new DataTable();

		// Token: 0x04001E2A RID: 7722
		private frm_DanhSachKham objSoKham;

		// Token: 0x04001E2B RID: 7723
		private GridEXRow row_Selected;

		// Token: 0x04001E2C RID: 7724
		private bool trieuchung;

		// Token: 0x04001E2D RID: 7725
		private List<string> lstVisibleColumns = new List<string>();

		// Token: 0x04001E2E RID: 7726
		private List<string> lstResultColumns = new List<string>
		{
			"ten_chitietdichvu",
			"ketqua_cls",
			"binhthuong_nam",
			"binhthuong_nu"
		};

		// Token: 0x04001E2F RID: 7727
		private List<string> lstKQKhongchitietColumns = new List<string>
		{
			"Ket_qua",
			"bt_nam",
			"bt_nu"
		};

		// Token: 0x04001E30 RID: 7728
		private List<string> lstKQCochitietColumns = new List<string>
		{
			"ten_chitietdichvu",
			"Ket_qua",
			"bt_nam",
			"bt_nu"
		};

		// Token: 0x04001E31 RID: 7729
		private string Args = "ALL";

		// Token: 0x04001E32 RID: 7730
		private string kieukham = "ALL";

		// Token: 0x04001E33 RID: 7731
		private DataTable m_dtCongtiem = new DataTable();

		// Token: 0x04001E34 RID: 7732
		private KcbDonthuocChitiet objChitiet = null;

		// Token: 0x04001E35 RID: 7733
		private string code1 = "";

		// Token: 0x04001E36 RID: 7734
		private string code2 = "";

		// Token: 0x04001E37 RID: 7735
		private string code3 = "";

		// Token: 0x04001E38 RID: 7736
		private string code4 = "";

		// Token: 0x04001E39 RID: 7737
		private KcbChandoanKetluan _kcbChandoanKetluan = null;

		// Token: 0x04001E3A RID: 7738
		private bool isRoom = false;

		// Token: 0x04001E3B RID: 7739
		private bool isNhapVien = false;
	}
}
