using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using Microsoft.VisualBasic;
using NLog;
using SubSonic;
using VMS.API.Binding;
using VMS.API.Binding.CheckCard;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.Classess;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.Forms.Dungchung;
using VNS.HIS.UI.Forms.NGOAITRU;
using VNS.HIS.UI.THANHTOAN;
using VNS.Libs;
using VNS.Libs.AppType;
using VNS.Libs.AppUI;
using VNS.Properties;
using VNS.UCs;
using VNS.UI.QMS;

namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000F3 RID: 243
	public partial class frm_KCB_DANGKY : Form
	{
		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060017A6 RID: 6054 RVA: 0x002E73C4 File Offset: 0x002E55C4
		// (remove) Token: 0x060017A7 RID: 6055 RVA: 0x002E7400 File Offset: 0x002E5600
		public event frm_KCB_DANGKY.OnActionSuccess _OnActionSuccess;

		// Token: 0x060017A8 RID: 6056 RVA: 0x002E743C File Offset: 0x002E563C
		public frm_KCB_DANGKY(string args)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			try
			{
				this.Args = args;
				this.txtTEN_BN.CharacterCasing = ((globalVariables.CHARACTERCASING == 0) ? CharacterCasing.Normal : CharacterCasing.Upper);
				this.dtCreateDate.Value = globalVariables.SysDate;
				this.dtInsFromDate.Value = new DateTime(globalVariables.SysDate.Year, 1, 1);
				this.dtInsToDate.Value = new DateTime(globalVariables.SysDate.Year, 12, 31);
				this.log = LogManager.GetLogger(base.Name);
				this.InitEvents();
				this.CauHinhQms();
				this.CauHinhKCB();
				if (this.Args.Split(new char[]
				{
					'-'
				})[0].ToUpper().Equals("MAU"))
				{
					this.txtSoBA.Visible = (this.txtSoBATCQG.Visible = false);
					this.lblsobenhan.Text = "Loại mẫu:";
					this.txtdoituongmau.Visible = true;
					this.txtdoituongmau.BringToFront();
				}
				if (this.Args.Split(new char[]
				{
					'-'
				})[0].ToUpper().Equals("KTC"))
				{
					this.txtSoBA.Visible = (this.txtdoituongmau.Visible = false);
					this.lblsobenhan.Text = "Số BATC:";
					this.txtSoBATCQG.Visible = true;
					this.txtSoBATCQG.BringToFront();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060017A9 RID: 6057 RVA: 0x002E7788 File Offset: 0x002E5988
		private void InitEvents()
		{
			base.FormClosing += this.frm_KCB_DANGKY_FormClosing;
			base.Load += this.frm_KCB_DANGKY_Load;
			base.KeyDown += this.frm_KCB_DANGKY_KeyDown;
			this.txtMaBN.KeyDown += this.txtMaBN_KeyDown;
			this.txtMaLankham.KeyDown += this.txtMaLankham_KeyDown;
			this.txtMaLankham.TextChanged += this.txtMaLankham_TextChanged;
			this.dtpBOD.TextChanged += this.dtpBOD_TextChanged;
			this.txtMaDtuong_BHYT.KeyDown += this.txtMaDtuong_BHYT_KeyDown;
			this.txtMaDtuong_BHYT.TextChanged += this.txtMaDtuong_BHYT_TextChanged;
			this.txtMaDtuong_BHYT.LostFocus += this.txtMaQuyenloi_BHYT_LostFocus;
			this.txtMaQuyenloi_BHYT.KeyDown += this.txtMaQuyenloi_BHYT_KeyDown;
			this.txtMaQuyenloi_BHYT.TextChanged += this.txtMaQuyenloi_BHYT_TextChanged;
			this.txtMaQuyenloi_BHYT.PreviewKeyDown += this.txtMaQuyenloi_BHYT_PreviewKeyDown;
			this.txtMaQuyenloi_BHYT.KeyPress += this.txtMaQuyenloi_BHYT_KeyPress;
			this.txtMaQuyenloi_BHYT.LostFocus += this.txtMaQuyenloi_BHYT_LostFocus;
			this.txtNoiphattheBHYT.TextChanged += this.txtNoiphattheBHYT_TextChanged;
			this.txtNoiphattheBHYT.KeyDown += this.txtNoiphattheBHYT_KeyDown;
			this.txtOthu4.KeyDown += this.txtOthu4_KeyDown;
			this.txtOthu4.TextChanged += this.txtOthu4_TextChanged;
			this.txtOthu5.KeyDown += this.txtOthu5_KeyDown;
			this.txtOthu5.TextChanged += this.txtOthu5_TextChanged;
			this.txtOthu6.TextChanged += this.txtOthu6_TextChanged;
			this.txtOthu6.KeyDown += this.txtOthu6_KeyDown;
			this.txtOthu6.LostFocus += this._LostFocus;
			this.txtNoiDKKCBBD.LostFocus += this.txtNoiDKKCBBD_LostFocus;
			this.txtNoiDKKCBBD.KeyDown += this.txtNoiDKKCBBD_KeyDown;
			this.txtNoiDKKCBBD.TextChanged += this.txtNoiDKKCBBD_TextChanged;
			this.txtQRCode.LostFocus += this.txtQRCode_LostFocus;
			this.txtQRCode.TextChanged += this.txtQRCode_TextChanged;
			this.txtNoiDongtrusoKCBBD.TextChanged += this.txtNoiDongtrusoKCBBD_TextChanged;
			this.txtNoiDongtrusoKCBBD.KeyDown += this.txtNoiDongtrusoKCBBD_KeyDown;
			this.txtTEN_BN.TextChanged += this.txtTEN_BN_TextChanged;
			this.txtTEN_BN.LostFocus += this.txtTEN_BN_LostFocus;
			this.txtNguoiLienhe.LostFocus += this.txtNguoiLienhe_LostFocus;
			this.txtCMT.KeyDown += this.txtCMT_KeyDown;
			this.chkTraiTuyen.CheckedChanged += this.chkTraiTuyen_CheckedChanged;
			this.txtKieuKham._OnSelectionChanged += this.txtKieuKham__OnSelectionChanged;
			this.cboPatientSex.SelectedIndex = 0;
			this.txtPhongkham._OnSelectionChanged += this.txtPhongkham__OnSelectionChanged;
			this.cmdConfig.Click += this.cmdConfig_Click;
			this.cmdThemMoiBN.Click += this.cmdThemMoiBN_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			this.lnkRestoreIgnoreQMS.LinkClicked += this.lnkRestoreIgnoreQMS_LinkClicked;
			this.cmdStart.Click += this.cmdStart_Click;
			this.cmdStop.Click += this.cmdStop_Click;
			this.cmdGoiSoKham.Click += this.cmdGoiSoKham_Click;
			this.cmdXoaSoKham.Click += this.cmdXoaSoKham_Click;
			this.lnkThem.LinkClicked += this.lnkThem_LinkClicked;
			this.txtTuoi.TextChanged += this.txtTuoi_TextChanged;
			this.txtTuoi.KeyDown += this.txtTuoi_KeyDown;
			this.grdRegExam.ColumnButtonClick += this.grdRegExam_ColumnButtonClick;
			this.grdRegExam.SelectionChanged += this.grdRegExam_SelectionChanged;
			this.txtTuoi.LostFocus += this.txtTuoi_LostFocus;
			this.txtSoQMS.TextChanged += this.txtSoQMS_TextChanged;
			this.chkTudongthemmoi.CheckedChanged += this.chkTudongthemmoi_CheckedChanged;
			this.cmdQMSProperty.Click += this.cmdQMSProperty_Click;
			this.cmdThanhToanKham.Click += this.cmdThanhToanKham_Click;
			this.cmdXoaKham.Click += this.cmdXoaKham_Click;
			this.cmdInPhieuKham.Click += this.cmdInPhieuKham_Click;
			this.txtExamtypeCode._OnSelectionChanged += this.txtExamtypeCode__OnSelectionChanged;
			this.txtPhongkham._OnEnterMe += this.txtPhongkham__OnEnterMe;
			this.txtKieuKham._OnEnterMe += this.txtKieuKham__OnEnterMe;
			this.cboKieuKham.ValueChanged += this.cboKieuKham_ValueChanged;
			this.chkChuyenVien.CheckedChanged += this.chkChuyenVien_CheckedChanged;
			this.cboDoituongKCB.SelectedIndexChanged += this.cboDoituongKCB_SelectedIndexChanged;
			this.cmdInBienlai.Click += this.cmdInlaihoadon_Click;
			this.cmdInhoadon.Click += this.cmdInhoadon_Click;
			this.txtTrieuChungBD._OnShowData += this.txtTrieuChungBD__OnShowData;
			this.txtDantoc._OnShowData += this.txtDantoc__OnShowData;
			this.txtNgheNghiep._OnShowData += this.txtNgheNghiep__OnShowData;
			this.txtLoaiBN._OnShowData += this.txtLoaiBN__OnShowData;
			this.txtLoaiBN._OnSaveAs += this.txtLoaiBN__OnSaveAs;
			this.txtMaDTsinhsong._OnEnterMe += this.txtMaDTsinhsong__OnEnterMe;
			this.cmdGetBV.Click += this.cmdGetBV_Click;
			this.cmdThemmoiDiachinh.Click += this.cmdThemmoiDiachinh_Click;
			this.chkLaysokham.CheckedChanged += this.chkLaysokham_CheckedChanged;
			this.cmdRestore.Click += this.cmdRestore_Click;
			this.txtLoaikham._OnShowData += this.txtLoaikham__OnShowData;
			this.mnuBOD.Click += this.mnuBOD_Click;
			this.txtMaLankham.LostFocus += this.txtMaLankham_LostFocus;
			this.txtSoBA.KeyDown += this.txtSoBA_KeyDown;
			this.txtSoBATCQG.KeyDown += this.txtSoBATCQG_KeyDown;
		}

		// Token: 0x060017AA RID: 6058 RVA: 0x002E7F2C File Offset: 0x002E612C
		private void txtSoBA_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && Utility.DoTrim(this.txtSoBA.Text) != "")
			{
				KcbBenhAn kcbBenhAn = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.SoBenhAn).IsEqualTo(this.txtSoBA.Text).ExecuteSingle<KcbBenhAn>();
				if (kcbBenhAn != null)
				{
					this.txtMaLankham.Text = kcbBenhAn.MaLuotkham;
					this.txtMaLankham_KeyDown(this.txtMaLankham, e);
				}
			}
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x002E7FC4 File Offset: 0x002E61C4
		private void txtMaLankham_LostFocus(object sender, EventArgs e)
		{
			if (Utility.DoTrim(this.txtMaLankham.Text).Length >= 8 && Utility.DoTrim(this.txtMaLankham.Text) != this.m_strMaluotkham)
			{
				KcbLuotkham kcbLuotkham = ReadOnlyRecord<KcbLuotkham>.FetchByID(Utility.DoTrim(this.txtMaLankham.Text));
				if (kcbLuotkham != null)
				{
					this.txtMaLankham_KeyDown(sender, new KeyEventArgs(Keys.Return));
				}
				else
				{
					int num = 0;
					StoredProcedure storedProcedure = SPs.KcbKiemtraMalankhamNhaptay(globalVariables.UserName, new byte?(0), this.m_strMaluotkham, Utility.DoTrim(this.txtMaLankham.Text), new int?(num));
					storedProcedure.Execute();
					num = Utility.Int32Dbnull(storedProcedure.OutputValues[0], -1);
					if (num != 0)
					{
						Utility.ShowMsg(string.Format("Mã lượt khám bạn vừa nhập {0} không có trong danh mục hoặc đang được sử dụng bởi người dùng khác. Hãy nhấn OK để hệ thống tự động sinh mã lần khám mới nhất", Utility.DoTrim(this.txtMaLankham.Text)));
						this.SinhMaLanKham();
						this.txtMaLankham.SelectAll();
						this.txtMaLankham.Focus();
					}
					else
					{
						this.m_strMaluotkham = Utility.DoTrim(this.txtMaLankham.Text);
					}
				}
			}
		}

		// Token: 0x060017AC RID: 6060 RVA: 0x002E80FC File Offset: 0x002E62FC
		private void txtMaLankham_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x002E8100 File Offset: 0x002E6300
		private void mnuBOD_Click(object sender, EventArgs e)
		{
			this.dtpBOD.CustomFormat = (this.mnuBOD.Checked ? "dd/MM/yyyy HH:mm" : "yyyy");
			this.txtTuoi.Enabled = (this.dtpBOD.CustomFormat == "yyyy");
			this.lblLoaituoi.Visible = (this.dtpBOD.CustomFormat != "yyyy");
			this.dtpBOD_TextChanged(this.dtpBOD, e);
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x002E8184 File Offset: 0x002E6384
		private void txtLoaikham__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLoaikham.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtLoaikham.myCode;
				this.txtLoaikham.Init();
				this.txtLoaikham.SetCode(myCode);
				this.txtLoaikham.Focus();
			}
		}

		// Token: 0x060017AF RID: 6063 RVA: 0x002E81E8 File Offset: 0x002E63E8
		private void cmdRestore_Click(object sender, EventArgs e)
		{
			frm_SoKham_GoiLai frm_SoKham_GoiLai = new frm_SoKham_GoiLai();
			frm_SoKham_GoiLai._OnActiveQMS += this.frm__OnActiveQMS;
			frm_SoKham_GoiLai.ShowDialog();
		}

		// Token: 0x060017B0 RID: 6064 RVA: 0x002E8216 File Offset: 0x002E6416
		private void chkLaysokham_CheckedChanged(object sender, EventArgs e)
		{
			this.txtSoKcb.Enabled = (this.chkLaysokham.Enabled && this.chkLaysokham.Checked);
		}

		// Token: 0x060017B1 RID: 6065 RVA: 0x002E8244 File Offset: 0x002E6444
		private void cmdThemmoiDiachinh_Click(object sender, EventArgs e)
		{
			frm_themmoi_diachinh_new frm_themmoi_diachinh_new = new frm_themmoi_diachinh_new();
			frm_themmoi_diachinh_new.ShowDialog();
			if (frm_themmoi_diachinh_new.m_blnHasChanged)
			{
				this.AddAutoCompleteDiaChi();
			}
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x002E8278 File Offset: 0x002E6478
		private void dtpBOD_TextChanged(object sender, EventArgs e)
		{
			this._allowAgeChanged = false;
			long num = DateAndTime.DateDiff(DateInterval.WeekOfYear, this.dtpBOD.Value, this.dtCreateDate.Value, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
			long num2 = DateAndTime.DateDiff(DateInterval.Month, this.dtpBOD.Value, this.dtCreateDate.Value, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
			long num3 = DateAndTime.DateDiff(DateInterval.Year, this.dtpBOD.Value, this.dtCreateDate.Value, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
			int num4 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHTUOI_THEOTUAN", "6", false));
			int num5 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHTUOI_THEOTHANG", "17", false));
			int num6 = (int)((num2 <= (long)num4) ? num : ((num2 <= (long)num5) ? num2 : num3));
			string content = (num2 <= (long)num4) ? "Tuần" : ((num2 <= (long)num5) ? "Tháng" : "");
			if (this.dtpBOD.CustomFormat == "yyyy")
			{
				num6 = (int)num3;
			}
			this.txtTuoi.Text = num6.ToString();
			UIAction.SetText(this.lblLoaituoi, content);
			this._allowAgeChanged = true;
		}

		// Token: 0x060017B3 RID: 6067 RVA: 0x002E839C File Offset: 0x002E659C
		private void chkGiayBHYT_CheckedChanged(object sender, EventArgs e)
		{
			this.lbldu5nam.Visible = (this.dtpNgaydu5nam.Visible = false);
			this.TinhPtramBhyt();
			if (this.chkGiayBHYT.Checked)
			{
				this.chkTraiTuyen.Checked = false;
				this.lbldu5nam.Visible = (this.dtpNgaydu5nam.Visible = true);
				this.dtpNgaydu5nam.Value = globalVariables.SysDate;
			}
			else
			{
				this.lbldu5nam.Visible = (this.dtpNgaydu5nam.Visible = false);
			}
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x002E843C File Offset: 0x002E663C
		private void txtMaDTsinhsong__OnEnterMe()
		{
			if (this.txtMaDTsinhsong.myCode != "-1")
			{
				if (this.chkTraiTuyen.Checked)
				{
					this.chkTraiTuyen.Checked = false;
					this.lblTuyenBHYT.Text = (this.chkTraiTuyen.Checked ? "TRÁI TUYẾN" : "ĐÚNG TUYẾN");
				}
			}
			this.TinhPtramBhyt();
		}

		// Token: 0x060017B5 RID: 6069 RVA: 0x002E84B8 File Offset: 0x002E66B8
		private void txtLoaiBN__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtLoaiBN.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLoaiBN.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtLoaiBN.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtLoaiBN.myCode;
					this.txtLoaiBN.Init();
					this.txtLoaiBN.SetCode(myCode);
					this.txtLoaiBN.Focus();
				}
			}
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x002E8554 File Offset: 0x002E6754
		private void txtLoaiBN__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLoaiBN.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtLoaiBN.myCode;
				this.txtLoaiBN.Init();
				this.txtLoaiBN.SetCode(myCode);
				this.txtLoaiBN.Focus();
			}
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x002E85B8 File Offset: 0x002E67B8
		private void cmdGetBV_Click(object sender, EventArgs e)
		{
			frm_danhsachbenhvien frm_danhsachbenhvien = new frm_danhsachbenhvien();
			if (frm_danhsachbenhvien.ShowDialog() == DialogResult.OK)
			{
				this.txtNoichuyenden.SetId(frm_danhsachbenhvien.idBenhvien);
			}
		}

		// Token: 0x060017B8 RID: 6072 RVA: 0x002E85F8 File Offset: 0x002E67F8
		private void txtNgheNghiep__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtNgheNghiep.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtNgheNghiep.myCode;
				this.txtNgheNghiep.Init();
				this.txtNgheNghiep.SetCode(myCode);
				this.txtNgheNghiep.Focus();
			}
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x002E865C File Offset: 0x002E685C
		private void txtDantoc__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtDantoc.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtDantoc.myCode;
				this.txtDantoc.Init();
				this.txtDantoc.SetCode(myCode);
				this.txtDantoc.Focus();
			}
		}

		// Token: 0x060017BA RID: 6074 RVA: 0x002E86C0 File Offset: 0x002E68C0
		private void txtTrieuChungBD__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtTrieuChungBD.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtTrieuChungBD.myCode;
				this.txtTrieuChungBD.Init();
				this.txtTrieuChungBD.SetCode(myCode);
				this.txtTrieuChungBD.Focus();
			}
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x002E8724 File Offset: 0x002E6924
		private void txtExamtypeCode__OnSelectionChanged()
		{
			this.cboKieuKham.Text = this.txtMyNameEdit.Text;
			this.cboKieuKham.Value = this.txtExamtypeCode.MyID;
			this.txtKieuKham.Text = this.cboKieuKham.Text;
			this.txtIDKieuKham.Text = Utility.sDbnull(this.txtExamtypeCode.MyID);
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x002E8794 File Offset: 0x002E6994
		private void cmdInhoadon_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdRegExam))
				{
					int paymentId = Utility.Int32Dbnull(this.grdRegExam.CurrentRow.Cells[KcbDangkyKcb.Columns.IdThanhtoan].Value);
					this.InHoadon(paymentId);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x002E87FC File Offset: 0x002E69FC
		private void cboDoituongKCB_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.AllowTextChanged)
				{
					this._maDoituongKcb = Utility.sDbnull(this.cboDoituongKCB.SelectedValue);
					this._objDoituongKcb = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(this._maDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
					this.ChangeObjectRegion();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x002E8884 File Offset: 0x002E6A84
		private void chkChuyenVien_CheckedChanged(object sender, EventArgs e)
		{
			this.txtNoichuyenden.Enabled = this.chkChuyenVien.Checked;
			this.cmdGetBV.Enabled = this.chkChuyenVien.Checked;
			this.lblChandoantuyenduoi.Visible = (this.txtchandoantuyenduoi.Visible = this.chkChuyenVien.Checked);
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x002E88E8 File Offset: 0x002E6AE8
		private void cboKieuKham_ValueChanged(object sender, EventArgs e)
		{
			try
			{
				if (!this.AutoLoad && this.cboKieuKham.SelectedIndex != -1)
				{
					int num = Utility.Int32Dbnull(this.cboKieuKham.Value);
					DmucDichvukcb dmucDichvukcb = ReadOnlyRecord<DmucDichvukcb>.FetchByID(Utility.Int32Dbnull(this.cboKieuKham.Value));
					this._objDoituongKcb = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(this._maDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
					DmucKhoaphong dmucKhoaphong = new Select().From(DmucKhoaphong.Schema).Where(DmucKhoaphong.MaKhoaphongColumn).IsEqualTo(globalVariables.MA_KHOA_THIEN).ExecuteSingle<DmucKhoaphong>();
					if (dmucDichvukcb != null)
					{
						this.txtKieuKham.SetId(dmucDichvukcb.IdKieukham);
						this.txtIDPkham.Text = Utility.sDbnull(dmucDichvukcb.IdPhongkham);
						this.cboKieuKham.Text = Utility.sDbnull(dmucDichvukcb.TenDichvukcb);
					}
					else
					{
						this.txtKieuKham.SetId(-1);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x002E8A44 File Offset: 0x002E6C44
		private void txtPhongkham__OnEnterMe()
		{
			this.AutoLoad = true;
			this.AutoLoadKieuKham();
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x002E8A55 File Offset: 0x002E6C55
		private void txtKieuKham__OnEnterMe()
		{
			this.AutoLoad = true;
			this.AutoLoadKieuKham();
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x002E8A68 File Offset: 0x002E6C68
		private void cmdInlaihoadon_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdRegExam))
				{
					int payment_ID = Utility.Int32Dbnull(this.grdRegExam.CurrentRow.Cells[KcbDangkyKcb.Columns.IdThanhtoan].Value);
					new INPHIEU_THANHTOAN_NGOAITRU().InBienlai(false, payment_ID, this._objLuotkham);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x002E8AF0 File Offset: 0x002E6CF0
		private bool IsValidDataDelete()
		{
			bool result;
			if (this.grdRegExam.CurrentRow == null)
			{
				result = false;
			}
			else
			{
				int keyValue = Utility.Int32Dbnull(this.grdRegExam.CurrentRow.Cells[KcbDangkyKcb.Columns.IdKham].Value, -1);
				string val = Utility.sDbnull(this.txtMaLankham.Text, "");
				int num = Utility.Int32Dbnull(this.txtMaBN.Text, -1);
				KcbDangkyKcb kcbDangkyKcb = ReadOnlyRecord<KcbDangkyKcb>.FetchByID(keyValue);
				if (Utility.Int32Dbnull(kcbDangkyKcb.TrangthaiThanhtoan, 0) > 0)
				{
					Utility.ShowMsg("Đăng ký khám đang chọn đã thanh toán, Bạn không thể xóa", "Thông báo");
					this.grdRegExam.Focus();
					result = false;
				}
				else
				{
					SqlQuery sqlQuery = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.MaLuotkham).IsEqualTo(val).And(KcbDangkyKcb.Columns.IdBenhnhan).IsEqualTo(num);
					if (sqlQuery.GetRecordCount() >= 2)
					{
						if (Utility.DecimaltoDbnull(kcbDangkyKcb.TyleTt, 100) == 100m)
						{
							Utility.ShowMsg("Bạn không thể xóa dịch vụ đăng ký lần 1 trước được. Mời bạn xóa dịch vụ đăng ký lần 2,3 trước", "Thông báo");
							this.grdRegExam.Focus();
							return false;
						}
					}
					if (kcbDangkyKcb.IdKham <= 0L)
					{
						result = true;
					}
					else
					{
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_XOATHONGTINLANKHAM_FULL", "0", false) == "1")
						{
							SqlQuery sqlQuery2 = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdKham).IsEqualTo(kcbDangkyKcb.IdKham).And(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1);
							if (sqlQuery2.GetRecordCount() > 0)
							{
								Utility.ShowMsg("Đăng ký khám đang chọn đã được bác sĩ chỉ định CLS và đã được thanh toán. Yêu cầu Hủy thanh toán các chỉ định CLS trước khi hủy phòng khám", "Thông báo");
								this.grdRegExam.Focus();
								return false;
							}
							SqlQuery sqlQuery3 = new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdKham).IsEqualTo(kcbDangkyKcb.IdKham).And(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1);
							if (sqlQuery3.GetRecordCount() > 0)
							{
								Utility.ShowMsg("Đăng ký khám đang chọn đã được bác sĩ kê đơn thuốc và đã được thanh toán. Yêu cầu hủy thanh toán đơn thuốc trước khi hủy phòng khám", "Thông báo");
								this.grdRegExam.Focus();
								return false;
							}
						}
						else
						{
							SqlQuery sqlQuery2 = new Select().From(KcbChidinhcl.Schema).Where(KcbChidinhcl.Columns.IdKham).IsEqualTo(kcbDangkyKcb.IdKham);
							if (sqlQuery2.GetRecordCount() > 0)
							{
								Utility.ShowMsg("Đăng ký khám đang chọn đã được bác sĩ chỉ định CLS. Yêu cầu xóa chỉ định CLS trước khi hủy phòng khám", "Thông báo");
								this.grdRegExam.Focus();
								return false;
							}
							SqlQuery sqlQuery3 = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.Columns.IdKham).IsEqualTo(kcbDangkyKcb.IdKham);
							if (sqlQuery3.GetRecordCount() > 0)
							{
								Utility.ShowMsg("Đăng ký khám đang chọn đã được bác sĩ kê đơn thuốc. Yêu cầu xóa đơn thuốc trước khi hủy phòng khám", "Thông báo");
								this.grdRegExam.Focus();
								return false;
							}
						}
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x002E8E5C File Offset: 0x002E705C
		private void cmdXoaKham_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdRegExam))
			{
				if (this.IsValidDataDelete())
				{
					this.HuyThamKham();
				}
			}
		}

		// Token: 0x060017C5 RID: 6085 RVA: 0x002E8E90 File Offset: 0x002E7090
		private void cmdThanhToanKham_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdRegExam))
			{
				if (Utility.sDbnull(this.cmdThanhToanKham.Tag, "ABCD") == "TT")
				{
					this.Thanhtoan(true);
				}
				else
				{
					this.HuyThanhtoan();
				}
			}
		}

		// Token: 0x060017C6 RID: 6086 RVA: 0x002E8EE6 File Offset: 0x002E70E6
		private void chkTudongthemmoi_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._KCBProperties.Tudongthemmoi = this.chkTudongthemmoi.Checked;
			PropertyLib.SaveProperty(PropertyLib._KCBProperties);
		}

		// Token: 0x060017C7 RID: 6087 RVA: 0x002E8F0C File Offset: 0x002E710C
		private void cmdQMSProperty_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._HISQMSProperties);
			frm_Properties.ShowDialog();
			this.CauHinhQms();
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x002E8F34 File Offset: 0x002E7134
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._KCBProperties);
			frm_Properties.ShowDialog();
			this.CauHinhKCB();
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x002E8F5B File Offset: 0x002E715B
		private void txtPhongkham__OnSelectionChanged()
		{
			this.AutoLoadKieuKham();
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x002E8F65 File Offset: 0x002E7165
		private void txtKieuKham__OnSelectionChanged()
		{
			this.AutoLoadKieuKham();
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060017CB RID: 6091 RVA: 0x002E8F70 File Offset: 0x002E7170
		// (set) Token: 0x060017CC RID: 6092 RVA: 0x002E8F88 File Offset: 0x002E7188
		private string GetSoBHYT
		{
			get
			{
				return this.SoBHYT;
			}
			set
			{
				this.SoBHYT = value;
			}
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x002E8F92 File Offset: 0x002E7192
		private void txtTEN_BN_LostFocus(object sender, EventArgs e)
		{
			this.txtTEN_BN.Text = Utility.CapitalizeWords(this.txtTEN_BN.Text.Trim());
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x002E8FB6 File Offset: 0x002E71B6
		private void txtNguoiLienhe_LostFocus(object sender, EventArgs e)
		{
			this.txtNguoiLienhe.Text = Utility.CapitalizeWords(this.txtNguoiLienhe.Text.Trim());
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x002E8FDC File Offset: 0x002E71DC
		private void _LostFocus(object sender, EventArgs e)
		{
			if (!this.isAutoFinding)
			{
				if (!(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_KIEMTRA20KYTU_BHYT", "0", false) == "1"))
				{
					string text = string.Concat(new string[]
					{
						this.txtMaDtuong_BHYT.Text.Trim(),
						this.txtMaQuyenloi_BHYT.Text.Trim(),
						this.txtNoiphattheBHYT.Text.Trim(),
						this.txtOthu4.Text.Trim(),
						this.txtOthu5.Text.Trim(),
						this.txtOthu6.Text.Trim()
					});
					string text2 = this.txtNoiDongtrusoKCBBD.Text.Trim() + this.txtNoiDKKCBBD.Text.Trim();
					if (text.Length == 15 && text2.Length == 5)
					{
						this.FindPatientIDbyBhyt(text, text2);
					}
				}
			}
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x002E90F0 File Offset: 0x002E72F0
		private void txtNoiphattheBHYT_KeyDown(object sender, KeyEventArgs e)
		{
			this._hasjustpressBackKey = false;
			if (e.KeyCode != Keys.Return)
			{
				if (e.KeyCode == Keys.Back)
				{
					this._hasjustpressBackKey = true;
					if (this.txtNoiphattheBHYT.Text.Length <= 0)
					{
						this.txtMaQuyenloi_BHYT.Focus();
						this.txtMaQuyenloi_BHYT.Select(this.txtMaQuyenloi_BHYT.Text.Length, 0);
					}
				}
			}
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x002E9174 File Offset: 0x002E7374
		private void chkTraiTuyen_CheckedChanged(object sender, EventArgs e)
		{
			this.lblTuyenBHYT.Text = (this.chkTraiTuyen.Checked ? "TRÁI TUYẾN" : "ĐÚNG TUYẾN");
			this.TinhPtramBhyt();
			if (this.chkTraiTuyen.Checked)
			{
				this.chkGiayBHYT.Checked = false;
			}
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x002E91CE File Offset: 0x002E73CE
		private void txtMaQuyenloi_BHYT_LostFocus(object sender, EventArgs e)
		{
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x002E91D4 File Offset: 0x002E73D4
		private void txtNoiDKKCBBD_LostFocus(object sender, EventArgs e)
		{
			if (this.isAutobinding)
			{
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_KIEMTRA20KYTU_BHYT", "0", false) == "1")
				{
					string text = string.Concat(new string[]
					{
						this.txtMaDtuong_BHYT.Text.Trim(),
						this.txtMaQuyenloi_BHYT.Text.Trim(),
						this.txtNoiphattheBHYT.Text.Trim(),
						this.txtOthu4.Text.Trim(),
						this.txtOthu5.Text.Trim(),
						this.txtOthu6.Text.Trim()
					});
					string text2 = this.txtNoiDongtrusoKCBBD.Text.Trim() + this.txtNoiDKKCBBD.Text.Trim();
					if (text.Length == 15 && text2.Length == 5)
					{
						if (this.MEnAction != action.Update)
						{
							this.FindPatientIDbyBhyt(text, text2);
							this.isAutobinding = true;
						}
					}
				}
			}
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x002E92FF File Offset: 0x002E74FF
		private void txtMaQuyenloi_BHYT_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x002E9302 File Offset: 0x002E7502
		private void txtMaQuyenloi_BHYT_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
		{
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x002E9308 File Offset: 0x002E7508
		private void txtMaLankham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && Utility.DoTrim(this.txtMaLankham.Text) != "" && Utility.DoTrim(this.txtMaLankham.Text) != this.m_strMaluotkham)
			{
				this.txtNoiDKKCBBD.Clear();
				this.txtNoiphattheBHYT.Clear();
				this.isAutoFinding = true;
				string text;
				if (this.txtMaLankham.Text.Trim().Length < 8)
				{
					text = Utility.GetYY(globalVariables.SysDate) + Utility.FormatNumberToString(Utility.Int32Dbnull(this.txtMaLankham.Text, 0), "000000");
				}
				else
				{
					text = this.txtMaLankham.Text.Trim();
				}
				this.txtMaLankham.Text = text;
				this.ResetLuotkham();
				this.FindPatientIDbyMaLanKham(this.txtMaLankham.Text.Trim());
				this.isAutoFinding = false;
			}
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x002E9424 File Offset: 0x002E7624
		private void txtSoBATCQG_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && Utility.DoTrim(this.txtSoBATCQG.Text) != "")
			{
				this.txtNoiDKKCBBD.Clear();
				this.txtNoiphattheBHYT.Clear();
				this.isAutoFinding = true;
				this.ResetLuotkham();
				this.FindPatientIDbyMaBenhAnTc(this.txtSoBATCQG.Text.Trim());
				this.isAutoFinding = false;
			}
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x002E94A8 File Offset: 0x002E76A8
		private void FindPatientIDbyBhyt(string insuranceNum, string noidangky)
		{
			try
			{
				DataTable dataTable = SPs.KcbTimkiembenhnhantheomathebhyt(insuranceNum + noidangky).GetDataSet().Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					if (dataTable.Rows.Count == 1)
					{
						if (this.KT_20_Ky_Tu_BHYT(dataTable.Rows[0]["id_benhnhan"].ToString(), insuranceNum, noidangky))
						{
							this.AutoFindLastExamandFetchIntoControls(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan].ToString(), insuranceNum, noidangky);
						}
					}
					else
					{
						DataRow[] array = dataTable.Select(string.Concat(new string[]
						{
							KcbLuotkham.Columns.MatheBhyt,
							"='",
							insuranceNum,
							"' AND ",
							KcbLuotkham.Columns.NoiDongtrusoKcbbd,
							"= '",
							noidangky.Substring(0, 2),
							"' AND ",
							KcbLuotkham.Columns.MaKcbbd,
							"= '",
							noidangky.Substring(2, 3),
							"'"
						}));
						if (array.Length == 1)
						{
							if (this.KT_20_Ky_Tu_BHYT(dataTable.Rows[0]["id_benhnhan"].ToString(), insuranceNum, noidangky))
							{
								this.AutoFindLastExamandFetchIntoControls(array[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan].ToString(), insuranceNum, noidangky);
							}
						}
						else
						{
							this.isAutobinding = false;
							frm_CHON_BENHNHAN frm_CHON_BENHNHAN = new frm_CHON_BENHNHAN();
							frm_CHON_BENHNHAN.temdt = dataTable;
							frm_CHON_BENHNHAN.ShowDialog();
							if (!frm_CHON_BENHNHAN.mv_bCancel)
							{
								if (this.KT_20_Ky_Tu_BHYT(dataTable.Rows[0]["id_benhnhan"].ToString(), insuranceNum, noidangky))
								{
									this.AutoFindLastExamandFetchIntoControls(frm_CHON_BENHNHAN.Patient_ID, insuranceNum, noidangky);
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("FindPatient().Exception-->" + ex.Message);
			}
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x002E96E4 File Offset: 0x002E78E4
		private void FindPatientIDbyCMT(string CMT)
		{
			try
			{
				DataTable dataTable = SPs.KcbTimkiembenhnhantheosocmt(CMT).GetDataSet().Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					if (dataTable.Rows.Count == 1)
					{
						this.AutoFindLastExamandFetchIntoControls(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan].ToString(), string.Empty, string.Empty);
					}
					else
					{
						DataRow[] array = dataTable.Select(KcbDanhsachBenhnhan.Columns.Cmt + "='" + CMT + "'");
						if (array.Length == 1)
						{
							this.AutoFindLastExamandFetchIntoControls(array[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan].ToString(), string.Empty, string.Empty);
						}
						else
						{
							frm_CHON_BENHNHAN frm_CHON_BENHNHAN = new frm_CHON_BENHNHAN();
							frm_CHON_BENHNHAN.temdt = dataTable;
							frm_CHON_BENHNHAN.ShowDialog();
							if (!frm_CHON_BENHNHAN.mv_bCancel)
							{
								this.AutoFindLastExamandFetchIntoControls(frm_CHON_BENHNHAN.Patient_ID, string.Empty, string.Empty);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("FindPatient().Exception-->" + ex.Message);
			}
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x002E9838 File Offset: 0x002E7A38
		private void txtMaBN_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this.txtMaBN.Text.Trim() != "")
			{
				if (Utility.IsNumeric(this.txtMaBN.Text))
				{
					this.txtNoiDKKCBBD.Clear();
					this.txtNoiphattheBHYT.Clear();
					this.isAutoFinding = true;
					this.FindPatient(this.txtMaBN.Text.Trim());
					this.isAutoFinding = false;
				}
				else if (!(Utility.DoTrim(this.txtMaBN.Text).ToUpper() == "TỰ SINH"))
				{
					Utility.ShowMsg("Muốn tìm kiếm theo ID Bệnh nhân thì bạn phải nhập toàn bộ là chữ số. Mời bạn nhập lại");
					this.txtMaBN.Focus();
					this.txtMaBN.SelectAll();
				}
			}
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x002E9924 File Offset: 0x002E7B24
		private bool NotPayment(string patient_ID, ref string NgayKhamGanNhat)
		{
			bool result;
			try
			{
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_BOQUATHANHTOAN", "1", false) == "1")
				{
					result = false;
				}
				else
				{
					DataTable dataTable = this._kcbDangky.KcbLaythongtinBenhnhan(Utility.Int64Dbnull(patient_ID));
					if (dataTable != null && Utility.ByteDbnull(dataTable.Rows[0][KcbLuotkham.Columns.TrangthaiNoitru], 0) > 0 && Utility.ByteDbnull(dataTable.Rows[0][KcbLuotkham.Columns.TrangthaiNoitru], 0) < 4)
					{
						Utility.ShowMsg("Bệnh nhân đang ở trạng thái nội trú và chưa ra viện nên không thể thêm lần khám mới. Đề nghị bạn xem lại");
						result = true;
					}
					else if (dataTable != null && dataTable.Rows.Count <= 0)
					{
						NgayKhamGanNhat = "NOREG";
						result = true;
					}
					else if (dataTable != null && dataTable.Rows.Count > 0 && dataTable.Select("trangthai_thanhtoan=0").Length > 0)
					{
						NgayKhamGanNhat = dataTable.Select("trangthai_thanhtoan=0", "ma_luotkham")[0]["Ngay_Kham"].ToString();
						result = true;
					}
					else
					{
						result = false;
					}
				}
			}
			catch (Exception ex)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x002E9A78 File Offset: 0x002E7C78
		private void FindPatient(string patient_ID)
		{
			try
			{
				QueryCommand queryCommand = KcbDanhsachBenhnhan.CreateQuery().BuildCommand();
				queryCommand.CommandType = CommandType.Text;
				queryCommand.CommandSql = "Select id_benhnhan,ten_benhnhan,gioi_tinh from kcb_danhsach_benhnhan where id_benhnhan like '%" + patient_ID + "%'";
				DataTable dataTable = DataService.GetDataSet(queryCommand).Tables[0];
				if (dataTable.Rows.Count == 1)
				{
					this.AutoFindLastExamandFetchIntoControls(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan].ToString(), string.Empty, string.Empty);
				}
				else
				{
					DataRow[] array = dataTable.Select("id_benhnhan=" + patient_ID);
					if (array.Length == 1)
					{
						this.AutoFindLastExamandFetchIntoControls(array[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan].ToString(), string.Empty, string.Empty);
					}
					else
					{
						frm_CHON_BENHNHAN frm_CHON_BENHNHAN = new frm_CHON_BENHNHAN();
						frm_CHON_BENHNHAN.temdt = dataTable;
						frm_CHON_BENHNHAN.ShowDialog();
						if (!frm_CHON_BENHNHAN.mv_bCancel)
						{
							this.AutoFindLastExamandFetchIntoControls(frm_CHON_BENHNHAN.Patient_ID, string.Empty, string.Empty);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("FindPatient().Exception-->" + ex.Message);
			}
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x002E9BD0 File Offset: 0x002E7DD0
		private void FindPatientIDbyMaBenhAnTc(string maBenhAn)
		{
			try
			{
				QueryCommand queryCommand = KcbDanhsachBenhnhan.CreateQuery().BuildCommand();
				queryCommand.CommandType = CommandType.Text;
				queryCommand.CommandSql = "Select id_benhnhan,ten_benhnhan,gioi_tinh from kcb_danhsach_benhnhan p where so_tiemchung_QG like '%" + maBenhAn + "%'";
				DataTable dataTable = DataService.GetDataSet(queryCommand).Tables[0];
				if (dataTable.Rows.Count <= 0)
				{
					this.ClearControl();
				}
				else if (dataTable.Rows.Count == 1)
				{
					this.AutoFindLastExamandFetchIntoControls(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan].ToString(), string.Empty, string.Empty);
				}
				else
				{
					frm_CHON_BENHNHAN frm_CHON_BENHNHAN = new frm_CHON_BENHNHAN();
					frm_CHON_BENHNHAN.temdt = dataTable;
					frm_CHON_BENHNHAN.ShowDialog();
					if (!frm_CHON_BENHNHAN.mv_bCancel)
					{
						this.AutoFindLastExamandFetchIntoControls(frm_CHON_BENHNHAN.Patient_ID, string.Empty, string.Empty);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("FindPatient().Exception-->" + ex.Message);
			}
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x002E9CF0 File Offset: 0x002E7EF0
		private void FindPatientIDbyMaLanKham(string malankham)
		{
			try
			{
				QueryCommand queryCommand = KcbDanhsachBenhnhan.CreateQuery().BuildCommand();
				queryCommand.CommandType = CommandType.Text;
				queryCommand.CommandSql = "Select id_benhnhan,ten_benhnhan,gioi_tinh from kcb_danhsach_benhnhan p where exists(select 1 from kcb_luotkham where id_benhnhan=P.id_benhnhan and ma_luotkham like '%" + malankham + "%')";
				DataTable dataTable = DataService.GetDataSet(queryCommand).Tables[0];
				if (dataTable.Rows.Count <= 0)
				{
					this.ClearControl();
				}
				else if (dataTable.Rows.Count == 1)
				{
					this.AutoFindLastExamandFetchIntoControls(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan].ToString(), string.Empty, string.Empty);
				}
				else
				{
					frm_CHON_BENHNHAN frm_CHON_BENHNHAN = new frm_CHON_BENHNHAN();
					frm_CHON_BENHNHAN.temdt = dataTable;
					frm_CHON_BENHNHAN.ShowDialog();
					if (!frm_CHON_BENHNHAN.mv_bCancel)
					{
						this.AutoFindLastExamandFetchIntoControls(frm_CHON_BENHNHAN.Patient_ID, string.Empty, string.Empty);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("FindPatient().Exception-->" + ex.Message);
			}
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x002E9E10 File Offset: 0x002E8010
		private void ResetLuotkham()
		{
			new Update(KcbDmucLuotkham.Schema).Set(KcbDmucLuotkham.Columns.TrangThai).EqualTo(0).Set(KcbDmucLuotkham.Columns.UsedBy).EqualTo(DBNull.Value).Set(KcbDmucLuotkham.Columns.StartTime).EqualTo(DBNull.Value).Set(KcbDmucLuotkham.Columns.EndTime).EqualTo(null).Where(KcbDmucLuotkham.Columns.MaLuotkham).IsEqualTo(this.m_strMaluotkham).And(KcbDmucLuotkham.Columns.TrangThai).IsEqualTo(1).And(KcbDmucLuotkham.Columns.UsedBy).IsEqualTo(globalVariables.UserName).And(KcbDmucLuotkham.Columns.Nam).IsEqualTo(globalVariables.SysDate.Year).Execute();
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x002E9ED8 File Offset: 0x002E80D8
		private bool KT_20_Ky_Tu_BHYT(string patientId, string sobhyt, string noiDangky)
		{
			bool result;
			if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_KIEMTRA20KYTU_BHYT", "0", false) == "1")
			{
				SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(patientId);
				if (!string.IsNullOrEmpty(sobhyt))
				{
					sqlQuery.And(KcbLuotkham.Columns.MatheBhyt).IsEqualTo(sobhyt).And(KcbLuotkham.Columns.NoiDongtrusoKcbbd).IsEqualTo(noiDangky.Substring(0, 2)).And(KcbLuotkham.Columns.MaKcbbd).IsEqualTo(noiDangky.Substring(2, 3));
				}
				sqlQuery.OrderDesc(new string[]
				{
					KcbLuotkham.Columns.NgayTiepdon
				});
				KcbLuotkham kcbLuotkham = sqlQuery.ExecuteSingle<KcbLuotkham>();
				if (kcbLuotkham != null)
				{
					this.txtMaBN.Text = patientId;
					this.txtMaLankham.Text = Utility.sDbnull(kcbLuotkham.MaLuotkham);
					if (this.txtNoiDongtrusoKCBBD.Text.ToUpper() != Utility.sDbnull(kcbLuotkham.NoiDongtrusoKcbbd).ToUpper() || this.txtNoiDKKCBBD.Text.ToUpper() != Utility.sDbnull(kcbLuotkham.MaKcbbd).ToUpper())
					{
						return false;
					}
				}
				result = true;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x002EA030 File Offset: 0x002E8230
		private void AutoFindLastExamandFetchIntoControls(string patientId, string sobhyt, string noiDangky)
		{
			try
			{
				if (Utility.CheckLockObject(this.m_strMaluotkham, "Tiếp đón", "TD"))
				{
					SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(patientId);
					if (!string.IsNullOrEmpty(sobhyt))
					{
						sqlQuery.And(KcbLuotkham.Columns.MatheBhyt).IsEqualTo(sobhyt).And(KcbLuotkham.Columns.NoiDongtrusoKcbbd).IsEqualTo(noiDangky.Substring(0, 2)).And(KcbLuotkham.Columns.MaKcbbd).IsEqualTo(noiDangky.Substring(2, 3));
					}
					sqlQuery.OrderDesc(new string[]
					{
						KcbLuotkham.Columns.NgayTiepdon
					});
					KcbLuotkham kcbLuotkham = sqlQuery.ExecuteSingle<KcbLuotkham>();
					if (kcbLuotkham != null)
					{
						this.txtMaBN.Text = patientId;
						this.txtMaLankham.Text = Utility.sDbnull(kcbLuotkham.MaLuotkham);
						this.m_strMaluotkham = kcbLuotkham.MaLuotkham;
						this.MEnAction = action.Update;
						this.AllowTextChanged = false;
						this.LoadThongtinBenhnhan();
						this.CanhbaoInphoi();
						this.LaydanhsachdangkyKcb();
						string a = globalVariables.SysDate.ToString("dd/MM/yyyy");
						if (!this.NotPayment(this.txtMaBN.Text.Trim(), ref a))
						{
							KcbChandoanKetluan kcbChandoanKetluan = new Select().From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.MaLuotkhamColumn).IsEqualTo(kcbLuotkham.MaLuotkham).ExecuteSingle<KcbChandoanKetluan>();
							bool flag;
							if (kcbChandoanKetluan != null)
							{
								short? songayDieutri = kcbChandoanKetluan.SongayDieutri;
								int? num = (songayDieutri != null) ? new int?((int)songayDieutri.GetValueOrDefault()) : null;
								flag = (num == null);
							}
							else
							{
								flag = true;
							}
							if (!flag)
							{
								int num2;
								if (kcbChandoanKetluan.SongayDieutri.Value.ToString() == "")
								{
									num2 = 0;
								}
								else
								{
									num2 = (int)kcbChandoanKetluan.SongayDieutri.Value;
								}
								DateTime ngayTao = kcbChandoanKetluan.NgayTao;
								DateTime sysDate = globalVariables.SysDate;
								int days = (sysDate - ngayTao).Days;
								int num3 = num2 - days;
								num3 = Utility.Int32Dbnull(num3);
								if (days >= num2)
								{
									this.MEnAction = action.Add;
									this.SinhMaLanKham();
									if (this.MEnAction == action.Insert || this.MEnAction == action.Add)
									{
										this.dtCreateDate.Value = globalVariables.SysDate;
									}
									else
									{
										this.dtCreateDate.Value = this._objLuotkham.NgayTiepdon;
									}
									this.m_dtDangkyPhongkham.Rows.Clear();
									this.txtKieuKham.Select();
								}
								else if (days < num2)
								{
									DialogResult dialogResult = MessageBox.Show(string.Concat(new object[]
									{
										"Bác Sỹ hẹn :  ",
										num2,
										"ngày\\nNgày khám gần nhất:  ",
										ngayTao,
										"\\nCòn: ",
										num3,
										" ngày nữa mới được tái khám\\nBạn có muốn tiếp tục thêm lần khám "
									}), "Thông Báo", MessageBoxButtons.YesNo);
									if (dialogResult == DialogResult.Yes)
									{
										this.MEnAction = action.Add;
										this.SinhMaLanKham();
										if (this.MEnAction == action.Insert || this.MEnAction == action.Add)
										{
											this.dtCreateDate.Value = globalVariables.SysDate;
										}
										else
										{
											this.dtCreateDate.Value = this._objLuotkham.NgayTiepdon;
										}
										this.m_dtDangkyPhongkham.Rows.Clear();
										this.txtKieuKham.Select();
									}
									else if (dialogResult == DialogResult.No)
									{
										this.ClearControl();
										this.SinhMaLanKham();
										return;
									}
								}
							}
							else if (a != globalVariables.SysDate.ToString("dd/MM/yyyy"))
							{
								DialogResult dialogResult = MessageBox.Show("Bệnh nhân có lần khám chưa được thăm khám nhưng đã thanh toán. \\n Bạn có muốn tiếp tục thêm lần khám không?", "Thông Báo", MessageBoxButtons.YesNo);
								if (dialogResult == DialogResult.Yes)
								{
									this.MEnAction = action.Add;
									this.SinhMaLanKham();
									if (this.MEnAction == action.Insert || this.MEnAction == action.Add)
									{
										this.dtCreateDate.Value = globalVariables.SysDate;
									}
									else
									{
										this.dtCreateDate.Value = this._objLuotkham.NgayTiepdon;
									}
									this.m_dtDangkyPhongkham.Rows.Clear();
									this.txtKieuKham.Select();
								}
								else if (dialogResult == DialogResult.No)
								{
								}
							}
							else
							{
								this.MEnAction = action.Add;
								this.SinhMaLanKham();
								if (this.MEnAction == action.Insert || this.MEnAction == action.Add)
								{
									this.dtCreateDate.Value = globalVariables.SysDate;
								}
								else
								{
									this.dtCreateDate.Value = this._objLuotkham.NgayTiepdon;
								}
								this.m_dtDangkyPhongkham.Rows.Clear();
								this.txtKieuKham.Select();
							}
						}
						else if (a == "NOREG" || a == globalVariables.SysDate.ToString("dd/MM/yyyy"))
						{
							if (a == "NOREG")
							{
								if (globalVariables.SysDate.ToString("dd/MM/yyyy") == this.dtpInputDate.Value.ToString("dd/MM/yyyy"))
								{
									this.MEnAction = action.Update;
									Utility.ShowMsg("Bệnh nhân vừa được đăng ký ngày hôm nay nên hệ thống sẽ chuyển về chế độ Sửa thông tin. Nhấn OK để bắt đầu sửa");
									this.txtTEN_BN.Select();
								}
								else
								{
									this.MEnAction = action.Add;
									this.SinhMaLanKham();
									this.m_dtDangkyPhongkham.Rows.Clear();
									this.txtKieuKham.Select();
								}
							}
							else
							{
								this.MEnAction = action.Update;
								Utility.ShowMsg("Bệnh nhân vừa được đăng ký ngày hôm nay nên hệ thống sẽ chuyển về chế độ Sửa thông tin. Nhấn OK để bắt đầu sửa");
								this.txtTEN_BN.Select();
							}
						}
						else
						{
							Utility.ShowMsg("Bệnh nhân đang có lần khám chưa được thanh toán. Cần thanh toán hết các lần đến khám bệnh của Bệnh nhân trước khi thêm lần khám mới. Nhấn OK để hệ thống chuyển về trạng thái thêm mới Bệnh nhân");
							this.cmdThemMoiBN_Click(this.cmdThemMoiBN, new EventArgs());
						}
						this.StatusControl();
						this.ModifyCommand();
						this.txtKieuKham.SetCode("-1");
						this.txtPhongkham.SetCode("-1");
						if (PropertyLib._KCBProperties.GoMaDvu)
						{
							this.txtExamtypeCode.SelectAll();
							this.txtExamtypeCode.Focus();
						}
						else
						{
							this.txtKieuKham.SelectAll();
							this.txtKieuKham.Focus();
						}
					}
					else
					{
						Utility.ShowMsg("Bệnh nhân này chưa có lần khám nào-->Có thể bị lỗi dữ liệu. Đề nghị liên hệ với VNS để được giải đáp");
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("AutoFindLastExam().Exception-->" + ex.Message);
			}
			finally
			{
				this.SetActionStatus();
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x002EA780 File Offset: 0x002E8980
		private void cmdLayLaiThongTin_Click(object sender, EventArgs e)
		{
			this.LoadThongTinChoKham();
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x002EA78A File Offset: 0x002E898A
		private void LoadThongTinChoKham()
		{
			this.m_dtChoKham = this._kcbDangky.LayDsachBnhanChoKham();
			Utility.SetDataSourceForDataGridEx(this.grdListKhoa, this.m_dtChoKham, false, true, "1=1", "", true);
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x002EA7C0 File Offset: 0x002E89C0
		private void frm_KCB_DANGKY_Load(object sender, EventArgs e)
		{
			try
			{
				if (this.Args.Split(new char[]
				{
					'-'
				})[0] != "KTC")
				{
					this.txtSoBATCQG.Visible = false;
				}
				this.AllowTextChanged = false;
				this.b_HasLoaded = false;
				this.dtInsFromDate.Value = new DateTime(globalVariables.SysDate.Year, 1, 1);
				this.dtInsToDate.Value = new DateTime(globalVariables.SysDate.Year, 12, 31);
				Utility.SetColor(this.lblDiachiBHYT, (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_BATNHAP_DIACHI_BHYT", "1", false) == "1") ? this.lblHoten.ForeColor : this.lblMatheBHYT.ForeColor);
				Utility.SetColor(this.lblDiachiBN, (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_BATNHAP_DIACHI_BENHNHAN", "1", false) == "1") ? this.lblHoten.ForeColor : this.lblMatheBHYT.ForeColor);
				this.chkTraiTuyen.Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_CHOPHEPTIEPDON_TRAITUYEN", "1", false) == "1");
				this.chkLaysokham.Enabled = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_BATBUOCLAY_SOKHAMCHUABENH", "0", false) == "0");
				this.txtQRCode.Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_SUDUNG_QRCODE", "1", false) == "1");
				this.txtSoKcb.Enabled = this.chkLaysokham.Enabled;
				this.dtpBOD.CustomFormat = (PropertyLib._KCBProperties.Nhapngaythangnamsinh ? "dd/MM/yyyy HH:mm" : "yyyy");
				this.txtTuoi.Enabled = (this.dtpBOD.CustomFormat == "yyyy");
				this.lblLoaituoi.Visible = (this.dtpBOD.CustomFormat != "yyyy");
				this.dtpBOD_TextChanged(this.dtpBOD, e);
				this.XoathongtinBHYT(true);
				this.AddAutoCompleteDiaChi();
				this.Get_DanhmucChung();
				this.AutocompleteBenhvien();
				this.LoadThongTinChoKham();
				this.NapThongtinDichvuKcb();
				DataBinding.BindDataCombobox(this.cboDoituongKCB, globalVariables.gv_dtDoituong, DmucDoituongkcb.Columns.MaDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "", false);
				this._objDoituongKcb = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(this._maDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
				this.cboDoituongKCB.SelectedIndex = Utility.GetSelectedIndex(this.cboDoituongKCB, this._maDoituongKcb);
				this.ChangeObjectRegion();
				if (this.MEnAction == action.Insert)
				{
					this._objLuotkham = null;
					if (PropertyLib._KCBProperties.SexInput)
					{
						this.cboPatientSex.SelectedIndex = -1;
					}
					this.SinhMaLanKham();
					this.txtTEN_BN.Select();
				}
				else if (this.MEnAction == action.Update)
				{
					this.LoadThongtinBenhnhan();
					this.LaydanhsachdangkyKcb();
					this.txtTEN_BN.Select();
				}
				else if (this.MEnAction == action.Add)
				{
					this._objLuotkham = null;
					string a = globalVariables.SysDate.ToString("dd/MM/yyyy");
					if (!this.NotPayment(this.txtMaBN.Text.Trim(), ref a))
					{
						this.SinhMaLanKham();
						this.LoadThongtinBenhnhan();
						this.LaydanhsachdangkyKcb();
						if (this.pnlChonphongkham.Visible)
						{
							this.txtExamtypeCode.Focus();
							this.txtExamtypeCode.Select();
						}
						else
						{
							this.txtKieuKham.Focus();
							this.txtKieuKham.Select();
						}
					}
					else if (a == "NOREG" || a == globalVariables.SysDate.ToString("dd/MM/yyyy"))
					{
						this.LoadThongtinBenhnhan();
						if (a == "NOREG")
						{
							if (globalVariables.SysDate.ToString("dd/MM/yyyy") == this.dtpInputDate.Value.ToString("dd/MM/yyyy"))
							{
								this.MEnAction = action.Update;
								Utility.ShowMsg("Bệnh nhân vừa được đăng ký ngày hôm nay nên hệ thống sẽ chuyển về chế độ Sửa thông tin. Nhấn OK để bắt đầu sửa");
								this.LaydanhsachdangkyKcb();
								this.txtTEN_BN.Select();
							}
							else
							{
								this.MEnAction = action.Add;
								this.SinhMaLanKham();
								this.LaydanhsachdangkyKcb();
								this.txtKieuKham.Select();
							}
						}
						else
						{
							this.MEnAction = action.Update;
							Utility.ShowMsg("Bệnh nhân vừa được đăng ký ngày hôm nay nên hệ thống sẽ chuyển về chế độ Sửa thông tin. Nhấn OK để bắt đầu sửa");
							this.LaydanhsachdangkyKcb();
							this.txtTEN_BN.Select();
						}
					}
					else
					{
						Utility.ShowMsg("Bệnh nhân đang có lần khám chưa được thanh toán. Cần thanh toán hết các lần đến khám bệnh của Bệnh nhân trước khi thêm lần khám mới. Nhấn OK để hệ thống chuyển về trạng thái thêm mới Bệnh nhân");
						this.cmdThemMoiBN_Click(this.cmdThemMoiBN, new EventArgs());
					}
				}
				this.StatusControl();
				this.ModifyCommand();
				this.AllowTextChanged = true;
			}
			catch (Exception arg)
			{
				this.log.Trace("Loi: " + arg);
			}
			finally
			{
				if (PropertyLib._ConfigProperties.HIS_AppMode != AppEnum.AppMode.License)
				{
					this.Text = "Đăng ký KCB";
				}
				this.SetActionStatus();
				if (this.Nhieuhon2Manhinh())
				{
					this.pThongTinQMS.Enabled = true;
					this.b_HasSecondScreen = true;
					this.ShowScreen();
				}
				else
				{
					this.b_HasSecondScreen = false;
					this.pThongTinQMS.Enabled = false;
				}
				this.ModifyCommand();
				this.ModifyButtonCommandRegExam();
				this.b_HasLoaded = true;
				this.CanhbaoInphoi();
			}
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x002EADAC File Offset: 0x002E8FAC
		private void CanhbaoInphoi()
		{
			try
			{
				int num = Utility.Int32Dbnull(this.txtMaBN.Text, -1);
				if (num > 0)
				{
					DmucCanhbaoCollection dmucCanhbaoCollection = new Select().From(DmucCanhbao.Schema).Where(DmucCanhbao.MaBnColumn).IsEqualTo(num).ExecuteAsCollection<DmucCanhbaoCollection>();
					if (dmucCanhbaoCollection.Count > 0)
					{
						if (dmucCanhbaoCollection[0].CanhBao.TrimStart(new char[0]).TrimEnd(new char[0]) != "")
						{
							Utility.ShowMsg(dmucCanhbaoCollection[0].CanhBao, "Thông tin cảnh báo dành cho Bệnh nhân");
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x002EAEAC File Offset: 0x002E90AC
		private bool Nhieuhon2Manhinh()
		{
			IEnumerable<Screen> source = from mh in Screen.AllScreens
			select mh;
			return PropertyLib._HISQMSProperties.TestMode || source.Count<Screen>() >= 2;
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x002EAF0C File Offset: 0x002E910C
		private void LoadLichSuKham(long id_benhnhan)
		{
			this.grdLichSu.DataSource = null;
			DataTable dataTable = SPs.KcbTiepDonThongTinLichSuKham(new long?(id_benhnhan)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				Utility.SetDataSourceForDataGridEx(this.grdLichSu, dataTable, false, true, "", "");
			}
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x002EAFA0 File Offset: 0x002E91A0
		private void LoadThongtinBenhnhan()
		{
			this._ptramBhytCu = 0m;
			this._ptramBhytGocCu = 0m;
			this.AllowTextChanged = false;
			this.objBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(this.txtMaBN.Text);
			if (this.objBenhnhan != null)
			{
				this.txtTEN_BN.Text = Utility.sDbnull(this.objBenhnhan.TenBenhnhan);
				this.txtSoDT.Text = Utility.sDbnull(this.objBenhnhan.DienThoai);
				this.txtSoBATCQG.Text = Utility.sDbnull(this.objBenhnhan.SoTiemchungQg);
				this.txtDiachi._Text = Utility.sDbnull(this.objBenhnhan.DiaChi);
				this._allowAgeChanged = false;
				if (this.objBenhnhan.NgaySinh != null)
				{
					this.dtpBOD.Value = this.objBenhnhan.NgaySinh.Value;
				}
				else
				{
					short? namSinh = this.objBenhnhan.NamSinh;
					int? num = (namSinh != null) ? new int?((int)namSinh.GetValueOrDefault()) : null;
					if (num != null)
					{
						this.dtpBOD.Value = new DateTime((int)this.objBenhnhan.NamSinh.Value, 1, 1);
					}
				}
				this.txtNgheNghiep._Text = Utility.sDbnull(this.objBenhnhan.NgheNghiep);
				this.cboPatientSex.SelectedIndex = Utility.GetSelectedIndex(this.cboPatientSex, Utility.sDbnull(this.objBenhnhan.IdGioitinh));
				if (Utility.Int32Dbnull(this.objBenhnhan.DanToc) > 0)
				{
					DataRow dataRow = (from p in globalVariables.gv_dtDantoc.AsEnumerable()
					where p[DmucChung.Columns.Ma].Equals(this.objBenhnhan.DanToc)
					select p).FirstOrDefault<DataRow>();
					if (dataRow != null)
					{
						this.txtDantoc.SetCode(this.objBenhnhan.DanToc);
						this.txtDantoc._Text = Utility.sDbnull(dataRow["TEN"], "Kinh");
					}
				}
				this.txtEmail.Text = Utility.sDbnull(this.objBenhnhan.Email);
				this.txtCMT.Text = Utility.sDbnull(this.objBenhnhan.Cmt);
				this.txtcoquan.Text = Utility.sDbnull(this.objBenhnhan.CoQuan);
				this.txtmasothue.Text = Utility.sDbnull(this.objBenhnhan.Fax);
				this._objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtMaLankham.Text.Trim(), "")).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtMaBN.Text.Trim(), -1)).ExecuteSingle<KcbLuotkham>();
				if (this._objLuotkham != null)
				{
					this.LoadLichSuKham(this._objLuotkham.IdBenhnhan);
					KcbDangkySokham kcbDangkySokham = new Select().From(KcbDangkySokham.Schema).Where(KcbDangkySokham.Columns.IdBenhnhan).IsEqualTo(this._objLuotkham.IdBenhnhan).And(KcbDangkySokham.Columns.MaLuotkham).IsEqualTo(this._objLuotkham.MaLuotkham).ExecuteSingle<KcbDangkySokham>();
					if (kcbDangkySokham != null)
					{
						this.chkLaysokham.Checked = true;
						this.txtSoKcb.SetCode(kcbDangkySokham.MaSokcb);
					}
					else
					{
						this.chkLaysokham.Checked = false;
						this.txtSoKcb.SetDefaultItem();
					}
					this.txtSoBA.Text = Utility.sDbnull(this._objLuotkham.SoBenhAn, "-1");
					this.m_strMaluotkham = this._objLuotkham.MaLuotkham;
					this.txtSolankham.Text = Utility.sDbnull(this._objLuotkham.SolanKham);
					this._idDoituongKcb = this._objLuotkham.IdDoituongKcb;
					this.dtpInputDate.Value = this._objLuotkham.NgayTiepdon;
					if (this.MEnAction == action.Insert || this.MEnAction == action.Add)
					{
						this.dtCreateDate.Value = globalVariables.SysDate;
					}
					else
					{
						this.dtCreateDate.Value = this._objLuotkham.NgayTiepdon;
					}
					this.chkCapCuu.Checked = (Utility.Int32Dbnull(this._objLuotkham.TrangthaiCapcuu, 0) == 1);
					this.chkTraiTuyen.Checked = (Utility.Int32Dbnull(this._objLuotkham.DungTuyen, 0) == 0);
					this.lblTuyenBHYT.Text = (this.chkTraiTuyen.Checked ? "TRÁI TUYẾN" : "ĐÚNG TUYẾN");
					this.txtEmail.Text = this._objLuotkham.Email;
					this.txtNguoiLienhe.Text = this.objBenhnhan.NguoiLienhe;
					this.txtchandoantuyenduoi.Text = this._objLuotkham.ChandoanChuyenden;
					this.txtNoigioithieu.Text = this._objLuotkham.NoiGioithieu;
					this.txtLoaiBN.SetCode(this._objLuotkham.NhomBenhnhan);
					if (PropertyLib._KCBProperties.Nhapngaythangnamsinh)
					{
						this.dtpBOD.CustomFormat = "dd/MM/yyyy HH:mm";
						this.lblLoaituoi.Visible = true;
					}
					else if (this._objLuotkham.LoaiTuoi > 0)
					{
						this.dtpBOD.CustomFormat = "dd/MM/yyyy HH:mm";
						this.lblLoaituoi.Visible = true;
					}
					else
					{
						this.dtpBOD.CustomFormat = "yyyy";
						this.lblLoaituoi.Visible = false;
					}
					if (this.dtpBOD.CustomFormat != "yyyy")
					{
						if (this.MEnAction == action.Insert || this.MEnAction == action.Add)
						{
							this.dtpBOD_TextChanged(this.dtpBOD, new EventArgs());
						}
						else
						{
							this.txtTuoi.Text = Utility.sDbnull(this._objLuotkham.Tuoi, "0");
						}
						UIAction.SetText(this.lblLoaituoi, (this._objLuotkham.LoaiTuoi == 0) ? "" : ((this._objLuotkham.LoaiTuoi == 1) ? "Tháng" : "Tuần"));
					}
					else
					{
						this.txtTuoi.Text = Utility.sDbnull(globalVariables.SysDate.Year - Utility.Int32Dbnull(this.objBenhnhan.NamSinh, 0));
					}
					this._allowAgeChanged = true;
					this._maDoituongKcb = Utility.sDbnull(this._objLuotkham.MaDoituongKcb);
					this._objDoituongKcb = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(this._maDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
					this.ChangeObjectRegion();
					this._ptramBhytCu = Utility.DecimaltoDbnull(this._objLuotkham.PtramBhyt, 0);
					this._ptramBhytGocCu = Utility.DecimaltoDbnull(this._objLuotkham.PtramBhytGoc, 0);
					this._idDoituongKcb = this._objDoituongKcb.IdDoituongKcb;
					this._tenDoituongKcb = this._objDoituongKcb.TenDoituongKcb;
					this.cboDoituongKCB.SelectedIndex = Utility.GetSelectedIndex(this.cboDoituongKCB, this._maDoituongKcb);
					this.chkChuyenVien.Checked = (Utility.Int32Dbnull(this._objLuotkham.TthaiChuyenden, 0) == 1);
					this.txtNoichuyenden.SetId(Utility.Int32Dbnull(this._objLuotkham.IdBenhvienDen, -1));
					if (!string.IsNullOrEmpty(this._objLuotkham.MatheBhyt))
					{
						this.txtTrieuChungBD._Text = Utility.sDbnull(this._objLuotkham.TrieuChung);
						if (!string.IsNullOrEmpty(Utility.sDbnull(this._objLuotkham.NgaybatdauBhyt)))
						{
							this.dtInsFromDate.Value = Convert.ToDateTime(this._objLuotkham.NgaybatdauBhyt);
						}
						if (!string.IsNullOrEmpty(Utility.sDbnull(this._objLuotkham.NgayketthucBhyt)))
						{
							this.dtInsToDate.Value = Convert.ToDateTime(this._objLuotkham.NgayketthucBhyt);
						}
						this.txtPtramBHYT.Text = Utility.sDbnull(this._objLuotkham.PtramBhyt, "0");
						this.txtptramDauthe.Text = Utility.sDbnull(this._objLuotkham.PtramBhytGoc, "0");
						this.txtMaDtuong_BHYT.Text = Utility.sDbnull(this._objLuotkham.MaDoituongBhyt);
						this.txtMaQuyenloi_BHYT.Text = Utility.sDbnull(this._objLuotkham.MaQuyenloi);
						this.txtNoiDongtrusoKCBBD.Text = Utility.sDbnull(this._objLuotkham.NoiDongtrusoKcbbd);
						this.txtOthu4.Text = Utility.sDbnull(this._objLuotkham.MatheBhyt).Substring(5, 2);
						this.txtOthu5.Text = Utility.sDbnull(this._objLuotkham.MatheBhyt).Substring(7, 3);
						this.txtOthu6.Text = Utility.sDbnull(this._objLuotkham.MatheBhyt).Substring(10, 5);
						this.txtDiachi_bhyt._Text = Utility.sDbnull(this.objBenhnhan.DiachiBhyt);
						this.txtMaDTsinhsong.SetCode(this._objLuotkham.MadtuongSinhsong);
						this.chkGiayBHYT.Checked = Utility.Byte2Bool(this._objLuotkham.GiayBhyt);
						if (!string.IsNullOrEmpty(Utility.sDbnull(this._objLuotkham.NgayDu5nam)))
						{
							this.dtpNgaydu5nam.Value = Convert.ToDateTime(this._objLuotkham.NgayDu5nam);
						}
						this.txtNoiphattheBHYT.Text = Utility.sDbnull(this._objLuotkham.MaNoicapBhyt);
						this.txtNoiDKKCBBD.Text = Utility.sDbnull(this._objLuotkham.MaKcbbd);
						this.pnlBHYT.Enabled = true;
					}
					else
					{
						this.XoathongtinBHYT(true);
					}
				}
			}
			this.chkChuyenVien_CheckedChanged(this.chkChuyenVien, new EventArgs());
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x002EBA8C File Offset: 0x002E9C8C
		private void XoathongtinBHYT(bool forcetodel)
		{
			if (forcetodel)
			{
				this._idDoituongKcb = 1;
				this._maDoituongKcb = "DV";
				this._tenDoituongKcb = "Dịch vụ";
				this.dtInsFromDate.Value = new DateTime(globalVariables.SysDate.Year, 1, 1);
				this.dtInsToDate.Value = new DateTime(globalVariables.SysDate.Year, 12, 31);
				this.txtPtramBHYT.Text = "";
				this.txtptramDauthe.Text = "";
				this.lblNoiCapThe.Text = "";
				this.txtNoiCapThe.Text = "";
				this.txtClinicName.Text = "";
				this.lblClinicName.Text = "";
				this.txtMaDtuong_BHYT.Clear();
				this.txtMaDTsinhsong.ResetText();
				this.chkGiayBHYT.Checked = false;
				this.txtMaQuyenloi_BHYT.Clear();
				this.txtNoiDongtrusoKCBBD.Clear();
				this.txtOthu4.Clear();
				this.txtOthu5.Clear();
				this.txtOthu6.Clear();
				this.chkTraiTuyen.Checked = false;
				this.lblTuyenBHYT.Text = (this.chkTraiTuyen.Checked ? "TRÁI TUYẾN" : "ĐÚNG TUYẾN");
				this.txtNoiphattheBHYT.Clear();
				this.txtDiachi_bhyt.Clear();
				this.txtNoiDKKCBBD.Clear();
			}
		}

		// Token: 0x060017EA RID: 6122 RVA: 0x002EBC1E File Offset: 0x002E9E1E
		private void Get_DanhmucChung()
		{
			this.AutoCompleteDmucChung();
			this.AutocompleteDautheBHYT();
		}

		// Token: 0x060017EB RID: 6123 RVA: 0x002EBC30 File Offset: 0x002E9E30
		private void AddAutoCompleteDiaChi()
		{
			this.txtDiachi_bhyt.dtData = globalVariables.dtAutocompleteAddress;
			this.txtDiachi.dtData = globalVariables.dtAutocompleteAddress.Copy();
			this.txtDiachi_bhyt.AutoCompleteList = globalVariables.LstAutocompleteAddressSource;
			this.txtDiachi_bhyt.CaseSensitive = false;
			this.txtDiachi_bhyt.MinTypedCharacters = 1;
			this.txtDiachi.AutoCompleteList = globalVariables.LstAutocompleteAddressSource;
			this.txtDiachi.CaseSensitive = false;
			this.txtDiachi.MinTypedCharacters = 1;
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x002EBD70 File Offset: 0x002E9F70
		private void AutocompleteDautheBHYT()
		{
			try
			{
				DataTable dataTable = new Select().From(DmucDoituongbhyt.Schema).ExecuteDataSet().Tables[0];
				if (!dataTable.Columns.Contains("ShortCut"))
				{
					dataTable.Columns.Add(new DataColumn("ShortCut", typeof(string)));
				}
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = dataRow[DmucDoituongbhyt.TenDoituongbhytColumn.ColumnName].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucDoituongbhyt.TenDoituongbhytColumn.ColumnName].ToString().Trim());
					string text2 = dataRow[DmucDoituongbhyt.MaDoituongbhytColumn.ColumnName].ToString().Trim();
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
					p[DmucDoituongbhyt.IdDoituongbhytColumn.ColumnName].ToString(),
					"#",
					p[DmucDoituongbhyt.MaDoituongbhytColumn.ColumnName].ToString(),
					"@",
					p[DmucDoituongbhyt.MaDoituongbhytColumn.ColumnName].ToString(),
					"-",
					p[DmucDoituongbhyt.TenDoituongbhytColumn.ColumnName].ToString(),
					"@",
					p.Field("shortcut").ToString()
				});
				autoCompleteList = source.ToList<string>();
				this.txtMaDtuong_BHYT2.AutoCompleteList = autoCompleteList;
				this.txtMaDtuong_BHYT2.TextAlign = HorizontalAlignment.Center;
				this.txtMaDtuong_BHYT2.CaseSensitive = false;
				this.txtMaDtuong_BHYT2.MinTypedCharacters = 1;
			}
			catch
			{
			}
		}

		// Token: 0x060017ED RID: 6125 RVA: 0x002EC020 File Offset: 0x002EA220
		private void AutoCompleteDmucChung()
		{
			this.txtLoaikham.Init(this.Args.Split(new char[]
			{
				'-'
			})[0]);
			this.txtMaDTsinhsong.Init();
			this.txtDantoc.Init();
			this.txtNgheNghiep.Init();
			this.txtTrieuChungBD.Init();
			this.txtLoaiBN.Init();
			this.txtSoKcb.Init();
			this.txtdoituongmau.Init();
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x002EC0A8 File Offset: 0x002EA2A8
		private void AutocompletePhongKham()
		{
			if (this.m_PhongKham != null)
			{
				if (!this.m_PhongKham.Columns.Contains("ShortCut"))
				{
					this.m_PhongKham.Columns.Add(new DataColumn("ShortCut", typeof(string)));
				}
				this.txtPhongkham.Init(this.m_PhongKham, new List<string>
				{
					DmucKhoaphong.Columns.IdKhoaphong,
					DmucKhoaphong.Columns.MaKhoaphong,
					DmucKhoaphong.Columns.TenKhoaphong
				});
			}
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x002EC144 File Offset: 0x002EA344
		private void AutocompleteMaDvu()
		{
			if (this.m_dtDanhsachDichvuKCB != null)
			{
				if (!this.m_dtDanhsachDichvuKCB.Columns.Contains("ShortCut"))
				{
					this.m_dtDanhsachDichvuKCB.Columns.Add(new DataColumn("ShortCut", typeof(string)));
				}
				DataRow[] array = this.m_dtDanhsachDichvuKCB.Select(string.Concat(new string[]
				{
					DmucDoituongkcb.Columns.MaDoituongKcb,
					"='ALL' OR ",
					DmucDoituongkcb.Columns.MaDoituongKcb,
					"='",
					this.MA_DTUONG,
					"'"
				}));
				if (array.Length <= 0)
				{
					this.txtExamtypeCode.AutoCompleteList = new List<string>();
				}
				else
				{
					this.txtExamtypeCode.Init(this.m_dtDanhsachDichvuKCB, new List<string>
					{
						DmucDichvukcb.Columns.IdDichvukcb,
						DmucDichvukcb.Columns.MaDichvukcb,
						DmucDichvukcb.Columns.TenDichvukcb
					});
				}
			}
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x002EC24C File Offset: 0x002EA44C
		private void AutocompleteBenhvien()
		{
			DataTable gv_dtDmucBenhVien = globalVariables.gv_dtDmucBenhVien;
			try
			{
				if (gv_dtDmucBenhVien != null)
				{
					if (!gv_dtDmucBenhVien.Columns.Contains("ShortCut"))
					{
						gv_dtDmucBenhVien.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					this.txtNoichuyenden.Init(gv_dtDmucBenhVien, new List<string>
					{
						DmucBenhvien.Columns.IdBenhvien,
						DmucBenhvien.Columns.MaBenhvien,
						DmucBenhvien.Columns.TenBenhvien
					});
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060017F1 RID: 6129 RVA: 0x002EC2FC File Offset: 0x002EA4FC
		private void AutocompleteKieuKham()
		{
			try
			{
				if (this.m_kieuKham != null)
				{
					if (!this.m_kieuKham.Columns.Contains("ShortCut"))
					{
						this.m_kieuKham.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					this.txtKieuKham.Init(this.m_kieuKham, new List<string>
					{
						DmucKieukham.Columns.IdKieukham,
						DmucKieukham.Columns.MaKieukham,
						DmucKieukham.Columns.TenKieukham
					});
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x002EC3BC File Offset: 0x002EA5BC
		private string BoTp_old(string value)
		{
			string text = "";
			string result;
			try
			{
				string[] array = value.Split(new char[]
				{
					' '
				});
				foreach (string text2 in array)
				{
					if (text2.Trim() != "")
					{
						if (!globalVariables.gv_strBOTENDIACHINH.ToUpper().Contains("," + text2.Trim().ToUpper() + ","))
						{
							text = text + text2 + " ";
						}
					}
				}
				result = text.Trim();
			}
			catch
			{
				result = value;
			}
			return result;
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x002EC488 File Offset: 0x002EA688
		private string BoTp(int Type, string value)
		{
			string text = "";
			string result;
			try
			{
				if (value.ToUpper().Trim() == "KHÔNG XÁC ĐỊNH")
				{
					result = "Không xác";
				}
				else
				{
					string text2 = "THỊ TRẤN,P.,TP,TỈNH,THÀNH PHỐ,";
					string text3 = "THỊ TRẤN,P.,QUẬN,HUYỆN,THÀNH PHỐ,TP,THỊ XÃ, XÃ,TX,H.,";
					string text4 = "THỊ TRẤN,P.,XÃ,PHƯỜNG,THỊ XÃ,TX,H.,";
					string[] array = value.Split(new char[]
					{
						' '
					});
					foreach (string text5 in array)
					{
						if (text5.Trim() != "")
						{
							if (Type == 0 && !text2.Contains("," + text5.Trim().ToUpper() + ","))
							{
								text = text + text5 + " ";
							}
							if (Type == 1 && !text3.Contains("," + text5.Trim().ToUpper() + ","))
							{
								text = text + text5 + " ";
							}
							if (Type == 2)
							{
								if (!text4.Contains("," + text5.Trim().ToUpper() + ","))
								{
									text = text + text5 + " ";
								}
							}
						}
					}
					result = text.Trim();
				}
			}
			catch
			{
				result = value;
			}
			return result;
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x002EC638 File Offset: 0x002EA838
		private string getshortcut(string _value)
		{
			string[] array = _value.ToLower().Split(new char[]
			{
				' '
			});
			string text = "";
			foreach (string text2 in array)
			{
				if (text2.Trim() != "" && text.Trim().Length < 2)
				{
					text += text2.Substring(0, 1);
				}
			}
			return text;
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x002EC6D0 File Offset: 0x002EA8D0
		private void AutoUpdate(DataTable m_dtDataThanhPho)
		{
			try
			{
				foreach (object obj in m_dtDataThanhPho.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string[] array = dataRow[DmucDiachinh.Columns.TenDiachinh].ToString().Trim().Split(new char[]
					{
						','
					});
					string text = array[0];
					string text2 = text;
					if (dataRow[DmucDiachinh.Columns.LoaiDiachinh].ToString().Trim() == "0")
					{
						text = Utility.CapitalizeWords(text.ToUpper().Replace("THÀNH PHỐ", "").Replace("TỈNH", "").Replace("TP", ""));
					}
					if (dataRow[DmucDiachinh.Columns.LoaiDiachinh].ToString().Trim() == "2")
					{
						text = Utility.CapitalizeWords(text.ToUpper().Replace("QUẬN", "").Replace("HUYỆN", "").Replace("PHƯỜNG", "").Replace("XÃ", "").Replace("THÀNH PHỐ", "").Replace("TỈNH", "").Replace("THỊ XÃ", "").Replace("TX", "").Replace("H.", "").Replace("THỊ TRẤN", "").Replace("P.", ""));
					}
					if (dataRow[DmucDiachinh.Columns.LoaiDiachinh].ToString().Trim() == "1")
					{
						text = Utility.CapitalizeWords(text.ToUpper().Replace("QUẬN", "").Replace("HUYỆN", "").Replace("PHƯỜNG", "").Replace("XÃ", "").Replace("THÀNH PHỐ", "").Replace("TỈNH", "").Replace("THỊ XÃ", "").Replace("TX", "").Replace("H.", "").Replace("THỊ TRẤN", "").Replace("P.", ""));
					}
					string text3 = this.getshortcut(Utility.Bodau(this.BoTp(Convert.ToInt32(dataRow[DmucDiachinh.Columns.LoaiDiachinh]), text)));
					QueryCommand queryCommand = DmucDiachinh.CreateQuery().BuildCommand();
					queryCommand.CommandType = CommandType.Text;
					queryCommand.CommandSql = string.Concat(new object[]
					{
						"Update dmuc_diachinh set ten_diachinh=N'",
						text2,
						"',mota_them='",
						text3,
						"' WHERe ma_diachinh='",
						dataRow[DmucDiachinh.Columns.MaDiachinh],
						"'"
					});
					DataService.ExecuteQuery(queryCommand);
				}
			}
			catch
			{
			}
		}

		// Token: 0x060017F6 RID: 6134 RVA: 0x002ECA64 File Offset: 0x002EAC64
		private void CreateTable()
		{
			if (this.m_DC == null || this.m_DC.Columns.Count <= 0)
			{
				this.m_DC = new DataTable();
				this.m_DC.Columns.AddRange(new DataColumn[]
				{
					new DataColumn("ShortCutXP", typeof(string)),
					new DataColumn("ShortCutQH", typeof(string)),
					new DataColumn("ShortCutTP", typeof(string)),
					new DataColumn("Value", typeof(string)),
					new DataColumn("ComparedValue", typeof(string))
				});
			}
		}

		// Token: 0x060017F7 RID: 6135 RVA: 0x002ECB31 File Offset: 0x002EAD31
		private void AddShortCut_DC()
		{
		}

		// Token: 0x060017F8 RID: 6136 RVA: 0x002ECB34 File Offset: 0x002EAD34
		private void AddShortCut_DC_old()
		{
		}

		// Token: 0x060017F9 RID: 6137 RVA: 0x002ECB37 File Offset: 0x002EAD37
		private void pnlBHYT_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060017FA RID: 6138 RVA: 0x002ECB3C File Offset: 0x002EAD3C
		private void txtMaDtuong_BHYT_TextChanged(object sender, EventArgs e)
		{
			if (!(this._maDoituongKcb == "DV"))
			{
				if (this.txtMaDtuong_BHYT.Text.Length >= 2)
				{
					if (this.IsValidTheBhyt())
					{
						this.TinhPtramBhyt();
						this.txtMaQuyenloi_BHYT.Focus();
						this.txtMaQuyenloi_BHYT.SelectAll();
					}
				}
			}
		}

		// Token: 0x060017FB RID: 6139 RVA: 0x002ECC24 File Offset: 0x002EAE24
		private bool IsValidTheBhyt()
		{
			if (!string.IsNullOrEmpty(this.txtMaDtuong_BHYT.Text))
			{
				SqlQuery sqlQuery = new Select().From(DmucDoituongbhyt.Schema).Where(DmucDoituongbhyt.Columns.MaDoituongbhyt).IsEqualTo(this.txtMaDtuong_BHYT.Text);
				if (sqlQuery.GetRecordCount() <= 0)
				{
					Utility.ShowMsg("Mã đối tượng BHYT không tồn tại trong hệ thống. Mời bạn kiểm tra lại", "Thông báo", MessageBoxIcon.Asterisk);
					this.txtMaDtuong_BHYT.Focus();
					this.txtMaDtuong_BHYT.SelectAll();
					return false;
				}
			}
			if (Utility.DoTrim(this.txtMaDtuong_BHYT.Text) != "" && Utility.DoTrim(this.txtMaQuyenloi_BHYT.Text) != "")
			{
				QheDautheQloiBhyt qheDautheQloiBhyt = new Select().From(QheDautheQloiBhyt.Schema).Where(QheDautheQloiBhyt.Columns.MaDoituongbhyt).IsEqualTo(Utility.DoTrim(this.txtMaDtuong_BHYT.Text)).And(QheDautheQloiBhyt.Columns.MaQloi).IsEqualTo(Utility.Int32Dbnull(this.txtMaQuyenloi_BHYT.Text, 0)).ExecuteSingle<QheDautheQloiBhyt>();
				if (qheDautheQloiBhyt == null)
				{
					Utility.ShowMsg(string.Format("Đầu thẻ BHYT: {0} chưa được cấu hình gắn với mã quyền lợi: {1}. Mời bạn kiểm tra lại", this.txtMaDtuong_BHYT.Text, this.txtMaQuyenloi_BHYT.Text));
					this.txtMaQuyenloi_BHYT.Focus();
					this.txtMaQuyenloi_BHYT.SelectAll();
					return false;
				}
			}
			if (THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_KIEMTRAMATHE", "1", true) == "1")
			{
				if (!string.IsNullOrEmpty(this.txtMaQuyenloi_BHYT.Text))
				{
					if (Utility.Int32Dbnull(this.txtMaQuyenloi_BHYT.Text, 0) < 1 || Utility.Int32Dbnull(this.txtMaQuyenloi_BHYT.Text, 0) > 9)
					{
						Utility.ShowMsg("Số thứ tự 2 của mã bảo hiểm nằm trong khoảng từ 1->9", "Thông báo", MessageBoxIcon.Asterisk);
						this.txtMaQuyenloi_BHYT.Focus();
						this.txtMaQuyenloi_BHYT.SelectAll();
						return false;
					}
					QheDautheQloiBhytCollection qheDautheQloiBhytCollection = new Select().From(QheDautheQloiBhyt.Schema).Where(QheDautheQloiBhyt.Columns.MaDoituongbhyt).IsEqualTo(this.txtMaDtuong_BHYT.Text).ExecuteAsCollection<QheDautheQloiBhytCollection>();
					if (qheDautheQloiBhytCollection.Count <= 0)
					{
						Utility.ShowMsg(string.Format("Đầu thẻ :{0} chưa được tạo quan hệ với mã quyền lợi {1}\n Đề nghị bạn kiểm tra lại danh mục đối tượng tham gia BHYT", this.txtMaDtuong_BHYT.Text, this.txtMaQuyenloi_BHYT.Text));
						this.txtMaQuyenloi_BHYT.Focus();
						this.txtMaQuyenloi_BHYT.SelectAll();
						return false;
					}
					IEnumerable<DmucDoituongkcb> source = from p in qheDautheQloiBhytCollection
					where p.MaQloi == Utility.ByteDbnull(this.txtMaQuyenloi_BHYT.Text, -1)
					select this._objDoituongKcb;
					if (!source.Any<DmucDoituongkcb>())
					{
						Utility.ShowMsg(string.Format("Đầu thẻ :{0} chưa được tạo quan hệ với mã quyền lợi {1}\n Đề nghị bạn kiểm tra lại danh mục đối tượng tham gia BHYT", this.txtMaDtuong_BHYT.Text, this.txtMaQuyenloi_BHYT.Text));
						this.txtMaQuyenloi_BHYT.Focus();
						this.txtMaQuyenloi_BHYT.SelectAll();
						return false;
					}
				}
				if (!string.IsNullOrEmpty(this.txtNoiphattheBHYT.Text))
				{
					if (this.txtNoiphattheBHYT.Text.Length <= 1)
					{
						Utility.ShowMsg("Mã nơi phát thẻ BHYT phải nằm trong khoảng từ 00->99", "Thông báo", MessageBoxIcon.Asterisk);
						this.txtNoiphattheBHYT.Focus();
						this.txtNoiphattheBHYT.SelectAll();
						return false;
					}
					if (Utility.Int32Dbnull(this.txtNoiphattheBHYT.Text, 0) <= 0)
					{
						Utility.ShowMsg("Mã nơi phát thẻ BHYT không được phép có chữ cái và phải nằm trong khoảng từ 00->99", "Thông báo", MessageBoxIcon.Asterisk);
						this.txtNoiphattheBHYT.Focus();
						this.txtNoiphattheBHYT.SelectAll();
						return false;
					}
				}
				if (!string.IsNullOrEmpty(this.txtOthu4.Text))
				{
				}
				if (!string.IsNullOrEmpty(this.txtOthu5.Text))
				{
				}
				if (!string.IsNullOrEmpty(this.txtOthu6.Text))
				{
				}
			}
			if (!string.IsNullOrEmpty(this.txtNoiDongtrusoKCBBD.Text))
			{
				if (this.txtNoiDongtrusoKCBBD.Text.Length <= 1)
				{
					Utility.ShowMsg("2 kí tự nơi đóng trụ sợ KCBBD phải nhập từ 01->99", "Thông báo", MessageBoxIcon.Asterisk);
					this.txtNoiDongtrusoKCBBD.Focus();
					this.txtNoiDongtrusoKCBBD.SelectAll();
					return false;
				}
				if (Utility.Int32Dbnull(this.txtNoiDongtrusoKCBBD.Text, 0) <= 0)
				{
					Utility.ShowMsg("2 kí tự nơi đóng trụ sợ KCBBD không được phép có chữ cái và phải nằm trong khoảng từ 01->99", "Thông báo", MessageBoxIcon.Asterisk);
					this.txtNoiDongtrusoKCBBD.Focus();
					this.txtNoiDongtrusoKCBBD.SelectAll();
					return false;
				}
				SqlQuery sqlQuery = new Select().From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.MaDiachinh).IsEqualTo(this.txtNoiDongtrusoKCBBD.Text);
				if (sqlQuery.GetRecordCount() <= 0)
				{
					Utility.ShowMsg("Mã thành phố nơi đăng ký khám hiện không tồn tại trong CSDL\n Mời bạn liên hệ với quản trị mạng để nhập thêm", "Thông báo", MessageBoxIcon.Asterisk);
					this.txtNoiDongtrusoKCBBD.Focus();
					this.txtNoiDongtrusoKCBBD.SelectAll();
					return false;
				}
			}
			if (!string.IsNullOrEmpty(this.txtNoiDKKCBBD.Text))
			{
				string maDiachinh = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_DANGKY_CACHXACDINH_NOIDKKCBBD", true) == "0") ? this.txtNoiphattheBHYT.Text : this.txtNoiDongtrusoKCBBD.Text;
				int num = (from p in globalVariables.gv_dtDmucNoiKCBBD.AsEnumerable()
				where p[DmucNoiKCBBD.Columns.MaDiachinh].Equals(maDiachinh)
				select p).Count<DataRow>();
				if (num <= 0)
				{
					Utility.ShowMsg("Mã  nơi đăng ký khám hiện không tồn tại trong CSDL\n Mời bạn liên hệ với quản trị mạng để nhập thêm", "Thông báo", MessageBoxIcon.Asterisk);
					this.txtNoiDKKCBBD.Focus();
					this.txtNoiDKKCBBD.SelectAll();
					return false;
				}
			}
			return true;
		}

		// Token: 0x060017FC RID: 6140 RVA: 0x002ED26C File Offset: 0x002EB46C
		private void txtMaQuyenloi_BHYT_TextChanged(object sender, EventArgs e)
		{
			if (!(this._maDoituongKcb == "DV"))
			{
				if (this._hasjustpressBackKey && this.txtMaQuyenloi_BHYT.Text.Length <= 0)
				{
					this.txtMaDtuong_BHYT.Focus();
					if (this.txtMaDtuong_BHYT.Text.Length > 0)
					{
						this.txtMaDtuong_BHYT.Select(this.txtMaDtuong_BHYT.Text.Length, 0);
					}
				}
				if (this.txtMaQuyenloi_BHYT.Text.Length >= 1)
				{
					if (this.IsValidTheBhyt())
					{
						this.TinhPtramBhyt();
						this.txtNoiphattheBHYT.Focus();
						this.txtNoiphattheBHYT.SelectAll();
					}
				}
			}
		}

		// Token: 0x060017FD RID: 6141 RVA: 0x002ED348 File Offset: 0x002EB548
		private void txtNoiDongtrusoKCBBD_TextChanged(object sender, EventArgs e)
		{
			if (!(this._maDoituongKcb == "DV"))
			{
				if (this._hasjustpressBackKey && this.txtNoiDongtrusoKCBBD.Text.Length <= 0)
				{
					this.txtOthu6.Focus();
					if (this.txtOthu6.Text.Length > 0)
					{
						this.txtOthu6.Select(this.txtOthu6.Text.Length, 0);
					}
				}
				else if (this.txtNoiDongtrusoKCBBD.Text.Length >= 2)
				{
					if (this.IsValidTheBhyt())
					{
						this.GetNoiDangKy();
						this.txtNoiDKKCBBD.Focus();
						this.txtNoiDKKCBBD.SelectAll();
					}
				}
			}
		}

		// Token: 0x060017FE RID: 6142 RVA: 0x002ED424 File Offset: 0x002EB624
		private void txtOthu4_TextChanged(object sender, EventArgs e)
		{
			if (!(this._maDoituongKcb == "DV"))
			{
				if (this._hasjustpressBackKey && this.txtOthu4.Text.Length <= 0)
				{
					this.txtNoiphattheBHYT.Focus();
					if (this.txtNoiphattheBHYT.Text.Length > 0)
					{
						this.txtNoiphattheBHYT.Select(this.txtNoiphattheBHYT.Text.Length, 0);
					}
				}
				else if (this.txtOthu4.Text.Length >= 2)
				{
					if (this.IsValidTheBhyt())
					{
						this.txtOthu5.Focus();
						this.txtOthu5.SelectAll();
					}
				}
			}
		}

		// Token: 0x060017FF RID: 6143 RVA: 0x002ED4F8 File Offset: 0x002EB6F8
		private void txtOthu5_TextChanged(object sender, EventArgs e)
		{
			if (!(this._maDoituongKcb == "DV"))
			{
				if (this._hasjustpressBackKey && this.txtOthu5.Text.Length <= 0)
				{
					this.txtOthu4.Focus();
					if (this.txtOthu4.Text.Length > 0)
					{
						this.txtOthu4.Select(this.txtOthu4.Text.Length, 0);
					}
				}
				else if (this.txtOthu5.Text.Length >= 3)
				{
					if (this.IsValidTheBhyt())
					{
						this.txtOthu6.Focus();
						this.txtOthu6.SelectAll();
					}
				}
			}
		}

		// Token: 0x06001800 RID: 6144 RVA: 0x002ED5CC File Offset: 0x002EB7CC
		private void txtOthu6_TextChanged(object sender, EventArgs e)
		{
			if (!(this._maDoituongKcb == "DV"))
			{
				if (this._hasjustpressBackKey && this.txtOthu6.Text.Length <= 0)
				{
					this.txtOthu5.Focus();
					if (this.txtOthu5.Text.Length > 0)
					{
						this.txtOthu5.Select(this.txtOthu5.Text.Length, 0);
					}
				}
				else if (this.txtOthu6.Text.Length >= 5)
				{
					if (this.IsValidTheBhyt())
					{
						this.txtNoiDongtrusoKCBBD.Focus();
						this.txtNoiDongtrusoKCBBD.SelectAll();
					}
				}
			}
		}

		// Token: 0x06001801 RID: 6145 RVA: 0x002ED6A0 File Offset: 0x002EB8A0
		private void txtNoiphattheBHYT_TextChanged(object sender, EventArgs e)
		{
			if (!(this._maDoituongKcb == "DV"))
			{
				if (this.txtNoiphattheBHYT.Text.Length < 2)
				{
					this.txtNoiCapThe.Text = "";
					Utility.SetMsg(this.lblNoiCapThe, "", false);
				}
				else
				{
					this.GetNoiDangKy();
					if (this.IsValidTheBhyt())
					{
						this.txtOthu4.Focus();
						this.txtOthu4.SelectAll();
					}
				}
			}
		}

		// Token: 0x06001802 RID: 6146 RVA: 0x002ED760 File Offset: 0x002EB960
		private void GetNoiDangKy()
		{
			DataRow dataRow = (from p in globalVariables.gv_dtDmucDiachinh.AsEnumerable()
			where p[DmucDiachinh.Columns.MaDiachinh].Equals(this.txtNoiDongtrusoKCBBD.Text)
			select p).FirstOrDefault<DataRow>();
			if (dataRow != null)
			{
				this.txtNoiCapThe.Text = Utility.sDbnull(dataRow["ten_diachinh"]);
				this.lblNoiCapThe.Visible = true;
				Utility.SetMsg(this.lblNoiCapThe, Utility.sDbnull(dataRow["ten_diachinh"]), false);
			}
			else
			{
				this.lblNoiCapThe.Visible = false;
				this.txtNoiCapThe.Text = "";
			}
		}

		// Token: 0x06001803 RID: 6147 RVA: 0x002ED804 File Offset: 0x002EBA04
		private void txtNoiDKKCBBD_TextChanged(object sender, EventArgs e)
		{
			if (!(this._maDoituongKcb == "DV"))
			{
				if (this.txtNoiDKKCBBD.Text.Length < 3)
				{
					this.txtClinicName.Text = "";
				}
				else
				{
					this.LoadClinicCode();
					if (this.lnkThem.Visible)
					{
						this.lnkThem.Focus();
					}
					else
					{
						this.dtInsFromDate.Focus();
					}
				}
			}
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x002ED88C File Offset: 0x002EBA8C
		private void LaySoTheBhyt()
		{
			string getSoBHYT = string.Format("{0}{1}{2}{3}{4}{5}{6}{7}", new object[]
			{
				this.txtMaDtuong_BHYT.Text,
				this.txtMaQuyenloi_BHYT.Text,
				this.txtNoiphattheBHYT.Text,
				this.txtOthu4.Text,
				this.txtOthu5.Text,
				this.txtOthu6.Text,
				this.txtNoiDongtrusoKCBBD.Text,
				this.txtNoiDKKCBBD.Text
			});
			this.GetSoBHYT = getSoBHYT;
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x002ED928 File Offset: 0x002EBB28
		private string mathe_bhyt_full()
		{
			return string.Format("{0}{1}{2}{3}{4}{5}{6}{7}", new object[]
			{
				this.txtMaDtuong_BHYT.Text,
				this.txtMaQuyenloi_BHYT.Text,
				this.txtNoiphattheBHYT.Text,
				this.txtOthu4.Text,
				this.txtOthu5.Text,
				this.txtOthu6.Text,
				this.txtNoiDongtrusoKCBBD.Text,
				this.txtNoiDKKCBBD.Text
			});
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x002ED9BC File Offset: 0x002EBBBC
		private string Laymathe_BHYT()
		{
			return string.Format("{0}{1}{2}{3}{4}{5}", new object[]
			{
				this.txtMaDtuong_BHYT.Text,
				this.txtMaQuyenloi_BHYT.Text,
				this.txtNoiphattheBHYT.Text,
				this.txtOthu4.Text,
				this.txtOthu5.Text,
				this.txtOthu6.Text
			});
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x002EDA38 File Offset: 0x002EBC38
		private void TinhPtramBhyt()
		{
			try
			{
				this.LaySoTheBhyt();
				if (!string.IsNullOrEmpty(this.Laymathe_BHYT()) && this.Laymathe_BHYT().Length >= 15)
				{
					if (!string.IsNullOrEmpty(this.GetSoBHYT) && !string.IsNullOrEmpty(this.txtNoiDKKCBBD.Text))
					{
						KcbLuotkham kcbLuotkham = new KcbLuotkham();
						kcbLuotkham.MaNoicapBhyt = Utility.sDbnull(this.txtNoiphattheBHYT.Text);
						kcbLuotkham.NoiDongtrusoKcbbd = Utility.sDbnull(this.txtNoiDongtrusoKCBBD.Text);
						kcbLuotkham.MatheBhyt = this.Laymathe_BHYT();
						kcbLuotkham.MaDoituongBhyt = this.txtMaDtuong_BHYT.Text;
						kcbLuotkham.DungTuyen = ((!this.chkTraiTuyen.Visible) ? new byte?(1) : new byte?(this.chkTraiTuyen.Checked ? 0 : 1));
						kcbLuotkham.MadtuongSinhsong = this.txtMaDTsinhsong.myCode;
						kcbLuotkham.GiayBhyt = new byte?(Utility.Bool2byte(this.chkGiayBHYT.Checked));
						kcbLuotkham.MaKcbbd = Utility.sDbnull(this.txtNoiDKKCBBD.Text);
						kcbLuotkham.IdDoituongKcb = this._idDoituongKcb;
						kcbLuotkham.MaQuyenloi = new int?(Utility.Int32Dbnull(this.txtMaQuyenloi_BHYT.Text));
						THU_VIEN_CHUNG.TinhPtramBhyt(kcbLuotkham);
						if (this.Args.Split(new char[]
						{
							'-'
						})[1] == "MAU")
						{
							kcbLuotkham.PtramBhyt = new decimal?(0m);
						}
						this.txtPtramBHYT.Text = kcbLuotkham.PtramBhyt.ToString();
						this.txtptramDauthe.Text = kcbLuotkham.PtramBhytGoc.ToString();
					}
					else
					{
						this.txtPtramBHYT.Text = "0";
						this.txtptramDauthe.Text = "0";
					}
				}
				else
				{
					this.txtPtramBHYT.Text = "0";
					this.txtptramDauthe.Text = "0";
				}
			}
			catch (Exception)
			{
				this.txtPtramBHYT.Text = "0";
				this.txtptramDauthe.Text = "0";
			}
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x002EDCB0 File Offset: 0x002EBEB0
		private void LoadClinicCode()
		{
			try
			{
				string str = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_DANGKY_CACHXACDINH_NOIDKKCBBD", true) == "0") ? this.txtNoiphattheBHYT.Text : this.txtNoiDongtrusoKCBBD.Text;
				string clinicCode = str + this.txtNoiDKKCBBD.Text.Trim();
				DataTable clinicCode2 = this._kcbDangky.GetClinicCode(clinicCode);
				if (clinicCode2.Rows.Count > 0)
				{
					string text = clinicCode2.Rows[0][DmucNoiKCBBD.Columns.TenKcbbd].ToString();
					this.txtClinicName.Text = text.Trim();
				}
				else
				{
					this.txtClinicName.Text = "";
				}
				this.lnkThem.Visible = (clinicCode2.Rows.Count <= 0);
				if (!this.chkCapCuu.Checked)
				{
					if (globalVariables.gv_intBHYT_TUDONGCHECKTRAITUYEN == 1)
					{
						this.chkTraiTuyen.Checked = (!THU_VIEN_CHUNG.KiemtraDungtuyenTraituyen(this.txtNoiDongtrusoKCBBD.Text.Trim() + this.txtNoiDKKCBBD.Text.Trim()) && (THU_VIEN_CHUNG.KiemtraDungtuyenTraituyen(this.txtNoiDongtrusoKCBBD.Text.Trim() + this.txtNoiDKKCBBD.Text.Trim()) || !this.chkChuyenVien.Checked));
					}
				}
				else if (globalVariables.gv_intBHYT_TUDONGCHECKTRAITUYEN == 1)
				{
					this.chkTraiTuyen.Checked = (!THU_VIEN_CHUNG.KiemtraDungtuyenTraituyen(this.txtNoiDongtrusoKCBBD.Text.Trim() + this.txtNoiDKKCBBD.Text.Trim()) && (THU_VIEN_CHUNG.KiemtraDungtuyenTraituyen(this.txtNoiDongtrusoKCBBD.Text.Trim() + this.txtNoiDKKCBBD.Text.Trim()) || !this.chkChuyenVien.Checked) && !this.chkCapCuu.Checked);
				}
				if (this.txtMaDTsinhsong.myCode != "-1")
				{
					if (this.chkTraiTuyen.Checked)
					{
						this.chkTraiTuyen.Checked = false;
					}
				}
				this.TinhPtramBhyt();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
			finally
			{
				this.lblTuyenBHYT.Text = (this.chkTraiTuyen.Checked ? "TRÁI TUYẾN" : "ĐÚNG TUYẾN");
			}
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x002EDFA8 File Offset: 0x002EC1A8
		private void NapThongtinDichvuKcb()
		{
			bool allowTextChanged = this.AllowTextChanged;
			try
			{
				this.cboKieuKham.DataSource = null;
				string ma_DTUONG = "DV";
				DmucDoituongkcb dmucDoituongkcb = ReadOnlyRecord<DmucDoituongkcb>.FetchByID((int)this._idDoituongKcb);
				if (dmucDoituongkcb != null)
				{
					ma_DTUONG = Utility.sDbnull(dmucDoituongkcb.MaDoituongKcb);
				}
				this.MA_DTUONG = ma_DTUONG;
				this.m_dtDanhsachDichvuKCB = THU_VIEN_CHUNG.LayDsach_Dvu_KCB(ma_DTUONG, this.Args.Split(new char[]
				{
					'-'
				})[1], -1m);
				this.Get_KIEUKHAM(ma_DTUONG);
				this.Get_PHONGKHAM(ma_DTUONG);
				this.AutocompleteMaDvu();
				this.AutocompletePhongKham();
				this.AutocompleteKieuKham();
				this.m_dtDanhsachDichvuKCB.AcceptChanges();
				this.cboKieuKham.DataSource = this.m_dtDanhsachDichvuKCB;
				this.cboKieuKham.DataMember = DmucDichvukcb.Columns.IdDichvukcb;
				this.cboKieuKham.ValueMember = DmucDichvukcb.Columns.IdDichvukcb;
				this.cboKieuKham.DisplayMember = DmucDichvukcb.Columns.TenDichvukcb;
				if (this.m_dtDanhsachDichvuKCB != null && this.m_dtDanhsachDichvuKCB.Columns.Count > 0)
				{
					this.AllowTextChanged = true;
					if (this.m_dtDanhsachDichvuKCB.Rows.Count == 1 && this.MEnAction != action.Update)
					{
						this.cboKieuKham.SelectedIndex = 0;
						DataRow dataRow = (from s in this.m_dtDanhsachDichvuKCB.AsEnumerable()
						select s).FirstOrDefault<DataRow>();
						if (dataRow != null)
						{
							this.txtIDPkham.Text = Utility.sDbnull(dataRow["id_phongkham"]);
							this.txtIDKieuKham.Text = Utility.sDbnull(dataRow["id_kieukham"]);
						}
						this.AutoLoadKieuKham();
					}
					this.AllowTextChanged = allowTextChanged;
				}
			}
			catch
			{
				this.AllowTextChanged = allowTextChanged;
			}
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x002EE1C0 File Offset: 0x002EC3C0
		private void Get_PHONGKHAM(string MA_DTUONG)
		{
			this.m_PhongKham = THU_VIEN_CHUNG.Get_PHONGKHAM(MA_DTUONG);
		}

		// Token: 0x0600180B RID: 6155 RVA: 0x002EE1CF File Offset: 0x002EC3CF
		private void Get_KIEUKHAM(string MA_DTUONG)
		{
			this.m_kieuKham = THU_VIEN_CHUNG.Get_KIEUKHAM(MA_DTUONG, -1m);
		}

		// Token: 0x0600180C RID: 6156 RVA: 0x002EE1E4 File Offset: 0x002EC3E4
		private void AddShortCut_KieuKham()
		{
			try
			{
				if (this.m_dtDanhsachDichvuKCB != null && this.m_dtDanhsachDichvuKCB.Columns.Count > 0)
				{
					if (!this.m_dtDanhsachDichvuKCB.Columns.Contains("ShortCut"))
					{
						this.m_dtDanhsachDichvuKCB.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in this.m_dtDanhsachDichvuKCB.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[DmucDichvukcb.Columns.TenDichvukcb].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucDichvukcb.Columns.TenDichvukcb].ToString().Trim());
						string text2 = dataRow[DmucDichvukcb.Columns.MaDichvukcb].ToString().Trim();
						string[] array = text.ToLower().Split(new char[]
						{
							' '
						});
						string text3 = "";
						string str = "";
						foreach (string text4 in array)
						{
							if (text4.Trim() != "")
							{
								text3 = text3 + text4 + " ";
								str += text4;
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
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x002EE438 File Offset: 0x002EC638
		private void txtTuoi_LostFocus(object sender, EventArgs e)
		{
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x002EE43C File Offset: 0x002EC63C
		private void txtTuoi_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (this._allowAgeChanged)
				{
					if (!string.IsNullOrEmpty(this.txtTuoi.Text))
					{
						if (this.dtpBOD.CustomFormat == "yyyy")
						{
							this.dtpBOD.Value = new DateTime(Utility.Int32Dbnull(globalVariables.SysDate.Year - Utility.Int32Dbnull(this.txtTuoi.Text, 0)), this.dtpBOD.Value.Month, this.dtpBOD.Value.Day, this.dtpBOD.Value.Hour, this.dtpBOD.Value.Minute, 0);
						}
						else if (this.objBenhnhan != null && this._objLuotkham != null)
						{
							this.dtpBOD.Value = Convert.ToDateTime(this.objBenhnhan.NgaySinh);
							UIAction.SetText(this.lblLoaituoi, (this._objLuotkham.LoaiTuoi == 0) ? "" : ((this._objLuotkham.LoaiTuoi == 1) ? "Tháng" : "Tuần"));
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x002EE5C0 File Offset: 0x002EC7C0
		private void SinhMaLanKham()
		{
			this.txtSolankham.Text = string.Empty;
			if (this.MEnAction == action.Insert)
			{
				this.txtMaBN.Text = "Tự sinh";
			}
			this.txtMaLankham.Text = THU_VIEN_CHUNG.KCB_SINH_MALANKHAM(0);
			this.m_strMaluotkham = this.txtMaLankham.Text;
			SqlQuery sqlQuery = new Select(new Aggregate[]
			{
				Aggregate.Max(KcbLuotkham.Columns.SolanKham)
			}).From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtMaBN.Text, -1));
			int num = sqlQuery.ExecuteScalar<int>();
			this.txtSolankham.Text = Utility.sDbnull(num + 1);
		}

		// Token: 0x06001810 RID: 6160 RVA: 0x002EE694 File Offset: 0x002EC894
		private void LaySoThuTuDoiTuong()
		{
			this.txtSolankham.Text = THU_VIEN_CHUNG.LaySTTKhamTheoDoituong(this._idDoituongKcb).ToString();
		}

		// Token: 0x06001811 RID: 6161 RVA: 0x002EE6D8 File Offset: 0x002EC8D8
		private void ClearControl()
		{
			this.setMsg(this.uiStatusBar1.Panels["MSG"], "", false);
			this.m_blnHasJustInsert = false;
			this.txtSolankham.Text = "1";
			this.txtTEN_BN.Clear();
			this.dtpBOD.Value = globalVariables.SysDate;
			this.txtTuoi.Clear();
			this.txtCMT.Clear();
			this.txtNgheNghiep.Clear();
			this.txtDiachi.Clear();
			this.txtTrieuChungBD.Clear();
			this.txtSoDT.Clear();
			this.txtNguoiLienhe.Clear();
			this.chkChuyenVien.Checked = false;
			this.txtNoichuyenden.SetCode("-1");
			this.txtKieuKham.ClearMe();
			this.txtPhongkham.ClearMe();
			this.txtSoBA.Clear();
			this.txtLoaiBN.SetCode("-1");
			this.txtNoigioithieu.Clear();
			this.txtchandoantuyenduoi.Clear();
			this.txtEmail.Clear();
			this.txtSoBATCQG.Clear();
			if (THU_VIEN_CHUNG.IsNgoaiGio())
			{
				this.Text = "Bệnh nhân đang khám dịch vụ ngoài giờ";
			}
			this.ModifyCommand();
			EnumerableRowCollection<DataRow> source = from kham in this.m_dtDanhsachDichvuKCB.AsEnumerable()
			select kham;
			if (source.Count<DataRow>() > 0)
			{
				this.cboKieuKham.SelectedIndex = -1;
				this.cboKieuKham.Text = "CHỌN PHÒNG KHÁM";
			}
			this.AllowTextChanged = false;
			this.XoathongtinBHYT(true);
			this._maDoituongKcb = Utility.sDbnull(this.cboDoituongKCB.SelectedValue);
			this._objDoituongKcb = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(this._maDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
			if (this._objDoituongKcb != null)
			{
				this._idDoituongKcb = this._objDoituongKcb.IdDoituongKcb;
				this._idLoaidoituongKcb = this._objDoituongKcb.IdLoaidoituongKcb;
				this._tenDoituongKcb = this._objDoituongKcb.TenDoituongKcb;
				this._ptramBhytCu = this._objDoituongKcb.PhantramTraituyen.Value;
				this._ptramBhytGocCu = this._ptramBhytCu;
				this.txtPtramBHYT.Text = this._objDoituongKcb.PhantramTraituyen.ToString();
				this.txtptramDauthe.Text = this._objDoituongKcb.PhantramTraituyen.ToString();
				if (this._objDoituongKcb.IdLoaidoituongKcb == 0)
				{
					this.pnlBHYT.Enabled = true;
					this.lblPtram.Text = "Mức hưởng:";
					this.TinhPtramBhyt();
					this.NapThongtinDichvuKcb();
					this.txtMaDtuong_BHYT.SelectAll();
					this.txtMaDtuong_BHYT.Focus();
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_SUDUNG_QRCODE", "0", false) == "1")
					{
						this.txtQRCode.Clear();
						this.txtQRCode.Focus();
					}
				}
				else
				{
					this.pnlBHYT.Enabled = false;
					this.lblPtram.Text = "Mức hưởng:";
					this.NapThongtinDichvuKcb();
					this.txtTEN_BN.Focus();
				}
				this.chkTraiTuyen.Checked = false;
				this.lblTuyenBHYT.Text = (this.chkTraiTuyen.Checked ? "TRÁI TUYẾN" : "ĐÚNG TUYẾN");
				this.lblPtramdauthe.Visible = (this._objDoituongKcb.IdLoaidoituongKcb == 0);
				this.txtptramDauthe.Visible = (this._objDoituongKcb.IdLoaidoituongKcb == 0);
				this.chkChuyenVien.Checked = false;
				this.chkCapCuu.Checked = false;
				this.txtPtramBHYT.Text = "0";
				this.txtptramDauthe.Text = "0";
				this.AllowTextChanged = true;
				this.MEnAction = action.Insert;
				if (PropertyLib._KCBProperties.SexInput)
				{
					this.cboPatientSex.SelectedIndex = -1;
				}
				this.lnkThem.Visible = false;
				this.m_dtDangkyPhongkham.Clear();
				if (this.pnlBHYT.Enabled)
				{
					this.lblPtram.Text = "Mức hưởng:";
					this.txtMaDtuong_BHYT.Focus();
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_SUDUNG_QRCODE", "0", false) == "1")
					{
						this.txtQRCode.Clear();
						this.txtQRCode.Focus();
					}
				}
				else
				{
					this.lblPtram.Text = "Mức hưởng:";
					this._ptramBhytCu = this._objDoituongKcb.PhantramTraituyen.Value;
					this._ptramBhytGocCu = this._ptramBhytCu;
					this.txtPtramBHYT.Text = this._objDoituongKcb.PhantramTraituyen.ToString();
					this.txtptramDauthe.Text = this._objDoituongKcb.PhantramTraituyen.ToString();
					this.txtTEN_BN.Focus();
				}
				if (this.MEnAction == action.Insert)
				{
					this.dtpInputDate.Value = globalVariables.SysDate;
					this.dtCreateDate.Value = globalVariables.SysDate;
					this.dtInsFromDate.Value = new DateTime(globalVariables.SysDate.Year, 1, 1);
					this.dtInsToDate.Value = new DateTime(globalVariables.SysDate.Year, 12, 31);
				}
				this.SetActionStatus();
				DmucDichvukcb dmucDichvukcb = ReadOnlyRecord<DmucDichvukcb>.FetchByID(this.QMS_IdDichvuKcb);
				if (dmucDichvukcb != null)
				{
					this.txtKieuKham.SetId(dmucDichvukcb.IdKieukham);
					this.txtPhongkham.SetId(dmucDichvukcb.IdPhongkham);
					this.txtExamtypeCode.SetCode(dmucDichvukcb.MaDichvukcb);
					this.cboKieuKham.Text = dmucDichvukcb.TenDichvukcb;
				}
				else
				{
					this.txtExamtypeCode.SetCode("-1");
				}
				this.txtExamtypeCode.TabStop = (dmucDichvukcb == null);
				this.cboKieuKham.TabStop = (dmucDichvukcb == null);
			}
		}

		// Token: 0x06001812 RID: 6162 RVA: 0x002EED69 File Offset: 0x002ECF69
		private void cmdThemMoiBN_Click(object sender, EventArgs e)
		{
			this.ResetLuotkham();
			this.ClearControl();
			this.SinhMaLanKham();
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x002EED81 File Offset: 0x002ECF81
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x002EED8C File Offset: 0x002ECF8C
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdSave.Enabled = false;
				if (this.MEnAction == action.Update && this.txtKieuKham.Text.Trim() != "" && this.txtPhongkham.Text.Trim() != "" && this.cboKieuKham.SelectedIndex == -1)
				{
					this.AutoLoadKieuKham();
				}
				if (this.IsValidData())
				{
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong("XML_CHECK_DATA", "0", false) == "1" && Utility.sDbnull(this.cboDoituongKCB.SelectedValue) == "BHYT" && THU_VIEN_CHUNG.IsAddressAvailable(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_DIACHI_CHECKTHE", "gdbhyt.baohiemxahoi.gov.vn", false), Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_THOIGIAN_TIMEOUT", "100", false))))
					{
						if (!this.InvalidCheckCard())
						{
							Utility.ShowMsg("Thông tin thẻ không hợp lệ! \n Bạn không thể tiếp tục tiếp đón thông tin", "Cảnh báo", MessageBoxIcon.Exclamation);
							return;
						}
					}
					else
					{
						string arg = string.Format("{0}{1}{2}{3}{4}{5}", new object[]
						{
							this.txtMaDtuong_BHYT.Text,
							this.txtMaQuyenloi_BHYT.Text,
							this.txtNoiphattheBHYT.Text,
							this.txtOthu4.Text,
							this.txtOthu5.Text,
							this.txtOthu6.Text
						});
						this.log.Trace(string.Format("{0} - Khong the ket noi den trang {1}", arg, THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_DIACHI_CHECKTHE", "gdbhyt.baohiemxahoi.gov.vn", false)));
					}
					this.PerformAction();
					Thread.Sleep(10);
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg("Lỗi:" + ex.Message);
				}
			}
			finally
			{
				this.cmdSave.Enabled = true;
				this.blnManual = false;
				this.DiachiBNCu = false;
				this.DiachiBHYTCu = false;
				this.cmdSave.Enabled = true;
			}
		}

		// Token: 0x06001815 RID: 6165 RVA: 0x002EEFEC File Offset: 0x002ED1EC
		private bool IsExceedData()
		{
			bool result;
			try
			{
				if (PropertyLib._ConfigProperties.HIS_AppMode != AppEnum.AppMode.License)
				{
					KcbLuotkhamCollection kcbLuotkhamCollection = new Select().Top("501").From(KcbLuotkham.Schema).ExecuteAsCollection<KcbLuotkhamCollection>();
					result = (kcbLuotkhamCollection.Count >= 500);
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("isExceedData()-->", ex);
				result = true;
			}
			return result;
		}

		// Token: 0x06001816 RID: 6166 RVA: 0x002EF068 File Offset: 0x002ED268
		private void StatusControl()
		{
			if (THU_VIEN_CHUNG.IsNgoaiGio())
			{
				this.Text = "Bệnh nhân đang khám dịch vụ ngoài giờ";
			}
		}

		// Token: 0x06001817 RID: 6167 RVA: 0x002EF090 File Offset: 0x002ED290
		private bool InvalidCheckCard()
		{
			ApiTheBHYT apiTheBHYT = new ApiTheBHYT();
			apiTheBHYT.maThe = string.Format("{0}{1}{2}{3}{4}{5}", new object[]
			{
				this.txtMaDtuong_BHYT.Text,
				this.txtMaQuyenloi_BHYT.Text,
				this.txtNoiphattheBHYT.Text,
				this.txtOthu4.Text,
				this.txtOthu5.Text,
				this.txtOthu6.Text
			});
			apiTheBHYT.hoTen = this.txtTEN_BN.Text.Trim();
			apiTheBHYT.ngaySinh = this.dtpBOD.Value.ToString("yyyy");
			apiTheBHYT.gioiTinh = (short)Convert.ToSByte((Utility.Int16Dbnull(this.cboPatientSex.SelectedValue) == 0) ? 1 : 2);
			apiTheBHYT.maCSKCB = string.Format("{0}{1}", this.txtNoiDongtrusoKCBBD.Text.Trim(), this.txtNoiDKKCBBD.Text.Trim());
			apiTheBHYT.ngayBD = this.dtInsFromDate.Value.ToString("yyyyMMdd");
			apiTheBHYT.ngayKT = this.dtInsToDate.Value.ToString("yyyyMMdd");
			this.ObjLichSuKcb2018 = new CheckCard_BHYT().CheckCard366(apiTheBHYT);
			this.maketqua = this.ObjLichSuKcb2018.maKetQua;
			THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Thông báo : {0} . Họ tên: {1} Mã thẻ: {2} giới tính : {3} Ngày sinh: {4} Mã CSKBĐ: {5} Hạn thẻ từ: {6} đến :{7}! ", new object[]
			{
				this.maketqua,
				apiTheBHYT.hoTen,
				apiTheBHYT.maThe,
				apiTheBHYT.gioiTinh,
				apiTheBHYT.ngaySinh,
				apiTheBHYT.maCSKCB,
				apiTheBHYT.ngayBD,
				apiTheBHYT.ngayKT
			}), action.doNothing, "UI");
			bool flag = THU_VIEN_CHUNG.Laygiatrithamsohethong_off("BHYT_CHECKCARD_CANHBAO", "1", false) == "1";
			bool result;
			if (this.ObjLichSuKcb2018.maloi != "000" && this.ObjLichSuKcb2018.maloi != "001" && this.ObjLichSuKcb2018.maloi != "002" && this.ObjLichSuKcb2018.maloi != "003" && this.ObjLichSuKcb2018.maloi != "004")
			{
				if (flag)
				{
					Utility.ShowMsg(this.ObjLichSuKcb2018.ghiChu, "Thông báo");
					result = false;
				}
				else
				{
					FrmThongTinCheckThe frmThongTinCheckThe = new FrmThongTinCheckThe();
					frmThongTinCheckThe.Kcbnhanlichsu = this.ObjLichSuKcb2018;
					frmThongTinCheckThe.ShowDialog();
					result = (!frmThongTinCheckThe.Chapnhan && THU_VIEN_CHUNG.Laygiatrithamsohethong_off("BHYT_CHECKCARD_CONTINUE", "1", false) == "0");
				}
			}
			else
			{
				if (this.ObjLichSuKcb2018.maloi == "000")
				{
					try
					{
						this.dtInsFromDate.Value = Convert.ToDateTime(this.ObjLichSuKcb2018.gtTheTu);
						this.dtInsToDate.Value = Convert.ToDateTime(this.ObjLichSuKcb2018.gtTheDen);
						string text = Utility.sDbnull(this.ObjLichSuKcb2018.maKV);
						if (!string.IsNullOrEmpty(text))
						{
							this.txtMaDTsinhsong.SetCode(Utility.sDbnull(text));
						}
						if (this.ObjLichSuKcb2018.ngayDu5Nam.Length > 1)
						{
							this.dtpNgaydu5nam.Value = Convert.ToDateTime(this.ObjLichSuKcb2018.ngayDu5Nam);
						}
						string text2 = string.Format("{0}{1}", this.txtNoiDongtrusoKCBBD.Text.Trim(), this.txtNoiDKKCBBD.Text);
						if (Utility.sDbnull(this.ObjLichSuKcb2018.maThe, "") != "")
						{
							if (text2 != this.ObjLichSuKcb2018.maDKBD)
							{
								Utility.ShowMsg(string.Format("Thông tin khám chữa bệnh ban đầu của người bệnh nhập là {0} vào khác so với dữ liệu trên cổng BHYT là {1}", text2, this.ObjLichSuKcb2018.maDKBD), "Thông báo");
							}
							this.txtMaDtuong_BHYT.Text = Utility.sDbnull(this.ObjLichSuKcb2018.maThe).Substring(0, 2);
							this.txtMaQuyenloi_BHYT.Text = Utility.sDbnull(this.ObjLichSuKcb2018.maThe).Substring(2, 1);
							this.txtNoiphattheBHYT.Text = Utility.sDbnull(this.ObjLichSuKcb2018.maThe).Substring(3, 2);
							this.txtOthu4.Text = Utility.sDbnull(this.ObjLichSuKcb2018.maThe).Substring(5, 2);
							this.txtOthu5.Text = Utility.sDbnull(this.ObjLichSuKcb2018.maThe).Substring(7, 3);
							this.txtOthu6.Text = Utility.sDbnull(this.ObjLichSuKcb2018.maThe).Substring(10, 5);
							this.txtNoiDongtrusoKCBBD.Text = Utility.sDbnull(this.ObjLichSuKcb2018.maDKBD).Substring(0, 2);
							this.txtNoiDKKCBBD.Text = Utility.sDbnull(this.ObjLichSuKcb2018.maDKBD).Substring(2, 3);
						}
						if (globalVariables.IsAdmin || this.kieucheck)
						{
							if (flag)
							{
								Utility.ShowMsg(this.ObjLichSuKcb2018.ghiChu, "Thông báo");
							}
							else
							{
								new FrmThongTinCheckThe
								{
									Kcbnhanlichsu = this.ObjLichSuKcb2018
								}.ShowDialog();
							}
						}
					}
					catch (Exception ex)
					{
						Utility.ShowMsg(ex.ToString());
						return false;
					}
				}
				if (this.ObjLichSuKcb2018.maloi == "001" || this.ObjLichSuKcb2018.maloi == "002")
				{
					Utility.ShowMsg(this.ObjLichSuKcb2018.ghiChu, "Thông báo");
					result = true;
				}
				else if (this.ObjLichSuKcb2018.maloi == "004")
				{
					Utility.ShowMsg(this.ObjLichSuKcb2018.ghiChu, "Thông báo");
					result = true;
				}
				else if (this.ObjLichSuKcb2018.maloi == "003")
				{
					if (flag)
					{
						Utility.ShowMsg(this.ObjLichSuKcb2018.ghiChu, "Thông báo");
						result = false;
					}
					else
					{
						FrmThongTinCheckThe frmThongTinCheckThe = new FrmThongTinCheckThe();
						frmThongTinCheckThe.Kcbnhanlichsu = this.ObjLichSuKcb2018;
						frmThongTinCheckThe.ShowDialog();
						if (frmThongTinCheckThe.Chapnhan)
						{
							if (Utility.sDbnull(this.ObjLichSuKcb2018.maTheMoi, "") != "")
							{
								this.txtMaDtuong_BHYT.Text = this.ObjLichSuKcb2018.maTheMoi.Substring(0, 2);
								this.txtMaQuyenloi_BHYT.Text = this.ObjLichSuKcb2018.maTheMoi.Substring(2, 1);
								this.txtNoiphattheBHYT.Text = this.ObjLichSuKcb2018.maTheMoi.Substring(3, 2);
								this.txtOthu4.Text = this.ObjLichSuKcb2018.maTheMoi.Substring(5, 2);
								this.txtOthu5.Text = this.ObjLichSuKcb2018.maTheMoi.Substring(7, 3);
								this.txtOthu6.Text = this.ObjLichSuKcb2018.maTheMoi.Substring(10, 5);
								this.txtNoiDongtrusoKCBBD.Text = Utility.sDbnull(this.ObjLichSuKcb2018.maDKBD).Substring(0, 2);
								this.txtNoiDKKCBBD.Text = Utility.sDbnull(this.ObjLichSuKcb2018.maDKBD).Substring(2, 3);
							}
							if (Utility.sDbnull(this.ObjLichSuKcb2018.gtTheTuMoi, "") != "")
							{
								this.dtInsFromDate.Value = Convert.ToDateTime(this.ObjLichSuKcb2018.gtTheTuMoi);
							}
							if (Utility.sDbnull(this.ObjLichSuKcb2018.gtTheDenMoi, "") != "")
							{
								this.dtInsToDate.Value = Convert.ToDateTime(this.ObjLichSuKcb2018.gtTheDenMoi);
							}
							if (Utility.sDbnull(this.txtDiachi_bhyt.Text, "") == "" && Utility.sDbnull(this.ObjLichSuKcb2018.diaChi, "") != "")
							{
								this.txtDiachi_bhyt.Text = this.ObjLichSuKcb2018.diaChi;
							}
						}
						result = true;
					}
				}
				else
				{
					if (this.ObjLichSuKcb2018.dsLichSuKCB2018 != null)
					{
						this.grdLichSuKCB.DataSource = this.ObjLichSuKcb2018.dsLichSuKCB2018;
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001818 RID: 6168 RVA: 0x002EFA10 File Offset: 0x002EDC10
		private bool IsValidData()
		{
			Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "", false);
			int num = Utility.Int32Dbnull(Convert.ToDateTime(this.dtInsToDate.Value).Subtract(globalVariables.SysDate).TotalDays);
			if (Utility.Int32Dbnull(num) <= Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_SONGAYBATHANTHE", "30", true)) && Utility.Int16Dbnull(this.cboDoituongKCB.SelectedValue) == 2)
			{
				Utility.ShowMsg(string.Format("Hạn thẻ BHYT còn {0} ngày", num), "Cảnh Báo");
			}
			if (this.MEnAction == action.Insert && this.dtCreateDate.Value.ToString("dd/MM/yyyy") != globalVariables.SysDate.ToString("dd/MM/yyyy"))
			{
				if (!Utility.AcceptQuestion("Ngày tiếp đón khác ngày hiện tại. Bạn có chắc chắn hay không?", "Cảnh báo", true))
				{
					this.dtCreateDate.Focus();
					return false;
				}
			}
			bool result;
			if (this.txtLoaikham.myCode == "-1")
			{
				Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn phải chọn loại khám", true);
				this.txtLoaikham.Focus();
				this.txtLoaikham.SelectAll();
				result = false;
			}
			else
			{
				if (THU_VIEN_CHUNG.IsBaoHiem(this._idLoaidoituongKcb))
				{
					if (!this.IsValidBhyt())
					{
						return false;
					}
					if (!this.IsValidTheBhyt())
					{
						return false;
					}
				}
				if (THU_VIEN_CHUNG.IsBaoHiem(this._objDoituongKcb.IdLoaidoituongKcb))
				{
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_BATNHAP_DIACHI_BHYT", "0", false) == "1")
					{
						if (Utility.DoTrim(this.txtDiachi_bhyt.Text) == "")
						{
							Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn phải nhập địa chỉ thẻ BHYT", true);
							this.txtDiachi_bhyt.Focus();
							return false;
						}
					}
					if (Utility.DoTrim(this.txtMaDTsinhsong.Text) != "" && this.txtMaDTsinhsong.myCode == "-1")
					{
						Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Mã đối tượng sinh sống chưa đúng. Mời bạn nhập lại", true);
						this.txtMaDTsinhsong.SelectAll();
						this.txtMaDTsinhsong.Focus();
						return false;
					}
				}
				if (this.chkChuyenVien.Checked)
				{
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong("BATNHAPNOICHUYENDEN", "0", false) == "1")
					{
						if (this.txtNoichuyenden.MyCode == "-1")
						{
							Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn phải nhập bệnh viện chuyển đến", true);
							this.txtNoichuyenden.SelectAll();
							this.txtNoichuyenden.Focus();
							return false;
						}
					}
				}
				if (string.IsNullOrEmpty(this.txtTEN_BN.Text))
				{
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn phải nhập tên Bệnh nhân", true);
					this.txtTEN_BN.Focus();
					result = false;
				}
				else if (Utility.Int32Dbnull(this.txtTuoi.Text, 0) < 0)
				{
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Tuổi Bệnh nhân phải lớn hơn hoặc bằng không. Mời bạn kiểm tra lại", true);
					this.txtTuoi.Focus();
					result = false;
				}
				else if (this.cboPatientSex.SelectedIndex < 0)
				{
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn phải chọn giới tính của Bệnh nhân", true);
					this.cboPatientSex.Focus();
					result = false;
				}
				else
				{
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_BATNHAP_NGUOILIENHE_TREEM", "0", false) == "1")
					{
						if (globalVariables.SysDate.Year - this.dtpBOD.Value.Year <= 6 && Utility.DoTrim(this.txtNguoiLienhe.Text) == "")
						{
							if (Utility.AcceptQuestion("Bệnh nhân dưới 6 tuổi cần khai thác thêm thông tin người liên hệ. \n Bạn có muốn tạm dừng việc ghi dữ liệu không?", "Cảnh báo", true))
							{
								Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bắt buộc phải nhập người liên hệ đối với người bệnh dưới 6 tuổi", true);
								this.txtNguoiLienhe.Focus();
								return false;
							}
						}
					}
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_BATNHAP_DIACHI_BENHNHAN", "0", false) == "1")
					{
						if (Utility.DoTrim(this.txtDiachi.Text) == "")
						{
							Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn phải nhập địa chỉ Bệnh nhân", true);
							this.txtDiachi.Focus();
							return false;
						}
					}
					if (PropertyLib._KCBProperties.Hoikhikhongdangkyphongkham && this.grdRegExam.GetDataRows().Length <= 0 && this.cboKieuKham.SelectedIndex < 0 && this.pnlChonphongkham.Visible)
					{
						if (!Utility.AcceptQuestion("Bệnh nhân chưa có phòng khám. Bạn nên chọn một phòng khám cho Bệnh nhân trước khi lưu. Bạn có muốn tạm dừng để nhập thông tin phòng khám cho bệnh nhân không?\n Nhấn Yes để tạm dừng việc Ghi và chọn lại phòng khám.", "Cảnh báo", true))
						{
							return false;
						}
						this.txtExamtypeCode.Focus();
						this.txtExamtypeCode.Select();
					}
					if (this.grdRegExam.GetDataRows().Length <= 0 && Utility.Int32Dbnull(this.txtKieuKham.MyID, -1) < 0 && !this.pnlChonphongkham.Visible)
					{
						if (!Utility.AcceptQuestion("Bệnh nhân chưa có kiểu khám. Bạn nên chọn một kiểu khám cho Bệnh nhân trước khi lưu. Bạn có muốn tạm dừng để nhập thông tin phòng khám cho bệnh nhân không?\n Nhấn Yes để tạm dừng việc Ghi và chọn lại phòng khám.", "Cảnh báo", true))
						{
							return false;
						}
						this.txtKieuKham.Focus();
						this.txtKieuKham.Select();
					}
					if (Utility.Int32Dbnull(this.cboKieuKham.Value) > 0)
					{
						DmucDichvukcb dmucDichvukcb = ReadOnlyRecord<DmucDichvukcb>.FetchByID(Utility.Int32Dbnull(this.cboKieuKham.Value));
						if (dmucDichvukcb != null)
						{
							if (dmucDichvukcb.IdPhongkham < 0 && Utility.Int32Dbnull(this.txtPhongkham.MyID, -1) == -1)
							{
								Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn cần chọn phòng khám", true);
								this.txtPhongkham.Focus();
								return false;
							}
						}
					}
					result = this.isValidIdentifyNum();
				}
			}
			return result;
		}

		// Token: 0x06001819 RID: 6169 RVA: 0x002F0170 File Offset: 0x002EE370
		private bool IsValidBhyt()
		{
			bool result;
			if (string.IsNullOrEmpty(this.txtMaDtuong_BHYT.Text))
			{
				Utility.ShowMsg("Bạn phải nhập đối tượng đầu thẻ cho bảo hiểm không bỏ trống", "Thông báo", MessageBoxIcon.Asterisk);
				this.txtMaDtuong_BHYT.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtMaQuyenloi_BHYT.Text))
			{
				Utility.ShowMsg("Bạn phải nhập mã quyền lợi cho bảo hiểm không bỏ trống", "Thông báo");
				this.txtMaQuyenloi_BHYT.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtNoiDongtrusoKCBBD.Text))
			{
				Utility.ShowMsg("Bạn phải nhập nơi đăng ký ô thứ 3  cho bảo hiểm không bỏ trống", "Thông báo");
				this.txtNoiDongtrusoKCBBD.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtOthu4.Text))
			{
				Utility.ShowMsg("Bạn phải nhập nơi đăng ký ô thứ 4  cho bảo hiểm không bỏ trống", "Thông báo");
				this.txtOthu4.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtOthu5.Text))
			{
				Utility.ShowMsg("Bạn phải nhập nơi đăng ký ô thứ 5  cho bảo hiểm không bỏ trống", "Thông báo");
				this.txtOthu5.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtOthu6.Text))
			{
				Utility.ShowMsg("Bạn phải nhập nơi đăng ký ô thứ 6  cho bảo hiểm không bỏ trống", "Thông báo");
				this.txtOthu6.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtNoiphattheBHYT.Text))
			{
				Utility.ShowMsg("Bạn phải nhập nơi cấp thẻ  cho bảo hiểm không bỏ trống", "Thông báo", MessageBoxIcon.Asterisk);
				this.txtNoiphattheBHYT.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtNoiDKKCBBD.Text))
			{
				Utility.ShowMsg("Bạn phải nhập nơi đăng ký khám chữa bệnh ban đầu cho bảo hiểm không bỏ trống", "Thông báo");
				this.txtNoiDKKCBBD.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtClinicName.Text))
			{
				Utility.ShowMsg("Nơi đăng ký khám chữa bệnh ban đầu chưa tồn tại trong hệ thống", "Thông báo");
				frm_ThemnoiKCBBD frm_ThemnoiKCBBD = new frm_ThemnoiKCBBD();
				frm_ThemnoiKCBBD.m_dtDataThanhPho = globalVariables.gv_dtDmucDiachinh;
				frm_ThemnoiKCBBD.SetInfor(this.txtNoiDKKCBBD.Text, this.txtNoiphattheBHYT.Text);
				if (frm_ThemnoiKCBBD.ShowDialog() == DialogResult.OK)
				{
					this.txtNoiDKKCBBD.Text = "";
					this.txtNoiphattheBHYT.Text = "";
					this.txtNoiDKKCBBD.Text = frm_ThemnoiKCBBD.txtMa.Text.Trim();
					this.txtNoiphattheBHYT.Text = frm_ThemnoiKCBBD.txtMaThanhPho.Text.Trim();
					this.dtInsFromDate.Focus();
				}
				result = false;
			}
			else if (this.dtInsToDate.Value < this.dtInsFromDate.Value)
			{
				Utility.ShowMsg("Ngày hết hạn thẻ BHYT phải lớn hơn hoặc bằng ngày đăng ký thẻ BHYT", "Thông báo");
				this.dtInsToDate.Focus();
				result = false;
			}
			else if (this.dtInsFromDate.Value > globalVariables.SysDate)
			{
				Utility.ShowMsg("Ngày bắt đầu thẻ BHYT không thể lớn hơn ngày hiện tại", "Thông báo");
				this.dtInsFromDate.Focus();
				result = false;
			}
			else if (Convert.ToDateTime(this.dtInsToDate.Value.ToString("dd/MM/yyyy")) < Convert.ToDateTime(globalVariables.SysDate.ToString("dd/MM/yyyy")))
			{
				Utility.ShowMsg("Ngày hết hạn thẻ BHYT phải lớn hơn hoặc bằng ngày hiện tại", "Thông báo");
				this.dtInsToDate.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600181A RID: 6170 RVA: 0x002F0518 File Offset: 0x002EE718
		private void ModifyCommand()
		{
			this.cmdXoaKham.Enabled = (this.grdRegExam.RowCount > 0);
			this.cmdInPhieuKham.Enabled = (this.grdRegExam.RowCount > 0);
			this.cmdSave.Enabled = (Utility.DoTrim(this.txtTEN_BN.Text).Length > 0);
			this.ModifyButtonCommandRegExam();
			this.ModifyQms();
		}

		// Token: 0x0600181B RID: 6171 RVA: 0x002F058C File Offset: 0x002EE78C
		private void ModifyQms()
		{
			this.cmdStop.Enabled = !globalVariables.b_QMS_Stop;
			this.cmdStart.Enabled = globalVariables.b_QMS_Stop;
			this.cmdGoiSoKham.Enabled = !globalVariables.b_QMS_Stop;
			this.cmdXoaSoKham.Enabled = !globalVariables.b_QMS_Stop;
			this.txtSoQMS.Enabled = !globalVariables.b_QMS_Stop;
		}

		// Token: 0x0600181C RID: 6172 RVA: 0x002F05FC File Offset: 0x002EE7FC
		private void LaydanhsachdangkyKcb()
		{
			this.m_dtDangkyPhongkham = this._kcbDangky.LayDsachDvuKCB(this.txtMaLankham.Text, Utility.Int64Dbnull(this.txtMaBN.Text));
			Utility.SetDataSourceForDataGridEx(this.grdRegExam, this.m_dtDangkyPhongkham, false, true, "", "Id_kham desc");
			this.ModifyButtonCommandRegExam();
		}

		// Token: 0x0600181D RID: 6173 RVA: 0x002F065C File Offset: 0x002EE85C
		private void PerformAction()
		{
			action menAction = this.MEnAction;
			switch (menAction)
			{
			case action.Insert:
				this.InsertPatient();
				break;
			case action.Update:
				if (!this.InValiExistsBn())
				{
					return;
				}
				this.UpdatePatient();
				break;
			default:
				if (menAction == action.Add)
				{
					this.ThemLanKham();
				}
				break;
			}
			this.ModifyCommand();
			this.ModifyButtonCommandRegExam();
		}

		// Token: 0x0600181E RID: 6174 RVA: 0x002F06BC File Offset: 0x002EE8BC
		private bool InValiExistsBn()
		{
			bool result;
			try
			{
				if (string.IsNullOrEmpty(this.txtMaLankham.Text))
				{
					Utility.ShowMsg("Mã lần khám không bỏ trống", "Thông báo", MessageBoxIcon.Hand);
					this.txtMaLankham.Focus();
					this.txtMaLankham.SelectAll();
					result = false;
				}
				else
				{
					SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtMaLankham.Text));
					if (sqlQuery.GetRecordCount() <= 0)
					{
						Utility.ShowMsg("Mã lần khám này không tồn tại trong CSDL,Mời bạn xem lại", "Thông báo", MessageBoxIcon.Hand);
						this.txtMaLankham.Focus();
						this.txtMaLankham.SelectAll();
						result = false;
					}
					else
					{
						if (Utility.DecimaltoDbnull(this._objLuotkham.PtramBhyt, 0) != Utility.DecimaltoDbnull(this.txtPtramBHYT.Text))
						{
							KcbThanhtoanCollection kcbThanhtoanCollection = new Select().From(KcbThanhtoan.Schema).Where(KcbThanhtoan.Columns.IdBenhnhan).IsEqualTo(this._objLuotkham.IdBenhnhan).And(KcbThanhtoan.Columns.MaLuotkham).IsEqualTo(this._objLuotkham.MaLuotkham).And(KcbThanhtoan.Columns.PtramBhyt).IsEqualTo(Utility.DecimaltoDbnull(this._objLuotkham.PtramBhyt, 0)).ExecuteAsCollection<KcbThanhtoanCollection>();
							if (kcbThanhtoanCollection.Count > 0)
							{
								Utility.ShowMsg(string.Format("Bệnh nhân này đã thanh toán với mức BHYT {0}. Do đó hệ thống không cho phép bạn thay đổi phần trăm BHYT.\nMuốn thay đổi đề nghị bạn hủy hết các thanh toán", Utility.DecimaltoDbnull(this._objLuotkham.PtramBhyt, 0).ToString()));
								return false;
							}
						}
						result = true;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi kiểm tra hợp lệ dữ liệu trước khi cập nhật Bệnh nhân", ex);
				result = false;
			}
			return result;
		}

		// Token: 0x0600181F RID: 6175 RVA: 0x002F08C0 File Offset: 0x002EEAC0
		private string getLowerValue(string _value)
		{
			string text = "";
			string[] array = _value.Trim().ToLower().Split(new char[]
			{
				' '
			});
			foreach (string text2 in array)
			{
				if (text2.Trim() != "")
				{
					text = text + text2 + " ";
				}
			}
			return text.Trim();
		}

		// Token: 0x06001820 RID: 6176 RVA: 0x002F094C File Offset: 0x002EEB4C
		private string GetShortCut(string fullForm)
		{
			string result;
			try
			{
				string text = "";
				string text2 = fullForm.Trim() + " " + Utility.Bodau(fullForm);
				string[] array = text2.ToLower().Split(new char[]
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
				text += text3;
				foreach (string text4 in array)
				{
					if (text4.Trim() != "")
					{
						text += text4.Substring(0, 1);
					}
				}
				result = text.Trim();
			}
			catch
			{
				result = fullForm;
			}
			return result;
		}

		// Token: 0x06001821 RID: 6177 RVA: 0x002F0A68 File Offset: 0x002EEC68
		private void txtTuoi_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Tab)
			{
				this.cboPatientSex.Focus();
			}
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x002F0A94 File Offset: 0x002EEC94
		private void ChangeObjectRegion()
		{
			if (this._objDoituongKcb != null)
			{
				this._idDoituongKcb = this._objDoituongKcb.IdDoituongKcb;
				this._idLoaidoituongKcb = this._objDoituongKcb.IdLoaidoituongKcb;
				this._tenDoituongKcb = this._objDoituongKcb.TenDoituongKcb;
				this._ptramBhytCu = this._objDoituongKcb.PhantramTraituyen.Value;
				this._ptramBhytGocCu = this._ptramBhytCu;
				this.txtPtramBHYT.Text = this._objDoituongKcb.PhantramTraituyen.ToString();
				this.txtptramDauthe.Text = this._objDoituongKcb.PhantramTraituyen.ToString();
				if (this._objDoituongKcb.IdLoaidoituongKcb == 0)
				{
					this.pnlBHYT.Enabled = true;
					this.lblPtram.Text = "Mức hưởng:";
					this.TinhPtramBhyt();
					this.lblTuyenBHYT.Visible = true;
					this.NapThongtinDichvuKcb();
					this.txtMaDtuong_BHYT.SelectAll();
					this.txtMaDtuong_BHYT.Focus();
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_SUDUNG_QRCODE", "0", false) == "1")
					{
						this.txtQRCode.Visible = true;
						this.txtQRCode.Focus();
					}
				}
				else
				{
					this.lblTuyenBHYT.Visible = false;
					this.pnlBHYT.Enabled = false;
					this.lblPtram.Text = "Mức hưởng:";
					this.XoathongtinBHYT(PropertyLib._KCBProperties.XoaBHYT);
					this.NapThongtinDichvuKcb();
					this.txtTEN_BN.Focus();
				}
			}
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x002F0C54 File Offset: 0x002EEE54
		private void frm_KCB_DANGKY_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F3)
			{
				if (base.ActiveControl != null && base.ActiveControl.Name == this.txtTEN_BN.Name && Utility.DoTrim(this.txtTEN_BN.Text) != "")
				{
					frm_DSACH_BN_TKIEM frm_DSACH_BN_TKIEM = new frm_DSACH_BN_TKIEM(this.Args);
					frm_DSACH_BN_TKIEM.AutoSearch = true;
					frm_DSACH_BN_TKIEM.FillAndSearchData(false, "", "", Utility.DoTrim(this.txtTEN_BN.Text), "", "", "-1");
					if (frm_DSACH_BN_TKIEM.ShowDialog() == DialogResult.OK)
					{
						this.txtNoiDKKCBBD.Clear();
						this.txtNoiphattheBHYT.Clear();
						this.isAutoFinding = true;
						this.FindPatient(frm_DSACH_BN_TKIEM.IdBenhnhan.ToString());
						this.isAutoFinding = false;
					}
				}
				else if (base.ActiveControl != null && base.ActiveControl.Name == this.txtCMT.Name && Utility.DoTrim(this.txtCMT.Text) != "")
				{
					frm_DSACH_BN_TKIEM frm_DSACH_BN_TKIEM = new frm_DSACH_BN_TKIEM(this.Args);
					frm_DSACH_BN_TKIEM.AutoSearch = true;
					frm_DSACH_BN_TKIEM.FillAndSearchData(false, "", "", "", Utility.DoTrim(this.txtCMT.Text), "", "-1");
					if (frm_DSACH_BN_TKIEM.ShowDialog() == DialogResult.OK)
					{
						this.txtNoiDKKCBBD.Clear();
						this.txtNoiphattheBHYT.Clear();
						this.isAutoFinding = true;
						this.FindPatient(frm_DSACH_BN_TKIEM.IdBenhnhan.ToString());
						this.isAutoFinding = false;
					}
				}
				else if (base.ActiveControl != null && base.ActiveControl.Name == this.txtSoDT.Name && Utility.DoTrim(this.txtSoDT.Text) != "")
				{
					frm_DSACH_BN_TKIEM frm_DSACH_BN_TKIEM = new frm_DSACH_BN_TKIEM(this.Args);
					frm_DSACH_BN_TKIEM.AutoSearch = true;
					frm_DSACH_BN_TKIEM.FillAndSearchData(false, "", "", "", "", Utility.DoTrim(this.txtSoDT.Text), "-1");
					if (frm_DSACH_BN_TKIEM.ShowDialog() == DialogResult.OK)
					{
						this.txtNoiDKKCBBD.Clear();
						this.txtNoiphattheBHYT.Clear();
						this.isAutoFinding = true;
						this.FindPatient(frm_DSACH_BN_TKIEM.IdBenhnhan.ToString());
						this.isAutoFinding = false;
					}
				}
			}
			else if (e.Control && e.KeyCode == Keys.D)
			{
				this._maDoituongKcb = "DV";
				this.cboDoituongKCB.SelectedIndex = Utility.GetSelectedIndex(this.cboDoituongKCB, this._maDoituongKcb);
				this.txtQRCode.Visible = false;
			}
			else if (e.Control && e.KeyCode == Keys.B)
			{
				this._maDoituongKcb = "BHYT";
				this.cboDoituongKCB.SelectedIndex = Utility.GetSelectedIndex(this.cboDoituongKCB, this._maDoituongKcb);
			}
			else if (e.Control && e.KeyCode == Keys.Y)
			{
				this._maDoituongKcb = "YC";
				this.cboDoituongKCB.SelectedIndex = Utility.GetSelectedIndex(this.cboDoituongKCB, this._maDoituongKcb);
			}
			else if (e.Control && (e.KeyCode == Keys.C || e.KeyCode == Keys.P))
			{
				this.AllowTextChanged = false;
				this.txtDiachi._Text = this.txtDiachi_bhyt.Text;
				this.DiachiBNCu = this.DiachiBHYTCu;
				this.AllowTextChanged = true;
			}
			else
			{
				string a = globalVariables.SysDate.ToString("dd/MM/yyyy");
				if (e.Control && e.KeyCode == Keys.K)
				{
					if (!this.NotPayment(this.txtMaBN.Text.Trim(), ref a))
					{
						this.MEnAction = action.Add;
						this.SinhMaLanKham();
						this.LaydanhsachdangkyKcb();
						if (this.pnlChonphongkham.Visible)
						{
							this.txtExamtypeCode.Focus();
							this.txtExamtypeCode.Select();
						}
						else
						{
							this.txtKieuKham.Focus();
							this.txtKieuKham.Select();
						}
					}
					else if (a == globalVariables.SysDate.ToString("dd/MM/yyyy"))
					{
						Utility.ShowMsg("Bệnh nhân đang có lần khám chưa được thanh toán. Cần thanh toán hết các lần đến khám bệnh của Bệnh nhân trước khi thêm lần khám mới.Nhấn OK để hệ thống quay về trạng thái sửa thông tin BN");
						this.MEnAction = action.Update;
						this.AllowTextChanged = false;
						this.LoadThongtinBenhnhan();
						this.LaydanhsachdangkyKcb();
						this.txtTEN_BN.Focus();
					}
					else
					{
						Utility.ShowMsg("Bệnh nhân đang có lần khám chưa được thanh toán. Cần thanh toán hết các lần đến khám bệnh của Bệnh nhân trước khi thêm lần khám mới. Nhấn OK để hệ thống chuyển về trạng thái thêm mới Bệnh nhân");
						this.cmdThemMoiBN_Click(this.cmdThemMoiBN, new EventArgs());
					}
				}
				else
				{
					if (e.Control && e.KeyCode == Keys.F)
					{
						this.txtMaBN.SelectAll();
						this.txtMaBN.Focus();
					}
					if (e.KeyCode == Keys.F10)
					{
						this.LoadThongTinChoKham();
					}
					if (e.KeyCode == Keys.F1)
					{
						this.tabControl1.SelectedTab = this.tabControl1.TabPages[0];
					}
					else if (e.KeyCode == Keys.F2)
					{
						this.tabControl1.SelectedTab = this.tabControl1.TabPages[1];
					}
					else
					{
						if (e.KeyCode == Keys.F11)
						{
							Utility.ShowMsg(base.ActiveControl.Name);
						}
						if (e.KeyCode == Keys.F4)
						{
							this.cmdInPhieuKham.PerformClick();
						}
						if (e.KeyCode == Keys.Escape && base.ActiveControl != null && base.ActiveControl.GetType() != this.txtDantoc.GetType())
						{
							base.Close();
						}
						if (e.KeyCode == Keys.S && e.Control)
						{
							this.cmdSave.PerformClick();
						}
						if (e.KeyCode == Keys.T && e.Control)
						{
							this.cmdThanhToanKham.PerformClick();
						}
						if (e.KeyCode == Keys.N && e.Control)
						{
							this.cmdThemMoiBN.PerformClick();
						}
						if (e.KeyCode == Keys.Return)
						{
							this.ProcessTabKey(true);
						}
					}
				}
			}
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x002F135C File Offset: 0x002EF55C
		private void txtTEN_BN_TextChanged(object sender, EventArgs e)
		{
			try
			{
				this.cmdSave.Enabled = (Utility.DoTrim(this.txtTEN_BN.Text).Length > 0);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x002F13A8 File Offset: 0x002EF5A8
		private void txtCMT_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Control && e.KeyCode == Keys.Return && this.txtCMT.Text.Trim() != "")
			{
				this.FindPatientIDbyCMT(this.txtCMT.Text.Trim());
			}
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x002F1408 File Offset: 0x002EF608
		private void txtMaDtuong_BHYT_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				string text = string.Concat(new string[]
				{
					this.txtMaDtuong_BHYT.Text.Trim(),
					this.txtMaQuyenloi_BHYT.Text.Trim(),
					this.txtNoiphattheBHYT.Text.Trim(),
					this.txtOthu4.Text.Trim(),
					this.txtOthu5.Text.Trim(),
					this.txtOthu6.Text.Trim()
				});
				string text2 = this.txtNoiDongtrusoKCBBD.Text.Trim() + this.txtNoiDKKCBBD.Text.Trim();
				if (text.Length == 15 && text2.Length == 5)
				{
					this.FindPatientIDbyBhyt(text, text2);
				}
			}
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x002F14FC File Offset: 0x002EF6FC
		private void txtMaQuyenloi_BHYT_KeyDown(object sender, KeyEventArgs e)
		{
			this._hasjustpressBackKey = false;
			if (e.KeyCode == Keys.Return)
			{
				string text = string.Concat(new string[]
				{
					this.txtMaDtuong_BHYT.Text.Trim(),
					this.txtMaQuyenloi_BHYT.Text.Trim(),
					this.txtNoiphattheBHYT.Text.Trim(),
					this.txtOthu4.Text.Trim(),
					this.txtOthu5.Text.Trim(),
					this.txtOthu6.Text.Trim()
				});
				string text2 = this.txtNoiDongtrusoKCBBD.Text.Trim() + this.txtNoiDKKCBBD.Text.Trim();
				if (text.Length == 15 && text2.Length == 5)
				{
					this.FindPatientIDbyBhyt(text, text2);
				}
			}
			else if (e.KeyCode == Keys.Back)
			{
				this._hasjustpressBackKey = true;
				if (this.txtMaQuyenloi_BHYT.Text.Length <= 0)
				{
					this.txtMaDtuong_BHYT.Focus();
					this.txtMaDtuong_BHYT.Select(this.txtMaDtuong_BHYT.Text.Length, 0);
				}
			}
			else if (this.txtMaQuyenloi_BHYT.Text.Length == 1 && (char.IsDigit((char)e.KeyCode) || char.IsLetter((char)e.KeyCode)))
			{
				if (this.txtNoiphattheBHYT.Text.Length > 0)
				{
					this.txtNoiphattheBHYT.Focus();
					this.txtNoiphattheBHYT.SelectAll();
				}
			}
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x002F16C8 File Offset: 0x002EF8C8
		private void txtNoiDongtrusoKCBBD_KeyDown(object sender, KeyEventArgs e)
		{
			this._hasjustpressBackKey = false;
			if (e.KeyCode != Keys.Return)
			{
				if (e.KeyCode == Keys.Back)
				{
					this._hasjustpressBackKey = true;
					if (this.txtNoiDongtrusoKCBBD.Text.Length <= 0)
					{
						this.txtOthu6.Focus();
						this.txtOthu6.Select(this.txtOthu6.Text.Length, 0);
					}
				}
			}
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x002F1750 File Offset: 0x002EF950
		private void txtOthu4_KeyDown(object sender, KeyEventArgs e)
		{
			this._hasjustpressBackKey = false;
			if (e.KeyCode == Keys.Return)
			{
				string text = string.Concat(new string[]
				{
					this.txtMaDtuong_BHYT.Text.Trim(),
					this.txtMaQuyenloi_BHYT.Text.Trim(),
					this.txtNoiphattheBHYT.Text.Trim(),
					this.txtOthu4.Text.Trim(),
					this.txtOthu5.Text.Trim(),
					this.txtOthu6.Text.Trim()
				});
				string text2 = this.txtNoiDongtrusoKCBBD.Text.Trim() + this.txtNoiDKKCBBD.Text.Trim();
				if (text.Length == 15 && text2.Length == 5)
				{
					this.FindPatientIDbyBhyt(text, text2);
				}
			}
			else if (e.KeyCode == Keys.Back)
			{
				this._hasjustpressBackKey = true;
				if (this.txtOthu4.Text.Length <= 0)
				{
					this.txtNoiphattheBHYT.Focus();
					this.txtNoiphattheBHYT.Select(this.txtNoiphattheBHYT.Text.Length, 0);
				}
			}
		}

		// Token: 0x0600182A RID: 6186 RVA: 0x002F18A8 File Offset: 0x002EFAA8
		private void txtOthu5_KeyDown(object sender, KeyEventArgs e)
		{
			this._hasjustpressBackKey = false;
			if (e.KeyCode == Keys.Return)
			{
				string text = string.Concat(new string[]
				{
					this.txtMaDtuong_BHYT.Text.Trim(),
					this.txtMaQuyenloi_BHYT.Text.Trim(),
					this.txtNoiphattheBHYT.Text.Trim(),
					this.txtOthu4.Text.Trim(),
					this.txtOthu5.Text.Trim(),
					this.txtOthu6.Text.Trim()
				});
				string text2 = this.txtNoiDongtrusoKCBBD.Text.Trim() + this.txtNoiDKKCBBD.Text.Trim();
				if (text.Length == 15 && text2.Length == 5)
				{
					this.FindPatientIDbyBhyt(text, text2);
				}
			}
			else if (e.KeyCode == Keys.Back)
			{
				this._hasjustpressBackKey = true;
				if (this.txtOthu5.Text.Length <= 0)
				{
					this.txtOthu4.Focus();
					this.txtOthu4.Select(this.txtOthu4.Text.Length, 0);
				}
			}
		}

		// Token: 0x0600182B RID: 6187 RVA: 0x002F1A00 File Offset: 0x002EFC00
		private void txtOthu6_KeyDown(object sender, KeyEventArgs e)
		{
			this._hasjustpressBackKey = false;
			if (e.KeyCode == Keys.Return)
			{
				if (!(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_KIEMTRA20KYTU_BHYT", "0", false) == "1"))
				{
					string text = string.Concat(new string[]
					{
						this.txtMaDtuong_BHYT.Text.Trim(),
						this.txtMaQuyenloi_BHYT.Text.Trim(),
						this.txtNoiphattheBHYT.Text.Trim(),
						this.txtOthu4.Text.Trim(),
						this.txtOthu5.Text.Trim(),
						this.txtOthu6.Text.Trim()
					});
					string text2 = this.txtNoiDongtrusoKCBBD.Text.Trim() + this.txtNoiDKKCBBD.Text.Trim();
					if (text.Length == 15 && text2.Length == 5)
					{
						this.FindPatientIDbyBhyt(text, text2);
					}
				}
			}
			else if (e.KeyCode == Keys.Back)
			{
				this._hasjustpressBackKey = true;
				if (this.txtOthu6.Text.Length <= 0)
				{
					this.txtOthu5.Focus();
					this.txtOthu5.Select(this.txtOthu5.Text.Length, 0);
				}
			}
		}

		// Token: 0x0600182C RID: 6188 RVA: 0x002F1B7C File Offset: 0x002EFD7C
		private void txtNoiDKKCBBD_KeyDown(object sender, KeyEventArgs e)
		{
			this._hasjustpressBackKey = false;
			if (e.KeyCode == Keys.Return)
			{
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_KIEMTRA20KYTU_BHYT", "0", false) == "1")
				{
					string text = string.Concat(new string[]
					{
						this.txtMaDtuong_BHYT.Text.Trim(),
						this.txtMaQuyenloi_BHYT.Text.Trim(),
						this.txtNoiphattheBHYT.Text.Trim(),
						this.txtOthu4.Text.Trim(),
						this.txtOthu5.Text.Trim(),
						this.txtOthu6.Text.Trim()
					});
					string text2 = this.txtNoiDongtrusoKCBBD.Text.Trim() + this.txtNoiDKKCBBD.Text.Trim();
					if (text.Length == 15 && text2.Length == 5)
					{
						this.FindPatientIDbyBhyt(text, text2);
					}
					return;
				}
			}
			if (e.KeyCode == Keys.Back)
			{
				this._hasjustpressBackKey = true;
				if (this.txtNoiDKKCBBD.Text.Length <= 0)
				{
					this.txtNoiDongtrusoKCBBD.Focus();
					this.txtNoiDongtrusoKCBBD.Select(this.txtNoiDongtrusoKCBBD.Text.Length, 0);
				}
			}
		}

		// Token: 0x0600182D RID: 6189 RVA: 0x002F1CF8 File Offset: 0x002EFEF8
		private void lnkThem_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			frm_ThemnoiKCBBD frm_ThemnoiKCBBD = new frm_ThemnoiKCBBD();
			frm_ThemnoiKCBBD.m_dtDataThanhPho = globalVariables.gv_dtDmucDiachinh;
			frm_ThemnoiKCBBD.SetInfor(this.txtNoiDKKCBBD.Text, this.txtNoiphattheBHYT.Text);
			if (frm_ThemnoiKCBBD.ShowDialog() == DialogResult.OK)
			{
				this.txtNoiDKKCBBD.Text = "";
				this.txtNoiphattheBHYT.Text = "";
				this.txtNoiDKKCBBD.Text = frm_ThemnoiKCBBD.txtMa.Text.Trim();
				this.txtNoiphattheBHYT.Text = frm_ThemnoiKCBBD.txtMaThanhPho.Text.Trim();
				this.dtInsFromDate.Focus();
			}
		}

		// Token: 0x0600182E RID: 6190 RVA: 0x002F1DAC File Offset: 0x002EFFAC
		private void txtKieuKham_Enter(object sender, EventArgs e)
		{
			if (THU_VIEN_CHUNG.IsNgoaiGio())
			{
				this.Text = "Bệnh nhân đang khám dịch vụ ngoài giờ";
			}
		}

		// Token: 0x0600182F RID: 6191 RVA: 0x002F1DD4 File Offset: 0x002EFFD4
		private void txtPhongkham_Enter(object sender, EventArgs e)
		{
			if (THU_VIEN_CHUNG.IsNgoaiGio())
			{
				this.Text = "Bệnh nhân đang khám dịch vụ ngoài giờ";
			}
		}

		// Token: 0x06001830 RID: 6192 RVA: 0x002F1DFC File Offset: 0x002EFFFC
		private bool isQMSActive(string name)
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

		// Token: 0x06001831 RID: 6193 RVA: 0x002F1E84 File Offset: 0x002F0084
		private void frm_KCB_DANGKY_FormClosing(object sender, FormClosingEventArgs e)
		{
			try
			{
				Utility.FreeLockObject(this.m_strMaluotkham);
				this.ResetLuotkham();
				if (PropertyLib._HISQMSProperties.IsQMS)
				{
					new Update(KcbQm.Schema).Set(KcbQm.Columns.TrangThai).EqualTo(0).Set(KcbQm.Columns.MaQuay).EqualTo(string.Empty).Where(KcbQm.Columns.TrangThai).IsEqualTo(1).And(KcbQm.Columns.MaQuay).IsEqualTo(PropertyLib._HISQMSProperties.MaQuay).AndExpression(KcbQm.Columns.MaDoituongKcb).IsEqualTo("ALL").Or(KcbQm.Columns.MaDoituongKcb).IsEqualTo(PropertyLib._HISQMSProperties.MaDoituongKCB).CloseExpression().And(KcbQm.Columns.UuTien).IsEqualTo(this.chkUuTien.Checked ? 1 : 0).And(KcbQm.Columns.LoaiQms).IsEqualTo(PropertyLib._HISQMSProperties.LoaiQMS).And(KcbQm.Columns.MaKhoakcb).IsEqualTo(globalVariables.MA_KHOA_THIEN).Execute();
					if (this._QMSScreen != null && !this.isQMSActive(this._QMSScreen.Name))
					{
						this._QMSScreen.Close();
						this._QMSScreen.Dispose();
						this._QMSScreen = null;
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001832 RID: 6194 RVA: 0x002F2028 File Offset: 0x002F0228
		private void ShowQmsOnScreen2()
		{
			try
			{
				Screen[] allScreens = Screen.AllScreens;
				IEnumerable<Screen> source = from mh in Screen.AllScreens
				select mh;
				if (PropertyLib._HISQMSProperties.TestMode || source.Count<Screen>() >= 2)
				{
					this._QMSScreen = new frm_ScreenSoKham();
					if (!this.isQMSActive(this._QMSScreen.Name))
					{
						if (PropertyLib._HISQMSProperties.TestMode)
						{
							this._QMSScreen.FormBorderStyle = FormBorderStyle.Sizable;
							this._QMSScreen.Size = new Size(200, 200);
						}
						else
						{
							this._QMSScreen.FormBorderStyle = FormBorderStyle.None;
						}
						if (source.Count<Screen>() >= 2)
						{
							this._QMSScreen.Left = allScreens[1].Bounds.Width;
							this._QMSScreen.Top = allScreens[1].Bounds.Height;
							this._QMSScreen.StartPosition = FormStartPosition.CenterScreen;
							this._QMSScreen.Location = allScreens[1].Bounds.Location;
							Point location = new Point(allScreens[1].Bounds.Location.X, allScreens[1].Bounds.Location.Y);
							this._QMSScreen.Location = location;
						}
						else
						{
							this._QMSScreen.Left = 0;
							this._QMSScreen.Top = 0;
							this._QMSScreen.StartPosition = FormStartPosition.Manual;
						}
						if (!PropertyLib._HISQMSProperties.TestMode)
						{
							this._QMSScreen.WindowState = FormWindowState.Maximized;
						}
						else
						{
							this._QMSScreen.WindowState = FormWindowState.Normal;
						}
						this._QMSScreen.Show();
						this.txtSoQMS_TextChanged(this.txtSoQMS, new EventArgs());
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001833 RID: 6195 RVA: 0x002F2250 File Offset: 0x002F0450
		private void ShowScreen()
		{
			try
			{
				if (PropertyLib._HISQMSProperties == null)
				{
					PropertyLib._HISQMSProperties = PropertyLib.GetHISQMSProperties();
				}
				if (PropertyLib._HISQMSProperties != null)
				{
					if (PropertyLib._HISQMSProperties.IsQMS)
					{
						if (!globalVariables.b_QMS_Stop)
						{
							this.ShowQmsOnScreen2();
							this.LaySokham(2);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x002F22E4 File Offset: 0x002F04E4
		private void SetActionStatus()
		{
			this.lblStatus.Text = ((this.MEnAction == action.Insert) ? "BỆNH NHÂN MỚI" : ((this.MEnAction == action.Add) ? "THÊM LẦN KHÁM" : "CẬP NHẬT"));
			if (this._objLuotkham != null)
			{
				if (this.MEnAction == action.Insert || this.MEnAction == action.Add)
				{
					this.dtpBOD_TextChanged(this.dtpBOD, new EventArgs());
				}
				else
				{
					this.txtTuoi.Text = Utility.sDbnull(this._objLuotkham.Tuoi, "0");
				}
				UIAction.SetText(this.lblLoaituoi, (this._objLuotkham.LoaiTuoi == 0) ? "" : ((this._objLuotkham.LoaiTuoi == 1) ? "Tháng" : "Tuần"));
			}
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x002F23CC File Offset: 0x002F05CC
		private void CauHinhKCB()
		{
			this.dtpBOD.Value = globalVariables.SysDate;
			this.dtpBOD.CustomFormat = (PropertyLib._KCBProperties.Nhapngaythangnamsinh ? "dd/MM/yyyy HH:mm" : "yyyy");
			this.txtTuoi.Enabled = (this.dtpBOD.CustomFormat == "yyyy");
			this.lblLoaituoi.Visible = (this.dtpBOD.CustomFormat != "yyyy");
			this.mnuBOD.Checked = (this.dtpBOD.CustomFormat != "yyyy");
			if (PropertyLib._KCBProperties != null)
			{
				this.chkTudongthemmoi.Checked = PropertyLib._KCBProperties.Tudongthemmoi;
				this.grdRegExam.RootTable.Columns["colThanhtoan"].Visible = (PropertyLib._KCBProperties.Chophepthanhtoan && (PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Trenluoi || PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Cahai));
				this.grdRegExam.RootTable.Columns["colDelete"].Visible = (PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Trenluoi || PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Cahai);
				this.grdRegExam.RootTable.Columns["colIn"].Visible = (PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Trenluoi || PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Cahai);
				this.pnlnutchucnang.Visible = (PropertyLib._KCBProperties.Kieuhienthi != Kieuhienthi.Trenluoi);
				this.pnlnutchucnang.Height = ((PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Trenluoi) ? 0 : 33);
				this.pnlChonKieukham.Visible = !PropertyLib._KCBProperties.GoMaDvu;
				this.pnlChonphongkham.Visible = PropertyLib._KCBProperties.GoMaDvu;
			}
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x002F25D0 File Offset: 0x002F07D0
		private void CauHinhQms()
		{
			if (PropertyLib._HISQMSProperties != null)
			{
				if (PropertyLib._HISQMSProperties.IsQMS)
				{
					this.pnlTieuDe.SendToBack();
				}
				else
				{
					this.pnlTieuDe.BringToFront();
				}
				this.pThongTinQMS.Enabled = (PropertyLib._HISQMSProperties.IsQMS && this.Nhieuhon2Manhinh());
				if (this.b_HasLoaded)
				{
					if (!PropertyLib._HISQMSProperties.IsQMS)
					{
						this.Try2StopQms();
					}
					else
					{
						this.Try2StopQms();
						this.ShowScreen();
					}
					this._currentQms = PropertyLib._HISQMSProperties.IsQMS;
				}
			}
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x002F2688 File Offset: 0x002F0888
		private void Try2StopQms()
		{
			try
			{
				if (this._QMSScreen != null)
				{
					new Update(KcbQm.Schema).Set(KcbQm.Columns.TrangThai).EqualTo(0).Set(KcbQm.Columns.MaQuay).EqualTo(string.Empty).Where(KcbQm.Columns.TrangThai).IsEqualTo(1).And(KcbQm.Columns.MaQuay).IsEqualTo(PropertyLib._HISQMSProperties.MaQuay).And(KcbQm.Columns.MaKhoakcb).IsEqualTo(globalVariables.MA_KHOA_THIEN).AndExpression(KcbQm.Columns.MaDoituongKcb).IsEqualTo("ALL").Or(KcbQm.Columns.MaDoituongKcb).IsEqualTo(PropertyLib._HISQMSProperties.MaDoituongKCB).CloseExpression().And(KcbQm.Columns.UuTien).IsEqualTo(this.chkUuTien.Checked ? 1 : 0).And(KcbQm.Columns.LoaiQms).IsEqualTo(PropertyLib._HISQMSProperties.LoaiQMS).Execute();
					if (this._QMSScreen != null && !this.isQMSActive(this._QMSScreen.Name))
					{
						this._QMSScreen.Close();
						this._QMSScreen.Dispose();
						this._QMSScreen = null;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06001838 RID: 6200 RVA: 0x002F2810 File Offset: 0x002F0A10
		private void cmdStop_Click(object sender, EventArgs e)
		{
			globalVariables.b_QMS_Stop = true;
			try
			{
				if (this._QMSScreen != null && !this.isQMSActive(this._QMSScreen.Name))
				{
					this._QMSScreen.Close();
					this._QMSScreen.Dispose();
					this._QMSScreen = null;
				}
				if (PropertyLib._HISQMSProperties.IsQMS)
				{
					Utility.EnableButton(this.cmdStop, false);
					new Update(KcbQm.Schema).Set(KcbQm.Columns.TrangThai).EqualTo(0).Set(KcbQm.Columns.MaQuay).EqualTo(string.Empty).Where(KcbQm.Columns.MaQuay).IsEqualTo(PropertyLib._HISQMSProperties.MaQuay).And(KcbQm.Columns.MaKhoakcb).IsEqualTo(globalVariables.MA_KHOA_THIEN).AndExpression(KcbQm.Columns.MaDoituongKcb).IsEqualTo("ALL").Or(KcbQm.Columns.MaDoituongKcb).IsEqualTo(PropertyLib._HISQMSProperties.MaDoituongKCB).CloseExpression().And(KcbQm.Columns.UuTien).IsEqualTo(this.chkUuTien.Checked ? 1 : 0).And(KcbQm.Columns.LoaiQms).IsEqualTo(PropertyLib._HISQMSProperties.LoaiQMS).And(KcbQm.Columns.TrangThai).IsEqualTo(1).Execute();
					Thread.Sleep(200);
					Utility.EnableButton(this.cmdStop, true);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
			this.ModifyQms();
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x002F29CC File Offset: 0x002F0BCC
		private void cmdStart_Click(object sender, EventArgs e)
		{
			globalVariables.b_QMS_Stop = false;
			this.ShowQmsOnScreen2();
			this.ModifyQms();
		}

		// Token: 0x0600183A RID: 6202 RVA: 0x002F29E4 File Offset: 0x002F0BE4
		private void txtSoDT_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				if (this.pnlChonphongkham.Visible)
				{
					this.txtExamtypeCode.Focus();
					this.txtExamtypeCode.Select();
				}
				else
				{
					this.txtKieuKham.Focus();
					this.txtKieuKham.Select();
				}
			}
		}

		// Token: 0x0600183B RID: 6203 RVA: 0x002F2A4C File Offset: 0x002F0C4C
		private void lnkRestoreIgnoreQMS_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			frm_SoKham_GoiLai frm_SoKham_GoiLai = new frm_SoKham_GoiLai();
			frm_SoKham_GoiLai._OnActiveQMS += this.frm__OnActiveQMS;
			frm_SoKham_GoiLai.ShowDialog();
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x002F2A7C File Offset: 0x002F0C7C
		private void frm__OnActiveQMS()
		{
			try
			{
				this.blnManual = true;
				Utility.EnableButton(this.cmdGoiSoKham, false);
				Utility.WaitNow(this);
				new Update(KcbQm.Schema).Set(KcbQm.Columns.TrangThai).EqualTo(0).Set(KcbQm.Columns.MaQuay).EqualTo(string.Empty).Where(KcbQm.Columns.SoQms).IsEqualTo(Utility.Int32Dbnull(this.txtSoQMS.Text)).And(KcbQm.Columns.MaKhoakcb).IsEqualTo(globalVariables.MA_KHOA_THIEN).And(KcbQm.Columns.TrangThai).IsEqualTo(1).And(KcbQm.Columns.MaQuay).IsEqualTo(PropertyLib._HISQMSProperties.MaQuay).AndExpression(KcbQm.Columns.MaDoituongKcb).IsEqualTo("ALL").Or(KcbQm.Columns.MaDoituongKcb).IsEqualTo(PropertyLib._HISQMSProperties.MaDoituongKCB).CloseExpression().And(KcbQm.Columns.UuTien).IsEqualTo(this.chkUuTien.Checked ? 1 : 0).And(KcbQm.Columns.LoaiQms).IsEqualTo(PropertyLib._HISQMSProperties.LoaiQMS).Execute();
				this.LaySokham(2);
				DmucDichvukcb dmucDichvukcb = ReadOnlyRecord<DmucDichvukcb>.FetchByID(this.QMS_IdDichvuKcb);
				if (dmucDichvukcb != null)
				{
					this.txtKieuKham.SetId(dmucDichvukcb.IdKieukham);
					this.txtPhongkham.SetId(dmucDichvukcb.IdPhongkham);
					this.txtExamtypeCode.SetCode(dmucDichvukcb.MaDichvukcb);
					this.cboKieuKham.Text = dmucDichvukcb.TenDichvukcb;
				}
				Thread.Sleep(Utility.Int32Dbnull(1000U * PropertyLib._HISQMSProperties.ThoiGianCho, 100));
				Utility.DefaultNow(this);
				Utility.EnableButton(this.cmdGoiSoKham, true);
			}
			catch (Exception)
			{
				Utility.DefaultNow(this);
				Utility.EnableButton(this.cmdGoiSoKham, true);
			}
			finally
			{
				Utility.DefaultNow(this);
				Utility.EnableButton(this.cmdGoiSoKham, true);
			}
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x002F2CD4 File Offset: 0x002F0ED4
		private void txtSoQMS_TextChanged(object sender, EventArgs e)
		{
			this._QMSScreen.SetQmsValue(this.txtSoQMS.Text, this.chkUuTien.Checked ? 1 : 0);
		}

		// Token: 0x0600183E RID: 6206 RVA: 0x002F2D00 File Offset: 0x002F0F00
		private void cmdGoiSoKham_Click(object sender, EventArgs e)
		{
			try
			{
				this.blnManual = true;
				Utility.EnableButton(this.cmdGoiSoKham, false);
				Utility.WaitNow(this);
				new Update(KcbQm.Schema).Set(KcbQm.Columns.TrangThai).EqualTo(3).Where(KcbQm.Columns.SoQms).IsEqualTo(Utility.Int32Dbnull(this.txtSoQMS.Text)).And(KcbQm.Columns.MaKhoakcb).IsEqualTo(globalVariables.MA_KHOA_THIEN).And(KcbQm.Columns.TrangThai).IsEqualTo(1).And(KcbQm.Columns.MaQuay).IsEqualTo(PropertyLib._HISQMSProperties.MaQuay).AndExpression(KcbQm.Columns.MaDoituongKcb).IsEqualTo("ALL").Or(KcbQm.Columns.MaDoituongKcb).IsEqualTo(PropertyLib._HISQMSProperties.MaDoituongKCB).CloseExpression().And(KcbQm.Columns.UuTien).IsEqualTo(this.chkUuTien.Checked ? 1 : 0).And(KcbQm.Columns.LoaiQms).IsEqualTo(PropertyLib._HISQMSProperties.LoaiQMS).Execute();
				this.LaySokham(2);
				DmucDichvukcb dmucDichvukcb = ReadOnlyRecord<DmucDichvukcb>.FetchByID(this.QMS_IdDichvuKcb);
				if (dmucDichvukcb != null)
				{
					this.txtKieuKham.SetId(dmucDichvukcb.IdKieukham);
					this.txtPhongkham.SetId(dmucDichvukcb.IdPhongkham);
					this.txtExamtypeCode.SetCode(dmucDichvukcb.MaDichvukcb);
					this.cboKieuKham.Text = dmucDichvukcb.TenDichvukcb;
				}
				Thread.Sleep(Utility.Int32Dbnull(1000U * PropertyLib._HISQMSProperties.ThoiGianCho, 100));
				Utility.DefaultNow(this);
				Utility.EnableButton(this.cmdGoiSoKham, true);
			}
			catch (Exception)
			{
				Utility.DefaultNow(this);
				Utility.EnableButton(this.cmdGoiSoKham, true);
			}
			finally
			{
				Utility.DefaultNow(this);
				Utility.EnableButton(this.cmdGoiSoKham, true);
			}
		}

		// Token: 0x0600183F RID: 6207 RVA: 0x002F2F44 File Offset: 0x002F1144
		private void cmdXoaSoKham_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn hủy số khám {0} hay không? Nếu hủy hệ thống tự động nhảy tới số kế tiếp(Bạn có thể khôi phục lại số đã bỏ qua hoặc hủy bằng cách chọn vào mục Khôi phục số khám bị bỏ qua, hủy...)", this.txtSoQMS.Text), "Xác nhận hủy số khám", true))
				{
					Utility.EnableButton(this.cmdXoaSoKham, false);
					Utility.WaitNow(this);
					new Update(KcbQm.Schema).Set(KcbQm.Columns.TrangThai).EqualTo(4).Where(KcbQm.Columns.SoQms).IsEqualTo(Utility.Int32Dbnull(this.txtSoQMS.Text)).And(KcbQm.Columns.MaKhoakcb).IsEqualTo(globalVariables.MA_KHOA_THIEN).And(KcbQm.Columns.TrangThai).IsEqualTo(1).AndExpression(KcbQm.Columns.MaDoituongKcb).IsEqualTo("ALL").Or(KcbQm.Columns.MaDoituongKcb).IsEqualTo(PropertyLib._HISQMSProperties.MaDoituongKCB).CloseExpression().And(KcbQm.Columns.UuTien).IsEqualTo(this.chkUuTien.Checked ? 1 : 0).And(KcbQm.Columns.LoaiQms).IsEqualTo(PropertyLib._HISQMSProperties.LoaiQMS).Execute();
					this.LaySokham(2);
					Thread.Sleep(50);
					Utility.DefaultNow(this);
					Utility.EnableButton(this.cmdXoaSoKham, true);
				}
			}
			catch (Exception)
			{
				Utility.DefaultNow(this);
				Utility.EnableButton(this.cmdGoiSoKham, true);
			}
			finally
			{
				Utility.DefaultNow(this);
				Utility.EnableButton(this.cmdGoiSoKham, true);
			}
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x002F310C File Offset: 0x002F130C
		private void LaySokham(int status)
		{
			try
			{
				if (PropertyLib._HISQMSProperties.TestMode || this.b_HasSecondScreen)
				{
					int num = Utility.Int32Dbnull(this.txtSoQMS.Text);
					this.QMS_IdDichvuKcb = -1;
					this.IdQMS = -1;
					string text = Utility.sDbnull(num);
					if (!globalVariables.b_QMS_Stop)
					{
						if (globalVariables.MA_KHOA_THIEN == "KYC")
						{
							this._KCB_QMS.LaySoKhamQMS(PropertyLib._HISQMSProperties.MaQuay, globalVariables.MA_KHOA_THIEN, PropertyLib._HISQMSProperties.MaDoituongKCB, ref num, ref this.QMS_IdDichvuKcb, ref this.IdQMS, 0, 0, PropertyLib._HISQMSProperties.LoaiQMS_bo);
						}
						else
						{
							int num2 = 0;
							if (PropertyLib._HISQMSProperties.Chopheplaysouutien)
							{
								SqlQuery sqlQuery = new Select().From(KcbQm.Schema).Where(KcbQm.Columns.MaKhoakcb).IsEqualTo(globalVariables.MA_KHOA_THIEN).And(KcbQm.Columns.TrangThai).In(new object[]
								{
									0,
									1
								}).AndExpression(KcbQm.Columns.MaDoituongKcb).IsEqualTo("ALL").Or(KcbQm.Columns.MaDoituongKcb).IsEqualTo(PropertyLib._HISQMSProperties.MaDoituongKCB).CloseExpression().And(KcbQm.Columns.UuTien).IsEqualTo(1).And(KcbQm.Columns.LoaiQms).IsEqualTo(PropertyLib._HISQMSProperties.LoaiQMS);
								num2 = ((sqlQuery.GetRecordCount() > 0) ? 1 : 0);
							}
							if (PropertyLib._HISQMSProperties.Chilaysouutien)
							{
								num2 = 1;
							}
							if (!PropertyLib._HISQMSProperties.Chopheplaysouutien)
							{
								num2 = 0;
							}
							this.chkUuTien.Checked = (num2 == 1);
							Utility.SetMsg(this.lblQMS, (num2 == 1) ? "SỐ ƯU TIÊN" : ((num2 == 0) ? "SỐ THƯỜNG" : PropertyLib._HISQMSProperties.TenLoaiQMS), num2 == 1);
							this._KCB_QMS.LaySoKhamQMS(PropertyLib._HISQMSProperties.MaQuay, globalVariables.MA_KHOA_THIEN, PropertyLib._HISQMSProperties.MaDoituongKCB, ref num, ref this.QMS_IdDichvuKcb, ref this.IdQMS, (byte)num2, PropertyLib._HISQMSProperties.LoaiQMS, PropertyLib._HISQMSProperties.LoaiQMS_bo);
						}
					}
					if (num < 10)
					{
						text = Utility.FormatNumberToString(num, "00");
					}
					else
					{
						text = Utility.sDbnull(num);
					}
					int num3 = Utility.Int32Dbnull(this.txtTS.Text);
					string text2 = Utility.sDbnull(num3);
					StoredProcedure storedProcedure = SPs.QmsGetQMSCount(globalVariables.MA_KHOA_THIEN, PropertyLib._HISQMSProperties.MaDoituongKCB, new int?(num3), new int?(PropertyLib._HISQMSProperties.LoaiQMS), new byte?(0));
					storedProcedure.Execute();
					num3 = Utility.Int32Dbnull(storedProcedure.OutputValues[0]);
					int num4 = 0;
					storedProcedure = SPs.QmsGetQMSCount(globalVariables.MA_KHOA_THIEN, "ALL", new int?(num4), new int?(PropertyLib._HISQMSProperties.LoaiQMS), new byte?(1));
					storedProcedure.Execute();
					num4 = Utility.Int32Dbnull(storedProcedure.OutputValues[0]);
					if (!PropertyLib._HISQMSProperties.Chopheplaysouutien)
					{
						num4 = 0;
					}
					int num5 = num3 + num4;
					if (PropertyLib._HISQMSProperties.Chilaysouutien)
					{
						num5 = num4;
					}
					UIAction.SetTextStatus(this.txtSoQMS, text, this.chkUuTien.Checked ? Color.Red : this.txtTS.ForeColor);
					if (num5 < 10)
					{
						text = Utility.FormatNumberToString(num5, "00");
					}
					else
					{
						text = Utility.sDbnull(num5);
					}
					this.txtTS.Text = Utility.sDbnull(text);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001841 RID: 6209 RVA: 0x002F3518 File Offset: 0x002F1718
		private void AutoLoadKieuKham()
		{
			try
			{
				if ((Utility.Int32Dbnull(this.txtIDKieuKham.Text, -1) == -1 || Utility.Int32Dbnull(this.txtIDPkham.Text, -1) == -1) && !this.pnlChonKieukham.Visible)
				{
					this.cboKieuKham.Text = "CHỌN PHÒNG KHÁM";
					this.cboKieuKham.SelectedIndex = -1;
				}
				else
				{
					DataRow[] array;
					if (!this.pnlChonKieukham.Visible)
					{
						array = this.m_dtDanhsachDichvuKCB.Select(string.Concat(new string[]
						{
							"(ma_doituong_kcb='ALL' OR ma_doituong_kcb='",
							this.MA_DTUONG,
							"') AND id_kieukham= ",
							this.txtIDKieuKham.Text.Trim(),
							" AND  id_phongkham = ",
							this.txtIDPkham.Text.Trim()
						}));
						if (array.Length <= 0)
						{
							array = this.m_dtDanhsachDichvuKCB.Select(string.Concat(new string[]
							{
								"(ma_doituong_kcb='ALL' OR ma_doituong_kcb='",
								this.MA_DTUONG,
								"') AND id_kieukham=",
								this.txtIDKieuKham.Text.Trim(),
								" AND id_phongkham = '-1' "
							}));
						}
					}
					else
					{
						array = this.m_dtDanhsachDichvuKCB.Select(string.Concat(new string[]
						{
							"(ma_doituong_kcb='ALL' OR ma_doituong_kcb='",
							this.MA_DTUONG,
							"') AND id_kieukham= ",
							Utility.sDbnull(this.txtKieuKham.MyID),
							" AND  id_phongkham = ",
							Utility.sDbnull(this.txtPhongkham.MyID)
						}));
					}
					if (array.Length <= 0)
					{
						this.cboKieuKham.Text = "CHỌN PHÒNG KHÁM";
						this.cboKieuKham.SelectedIndex = -1;
					}
					else
					{
						this.cboKieuKham.Text = array[0][DmucDichvukcb.Columns.TenDichvukcb].ToString();
						this.txtIDPkham.Text = array[0][DmucDichvukcb.Columns.IdPhongkham].ToString();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.AutoLoad = false;
			}
		}

		// Token: 0x06001842 RID: 6210 RVA: 0x002F378C File Offset: 0x002F198C
		private void setMsg(UIStatusBarPanel item, string msg, bool isError)
		{
			try
			{
				item.Text = msg;
				if (isError)
				{
					item.FormatStyle.ForeColor = Color.Red;
				}
				else
				{
					item.FormatStyle.ForeColor = Color.DarkBlue;
				}
				Application.DoEvents();
			}
			catch
			{
			}
		}

		// Token: 0x06001843 RID: 6211 RVA: 0x002F37F0 File Offset: 0x002F19F0
		private void TudongthemDiachinh_test(string value)
		{
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x002F3800 File Offset: 0x002F1A00
		private void cmdInPhieuKham_Click(object sender, EventArgs e)
		{
			this.InPhieu();
		}

		// Token: 0x06001845 RID: 6213 RVA: 0x002F380C File Offset: 0x002F1A0C
		private void InPhieu()
		{
			try
			{
				if (Utility.isValidGrid(this.grdRegExam))
				{
					if (this.grdRegExam.GetDataRows().Any<GridEXRow>() && this.grdRegExam.CurrentRow.RowType == RowType.Record)
					{
						if (PropertyLib._MayInProperties.KieuInPhieuKCB == KieuIn.Innhiet)
						{
							this.InPhieuKCB();
						}
						else
						{
							this.InphieuKham();
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi in phiếu khám\n" + ex.Message);
			}
		}

		// Token: 0x06001846 RID: 6214 RVA: 0x002F38B0 File Offset: 0x002F1AB0
		private int GetrealRegID()
		{
			int num = Utility.Int32Dbnull(this.grdRegExam.CurrentRow.Cells[KcbDangkyKcb.IdKhamColumn.ColumnName].Value, -1);
			int num2 = Utility.Int32Dbnull(this.grdRegExam.CurrentRow.Cells[KcbDangkyKcb.IdChaColumn.ColumnName].Value, -1);
			int num3 = Utility.Int32Dbnull(this.grdRegExam.CurrentRow.Cells[KcbDangkyKcb.LaPhidichvukemtheoColumn.ColumnName].Value, -1);
			int result;
			if (num3 == 1)
			{
				foreach (GridEXRow gridEXRow in this.grdRegExam.GetDataRows())
				{
					if (Utility.Int32Dbnull(gridEXRow.Cells[KcbDangkyKcb.IdKhamColumn.ColumnName].Value, -1) == num2)
					{
						return Utility.Int32Dbnull(gridEXRow.Cells[KcbDangkyKcb.IdKhamColumn.ColumnName].Value, -1);
					}
				}
				result = num;
			}
			else
			{
				result = num;
			}
			return result;
		}

		// Token: 0x06001847 RID: 6215 RVA: 0x002F3A50 File Offset: 0x002F1C50
		private void InPhieuKCB()
		{
			int reg_id = -1;
			string text = "";
			string text2 = "";
			ReportDocument report = Utility.GetReport("tiepdon_PHIEUKHAM_NHIET", ref text, ref text2);
			if (report != null)
			{
				try
				{
					frmPrintPreview frmPrintPreview = new frmPrintPreview("IN PHIẾU KHÁM", report, true, true);
					reg_id = this.GetrealRegID();
					new Update(KcbDangkyKcb.Schema).Set(KcbDangkyKcb.Columns.TrangthaiIn).EqualTo(1).Set(KcbDangkyKcb.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbDangkyKcb.Columns.NguoiSua).EqualTo(globalVariables.UserName).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(reg_id).Execute();
					IEnumerable<GridEXRow> source = from kham in this.grdRegExam.GetDataRows()
					where kham.RowType == RowType.Record && Utility.Int32Dbnull(kham.Cells[KcbDangkyKcb.Columns.IdKham].Value, -1) == Utility.Int32Dbnull(reg_id)
					select kham;
					if (source.Count<GridEXRow>() > 0)
					{
						GridEXRow gridEXRow = source.FirstOrDefault<GridEXRow>();
						gridEXRow.BeginEdit();
						gridEXRow.Cells[KcbDangkyKcb.Columns.TrangthaiIn].Value = 1;
						gridEXRow.EndEdit();
						this.grdRegExam.UpdateData();
					}
					KcbDangkyKcb kcbDangkyKcb = ReadOnlyRecord<KcbDangkyKcb>.FetchByID(reg_id);
					short? idPhongkham = kcbDangkyKcb.IdPhongkham;
					DmucKhoaphong dmucKhoaphong = ReadOnlyRecord<DmucKhoaphong>.FetchByID((idPhongkham != null) ? new int?((int)idPhongkham.GetValueOrDefault()) : null);
					Utility.SetParameterValue(report, "PHONGKHAM", Utility.sDbnull(dmucKhoaphong.MaKhoaphong));
					Utility.SetParameterValue(report, "STT", Utility.sDbnull(kcbDangkyKcb.SttKham, ""));
					Utility.SetParameterValue(report, "BENHAN", this.txtMaLankham.Text);
					Utility.SetParameterValue(report, "TENBN", this.txtTEN_BN.Text);
					Utility.SetParameterValue(report, "GT_TUOI", string.Concat(new string[]
					{
						this.cboPatientSex.Text,
						" - ",
						this.txtTuoi.Text,
						" ",
						this.lblLoaituoi.Text
					}));
					string pVal = "Không có thẻ";
					string pVal2 = "Không có hạn";
					this.LaySoTheBhyt();
					if (this.pnlBHYT.Enabled)
					{
						pVal = this.SoBHYT;
						pVal2 = this.dtInsToDate.Value.ToString("dd/MM/yyyy");
					}
					Utility.SetParameterValue(report, "SOTHE", pVal);
					Utility.SetParameterValue(report, "HANTHE", pVal2);
					if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInPhieuKCB, PropertyLib._MayInProperties.PreviewPhieuKCB))
					{
						frmPrintPreview.ShowDialog();
					}
					else
					{
						report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInPhieuKCB;
						report.PrintToPrinter(1, false, 0, 0);
					}
				}
				catch
				{
				}
				finally
				{
					Utility.FreeMemory(report);
					GC.Collect();
				}
			}
		}

		// Token: 0x06001848 RID: 6216 RVA: 0x002F3E10 File Offset: 0x002F2010
		private void InphieuKham()
		{
			int num = this.GetrealRegID();
			KcbDangkyKcb objRegExam = ReadOnlyRecord<KcbDangkyKcb>.FetchByID(num);
			if (objRegExam != null)
			{
				new Update(KcbDangkyKcb.Schema).Set(KcbDangkyKcb.Columns.TrangthaiIn).EqualTo(1).Set(KcbDangkyKcb.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(KcbDangkyKcb.Columns.NguoiSua).EqualTo(globalVariables.UserName).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(objRegExam.IdKham).Execute();
				IEnumerable<GridEXRow> source = from kham in this.grdRegExam.GetDataRows()
				where kham.RowType == RowType.Record && Utility.Int32Dbnull(kham.Cells[KcbDangkyKcb.Columns.IdKham].Value, -1) == Utility.Int32Dbnull(objRegExam.IdKham)
				select kham;
				if (source.Count<GridEXRow>() > 0)
				{
					GridEXRow gridEXRow = source.FirstOrDefault<GridEXRow>();
					gridEXRow.BeginEdit();
					gridEXRow.Cells[KcbDangkyKcb.Columns.TrangthaiIn].Value = 1;
					gridEXRow.EndEdit();
					this.grdRegExam.UpdateData();
				}
				DataTable dataTable = this._kcbDangky.LayThongtinInphieuKcb(num);
				Utility.CreateBarcodeData(ref dataTable, Utility.sDbnull(this.grdRegExam.GetValue(KcbDangkyKcb.Columns.MaLuotkham)));
				dataTable.AcceptChanges();
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy bản ghi nào", "Thông báo");
				}
				else
				{
					if (this._objLuotkham == null)
					{
						this._objLuotkham = this.TaoLuotkham();
					}
					if (this._objLuotkham != null)
					{
						KcbInphieu.INPHIEU_KHAM(Utility.sDbnull(this._objLuotkham.MaDoituongKcb), dataTable, "PHIẾU KHÁM BỆNH", (PropertyLib._MayInProperties.CoGiayInPhieuKCB == Papersize.A5) ? "A5" : "A4");
					}
				}
			}
		}

		// Token: 0x06001849 RID: 6217 RVA: 0x002F4024 File Offset: 0x002F2224
		private void HuyThamKham()
		{
			if (this.grdRegExam.CurrentRow != null)
			{
				int num = Utility.Int32Dbnull(this.grdRegExam.CurrentRow.Cells[KcbDangkyKcb.Columns.IdKham].Value, -1);
				if (Utility.AcceptQuestion("Bạn có muốn thực hiện việc xóa thông tin khám đang chọn không ?", "Thông báo", true))
				{
					ActionResult actionResult = this._kcbDangky.PerformActionDeleteRegExam(num);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							DataRow[] array = this.m_dtDangkyPhongkham.Select(string.Concat(new object[]
							{
								"id_kham=",
								num,
								" OR  ",
								KcbDangkyKcb.IdChaColumn.ColumnName,
								"=",
								num
							}));
							if (array.GetLength(0) > 0)
							{
								int num2 = array.Length;
								List<string> list = (from p in array.AsEnumerable<DataRow>()
								select p.Field(KcbDangkyKcb.IdKhamColumn.ColumnName).ToString()).ToList<string>();
								for (int i = 1; i <= num2; i++)
								{
									DataRow[] array2 = this.m_dtDangkyPhongkham.Select("id_kham=" + list[i - 1]);
									if (array2.Length > 0)
									{
										array2[0].Delete();
									}
									this.m_dtDangkyPhongkham.AcceptChanges();
								}
							}
							this.m_dtDangkyPhongkham.AcceptChanges();
						}
					}
					else
					{
						Utility.ShowMsg("Bạn thực hiện xóa dịch vụ khám không thành công. Liên hệ đơn vị cung cấp phần mềm để được trợ giúp", "Thông báo");
					}
				}
			}
			this.ModifyButtonCommandRegExam();
		}

		// Token: 0x0600184A RID: 6218 RVA: 0x002F41E8 File Offset: 0x002F23E8
		private void ModifyButtonCommandRegExam()
		{
			if (Utility.isValidGrid(this.grdRegExam))
			{
				this.cmdXoaKham.Enabled = (Utility.Int32Dbnull(this.grdRegExam.GetValue(KcbDangkyKcb.Columns.TrangthaiThanhtoan), 0) == 0);
				this.cmdThanhToanKham.Enabled = PropertyLib._KCBProperties.Chophepthanhtoan;
				this.cmdThanhToanKham.Visible = this.cmdThanhToanKham.Enabled;
				this.cmdInBienlai.Enabled = !this.cmdXoaKham.Enabled;
				this.cmdInhoadon.Enabled = this.cmdInBienlai.Enabled;
				this.cmdThanhToanKham.Text = (this.cmdXoaKham.Enabled ? "T.Toán" : "Hủy TT");
				this.cmdThanhToanKham.Tag = (this.cmdXoaKham.Enabled ? "TT" : "HTT");
				this.cmdInPhieuKham.Enabled = (this.grdRegExam.RowCount > 0 && this.grdRegExam.CurrentRow.RowType == RowType.Record);
				this.grdRegExam.RootTable.Columns["colThanhtoan"].ButtonText = this.cmdThanhToanKham.Text;
				this.pnlPrint.Visible = !this.cmdXoaKham.Enabled;
				this.cmdInBienlai.Visible = !this.cmdXoaKham.Enabled;
				this.cmdInhoadon.Visible = this.cmdInBienlai.Visible;
			}
			else
			{
				this.cmdXoaKham.Enabled = (this.cmdInBienlai.Enabled = (this.cmdInPhieuKham.Enabled = (this.cmdThanhToanKham.Enabled = false)));
				this.pnlPrint.Visible = false;
				this.cmdInBienlai.Visible = false;
				this.cmdInhoadon.Visible = false;
				this.cmdThanhToanKham.Visible = false;
			}
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x002F43FC File Offset: 0x002F25FC
		private void HuyThanhtoan()
		{
			try
			{
				string lydohuy = "";
				if (Utility.isValidGrid(this.grdRegExam))
				{
					if (this._objLuotkham == null)
					{
						this._objLuotkham = this.TaoLuotkham();
					}
					if (this._objLuotkham == null)
					{
						Utility.ShowMsg("Không lấy được thông tin bệnh nhân dựa vào dữ liệu trên lưới danh sách bệnh nhân. Liên hệ bộ phận IT để được trợ giúp");
					}
					else if (Utility.Int32Dbnull(this._objLuotkham.TrangthaiNoitru, 0) >= Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CHAN_THANHTOANNGOAITRU", "2", false), 2))
					{
						Utility.ShowMsg("Bệnh nhân này đã ở trạng thái nội trú nên hệ thống không cho phép hủy thanh toán ngoại trú nữa");
					}
					else
					{
						KcbDangkyKcb kcbDangkyKcb = ReadOnlyRecord<KcbDangkyKcb>.FetchByID(Utility.Int32Dbnull(this.grdRegExam.CurrentRow.Cells[KcbDangkyKcb.Columns.IdKham].Value, -1));
						if (kcbDangkyKcb == null)
						{
							Utility.ShowMsg("Không lấy được thông tin Đăng ký dịch vụ KCB. Liên hệ bộ phận IT để được trợ giúp");
						}
						else if (Utility.Byte2Bool(kcbDangkyKcb.DachidinhCls))
						{
							Utility.ShowMsg("Dịch vụ Khám đang chọn đã được bác sĩ chỉ định dịch vụ cận lâm sàng nên bạn không thể hủy thanh toán");
						}
						else if (Utility.Byte2Bool(kcbDangkyKcb.DakeDonthuoc))
						{
							Utility.ShowMsg("Dịch vụ Khám đang chọn đã được bác sĩ kê đơn thuốc nên bạn không thể hủy thanh toán");
						}
						else if (Utility.Byte2Bool(kcbDangkyKcb.TrangThai))
						{
							Utility.ShowMsg("Dịch vụ Khám đang chọn đã được khám xong nên bạn không thể hủy thanh toán");
						}
						else
						{
							int num = Utility.Int32Dbnull(this.grdRegExam.CurrentRow.Cells["Id_thanhtoan"].Value, -1);
							if (num != -1)
							{
								List<int> idkham = this.GetIDKham();
								if (PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan)
								{
									frm_HuyThanhtoan frm_HuyThanhtoan = new frm_HuyThanhtoan();
									frm_HuyThanhtoan.objLuotkham = this._objLuotkham;
									frm_HuyThanhtoan.v_Payment_Id = num;
									frm_HuyThanhtoan.Chuathanhtoan = 0m;
									frm_HuyThanhtoan.ShowCancel = true;
									frm_HuyThanhtoan.ShowDialog();
									if (!frm_HuyThanhtoan.m_blnCancel)
									{
										foreach (object obj in this.m_dtDangkyPhongkham.Rows)
										{
											DataRow dataRow = (DataRow)obj;
											if (idkham.Contains(Utility.Int32Dbnull(dataRow[KcbDangkyKcb.Columns.IdKham], -1)))
											{
												dataRow["ten_trangthai_thanhtoan"] = "Chưa thanh toán";
												dataRow[KcbDangkyKcb.Columns.IdThanhtoan] = -1;
												dataRow[KcbDangkyKcb.Columns.TrangthaiThanhtoan] = 0;
											}
										}
									}
								}
								else if (!PropertyLib._ThanhtoanProperties.Hoitruockhihuythanhtoan || Utility.AcceptQuestion(string.Format("Bạn có muốn hủy lần thanh toán với Mã thanh toán {0}", num.ToString()), "Thông báo", true))
								{
									if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_BATNHAPLYDO_HUYTHANHTOAN", "1", false) == "1")
									{
										frm_Chondanhmucdungchung frm_Chondanhmucdungchung = new frm_Chondanhmucdungchung("LYDOHUYTHANHTOAN", "Hủy thanh toán tiền Bệnh nhân", "Nhập lý do hủy thanh toán trước khi thực hiện...", "Lý do hủy thanh toán");
										frm_Chondanhmucdungchung.ShowDialog();
										if (frm_Chondanhmucdungchung.m_blnCancel)
										{
											return;
										}
										lydohuy = frm_Chondanhmucdungchung.ma;
									}
									bool huyBienlai = THU_VIEN_CHUNG.Laygiatrithamsohethong("HUYTHANHTOAN_HUYBIENLAI", "1", true) == "1";
									ActionResult actionResult = new KCB_THANHTOAN().HuyThanhtoan(ReadOnlyRecord<KcbThanhtoan>.FetchByID(num), this._objLuotkham, lydohuy, Utility.Int32Dbnull(this.grdRegExam.CurrentRow.Cells[KcbThanhtoan.Columns.IdHdonLog], -1), huyBienlai);
									ActionResult actionResult2 = actionResult;
									switch (actionResult2)
									{
									case ActionResult.Error:
										Utility.ShowMsg("Lỗi trong quá trình hủy thông tin thanh toán", "Thông báo", MessageBoxIcon.Hand);
										break;
									case ActionResult.Exceed:
									case ActionResult.Exception:
									case ActionResult.NotEnoughDrugInStock:
										break;
									case ActionResult.ExistedRecord:
										break;
									case ActionResult.Success:
										foreach (object obj2 in this.m_dtDangkyPhongkham.Rows)
										{
											DataRow dataRow = (DataRow)obj2;
											if (idkham.Contains(Utility.Int32Dbnull(dataRow[KcbDangkyKcb.Columns.IdKham], -1)))
											{
												dataRow["ten_trangthai_thanhtoan"] = "Chưa thanh toán";
												dataRow[KcbDangkyKcb.Columns.IdThanhtoan] = -1;
												dataRow[KcbDangkyKcb.Columns.TrangthaiThanhtoan] = 0;
											}
										}
										break;
									case ActionResult.UNKNOW:
										Utility.ShowMsg("Lỗi không xác định", "Thông báo", MessageBoxIcon.Hand);
										break;
									default:
										if (actionResult2 != ActionResult.Cancel)
										{
										}
										break;
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi hủy thanh toán", "Thông báo", MessageBoxIcon.Hand);
			}
			finally
			{
				this.ModifyButtonCommandRegExam();
			}
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x002F4978 File Offset: 0x002F2B78
		private List<int> GetIDKham()
		{
			List<int> list = new List<int>();
			int item = Utility.Int32Dbnull(this.grdRegExam.CurrentRow.Cells[KcbDangkyKcb.Columns.IdKham].Value, -1);
			DataRow[] array;
			if (PropertyLib._KCBProperties.Thanhtoancaphidichvukemtheo)
			{
				array = this.m_dtDangkyPhongkham.Select(string.Concat(new string[]
				{
					KcbDangkyKcb.IdKhamColumn.ColumnName,
					"=",
					item.ToString(),
					" OR ",
					KcbDangkyKcb.IdChaColumn.ColumnName,
					"=",
					item.ToString()
				}));
			}
			else
			{
				array = this.m_dtDangkyPhongkham.Select(KcbDangkyKcb.IdKhamColumn.ColumnName + "=" + item.ToString());
			}
			foreach (DataRow dataRow in array)
			{
				if (Utility.Int32Dbnull(dataRow[KcbDangkyKcb.Columns.IdThanhtoan], -1) > 0)
				{
					item = Utility.Int32Dbnull(dataRow[KcbDangkyKcb.Columns.IdKham], -1);
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
			return list;
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x002F4ADC File Offset: 0x002F2CDC
		private void Thanhtoan(bool askbeforepayment)
		{
			try
			{
				if (Utility.isValidGrid(this.grdRegExam))
				{
					int num = Utility.Int32Dbnull(this.grdRegExam.GetValue(KcbDangkyKcb.Columns.IdKham));
					SqlQuery sqlQuery = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(num).And(KcbDangkyKcb.Columns.TrangthaiThanhtoan).IsEqualTo(1);
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Bản ghi này đã thanh toán. Mời bạn xem lại", "Thông báo", MessageBoxIcon.Asterisk);
					}
					else if (!PropertyLib._KCBProperties.Hoitruockhithanhtoan || !askbeforepayment || Utility.AcceptQuestion("Bạn có muốn thực hiện việc thanh toán khám bệnh cho bệnh nhân không ?", "Thông báo", true))
					{
						int num2 = -1;
						if (this._objLuotkham == null)
						{
							this._objLuotkham = this.TaoLuotkham();
						}
						if (Utility.Int32Dbnull(this._objLuotkham.TrangthaiNoitru, 0) >= Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CHAN_THANHTOANNGOAITRU", "2", false), 2))
						{
							Utility.ShowMsg("Bệnh nhân này đã ở trạng thái nội trú nên hệ thống không cho phép thanh toán ngoại trú nữa");
						}
						else
						{
							KcbThanhtoan kcbThanhtoan = this.CreatePayment();
							List<int> list = new List<int>();
							decimal d = 0m;
							string message = "";
							ActionResult actionResult = new KCB_THANHTOAN().ThanhtoanChiphiDvuKcb(kcbThanhtoan, this._objLuotkham, this.Taodulieuthanhtoanchitiet(ref list).ToList<KcbThanhtoanChitiet>(), ref num2, -1L, false, ref d, ref message);
							ActionResult actionResult2 = actionResult;
							if (actionResult2 != ActionResult.Error)
							{
								if (actionResult2 != ActionResult.Success)
								{
									if (actionResult2 == ActionResult.Cancel)
									{
										Utility.ShowMsg(message);
									}
								}
								else
								{
									if (kcbThanhtoan.IdThanhtoan != (long)num2)
									{
										num2 = Utility.Int32Dbnull(kcbThanhtoan.IdThanhtoan);
									}
									foreach (object obj in this.m_dtDangkyPhongkham.Rows)
									{
										DataRow dataRow = (DataRow)obj;
										if (list.Contains(Utility.Int32Dbnull(dataRow[KcbDangkyKcb.Columns.IdKham], -1)))
										{
											dataRow["ten_trangthai_thanhtoan"] = "Đã thanh toán";
											dataRow[KcbDangkyKcb.Columns.IdThanhtoan] = num2;
											dataRow[KcbDangkyKcb.Columns.TrangthaiThanhtoan] = 1;
										}
									}
									this.m_dtDangkyPhongkham.AcceptChanges();
									num2 = Utility.Int32Dbnull(kcbThanhtoan.IdThanhtoan);
									if (PropertyLib._MayInProperties.TudonginhoadonSaukhiThanhtoan && d > 0m)
									{
										int num3 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_KIEUINHOADON", "1", false));
										if (num3 == 1 || num3 == 3)
										{
											this.InHoadon(num2);
										}
										if (num3 == 2 || num3 == 3)
										{
											new INPHIEU_THANHTOAN_NGOAITRU().InBienlai(false, num2, this._objLuotkham);
										}
									}
								}
							}
							else
							{
								Utility.ShowMsg("Lỗi trong quá trình thanh toán phí khám chữa bệnh", "Thông báo");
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
				this.ModifyButtonCommandRegExam();
			}
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x002F4E84 File Offset: 0x002F3084
		private void ThanhtoanSoKham(bool askbeforepayment)
		{
			try
			{
				if (!PropertyLib._KCBProperties.Hoitruockhithanhtoan || !askbeforepayment || Utility.AcceptQuestion("Bạn có muốn thực hiện việc thanh toán sổ khám bệnh cho bệnh nhân không ?", "Thông báo", true))
				{
					int num = -1;
					if (this._objLuotkham == null)
					{
						this._objLuotkham = this.TaoLuotkham();
					}
					if (Utility.Int32Dbnull(this._objLuotkham.TrangthaiNoitru, 0) >= Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CHAN_THANHTOANNGOAITRU", "2", false), 2))
					{
						Utility.ShowMsg("Bệnh nhân này đã ở trạng thái nội trú nên hệ thống không cho phép thanh toán ngoại trú nữa");
					}
					else
					{
						KcbThanhtoan kcbThanhtoan = this.CreatePayment();
						List<int> list = new List<int>();
						decimal d = 0m;
						KcbThanhtoanChitiet kcbThanhtoanChitiet = this.Taodulieuthanhtoansokham();
						if (kcbThanhtoanChitiet != null)
						{
							string message = "";
							ActionResult actionResult = new KCB_THANHTOAN().ThanhtoanChiphiDvuKcb(kcbThanhtoan, this._objLuotkham, new List<KcbThanhtoanChitiet>
							{
								kcbThanhtoanChitiet
							}, ref num, -1L, false, ref d, ref message);
							ActionResult actionResult2 = actionResult;
							if (actionResult2 != ActionResult.Error)
							{
								if (actionResult2 != ActionResult.Success)
								{
									if (actionResult2 == ActionResult.Cancel)
									{
										Utility.ShowMsg(message);
									}
								}
								else
								{
									if (kcbThanhtoan.IdThanhtoan != (long)num)
									{
										num = Utility.Int32Dbnull(kcbThanhtoan.IdThanhtoan);
									}
									num = Utility.Int32Dbnull(kcbThanhtoan.IdThanhtoan);
									if (PropertyLib._MayInProperties.TudonginhoadonSaukhiThanhtoan && d > 0m)
									{
										int num2 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_KIEUINHOADON", "1", false));
										if (num2 == 1 || num2 == 3)
										{
											this.InHoadon(num);
										}
										if (num2 == 2 || num2 == 3)
										{
											new INPHIEU_THANHTOAN_NGOAITRU().InBienlai(false, num, this._objLuotkham);
										}
									}
								}
							}
							else
							{
								Utility.ShowMsg("Lỗi trong quá trình thanh toán tiền sổ khám", "Thông báo");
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
			}
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x002F50DC File Offset: 0x002F32DC
		private KcbPhieuthu CreatePhieuThu(KcbThanhtoan objPayment, decimal TONG_TIEN)
		{
			return new KcbPhieuthu
			{
				IdThanhtoan = objPayment.IdThanhtoan,
				MaPhieuthu = THU_VIEN_CHUNG.GetMaPhieuThu(globalVariables.SysDate, 0),
				SoluongChungtugoc = new short?(1),
				LoaiPhieuthu = new byte?(Convert.ToByte(0)),
				NgayThuchien = globalVariables.SysDate,
				SoTien = TONG_TIEN,
				NguoiNop = globalVariables.UserName,
				IdNhanvien = new short?(globalVariables.gv_intIDNhanvien),
				IdKhoaThuchien = new short?(globalVariables.idKhoatheoMay),
				TaikhoanCo = "",
				TaikhoanNo = "",
				IdBenhnhan = new long?(objPayment.IdBenhnhan),
				MaLuotkham = objPayment.MaLuotkham,
				LydoNop = "Thu phí KCB bệnh nhân",
				NguoiTao = globalVariables.UserName,
				NgayTao = globalVariables.SysDate
			};
		}

		// Token: 0x06001850 RID: 6224 RVA: 0x002F51D0 File Offset: 0x002F33D0
		private void InHoadon(int paymentId)
		{
			try
			{
				KcbThanhtoan kcbThanhtoan = new Select().From(KcbThanhtoan.Schema).Where(KcbThanhtoan.IdThanhtoanColumn).IsEqualTo(paymentId).ExecuteSingle<KcbThanhtoan>();
				if (kcbThanhtoan == null)
				{
					Utility.ShowMsg("Không lấy được thông tin hóa đơn thanh toán", "Thông báo lỗi", MessageBoxIcon.Asterisk);
				}
				else
				{
					decimal tong_TIEN = Utility.Int32Dbnull(kcbThanhtoan.TongTien, -1);
					ActionResult actionResult = new KCB_THANHTOAN().UpdateDataPhieuThu(this.CreatePhieuThu(kcbThanhtoan, tong_TIEN));
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							new INPHIEU_THANHTOAN_NGOAITRU().IN_HOADON(paymentId);
						}
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá trình in hóa đơn", "Thông báo lỗi", MessageBoxIcon.Asterisk);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi trong quá trình in hóa đơn\n" + ex.Message, "Thông báo lỗi");
			}
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x002F52C4 File Offset: 0x002F34C4
		private KcbThanhtoan CreatePayment()
		{
			return new KcbThanhtoan
			{
				IdThanhtoan = -1L,
				MaLuotkham = Utility.sDbnull(this.txtMaLankham.Text),
				IdBenhnhan = (long)Utility.Int32Dbnull(this.txtMaBN.Text, -1),
				NgayThanhtoan = globalVariables.SysDate,
				IdNhanvienThanhtoan = (int)globalVariables.gv_intIDNhanvien,
				MaKhoaThuchien = globalVariables.MA_KHOA_THIEN,
				KieuThanhtoan = 0,
				TrangthaiIn = new int?(0),
				NoiTru = 0,
				NgayIn = null,
				NguoiIn = string.Empty,
				NgayTonghop = null,
				NguoiTonghop = string.Empty,
				NgayChot = null,
				TrangthaiChot = new byte?(0),
				TongTien = 0m,
				BnhanChitra = -1m,
				BhytChitra = -1m,
				TileChietkhau = 0m,
				KieuChietkhau = "%",
				TongtienChietkhau = 0m,
				TongtienChietkhauChitiet = new decimal?(0m),
				TongtienChietkhauHoadon = new decimal?(0m),
				MaLydoChietkhau = "",
				NgayTao = globalVariables.SysDate,
				NguoiTao = globalVariables.UserName,
				IpMaytao = globalVariables.gv_strIPAddress,
				TenMaytao = globalVariables.gv_strComputerName,
				MaPttt = "TM"
			};
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x002F546C File Offset: 0x002F366C
		private KcbThanhtoanChitiet[] Taodulieuthanhtoanchitiet(ref List<int> lstRegId)
		{
			int item = Utility.Int32Dbnull(this.grdRegExam.CurrentRow.Cells[KcbDangkyKcb.Columns.IdKham].Value, -1);
			DataRow[] array;
			if (PropertyLib._KCBProperties.Thanhtoancaphidichvukemtheo)
			{
				array = this.m_dtDangkyPhongkham.Select(string.Concat(new string[]
				{
					KcbDangkyKcb.IdKhamColumn.ColumnName,
					"=",
					item.ToString(),
					" OR ",
					KcbDangkyKcb.IdChaColumn.ColumnName,
					"=",
					item.ToString()
				}));
			}
			else
			{
				array = this.m_dtDangkyPhongkham.Select(KcbDangkyKcb.IdKhamColumn.ColumnName + "=" + item.ToString());
			}
			List<KcbThanhtoanChitiet> list = new List<KcbThanhtoanChitiet>();
			foreach (DataRow dataRow in array)
			{
				KcbThanhtoanChitiet kcbThanhtoanChitiet = new KcbThanhtoanChitiet();
				kcbThanhtoanChitiet.IdThanhtoan = -1L;
				kcbThanhtoanChitiet.TinhChiphi = new byte?(1);
				kcbThanhtoanChitiet.IdChitiet = -1L;
				if (!lstRegId.Contains(item))
				{
					lstRegId.Add(item);
				}
				kcbThanhtoanChitiet.PtramBhyt = this._objLuotkham.PtramBhyt.Value;
				kcbThanhtoanChitiet.PtramBhytGoc = new decimal?(this._objLuotkham.PtramBhytGoc.Value);
				kcbThanhtoanChitiet.SoLuong = new decimal?(1m);
				kcbThanhtoanChitiet.BnhanChitra = -1m;
				kcbThanhtoanChitiet.BhytChitra = -1m;
				kcbThanhtoanChitiet.DonGia = Utility.DecimaltoDbnull(dataRow[KcbDangkyKcb.Columns.DonGia], 0);
				kcbThanhtoanChitiet.PhuThu = Utility.DecimaltoDbnull(dataRow[KcbDangkyKcb.Columns.PhuThu], 0);
				kcbThanhtoanChitiet.TuTuc = Utility.ByteDbnull(dataRow[KcbDangkyKcb.Columns.TuTuc], 0);
				kcbThanhtoanChitiet.TyleTt = new decimal?(Utility.DecimaltoDbnull(dataRow[KcbDangkyKcb.Columns.TyleTt], 0));
				kcbThanhtoanChitiet.IdPhieu = Utility.Int32Dbnull(dataRow[KcbDangkyKcb.Columns.IdKham], -1);
				kcbThanhtoanChitiet.IdKham = new long?((long)Utility.Int32Dbnull(dataRow[KcbDangkyKcb.Columns.IdKham], -1));
				kcbThanhtoanChitiet.IdPhieuChitiet = Utility.Int32Dbnull(dataRow[KcbDangkyKcb.Columns.IdKham], -1);
				kcbThanhtoanChitiet.IdDichvu = Utility.Int32Dbnull(dataRow[KcbDangkyKcb.Columns.IdDichvuKcb], -1);
				kcbThanhtoanChitiet.IdChitietdichvu = Utility.Int32Dbnull(dataRow[KcbDangkyKcb.Columns.IdKieukham], -1);
				kcbThanhtoanChitiet.TenChitietdichvu = Utility.sDbnull(dataRow[KcbDangkyKcb.Columns.TenDichvuKcb], "Không xác định").Trim();
				kcbThanhtoanChitiet.TenBhyt = Utility.sDbnull(dataRow[KcbDangkyKcb.Columns.TenDichvuKcb], "Không xác định").Trim();
				kcbThanhtoanChitiet.SttIn = new int?(0);
				kcbThanhtoanChitiet.IdPhongkham = new short?(Utility.Int16Dbnull(dataRow[KcbDangkyKcb.Columns.IdPhongkham], -1));
				kcbThanhtoanChitiet.IdBacsiChidinh = new short?(globalVariables.gv_intIDNhanvien);
				kcbThanhtoanChitiet.IdLoaithanhtoan = ((Utility.Int32Dbnull(dataRow[KcbDangkyKcb.LaPhidichvukemtheoColumn.ColumnName], 0) == 1) ? 0 : 1);
				kcbThanhtoanChitiet.TenLoaithanhtoan = THU_VIEN_CHUNG.MaKieuThanhToan((int)kcbThanhtoanChitiet.IdLoaithanhtoan);
				kcbThanhtoanChitiet.MaDoituongKcb = this._maDoituongKcb;
				kcbThanhtoanChitiet.DonviTinh = "Lượt";
				kcbThanhtoanChitiet.KieuChietkhau = "%";
				kcbThanhtoanChitiet.TileChietkhau = new decimal?(0m);
				kcbThanhtoanChitiet.TienChietkhau = new decimal?(0m);
				kcbThanhtoanChitiet.IdThanhtoanhuy = new long?(-1L);
				kcbThanhtoanChitiet.TrangthaiHuy = new byte?(0);
				kcbThanhtoanChitiet.TrangthaiBhyt = new byte?(0);
				kcbThanhtoanChitiet.TrangthaiChuyen = new byte?(0);
				kcbThanhtoanChitiet.NoiTru = 0;
				kcbThanhtoanChitiet.NguonGoc = new byte?(0);
				kcbThanhtoanChitiet.NgayTao = globalVariables.SysDate;
				kcbThanhtoanChitiet.NguoiTao = globalVariables.UserName;
				list.Add(kcbThanhtoanChitiet);
			}
			KcbThanhtoanChitiet kcbThanhtoanChitiet2 = this.Taodulieuthanhtoansokham();
			if (kcbThanhtoanChitiet2 != null)
			{
				list.Add(kcbThanhtoanChitiet2);
			}
			return list.ToArray();
		}

		// Token: 0x06001853 RID: 6227 RVA: 0x002F58F4 File Offset: 0x002F3AF4
		private KcbThanhtoanChitiet Taodulieuthanhtoansokham()
		{
			KcbThanhtoanChitiet kcbThanhtoanChitiet = null;
			KcbDangkySokham kcbDangkySokham = this.TaosoKCB();
			KcbDangkySokham kcbDangkySokham2 = new Select().From(KcbDangkySokham.Schema).Where(KcbDangkySokham.Columns.IdBenhnhan).IsEqualTo(this._objLuotkham.IdBenhnhan).And(KcbDangkySokham.Columns.MaLuotkham).IsEqualTo(this._objLuotkham.MaLuotkham).ExecuteSingle<KcbDangkySokham>();
			if (kcbDangkySokham2 == null)
			{
				kcbDangkySokham2 = kcbDangkySokham;
			}
			if (kcbDangkySokham2 != null && Utility.Int64Dbnull(kcbDangkySokham2.IdThanhtoan, 0) <= 0L)
			{
				DmucChung dmucChung = THU_VIEN_CHUNG.LaydoituongDmucChung(this.txtSoKcb.LOAI_DANHMUC, kcbDangkySokham2.MaSokcb);
				if (dmucChung != null)
				{
					kcbThanhtoanChitiet = new KcbThanhtoanChitiet();
					kcbThanhtoanChitiet.IdThanhtoan = -1L;
					kcbThanhtoanChitiet.TinhChiphi = new byte?(1);
					kcbThanhtoanChitiet.IdChitiet = -1L;
					kcbThanhtoanChitiet.PtramBhyt = kcbDangkySokham2.PtramBhyt;
					kcbThanhtoanChitiet.PtramBhytGoc = new decimal?(kcbDangkySokham2.PtramBhytGoc);
					kcbThanhtoanChitiet.SoLuong = new decimal?(1m);
					kcbThanhtoanChitiet.BnhanChitra = kcbDangkySokham2.BnhanChitra;
					kcbThanhtoanChitiet.BhytChitra = kcbDangkySokham2.BhytChitra;
					kcbThanhtoanChitiet.DonGia = kcbDangkySokham2.DonGia;
					kcbThanhtoanChitiet.PhuThu = kcbDangkySokham2.PhuThu;
					kcbThanhtoanChitiet.TuTuc = kcbDangkySokham2.TuTuc;
					kcbThanhtoanChitiet.IdPhieu = Utility.Int32Dbnull(kcbDangkySokham2.IdSokcb, -1);
					kcbThanhtoanChitiet.IdKham = new long?(-1L);
					kcbThanhtoanChitiet.IdPhieuChitiet = Utility.Int32Dbnull(kcbDangkySokham2.IdSokcb, -1);
					kcbThanhtoanChitiet.IdDichvu = Utility.Int32Dbnull(kcbDangkySokham2.IdSokcb, -1);
					kcbThanhtoanChitiet.IdChitietdichvu = Utility.Int32Dbnull(kcbDangkySokham2.IdSokcb, -1);
					kcbThanhtoanChitiet.TenChitietdichvu = dmucChung.Ten;
					kcbThanhtoanChitiet.TenBhyt = dmucChung.Ten;
					kcbThanhtoanChitiet.SttIn = new int?(0);
					kcbThanhtoanChitiet.IdPhongkham = new short?(-1);
					kcbThanhtoanChitiet.IdBacsiChidinh = new short?(globalVariables.gv_intIDNhanvien);
					kcbThanhtoanChitiet.IdLoaithanhtoan = 10;
					kcbThanhtoanChitiet.TenLoaithanhtoan = THU_VIEN_CHUNG.MaKieuThanhToan((int)kcbThanhtoanChitiet.IdLoaithanhtoan);
					kcbThanhtoanChitiet.MaDoituongKcb = this._maDoituongKcb;
					kcbThanhtoanChitiet.DonviTinh = "Quyển";
					kcbThanhtoanChitiet.KieuChietkhau = "%";
					kcbThanhtoanChitiet.TileChietkhau = new decimal?(0m);
					kcbThanhtoanChitiet.TienChietkhau = new decimal?(0m);
					kcbThanhtoanChitiet.IdThanhtoanhuy = new long?(-1L);
					kcbThanhtoanChitiet.TrangthaiHuy = new byte?(0);
					kcbThanhtoanChitiet.TrangthaiBhyt = new byte?(0);
					kcbThanhtoanChitiet.TrangthaiChuyen = new byte?(0);
					kcbThanhtoanChitiet.NoiTru = 0;
					kcbThanhtoanChitiet.NguonGoc = new byte?(0);
					kcbThanhtoanChitiet.NgayTao = globalVariables.SysDate;
					kcbThanhtoanChitiet.NguoiTao = globalVariables.UserName;
				}
			}
			return kcbThanhtoanChitiet;
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x002F5BE7 File Offset: 0x002F3DE7
		private void grdRegExam_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyButtonCommandRegExam();
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x002F5BF4 File Offset: 0x002F3DF4
		private void grdRegExam_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == "colDelete")
			{
				if (!this.IsValidDataDelete())
				{
					return;
				}
				this.HuyThamKham();
			}
			if (e.Column.Key == "colIn")
			{
				this.InPhieu();
			}
			if (e.Column.Key == "colThanhtoan")
			{
				if (Utility.sDbnull(this.cmdThanhToanKham.Tag, "ABCD") == "TT")
				{
					this.Thanhtoan(true);
				}
				else
				{
					this.HuyThanhtoan();
				}
			}
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x002F5CB0 File Offset: 0x002F3EB0
		private void ThemMoiLanKhamVaoLuoi()
		{
			DataRow dataRow = this.m_dtPatient.NewRow();
			dataRow[KcbDanhsachBenhnhan.Columns.IdBenhnhan] = Utility.sDbnull(this.txtMaBN.Text, "-1");
			dataRow[KcbDanhsachBenhnhan.Columns.TenBenhnhan] = Utility.sDbnull(this.txtTEN_BN.Text, "");
			dataRow[KcbDanhsachBenhnhan.Columns.GioiTinh] = this.cboPatientSex.Text;
			dataRow[KcbDanhsachBenhnhan.Columns.IdGioitinh] = Utility.Int16Dbnull(this.cboPatientSex.SelectedValue);
			dataRow[KcbDanhsachBenhnhan.Columns.NamSinh] = this.dtpBOD.Value.Year.ToString();
			dataRow[KcbDanhsachBenhnhan.Columns.Email] = Utility.sDbnull(this.txtEmail.Text, "");
			dataRow[KcbDanhsachBenhnhan.Columns.DiachiBhyt] = Utility.sDbnull(this.txtDiachi_bhyt.Text, "");
			dataRow[KcbDanhsachBenhnhan.Columns.DiaChi] = Utility.sDbnull(this.txtDiachi.Text, "");
			dataRow["Tuoi"] = Utility.Int32Dbnull(this.txtTuoi.Text, 0);
			dataRow[KcbDanhsachBenhnhan.Columns.NguoiTao] = globalVariables.UserName;
			dataRow[KcbDanhsachBenhnhan.Columns.NgheNghiep] = this.txtNgheNghiep.Text;
			dataRow[KcbDanhsachBenhnhan.Columns.DienThoai] = Utility.sDbnull(this.txtSoDT.Text, "");
			dataRow[KcbDanhsachBenhnhan.Columns.Cmt] = Utility.sDbnull(this.txtCMT.Text, "");
			dataRow[KcbLuotkham.Columns.MaLuotkham] = Utility.sDbnull(this.txtMaLankham.Text, "");
			DmucDoituongkcb dmucDoituongkcb = ReadOnlyRecord<DmucDoituongkcb>.FetchByID((int)this._idDoituongKcb);
			if (dmucDoituongkcb != null)
			{
				dataRow[KcbLuotkham.Columns.MaDoituongKcb] = Utility.sDbnull(dmucDoituongkcb.MaDoituongKcb, "");
			}
			dataRow[KcbLuotkham.Columns.TrieuChung] = Utility.sDbnull(this.txtTrieuChungBD.Text, "");
			dataRow[KcbLuotkham.Columns.IdDoituongKcb] = this._idDoituongKcb;
			dataRow[DmucDoituongkcb.Columns.TenDoituongKcb] = this._tenDoituongKcb;
			dataRow[KcbLuotkham.Columns.MaKcbbd] = Utility.sDbnull(this.txtNoiDKKCBBD.Text, "");
			dataRow[DmucNoiKCBBD.Columns.TenKcbbd] = this.txtClinicName.Text;
			dataRow[KcbLuotkham.Columns.TrangthaiNoitru] = 0;
			dataRow[KcbLuotkham.Columns.TrangthaiNgoaitru] = 0;
			dataRow[KcbLuotkham.Columns.Locked] = 0;
			dataRow[KcbLuotkham.Columns.NgayTiepdon] = this.dtCreateDate.Value;
			dataRow["sNgay_tiepdon"] = this.dtCreateDate.Value;
			dataRow["Loai_benhnhan"] = "Ngoại trú";
			dataRow[KcbLuotkham.Columns.MatheBhyt] = this.Laymathe_BHYT();
			dataRow[KcbLuotkham.Columns.NgaybatdauBhyt] = this.dtInsFromDate.Value;
			dataRow[KcbLuotkham.Columns.NgayketthucBhyt] = this.dtInsToDate.Value;
			dataRow[KcbLuotkham.Columns.TthaiChuyenden] = (this.chkChuyenVien.Checked ? 1 : 0);
			dataRow["Noicap_KCBBD"] = Utility.sDbnull(this.txtNoiDongtrusoKCBBD.Text + this.txtNoiDKKCBBD.Text, "");
			dataRow["mathe_bhyt_full"] = this.mathe_bhyt_full();
			dataRow["ten_bhyt"] = (THU_VIEN_CHUNG.IsBaoHiem(this._idLoaidoituongKcb) ? (this.chkTraiTuyen.Checked ? "Trái tuyến" : "Đúng tuyến") : "");
			dataRow[KcbLuotkham.Columns.TrangthaiCapcuu] = (this.chkCapCuu.Checked ? 1 : 0);
			this.m_dtPatient.Rows.InsertAt(dataRow, 0);
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x002F6108 File Offset: 0x002F4308
		private void UpdateBNVaoTrenLuoi()
		{
			EnumerableRowCollection<DataRow> source = from bn in this.m_dtPatient.AsEnumerable()
			where Utility.sDbnull(bn[KcbLuotkham.Columns.MaLuotkham]) == this.txtMaLankham.Text
			select bn;
			if (source.Count<DataRow>() > 0)
			{
				DataRow dataRow = source.FirstOrDefault<DataRow>();
				dataRow[KcbDanhsachBenhnhan.Columns.IdBenhnhan] = Utility.sDbnull(this.txtMaBN.Text, "-1");
				dataRow[KcbDanhsachBenhnhan.Columns.TenBenhnhan] = Utility.sDbnull(this.txtTEN_BN.Text, "");
				dataRow[KcbDanhsachBenhnhan.Columns.GioiTinh] = this.cboPatientSex.Text;
				dataRow["gioi_tinh"] = this.cboPatientSex.Text;
				dataRow[KcbDanhsachBenhnhan.Columns.IdGioitinh] = Utility.Int16Dbnull(this.cboPatientSex.SelectedValue);
				dataRow[KcbDanhsachBenhnhan.Columns.NamSinh] = this.dtpBOD.Value.Year.ToString();
				dataRow[KcbDanhsachBenhnhan.Columns.Email] = Utility.sDbnull(this.txtEmail.Text, "");
				dataRow[KcbDanhsachBenhnhan.Columns.DiachiBhyt] = Utility.sDbnull(this.txtDiachi_bhyt.Text, "");
				dataRow[KcbDanhsachBenhnhan.Columns.DiaChi] = Utility.sDbnull(this.txtDiachi.Text, "");
				dataRow["Tuoi"] = Utility.Int32Dbnull(this.txtTuoi.Text, 0);
				dataRow[KcbDanhsachBenhnhan.Columns.NguoiTao] = globalVariables.UserName;
				dataRow[KcbDanhsachBenhnhan.Columns.NgheNghiep] = this.txtNgheNghiep.Text;
				dataRow[KcbDanhsachBenhnhan.Columns.DienThoai] = Utility.sDbnull(this.txtSoDT.Text, "");
				DmucDoituongkcb dmucDoituongkcb = ReadOnlyRecord<DmucDoituongkcb>.FetchByID((int)this._idDoituongKcb);
				if (dmucDoituongkcb != null)
				{
					dataRow[KcbLuotkham.Columns.MaDoituongKcb] = Utility.sDbnull(dmucDoituongkcb.MaDoituongKcb, "");
				}
				dataRow[KcbLuotkham.Columns.MaLuotkham] = Utility.sDbnull(this.txtMaLankham.Text, "");
				dataRow[KcbLuotkham.Columns.TrieuChung] = Utility.sDbnull(this.txtTrieuChungBD.Text, "");
				dataRow[KcbLuotkham.Columns.IdDoituongKcb] = this._idDoituongKcb;
				dataRow[DmucDoituongkcb.Columns.TenDoituongKcb] = this._tenDoituongKcb;
				dataRow[KcbLuotkham.Columns.MaKcbbd] = Utility.sDbnull(this.txtNoiDKKCBBD.Text, "");
				dataRow[DmucNoiKCBBD.Columns.TenKcbbd] = this.txtClinicName.Text;
				dataRow[KcbLuotkham.Columns.TrangthaiNoitru] = 0;
				dataRow[KcbLuotkham.Columns.TrangthaiNgoaitru] = 0;
				dataRow[KcbLuotkham.Columns.Locked] = 0;
				dataRow[KcbLuotkham.Columns.NgayTiepdon] = this.dtCreateDate.Value;
				dataRow["sNgay_tiepdon"] = this.dtCreateDate.Value;
				dataRow[KcbLuotkham.Columns.MatheBhyt] = this.Laymathe_BHYT();
				dataRow[KcbLuotkham.Columns.NgaybatdauBhyt] = this.dtInsFromDate.Text;
				dataRow[KcbLuotkham.Columns.NgayketthucBhyt] = this.dtInsToDate.Text;
				dataRow[KcbLuotkham.Columns.TthaiChuyenden] = (this.chkChuyenVien.Checked ? 1 : 0);
				dataRow["Noicap_KCBBD"] = Utility.sDbnull(this.txtNoiDongtrusoKCBBD.Text + this.txtNoiDKKCBBD.Text, "");
				dataRow["mathe_bhyt_full"] = this.mathe_bhyt_full();
				dataRow["ten_bhyt"] = (THU_VIEN_CHUNG.IsBaoHiem(this._idLoaidoituongKcb) ? (this.chkTraiTuyen.Checked ? "Trái tuyến" : "Đúng tuyến") : "");
				dataRow[KcbLuotkham.Columns.TrangthaiCapcuu] = (this.chkCapCuu.Checked ? 1 : 0);
				this.m_dtPatient.AcceptChanges();
			}
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x002F6530 File Offset: 0x002F4730
		private void ThemLanKham()
		{
			this.objBenhnhan = this.TaoBenhnhan();
			this._objLuotkham = this.TaoLuotkham();
			KcbDangkyKcb kcbDangkyKcb = this.TaoDangkyKcb();
			KcbDangkySokham objSoKCB = this.TaosoKCB();
			long num = -1L;
			string text = "";
			this.errorProvider1.Clear();
			ActionResult actionResult = this._kcbDangky.ThemmoiLuotkham(this.myTrace, this.objBenhnhan, this._objLuotkham, kcbDangkyKcb, objSoKCB, Utility.Int32Dbnull(this.cboKieuKham.Value, -1), ref num, ref text);
			if (text.Trim() != "")
			{
				this.errorProvider1.SetError(this.txtSoKcb, text);
			}
			ActionResult actionResult2 = actionResult;
			if (actionResult2 != ActionResult.Error)
			{
				if (actionResult2 == ActionResult.Success)
				{
					this._ptramBhytCu = Utility.DecimaltoDbnull(this.txtPtramBHYT.Text, 0);
					this._ptramBhytGocCu = Utility.DecimaltoDbnull(this.txtptramDauthe.Text, 0);
					this.txtMaLankham.Text = Utility.sDbnull(this._objLuotkham.MaLuotkham);
					this.txtMaBN.Text = Utility.sDbnull(this._objLuotkham.IdBenhnhan);
					this.UpdateStatusQMS(kcbDangkyKcb);
					this.m_blnHasJustInsert = true;
					this.MEnAction = action.Update;
					this.LaydanhsachdangkyKcb();
					this.setMsg(this.uiStatusBar1.Panels["MSG"], "Bạn thêm mới lần khám bệnh nhân thành công", false);
					this.ThemMoiLanKhamVaoLuoi();
					this.cmdSave.Enabled = false;
					if (this._OnActionSuccess != null)
					{
						this._OnActionSuccess();
					}
					if (kcbDangkyKcb != null)
					{
						Utility.GotoNewRowJanus(this.grdRegExam, KcbDangkyKcb.Columns.IdKham, Utility.sDbnull(kcbDangkyKcb.IdKham));
						if (PropertyLib._MayInProperties.InPhieuKCBsaukhiluu)
						{
							this.InPhieu();
						}
						else
						{
							this.cmdInPhieuKham.Focus();
						}
					}
					if (Utility.Byte2Bool(this._objDoituongKcb.TudongThanhtoan))
					{
						this.Thanhtoan(false);
					}
					this.LoadThongTinChoKham();
					Utility.GotoNewRowJanus(this.grdList, KcbLuotkham.Columns.MaLuotkham, this.txtMaLankham.Text);
					Utility.GotoNewRowJanus(this.grdRegExam, KcbDangkyKcb.Columns.IdKham, num.ToString());
					this.cboKieuKham.Text = "CHỌN PHÒNG KHÁM";
					this.cboKieuKham.SelectedIndex = -1;
					this.txtKieuKham.ClearMe();
					this.txtPhongkham.ClearMe();
					this.cmdThemMoiBN_Click(this.cmdThemMoiBN, new EventArgs());
					this.MBlnCancel = false;
				}
			}
			else
			{
				this.setMsg(this.uiStatusBar1.Panels["MSG"], "Lỗi trong quá trình thêm lần khám !", true);
				this.cmdSave.Focus();
			}
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x002F6854 File Offset: 0x002F4A54
		private KcbDangkyKcb TaoDangkyKcb()
		{
			int num = Utility.Int32Dbnull(this.txtKieuKham.MyID);
			EnumerableRowCollection<DataRow> source = from DataRow phong in this.m_dtDangkyPhongkham.AsEnumerable()
			where Utility.Int32Dbnull(phong[KcbDangkyKcb.Columns.IdDichvuKcb], -100) == Utility.Int32Dbnull(this.cboKieuKham.Value, -1)
			select phong;
			bool flag;
			if (source.Any<DataRow>())
			{
				Utility.ShowMsg("Bệnh nhân đã đăng ký dịch vụ khám này. Đề nghị bạn xem lại");
				flag = true;
			}
			else
			{
				flag = false;
			}
			KcbDangkyKcb result;
			if (!flag)
			{
				KcbDangkyKcb kcbDangkyKcb = new KcbDangkyKcb();
				DmucDichvukcb dmucDichvukcb = ReadOnlyRecord<DmucDichvukcb>.FetchByID(Utility.Int32Dbnull(this.cboKieuKham.Value));
				this._objDoituongKcb = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(this._maDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
				DmucKhoaphong dmucKhoaphong = new Select().From(DmucKhoaphong.Schema).Where(DmucKhoaphong.IdKhoaphongColumn).IsEqualTo(Utility.Int16Dbnull(this.txtIDPkham.Text, -1)).ExecuteSingle<DmucKhoaphong>();
				if (dmucDichvukcb != null)
				{
					kcbDangkyKcb.IdDichvuKcb = new short?(Utility.Int16Dbnull(dmucDichvukcb.IdDichvukcb, -1));
					kcbDangkyKcb.IdKieukham = new int?((int)dmucDichvukcb.IdKieukham);
					kcbDangkyKcb.NhomBaocao = dmucDichvukcb.NhomBaocao;
					kcbDangkyKcb.DonGia = Utility.DecimaltoDbnull(dmucDichvukcb.DonGia, 0);
					kcbDangkyKcb.TyleTt = new decimal?(100m);
					kcbDangkyKcb.MadoituongGia = this._maDoituongKcb;
					kcbDangkyKcb.NguoiTao = globalVariables.UserName;
					kcbDangkyKcb.LaPhidichvukemtheo = new byte?(0);
					kcbDangkyKcb.SttKham = new short?(-1);
					kcbDangkyKcb.SttKham = new short?(THU_VIEN_CHUNG.LaySothutuKCB(Utility.Int32Dbnull(dmucDichvukcb.IdPhongkham, -1)));
					kcbDangkyKcb.IdCha = new long?(-1L);
					if (dmucKhoaphong != null)
					{
						kcbDangkyKcb.IdKhoakcb = dmucKhoaphong.MaCha;
						kcbDangkyKcb.MaPhongStt = dmucKhoaphong.MaPhongStt;
					}
					if (this._objDoituongKcb != null)
					{
						kcbDangkyKcb.IdLoaidoituongkcb = new byte?(this._objDoituongKcb.IdLoaidoituongKcb);
						kcbDangkyKcb.MaDoituongkcb = this._objDoituongKcb.MaDoituongKcb;
						kcbDangkyKcb.IdDoituongkcb = new short?(this._objDoituongKcb.IdDoituongKcb);
					}
					if (Utility.Int16Dbnull(dmucDichvukcb.IdPhongkham, -1) > -1)
					{
						kcbDangkyKcb.IdPhongkham = new short?(Utility.Int16Dbnull(dmucDichvukcb.IdPhongkham, -1));
					}
					else
					{
						kcbDangkyKcb.IdPhongkham = new short?(Utility.Int16Dbnull(this.txtIDPkham.Text, -1));
					}
					kcbDangkyKcb.PhuThu = new decimal?((!this.chkTraiTuyen.Checked) ? Utility.DecimaltoDbnull(dmucDichvukcb.PhuthuDungtuyen) : Utility.DecimaltoDbnull(dmucDichvukcb.PhuthuTraituyen));
					if (!THU_VIEN_CHUNG.IsBaoHiem(kcbDangkyKcb.IdLoaidoituongkcb))
					{
						kcbDangkyKcb.PhuThu = new decimal?(0m);
					}
					kcbDangkyKcb.NgayDangky = new DateTime?(globalVariables.SysDate);
					kcbDangkyKcb.IdBenhnhan = (long)Utility.Int32Dbnull(this.txtMaBN.Text, -1);
					kcbDangkyKcb.TrangthaiThanhtoan = 0;
					kcbDangkyKcb.TrangthaiHuy = new byte?(0);
					kcbDangkyKcb.Noitru = new byte?(0);
					kcbDangkyKcb.TrangthaiIn = new byte?(0);
					kcbDangkyKcb.IpMaytao = globalVariables.gv_strIPAddress;
					kcbDangkyKcb.TenMaytao = globalVariables.gv_strComputerName;
					kcbDangkyKcb.TuTuc = new byte?(Utility.ByteDbnull(dmucDichvukcb.TuTuc, 0));
					if (this.pnlBHYT.Enabled && this.chkTraiTuyen.Checked && THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_TRAITUYENNGOAITRU_GIADICHVU", false) == "1")
					{
						kcbDangkyKcb.TuTuc = new byte?(1);
					}
					kcbDangkyKcb.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
					kcbDangkyKcb.TenDichvuKcb = this.cboKieuKham.Text;
					kcbDangkyKcb.NgayTiepdon = new DateTime?(globalVariables.SysDate);
					kcbDangkyKcb.MaLuotkham = Utility.sDbnull(this.txtMaLankham.Text, "");
					if (THU_VIEN_CHUNG.IsNgoaiGio())
					{
						kcbDangkyKcb.KhamNgoaigio = new byte?(1);
						kcbDangkyKcb.DonGia = Utility.DecimaltoDbnull(dmucDichvukcb.DongiaNgoaigio, 0);
						kcbDangkyKcb.PhuThu = new decimal?(this.chkTraiTuyen.Checked ? Utility.DecimaltoDbnull(dmucDichvukcb.PhuthuNgoaigio, 0) : Utility.DecimaltoDbnull(dmucDichvukcb.PhuthuDungtuyen));
					}
					else
					{
						kcbDangkyKcb.KhamNgoaigio = new byte?(0);
					}
				}
				else
				{
					kcbDangkyKcb = null;
				}
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHGIAKHAM_THONGTU37", "0", false) == "1" && this.m_dtDangkyPhongkham.Rows.Count > 0)
				{
					THU_VIEN_CHUNG.TinhlaiGiaChiphiKcb(this.m_dtDangkyPhongkham, ref kcbDangkyKcb);
				}
				result = kcbDangkyKcb;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x002F6DA0 File Offset: 0x002F4FA0
		private KcbDangkySokham TaosoKCB()
		{
			KcbDangkySokham kcbDangkySokham = null;
			KcbDangkySokham result;
			if (this._objDoituongKcb == null)
			{
				result = null;
			}
			else
			{
				if (this.chkLaysokham.Checked && this.txtSoKcb.myCode != "-1")
				{
					DmucChung dmucChung = THU_VIEN_CHUNG.LaydoituongDmucChung(this.txtSoKcb.LOAI_DANHMUC, this.txtSoKcb.myCode);
					if (dmucChung != null)
					{
						kcbDangkySokham = new KcbDangkySokham();
						if (this._objDoituongKcb != null)
						{
							kcbDangkySokham.IdLoaidoituongkcb = this._objDoituongKcb.IdLoaidoituongKcb;
							kcbDangkySokham.MaDoituongkcb = this._objDoituongKcb.MaDoituongKcb;
							kcbDangkySokham.IdDoituongkcb = this._objDoituongKcb.IdDoituongKcb;
						}
						kcbDangkySokham.MaSokcb = this.txtSoKcb.myCode;
						kcbDangkySokham.PhuThu = 0m;
						kcbDangkySokham.TrongGoi = new byte?(0);
						kcbDangkySokham.IdGoi = new int?(-1);
						kcbDangkySokham.IdNhanvien = new short?(globalVariables.gv_intIDNhanvien);
						kcbDangkySokham.DonGia = Utility.DecimaltoDbnull(dmucChung.VietTat, 0);
						kcbDangkySokham.BhytChitra = 0m;
						kcbDangkySokham.BnhanChitra = kcbDangkySokham.DonGia;
						kcbDangkySokham.PtramBhyt = 0m;
						kcbDangkySokham.PtramBhytGoc = 0m;
						kcbDangkySokham.TrangthaiThanhtoan = 0;
						kcbDangkySokham.IdThanhtoan = new long?(-1L);
						kcbDangkySokham.NgayThanhtoan = null;
						kcbDangkySokham.Noitru = new byte?(0);
						kcbDangkySokham.NguonThanhtoan = new byte?(0);
						kcbDangkySokham.TuTuc = Utility.Bool2byte(THU_VIEN_CHUNG.IsBaoHiem(kcbDangkySokham.IdLoaidoituongkcb));
						kcbDangkySokham.IdKhoakcb = globalVariablesPrivate.objKhoaphong.IdKhoaphong;
					}
				}
				result = kcbDangkySokham;
			}
			return result;
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x002F6F74 File Offset: 0x002F5174
		private bool isValidIdentifyNum()
		{
			bool result;
			try
			{
				if (this.txtCMT.Text.Trim() == "")
				{
					result = true;
				}
				else
				{
					QueryCommand queryCommand = KcbDanhsachBenhnhan.CreateQuery().BuildCommand();
					queryCommand.CommandType = CommandType.Text;
					string text = "Select cmt,id_benhnhan,ten_benhnhan,gioi_tinh from kcb_danhsach_benhnhan ";
					text = text + " where cmt = '" + this.txtCMT.Text.Trim() + "'";
					if (this.MEnAction == action.Insert)
					{
						text = (text ?? "");
					}
					else
					{
						text = text + " AND id_benhnhan <> " + this.txtMaBN.Text.Trim();
					}
					queryCommand.CommandSql = text;
					DataTable dataTable = DataService.GetDataSet(queryCommand).Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						Utility.ShowMsg(string.Format("Số CMT này đang được sử dụng cho Bệnh nhân {0}:{1}\nMời bạn kiểm tra lại", dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan], dataTable.Rows[0]["ten_benhnhan"]));
						this.txtCMT.Focus();
						result = false;
					}
					else
					{
						result = (dataTable.Rows.Count <= 0);
					}
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x002F70E0 File Offset: 0x002F52E0
		private void UpdateStatusQMS(KcbDangkyKcb objDangkyKcb)
		{
			if (PropertyLib._HISQMSProperties.TestMode || (PropertyLib._HISQMSProperties.IsQMS && this.b_HasSecondScreen))
			{
				new Update(KcbQm.Schema).Set(KcbQm.Columns.TrangThai).EqualTo(2).Set(KcbQm.Columns.MaLankham).EqualTo(this.txtMaLankham.Text).Set(KcbQm.Columns.IdBenhnhan).EqualTo(Utility.Int32Dbnull(this.txtMaBN.Text)).Set(KcbQm.Columns.IdPhongkham).EqualTo(Utility.Int32Dbnull(objDangkyKcb.IdPhongkham)).Set(KcbQm.Columns.IdKhoakcb).EqualTo(Utility.Int32Dbnull(objDangkyKcb.IdKhoakcb)).Set(KcbQm.Columns.IdDichvukcb).EqualTo(Utility.Int32Dbnull(objDangkyKcb.IdDichvuKcb)).Set(KcbQm.Columns.IdKieukham).EqualTo(Utility.Int32Dbnull(objDangkyKcb.IdKieukham)).Where(KcbQm.Columns.SoQms).IsEqualTo(Utility.Int32Dbnull(this.txtSoQMS.Text)).And(KcbQm.Columns.MaQuay).IsEqualTo(PropertyLib._HISQMSProperties.MaQuay).And(KcbQm.Columns.TrangThai).IsEqualTo(1).AndExpression(KcbQm.Columns.MaDoituongKcb).IsEqualTo("ALL").Or(KcbQm.Columns.MaDoituongKcb).IsEqualTo(PropertyLib._HISQMSProperties.MaDoituongKCB).CloseExpression().And(KcbQm.Columns.UuTien).IsEqualTo(this.chkUuTien.Checked ? 1 : 0).And(KcbQm.Columns.LoaiQms).IsEqualTo(PropertyLib._HISQMSProperties.LoaiQMS).And(KcbQm.Columns.MaKhoakcb).IsEqualTo(globalVariables.MA_KHOA_THIEN).Execute();
				this.LaySokham(2);
			}
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x002F72F8 File Offset: 0x002F54F8
		private void InsertPatient()
		{
			this.objBenhnhan = this.TaoBenhnhan();
			this._objLuotkham = this.TaoLuotkham();
			KcbDangkyKcb kcbDangkyKcb = this.TaoDangkyKcb();
			KcbDangkySokham objSoKCB = this.TaosoKCB();
			long num = -1L;
			string text = "";
			this.errorProvider1.Clear();
			ActionResult actionResult = this._kcbDangky.ThemmoiBenhnhan(this.myTrace, this.objBenhnhan, this._objLuotkham, kcbDangkyKcb, objSoKCB, Utility.Int32Dbnull(this.cboKieuKham.Value, -1), ref num, ref text);
			if (text.Trim() != "")
			{
				this.errorProvider1.SetError(this.txtSoKcb, text);
			}
			ActionResult actionResult2 = actionResult;
			if (actionResult2 != ActionResult.Error)
			{
				if (actionResult2 == ActionResult.Success)
				{
					this._ptramBhytCu = Utility.DecimaltoDbnull(this.txtPtramBHYT.Text, 0);
					this._ptramBhytGocCu = Utility.DecimaltoDbnull(this.txtptramDauthe.Text, 0);
					this.txtMaLankham.Text = Utility.sDbnull(this._objLuotkham.MaLuotkham);
					this.txtMaBN.Text = Utility.sDbnull(this._objLuotkham.IdBenhnhan);
					this.mavuasinh = Utility.sDbnull(this._objLuotkham.IdBenhnhan);
					this.UpdateStatusQMS(kcbDangkyKcb);
					this.MEnAction = action.Update;
					this.m_blnHasJustInsert = true;
					this.m_strMaluotkham = this.txtMaLankham.Text;
					this.LaydanhsachdangkyKcb();
					this.ThemMoiLanKhamVaoLuoi();
					if (this._OnActionSuccess != null)
					{
						this._OnActionSuccess();
					}
					this.setMsg(this.uiStatusBar1.Panels["MSG"], "Bạn thêm mới bệnh nhân thành công", false);
					Utility.GotoNewRowJanus(this.grdList, KcbLuotkham.Columns.MaLuotkham, this.txtMaLankham.Text);
					Utility.GotoNewRowJanus(this.grdRegExam, KcbDangkyKcb.Columns.IdKham, num.ToString());
					this.cmdSave.Enabled = false;
					this.MBlnCancel = false;
					if (kcbDangkyKcb != null)
					{
						Utility.GotoNewRowJanus(this.grdRegExam, KcbDangkyKcb.Columns.IdKham, Utility.sDbnull(kcbDangkyKcb.IdKham));
						if (PropertyLib._MayInProperties.InPhieuKCBsaukhiluu && THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_INPHIEUKCB", "0", false) == "1")
						{
							this.InPhieu();
						}
						else
						{
							this.cmdInPhieuKham.Focus();
						}
					}
					if (Utility.Byte2Bool(this._objDoituongKcb.TudongThanhtoan))
					{
						this.Thanhtoan(false);
					}
					this.cboKieuKham.Text = "CHỌN PHÒNG KHÁM";
					this.cboKieuKham.SelectedIndex = -1;
					this.txtKieuKham.ClearMe();
					this.txtPhongkham.ClearMe();
					if (PropertyLib._KCBProperties.Tudongthemmoi)
					{
						this.cmdThemMoiBN_Click(this.cmdThemMoiBN, new EventArgs());
					}
					this.txtMaBN.Text = Utility.sDbnull(this.mavuasinh);
					this.LoadThongTinChoKham();
					this.NapThongtinDichvuKcb();
				}
			}
			else
			{
				this.setMsg(this.uiStatusBar1.Panels["MSG"], "Bạn thực hiện thêm dữ liệu không thành công !", true);
				this.cmdSave.Focus();
			}
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x002F7656 File Offset: 0x002F5856
		private void THEM_PHI_DVU_KYC(KcbLuotkham objLuotkham)
		{
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x002F765C File Offset: 0x002F585C
		private void UpdatePatient()
		{
			this.objBenhnhan = this.TaoBenhnhan();
			this._objLuotkham = this.TaoLuotkham();
			KcbDangkyKcb kcbDangkyKcb = this.TaoDangkyKcb();
			KcbDangkySokham objSoKCB = this.TaosoKCB();
			string text = "";
			this.errorProvider1.Clear();
			ActionResult actionResult = this._kcbDangky.UpdateLanKham(this.myTrace, this.objBenhnhan, this._objLuotkham, kcbDangkyKcb, objSoKCB, Utility.Int32Dbnull(this.cboKieuKham.Value, -1), this._ptramBhytCu, this._ptramBhytGocCu, ref text);
			if (text.Trim() != "")
			{
				this.errorProvider1.SetError(this.txtSoKcb, text);
			}
			ActionResult actionResult2 = actionResult;
			if (actionResult2 != ActionResult.Error)
			{
				if (actionResult2 != ActionResult.Success)
				{
					if (actionResult2 == ActionResult.Cancel)
					{
						Utility.ShowMsg(string.Format("Bệnh nhân này đã thanh toán một số dịch vụ nên bạn không được phép chuyển đối tượng hoặc thay đổi phần trăm BHYT\nPhần trăm cũ {0} % - Phần trăm mới {1} %", this._ptramBhytCu.ToString(), this.txtPtramBHYT.Text), "Cảnh báo");
					}
				}
				else
				{
					this.m_blnHasJustInsert = false;
					this._ptramBhytCu = Utility.DecimaltoDbnull(this.txtPtramBHYT.Text, 0);
					this._ptramBhytGocCu = Utility.DecimaltoDbnull(this.txtptramDauthe.Text, 0);
					this.setMsg(this.uiStatusBar1.Panels["MSG"], "Bạn sửa thông tin Bệnh nhân thành công", false);
					this.LaydanhsachdangkyKcb();
					this.UpdateBNVaoTrenLuoi();
					this.cmdSave.Enabled = false;
					if (this._OnActionSuccess != null)
					{
						this._OnActionSuccess();
					}
					if (kcbDangkyKcb != null)
					{
						Utility.GotoNewRowJanus(this.grdRegExam, KcbDangkyKcb.Columns.IdKham, Utility.sDbnull(kcbDangkyKcb.IdKham));
						if (PropertyLib._MayInProperties.InPhieuKCBsaukhiluu)
						{
							this.InPhieu();
						}
						else
						{
							this.cmdInPhieuKham.Focus();
						}
					}
					if (string.IsNullOrEmpty(this._objLuotkham.MatheBhyt))
					{
						this.dtInsFromDate.Value = globalVariables.SysDate;
						this.dtInsToDate.Value = globalVariables.SysDate;
						this.txtPtramBHYT.Text = "";
						this.txtptramDauthe.Text = "";
						this.txtMaDtuong_BHYT.Clear();
						this.txtMaQuyenloi_BHYT.Clear();
						this.txtNoiDongtrusoKCBBD.Clear();
						this.txtOthu4.Clear();
						this.txtOthu5.Clear();
						this.txtOthu6.Clear();
						this.chkTraiTuyen.Checked = false;
						this.lblTuyenBHYT.Text = (this.chkTraiTuyen.Checked ? "TRÁI TUYẾN" : "ĐÚNG TUYẾN");
						this.chkChuyenVien.Checked = false;
						this.txtNoiphattheBHYT.Clear();
						this.txtNoiDKKCBBD.Clear();
					}
					this.LoadThongTinChoKham();
					Utility.GotoNewRowJanus(this.grdList, KcbLuotkham.Columns.MaLuotkham, this.txtMaLankham.Text);
					this.MBlnCancel = false;
				}
			}
			else
			{
				this.setMsg(this.uiStatusBar1.Panels["MSG"], "Bạn thực hiện sửa thông tin không thành công !", true);
			}
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x002F79A4 File Offset: 0x002F5BA4
		private KcbDanhsachBenhnhan TaoBenhnhan()
		{
			if (this.objBenhnhan == null)
			{
				this.objBenhnhan = new KcbDanhsachBenhnhan();
				this.objBenhnhan.IsNew = true;
			}
			if (this.MEnAction != action.Insert)
			{
				this.objBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(Utility.Int64Dbnull(this.txtMaBN.Text, -1));
				this.objBenhnhan.IsNew = false;
			}
			this.objBenhnhan.TenBenhnhan = this.txtTEN_BN.Text;
			if (string.IsNullOrEmpty(this.txtdiachichitiet.Text.Trim()))
			{
				this.objBenhnhan.DiaChi = this.txtDiachi.Text;
			}
			else
			{
				this.objBenhnhan.DiaChi = this.txtdiachichitiet.Text + ", " + this.txtDiachi.Text;
			}
			this.objBenhnhan.KieuBenhnhan = new byte?(0);
			this.objBenhnhan.DiachiBhyt = Utility.sDbnull(this.txtDiachi_bhyt.Text);
			this.objBenhnhan.DienThoai = this.txtSoDT.Text;
			this.objBenhnhan.Email = Utility.sDbnull(this.txtEmail.Text, "");
			this.objBenhnhan.SoTiemchungQg = Utility.sDbnull(this.txtSoBATCQG.Text, "");
			this.objBenhnhan.NguoiLienhe = Utility.sDbnull(this.txtNguoiLienhe.Text);
			this.objBenhnhan.NgayTao = new DateTime?(globalVariables.SysDate);
			this.objBenhnhan.NguoiTao = globalVariables.UserName;
			this.objBenhnhan.NguonGoc = "KCB";
			this.objBenhnhan.Cmt = Utility.sDbnull(this.txtCMT.Text, "");
			this.objBenhnhan.CoQuan = this.txtcoquan.Text;
			this.objBenhnhan.Fax = this.txtmasothue.Text;
			this.objBenhnhan.NgheNghiep = this.txtNgheNghiep.Text;
			this.objBenhnhan.GioiTinh = this.cboPatientSex.Text;
			this.objBenhnhan.IdGioitinh = new byte?(Utility.ByteDbnull(this.cboPatientSex.SelectedValue, 0));
			this.objBenhnhan.NamSinh = new short?(Utility.Int16Dbnull(this.dtpBOD.Value.Year));
			this.objBenhnhan.KieuBenhnhan = new byte?(0);
			this.objBenhnhan.DanToc = Utility.sDbnull(this.txtDantoc.myCode, "01");
			this.objBenhnhan.NgaySinh = new DateTime?(this.dtpBOD.Value);
			if (this.MEnAction == action.Insert)
			{
				this.objBenhnhan.NgayTiepdon = this.dtCreateDate.Value;
				this.objBenhnhan.NguoiTao = globalVariables.UserName;
				this.objBenhnhan.IpMaytao = globalVariables.gv_strIPAddress;
				this.objBenhnhan.TenMaytao = globalVariables.gv_strComputerName;
			}
			if (this.MEnAction == action.Update)
			{
				this.objBenhnhan.NgaySua = new DateTime?(globalVariables.SysDate);
				this.objBenhnhan.NguoiSua = globalVariables.UserName;
				this.objBenhnhan.NgayTiepdon = this.dtCreateDate.Value;
				this.objBenhnhan.IpMaysua = globalVariables.gv_strIPAddress;
				this.objBenhnhan.TenMaysua = globalVariables.gv_strComputerName;
			}
			return this.objBenhnhan;
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x002F7D6C File Offset: 0x002F5F6C
		private KcbLuotkham TaoLuotkham()
		{
			KcbLuotkham result;
			try
			{
				if (this.MEnAction == action.Insert || this.MEnAction == action.Add)
				{
					this._objLuotkham = new KcbLuotkham();
					this._objLuotkham.IsNew = true;
				}
				else
				{
					if (this._objLuotkham == null)
					{
						this._objLuotkham = ReadOnlyRecord<KcbLuotkham>.FetchByID(this.m_strMaluotkham);
					}
					this._objLuotkham.MarkOld();
					this._objLuotkham.IsNew = false;
				}
				this._objLuotkham.KieuKham = this.txtLoaikham.myCode;
				this._objLuotkham.NhomBenhnhan = this._objLuotkham.KieuKham;
				this._objLuotkham.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
				this._objLuotkham.Noitru = new byte?(0);
				this._objLuotkham.IdDoituongKcb = this._idDoituongKcb;
				this._objLuotkham.IdLoaidoituongKcb = new byte?(this._idLoaidoituongKcb);
				this._objLuotkham.Locked = 0;
				this._objLuotkham.HienthiBaocao = 1;
				this._objLuotkham.TrangthaiCapcuu = new int?(this.chkCapCuu.Checked ? 1 : 0);
				this._objLuotkham.IdKhoatiepnhan = new short?(globalVariables.idKhoatheoMay);
				this._objLuotkham.NguoiTao = globalVariables.UserName;
				this._objLuotkham.NgayTao = globalVariables.SysDate;
				this._objLuotkham.Cmt = Utility.sDbnull(this.txtCMT.Text, "");
				this._objLuotkham.DiaChi = this.txtDiachi.Text;
				this._objLuotkham.CachTao = new byte?(0);
				this._objLuotkham.SoBenhAn = Utility.sDbnull(this.txtSoBA.Text, "-1");
				this._objLuotkham.Email = Utility.sDbnull(this.txtEmail.Text, "");
				this._objLuotkham.NoiGioithieu = this.txtNoigioithieu.Text;
				long num = DateAndTime.DateDiff(DateInterval.WeekOfYear, this.dtpBOD.Value, this.dtCreateDate.Value, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
				long num2 = DateAndTime.DateDiff(DateInterval.Month, this.dtpBOD.Value, this.dtCreateDate.Value, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
				long num3 = DateAndTime.DateDiff(DateInterval.Year, this.dtpBOD.Value, this.dtCreateDate.Value, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
				int num4 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHTUOI_THEOTUAN", "6", false));
				int num5 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHTUOI_THEOTHANG", "17", false));
				this._objLuotkham.Tuoi = (int)((this.dtpBOD.CustomFormat == "yyyy") ? num3 : ((num2 <= (long)num4) ? num : ((num2 <= (long)num5) ? num2 : num3)));
				this._objLuotkham.LoaiTuoi = ((this.dtpBOD.CustomFormat == "yyyy") ? 0 : ((num2 <= (long)num4) ? 2 : ((num2 <= (long)num5) ? 1 : 0)));
				this._objLuotkham.NhomBenhnhan = this.txtLoaiBN.myCode;
				this._objLuotkham.IdBenhvienDen = new short?(Utility.Int16Dbnull(this.txtNoichuyenden.MyID, -1));
				this._objLuotkham.TthaiChuyenden = new byte?(this.chkChuyenVien.Checked ? 1 : 0);
				this._objLuotkham.ChandoanChuyenden = Utility.ReplaceStr(this.txtchandoantuyenduoi.Text);
				if (THU_VIEN_CHUNG.IsBaoHiem(this._idLoaidoituongKcb))
				{
					this.Laymathe_BHYT();
					this._objLuotkham.MaKcbbd = Utility.sDbnull(this.txtNoiDKKCBBD.Text, "");
					this._objLuotkham.NoiDongtrusoKcbbd = Utility.sDbnull(this.txtNoiDongtrusoKCBBD.Text, "");
					this._objLuotkham.MaNoicapBhyt = Utility.sDbnull(this.txtNoiphattheBHYT.Text);
					this._objLuotkham.LuongCoban = new decimal?(globalVariables.LUONGCOBAN);
					this._objLuotkham.MatheBhyt = this.Laymathe_BHYT();
					this._objLuotkham.MaDoituongBhyt = Utility.sDbnull(this.txtMaDtuong_BHYT.Text);
					this._objLuotkham.MaQuyenloi = new int?(Utility.Int32Dbnull(this.txtMaQuyenloi_BHYT.Text, null));
					this._objLuotkham.DungTuyen = ((!this.chkTraiTuyen.Visible) ? new byte?(1) : new byte?(this.chkTraiTuyen.Checked ? 0 : 1));
					this._objLuotkham.MadtuongSinhsong = this.txtMaDTsinhsong.myCode;
					this._objLuotkham.GiayBhyt = new byte?(Utility.Bool2byte(this.chkGiayBHYT.Checked));
					if (this.chkGiayBHYT.Checked)
					{
						this._objLuotkham.NgayDu5nam = new DateTime?(this.dtpNgaydu5nam.Value.Date);
					}
					else
					{
						this._objLuotkham.NgayDu5nam = null;
					}
					this._objLuotkham.NgayketthucBhyt = new DateTime?(this.dtInsToDate.Value.Date);
					this._objLuotkham.NgaybatdauBhyt = new DateTime?(this.dtInsFromDate.Value.Date);
					this._objLuotkham.NoicapBhyt = Utility.GetValue(this.lblNoiCapThe.Text, false);
					this._objLuotkham.DiachiBhyt = Utility.sDbnull(this.txtDiachi_bhyt.Text);
				}
				else
				{
					this._objLuotkham.GiayBhyt = new byte?(0);
					this._objLuotkham.MadtuongSinhsong = "";
					this._objLuotkham.MaKcbbd = "";
					this._objLuotkham.NoiDongtrusoKcbbd = "";
					this._objLuotkham.MaNoicapBhyt = "";
					this._objLuotkham.LuongCoban = new decimal?(globalVariables.LUONGCOBAN);
					this._objLuotkham.MatheBhyt = "";
					this._objLuotkham.MaDoituongBhyt = "";
					this._objLuotkham.MaQuyenloi = new int?(-1);
					this._objLuotkham.DungTuyen = new byte?(0);
					this._objLuotkham.NgayketthucBhyt = null;
					this._objLuotkham.NgaybatdauBhyt = null;
					this._objLuotkham.NgayDu5nam = null;
					this._objLuotkham.NoicapBhyt = "";
					this._objLuotkham.DiachiBhyt = "";
				}
				this._objLuotkham.PtramBhytGoc = new decimal?(Utility.DecimaltoDbnull(this.txtptramDauthe.Text, 0));
				this._objLuotkham.PtramBhyt = new decimal?(Utility.DecimaltoDbnull(this.txtPtramBHYT.Text, 0));
				this._objLuotkham.SolanKham = new short?(Utility.Int16Dbnull(this.txtSolankham.Text, 0));
				this._objLuotkham.TrieuChung = Utility.ReplaceStr(this.txtTrieuChungBD.Text);
				this._objLuotkham.TrangthaiNgoaitru = new byte?(0);
				this._objLuotkham.TrangthaiNoitru = 0;
				if (this.MEnAction == action.Update)
				{
					this.txtMaLankham.Text = this.m_strMaluotkham;
				}
				this._objLuotkham.MaLuotkham = Utility.sDbnull(this.txtMaLankham.Text, "");
				this._objLuotkham.IdBenhnhan = Utility.Int64Dbnull(this.txtMaBN.Text, -1);
				this._objLuotkham.MotaThem = Utility.sDbnull(this.ketquacheckthe, "");
				this._objLuotkham.LastActionName = action.Add.ToString();
				DmucDoituongkcb dmucDoituongkcb = ReadOnlyRecord<DmucDoituongkcb>.FetchByID((int)this._idDoituongKcb);
				if (dmucDoituongkcb != null)
				{
					this._objLuotkham.MaDoituongKcb = Utility.sDbnull(dmucDoituongkcb.MaDoituongKcb, "");
				}
				if (this.MEnAction == action.Update)
				{
					this._objLuotkham.NgayTiepdon = this.dtCreateDate.Value;
					this._objLuotkham.NguoiSua = globalVariables.UserName;
					this._objLuotkham.NgaySua = new DateTime?(globalVariables.SysDate);
					this._objLuotkham.IpMaysua = globalVariables.gv_strIPAddress;
					this._objLuotkham.TenMaysua = globalVariables.gv_strComputerName;
				}
				if (this.MEnAction == action.Add || this.MEnAction == action.Insert)
				{
					this._objLuotkham.NgayTiepdon = this.dtCreateDate.Value;
					this._objLuotkham.NguoiTiepdon = globalVariables.UserName;
					this._objLuotkham.IpMaytao = globalVariables.gv_strIPAddress;
					this._objLuotkham.TenMaytao = globalVariables.gv_strComputerName;
				}
				result = this._objLuotkham;
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi tạo thông tin lượt khám", ex);
				result = null;
			}
			return result;
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x002F86F0 File Offset: 0x002F68F0
		public void AutoAdd_Khong_xac_dinh()
		{
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x002F86F4 File Offset: 0x002F68F4
		private void txtEmail_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.txtDantoc.Focus();
			}
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x002F8724 File Offset: 0x002F6924
		private void txtQRCode_LostFocus(object sender, EventArgs e)
		{
			List<string> list = new List<string>();
			if (this.txtQRCode.Text.EndsWith("$"))
			{
				try
				{
					string[] array = this.txtQRCode.Text.Split(new char[]
					{
						'|'
					});
					foreach (string item in array)
					{
						list.Add(item);
					}
					this.txtMaDtuong_BHYT.Text = list[0].Substring(0, 2);
					this.txtMaQuyenloi_BHYT.Text = list[0].Substring(2, 1);
					this.txtNoiphattheBHYT.Text = list[0].Substring(3, 2);
					this.txtOthu4.Text = list[0].Substring(5, 2);
					this.txtOthu5.Text = list[0].Substring(7, 3);
					this.txtOthu6.Text = list[0].Substring(10, 5);
					this.txtNoiDongtrusoKCBBD.Text = list[5].Substring(0, 2);
					this.txtNoiDKKCBBD.Text = list[5].Substring(5, 3);
					this.dtInsFromDate.Value = Convert.ToDateTime(list[6]);
					this.dtInsToDate.Value = Convert.ToDateTime(list[7]);
					this.txtTEN_BN.Text = Utility.ConvertHexStrToUnicode(list[1]);
					this.txtDiachi_bhyt.Text = Utility.ConvertHexStrToUnicode(list[4]);
					this.txtDiachi.Text = Utility.ConvertHexStrToUnicode(list[4]);
					if (list[2].Length <= 4)
					{
						this.dtpBOD.CustomFormat = "yyyy";
					}
					else
					{
						this.dtpBOD.CustomFormat = "dd/MM/yyyy HH:mm";
					}
					this.dtpBOD.Value = ((list[2].Length <= 4) ? DateTime.ParseExact(list[2], "yyyy", null) : Convert.ToDateTime(list[2]));
					this.cboPatientSex.SelectedIndex = ((Utility.Int16Dbnull(list[3]) == 2) ? 1 : 0);
					switch (Convert.ToInt16(list[11]))
					{
					case 5:
						this.txtMaDTsinhsong.SetCode("K1");
						break;
					case 6:
						this.txtMaDTsinhsong.SetCode("K2");
						break;
					case 7:
						this.txtMaDTsinhsong.SetCode("K3");
						break;
					default:
						this.txtMaDTsinhsong.ClearText();
						break;
					}
					this.txtExamtypeCode.SelectAll();
					this.txtExamtypeCode.Focus();
				}
				catch (Exception arg)
				{
					this.log.Trace("Loi: " + arg);
				}
			}
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x002F8A50 File Offset: 0x002F6C50
		private void txtQRCode_TextChanged(object sender, EventArgs e)
		{
			List<string> list = new List<string>();
			if (this.txtQRCode.Text.EndsWith("$"))
			{
				try
				{
					string[] collection = this.txtQRCode.Text.Split(new char[]
					{
						'|'
					});
					list.AddRange(collection);
					this.txtMaDtuong_BHYT.Text = list[0].Substring(0, 2);
					this.txtMaQuyenloi_BHYT.Text = list[0].Substring(2, 1);
					this.txtNoiphattheBHYT.Text = list[0].Substring(3, 2);
					this.txtOthu4.Text = list[0].Substring(5, 2);
					this.txtOthu5.Text = list[0].Substring(7, 3);
					this.txtOthu6.Text = list[0].Substring(10, 5);
					this.txtNoiDongtrusoKCBBD.Text = list[5].Substring(0, 2);
					this.txtNoiDKKCBBD.Text = list[5].Substring(5, 3);
					this.dtInsFromDate.Value = Convert.ToDateTime(list[6]);
					if (list[7].Length > 8)
					{
						this.dtInsToDate.Value = Convert.ToDateTime(list[7]);
					}
					else
					{
						this.dtInsToDate.Value = this.dtInsFromDate.Value.AddYears(1).AddDays(-1.0);
					}
					this.txtTEN_BN.Text = Utility.ConvertHexStrToUnicode(list[1]);
					this.txtDiachi_bhyt.Text = Utility.ConvertHexStrToUnicode(list[4]);
					this.txtDiachi.Text = Utility.ConvertHexStrToUnicode(list[4]);
					this.dtpBOD.Value = ((list[2].Length <= 4) ? DateTime.ParseExact(list[2], "yyyy", null) : Convert.ToDateTime(list[2]));
					this.cboPatientSex.SelectedIndex = ((Utility.Int16Dbnull(list[3]) == 2) ? 1 : 0);
					switch (Convert.ToInt16(list[11]))
					{
					case 5:
						this.txtMaDTsinhsong.SetCode("K1");
						break;
					case 6:
						this.txtMaDTsinhsong.SetCode("K2");
						break;
					case 7:
						this.txtMaDTsinhsong.SetCode("K3");
						break;
					default:
						this.txtMaDTsinhsong.ClearText();
						break;
					}
					this.txtExamtypeCode.SelectAll();
					this.txtExamtypeCode.Focus();
				}
				catch (Exception arg)
				{
					this.log.Trace("Loi: " + arg);
				}
			}
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x002F8D64 File Offset: 0x002F6F64
		private void cboKieuKham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdSave.Focus();
			}
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x002F8D91 File Offset: 0x002F6F91
		private void cmdCheckCard_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			this.kieucheck = true;
			this.InvalidCheckCard();
			this.kieucheck = false;
		}

		// Token: 0x0400279F RID: 10143
		public string Maluotkham = "";

		// Token: 0x040027A0 RID: 10144
		public int _mabenhnhan = -1;

		// Token: 0x040027A1 RID: 10145
		private readonly KCB_DANGKY _kcbDangky = new KCB_DANGKY();

		// Token: 0x040027A2 RID: 10146
		private readonly KCB_QMS _KCB_QMS = new KCB_QMS();

		// Token: 0x040027A3 RID: 10147
		private readonly string _strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\SaveAndPrintConfig.txt";

		// Token: 0x040027A4 RID: 10148
		private string MA_DTUONG = "DV";

		// Token: 0x040027A5 RID: 10149
		private string SoBHYT = "";

		// Token: 0x040027A6 RID: 10150
		private string TrongGio = "";

		// Token: 0x040027A7 RID: 10151
		public bool MBlnCancel;

		// Token: 0x040027A8 RID: 10152
		private bool b_HasLoaded;

		// Token: 0x040027A9 RID: 10153
		private bool b_HasSecondScreen;

		// Token: 0x040027AA RID: 10154
		private bool b_NhapNamSinh;

		// Token: 0x040027AB RID: 10155
		public SysTrace myTrace;

		// Token: 0x040027AC RID: 10156
		public GridEX grdList;

		// Token: 0x040027AD RID: 10157
		private bool _hasjustpressBackKey;

		// Token: 0x040027AE RID: 10158
		private bool isAutoFinding;

		// Token: 0x040027AF RID: 10159
		private bool m_blnHasJustInsert = false;

		// Token: 0x040027B0 RID: 10160
		private DataTable m_DC;

		// Token: 0x040027B1 RID: 10161
		private DataTable m_dtDanhsachDichvuKCB = new DataTable();

		// Token: 0x040027B2 RID: 10162
		private DataTable m_PhongKham = new DataTable();

		// Token: 0x040027B3 RID: 10163
		private DataTable m_kieuKham;

		// Token: 0x040027B4 RID: 10164
		private DataTable m_dtChoKham = new DataTable();

		// Token: 0x040027B5 RID: 10165
		public action MEnAction = action.Insert;

		// Token: 0x040027B6 RID: 10166
		private DataTable m_dtDangkyPhongkham = new DataTable();

		// Token: 0x040027B7 RID: 10167
		private DataTable mdt_DataQuyenhuyen;

		// Token: 0x040027B8 RID: 10168
		private frm_ScreenSoKham _QMSScreen;

		// Token: 0x040027B9 RID: 10169
		public DataTable m_dtPatient = new DataTable();

		// Token: 0x040027BA RID: 10170
		private string m_strMaluotkham = "";

		// Token: 0x040027BB RID: 10171
		private string Args = "ALL";

		// Token: 0x040027BC RID: 10172
		private Logger log;

		// Token: 0x040027BD RID: 10173
		private bool _allowAgeChanged = true;

		// Token: 0x040027BE RID: 10174
		private bool AutoLoad = false;

		// Token: 0x040027BF RID: 10175
		private bool isAutobinding = true;

		// Token: 0x040027C0 RID: 10176
		private byte _idLoaidoituongKcb = 1;

		// Token: 0x040027C1 RID: 10177
		private short _idDoituongKcb = 1;

		// Token: 0x040027C2 RID: 10178
		private string _maDoituongKcb = "DV";

		// Token: 0x040027C3 RID: 10179
		private string _tenDoituongKcb = "Dịch vụ";

		// Token: 0x040027C4 RID: 10180
		private decimal _ptramBhytCu = 0m;

		// Token: 0x040027C5 RID: 10181
		private decimal _ptramBhytGocCu = 0m;

		// Token: 0x040027C6 RID: 10182
		private KcbLuotkham _objLuotkham = null;

		// Token: 0x040027C7 RID: 10183
		private KcbDanhsachBenhnhan objBenhnhan = null;

		// Token: 0x040027C8 RID: 10184
		private string ketquacheckthe = "";

		// Token: 0x040027C9 RID: 10185
		public KQNhanLichSuKCBBS ObjLichSuKcb2018;

		// Token: 0x040027CA RID: 10186
		private string maketqua = "";

		// Token: 0x040027CB RID: 10187
		private DmucDoituongkcb _objDoituongKcb = null;

		// Token: 0x040027CC RID: 10188
		private bool _currentQms = false;

		// Token: 0x040027CD RID: 10189
		private bool blnManual;

		// Token: 0x040027CE RID: 10190
		private int QMS_IdDichvuKcb = 0;

		// Token: 0x040027CF RID: 10191
		private int IdQMS = 0;

		// Token: 0x040027D0 RID: 10192
		private bool AllowTextChanged;

		// Token: 0x040027D1 RID: 10193
		private string _rowFilter = "1=1";

		// Token: 0x040027D2 RID: 10194
		private string _rowFilterQuanHuyen = "1=1";

		// Token: 0x040027D3 RID: 10195
		private bool DiachiBHYTCu;

		// Token: 0x040027D4 RID: 10196
		private bool DiachiBNCu;

		// Token: 0x040027D5 RID: 10197
		private string mavuasinh = "";

		// Token: 0x040027D6 RID: 10198
		private bool kieucheck = false;

		// Token: 0x020000F4 RID: 244
		// (Invoke) Token: 0x06001877 RID: 6263
		public delegate void OnActionSuccess();
	}
}
