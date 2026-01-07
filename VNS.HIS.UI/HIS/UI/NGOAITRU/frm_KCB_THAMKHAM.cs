using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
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
using VMS.HIS.BA.Forms;
using VMS.HIS.HLC.ASTM;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.Classess;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.Forms.BenhAn.Forms;
using VNS.HIS.UI.Forms.CanLamSang;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.Forms.NGOAITRU;
using VNS.HIS.UI.NOITRU;
using VNS.Libs;
using VNS.Properties;
using VNS.UCs;
using VNS.UI.QMS;

namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000F7 RID: 247
	public partial class frm_KCB_THAMKHAM : Form
	{
		// Token: 0x0600197A RID: 6522 RVA: 0x00322F4C File Offset: 0x0032114C
		public frm_KCB_THAMKHAM(string sthamso)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			this.Args = sthamso;
			this.log = LogManager.GetCurrentClassLogger();
			this.dtInput_Date.Value = (this.dtpCreatedDate.Value = globalVariables.SysDate);
			this.dtFromDate.Value = globalVariables.SysDate;
			this.dtToDate.Value = globalVariables.SysDate;
			this.LoadLaserPrinters();
			this.CauHinhQMS();
			this.CauHinhThamKham();
			this.InitEvents();
			List<string> list = sthamso.Split(new char[]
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
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600197B RID: 6523 RVA: 0x003232E4 File Offset: 0x003214E4
		// (set) Token: 0x0600197C RID: 6524 RVA: 0x003232FC File Offset: 0x003214FC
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

		// Token: 0x0600197D RID: 6525 RVA: 0x00323308 File Offset: 0x00321508
		private void InitEvents()
		{
			base.FormClosing += this.frm_LAOKHOA_Add_TIEPDON_BN_FormClosing;
			base.Load += this.frm_KCB_THAMKHAM_Load;
			base.KeyDown += this.frm_KCB_THAMKHAM_KeyDown;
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
			this.txtMaBenhChinh.GotFocus += this.txtMaBenhChinh_GotFocus;
			this.txtMaBenhChinh.KeyDown += this.txtMaBenhChinh_KeyDown;
			this.txtMaBenhChinh.TextChanged += this.txtMaBenhChinh_TextChanged;
			this.txtMach.LostFocus += this.txtMach_LostFocus;
			this.txtSongaydieutri.LostFocus += this.txtSongaydieutri_LostFocus;
			this.txtNhipTim.LostFocus += this.txtNhipTim_LostFocus;
			this.txtMaBenhphu.GotFocus += this.txtMaBenhphu_GotFocus;
			this.txtMaBenhphu.KeyDown += this.txtMaBenhphu_KeyDown;
			this.txtMaBenhphu.TextChanged += this.txtMaBenhphu_TextChanged;
			this.cmdSave.Click += this.cmdSave_Click;
			this.cmdInTTDieuTri.Click += this.cmdInTTDieuTri_Click;
			this.cmdNhapVien.Click += this.cmdNhapVien_Click;
			this.cmdHuyNhapVien.Click += this.cmdHuyNhapVien_Click;
			this.cmdCauHinh.Click += this.cmdCauHinh_Click;
			this.grdAssignDetail.CellUpdated += this.grdAssignDetail_CellUpdated;
			this.grdAssignDetail.SelectionChanged += this.grdAssignDetail_SelectionChanged;
			this.grdAssignDetail.MouseDoubleClick += this.grdAssignDetail_MouseDoubleClick;
			this.cmdInsertAssign.Click += this.cmdInsertAssign_Click;
			this.cmdUpdate.Click += this.cmdUpdate_Click;
			this.cmdDelteAssign.Click += this.cmdDelteAssign_Click;
			this.cboLaserPrinters.SelectedIndexChanged += this.cboLaserPrinters_SelectedIndexChanged;
			this.cmdPrintAssign.Click += this.cmdPrintAssign_Click;
			this.cboA4Donthuoc.SelectedIndexChanged += this.cboA4_SelectedIndexChanged;
			this.cboPrintPreviewDonthuoc.SelectedIndexChanged += this.cboPrintPreview_SelectedIndexChanged;
			this.cmdCreateNewPres.Click += this.cmdCreateNewPres_Click;
			this.cmdUpdatePres.Click += this.cmdUpdatePres_Click;
			this.cmdDeletePres.Click += this.cmdDeletePres_Click;
			this.cmdPrintPres.Click += this.cmdPrintPres_Click;
			this.mnuDelDrug.Click += this.mnuDelDrug_Click;
			this.mnuDelVTTH.Click += this.mnuDelVTTH_Click;
			this.mnuDeleteCLS.Click += this.mnuDeleteCLS_Click;
			this.cmdSearchBenhChinh.Click += this.cmdSearchBenhChinh_Click;
			this.cmdSearchBenhPhu.Click += this.cmdSearchBenhPhu_Click;
			this.cmdAddMaBenhPhu.Click += this.cmdAddMaBenhPhu_Click;
			this.cmdThamkhamConfig.Click += this.cmdThamkhamConfig_Click;
			this.chkAutocollapse.CheckedChanged += this.chkAutocollapse_CheckedChanged;
			this.grd_ICD.ColumnButtonClick += this.grd_ICD_ColumnButtonClick;
			this.chkHienthichitiet.CheckedChanged += this.chkHienthichitiet_CheckedChanged;
			this.cboA4Cls.SelectedIndexChanged += this.cboA4Cls_SelectedIndexChanged;
			this.cboPrintPreviewCLS.SelectedIndexChanged += this.cboPrintPreviewCLS_SelectedIndexChanged;
			this.cboA4Tomtatdieutringoaitru.SelectedIndexChanged += this.cboA4Tomtatdieutringoaitru_SelectedIndexChanged;
			this.cboPrintPreviewTomtatdieutringoaitru.SelectedIndexChanged += this.cboPrintPreviewTomtatdieutringoaitru_SelectedIndexChanged;
			this.cmdUnlock.Click += this.cmdUnlock_Click;
			this.cmdChuyenPhong.Click += this.cmdChuyenPhong_Click;
			this.txtChanDoanKemTheo._OnShowData += this.txtChanDoanKemTheo__OnShowData;
			this.txtChanDoan._OnShowData += this.txtChanDoan__OnShowData;
			this.txtKet_Luan._OnShowData += this.txtKet_Luan__OnShowData;
			this.txtHuongdieutri._OnShowData += this.txtHuongdieutri__OnShowData;
			this.txtNhommau._OnShowData += this.txtNhommau__OnShowData;
			this.txtNhanxet._OnShowData += this.txtNhanxet__OnShowData;
			this.txtCheDoAn._OnShowData += this.txtCheDoAn__OnShowData;
			this.txtNhommau._OnSaveAs += this.txtNhommau__OnSaveAs;
			this.txtKet_Luan._OnSaveAs += this.txtKet_Luan__OnSaveAs;
			this.txtHuongdieutri._OnSaveAs += this.txtHuongdieutri__OnSaveAs;
			this.txtChanDoan._OnSaveAs += this.txtChanDoan__OnSaveAs;
			this.txtChanDoanKemTheo._OnSaveAs += this.txtChanDoanKemTheo__OnSaveAs;
			this.txtNhanxet._OnSaveAs += this.txtNhanxet__OnSaveAs;
			this.txtCheDoAn._OnSaveAs += this.txtCheDoAn__OnSaveAs;
			this.cmdThemphieuVT.Click += this.cmdThemphieuVT_Click;
			this.cmdSuaphieuVT.Click += this.cmdSuaphieuVT_Click;
			this.cmdXoaphieuVT.Click += this.cmdXoaphieuVT_Click;
			this.cmdInphieuVT.Click += this.cmdInphieuVT_Click;
			this.mnuShowResult.Click += this.mnuShowResult_Click;
			this.lnkSize.Click += this.lnkSize_Click;
			this.cmdLuuChandoan.Click += this.cmdLuuChandoan_Click;
			this.txtMauKQ._OnEnterMe += this.txtMauKQ__OnEnterMe;
		}

		// Token: 0x0600197E RID: 6526 RVA: 0x00323AA0 File Offset: 0x00321CA0
		private void txtMauKQ__OnEnterMe()
		{
			try
			{
				if (Utility.isValidGrid(this.grdAssignDetail))
				{
					int idDichvuChitiet = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.IdChitietdichvu), 0);
					int idchidinhchitiet = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.IdChitietchidinh), 0);
					this.FillDynamicValues(idDichvuChitiet, idchidinhchitiet);
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x0600197F RID: 6527 RVA: 0x00323B24 File Offset: 0x00321D24
		private void grdAssignDetail_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.ShowResult();
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x00323B30 File Offset: 0x00321D30
		private void cmdLuuChandoan_Click(object sender, EventArgs e)
		{
			try
			{
				if (!string.IsNullOrEmpty(this.txtMaBenhChinh.Text))
				{
					if (string.IsNullOrEmpty(this.txtTenBenhChinh.Text))
					{
						Utility.ShowMsg("Tên bệnh chính không được để trống khi chẩn đoán mã bệnh", "Thông báo");
					}
					else if (!Utility.Coquyen("quyen_khamtatcacacphong_ngoaitru") && Utility.Int16Dbnull(this.objkcbdangky.IdPhongkham) != Utility.Int16Dbnull(globalVariables.IdPhongNhanvien))
					{
						Utility.ShowMsg("Bệnh nhân không thuộc phòng khám này. \n Người dùng không được phân quyền khám tất cả các phòng!", "Thông báo");
					}
					else
					{
						this.cmdLuuChandoan.Enabled = false;
						DataTable dataTable = SPs.KcbGetthongtinLuotkham(this.objLuotkham.MaLuotkham, new long?(this.objLuotkham.IdBenhnhan)).GetDataSet().Tables[0];
						if (dataTable.Rows.Count <= 0)
						{
							Utility.ShowMsg("Không tồn tại bệnh nhân! Bạn cần nạp lại thông tin dữ liệu", "Thông Báo");
						}
						else
						{
							ActionResult actionResult = this._KCB_THAMKHAM.LuuHoibenhvaChandoan(this.TaoDulieuChandoanKetluan(), null, false);
							if (actionResult == ActionResult.Success)
							{
								this._KcbChandoanKetluan.IsNew = false;
								this._KcbChandoanKetluan.MarkOld();
							}
							Thread.Sleep(2000);
							this.cmdLuuChandoan.Enabled = true;
						}
					}
				}
				else if (!Utility.Coquyen("quyen_khamtatcacacphong_ngoaitru") && Utility.Int16Dbnull(this.objkcbdangky.IdPhongkham) != Utility.Int16Dbnull(globalVariables.IdPhongNhanvien))
				{
					Utility.ShowMsg("Bệnh nhân không thuộc phòng khám này. \n Người dùng không được phân quyền khám tất cả các phòng!", "Thông báo");
				}
				else
				{
					this.cmdLuuChandoan.Enabled = false;
					ActionResult actionResult = this._KCB_THAMKHAM.LuuHoibenhvaChandoan(this.TaoDulieuChandoanKetluan(), null, false);
					if (actionResult == ActionResult.Success)
					{
						this._KcbChandoanKetluan.IsNew = false;
						this._KcbChandoanKetluan.MarkOld();
					}
					Thread.Sleep(2000);
					this.cmdLuuChandoan.Enabled = true;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06001981 RID: 6529 RVA: 0x00323D80 File Offset: 0x00321F80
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

		// Token: 0x06001982 RID: 6530 RVA: 0x00323E9C File Offset: 0x0032209C
		private void lnkSize_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._DynamicInputProperties);
			if (frm_Properties.ShowDialog() == DialogResult.OK)
			{
				this.ShowResult();
			}
		}

		// Token: 0x06001983 RID: 6531 RVA: 0x00323ED0 File Offset: 0x003220D0
		private void mnuShowResult_Click(object sender, EventArgs e)
		{
			this.mnuShowResult.Tag = (this.mnuShowResult.Checked ? "1" : "0");
			if (PropertyLib._ThamKhamProperties.HienthiKetquaCLSTrongluoiChidinh)
			{
				Utility.ShowColumns(this.grdAssignDetail, this.mnuShowResult.Checked ? this.lstResultColumns : this.lstVisibleColumns);
			}
			else
			{
				this.grdAssignDetail_SelectionChanged(this.grdAssignDetail, e);
			}
		}

		// Token: 0x06001984 RID: 6532 RVA: 0x00323F50 File Offset: 0x00322150
		private void txtChanDoanKemTheo__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtChanDoanKemTheo.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtChanDoanKemTheo.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtChanDoanKemTheo.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtChanDoanKemTheo.myCode;
					this.txtChanDoanKemTheo.Init();
					this.txtChanDoanKemTheo.SetCode(myCode);
					this.txtChanDoanKemTheo.Focus();
				}
			}
		}

		// Token: 0x06001985 RID: 6533 RVA: 0x00323FEC File Offset: 0x003221EC
		private void txtChanDoan__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtChanDoan.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtChanDoan.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtChanDoan.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtChanDoan.myCode;
					this.txtChanDoan.Init();
					this.txtChanDoan.SetCode(myCode);
					this.txtChanDoan.Focus();
				}
			}
		}

		// Token: 0x06001986 RID: 6534 RVA: 0x00324088 File Offset: 0x00322288
		private void txtNhanxet__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtNhanxet.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtNhanxet.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtNhanxet.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtNhanxet.myCode;
					this.txtNhanxet.Init();
					this.txtNhanxet.SetCode(myCode);
					this.txtNhanxet.Focus();
				}
			}
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x00324124 File Offset: 0x00322324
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

		// Token: 0x06001988 RID: 6536 RVA: 0x003241C0 File Offset: 0x003223C0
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

		// Token: 0x06001989 RID: 6537 RVA: 0x0032425C File Offset: 0x0032245C
		private void txtNhommau__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtNhommau.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtNhommau.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtNhommau.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtNhommau.myCode;
					this.txtNhommau.Init();
					this.txtNhommau.SetCode(myCode);
					this.txtNhommau.Focus();
				}
			}
		}

		// Token: 0x0600198A RID: 6538 RVA: 0x003242F8 File Offset: 0x003224F8
		private void txtCheDoAn__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtCheDoAn.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtCheDoAn.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtCheDoAn.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtCheDoAn.myCode;
					this.txtCheDoAn.Init();
					this.txtCheDoAn.SetCode(myCode);
					this.txtCheDoAn.Focus();
				}
			}
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x00324394 File Offset: 0x00322594
		private void txtNhanxet__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtNhanxet.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtNhanxet.myCode;
				this.txtNhanxet.Init();
				this.txtNhanxet.SetCode(myCode);
				this.txtNhanxet.Focus();
			}
		}

		// Token: 0x0600198C RID: 6540 RVA: 0x003243F8 File Offset: 0x003225F8
		private void txtNhommau__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtNhommau.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtNhommau.myCode;
				this.txtNhommau.Init();
				this.txtNhommau.SetCode(myCode);
				this.txtNhommau.Focus();
			}
		}

		// Token: 0x0600198D RID: 6541 RVA: 0x0032445C File Offset: 0x0032265C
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

		// Token: 0x0600198E RID: 6542 RVA: 0x003244C0 File Offset: 0x003226C0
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

		// Token: 0x0600198F RID: 6543 RVA: 0x00324524 File Offset: 0x00322724
		private void txtCheDoAn__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtCheDoAn.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtCheDoAn.myCode;
				this.txtCheDoAn.Init();
				this.txtCheDoAn.SetCode(myCode);
				this.txtCheDoAn.Focus();
			}
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x00324588 File Offset: 0x00322788
		private void txtChanDoanKemTheo__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtChanDoanKemTheo.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtChanDoanKemTheo.myCode;
				this.txtChanDoanKemTheo.Init();
				this.txtChanDoanKemTheo.SetCode(myCode);
				this.txtChanDoanKemTheo.Focus();
			}
		}

		// Token: 0x06001991 RID: 6545 RVA: 0x003245EC File Offset: 0x003227EC
		private void txtChanDoan__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtChanDoan.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtChanDoan.myCode;
				this.txtChanDoan.Init();
				this.txtChanDoan.SetCode(myCode);
				this.txtChanDoan.Focus();
			}
		}

		// Token: 0x06001992 RID: 6546 RVA: 0x00324650 File Offset: 0x00322850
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

		// Token: 0x06001993 RID: 6547 RVA: 0x00324870 File Offset: 0x00322A70
		private void UpdateDatatable()
		{
		}

		// Token: 0x06001994 RID: 6548 RVA: 0x00324873 File Offset: 0x00322A73
		private void cmdUnlock_Click(object sender, EventArgs e)
		{
			this.Unlock();
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x00324880 File Offset: 0x00322A80
		private bool KiemTraBenhAn(string loaibenhan)
		{
			if (loaibenhan != null)
			{
				if (loaibenhan == "CTT")
				{
					SqlQuery sqlQuery = new Select().From(KcbBaCaytranhthai.Schema).Where(KcbBaCaytranhthai.Columns.IdBenhnhan).IsEqualTo(Utility.sDbnull(this.txtPatient_ID.Text));
				}
			}
			return true;
		}

		// Token: 0x06001996 RID: 6550 RVA: 0x003248DC File Offset: 0x00322ADC
		private void BenhAnSanKhoa()
		{
			FrmHoSoCayThuocTranhThai frmHoSoCayThuocTranhThai = new FrmHoSoCayThuocTranhThai();
			frmHoSoCayThuocTranhThai.Idbenhnhan = Utility.Int64Dbnull(this.txtPatient_ID.Text);
			frmHoSoCayThuocTranhThai.Loaibenhan = Utility.sDbnull(this.txtbenhan.MyCode);
			string text = Utility.sDbnull(this.txtbenhan.MyCode);
			SqlQuery sqlQuery;
			if (text != null)
			{
				if (text == "CTT")
				{
					sqlQuery = new Select().From(KcbBaCaytranhthai.Schema).Where(KcbBaCaytranhthai.Columns.IdBenhnhan).IsEqualTo(Utility.sDbnull(this.txtPatient_ID.Text));
					goto IL_183;
				}
				if (text == "THV")
				{
					sqlQuery = new Select().From(KcbBaThaovong.Schema).Where(KcbBaThaovong.Columns.IdBenhnhan).IsEqualTo(Utility.sDbnull(this.txtPatient_ID.Text));
					goto IL_183;
				}
				if (text == "TQC")
				{
					sqlQuery = new Select().From(KcbBaThaoquecay.Schema).Where(KcbBaThaoquecay.Columns.IdBenhnhan).IsEqualTo(Utility.sDbnull(this.txtPatient_ID.Text));
					goto IL_183;
				}
				if (text == "DDC")
				{
					sqlQuery = new Select().From(KcbBaDatdungcu.Schema).Where(KcbBaDatdungcu.Columns.IdBenhnhan).IsEqualTo(Utility.sDbnull(this.txtPatient_ID.Text));
					goto IL_183;
				}
			}
			sqlQuery = new Select().From(KcbBaCaytranhthai.Schema).Where(KcbBaCaytranhthai.Columns.IdBenhnhan).IsEqualTo(Utility.sDbnull(this.txtPatient_ID.Text));
			IL_183:
			if (sqlQuery.GetRecordCount() > 0)
			{
				frmHoSoCayThuocTranhThai.EmAction = action.Update;
			}
			else
			{
				frmHoSoCayThuocTranhThai.EmAction = action.Insert;
			}
			frmHoSoCayThuocTranhThai.ShowDialog();
			this.ThongBaoBenhAn(this.txtPatient_ID.Text);
		}

		// Token: 0x06001997 RID: 6551 RVA: 0x00324AAC File Offset: 0x00322CAC
		private void BenhAnThuong()
		{
			try
			{
				FrmBenhAnThuong frmBenhAnThuong = new FrmBenhAnThuong();
				frmBenhAnThuong.Loaibenhan = this.txtbenhan.MyCode;
				frmBenhAnThuong.txtMaBN.Text = this.txtPatient_ID.Text;
				frmBenhAnThuong.txtMaLanKham.Text = this.m_strMaLuotkham;
				frmBenhAnThuong.txtHuyetApTu.Text = Utility.sDbnull(this.txtHa.Text);
				frmBenhAnThuong.txtNhietDo.Text = Utility.sDbnull(this.txtNhietDo.Text);
				frmBenhAnThuong.txtNhipTho.Text = Utility.sDbnull(this.txtNhipTho.Text);
				frmBenhAnThuong.txtMach.Text = Utility.sDbnull(this.txtNhipTim.Text);
				frmBenhAnThuong.txtCanNang.Text = Utility.sDbnull(this.txtCannang.Text, 0);
				frmBenhAnThuong.txtChieuCao.Text = Utility.sDbnull(this.txtChieucao.Text, 0);
				frmBenhAnThuong.txtBMI.Text = string.Format("{0:0.00}", Convert.ToDouble(Utility.DoubletoDbnull(this.txtCannang.Text, 0)) / (Convert.ToDouble(Utility.DoubletoDbnull(this.txtChieucao.Text, 100)) / 100.0 * (Convert.ToDouble(Utility.DoubletoDbnull(this.txtChieucao.Text, 100)) / 100.0)));
				string text = "";
				string text2 = "";
				string text3 = "";
				string text4 = "";
				string text5 = "";
				string text6 = "";
				DataSet dataSet = new Select(new string[]
				{
					"*"
				}).From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.Columns.IdKham).IsEqualTo(Utility.Int32Dbnull(this.txtExam_ID.Text.Trim())).ExecuteDataSet();
				DataTable dataTable = dataSet.Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					this.GetChanDoan(Utility.sDbnull(dataTable.Rows[0][KcbChandoanKetluan.Columns.MabenhChinh], ""), Utility.sDbnull(dataTable.Rows[0][KcbChandoanKetluan.Columns.MabenhPhu], ""), ref text, ref text2);
				}
				frmBenhAnThuong.txtkbChanDoanRaVien.Text = text;
				frmBenhAnThuong.txtkbMa.Text = text2;
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					this.GetChanDoanChinhPhu(Utility.sDbnull(dataTable.Rows[0][KcbChandoanKetluan.Columns.MabenhChinh], ""), Utility.sDbnull(dataTable.Rows[0][KcbChandoanKetluan.Columns.MabenhPhu], ""), ref text3, ref text4, ref text5, ref text6);
				}
				SqlQuery sqlQuery;
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong_off("KCB_BA_TAONHIEUBENHAN", "0", false) == "1")
				{
					sqlQuery = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.IdBnhan).IsEqualTo(Utility.sDbnull(this.txtPatient_ID.Text)).And(KcbBenhAn.Columns.LoaiBa).IsEqualTo(frmBenhAnThuong.Loaibenhan);
				}
				else
				{
					sqlQuery = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.IdBnhan).IsEqualTo(Utility.sDbnull(this.txtPatient_ID.Text));
				}
				if (sqlQuery.GetRecordCount() > 0)
				{
					frmBenhAnThuong.EmAction = action.Update;
				}
				else
				{
					frmBenhAnThuong.EmAction = action.Insert;
				}
				frmBenhAnThuong.ShowDialog();
				this.ThongBaoBenhAn(this.txtPatient_ID.Text);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x06001998 RID: 6552 RVA: 0x00324ED8 File Offset: 0x003230D8
		private void ThongBaoBenhAn(string idBnhan)
		{
			DataTable dataTable = SPs.KcbBenhanThongbao(new long?(Utility.Int64Dbnull(idBnhan))).GetDataSet().Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				this.txtbenhan.Init(globalVariables.gv_danhmucbenhan, new List<string>
				{
					DmucBenhan.Columns.NhomBa,
					DmucBenhan.Columns.MaBenhan,
					DmucBenhan.Columns.TenBenhan
				});
				this.lblBANgoaitru.ForeColor = Color.Black;
				this.lblBANgoaitru.Text = "Đã có số lưu Bệnh án ngoại trú, Người Tạo:" + Utility.sDbnull(dataTable.Rows[0]["NGUOI_TAO"]);
				this.txtbenhan.SetCode(dataTable.Rows[0]["LOAI_BA"]);
				this.txtbenhan.ReadOnly = true;
			}
			else
			{
				this.lblBANgoaitru.ForeColor = Color.Black;
				this.lblBANgoaitru.Text = "BN chưa có số lưu Bệnh án ngoại trú";
				DataRow[] source = globalVariables.gv_danhmucbenhan.Select(" id_gioitinh = 2  OR  id_gioitinh = " + this.objBenhnhan.IdGioitinh);
				if (source.Any<DataRow>())
				{
					DataTable dataTable2 = globalVariables.gv_danhmucbenhan.Select(" id_gioitinh = 2  OR  id_gioitinh = " + this.objBenhnhan.IdGioitinh).CopyToDataTable<DataRow>();
					if (dataTable2.Rows.Count > 0)
					{
						this.txtbenhan.Init(dataTable2, new List<string>
						{
							DmucBenhan.Columns.NhomBa,
							DmucBenhan.Columns.MaBenhan,
							DmucBenhan.Columns.TenBenhan
						});
						this.txtbenhan.SetCode("");
						this.txtbenhan.ReadOnly = false;
					}
				}
			}
		}

		// Token: 0x06001999 RID: 6553 RVA: 0x003250D0 File Offset: 0x003232D0
		private void chkHienthichitiet_CheckedChanged(object sender, EventArgs e)
		{
			this.grdAssignDetail.GroupMode = (this.chkHienthichitiet.Checked ? GroupMode.Expanded : GroupMode.Collapsed);
			this.grdAssignDetail.Refresh();
			Application.DoEvents();
		}

		// Token: 0x0600199A RID: 6554 RVA: 0x00325104 File Offset: 0x00323304
		private void chkAutocollapse_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._ThamKhamProperties.TudongthugonCLS = this.chkAutocollapse.Checked;
			PropertyLib.SaveProperty(PropertyLib._ThamKhamProperties);
			if (PropertyLib._ThamKhamProperties.TudongthugonCLS)
			{
				this.grdAssignDetail.GroupMode = GroupMode.Collapsed;
			}
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x00325154 File Offset: 0x00323354
		private void cmdThamkhamConfig_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._ThamKhamProperties);
			frm_Properties.ShowDialog();
			this.CauHinhThamKham();
		}

		// Token: 0x0600199C RID: 6556 RVA: 0x0032517C File Offset: 0x0032337C
		private void CauHinhThamKham()
		{
			this.cmdHuyChuyenCan.Visible = globalVariables.IsAdmin;
			if (PropertyLib._ThamKhamProperties != null)
			{
				this.cboA4Donthuoc.Text = ((PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4) ? "A4" : "A5");
				this.cboPrintPreviewDonthuoc.SelectedIndex = (PropertyLib._MayInProperties.PreviewInDonthuoc ? 0 : 1);
				this.cboA4Cls.Text = ((PropertyLib._MayInProperties.CoGiayInCLS == Papersize.A4) ? "A4" : "A5");
				this.cboPrintPreviewCLS.SelectedIndex = (PropertyLib._MayInProperties.PreviewInCLS ? 0 : 1);
				this.cboA4Tomtatdieutringoaitru.Text = ((PropertyLib._MayInProperties.CoGiayInTomtatDieutriNgoaitru == Papersize.A4) ? "A4" : "A5");
				this.cboPrintPreviewTomtatdieutringoaitru.SelectedIndex = (PropertyLib._MayInProperties.PreviewInTomtatDieutriNgoaitru ? 0 : 1);
				this.uiStatusBar1.Visible = !PropertyLib._ThamKhamProperties.HideStatusBar;
				this.cboLaserPrinters.Text = PropertyLib._MayInProperties.TenMayInBienlai;
				this.chkAutocollapse.Checked = PropertyLib._ThamKhamProperties.TudongthugonCLS;
				this.cmdPrintPres.Visible = PropertyLib._ThamKhamProperties.ChophepIndonthuoc;
				this.grdList.Height = ((PropertyLib._ThamKhamProperties.ChieucaoluoidanhsachBenhnhan <= 0) ? 0 : PropertyLib._ThamKhamProperties.ChieucaoluoidanhsachBenhnhan);
				this.grpSearch.Height = (PropertyLib._ThamKhamProperties.AntimkiemNangcao ? 0 : 145);
				if (this.uiTabKqCls.Width > 0)
				{
					this.uiTabKqCls.Width = PropertyLib._ThamKhamProperties.DorongVungKetquaCLS;
				}
				this.lblthiluc.Visible = (this.lblthilucmp.Visible = (this.lblthilucmt.Visible = (this.lblnhanap.Visible = (this.lblnhanapmp.Visible = (this.lblnhanapmt.Visible = (this.txtnhanap_mp.Visible = (this.txtnhanap_mt.Visible = (this.txtthiluc_mp.Visible = (this.txtthiluc_mt.Visible = PropertyLib._ThamKhamProperties.HienThiThongSoMat)))))))));
			}
			if (PropertyLib._AppProperties != null)
			{
				this.uiStatusBar1.VisualStyle = PropertyLib._AppProperties._StatusVisualStyle;
			}
		}

		// Token: 0x0600199D RID: 6557 RVA: 0x00325404 File Offset: 0x00323604
		private void grdList_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.HienthithongtinBn();
			}
		}

		// Token: 0x0600199E RID: 6558 RVA: 0x0032542C File Offset: 0x0032362C
		private void grdList_MouseClick(object sender, MouseEventArgs e)
		{
			if (PropertyLib._ThamKhamProperties.ViewAfterClick && !this._buttonClick)
			{
				this.HienthithongtinBn();
			}
			this._buttonClick = false;
		}

		// Token: 0x0600199F RID: 6559 RVA: 0x00325462 File Offset: 0x00323662
		private void cboPrintPreview_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.PreviewInDonthuoc = (this.cboPrintPreviewDonthuoc.SelectedIndex == 0);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x060019A0 RID: 6560 RVA: 0x00325489 File Offset: 0x00323689
		private void cboA4_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.CoGiayInDonthuoc = ((this.cboA4Donthuoc.SelectedIndex == 0) ? Papersize.A4 : Papersize.A5);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x060019A1 RID: 6561 RVA: 0x003254B4 File Offset: 0x003236B4
		private void cboPrintPreviewCLS_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.PreviewInCLS = (this.cboPrintPreviewCLS.SelectedIndex == 0);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x003254DB File Offset: 0x003236DB
		private void cboA4Cls_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.CoGiayInCLS = ((this.cboA4Cls.SelectedIndex == 0) ? Papersize.A4 : Papersize.A5);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x060019A3 RID: 6563 RVA: 0x00325506 File Offset: 0x00323706
		private void cboPrintPreviewTomtatdieutringoaitru_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.PreviewInTomtatDieutriNgoaitru = (this.cboPrintPreviewTomtatdieutringoaitru.SelectedIndex == 0);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x060019A4 RID: 6564 RVA: 0x0032552D File Offset: 0x0032372D
		private void cboA4Tomtatdieutringoaitru_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.CoGiayInTomtatDieutriNgoaitru = ((this.cboA4Tomtatdieutringoaitru.SelectedIndex == 0) ? Papersize.A4 : Papersize.A5);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x060019A5 RID: 6565 RVA: 0x00325558 File Offset: 0x00323758
		private void grdList_DoubleClick(object sender, EventArgs e)
		{
			this.HienthithongtinBn();
		}

		// Token: 0x060019A6 RID: 6566 RVA: 0x00325578 File Offset: 0x00323778
		private void ShowOnMonitor2()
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
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x060019A7 RID: 6567 RVA: 0x00325700 File Offset: 0x00323900
		private void ShowScreen()
		{
			if (PropertyLib._HISQMSProperties != null)
			{
				if (PropertyLib._HISQMSProperties.IsQMS)
				{
					this.ShowOnMonitor2();
				}
			}
		}

		// Token: 0x060019A8 RID: 6568 RVA: 0x00325764 File Offset: 0x00323964
		private bool CheckOpened(string name)
		{
			FormCollection openForms = Application.OpenForms;
			return openForms.Cast<Form>().Any((Form frm) => frm.Text == name);
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x003257A0 File Offset: 0x003239A0
		private void frm_LAOKHOA_Add_TIEPDON_BN_FormClosing(object sender, FormClosingEventArgs e)
		{
			Utility.FreeLockObject(this.m_strMaLuotkham);
			if (this.objSoKham != null && !this.CheckOpened(this.objSoKham.Name))
			{
				this.objSoKham.Close();
			}
		}

		// Token: 0x060019AA RID: 6570 RVA: 0x003257E8 File Offset: 0x003239E8
		private void CauHinhQMS()
		{
			if (PropertyLib._HISQMSProperties.IsQMS)
			{
				this.ShowScreen();
			}
		}

		// Token: 0x060019AB RID: 6571 RVA: 0x00325810 File Offset: 0x00323A10
		private void AddShortCut_KETLUAN()
		{
			try
			{
				if (this.m_kl != null)
				{
					if (!this.m_kl.Columns.Contains("ShortCut"))
					{
						this.m_kl.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in this.m_kl.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[DmucChung.Columns.Ten].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucChung.Columns.Ten].ToString().Trim());
						string text2 = dataRow[DmucChung.Columns.Ma].ToString().Trim();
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
		}

		// Token: 0x060019AC RID: 6572 RVA: 0x00325A44 File Offset: 0x00323C44
		private void txtMaBenhphu_GotFocus(object sender, EventArgs e)
		{
			this.txtMaBenhphu_TextChanged(this.txtMaBenhphu, e);
		}

		// Token: 0x060019AD RID: 6573 RVA: 0x00325A55 File Offset: 0x00323C55
		private void txtMaBenhChinh_GotFocus(object sender, EventArgs e)
		{
		}

		// Token: 0x060019AE RID: 6574 RVA: 0x00325A58 File Offset: 0x00323C58
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.SearchPatient();
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x00325A64 File Offset: 0x00323C64
		private void InitData()
		{
			try
			{
				this.m_dtKhoaNoiTru = globalVariables.gv_KhoaNoitru;
				if (File.Exists(Application.StartupPath + "\\CAUHINH\\chkintachphieu.txt"))
				{
					this.chkIntach.Checked = (Convert.ToInt16(File.ReadAllText(Application.StartupPath + "\\CAUHINH\\chkintachphieu.txt")) == 1);
				}
				this.m_dtBenhAn = globalVariables.gv_danhmucbenhan;
				this.txtbenhan.Init(this.m_dtBenhAn, new List<string>
				{
					DmucBenhan.Columns.NhomBa,
					DmucBenhan.Columns.MaBenhan,
					DmucBenhan.Columns.TenBenhan
				});
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x060019B0 RID: 6576 RVA: 0x00325B40 File Offset: 0x00323D40
		private void SearchPatient()
		{
			try
			{
				this.ClearControl();
				this.m_strMaLuotkham = "";
				this.objkcbdangky = null;
				this.objBenhnhan = null;
				this.objLuotkham = null;
				if (this.dt_ICD_PHU != null)
				{
					this.dt_ICD_PHU.Clear();
				}
				if (this.m_dtAssignDetail != null)
				{
					this.m_dtAssignDetail.Clear();
				}
				if (this.m_dtPresDetail != null)
				{
					this.m_dtPresDetail.Clear();
				}
				DateTime value = this.dtFromDate.Value;
				DateTime value2 = this.dtToDate.Value;
				int soPhieu = -1;
				int num;
				if (!string.IsNullOrEmpty(this.txtSoKham.Text))
				{
					soPhieu = Utility.Int32Dbnull(this.txtSoKham.Text, -1);
					num = -1;
				}
				else
				{
					num = (this.radChuaKham.Checked ? 0 : 1);
				}
				if (this.cboPhongKhamNgoaiTru.SelectedIndex == 0)
				{
					this.m_dtDanhsachbenhnhanthamkham = this._KCB_THAMKHAM.LayDSachBnhanThamkham((!this.chkByDate.Checked) ? globalVariables.SysDate.AddDays(-7.0) : value, (!this.chkByDate.Checked) ? globalVariables.SysDate : value2, this.txtTenBN.Text, num, soPhieu, globalVariables.StrQheNvpk, this.kieukham, globalVariables.MA_KHOA_THIEN);
				}
				else
				{
					this.m_dtDanhsachbenhnhanthamkham = this._KCB_THAMKHAM.LayDSachBnhanThamkham((!this.chkByDate.Checked) ? globalVariables.SysDate.AddDays(-7.0) : value, (!this.chkByDate.Checked) ? globalVariables.SysDate : value2, this.txtTenBN.Text, num, soPhieu, Utility.sDbnull(this.cboPhongKhamNgoaiTru.SelectedValue), this.kieukham, globalVariables.MA_KHOA_THIEN);
				}
				if (!this.m_dtDanhsachbenhnhanthamkham.Columns.Contains("MAUSAC"))
				{
					this.m_dtDanhsachbenhnhanthamkham.Columns.Add("MAUSAC", typeof(int));
				}
				Utility.SetDataSourceForDataGridEx_Basic(this.grdList, this.m_dtDanhsachbenhnhanthamkham, true, true, "", KcbDangkyKcb.Columns.SttKham);
				if (this.dt_ICD_PHU != null && !this.dt_ICD_PHU.Columns.Contains(DmucBenh.Columns.MaBenh))
				{
					this.dt_ICD_PHU.Columns.Add(DmucBenh.Columns.MaBenh, typeof(string));
				}
				if (this.dt_ICD_PHU != null && !this.dt_ICD_PHU.Columns.Contains(DmucBenh.Columns.TenBenh))
				{
					this.dt_ICD_PHU.Columns.Add(DmucBenh.Columns.TenBenh, typeof(string));
				}
				this.grd_ICD.DataSource = this.dt_ICD_PHU;
				this.cmdUnlock.Visible = false;
				this.ModifyCommmands();
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060019B1 RID: 6577 RVA: 0x00325E64 File Offset: 0x00324064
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
				if (globalVariables.IsAdmin)
				{
					this.txtBacsi.Enabled = true;
				}
				else
				{
					this.txtBacsi.Enabled = false;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x060019B2 RID: 6578 RVA: 0x00325F44 File Offset: 0x00324144
		private void ModifyCommmands()
		{
			try
			{
				this.cmdPrintPres.Enabled = !string.IsNullOrEmpty(this.m_strMaLuotkham);
				this.cmdPrintPres.Enabled = (Utility.isValidGrid(this.grdPresDetail) && !string.IsNullOrEmpty(this.m_strMaLuotkham));
				this.cmdPrintAssign.Enabled = (Utility.isValidGrid(this.grdAssignDetail) && !string.IsNullOrEmpty(this.m_strMaLuotkham));
				this.chkIntach.Enabled = this.cmdPrintAssign.Enabled;
				this.cboServicePrint.Enabled = this.cmdPrintAssign.Enabled;
				this.tabDiagInfo.Enabled = (this.objLuotkham != null && !string.IsNullOrEmpty(this.m_strMaLuotkham));
				this.cmdPrintPres.Enabled = (this.cmdDeletePres.Enabled = (this.cmdUpdatePres.Enabled = (Utility.isValidGrid(this.grdPresDetail) && !string.IsNullOrEmpty(this.m_strMaLuotkham))));
				this.cmdInphieuVT.Enabled = (this.cmdXoaphieuVT.Enabled = (this.cmdSuaphieuVT.Enabled = (Utility.isValidGrid(this.grdVTTH) && !string.IsNullOrEmpty(this.m_strMaLuotkham))));
				this.cmdUpdate.Enabled = (this.cmdDelteAssign.Enabled = (Utility.isValidGrid(this.grdAssignDetail) && !string.IsNullOrEmpty(this.m_strMaLuotkham)));
				this.cmdConfirm.Enabled = (Utility.isValidGrid(this.grdAssignDetail) && !string.IsNullOrEmpty(this.m_strMaLuotkham));
				this.chkDaThucHien.Visible = this.chkDaThucHien.Checked;
				if (this.objLuotkham != null)
				{
					if (this.objLuotkham.Locked == 1 || this.objLuotkham.TrangthaiNoitru >= 1)
					{
						this.cmdInsertAssign.Enabled = (this.cmdSave.Enabled = (this.cmdUpdate.Enabled = (this.cmdDelteAssign.Enabled = (this.cmdCreateNewPres.Enabled = (this.cmdUpdatePres.Enabled = (this.cmdDeletePres.Enabled = (this.cmdThemphieuVT.Enabled = (this.cmdSuaphieuVT.Enabled = (this.cmdXoaphieuVT.Enabled = false)))))))));
					}
					else
					{
						this.cmdInsertAssign.Enabled = !string.IsNullOrEmpty(this.m_strMaLuotkham);
						this.cmdCreateNewPres.Enabled = !string.IsNullOrEmpty(this.m_strMaLuotkham);
						this.cmdThemphieuVT.Enabled = !string.IsNullOrEmpty(this.m_strMaLuotkham);
					}
					this.mnuDeleteCLS.Enabled = this.cmdUpdate.Enabled;
					this.cmdphieupttt.Enabled = this.cmdUpdate.Enabled;
					this.cmdgiaychapnhanpttt.Enabled = this.cmdUpdate.Enabled;
					this.ctxDelDrug.Enabled = this.cmdUpdatePres.Enabled;
				}
				if (this.objkcbdangky != null)
				{
					if (!Utility.Coquyen("quyen_khamtatcacacphong_ngoaitru"))
					{
						this.cmdInsertAssign.Enabled = (this.cmdUpdate.Enabled = (this.cmdDelteAssign.Enabled = (this.cmdCreateNewPres.Enabled = (this.cmdUpdatePres.Enabled = (this.cmdDeletePres.Enabled = (Utility.Int16Dbnull(this.objkcbdangky.IdPhongkham) == Utility.Int16Dbnull(globalVariables.IdPhongNhanvien)))))));
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x060019B3 RID: 6579 RVA: 0x00326374 File Offset: 0x00324574
		private bool InVali()
		{
			return true;
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x00326388 File Offset: 0x00324588
		private void HienThiChuyenCan()
		{
			int num = Utility.Int32Dbnull(this.grdAssignDetail.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), -1);
			if (this.m_dtAssignDetail.Select("trangthai_chitiet >3 and id_chidinh = '" + num + "'").Length > 0)
			{
				this.cmdConfirm.Enabled = false;
				this.cmdConfirm.Text = "Đã có kết quả";
				this.cmdConfirm.Tag = 3;
			}
			if (this.m_dtAssignDetail.Select("trangthai_chuyencls in(1,2,3) and id_chidinh = '" + num + "'").Length > 0)
			{
				this.cmdConfirm.Text = "Hủy chuyển CLS";
				this.cmdConfirm.Tag = 2;
			}
			if (this.m_dtAssignDetail.Select("trangthai_chuyencls=0 and id_chidinh = '" + num + "'").Length > 0)
			{
				this.cmdConfirm.Enabled = true;
				this.cmdConfirm.Text = "Chuyển CLS";
				this.cmdConfirm.Tag = 1;
			}
		}

		// Token: 0x060019B5 RID: 6581 RVA: 0x003264C0 File Offset: 0x003246C0
		private void Laythongtinchidinhngoaitru()
		{
			this.ds = this._KCB_THAMKHAM.LaythongtinCLSVaThuoc(Utility.Int32Dbnull(this.txtPatient_ID.Text, -1), Utility.sDbnull(this.m_strMaLuotkham, ""), Utility.Int32Dbnull(this.txtExam_ID.Text));
			this.m_dtAssignDetail = this.ds.Tables[0];
			this.m_dtPresDetail = this.ds.Tables[1];
			this.m_dtVTTH = this.ds.Tables[2];
			Utility.SetDataSourceForDataGridEx(this.grdAssignDetail, this.m_dtAssignDetail, false, true, "", "");
			this.grdAssignDetail.MoveFirst();
			this.HienThiChuyenCan();
			this.m_dtDonthuocChitiet_View = this.m_dtPresDetail.Clone();
			foreach (object obj in this.m_dtPresDetail.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["CHON"] = 0;
				DataRow[] array = this.m_dtDonthuocChitiet_View.Select(string.Concat(new string[]
				{
					KcbDonthuocChitiet.Columns.IdThuoc,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.IdThuoc], "-1"),
					" AND ",
					KcbDonthuocChitiet.Columns.DonGia,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia], "-1"),
					" AND ",
					KcbDonthuocChitiet.Columns.TuTuc,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.TuTuc], "-1"),
					" AND ",
					KcbDonthuocChitiet.Columns.IdDonthuoc,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.IdDonthuoc], "-1")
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
			this.BindingNhomInPhieu();
		}

		// Token: 0x060019B6 RID: 6582 RVA: 0x00326D3C File Offset: 0x00324F3C
		private void BindingNhomInPhieu()
		{
			string text = "";
			if (this.m_dtAssignDetail.Rows.Count > 0)
			{
				foreach (DataRow dataRow in this.m_dtAssignDetail.AsEnumerable())
				{
					text = string.Concat(new object[]
					{
						text,
						"'",
						dataRow["nhom_in_cls"],
						"',"
					});
				}
				text = "(" + text.Remove(text.Length - 1) + ")";
			}
			DataTable dataTable = THU_VIEN_CHUNG.LayDulieuDanhmucChung("NHOM_INPHIEU_CLS", true);
			if (dataTable.Rows.Count > 0 && Utility.sDbnull(text, "") != "")
			{
				DataRow[] source = dataTable.Select("MA IN " + text);
				if (source.Any<DataRow>())
				{
					dataTable = source.CopyToDataTable<DataRow>();
				}
			}
			DataBinding.BindDataCombobox(this.cboServicePrint, dataTable, DmucChung.Columns.Ma, DmucChung.Columns.Ten, "Tất cả", true);
		}

		// Token: 0x060019B7 RID: 6583 RVA: 0x00326EA0 File Offset: 0x003250A0
		private void Get_DanhmucChung()
		{
			this.txtTrieuChungBD.Init();
			this.txtChanDoan.Init();
			this.txtHuongdieutri.Init();
			this.txtKet_Luan.Init();
			this.txtNhommau.Init();
			this.txtNhanxet.Init();
			this.txtChanDoanKemTheo.Init();
			this.txtCheDoAn.Init();
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x00326F10 File Offset: 0x00325110
		private void frm_KCB_THAMKHAM_Load(object sender, EventArgs e)
		{
			try
			{
				this.Get_DanhmucChung();
				this.lstVisibleColumns = Utility.GetVisibleColumns(this.grdAssignDetail);
				DataTable dataTable = THU_VIEN_CHUNG.LayDulieuDanhmucChung(globalVariables.DC_NHOMIN_CLS, true);
				DataBinding.BindDataCombobox(this.cboServicePrint, dataTable, DmucChung.Columns.Ma, DmucChung.Columns.Ten, "Tất cả", true);
				this.Load_DSach_ICD();
				this.LoadPhongkhamngoaitru();
				this.LaydanhsachbacsiChidinh();
				this.SearchPatient();
				if (this.cboServicePrint.Items.Count > 0)
				{
					this.cboServicePrint.SelectedIndex = 0;
				}
				this.cmdNhapVien.Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU", "0", false) == "1");
				this.cmdConfirm.Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_CHOPHEPBACSY_CHUYENCAN", "0", false) == "1");
				this.cmdHuyNhapVien.Visible = this.cmdNhapVien.Visible;
				this.hasLoaded = true;
				this.InitData();
				this.ClearControl();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.ModifyCommmands();
				this.txtPatient_Code.Focus();
				this.txtPatient_Code.Select();
				if (Utility.sDbnull(this.ma_luotkham, "") != "")
				{
					this.txtPatient_Code.Text = this.ma_luotkham;
					this.LayThongTinQuaMaLanKham();
				}
			}
		}

		// Token: 0x060019B9 RID: 6585 RVA: 0x003270D0 File Offset: 0x003252D0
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

		// Token: 0x060019BA RID: 6586 RVA: 0x00327110 File Offset: 0x00325310
		private void LoadPhongkhamngoaitru()
		{
			globalVariables.gv_dtKhoaPhongNgoaiTru = SPs.DmucLaydanhsachCacphongkhamTheoBacsi(globalVariables.UserName, new short?(globalVariables.idKhoatheoMay), new byte?(Utility.Bool2byte(globalVariables.IsAdmin)), new byte?(0), this.kieukham).GetDataSet().Tables[0];
			DataBinding.BindDataCombobox(this.cboPhongKhamNgoaiTru, globalVariables.gv_dtKhoaPhongNgoaiTru, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Chọn phòng khám---", false);
			foreach (DataRow dataRow in globalVariables.gv_dtKhoaPhongNgoaiTru.AsEnumerable())
			{
				if (dataRow[DmucKhoaphong.Columns.IdKhoaphong].ToString() != "")
				{
					if (globalVariables.StrQheNvpk.Length > 0)
					{
						globalVariables.StrQheNvpk = globalVariables.StrQheNvpk + ',' + dataRow[DmucKhoaphong.Columns.IdKhoaphong].ToString();
					}
					else
					{
						globalVariables.StrQheNvpk = dataRow[DmucKhoaphong.Columns.IdKhoaphong].ToString();
					}
				}
			}
		}

		// Token: 0x060019BB RID: 6587 RVA: 0x0032724C File Offset: 0x0032544C
		private void txtMaBenhChinh_TextChanged(object sender, EventArgs e)
		{
			try
			{
				this.hasMorethanOne = true;
				this.isLike = false;
				DataRow[] array;
				if (this.isLike)
				{
					array = globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " like '" + Utility.sDbnull(this.txtMaBenhChinh.Text, "") + "%'");
				}
				else
				{
					array = globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " = '" + Utility.sDbnull(this.txtMaBenhChinh.Text, "") + "'");
				}
				if (!string.IsNullOrEmpty(this.txtMaBenhChinh.Text))
				{
					if (array.GetLength(0) == 1)
					{
						this.hasMorethanOne = false;
						this.txtTenBenhChinh.Text = Utility.sDbnull(array[0][DmucBenh.Columns.TenBenh], "");
						this.txtMaBenhChinh.Text = array[0][DmucBenh.Columns.MaBenh].ToString();
					}
					else
					{
						this.txtTenBenhChinh.Text = "";
					}
				}
				else
				{
					this.txtTenBenhChinh.Text = "";
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				this.txtbenhan.Visible = (Utility.DoTrim(this.txtMaBenhChinh.Text) != "" && THU_VIEN_CHUNG.Laygiatrithamsohethong("BENH_AN", "0", false) == "1" && (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_ICD_BENH_AN_NGOAI_TRU", "ALL", false) == "ALL" || THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_ICD_BENH_AN_NGOAI_TRU", "ALL", false).Contains(Utility.DoTrim(this.txtMaBenhChinh.Text))));
				this.lblBenhan.Visible = this.txtbenhan.Visible;
				this.setChanDoan();
			}
		}

		// Token: 0x060019BC RID: 6588 RVA: 0x00327474 File Offset: 0x00325674
		private void txtMaBenhphu_TextChanged(object sender, EventArgs e)
		{
			this.hasMorethanOne = true;
			DataRow[] array;
			if (this.isLike)
			{
				array = globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " like '" + Utility.sDbnull(this.txtMaBenhphu.Text, "") + "%'");
			}
			else
			{
				array = globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " = '" + Utility.sDbnull(this.txtMaBenhphu.Text, "") + "'");
			}
			if (!string.IsNullOrEmpty(this.txtMaBenhphu.Text))
			{
				if (array.GetLength(0) == 1)
				{
					this.hasMorethanOne = false;
					this.txtMaBenhphu.Text = array[0][DmucBenh.Columns.MaBenh].ToString();
					this.txtTenBenhPhu.Text = Utility.sDbnull(array[0][DmucBenh.Columns.TenBenh], "");
					this.TEN_BENHPHU = this.txtTenBenhPhu.Text;
				}
				else
				{
					this.txtTenBenhPhu.Text = "";
					this.TEN_BENHPHU = "";
				}
			}
			else
			{
				this.txtMaBenhphu.Text = "";
				this.TEN_BENHPHU = "";
			}
		}

		// Token: 0x060019BD RID: 6589 RVA: 0x003275C8 File Offset: 0x003257C8
		private void cmdSearchBenhPhu_Click(object sender, EventArgs e)
		{
			try
			{
				frm_QuickSearchDiseases frm_QuickSearchDiseases = new frm_QuickSearchDiseases();
				frm_QuickSearchDiseases.DiseaseType_ID = -1;
				frm_QuickSearchDiseases.ShowDialog();
				if (frm_QuickSearchDiseases.m_blnCancel)
				{
					this.txtMaBenhphu.Text = frm_QuickSearchDiseases.v_DiseasesCode;
					this.txtMaBenhphu.Focus();
					this.txtMaBenhphu.SelectAll();
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x060019BE RID: 6590 RVA: 0x00327658 File Offset: 0x00325858
		private void cmdSearchBenhChinh_Click(object sender, EventArgs e)
		{
			this.ShowDiseaseList();
		}

		// Token: 0x060019BF RID: 6591 RVA: 0x00327664 File Offset: 0x00325864
		private void ShowDiseaseList()
		{
			try
			{
				frm_QuickSearchDiseases frm_QuickSearchDiseases = new frm_QuickSearchDiseases();
				frm_QuickSearchDiseases.DiseaseType_ID = -1;
				frm_QuickSearchDiseases.ShowDialog();
				if (frm_QuickSearchDiseases.m_blnCancel)
				{
					this.txtMaBenhChinh.Text = frm_QuickSearchDiseases.v_DiseasesCode;
					this.txtMaBenhChinh.Focus();
					this.txtMaBenhChinh.SelectAll();
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x060019C0 RID: 6592 RVA: 0x003276F4 File Offset: 0x003258F4
		private void ClearControl()
		{
			try
			{
				if (this.dt_ICD_PHU != null)
				{
					this.dt_ICD_PHU.Rows.Clear();
				}
				this.grdAssignDetail.DataSource = null;
				this.grdPresDetail.DataSource = null;
				this.txtReg_ID.Text = "";
				this.cmdNhapVien.Enabled = false;
				this.cmdHuyNhapVien.Enabled = false;
				this.txtTenDvuKham.Clear();
				this.txtPhongkham.Clear();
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
				foreach (object obj2 in this.pnlKetluan.Controls)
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
				foreach (object obj3 in this.pnlother.Controls)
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
				this.txtSongaydieutri.Text = "0";
				this.txtSoNgayHen.Text = "0";
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060019C1 RID: 6593 RVA: 0x00327A9C File Offset: 0x00325C9C
		private void getResult()
		{
			try
			{
			}
			catch
			{
			}
		}

		// Token: 0x060019C2 RID: 6594 RVA: 0x00327B24 File Offset: 0x00325D24
		private void GetData()
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				if (Utility.isValidGrid(this.grdList))
				{
					bool flag = THU_VIEN_CHUNG.Laygiatrithamsohethong("KHAMCHEO_CACKHOA", "0", false) == "1";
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
								this.lblSongaydieutri.ForeColor = (THU_VIEN_CHUNG.IsBaoHiem(this.objLuotkham.IdLoaidoituongKcb) ? this.lblKetluan.ForeColor : this.lblBenhphu.ForeColor);
								this.lblBenhchinh.ForeColor = this.lblSongaydieutri.ForeColor;
								this.lblBANoitru.Text = ((Utility.Int32Dbnull(this.objLuotkham.SoBenhAn, -1) <= 0) ? "" : ("Số B.A Nội trú: " + this.objLuotkham.SoBenhAn));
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
								this.pnlCLS.Enabled = true;
								this.pnlDonthuoc.Enabled = true;
								this.pnlVTTH.Enabled = true;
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
									this.cmdNhapVien.Enabled = (this.objkcbdangky.TrangThai == 1);
									this.cmdHuyNhapVien.Enabled = (this.objLuotkham.TrangthaiNoitru >= 1);
									this.cmdNhapVien.Tag = ((this.objLuotkham.TrangthaiNoitru == 0) ? "0" : "1");
									this.cmdNhapVien.Text = ((this.objLuotkham.TrangthaiNoitru == 0) ? "Nhập viện" : "Cập nhật");
									DataTable dataTable = this._KCB_THAMKHAM.LayThongtinBenhnhanKCB(this.objLuotkham.MaLuotkham, Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan, -1), Utility.Int32Dbnull(this.txt_idchidinhphongkham.Text));
									if (dataTable.Rows.Count > 0)
									{
										DataRow dataRow2 = dataTable.Rows[0];
										if (dataRow2 != null)
										{
											this.dtInput_Date.Value = Convert.ToDateTime(dataRow2[KcbLuotkham.Columns.NgayTiepdon]);
											this.txtExam_ID.Text = Utility.sDbnull(this.grdList.GetValue(KcbDangkyKcb.Columns.IdKham));
											this.txtGioitinh.Text = Utility.sDbnull(this.grdList.GetValue(KcbDanhsachBenhnhan.Columns.GioiTinh), "");
											this.txt_idchidinhphongkham.Text = Utility.sDbnull(this.grdList.GetValue(KcbDangkyKcb.Columns.IdKham));
											this.lblSOkham.Text = Utility.sDbnull(this.grdList.GetValue(KcbDangkyKcb.Columns.SttKham));
											this.txtPatient_Name.Text = Utility.sDbnull(dataRow2[KcbDanhsachBenhnhan.Columns.TenBenhnhan], "");
											this.txtPatient_ID.Text = Utility.sDbnull(dataRow2[KcbDanhsachBenhnhan.Columns.IdBenhnhan], "");
											this.txtPatient_Code.Text = Utility.sDbnull(dataRow2[KcbLuotkham.Columns.MaLuotkham], "");
											this.txtDiaChi.Text = Utility.sDbnull(dataRow2[KcbDanhsachBenhnhan.Columns.DiaChi], "");
											this.txtDiachiBHYT.Text = Utility.sDbnull(dataRow2[KcbDanhsachBenhnhan.Columns.DiachiBhyt], "");
											this.txtTrieuChungBD._Text = Utility.sDbnull(dataRow2[KcbLuotkham.Columns.TrieuChung], "");
											this.txtObjectType_Name.Text = Utility.sDbnull(dataRow2[DmucDoituongkcb.Columns.TenDoituongKcb], "");
											this.txtSoBHYT.Text = Utility.sDbnull(dataRow2[KcbLuotkham.Columns.MatheBhyt], "");
											this.txtNoiDKKCB.Text = string.Format("{0}-{1}", Utility.sDbnull(dataRow2[KcbLuotkham.Columns.NoiDongtrusoKcbbd], ""), Utility.sDbnull(dataRow2[KcbLuotkham.Columns.MaKcbbd], ""));
											this.txtBHTT.Text = Utility.sDbnull(dataRow2[KcbLuotkham.Columns.PtramBhyt], "0");
											this.txtMaBenhAn.Text = Utility.sDbnull(dataRow2[KcbLuotkham.Columns.SoBenhAn], "");
											this.txtHanTheBHYT.Text = Utility.sDbnull(dataRow2[KcbLuotkham.Columns.NgayketthucBhyt], "");
											this.dtpNgayhethanBHYT.Text = Utility.sDbnull(dataRow2[KcbLuotkham.Columns.NgayketthucBhyt], globalVariables.SysDate.ToString("dd/MM/yyyy"));
											if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THAMKHAM_HIENTHITUOIORNAMSINH", "1", false) == "1")
											{
												this.txtTuoi.Text = string.Format("NS: {0} ", Utility.sDbnull(this.objBenhnhan.NgaySinh.Value.Year));
											}
											else
											{
												this.txtTuoi.Text = string.Format("{0} tuổi ", Utility.sDbnull(globalVariables.SysDate.Year - this.objBenhnhan.NgaySinh.Value.Year));
											}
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
											this._KcbChandoanKetluan = new Select().From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.Columns.IdKham).IsEqualTo(this.objkcbdangky.IdKham).ExecuteSingle<KcbChandoanKetluan>();
											if (this._KcbChandoanKetluan != null)
											{
												this.txtKet_Luan._Text = Utility.sDbnull(this._KcbChandoanKetluan.Ketluan);
												this.txtidchandoan.Text = Utility.sDbnull(this._KcbChandoanKetluan.IdChandoan, "-1");
												this.txtHuongdieutri._Text = this._KcbChandoanKetluan.HuongDieutri;
												this.txtSongaydieutri.Text = Utility.sDbnull(this._KcbChandoanKetluan.SongayDieutri, "0");
												this.txtSoNgayHen.Text = Utility.sDbnull(this._KcbChandoanKetluan.SoNgayhen, "0");
												this.txtHa.Text = Utility.sDbnull(this._KcbChandoanKetluan.Huyetap);
												this.txtTrieuChungBD._Text = Utility.sDbnull(this._KcbChandoanKetluan.TrieuchungBandau);
												this.txtMach.Text = Utility.sDbnull(this._KcbChandoanKetluan.Mach);
												this.txtNhipTim.Text = Utility.sDbnull(this._KcbChandoanKetluan.Nhiptim);
												this.txtNhipTho.Text = Utility.sDbnull(this._KcbChandoanKetluan.Nhiptho);
												this.txtNhietDo.Text = Utility.sDbnull(this._KcbChandoanKetluan.Nhietdo);
												this.txtCannang.Text = Utility.sDbnull(this._KcbChandoanKetluan.Cannang);
												this.txtChieucao.Text = Utility.sDbnull(this._KcbChandoanKetluan.Chieucao);
												this.txtibm.Text = Utility.sDbnull(this._KcbChandoanKetluan.ChisoIbm);
												this.txtthiluc_mp.Text = Utility.sDbnull(this._KcbChandoanKetluan.ThilucMp);
												this.txtthiluc_mt.Text = Utility.sDbnull(this._KcbChandoanKetluan.ThilucMt);
												this.txtnhanap_mp.Text = Utility.sDbnull(this._KcbChandoanKetluan.NhanapMp);
												this.txtnhanap_mt.Text = Utility.sDbnull(this._KcbChandoanKetluan.NhanapMt);
												this.txtNhanxet._Text = Utility.sDbnull(this._KcbChandoanKetluan.NhanXet);
												this.txtCheDoAn._Text = Utility.sDbnull(this._KcbChandoanKetluan.ChedoDinhduong, "");
												if (!string.IsNullOrEmpty(Utility.sDbnull(this._KcbChandoanKetluan.Nhommau)) && Utility.sDbnull(this._KcbChandoanKetluan.Nhommau) != "-1")
												{
													this.txtNhommau._Text = Utility.sDbnull(this._KcbChandoanKetluan.Nhommau);
												}
												this.isLike = false;
												this.txtChanDoan._Text = Utility.sDbnull(this._KcbChandoanKetluan.Chandoan);
												this.txtChanDoanKemTheo._Text = Utility.sDbnull(this._KcbChandoanKetluan.ChandoanKemtheo);
												this.txtMaBenhChinh.Text = Utility.sDbnull(this._KcbChandoanKetluan.MabenhChinh);
												this.txtTenBenhChinh.Text = Utility.sDbnull(this._KcbChandoanKetluan.MotaBenhchinh);
												string text4 = Utility.sDbnull(this._KcbChandoanKetluan.MabenhPhu, "");
												this.isLike = true;
												this.dt_ICD_PHU.Clear();
												if (!string.IsNullOrEmpty(text4))
												{
													string[] array = text4.Split(new char[]
													{
														','
													});
													foreach (string text5 in array)
													{
														if (!string.IsNullOrEmpty(text5))
														{
															DataRow dataRow4 = this.dt_ICD_PHU.NewRow();
															dataRow4[DmucBenh.Columns.MaBenh] = text5;
															dataRow4[DmucBenh.Columns.TenBenh] = this.GetTenBenh(text5);
															this.dt_ICD_PHU.Rows.Add(dataRow4);
															this.dt_ICD_PHU.AcceptChanges();
														}
													}
													this.grd_ICD.DataSource = this.dt_ICD_PHU;
												}
											}
											this.Laythongtinchidinhngoaitru();
										}
									}
									this.cmdInTTDieuTri.Visible = (this.cmdInphieuhen.Visible = (this.objkcbdangky.TrangThai != 0 && this.objLuotkham.TrangthaiNoitru == 0));
									this.txtbenhan.Visible = (this.objkcbdangky.TrangThai != 0 && THU_VIEN_CHUNG.Laygiatrithamsohethong("BENH_AN", "0", false) == "1" && this.objLuotkham.TrangthaiNoitru == 0);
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
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.ThongBaoBenhAn(this.txtPatient_ID.Text);
				this.ModifyCommmands();
				this.KiemTraDaInPhoiBhyt();
				this.getResult();
				this.GetTamUng();
				string text6 = THU_VIEN_CHUNG.thamkham_soluong_khambenh_theobacsy(globalVariables.SysDate, (int)globalVariables.gv_intIDNhanvien);
				if (text6 != "")
				{
					Utility.ShowMsg(text6, "Cảnh báo", MessageBoxIcon.Exclamation);
				}
			}
		}

		// Token: 0x060019C3 RID: 6595 RVA: 0x00328BB8 File Offset: 0x00326DB8
		private void GetTamUng()
		{
			if (this.objLuotkham.MaDoituongKcb == "BHYT")
			{
				this.lblMsg.Text = "";
			}
			else
			{
				Utility.SetMsg(this.lblMsg, string.Format("Bệnh nhân có tạm ứng số tổng tiền: {0}. Bác sỹ cần lưu ý khi kê chỉ định cho người bệnh", noitru_TamungHoanung.LaySoTienTamUng(this.txtPatient_Code.Text, Utility.Int64Dbnull(this.txtPatient_ID), 0).ToString("N")), true);
			}
		}

		// Token: 0x060019C4 RID: 6596 RVA: 0x00328C3C File Offset: 0x00326E3C
		private void LoadBenh()
		{
			try
			{
				this.isLike = false;
				this.txtChanDoan._Text = Utility.sDbnull(this._KcbChandoanKetluan.Chandoan);
				this.txtChanDoanKemTheo.Text = Utility.sDbnull(this._KcbChandoanKetluan.ChandoanKemtheo);
				this.txtMaBenhChinh.Text = Utility.sDbnull(this._KcbChandoanKetluan.MabenhChinh);
				string text = Utility.sDbnull(this._KcbChandoanKetluan.MabenhPhu, "");
				this.isLike = true;
				this.dt_ICD_PHU.Clear();
				if (!string.IsNullOrEmpty(text))
				{
					string[] array = text.Split(new char[]
					{
						','
					});
					foreach (string text2 in array)
					{
						if (!string.IsNullOrEmpty(text2))
						{
							DataRow dataRow = this.dt_ICD_PHU.NewRow();
							dataRow[DmucBenh.Columns.MaBenh] = text2;
							dataRow[DmucBenh.Columns.TenBenh] = this.GetTenBenh(text2);
							this.dt_ICD_PHU.Rows.Add(dataRow);
							this.dt_ICD_PHU.AcceptChanges();
						}
					}
					this.grd_ICD.DataSource = this.dt_ICD_PHU;
				}
			}
			catch (Exception ex)
			{
				this.log.Trace("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060019C5 RID: 6597 RVA: 0x00328DCC File Offset: 0x00326FCC
		private void ModifyByLockStatus(byte lockstatus)
		{
			this.cmdCreateNewPres.Enabled = !Utility.isTrue(lockstatus);
			this.cmdUpdatePres.Enabled = (this.grdPresDetail.RowCount > 0 && !Utility.isTrue(lockstatus));
			this.cmdDeletePres.Enabled = (this.grdPresDetail.RowCount > 0 && !Utility.isTrue(lockstatus));
			this.cmdPrintPres.Enabled = (this.grdPresDetail.RowCount > 0 && !string.IsNullOrEmpty(this.m_strMaLuotkham));
			this.ctxDelDrug.Enabled = this.cmdUpdatePres.Enabled;
			this.cmdInsertAssign.Enabled = !Utility.isTrue(lockstatus);
			this.cmdUpdate.Enabled = (this.grdAssignDetail.RowCount > 0 && !Utility.isTrue(lockstatus));
			this.cmdDelteAssign.Enabled = (this.grdAssignDetail.RowCount > 0 && !Utility.isTrue(lockstatus));
			this.cmdPrintAssign.Enabled = (this.grdAssignDetail.RowCount > 0 && !string.IsNullOrEmpty(this.m_strMaLuotkham));
			this.chkIntach.Enabled = this.cmdPrintAssign.Enabled;
			this.cboServicePrint.Enabled = this.cmdPrintAssign.Enabled;
		}

		// Token: 0x060019C6 RID: 6598 RVA: 0x00328F40 File Offset: 0x00327140
		private void KiemTraDaInPhoiBhyt()
		{
			this.lblMessage.Visible = (this.objLuotkham != null && this.objLuotkham.MaDoituongKcb == "BHYT");
			if (this.objLuotkham != null && this.objLuotkham.MaDoituongKcb == "BHYT")
			{
				SqlQuery sqlQuery = new Select().From(KcbPhieuDct.Schema).Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtPatient_Code.Text)).And(KcbPhieuDct.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtPatient_ID.Text)).And(KcbPhieuDct.Columns.LoaiThanhtoan).IsEqualTo(Utility.Int32Dbnull(KieuThanhToan.NgoaiTru));
				if (sqlQuery.GetRecordCount() > 0)
				{
					KcbPhieuDct kcbPhieuDct = sqlQuery.ExecuteSingle<KcbPhieuDct>();
					if (kcbPhieuDct != null)
					{
						Utility.SetMsg(this.lblMessage, string.Format("Đã in phôi bởi {0}, vào lúc: {1}", kcbPhieuDct.NguoiTao, kcbPhieuDct.NgayTao), false);
						this.cmdSave.Enabled = Utility.Coquyen("suachandoansaukhiinphoi");
						this.cmdChuyenPhong.Enabled = false;
						this.grd_ICD.Enabled = false;
						this.cmdChuyenPhong.Enabled = false;
						this.cmdLuuChandoan.Enabled = false;
						this.toolTip1.SetToolTip(this.cmdSave, "Bệnh nhân đã kết thúc nên bạn không thể sửa thông tin được nữa");
					}
				}
				else
				{
					this.grd_ICD.Enabled = true;
					this.cmdLuuChandoan.Enabled = true;
					this.cmdChuyenPhong.Enabled = true;
					this.cmdSave.Enabled = true;
					this.cmdChuyenPhong.Enabled = true;
					this.toolTip1.SetToolTip(this.cmdSave, "Nhấn vào đây để kết thúc khám cho Bệnh nhân(Phím tắt Ctrl+S)");
					this.lblMessage.Visible = false;
				}
			}
			else
			{
				this.grd_ICD.Enabled = true;
				this.cmdSave.Enabled = true;
				this.cmdLuuChandoan.Enabled = true;
				this.cmdChuyenPhong.Enabled = true;
			}
		}

		// Token: 0x060019C7 RID: 6599 RVA: 0x00329170 File Offset: 0x00327370
		private string GetTenBenh(string maBenh)
		{
			string result = "";
			DataRow[] array = globalVariables.gv_dtDmucBenh.Select(string.Format(DmucBenh.Columns.MaBenh + "='{0}'", maBenh));
			if (array.GetLength(0) > 0)
			{
				result = Utility.sDbnull(array[0][DmucBenh.Columns.TenBenh], "");
			}
			return result;
		}

		// Token: 0x060019C8 RID: 6600 RVA: 0x003291D4 File Offset: 0x003273D4
		private void HienthithongtinBn()
		{
			try
			{
				Utility.FreeLockObject(this.m_strMaLuotkham);
				if (!Utility.isValidGrid(this.grdList))
				{
					this.ClearControl();
				}
				else
				{
					this.cmdInphieuhen.Visible = false;
					this.cmdInTTDieuTri.Visible = false;
					this.txtbenhan.Visible = false;
					if (this.dt_ICD_PHU != null)
					{
						this.dt_ICD_PHU.Rows.Clear();
					}
					this.GetData();
					this.txtMach.Focus();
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
			}
		}

		// Token: 0x060019C9 RID: 6601 RVA: 0x003292B0 File Offset: 0x003274B0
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
					this.uiTabKqCls.Width = 0;
					this.HienthithongtinBn();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x060019CA RID: 6602 RVA: 0x00329358 File Offset: 0x00327558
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
						this.cmdUnlock.Visible = (this.objLuotkham.TrangthaiNoitru == 0 && this.objLuotkham.Locked.ToString() == "1");
						this.cmdUnlock.Enabled = (this.cmdUnlock.Visible && (Utility.Coquyen("quyen_mokhoa_tatca") || this.objLuotkham.NguoiKetthuc == globalVariables.UserName));
						if (!this.cmdUnlock.Enabled)
						{
							this.toolTip1.SetToolTip(this.cmdUnlock, "Bạn không có quyền mở khóa Bệnh nhân này. Đề nghị liên hệ Quản trị hệ thống để được mở khóa");
						}
						else
						{
							this.toolTip1.SetToolTip(this.cmdUnlock, "Nhấn vào đây để mở khóa cho bệnh nhân đang chọn(Phím tắt Ctrl+U). Điều kiện là chỉ mở khóa đối với đối tượng Dịch vụ. Muốn mở khóa đối tượng BHYT thì cần liên lạc với bộ phận thanh toán hủy in phôi BHYT");
						}
						this.GetData();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x060019CB RID: 6603 RVA: 0x00329590 File Offset: 0x00327790
		private void frm_KCB_THAMKHAM_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				if ((base.ActiveControl != null && base.ActiveControl.Name == this.grdList.Name) || (this.tabPageChanDoan.ActiveControl != null && this.tabPageChanDoan.ActiveControl.Name == this.txtMaBenhphu.Name))
				{
					return;
				}
				SendKeys.Send("{TAB}");
			}
			if (e.Control && e.KeyCode == Keys.P)
			{
				if (this.tabDiagInfo.SelectedTab == this.tabPageChiDinhCLS)
				{
					this.cmdPrintAssign_Click(this.cmdPrintAssign, new EventArgs());
				}
				if (this.tabDiagInfo.SelectedTab == this.tabPageChanDoan)
				{
					this.cmdInTTDieuTri_Click(this.cmdInTTDieuTri, new EventArgs());
				}
				else
				{
					this.cmdPrintPres_Click(this.cmdPrintPres, new EventArgs());
				}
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
			if (e.KeyCode == Keys.F11 && PropertyLib._AppProperties.ShowActiveControl && base.ActiveControl != null)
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
					this.txtMach.Focus();
				}
				if (e.KeyCode == Keys.F2)
				{
					this.tabDiagInfo.SelectedTab = this.tabPageChiDinhCLS;
					if (this.grdAssignDetail.RowCount <= 0)
					{
						this.cmdInsertAssign.Focus();
						this.cmdInsertAssign_Click(this.cmdInsertAssign, new EventArgs());
					}
					else
					{
						this.cmdUpdate.Focus();
						this.cmdUpdate_Click(this.cmdUpdate, new EventArgs());
					}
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
					if (this.tabDiagInfo.SelectedTab == this.tabPageChiDinhCLS)
					{
						this.cmdPrintAssign.PerformClick();
					}
				}
				if (e.Control && e.KeyCode == Keys.S)
				{
					this.cmdSave.PerformClick();
				}
				if (e.Control && e.KeyCode == Keys.N)
				{
					if (this.tabDiagInfo.SelectedTab == this.tabPageChidinhThuoc)
					{
						this.cmdCreateNewPres_Click(this.cmdCreateNewPres, new EventArgs());
					}
					else
					{
						this.cmdInsertAssign_Click(this.cmdInsertAssign, new EventArgs());
					}
				}
			}
		}

		// Token: 0x060019CC RID: 6604 RVA: 0x003299A0 File Offset: 0x00327BA0
		private void txtSoKham_LostFocus(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.txtSoKham.Text))
			{
				this.chkByDate.Checked = false;
				this.cmdSearch.PerformClick();
			}
		}

		// Token: 0x060019CD RID: 6605 RVA: 0x003299DD File Offset: 0x00327BDD
		private void txtSoKham_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060019CE RID: 6606 RVA: 0x003299E0 File Offset: 0x00327BE0
		private void txtSoKham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdSearch.PerformClick();
			}
		}

		// Token: 0x060019CF RID: 6607 RVA: 0x00329A0B File Offset: 0x00327C0B
		private void grdAssignDetail_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyCommmands();
			this.HienThiChuyenCan();
			this.ShowResult();
		}

		// Token: 0x060019D0 RID: 6608 RVA: 0x00329A24 File Offset: 0x00327C24
		private void ShowResult()
		{
			try
			{
				short num = Utility.Int16Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.TrangthaiChitiet), 0);
				short num2 = Utility.Int16Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.CoChitiet), 0);
				int num3 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.IdChitietdichvu), 0);
				int value = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.IdDichvu), 0);
				int idchidinhchitiet = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.IdChitietchidinh), 0);
				int value2 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.IdChidinh), 0);
				string text = Utility.sDbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, "ketluan_ha"), "");
				string a = Utility.sDbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.MaLoaidichvu), "XN");
				string machidinh = Utility.sDbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.MaChidinh), "XN");
				string mabenhpham = Utility.sDbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.MaBenhpham), "XN");
				if (num <= 0)
				{
					this.uiTabKqCls.Width = 0;
					Application.DoEvents();
				}
				else
				{
					if (a == "XN")
					{
						this.pnlXN.BringToFront();
					}
					else
					{
						this.pnlXN.SendToBack();
					}
					if (PropertyLib._ThamKhamProperties.HienthiKetquaCLSTrongluoiChidinh)
					{
						if (num2 == 1 || a != "XN")
						{
							this.uiTabKqCls.Width = PropertyLib._ThamKhamProperties.DorongVungKetquaCLS;
						}
						else
						{
							this.uiTabKqCls.Width = 0;
						}
					}
					else
					{
						this.uiTabKqCls.Width = PropertyLib._ThamKhamProperties.DorongVungKetquaCLS;
					}
					Utility.ShowColumns(this.grdKetqua, (num2 == 1) ? this.lstKQCochitietColumns : this.lstKQKhongchitietColumns);
					if (a == "XN")
					{
						DataTable dataSource = SPs.ClsTimkiemketquaXNChitiet(this.objLuotkham.MaLuotkham, machidinh, mabenhpham, new int?(value2), new int?((int)num2), new int?(value), new int?(num3)).GetDataSet().Tables[0];
						Utility.SetDataSourceForDataGridEx_Basic(this.grdKetqua, dataSource, true, true, "1=1", "stt_hthi_dichvu,stt_hthi_chitiet,ten_chitietdichvu");
						Utility.focusCell(this.grdKetqua, KcbKetquaCl.Columns.KetQua);
					}
					else
					{
						DataTable dataTable = clsHinhanh.HinhanhLaydanhsachMauKQtheoDichvuCLS(new int?(num3));
						this.txtMauKQ.Init(dataTable, new List<string>
						{
							QheDichvuMauketqua.Columns.MaMauKQ,
							QheDichvuMauketqua.Columns.MaMauKQ,
							DmucChung.Columns.Ten
						});
						this.txtMauKQ__OnEnterMe();
						this.FillDynamicValues(num3, idchidinhchitiet);
						this.txtKetluan.Text = text;
					}
					Application.DoEvents();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x060019D1 RID: 6609 RVA: 0x00329D5C File Offset: 0x00327F5C
		private void FillDynamicValues(int idDichvuChitiet, int idchidinhchitiet)
		{
			try
			{
				this.pnlDynamicValues.Controls.Clear();
				DataTable dynamicFieldsValues = clsHinhanh.GetDynamicFieldsValues(new int?(idDichvuChitiet), this.txtMauKQ.myCode, "", "", new long?(-1L), new long?((long)idchidinhchitiet));
				LinkLabel linkLabel = new LinkLabel
				{
					Text = "Xem hình ảnh",
					Tag = idchidinhchitiet
				};
				linkLabel.Click += this.lnkViewImage_Click;
				this.pnlDynamicValues.Controls.Add(linkLabel);
				foreach (DataRow dataRow in dynamicFieldsValues.Select("1=1", "Stt_hthi"))
				{
					dataRow[DynamicValue.Columns.IdChidinhchitiet] = Utility.Int32Dbnull(idchidinhchitiet);
					ucDynamicParam ucDynamicParam = new ucDynamicParam(dataRow, true);
					ucDynamicParam._ReadOnly = true;
					ucDynamicParam.onlyView = true;
					ucDynamicParam.TabStop = true;
					ucDynamicParam.TabIndex = 10 + Utility.Int32Dbnull(dataRow[DynamicField.Columns.Stt], 0);
					ucDynamicParam.Init();
					if (Utility.Byte2Bool(dataRow[DynamicField.Columns.Rtxt]))
					{
						ucDynamicParam.Size = PropertyLib._DynamicInputProperties.RtfDynamicSize;
						ucDynamicParam.txtValue.Size = PropertyLib._DynamicInputProperties.RtfTextSize;
						ucDynamicParam.lblName.Size = PropertyLib._DynamicInputProperties.RtfLabelSize;
					}
					else
					{
						ucDynamicParam.Size = PropertyLib._DynamicInputProperties.DynamicSize;
						ucDynamicParam.txtValue.Size = PropertyLib._DynamicInputProperties.TextSize;
						ucDynamicParam.lblName.Size = PropertyLib._DynamicInputProperties.LabelSize;
					}
					this.pnlDynamicValues.Controls.Add(ucDynamicParam);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x060019D2 RID: 6610 RVA: 0x00329F70 File Offset: 0x00328170
		private void lnkViewImage_Click(object sender, EventArgs e)
		{
			try
			{
				int keyValue = Utility.Int32Dbnull(((LinkLabel)sender).Tag);
				KcbChidinhclsChitiet kcbChidinhclsChitiet = ReadOnlyRecord<KcbChidinhclsChitiet>.FetchByID(keyValue);
				if (kcbChidinhclsChitiet != null)
				{
					if (Utility.sDbnull(kcbChidinhclsChitiet.ImgPath1, "") != "" || (Utility.sDbnull(kcbChidinhclsChitiet.ImgPath2, "") != "" | Utility.sDbnull(kcbChidinhclsChitiet.ImgPath3, "") != "") || Utility.sDbnull(kcbChidinhclsChitiet.ImgPath4, "") != "")
					{
						frm_ViewImages frm_ViewImages = new frm_ViewImages(kcbChidinhclsChitiet);
						frm_ViewImages.ShowDialog();
					}
					else
					{
						((LinkLabel)sender).Text = "Chưa có ảnh";
					}
				}
				else
				{
					((LinkLabel)sender).Text = "Lỗi: Không lấy được chi tiết";
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060019D3 RID: 6611 RVA: 0x0032A07C File Offset: 0x0032827C
		private void LayThongTinQuaMaLanKham()
		{
			DataTable dataTable = new DataTable();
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
				if (this.dt_ICD_PHU != null)
				{
					this.dt_ICD_PHU.Rows.Clear();
				}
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
			this.txtMach.SelectAll();
		}

		// Token: 0x060019D4 RID: 6612 RVA: 0x0032A404 File Offset: 0x00328604
		private void txtPatient_Code_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyCode == Keys.Return)
				{
					this.LayThongTinQuaMaLanKham();
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin bệnh nhân");
			}
			finally
			{
				this.ModifyCommmands();
			}
		}

		// Token: 0x060019D5 RID: 6613 RVA: 0x0032A4A8 File Offset: 0x003286A8
		private bool InValiMaBenh(string mabenh)
		{
			EnumerableRowCollection<DataRow> source = from benh in globalVariables.gv_dtDmucBenh.AsEnumerable()
			where Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == Utility.sDbnull(mabenh)
			select benh;
			return source.Any<DataRow>();
		}

		// Token: 0x060019D6 RID: 6614 RVA: 0x0032A4F8 File Offset: 0x003286F8
		private void txtTenBenhChinh_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				if (!this.InValiMaBenh(this.txtMaBenhChinh.Text))
				{
					this.DSACH_ICD(this.txtTenBenhChinh, DmucChung.Columns.Ten, 0);
					this.txtMaBenhphu.Focus();
				}
				else
				{
					this.txtMaBenhphu.Focus();
				}
			}
		}

		// Token: 0x060019D7 RID: 6615 RVA: 0x0032A560 File Offset: 0x00328760
		private void DSACH_ICD(EditBox tEditBox, string loaitimkiem, int cp)
		{
			try
			{
				string filterExpression = "";
				if (loaitimkiem.ToUpper() == DmucChung.Columns.Ten)
				{
					filterExpression = string.Concat(new string[]
					{
						" Disease_Name like '%",
						tEditBox.Text,
						"%' OR FirstChar LIKE '%",
						tEditBox.Text,
						"%'"
					});
				}
				else if (loaitimkiem == DmucChung.Columns.Ma)
				{
					filterExpression = DmucBenh.Columns.MaBenh + " LIKE '%" + tEditBox.Text + "%'";
				}
				DataRow[] array = this.dt_ICD.Select(filterExpression);
				if (array.Length == 1)
				{
					if (cp == 0)
					{
						this.txtMaBenhChinh.Text = "";
						this.txtMaBenhChinh.Text = Utility.sDbnull(array[0][DmucBenh.Columns.MaBenh], "");
						this.hasMorethanOne = false;
						this.txtMaBenhChinh_TextChanged(this.txtMaBenhChinh, new EventArgs());
						this.txtMaBenhChinh.Focus();
					}
					else if (cp == 1)
					{
						this.txtMaBenhphu.Text = Utility.sDbnull(array[0][DmucBenh.Columns.MaBenh], "");
						this.hasMorethanOne = false;
						this.txtMaBenhphu_TextChanged(this.txtMaBenhphu, new EventArgs());
						this.txtMaBenhphu_KeyDown(this.txtMaBenhphu, new KeyEventArgs(Keys.Return));
					}
				}
				else if (array.Length > 1)
				{
					frm_DanhSach_ICD frm_DanhSach_ICD = new frm_DanhSach_ICD(cp);
					frm_DanhSach_ICD.dt_ICD = array.CopyToDataTable<DataRow>();
					frm_DanhSach_ICD.ShowDialog();
					if (!frm_DanhSach_ICD.has_Cancel)
					{
						List<GridEXRow> lstSelectedRows = frm_DanhSach_ICD.lstSelectedRows;
						if (cp == 0)
						{
							this.isLike = false;
							this.txtMaBenhChinh.Text = "";
							this.txtMaBenhChinh.Text = Utility.sDbnull(lstSelectedRows[0].Cells[DmucBenh.Columns.MaBenh].Value, "");
							this.hasMorethanOne = false;
							this.txtMaBenhChinh_TextChanged(this.txtMaBenhChinh, new EventArgs());
							this.txtMaBenhChinh_KeyDown(this.txtMaBenhChinh, new KeyEventArgs(Keys.Return));
						}
						else if (cp == 1)
						{
							if (lstSelectedRows.Count == 1)
							{
								this.isLike = false;
								this.txtMaBenhphu.Text = "";
								this.txtMaBenhphu.Text = Utility.sDbnull(lstSelectedRows[0].Cells[DmucBenh.Columns.MaBenh].Value, "");
								this.hasMorethanOne = false;
								this.txtMaBenhphu_TextChanged(this.txtMaBenhphu, new EventArgs());
								this.txtMaBenhphu_KeyDown(this.txtMaBenhphu, new KeyEventArgs(Keys.Return));
							}
							else
							{
								foreach (GridEXRow gridEXRow in lstSelectedRows)
								{
									this.isLike = false;
									this.txtMaBenhphu.Text = "";
									this.txtMaBenhphu.Text = Utility.sDbnull(gridEXRow.Cells[DmucBenh.Columns.MaBenh].Value, "");
									this.hasMorethanOne = false;
									this.txtMaBenhphu_TextChanged(this.txtMaBenhphu, new EventArgs());
									this.txtMaBenhphu_KeyDown(this.txtMaBenhphu, new KeyEventArgs(Keys.Return));
								}
								this.hasMorethanOne = true;
							}
						}
						tEditBox.Focus();
					}
					else
					{
						this.hasMorethanOne = true;
						tEditBox.Focus();
					}
				}
				else
				{
					this.hasMorethanOne = true;
					tEditBox.SelectAll();
				}
			}
			catch
			{
			}
			finally
			{
				this.isLike = true;
			}
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x0032A9A4 File Offset: 0x00328BA4
		private void txtMaBenhChinh_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				if (this.hasMorethanOne)
				{
					this.DSACH_ICD(this.txtMaBenhChinh, DmucChung.Columns.Ma, 0);
					this.hasMorethanOne = false;
				}
			}
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x0032AA24 File Offset: 0x00328C24
		private void cmdAddMaBenhPhu_Click(object sender, EventArgs e)
		{
			try
			{
				if (!(this.txtMaBenhphu.Text.TrimStart(new char[0]).TrimEnd(new char[0]) == "") && !(this.txtTenBenhPhu.Text.TrimStart(new char[0]).TrimEnd(new char[0]) == ""))
				{
					EnumerableRowCollection<DataRow> source = from benh in this.dt_ICD_PHU.AsEnumerable()
					where Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == this.txtMaBenhphu.Text
					select benh;
					if (!source.Any<DataRow>())
					{
						this.AddMaBenh(this.txtMaBenhphu.Text, this.TEN_BENHPHU);
						this.txtMaBenhphu.ResetText();
						this.txtTenBenhPhu.ResetText();
						this.txtMaBenhphu.Focus();
						this.txtMaBenhphu.SelectAll();
					}
					else
					{
						this.txtMaBenhphu.ResetText();
						this.txtTenBenhPhu.ResetText();
						this.txtMaBenhphu.Focus();
						this.txtMaBenhphu.SelectAll();
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình thêm thông tin vào lưới");
			}
			finally
			{
				this.setChanDoan();
			}
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x0032AC24 File Offset: 0x00328E24
		private void AddMaBenh(string maBenh, string tenBenh)
		{
			EnumerableRowCollection<DataRow> source = from benh in this.dt_ICD_PHU.AsEnumerable()
			where Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == maBenh
			select benh;
			if (!source.Any<DataRow>())
			{
				DataRow dataRow = this.dt_ICD_PHU.NewRow();
				dataRow[DmucBenh.Columns.MaBenh] = maBenh;
				EnumerableRowCollection<string> source2 = from benh in globalVariables.gv_dtDmucBenh.AsEnumerable()
				where Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == maBenh
				select Utility.sDbnull(benh[DmucBenh.Columns.TenBenh]);
				if (source2.Any<string>())
				{
					dataRow[DmucBenh.Columns.TenBenh] = Utility.sDbnull(source2.FirstOrDefault<string>());
				}
				this.dt_ICD_PHU.Rows.Add(dataRow);
				this.dt_ICD_PHU.AcceptChanges();
				this.grd_ICD.AutoSizeColumns();
			}
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x0032AD2C File Offset: 0x00328F2C
		private void txtTenBenhPhu_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				if (this.hasMorethanOne)
				{
					this.DSACH_ICD(this.txtTenBenhPhu, DmucChung.Columns.Ten, 1);
					this.txtTenBenhPhu.Focus();
				}
				else
				{
					this.txtTenBenhPhu.Focus();
				}
			}
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x0032AD8C File Offset: 0x00328F8C
		private void grd_ICD_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			try
			{
				if (e.Column.Key == "XOA")
				{
					this.grd_ICD.CurrentRow.Delete();
					this.dt_ICD_PHU.AcceptChanges();
					this.grd_ICD.Refetch();
					this.grd_ICD.AutoSizeColumns();
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình xóa thông tin Mã ICD");
				throw;
			}
			finally
			{
				this.setChanDoan();
			}
		}

		// Token: 0x060019DD RID: 6621 RVA: 0x0032AEA4 File Offset: 0x003290A4
		private void cmdInTTDieuTri_Click(object sender, EventArgs e)
		{
			if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THAMKHAM_CHOPHEPINTOMTAT_KHONGTHUOC", "0", false) == "0")
			{
				if (this.grdPresDetail.GetDataRows().Length <= 0)
				{
					Utility.ShowMsg("Bạn cần kê đơn thuốc cho bệnh nhân trước khi thực hiện in tóm tắt điều trị ngoại trú", "Thông báo");
					this.tabDiagInfo.SelectedTab = this.tabPageChidinhThuoc;
					return;
				}
			}
			if (this.IN_TTAT_DTRI_NGOAITRU())
			{
				try
				{
					DataRow[] array = this.m_dtDanhsachbenhnhanthamkham.Select("id_kham=" + this.txtReg_ID.Text);
					if (array.Length > 0 && this.objLuotkham.MaDoituongKcb == "DV")
					{
						array[0]["Locked"] = 1;
						this.objLuotkham.Locked = 1;
						this.objLuotkham.NguoiKetthuc = globalVariables.UserName;
						this.objLuotkham.NgayKetthuc = new DateTime?(globalVariables.SysDate);
						this.objLuotkham.Locked = 1;
					}
					ActionResult actionResult = this._KCB_THAMKHAM.LockExamInfo(this.objLuotkham);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							this.ModifyByLockStatus(this.objLuotkham.Locked);
							IEnumerable<GridEXRow> source = from kham in this.grdList.GetDataRows()
							where kham.RowType == RowType.Record && Utility.Int32Dbnull(kham.Cells[KcbDangkyKcb.Columns.IdKham].Value) == Utility.Int32Dbnull(this.txt_idchidinhphongkham.Text)
							select kham;
							if (source.Any<GridEXRow>())
							{
								GridEXRow gridEXRow = source.FirstOrDefault<GridEXRow>();
								if (gridEXRow != null)
								{
									gridEXRow.Cells[KcbLuotkham.Columns.Locked].Value = new byte?(1);
									gridEXRow.Cells[KcbLuotkham.Columns.NguoiKetthuc].Value = globalVariables.UserName;
									gridEXRow.Cells[KcbLuotkham.Columns.NgayKetthuc].Value = globalVariables.SysDate;
								}
								this.grdList.UpdateData();
								this.m_dtDanhsachbenhnhanthamkham.AcceptChanges();
								this.grdList.Refetch();
								Utility.GotoNewRowJanus(this.grdList, KcbDangkyKcb.Columns.IdKham, Utility.sDbnull(this.txt_idchidinhphongkham.Text));
								DataRow dataRow = (from p in globalVariables.gv_dtDmucNhanvien.AsEnumerable()
								where p[DmucNhanvien.Columns.UserName].Equals(this.objLuotkham.NguoiKetthuc)
								select p).FirstOrDefault<DataRow>();
								string text = this.objLuotkham.NguoiKetthuc;
								if (dataRow != null)
								{
									text = Utility.sDbnull(dataRow["ten_nhanvien"], "");
								}
								this.cmdUnlock.Visible = (this.objLuotkham.TrangthaiNoitru == 0 && this.objLuotkham.Locked.ToString() == "1");
								this.cmdUnlock.Enabled = (this.cmdUnlock.Visible && (Utility.Coquyen("quyen_mokhoa_tatca") || this.objLuotkham.NguoiKetthuc == globalVariables.UserName));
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
							}
						}
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá lưu thông tin ", "Thông báo lỗi", MessageBoxIcon.Hand);
					}
				}
				catch (Exception ex)
				{
					this.log.Error(ex.ToString());
				}
			}
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x0032B29C File Offset: 0x0032949C
		private void GetChanDoan(string icdChinh, string idcPhu, ref string icdName, ref string icdCode)
		{
			try
			{
				List<string> paramValue = icdChinh.Split(new char[]
				{
					','
				}).ToList<string>();
				DmucBenhCollection dmucBenhCollection = new DmucBenhController().FetchByQuery(DmucBenh.CreateQuery().AddWhere(DmucBenh.MaBenhColumn.ColumnName, Comparison.In, paramValue));
				foreach (DmucBenh dmucBenh in dmucBenhCollection)
				{
					icdName = icdName + dmucBenh.TenBenh + "; ";
					icdCode = icdCode + dmucBenh.MaBenh + "; ";
				}
				paramValue = idcPhu.Split(new char[]
				{
					','
				}).ToList<string>();
				dmucBenhCollection = new DmucBenhController().FetchByQuery(DmucBenh.CreateQuery().AddWhere(DmucBenh.MaBenhColumn.ColumnName, Comparison.In, paramValue));
				foreach (DmucBenh dmucBenh2 in dmucBenhCollection)
				{
					icdName = icdName + dmucBenh2.TenBenh + "; ";
					icdCode = icdCode + dmucBenh2.MaBenh + "; ";
				}
				if (icdName.Trim() != "")
				{
					icdName = icdName.Substring(0, icdName.Length - 1);
				}
				if (icdCode.Trim() != "")
				{
					icdCode = icdCode.Substring(0, icdCode.Length - 1);
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg("Lỗi:" + ex.Message);
				}
			}
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x0032B4C4 File Offset: 0x003296C4
		private DataTable GetChitietCls()
		{
			DataTable result;
			try
			{
				DataTable dataTable = new DataTable("Temp");
				dataTable.Columns.AddRange(new DataColumn[]
				{
					new DataColumn("LOAI_CLS", typeof(string)),
					new DataColumn("KETQUA", typeof(string)),
					new DataColumn("STT", typeof(string))
				});
				DataTable dataTable2 = SPs.KcbThamkhamLayketquacls(this.m_strMaLuotkham).GetDataSet().Tables[0];
				if (!dataTable2.Columns.Contains("id_dichvu_temp"))
				{
					dataTable2.Columns.Add(new DataColumn("id_dichvu_temp", typeof(string)));
				}
				List<string> list = new List<string>();
				foreach (object obj in dataTable2.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = Utility.sDbnull(dataRow["id_dichvu"], "");
					if (text.Trim() == "")
					{
						text = "0";
					}
					dataRow["id_dichvu_temp"] = text;
					if (!list.Contains(text))
					{
						list.Add(text);
					}
				}
				int num = 0;
				foreach (string text2 in list)
				{
					num++;
					DataRow[] array = dataTable2.Select("id_dichvu_temp='" + text2 + "'");
					string text3 = "";
					string text4 = "";
					foreach (DataRow dataRow2 in array)
					{
						if (text3 == "")
						{
							text3 = Utility.sDbnull(dataRow2["ten_dichvu"], "");
						}
						string text5 = text4;
						text4 = string.Concat(new string[]
						{
							text5,
							Utility.sDbnull(dataRow2["Ten_KQ"], ""),
							":",
							Utility.sDbnull(dataRow2["Ket_Qua"], ""),
							" ; "
						});
					}
					if (text4.Length > 0)
					{
						text4 = text4.Substring(0, text4.Length - 2);
					}
					DataRow dataRow3 = dataTable.NewRow();
					if (text2 == "0")
					{
						text3 = "#";
					}
					dataRow3["STT"] = num.ToString(CultureInfo.InvariantCulture);
					dataRow3["LOAI_CLS"] = text3;
					dataRow3["KETQUA"] = text4;
					dataTable.Rows.Add(dataRow3);
				}
				result = dataTable;
			}
			catch
			{
				result = new DataTable();
			}
			return result;
		}

		// Token: 0x060019E0 RID: 6624 RVA: 0x0032B854 File Offset: 0x00329A54
		public static ReportDocument GetReport(string fileName)
		{
			ReportDocument result;
			try
			{
				ReportDocument reportDocument = new ReportDocument();
				if (File.Exists(fileName))
				{
					reportDocument.Load(fileName);
					result = reportDocument;
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi nạp báo cáo " + fileName + "-->\n" + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x060019E1 RID: 6625 RVA: 0x0032B8F8 File Offset: 0x00329AF8
		private bool IN_TTAT_DTRI_NGOAITRU()
		{
			bool result;
			try
			{
				DataSet dataSet = this._KCB_THAMKHAM.LaythongtinInphieuTtatDtriNgoaitru(this.objkcbdangky.IdKham, this.txtPatient_Code.Text.Trim());
				THU_VIEN_CHUNG.CreateXML(dataSet, "thamkham_intomtatdtri.XML");
				string text = "";
				string[] array = Utility.sDbnull((dataSet.Tables[0].Rows.Count > 0) ? dataSet.Tables[0].Rows[0]["NGAY_KEDON"] : globalVariables.SysDate.ToString("dd/MM/yyyy"), globalVariables.SysDate.ToString("dd/MM/yyyy")).Split(new char[]
				{
					'/'
				});
				text = string.Concat(new string[]
				{
					"Ngày ",
					array[0],
					" tháng ",
					array[1],
					" năm ",
					array[2]
				});
				DataTable dataTable = dataSet.Tables[0];
				if (dataTable.Rows.Count <= 0)
				{
					dataTable = SPs.KcbThamkhamLaythongtinInphieutomtat(new long?(this.objkcbdangky.IdKham)).GetDataSet().Tables[0];
				}
				DataTable chitietCls = this.GetChitietCls();
				if (dataTable != null)
				{
					dataTable.AcceptChanges();
					Utility.UpdateLogotoDatatable(ref dataTable);
					string text2 = "";
					string path = "";
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THAMKHAM_CHOPHEP_INTOMTATDIEUTRI", "0", false) == "1")
					{
						string mv_sReportCode = "thamkham_InPhieutomtatdieutringoaitru_A4";
						ReportDocument report = Utility.GetReport("thamkham_InPhieutomtatdieutringoaitru_A4", ref text2, ref path);
						if (PropertyLib._MayInProperties.CoGiayInTomtatDieutriNgoaitru == Papersize.A5)
						{
							mv_sReportCode = "thamkham_InPhieutomtatdieutringoaitru_A4";
							report = Utility.GetReport("thamkham_InPhieutomtatdieutringoaitru_A5", ref text2, ref path);
						}
						if (report == null)
						{
							return false;
						}
						frmPrintPreview frmPrintPreview = new frmPrintPreview("PHIẾU TÓM TẮT ĐIỀU TRỊ NGOẠI TRÚ", report, true, true);
						report.SetDataSource(dataTable);
						report.Subreports[0].SetDataSource(chitietCls);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = mv_sReportCode;
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "ReportTitle", text2);
						Utility.SetParameterValue(report, "NGAY_KEDON", text);
						Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
						frmPrintPreview.crptViewer.ReportSource = report;
						report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
						if (this.cboPrintPreviewTomtatdieutringoaitru.SelectedValue.ToString() == "1")
						{
							frmPrintPreview.addTrinhKy_OnFormLoad();
						}
						if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInTomtatDieutriNgoaitru))
						{
							frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0, 1);
							frmPrintPreview.ShowDialog();
						}
						else
						{
							report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
							string path2 = string.Concat(new string[]
							{
								Application.StartupPath,
								"\\UserPrintNumber\\",
								globalVariables.UserName,
								"_",
								frmPrintPreview.mv_sReportFileName,
								".txt"
							});
							int nCopies = File.Exists(path2) ? Utility.Int32Dbnull(File.ReadAllText(path2)) : 1;
							report.PrintToPrinter(nCopies, false, 0, 0);
						}
						Utility.FreeMemory(report);
					}
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THAMKHAM_CHOPHEP_INDONTHUOC", "0", false) == "1")
					{
						if (dataSet.Tables[0].Rows.Count > 0)
						{
							List<int> list = (from c in dataSet.Tables[0].AsEnumerable()
							select c.Field("id_kho")).Distinct<int>().ToList<int>();
							List<byte> list2 = (from c in dataSet.Tables[0].AsEnumerable()
							select c.Field("tu_tuc")).Distinct<byte>().ToList<byte>();
							foreach (int num in list)
							{
								foreach (byte b in list2)
								{
									DataTable dataTable2 = dataSet.Tables[0].Clone();
									dataTable2 = dataTable.Select(string.Concat(new object[]
									{
										"id_kho = ",
										num,
										" and tu_tuc = ",
										b
									}), "stt_in").CopyToDataTable<DataRow>();
									dataTable2.AcceptChanges();
									Utility.UpdateLogotoDatatable(ref dataTable2);
									Utility.CreateBarcodeData(ref dataTable2, dataTable2.Rows[0]["MA_LKHAM"].ToString());
									string text3 = (b == 1) ? "thamkham_InDonthuocA5_tutuc" : "thamkham_Inphieulinhthuocngoaitru_A4";
									ReportDocument report2 = Utility.GetReport(text3, ref text2, ref path);
									if (PropertyLib._MayInProperties.CoGiayInTomtatDieutriNgoaitru == Papersize.A5)
									{
										text3 = ((b == 1) ? "thamkham_InDonthuocA5_tutuc" : "thamkham_Inphieulinhthuocngoaitru_A5");
										report2 = Utility.GetReport(text3, ref text2, ref path);
									}
									if (report2 == null)
									{
										return false;
									}
									frmPrintPreview frmPrintPreview2 = new frmPrintPreview("PHIẾU LĨNH THUỐC NGOẠI TRÚ", report2, true, true);
									report2.SetDataSource(dataTable2);
									report2.Subreports[0].SetDataSource(chitietCls);
									frmPrintPreview2.mv_sReportFileName = Path.GetFileName(path);
									frmPrintPreview2.mv_sReportCode = text3;
									report2.SetParameterValue("ParentBranchName", globalVariables.ParentBranch_Name);
									report2.SetParameterValue("ReportTitle", text2);
									report2.SetParameterValue("BranchName", globalVariables.Branch_Name);
									report2.SetParameterValue("NGAY_KEDON", text);
									Utility.SetParameterValue(report2, "txtTrinhky", Utility.getTrinhky(frmPrintPreview2.mv_sReportFileName, globalVariables.SysDate));
									frmPrintPreview2.crptViewer.ReportSource = report2;
									if (this.cboPrintPreviewTomtatdieutringoaitru.SelectedValue.ToString() == "1")
									{
										frmPrintPreview2.addTrinhKy_OnFormLoad();
									}
									if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInTomtatDieutriNgoaitru))
									{
										frmPrintPreview2.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0, 2);
										frmPrintPreview2.ShowDialog();
										Utility.DefaultNow(this);
									}
									else
									{
										report2.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
										report2.PrintToPrinter(1, false, 0, 0);
									}
									Utility.FreeMemory(report2);
								}
							}
						}
					}
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THAMKHAM_CHOPHEP_INDIENBIENBENH", "0", false) == "1")
					{
						string mv_sReportCode = "thamkham_InPhieudienbienbenh_A4";
						ReportDocument report3 = Utility.GetReport("thamkham_InPhieudienbienbenh_A4", ref text2, ref path);
						if (PropertyLib._MayInProperties.CoGiayInTomtatDieutriNgoaitru == Papersize.A5)
						{
							mv_sReportCode = "thamkham_InPhieudienbienbenh_A4";
							report3 = Utility.GetReport("thamkham_InPhieudienbienbenh_A4", ref text2, ref path);
						}
						if (report3 == null)
						{
							return false;
						}
						frmPrintPreview frmPrintPreview3 = new frmPrintPreview("TỜ DIỄN BIẾN BỆNH NGOẠI TRÚ", report3, true, true);
						report3.SetDataSource(dataTable);
						report3.Subreports[0].SetDataSource(chitietCls);
						report3.Subreports[1].SetDataSource(dataTable);
						frmPrintPreview3.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview3.mv_sReportCode = mv_sReportCode;
						Utility.SetParameterValue(report3, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report3, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report3, "ReportTitle", text2);
						Utility.SetParameterValue(report3, "NGAY_KEDON", text);
						Utility.SetParameterValue(report3, "txtTrinhky", Utility.getTrinhky(frmPrintPreview3.mv_sReportFileName, globalVariables.SysDate));
						frmPrintPreview3.crptViewer.ReportSource = report3;
						report3.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
						if (this.cboPrintPreviewTomtatdieutringoaitru.SelectedValue.ToString() == "1")
						{
							frmPrintPreview3.addTrinhKy_OnFormLoad();
						}
						if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInTomtatDieutriNgoaitru))
						{
							frmPrintPreview3.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0, 1);
							frmPrintPreview3.ShowDialog();
						}
						else
						{
							report3.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
							string path2 = string.Concat(new string[]
							{
								Application.StartupPath,
								"\\UserPrintNumber\\",
								globalVariables.UserName,
								"_",
								frmPrintPreview3.mv_sReportFileName,
								".txt"
							});
							int nCopies = File.Exists(path2) ? Utility.Int32Dbnull(File.ReadAllText(path2)) : 1;
							report3.PrintToPrinter(nCopies, false, 0, 0);
						}
						Utility.FreeMemory(report3);
					}
				}
				result = true;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x060019E2 RID: 6626 RVA: 0x0032C368 File Offset: 0x0032A568
		private void cmdNhapVien_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.objLuotkham.TrangthaiNoitru > 1)
				{
					Utility.ShowMsg("Bệnh nhân đã được điều trị nội trú nên bạn chỉ có thể xem và không được phép sửa các thông tin thăm khám");
				}
				else
				{
					frm_Nhapvien frm_Nhapvien = new frm_Nhapvien();
					frm_Nhapvien.id_kham = Utility.Int32Dbnull(this.txtExam_ID.Text, -1);
					frm_Nhapvien.objLuotkham = this.objLuotkham;
					frm_Nhapvien.ShowDialog();
					if (frm_Nhapvien.b_Cancel)
					{
						this.objLuotkham.IdKhoanoitru = new short?(Utility.Int16Dbnull(frm_Nhapvien.objLuotkham.IdKhoanoitru));
						this.objLuotkham.SoBenhAn = Utility.sDbnull(frm_Nhapvien.objLuotkham.SoBenhAn);
						this.objLuotkham.TrangthaiNoitru = frm_Nhapvien.objLuotkham.TrangthaiNoitru;
						this.objLuotkham.NgayNhapvien = frm_Nhapvien.objLuotkham.NgayNhapvien;
						this.objLuotkham.MotaNhapvien = frm_Nhapvien.objLuotkham.MotaNhapvien;
						DataRow[] array = this.m_dtDanhsachbenhnhanthamkham.Select("id_kham=" + this.txtReg_ID.Text);
						if (array.Length > 0)
						{
							array[0]["trangthai_noitru"] = this.objLuotkham.TrangthaiNoitru;
						}
						this.cmdNhapVien.Enabled = true;
						this.cmdHuyNhapVien.Enabled = true;
						this.cmdChuyenPhong.Visible = (this.objLuotkham.TrangthaiNoitru == 0);
						this.cmdInTTDieuTri.Visible = (this.objLuotkham.TrangthaiNoitru == 0);
						this.cmdInphieuhen.Visible = (this.objLuotkham.TrangthaiNoitru == 0);
						this.cmdNhapVien.Tag = ((this.objLuotkham.TrangthaiNoitru == 0) ? "0" : "1");
						this.cmdNhapVien.Text = ((this.objLuotkham.TrangthaiNoitru == 0) ? "Nhập viện" : "Cập nhật");
						this.cmdUnlock.Visible = (this.objLuotkham.TrangthaiNoitru == 0 && this.objLuotkham.Locked.ToString() == "1");
						this.cmdUnlock.Enabled = (this.cmdUnlock.Visible && (Utility.Coquyen("quyen_mokhoa_tatca") || this.objLuotkham.NguoiKetthuc == globalVariables.UserName));
						if (!this.cmdUnlock.Enabled)
						{
							this.toolTip1.SetToolTip(this.cmdUnlock, "Bạn không có quyền mở khóa Bệnh nhân này. Đề nghị liên hệ Quản trị hệ thống");
						}
						else
						{
							this.toolTip1.SetToolTip(this.cmdUnlock, "Nhấn vào đây để mở khóa cho bệnh nhân đang chọn(Phím tắt Ctrl+U). Điều kiện là chỉ mở khóa đối với đối tượng Dịch vụ. Muốn mở khóa đối tượng BHYT thì cần liên lạc với bộ phận thanh toán hủy in phôi BHYT");
						}
					}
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
				this.ModifyCommmands();
			}
		}

		// Token: 0x060019E3 RID: 6627 RVA: 0x0032C694 File Offset: 0x0032A894
		private bool IsValidHuyNhapVien()
		{
			SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(KcbLuotkham.Columns.TrangthaiNoitru).IsLessThanOrEqualTo(0);
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.SetMsg(this.lblMsg, "Bệnh nhân ngoại trú,Bạn không thể thực hiện chức năng này", true);
				result = false;
			}
			else
			{
				NoitruPhanbuonggiuongCollection noitruPhanbuonggiuongCollection = new Select().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.NoiTru).IsEqualTo(1).And(NoitruPhanbuonggiuong.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).ExecuteAsCollection<NoitruPhanbuonggiuongCollection>();
				if (noitruPhanbuonggiuongCollection != null && noitruPhanbuonggiuongCollection.Count > 1)
				{
					Utility.SetMsg(this.lblMsg, "Bệnh nhân đã chuyển khoa hoặc phân buồng giường, Bạn không thể hủy thông tin nhập viện", true);
					result = false;
				}
				else if (noitruPhanbuonggiuongCollection != null && noitruPhanbuonggiuongCollection.Count == 1 && Utility.Int32Dbnull(noitruPhanbuonggiuongCollection[0].IdBuong, -1) > 0)
				{
					Utility.ShowMsg("Bệnh nhân đã phân buồng giường,Bạn không thể xóa thông tin ", "Thông báo", MessageBoxIcon.Exclamation);
					result = false;
				}
				else
				{
					SqlQuery sqlQuery2 = new Select().From(NoitruPhieudieutri.Schema).Where(NoitruPhieudieutri.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.m_strMaLuotkham, ""));
					if (sqlQuery2.GetRecordCount() > 0)
					{
						Utility.SetMsg(this.lblMsg, "Bệnh nhân đã có phiếu điều trị, Bạn không thể xóa hoặc hủy nhập viện được,yêu cầu xem lại", true);
						result = false;
					}
					else
					{
						NoitruTamung noitruTamung = new Select().From(NoitruTamung.Schema).Where(NoitruTamung.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(NoitruTamung.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).ExecuteSingle<NoitruTamung>();
						if (noitruTamung != null)
						{
							Utility.ShowMsg("Bệnh nhân này đã đóng tiền tạm ứng , Bạn không thể hủy nhập viện", "Thông báo", MessageBoxIcon.Exclamation);
							result = false;
						}
						else
						{
							result = true;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x0032C8AC File Offset: 0x0032AAAC
		private void cmdHuyNhapVien_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				if (this.IsValidHuyNhapVien())
				{
					if (Utility.AcceptQuestion("Bạn có muốn hủy thông tin nhập viện của bệnh nhân này không,Bệnh nhân sẽ quay lại trạng thái ngoại trú", "Thông báo", true))
					{
						if (new noitru_nhapvien().Huynhapvien(this.objLuotkham) == ActionResult.Success)
						{
							DataRow[] array = this.m_dtDanhsachbenhnhanthamkham.Select("id_kham=" + this.txtReg_ID.Text);
							if (array.Length > 0)
							{
								array[0]["trangthai_noitru"] = 0;
							}
							this.objLuotkham.TrangthaiNoitru = 0;
							this.objLuotkham.NgayNhapvien = null;
							this.objLuotkham.MotaNhapvien = "";
							this.cmdNhapVien.Enabled = true;
							this.cmdHuyNhapVien.Enabled = false;
							this.objLuotkham.SoBenhAn = string.Empty;
							this.objLuotkham.IdKhoanoitru = new short?(-1);
							this.cmdChuyenPhong.Visible = (this.objLuotkham.TrangthaiNoitru == 0);
							this.cmdInTTDieuTri.Visible = (this.objLuotkham.TrangthaiNoitru == 0);
							this.cmdInphieuhen.Visible = (this.objLuotkham.TrangthaiNoitru == 0);
							DmucNhanvien dmucNhanvien = new Select().From(DmucNhanvien.Schema).Where(DmucNhanvien.UserNameColumn).IsEqualTo(Utility.sDbnull(this.objLuotkham.NguoiKetthuc, "")).ExecuteSingle<DmucNhanvien>();
							string text = this.objLuotkham.NguoiKetthuc;
							if (dmucNhanvien != null)
							{
								text = dmucNhanvien.TenNhanvien;
							}
							this.cmdUnlock.Visible = (this.objLuotkham.TrangthaiNoitru == 0 && this.objLuotkham.Locked.ToString() == "1");
							this.cmdUnlock.Enabled = (this.cmdUnlock.Visible && (Utility.Coquyen("quyen_mokhoa_tatca") || this.objLuotkham.NguoiKetthuc == globalVariables.UserName));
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
							this.cmdNhapVien.Tag = ((this.objLuotkham.TrangthaiNoitru == 0) ? "0" : "1");
							this.cmdNhapVien.Text = ((this.objLuotkham.TrangthaiNoitru == 0) ? "Nhập viện" : "Cập nhật");
							Utility.SetMsg(this.lblMsg, "Bệnh nhân đã quay lại trạng thái ngoại trú", false);
						}
					}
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
				this.ModifyCommmands();
			}
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x0032CC3C File Offset: 0x0032AE3C
		private void txtMaBenhphu_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyCode == Keys.Return)
				{
					if (this.hasMorethanOne)
					{
						this.DSACH_ICD(this.txtMaBenhphu, DmucChung.Columns.Ma, 1);
						this.txtMaBenhphu.SelectAll();
					}
					else
					{
						this.cmdAddMaBenhPhu_Click(this.cmdAddMaBenhPhu, new EventArgs());
						this.txtMaBenhphu.SelectAll();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x0032CCD0 File Offset: 0x0032AED0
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

		// Token: 0x060019E7 RID: 6631 RVA: 0x0032CD4C File Offset: 0x0032AF4C
		private void radDaKham_CheckedChanged(object sender, EventArgs e)
		{
			this.cmdSearch_Click(this.cmdSearch, e);
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x0032CD60 File Offset: 0x0032AF60
		private void mnuDelDrug_Click(object sender, EventArgs e)
		{
			if (this.IsValidDeleteSelectedDrug())
			{
				this.PerformActionDeleteSelectedDrug();
				this.ModifyCommmands();
			}
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x0032CD88 File Offset: 0x0032AF88
		private void mnuDeleteCLS_Click(object sender, EventArgs e)
		{
			if (this.IsValidCheckedAssignDetails())
			{
				this.PerforActionDeleteSelectedCls();
				this.ModifyCommmands();
			}
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x0032CDB0 File Offset: 0x0032AFB0
		private void cboLaserPrinters_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.SaveDefaultPrinter();
		}

		// Token: 0x060019EB RID: 6635 RVA: 0x0032CDBC File Offset: 0x0032AFBC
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
						string value = PrinterSettings.InstalledPrinters[i];
						this.cboLaserPrinters.Items.Add(value);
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

		// Token: 0x060019EC RID: 6636 RVA: 0x0032CEBC File Offset: 0x0032B0BC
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

		// Token: 0x060019ED RID: 6637 RVA: 0x0032CF20 File Offset: 0x0032B120
		private void Try2CreateFolder()
		{
			try
			{
				if (!Directory.Exists(Path.GetDirectoryName(this.strSaveandprintPath)))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(this.strSaveandprintPath));
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x0032CF74 File Offset: 0x0032B174
		private void cmdBenhAnNgoaiTru_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x0032CF77 File Offset: 0x0032B177
		private void cmdHistory_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x0032CF7C File Offset: 0x0032B17C
		private void GetChanDoanChinhPhu(string ICD_chinh, string IDC_Phu, ref string ICD_chinh_Name, ref string ICD_chinh_Code, ref string ICD_Phu_Name, ref string ICD_Phu_Code)
		{
			try
			{
				List<string> paramValue = ICD_chinh.Split(new char[]
				{
					','
				}).ToList<string>();
				DmucBenhCollection dmucBenhCollection = new DmucBenhController().FetchByQuery(DmucBenh.CreateQuery().AddWhere(DmucBenh.MaBenhColumn.ColumnName, Comparison.In, paramValue));
				foreach (DmucBenh dmucBenh in dmucBenhCollection)
				{
					ICD_chinh_Name = ICD_chinh_Name + dmucBenh.TenBenh + ";";
					ICD_chinh_Code = ICD_chinh_Code + dmucBenh.MaBenh + ";";
				}
				paramValue = IDC_Phu.Split(new char[]
				{
					','
				}).ToList<string>();
				dmucBenhCollection = new DmucBenhController().FetchByQuery(DmucBenh.CreateQuery().AddWhere(DmucBenh.MaBenhColumn.ColumnName, Comparison.In, paramValue));
				foreach (DmucBenh dmucBenh in dmucBenhCollection)
				{
					ICD_Phu_Name = ICD_Phu_Name + dmucBenh.TenBenh + ";";
					ICD_Phu_Code = ICD_Phu_Code + dmucBenh.MaBenh + ";";
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x0032D128 File Offset: 0x0032B328
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._HISQMSProperties);
			frm_Properties.ShowDialog();
			this.CauHinhQMS();
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x0032D14F File Offset: 0x0032B34F
		private void txtKhoaNoiTru_KeyDown(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x0032D152 File Offset: 0x0032B352
		private void TimKiemKhoaNoiTru()
		{
		}

		// Token: 0x060019F4 RID: 6644 RVA: 0x0032D155 File Offset: 0x0032B355
		private void txtDeparmentID_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060019F5 RID: 6645 RVA: 0x0032D158 File Offset: 0x0032B358
		private void nmrSongayDT_KeyDown(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x060019F6 RID: 6646 RVA: 0x0032D15B File Offset: 0x0032B35B
		private void dtNgayNhapVien_KeyDown(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x060019F7 RID: 6647 RVA: 0x0032D15E File Offset: 0x0032B35E
		private void cmdTimKiemKhoaNoiTru_Click(object sender, EventArgs e)
		{
			this.TimKiemKhoaNoiTru();
		}

		// Token: 0x060019F8 RID: 6648 RVA: 0x0032D168 File Offset: 0x0032B368
		private void cmdInphieuhen_Click(object sender, EventArgs e)
		{
			try
			{
				DataTable mDtReport = SPs.KcbThamkhamInphieuhenBenhnhan(this.m_strMaLuotkham, new long?(Utility.Int64Dbnull(this.txtPatient_ID.Text, -1))).GetDataSet().Tables[0];
				KcbInphieu.INPHIEU_HEN(mDtReport, "PHIẾU HẸN KHÁM");
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x060019F9 RID: 6649 RVA: 0x0032D1E0 File Offset: 0x0032B3E0
		private void txtNhietDo_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		// Token: 0x060019FA RID: 6650 RVA: 0x0032D3BC File Offset: 0x0032B5BC
		private void cmdConfirm_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.WaitNow(this);
				List<string> lstIdchidinhchitiet = new List<string>();
				if (this.objLuotkham != null)
				{
					if (this.cmdConfirm.Tag.ToString() == "1")
					{
						int id_chidinh = Utility.Int32Dbnull(this.grdAssignDetail.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), -1);
						DataRow[] array = this.m_dtAssignDetail.Select("trangthai_chuyencls=0 and id_chidinh = '" + id_chidinh + "' ");
						if (array.Length == 0)
						{
							Utility.SetMsg(this.lblMsg, string.Format("Các chỉ định CLS đã được chuyển hết", new object[0]), false);
							Utility.DefaultNow(this);
							return;
						}
						foreach (DataRow dataRow in array)
						{
							dataRow["trangthai_chuyencls"] = 1;
						}
						this.m_dtAssignDetail.AcceptChanges();
						SPs.KcbThamkhamUpdatetrangthaiXacnhanchidinh(new long?(Utility.Int64Dbnull(this.objLuotkham.IdBenhnhan)), Utility.sDbnull(this.objLuotkham.MaLuotkham), new long?(Utility.Int64Dbnull(id_chidinh)), new DateTime?(globalVariables.SysDate), globalVariables.UserName).Execute();
						Utility.SetMsg(this.lblMsg, string.Format("Bạn vừa chuyển CLS thành công", new object[0]), false);
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("CHOPHEP_BACSY_CHUYENKETNOI_HISLIS", "0", false) == "1")
						{
							DataSet dataSet = SPs.HisLisLaydulieuchuyensangLis(this.dtInput_Date.Value.ToString("dd/MM/yyyy"), new long?(this.objLuotkham.IdBenhnhan), this.objLuotkham.MaLuotkham).GetDataSet();
							DataTable dtData = dataSet.Tables[1].Copy();
							List<long> lstIchidinh = (from q in this.grdAssignDetail.GetDataRows()
							where Utility.Int64Dbnull(q.Cells[KcbChidinhcl.Columns.IdChidinh].Value, 0) == (long)id_chidinh
							select Utility.Int64Dbnull(q.Cells[KcbChidinhcl.Columns.IdChidinh].Value, 0)).ToList<long>();
							List<DataRow> source = (from p in dataSet.Tables[0].AsEnumerable()
							where lstIchidinh.Contains(Utility.Int64Dbnull(p[KcbChidinhclsChitiet.Columns.IdChidinh])) && Utility.Int64Dbnull(p["trang_thai"], 0) == 1L
							select p).ToList<DataRow>();
							List<DataRow> source2 = (from p in dataSet.Tables[1].AsEnumerable()
							where lstIchidinh.Contains(Utility.Int64Dbnull(p[KcbChidinhclsChitiet.Columns.IdChidinh])) && Utility.Int64Dbnull(p["trang_thai"], 0) == 1L
							select p).ToList<DataRow>();
							if (source.Any<DataRow>())
							{
								dtData = source2.CopyToDataTable<DataRow>();
								lstIdchidinhchitiet = (from p in source
								select Utility.sDbnull(p[KcbChidinhclsChitiet.Columns.IdChitietchidinh], 0)).Distinct<string>().ToList<string>();
								int num = RocheCommunication.WriteOrderMessage(THU_VIEN_CHUNG.Laygiatrithamsohethong("ASTM_ORDERS_FOLDER", "\\\\192.168.1.254\\Orders", false), dtData);
								if (num == 0)
								{
									SPs.HisLisCapnhatdulieuchuyensangLis(string.Join(",", lstIdchidinhchitiet.ToArray()), new byte?(2), new byte?(1)).Execute();
									(from c in dataSet.Tables[0].AsEnumerable()
									where lstIdchidinhchitiet.Contains(Utility.sDbnull(c.Field(KcbChidinhclsChitiet.Columns.IdChitietchidinh)))
									select c).ToList<DataRow>().ForEach(delegate(DataRow c1)
									{
										c1["trang_thai"] = 2;
									});
									(from c in dataSet.Tables[1].AsEnumerable()
									where lstIdchidinhchitiet.Contains(Utility.sDbnull(c.Field(KcbChidinhclsChitiet.Columns.IdChitietchidinh)))
									select c).ToList<DataRow>().ForEach(delegate(DataRow c1)
									{
										c1["trang_thai"] = 2;
									});
									dataSet.AcceptChanges();
									Utility.SetMsg(this.lblMsg, string.Format("Các dữ liệu dịch vụ cận lâm sàng của Bệnh nhân đã được gửi thành công sang LIS", new object[0]), false);
								}
							}
						}
					}
					else
					{
						if (this.cmdConfirm.Tag.ToString() == "2")
						{
							foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
							{
								int num2 = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChidinh].Value, -1);
								Utility.WaitNow(this);
								DataTable dataTable = SPs.KcbThamkhamGetchidinh(new long?(Utility.Int64Dbnull(this.txtPatient_ID.Text)), Utility.sDbnull(this.txtPatient_Code.Text), new long?((long)num2)).GetDataSet().Tables[0];
								if (dataTable.Rows.Count <= 0)
								{
									Utility.SetMsg(this.lblMsg, string.Format("Không có chỉ định CLS có thể hủy chuyển", new object[0]), false);
									Utility.DefaultNow(this);
									return;
								}
								DataRow[] array = this.m_dtAssignDetail.Select("trangthai_chuyencls in (1,2,3) and id_chidinh = '" + num2 + "'");
								foreach (DataRow dataRow in array)
								{
									dataRow["trangthai_chuyencls"] = 0;
								}
								this.m_dtAssignDetail.AcceptChanges();
								SPs.KcbThamkhamUpdatetrangthaiHuyxacnhanchidinh(new long?(Utility.Int64Dbnull(this.objLuotkham.IdBenhnhan)), Utility.sDbnull(this.objLuotkham.MaLuotkham), new long?(Utility.Int64Dbnull(num2)), new DateTime?(globalVariables.SysDate), globalVariables.UserName).Execute();
								Utility.SetMsg(this.lblMsg, string.Format("Bạn vừa hủy chuyển CLS thành công", new object[0]), false);
							}
						}
						if (this.cmdConfirm.Tag.ToString() == "3")
						{
						}
					}
				}
				this.ModifyCommmands();
				this.HienThiChuyenCan();
				Utility.DefaultNow(this);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
				Utility.DefaultNow(this);
			}
			finally
			{
				GC.Collect();
			}
		}

		// Token: 0x060019FB RID: 6651 RVA: 0x0032DAC4 File Offset: 0x0032BCC4
		private void txtNhipTim_LostFocus(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.txtMach.Text))
			{
				this.txtMach.Text = this.txtNhipTim.Text;
			}
		}

		// Token: 0x060019FC RID: 6652 RVA: 0x0032DB04 File Offset: 0x0032BD04
		private void txtMach_LostFocus(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.txtNhipTim.Text))
			{
				this.txtNhipTim.Text = this.txtMach.Text;
			}
		}

		// Token: 0x060019FD RID: 6653 RVA: 0x0032DB42 File Offset: 0x0032BD42
		private void txtSongaydieutri_LostFocus(object sender, EventArgs e)
		{
			this.txtSoNgayHen.Text = this.txtSongaydieutri.Text;
		}

		// Token: 0x060019FE RID: 6654 RVA: 0x0032DB5C File Offset: 0x0032BD5C
		private void txtSoNgayHen_LostFocus(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.txtSoNgayHen.Text))
			{
				this.txtSongaydieutri.Text = this.txtSoNgayHen.Text;
			}
		}

		// Token: 0x060019FF RID: 6655 RVA: 0x0032DB9C File Offset: 0x0032BD9C
		private void chkIntach_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkIntach.Checked)
			{
				File.WriteAllText(Application.StartupPath + "\\CAUHINH\\chkintachphieu.txt", "1");
			}
			else
			{
				File.WriteAllText(Application.StartupPath + "\\CAUHINH\\chkintachphieu.txt", "0");
			}
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x0032DBF6 File Offset: 0x0032BDF6
		private void editBox1_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001A01 RID: 6657 RVA: 0x0032DBFC File Offset: 0x0032BDFC
		private void grdAssignDetail_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			try
			{
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001A02 RID: 6658 RVA: 0x0032DC24 File Offset: 0x0032BE24
		private void cmdDelteAssign_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValidCheckedAssignDetails())
				{
					this.PerforActionDeleteAssign();
					this.ModifyCommmands();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001A03 RID: 6659 RVA: 0x0032DC80 File Offset: 0x0032BE80
		private bool IsValidCheckedAssignDetails()
		{
			bool flag = false;
			bool result;
			if (this.grdAssignDetail.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn một bản ghi thực hiện xóa chỉ định CLS", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdAssignDetail.Focus();
				result = false;
			}
			else
			{
				foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
				{
					if (!Utility.Coquyen("quyen_suaphieuchidinhcls") && !(Utility.sDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.NguoiTao].Value, "") == globalVariables.UserName))
					{
						Utility.ShowMsg("Trong các chỉ định bạn chọn xóa, có một số chỉ định được kê bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các chỉ định do chính bạn kê để thực hiện xóa");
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
					foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
					{
						int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
						SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).AndExpression(KcbChidinhclsChitiet.Columns.TrangThai).IsGreaterThan(1).Or(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1);
						if (sqlQuery.GetRecordCount() > 0)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						Utility.ShowMsg("Chỉ định bạn chọn đã được chuyển làm cận lâm sàng hoặc đã có kết quả nên không thể xóa. Đề nghị kiểm tra lại");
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

		// Token: 0x06001A04 RID: 6660 RVA: 0x0032DED8 File Offset: 0x0032C0D8
		private void PerforActionDeleteAssign()
		{
			string text = "";
			string text2 = "";
			foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
			{
				int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
				string str = Utility.sDbnull(gridEXRow.Cells["ten_chitietdichvu"].Value, "");
				this._KCB_CHIDINH_CANLAMSANG.XoaChiDinhCLSChitiet((long)num);
				text = text + num + ",";
				text2 = text2 + str + ",";
			}
			if (text.Length > 0)
			{
				text = text.Substring(0, text.Length - 1);
			}
			DataRow[] array = this.m_dtAssignDetail.Select(KcbChidinhclsChitiet.Columns.IdChitietchidinh + " IN (" + text + ")");
			foreach (DataRow dataRow in array)
			{
				dataRow.Delete();
			}
			this.m_dtAssignDetail.AcceptChanges();
			THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Xóa danh sách các chỉ định  {0} của bệnh nhân có mã lần khám: {1} và mã bệnh nhân là: {2}", text2, this.objLuotkham.MaLuotkham, this.objLuotkham.IdBenhnhan), action.Delete, "UI");
		}

		// Token: 0x06001A05 RID: 6661 RVA: 0x0032E088 File Offset: 0x0032C288
		private void PerforActionDeleteSelectedCls()
		{
			try
			{
				int idChidinhchitiet = Utility.Int32Dbnull(this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
				int num = Utility.Int32Dbnull(this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietdichvu].Value, -1);
				int num2 = Utility.Int32Dbnull(this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.IdChidinh].Value, -1);
				this._KCB_CHIDINH_CANLAMSANG.XoaChiDinhCLSChitiet((long)idChidinhchitiet);
				THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Xóa chỉ định {0} của bệnh nhân có mã lần khám: {1} và mã bệnh nhân là: {2}", num, this.objLuotkham.MaLuotkham, this.objLuotkham.IdBenhnhan), action.Delete, "UI");
				(from r in this.m_dtAssignDetail.AsEnumerable()
				where r.Field(KcbChidinhclsChitiet.Columns.IdChitietchidinh) == (long)idChidinhchitiet
				select r).ToList<DataRow>().ForEach(delegate(DataRow row)
				{
					row.Delete();
				});
				this.m_dtAssignDetail.AcceptChanges();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Bạn nên xóa CLS bằng cách chọn và nhấn nút Xóa CLS-->" + ex.Message);
			}
		}

		// Token: 0x06001A06 RID: 6662 RVA: 0x0032E208 File Offset: 0x0032C408
		private bool IsValidUpdateChidinh()
		{
			bool result;
			if (!Utility.isValidGrid(this.grdAssignDetail))
			{
				result = false;
			}
			else
			{
				int num = Utility.Int32Dbnull(this.grdAssignDetail.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), "-1");
				SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChidinh).IsEqualTo(num).And(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan).IsGreaterThanOrEqualTo(1).Or(KcbChidinhclsChitiet.Columns.TrangThai).IsGreaterThanOrEqualTo(1).And(KcbChidinhclsChitiet.Columns.IdChidinh).IsEqualTo(num);
				if (sqlQuery.GetRecordCount() > 0)
				{
					Utility.ShowMsg("Phiếu này đã thanh toán hoặc chuyển đã cận \n Mời bạn thêm phiếu mới để thực hiện", "Thông báo");
					this.cmdInsertAssign.Focus();
					result = false;
				}
				else
				{
					SqlQuery sqlQuery2 = new Select().From(KcbKetquaCl.Schema).Where(KcbKetquaCl.Columns.MaChidinh).IsEqualTo(num);
					if (sqlQuery2.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Phiếu này đã có kết quả, Mời bạn Thêm phiếu mới để thực hiện", "Thông báo");
						this.cmdInsertAssign.Focus();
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

		// Token: 0x06001A07 RID: 6663 RVA: 0x0032E340 File Offset: 0x0032C540
		private void cmdUpdate_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValidUpdateChidinh())
				{
					frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("-GOI,-TIEN,-CHIPHITHEM", 0);
					frm_KCB_CHIDINH_CLS.HosStatus = 0;
					frm_KCB_CHIDINH_CLS.ObjRegExam = ReadOnlyRecord<KcbDangkyKcb>.FetchByID(Utility.Int32Dbnull(this.txtReg_ID.Text));
					frm_KCB_CHIDINH_CLS.Exam_ID = Utility.Int32Dbnull(this.txtExam_ID.Text, -1);
					frm_KCB_CHIDINH_CLS.txtidkham.Text = Utility.sDbnull(this.txtReg_ID.Text);
					frm_KCB_CHIDINH_CLS.objLuotkham = this.objLuotkham;
					frm_KCB_CHIDINH_CLS.objBenhnhan = this.objBenhnhan;
					frm_KCB_CHIDINH_CLS.m_eAction = action.Update;
					frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = Utility.sDbnull(this.grdAssignDetail.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), "-1");
					frm_KCB_CHIDINH_CLS.ShowDialog();
					if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
					{
						this.Laythongtinchidinhngoaitru();
					}
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg("Lỗi trong quá trình sửa phiếu :" + e);
				}
			}
			finally
			{
				this.ModifyCommmands();
			}
		}

		// Token: 0x06001A08 RID: 6664 RVA: 0x0032E490 File Offset: 0x0032C690
		private bool CheckPatientSelected()
		{
			bool result;
			if (this.objLuotkham == null)
			{
				Utility.ShowMsg("Bạn phải chọn Bệnh nhân trước khi thực hiện các công việc chỉ định Thăm khám, CLS, Kê đơn");
				result = false;
			}
			else if (this.objkcbdangky == null)
			{
				Utility.ShowMsg("Bệnh nhân bạn chọn chưa đăng ký phòng khám nên không được phép thăm khám. Mời bạn kiểm tra lại");
				result = false;
			}
			else if (this.objLuotkham != null && this.objLuotkham.MaDoituongKcb == "BHYT" && this.objLuotkham.Locked >= 1)
			{
				Utility.ShowMsg("Bệnh nhân BHYT đã được kết thúc BHYT nên bạn không thể thêm được phiếu. Mời bạn kiểm tra lại");
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06001A09 RID: 6665 RVA: 0x0032E528 File Offset: 0x0032C728
		private void cmdInsertAssign_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.CheckPatientSelected())
				{
					if (Utility.Coquyen("quyen_suaphieuchidinhcls") || Utility.Int32Dbnull(this.objkcbdangky.IdBacsikham, -1) <= 0 || this.objkcbdangky.IdBacsikham == globalVariables.gv_intIDNhanvien)
					{
						DataTable dataTable = SPs.KcbGetthongtinLuotkham(this.objLuotkham.MaLuotkham, new long?(this.objLuotkham.IdBenhnhan)).GetDataSet().Tables[0];
						if (dataTable.Rows.Count <= 0)
						{
							Utility.ShowMsg("Không tồn tại bệnh nhân! Bạn cần nạp lại thông tin dữ liệu", "Thông Báo");
						}
						else if (this.cmdInsertAssign.Enabled)
						{
							frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("-GOI,-TIEN,-CHIPHITHEM", 0);
							frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-100";
							frm_KCB_CHIDINH_CLS.Exam_ID = Utility.Int32Dbnull(this.txtExam_ID.Text, -1);
							frm_KCB_CHIDINH_CLS.objLuotkham = this.objLuotkham;
							frm_KCB_CHIDINH_CLS.objBenhnhan = this.objBenhnhan;
							frm_KCB_CHIDINH_CLS.ObjRegExam = ReadOnlyRecord<KcbDangkyKcb>.FetchByID(Utility.Int32Dbnull(this.txtReg_ID.Text));
							frm_KCB_CHIDINH_CLS.txtidkham.Text = Utility.sDbnull(this.txtReg_ID.Text, -1);
							frm_KCB_CHIDINH_CLS.m_eAction = action.Insert;
							frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-1";
							frm_KCB_CHIDINH_CLS.HosStatus = 0;
							frm_KCB_CHIDINH_CLS.ShowDialog();
							if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
							{
								this.Laythongtinchidinhngoaitru();
								if (PropertyLib._ThamKhamProperties.TudongthugonCLS)
								{
									this.grdAssignDetail.GroupMode = GroupMode.Collapsed;
								}
								Utility.GotoNewRowJanus(this.grdAssignDetail, KcbChidinhclsChitiet.Columns.IdChidinh, frm_KCB_CHIDINH_CLS.txtAssign_ID.Text);
								if (PropertyLib._HISCLSProperties.InNgaySauKhiLuu && PropertyLib._HISCLSProperties.ThoatSauKhiLuu)
								{
									this.cmdPrintAssign.PerformClick();
								}
							}
						}
					}
					else
					{
						Utility.ShowMsg(string.Format("Bệnh nhân này đã được khám bởi Bác sĩ khác nên bạn không được phép thêm phiếu chỉ định dịch vụ ", new object[0]));
					}
				}
			}
			catch (Exception arg)
			{
				this.log.Trace("Loi: " + arg);
			}
			finally
			{
				this.ModifyCommmands();
				this.txtPatient_Code.Focus();
				this.txtPatient_Code.SelectAll();
			}
		}

		// Token: 0x06001A0A RID: 6666 RVA: 0x0032E7DC File Offset: 0x0032C9DC
		private void cmdPrintAssign_Click(object sender, EventArgs e)
		{
			try
			{
				string text = "";
				int num = Utility.Int32Dbnull(this.grdAssignDetail.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), -1);
				string vAssignCode = Utility.sDbnull(this.grdAssignDetail.GetValue(KcbChidinhcl.Columns.MaChidinh), -1);
				List<string> list = new List<string>();
				foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetDataRows())
				{
					if (Utility.Int64Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChidinh].Value) == (long)num && !list.Contains(Utility.sDbnull(gridEXRow.Cells["nhom_in_cls"].Value)))
					{
						list.Add(Utility.sDbnull(gridEXRow.Cells["nhom_in_cls"].Value));
					}
				}
				string nhomincls = "ALL";
				if (this.cboServicePrint.SelectedIndex > 0)
				{
					nhomincls = Utility.sDbnull(this.cboServicePrint.SelectedValue, "ALL");
					int selectedIndex = this.cboServicePrint.SelectedIndex;
					if (selectedIndex != 1)
					{
					}
				}
				bool flag;
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THAMKHAM_INTACHTOANBO_CLS", "0", false) == "1" && this.chkIntach.Checked)
				{
					flag = KcbInphieu.InTachToanBoPhieuCls((int)this.objLuotkham.IdBenhnhan, this.objLuotkham.MaLuotkham, num, vAssignCode, list, this.cboServicePrint.SelectedIndex, this.chkIntach.Checked, ref text);
				}
				else
				{
					flag = KcbInphieu.InphieuChidinhCls((int)this.objLuotkham.IdBenhnhan, this.objLuotkham.MaLuotkham, num, vAssignCode, nhomincls, this.cboServicePrint.SelectedIndex, this.chkIntach.Checked, ref text);
				}
				if (flag)
				{
					if (PropertyLib._ThamKhamProperties.Chophepchuyencansaukhiinphieu)
					{
						if (this.cmdConfirm.Tag.ToString() == "1")
						{
							this.cmdConfirm.PerformClick();
						}
					}
				}
				if (text != "")
				{
					this.cboLaserPrinters.Text = text;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				GC.Collect();
			}
		}

		// Token: 0x06001A0B RID: 6667 RVA: 0x0032EA9C File Offset: 0x0032CC9C
		private decimal GetTotalDatatable(DataTable dataTable, string filedName, string filer)
		{
			return Utility.DecimaltoDbnull(dataTable.Compute("SUM(" + filedName + ")", filer), 0);
		}

		// Token: 0x06001A0C RID: 6668 RVA: 0x0032EB0C File Offset: 0x0032CD0C
		private bool ExistsDonThuoc()
		{
			bool result;
			try
			{
				string a = THU_VIEN_CHUNG.Laygiatrithamsohethong("KE_NHIEU_DON", "N", false);
				KcbDonthuocCollection kcbDonthuocCollection = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.Columns.IdKham).IsEqualTo(Utility.sDbnull(this.objkcbdangky.IdKham)).ExecuteAsCollection<KcbDonthuocCollection>();
				IEnumerable<KcbDonthuoc> source = from p in kcbDonthuocCollection
				where p.IdKham == this.objkcbdangky.IdKham
				select p;
				if (this.objLuotkham.MaDoituongKcb == "BHYT")
				{
					if (a == "Y" && source.Count<KcbDonthuoc>() > 0)
					{
						if (Utility.AcceptQuestion("Chú ý: Bệnh nhân này thuộc đối tượng BHYT và đã được kê đơn thuốc rồi. Bạn có muốn thêm mới đơn thuốc nữa không?", "Cảnh báo", true))
						{
							result = false;
						}
						else
						{
							result = true;
						}
					}
					else if (a == "N" && kcbDonthuocCollection.Count > 0 && source.Count<KcbDonthuoc>() <= 0)
					{
						Utility.ShowMsg("Chú ý: Bệnh nhân này thuộc đối tượng BHYT và đã được kê đơn thuốc tại phòng khám khác. Bạn cần trao đổi với Quản trị hệ thống để được cấu hình kê đơn thuốc tại nhiều phòng khác khác nhau với đối tượng BHYT này", "Thông báo");
						result = false;
					}
					else
					{
						result = (kcbDonthuocCollection.Count > 0);
					}
				}
				else if (source.Any<KcbDonthuoc>())
				{
					if (Utility.AcceptQuestion("Chú ý: Bệnh nhân này đã được kê đơn thuốc rồi. Bạn có muốn thêm mới đơn thuốc nữa không?", "Cảnh báo", true))
					{
						result = false;
					}
					else
					{
						result = true;
					}
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi kiểm tra số lượng đơn thuốc của lần khám\n" + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x06001A0D RID: 6669 RVA: 0x0032ECC0 File Offset: 0x0032CEC0
		private void cmdCreateNewPres_Click(object sender, EventArgs e)
		{
			if (this.CheckPatientSelected())
			{
				if (this.cmdCreateNewPres.Enabled)
				{
					if (Utility.Coquyen("quyen_suadonthuoc") || Utility.Int32Dbnull(this.objkcbdangky.IdBacsikham, -1) <= 0 || this.objkcbdangky.IdBacsikham == globalVariables.gv_intIDNhanvien)
					{
						DataTable dataTable = SPs.KcbGetthongtinLuotkham(this.objLuotkham.MaLuotkham, new long?(this.objLuotkham.IdBenhnhan)).GetDataSet().Tables[0];
						if (dataTable.Rows.Count <= 0)
						{
							Utility.ShowMsg("Không tồn tại bệnh nhân! Bạn cần nạp lại thông tin dữ liệu", "Thông Báo");
						}
						else if (!this.ExistsDonThuoc())
						{
							this.ThemMoiDonThuoc();
						}
						else
						{
							this.UpdateDonThuoc();
						}
					}
					else
					{
						Utility.ShowMsg(string.Format("Bệnh nhân này đã được khám bởi Bác sĩ khác nên bạn không được phép thêm đơn thuốc cho Bệnh nhân", new object[0]));
					}
				}
			}
		}

		// Token: 0x06001A0E RID: 6670 RVA: 0x0032EDE0 File Offset: 0x0032CFE0
		private void ThemMoiDonThuoc()
		{
			try
			{
				this.cmdLuuChandoan.PerformClick();
				frm_KCB_KE_DONTHUOC frm_KCB_KE_DONTHUOC = new frm_KCB_KE_DONTHUOC("THUOC");
				frm_KCB_KE_DONTHUOC.em_Action = action.Insert;
				frm_KCB_KE_DONTHUOC.objLuotkham = this.objLuotkham;
				frm_KCB_KE_DONTHUOC.KcbChandoanKetluan = this._KcbChandoanKetluan;
				frm_KCB_KE_DONTHUOC._MabenhChinh = this.txtMaBenhChinh.Text;
				frm_KCB_KE_DONTHUOC._Chandoan = this.txtChanDoan.Text;
				frm_KCB_KE_DONTHUOC.DtIcd = this.dt_ICD;
				frm_KCB_KE_DONTHUOC.dt_ICD_PHU = this.dt_ICD_PHU;
				frm_KCB_KE_DONTHUOC.id_kham = Utility.Int32Dbnull(this.txtExam_ID.Text);
				frm_KCB_KE_DONTHUOC.objRegExam = ReadOnlyRecord<KcbDangkyKcb>.FetchByID(Utility.Int32Dbnull(this.txtReg_ID.Text));
				frm_KCB_KE_DONTHUOC.txtPatientCode.Text = Utility.sDbnull(this.objLuotkham.MaLuotkham);
				frm_KCB_KE_DONTHUOC.txtPatientID.Text = Utility.sDbnull(this.objBenhnhan.IdBenhnhan, "-1");
				frm_KCB_KE_DONTHUOC.txtSoDT.Text = Utility.sDbnull(this.objBenhnhan.DienThoai, "");
				frm_KCB_KE_DONTHUOC.txtPatientName.Text = Utility.sDbnull(this.objBenhnhan.TenBenhnhan, "");
				frm_KCB_KE_DONTHUOC.txtYearBirth.Text = Utility.sDbnull(this.objBenhnhan.NamSinh, "");
				frm_KCB_KE_DONTHUOC.txtSex.Text = Utility.sDbnull(this.objBenhnhan.GioiTinh, "");
				frm_KCB_KE_DONTHUOC.txtPres_ID.Text = "-1";
				frm_KCB_KE_DONTHUOC.noitru = 0;
				frm_KCB_KE_DONTHUOC.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
				frm_KCB_KE_DONTHUOC.ShowDialog();
				if (!frm_KCB_KE_DONTHUOC.m_blnCancel)
				{
					this.txtMaBenhChinh.Text = frm_KCB_KE_DONTHUOC._MabenhChinh;
					this.txtChanDoan._Text = frm_KCB_KE_DONTHUOC._Chandoan;
					this.dt_ICD_PHU = frm_KCB_KE_DONTHUOC.dt_ICD_PHU;
					if (frm_KCB_KE_DONTHUOC.KcbChandoanKetluan != null)
					{
						this._KcbChandoanKetluan = frm_KCB_KE_DONTHUOC.KcbChandoanKetluan;
					}
					this.Laythongtinchidinhngoaitru();
					Utility.GotoNewRowJanus(this.grdPresDetail, KcbDonthuoc.Columns.IdDonthuoc, Utility.sDbnull(frm_KCB_KE_DONTHUOC.txtPres_ID.Text));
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

		// Token: 0x06001A0F RID: 6671 RVA: 0x0032F080 File Offset: 0x0032D280
		private void setChanDoan()
		{
		}

		// Token: 0x06001A10 RID: 6672 RVA: 0x0032F085 File Offset: 0x0032D285
		private void KeDonThuocTheoDoiTuong()
		{
		}

		// Token: 0x06001A11 RID: 6673 RVA: 0x0032F088 File Offset: 0x0032D288
		private void cmdUpdatePres_Click(object sender, EventArgs e)
		{
			if (this.cmdUpdatePres.Enabled)
			{
				this.UpdateDonThuoc();
			}
		}

		// Token: 0x06001A12 RID: 6674 RVA: 0x0032F0B0 File Offset: 0x0032D2B0
		private bool Donthuoc_DangXacnhan(int pres_id)
		{
			KcbDonthuoc kcbDonthuoc = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.IdDonthuocColumn).IsEqualTo(pres_id).And(KcbDonthuoc.TrangThaiColumn).IsEqualTo(1).ExecuteSingle<KcbDonthuoc>();
			return kcbDonthuoc != null;
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x0032F110 File Offset: 0x0032D310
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
							Utility.ShowMsg("Đơn thuốc này đang ở trạng thái đã duyệt cho Bệnh nhân nên không thể chỉnh sửa. Đề nghị quay lại hỏi bộ phận cấp phát thuốc tại phòng Dược");
						}
						else
						{
							KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new Select().From(KcbDonthuocChitiet.Schema.TableName).Where(KcbDonthuocChitiet.TrangthaiThanhtoanColumn.ColumnName).IsEqualTo(1).And(KcbDonthuocChitiet.IdDonthuocColumn.ColumnName).IsEqualTo(num).ExecuteAsCollection<KcbDonthuocChitietCollection>();
							if (kcbDonthuocChitietCollection.Count > 0)
							{
								Utility.ShowMsg("Đơn thuốc bạn đang chọn sửa đã được thanh toán. Muốn sửa lại đơn thuốc Bạn cần phải liên hệ với bộ phận Thanh toán để hủy thanh toán và Bộ phận cấp thuốc để hủy xác nhận đơn thuốc tại kho thuốc");
							}
							else
							{
								KcbDonthuoc kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(num);
								if (kcbDonthuoc != null)
								{
									frm_KCB_KE_DONTHUOC frm_KCB_KE_DONTHUOC = new frm_KCB_KE_DONTHUOC("THUOC");
									frm_KCB_KE_DONTHUOC.em_Action = action.Update;
									frm_KCB_KE_DONTHUOC.KcbChandoanKetluan = this._KcbChandoanKetluan;
									frm_KCB_KE_DONTHUOC._MabenhChinh = this.txtMaBenhChinh.Text;
									frm_KCB_KE_DONTHUOC._Chandoan = this.txtChanDoan.Text;
									frm_KCB_KE_DONTHUOC.DtIcd = this.dt_ICD;
									frm_KCB_KE_DONTHUOC.dt_ICD_PHU = this.dt_ICD_PHU;
									frm_KCB_KE_DONTHUOC.noitru = 0;
									frm_KCB_KE_DONTHUOC.objLuotkham = this.objLuotkham;
									frm_KCB_KE_DONTHUOC.id_kham = Utility.Int32Dbnull(this.txtExam_ID.Text);
									frm_KCB_KE_DONTHUOC.objRegExam = ReadOnlyRecord<KcbDangkyKcb>.FetchByID(Utility.Int32Dbnull(this.txtReg_ID.Text));
									frm_KCB_KE_DONTHUOC.txtPatientCode.Text = Utility.sDbnull(this.objLuotkham.MaLuotkham);
									frm_KCB_KE_DONTHUOC.txtPatientID.Text = Utility.sDbnull(this.objBenhnhan.IdBenhnhan, "-1");
									frm_KCB_KE_DONTHUOC.txtSoDT.Text = Utility.sDbnull(this.objBenhnhan.DienThoai, "");
									frm_KCB_KE_DONTHUOC.txtPatientName.Text = Utility.sDbnull(this.objBenhnhan.TenBenhnhan, "");
									frm_KCB_KE_DONTHUOC.txtYearBirth.Text = Utility.sDbnull(this.objBenhnhan.NamSinh, "");
									frm_KCB_KE_DONTHUOC.txtSex.Text = Utility.sDbnull(this.objBenhnhan.GioiTinh, "");
									frm_KCB_KE_DONTHUOC.txtPres_ID.Text = Utility.sDbnull(kcbDonthuoc.IdDonthuoc);
									frm_KCB_KE_DONTHUOC.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
									frm_KCB_KE_DONTHUOC.ShowDialog();
									if (!frm_KCB_KE_DONTHUOC.m_blnCancel)
									{
										this.txtMaBenhChinh.Text = frm_KCB_KE_DONTHUOC._MabenhChinh;
										this.txtChanDoan._Text = frm_KCB_KE_DONTHUOC._Chandoan;
										this.dt_ICD_PHU = frm_KCB_KE_DONTHUOC.dt_ICD_PHU;
										if (frm_KCB_KE_DONTHUOC.KcbChandoanKetluan != null)
										{
											this._KcbChandoanKetluan = frm_KCB_KE_DONTHUOC.KcbChandoanKetluan;
										}
										this.Laythongtinchidinhngoaitru();
										Utility.GotoNewRowJanus(this.grdPresDetail, KcbDonthuocChitiet.Columns.IdDonthuoc, Utility.sDbnull(frm_KCB_KE_DONTHUOC.txtPres_ID.Text));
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

		// Token: 0x06001A14 RID: 6676 RVA: 0x0032F4CC File Offset: 0x0032D6CC
		private List<int> GetIdChitiet(int IdDonthuoc, int id_thuoc, decimal don_gia, ref string s)
		{
			DataRow[] array = this.m_dtPresDetail.Select(string.Concat(new string[]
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

		// Token: 0x06001A15 RID: 6677 RVA: 0x0032F62C File Offset: 0x0032D82C
		private void DeletefromDatatable(List<int> lstIdChitietDonthuoc)
		{
			try
			{
				DataRow[] array = (from q in this.m_dtPresDetail.Select("1=1").AsEnumerable<DataRow>()
				where lstIdChitietDonthuoc.Contains(Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc]))
				select q).ToArray<DataRow>();
				for (int i = 0; i <= array.Length - 1; i++)
				{
					this.m_dtPresDetail.Rows.Remove(array[i]);
				}
				this.m_dtPresDetail.AcceptChanges();
			}
			catch
			{
			}
		}

		// Token: 0x06001A16 RID: 6678 RVA: 0x0032F6D0 File Offset: 0x0032D8D0
		private void PerformActionDeletePres()
		{
			string text = "";
			List<int> list = new List<int>();
			foreach (GridEXRow gridEXRow in this.grdPresDetail.GetCheckedRows())
			{
				string str = "";
				int id_thuoc = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, 0m);
				int idDonthuoc = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value, 0m);
				decimal don_gia = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, 0m);
				List<int> idChitiet = this.GetIdChitiet(idDonthuoc, id_thuoc, don_gia, ref str);
				text = text + "," + str;
				list.AddRange(idChitiet);
				gridEXRow.Delete();
				this.grdPresDetail.UpdateData();
			}
			this._KCB_KEDONTHUOC.XoaChitietDonthuoc(text);
			this.DeletefromDatatable(list);
			this.m_dtPresDetail.AcceptChanges();
		}

		// Token: 0x06001A17 RID: 6679 RVA: 0x0032F7F4 File Offset: 0x0032D9F4
		private void PerformActionDeletePres_old()
		{
			foreach (GridEXRow gridEXRow in this.grdPresDetail.GetCheckedRows())
			{
				int idChitietdonthuoc = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
				this._KCB_KEDONTHUOC.XoaChitietDonthuoc(idChitietdonthuoc);
				gridEXRow.Delete();
				this.grdPresDetail.UpdateData();
				this.m_dtPresDetail.AcceptChanges();
			}
		}

		// Token: 0x06001A18 RID: 6680 RVA: 0x0032F884 File Offset: 0x0032DA84
		private void PerformActionDeleteSelectedDrug()
		{
			try
			{
				int num = Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value, -1);
				int idChitietdonthuoc = Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
				int num2 = Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1);
				this._KCB_KEDONTHUOC.XoaChitietDonthuoc(idChitietdonthuoc);
				THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Xóa thuốc có mã là: {0} - đơn thuôc: {3} của bệnh nhân có mã lần khám: {1} và mã bệnh nhân là: {2}", new object[]
				{
					Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1),
					this.objLuotkham.MaLuotkham,
					this.objLuotkham.IdBenhnhan,
					Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value, -1)
				}), action.Delete, "UI");
				this.grdPresDetail.CurrentRow.Delete();
				this.grdPresDetail.UpdateData();
				this.m_dtPresDetail.AcceptChanges();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message + "-->Bạn nên dùng chức năng xóa thuốc bằng cách chọn thuốc và sử dụng nút xóa thuốc");
			}
		}

		// Token: 0x06001A19 RID: 6681 RVA: 0x0032FA3C File Offset: 0x0032DC3C
		private bool KiemtraThuocTruockhixoa()
		{
			bool flag = false;
			bool result;
			if (this.grdPresDetail.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn một bản ghi thực hiện việc xóa thông tin thuốc ", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdPresDetail.Focus();
				result = false;
			}
			else
			{
				foreach (GridEXRow gridEXRow in this.grdPresDetail.GetCheckedRows())
				{
					if (!Utility.Coquyen("quyen_suadonthuoc") && !(Utility.sDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.NguoiTao].Value, "") == globalVariables.UserName))
					{
						Utility.ShowMsg("Trong các thuốc bạn chọn xóa, có một số thuốc được kê bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các thuốc do chính bạn kê để thực hiện xóa");
						return false;
					}
				}
				foreach (GridEXRow gridEXRow in this.grdPresDetail.GetCheckedRows())
				{
					if (gridEXRow.RowType == RowType.Record)
					{
						int keyValue = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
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

		// Token: 0x06001A1A RID: 6682 RVA: 0x0032FBE8 File Offset: 0x0032DDE8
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
				Utility.ShowMsg("Bạn phải chọn một thuốc để xóa ", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdPresDetail.Focus();
				result = false;
			}
			else if (Utility.Coquyen("quyen_suadonthuoc") || Utility.sDbnull(this.grdPresDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.NguoiTao].Value, "") == globalVariables.UserName)
			{
				if (this.grdPresDetail.CurrentRow.RowType == RowType.Record)
				{
					int keyValue = Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
					KcbDonthuocChitiet kcbDonthuocChitiet = ReadOnlyRecord<KcbDonthuocChitiet>.FetchByID(keyValue);
					if (Utility.Int16Dbnull(kcbDonthuocChitiet.TrangthaiThanhtoan, 0) > 0)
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
				Utility.ShowMsg("Thuốc đang chọn xóa được kê bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các thuốc do chính bạn kê để thực hiện xóa");
				result = false;
			}
			return result;
		}

		// Token: 0x06001A1B RID: 6683 RVA: 0x0032FDFC File Offset: 0x0032DFFC
		private void cmdDeletePres_Click(object sender, EventArgs e)
		{
			if (this.KiemtraThuocTruockhixoa())
			{
				this.PerformActionDeletePres();
				this.ModifyCommmands();
			}
		}

		// Token: 0x06001A1C RID: 6684 RVA: 0x0032FE24 File Offset: 0x0032E024
		private void cmdPrintPres_Click(object sender, EventArgs e)
		{
			try
			{
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong_off("KCB_THAMKHAM_TACHDONTHUOC", "TRUE", false) == "TRUE")
				{
					int presID = Utility.Int32Dbnull(this.grdPresDetail.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
					this.PrintPres(presID, "");
				}
				else
				{
					string maLanKham = Utility.sDbnull(this.txtPatient_Code.Text.Trim());
					this.PrintPresGop(maLanKham, "");
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001A1D RID: 6685 RVA: 0x0032FED0 File Offset: 0x0032E0D0
		private void PrintPresGop(string maLanKham, string forcedTitle)
		{
			DataTable dataTable = this._KCB_KEDONTHUOC.LaythongtinDonthuoc_InGop(maLanKham);
			int num = Utility.Int32Dbnull(this.grdPresDetail.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
			Utility.CreateBarcodeData(ref dataTable, maLanKham);
			dataTable.AcceptChanges();
			THU_VIEN_CHUNG.CreateXML(dataTable, "thamkham_InDonthuocA5.xml");
			Utility.UpdateLogotoDatatable(ref dataTable);
			string text = "A5";
			if (PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4)
			{
				text = "A4";
			}
			string pVal = "";
			string path = "";
			string text2 = text;
			string mv_sReportCode;
			ReportDocument report;
			if (text2 != null)
			{
				if (text2 == "A5")
				{
					mv_sReportCode = "thamkham_InDonthuocA5";
					report = Utility.GetReport("thamkham_InDonthuocA5", ref pVal, ref path);
					goto IL_EC;
				}
				if (text2 == "A4")
				{
					mv_sReportCode = "thamkham_InDonthuocA4";
					report = Utility.GetReport("thamkham_InDonthuocA4", ref pVal, ref path);
					goto IL_EC;
				}
			}
			mv_sReportCode = "thamkham_InDonthuocA5";
			report = Utility.GetReport("thamkham_InDonthuocA5", ref pVal, ref path);
			IL_EC:
			if (report != null)
			{
				if (Utility.DoTrim(forcedTitle).Length > 0)
				{
					pVal = forcedTitle;
				}
				Utility.WaitNow(this);
				ReportDocument reportDocument = report;
				frmPrintPreview frmPrintPreview = new frmPrintPreview("IN ĐƠN THUỐC BỆNH NHÂN", reportDocument, true, true);
				try
				{
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = mv_sReportCode;
					reportDocument.SetDataSource(dataTable);
					Utility.SetParameterValue(reportDocument, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(reportDocument, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(reportDocument, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(reportDocument, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(reportDocument, "ReportTitle", pVal);
					Utility.SetParameterValue(reportDocument, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
					Utility.SetParameterValue(reportDocument, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					frmPrintPreview.crptViewer.ReportSource = reportDocument;
					if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInDonthuoc))
					{
						frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
						frmPrintPreview.ShowDialog();
						this.cboLaserPrinters.Text = PropertyLib._MayInProperties.TenMayInBienlai;
					}
					else
					{
						frmPrintPreview.addTrinhKy_OnFormLoad();
						reportDocument.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
						reportDocument.PrintToPrinter(1, false, 0, 0);
					}
					Utility.DefaultNow(this);
				}
				catch (Exception ex)
				{
					Utility.DefaultNow(this);
				}
			}
		}

		// Token: 0x06001A1E RID: 6686 RVA: 0x0033017C File Offset: 0x0032E37C
		private void PrintPres(int presID, string forcedTitle)
		{
			DataTable dataTable = this._KCB_KEDONTHUOC.LaythongtinDonthuoc_In(presID);
			THU_VIEN_CHUNG.CreateXML(dataTable, "thamkham_InDonthuocA5.xml");
			Utility.CreateBarcodeData(ref dataTable, presID.ToString());
			dataTable.AcceptChanges();
			Utility.UpdateLogotoDatatable(ref dataTable);
			string arg = "A5";
			if (PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4)
			{
				arg = "A4";
			}
			if (dataTable.Rows.Count > 0)
			{
				List<string> list = new List<string>();
				List<string> list2 = new List<string>();
				foreach (DataRow dataRow in dataTable.AsEnumerable())
				{
					if (Utility.Int64Dbnull(dataRow[KcbDonthuoc.Columns.IdDonthuoc]) == (long)presID)
					{
						if (!list.Contains(Utility.sDbnull(dataRow["tu_tuc"])))
						{
							list.Add(Utility.sDbnull(dataRow["tu_tuc"]));
						}
						if (!list2.Contains(Utility.sDbnull(dataRow["report_code"])))
						{
							list2.Add(Utility.sDbnull(dataRow["report_code"], "thamkham_InDonthuoc"));
						}
					}
				}
				foreach (string obj in list)
				{
					int num = Utility.Int32Dbnull(obj);
					foreach (string obj2 in list2)
					{
						string text = Utility.sDbnull(obj2);
						string pVal = "";
						string path = "";
						text = string.Format("{0}{1}", text, arg);
						text = ((num == 0) ? text : string.Format("{0}_tutuc", text));
						ReportDocument report = Utility.GetReport(text, ref pVal, ref path);
						DataRow[] source = dataTable.Select(" tu_tuc = " + num + " ");
						if (source.Any<DataRow>())
						{
							DataTable dataSource = source.CopyToDataTable<DataRow>();
							if (report == null)
							{
								return;
							}
							Utility.WaitNow(this);
							ReportDocument reportDocument = report;
							frmPrintPreview frmPrintPreview = new frmPrintPreview("IN ĐƠN THUỐC BỆNH NHÂN", reportDocument, true, true);
							try
							{
								frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
								frmPrintPreview.mv_sReportCode = text;
								reportDocument.SetDataSource(dataSource);
								Utility.SetParameterValue(reportDocument, "ParentBranchName", globalVariables.ParentBranch_Name);
								Utility.SetParameterValue(reportDocument, "BranchName", globalVariables.Branch_Name);
								Utility.SetParameterValue(reportDocument, "Address", globalVariables.Branch_Address);
								Utility.SetParameterValue(reportDocument, "Phone", globalVariables.Branch_Phone);
								Utility.SetParameterValue(reportDocument, "ReportTitle", pVal);
								Utility.SetParameterValue(reportDocument, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
								Utility.SetParameterValue(reportDocument, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
								frmPrintPreview.crptViewer.ReportSource = reportDocument;
								if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInDonthuoc))
								{
									frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
									frmPrintPreview.ShowDialog();
									this.cboLaserPrinters.Text = PropertyLib._MayInProperties.TenMayInBienlai;
								}
								else
								{
									frmPrintPreview.addTrinhKy_OnFormLoad();
									reportDocument.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
									reportDocument.PrintToPrinter(1, false, 0, 0);
								}
								Utility.DefaultNow(this);
							}
							catch (Exception ex)
							{
								Utility.DefaultNow(this);
							}
						}
					}
				}
			}
		}

		// Token: 0x06001A1F RID: 6687 RVA: 0x003305C8 File Offset: 0x0032E7C8
		private void cmdSave_Click(object sender, EventArgs e)
		{
			DataTable dataTable = SPs.KcbGetthongtinLuotkham(this.objLuotkham.MaLuotkham, new long?(this.objLuotkham.IdBenhnhan)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tồn tại bệnh nhân! Bạn cần nạp lại thông tin dữ liệu", "Thông Báo");
			}
			else
			{
				this.PerformAction();
			}
		}

		// Token: 0x06001A20 RID: 6688 RVA: 0x00330638 File Offset: 0x0032E838
		private string GetDanhsachBenhphu()
		{
			StringBuilder stringBuilder = new StringBuilder("");
			string result;
			try
			{
				int num = 0;
				if (this.dt_ICD.Rows.Count > 0)
				{
					foreach (object obj in this.dt_ICD_PHU.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (num > 0)
						{
							stringBuilder.Append(",");
						}
						stringBuilder.Append(Utility.sDbnull(dataRow[DmucBenh.Columns.MaBenh], ""));
						num++;
					}
				}
				result = stringBuilder.ToString();
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06001A21 RID: 6689 RVA: 0x00330730 File Offset: 0x0032E930
		private KcbChandoanKetluan TaoDulieuChandoanKetluan()
		{
			KcbChandoanKetluan result;
			try
			{
				SqlQuery sqlQuery = new Select().From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.Columns.IdKham).IsEqualTo(this.objkcbdangky.IdKham);
				this._KcbChandoanKetluan = new KcbChandoanKetluan();
				if (sqlQuery.GetRecordCount() <= 0)
				{
					this._KcbChandoanKetluan.IsNew = true;
					this._KcbChandoanKetluan.IdChandoan = -1L;
					this._KcbChandoanKetluan.NgayTao = globalVariables.SysDate;
					this._KcbChandoanKetluan.NguoiTao = globalVariables.UserName;
				}
				else
				{
					KcbChandoanKetluan kcbChandoanKetluan = sqlQuery.ExecuteSingle<KcbChandoanKetluan>();
					this._KcbChandoanKetluan.IsNew = false;
					this._KcbChandoanKetluan.MarkOld();
					this._KcbChandoanKetluan.IdChandoan = Utility.Int64Dbnull(kcbChandoanKetluan.IdChandoan, -1);
					this._KcbChandoanKetluan.NguoiSua = globalVariables.UserName;
					this._KcbChandoanKetluan.NgaySua = new DateTime?(globalVariables.SysDate);
					this._KcbChandoanKetluan.IpMaysua = globalVariables.gv_strIPAddress;
				}
				this._KcbChandoanKetluan.IdKham = Utility.Int64Dbnull(this.txtExam_ID.Text, -1);
				this._KcbChandoanKetluan.MaLuotkham = Utility.sDbnull(this.m_strMaLuotkham, "");
				this._KcbChandoanKetluan.IdBenhnhan = Utility.Int64Dbnull(this.txtPatient_ID.Text, "-1");
				this._KcbChandoanKetluan.MabenhChinh = Utility.sDbnull(this.txtMaBenhChinh.Text, "");
				this._KcbChandoanKetluan.MotaBenhchinh = Utility.sDbnull(this.txtTenBenhChinh.Text, "");
				this._KcbChandoanKetluan.Nhommau = this.txtNhommau.Text;
				this._KcbChandoanKetluan.Nhietdo = Utility.sDbnull(this.txtNhietDo.Text);
				this._KcbChandoanKetluan.TrieuchungBandau = this.txtTrieuChungBD.Text;
				this._KcbChandoanKetluan.Huyetap = this.txtHa.Text;
				this._KcbChandoanKetluan.Mach = this.txtMach.Text;
				this._KcbChandoanKetluan.Nhiptim = Utility.sDbnull(this.txtNhipTim.Text);
				this._KcbChandoanKetluan.Nhiptho = Utility.sDbnull(this.txtNhipTho.Text);
				this._KcbChandoanKetluan.Chieucao = Utility.sDbnull(this.txtChieucao.Text);
				this._KcbChandoanKetluan.Cannang = Utility.sDbnull(this.txtCannang.Text);
				this._KcbChandoanKetluan.HuongDieutri = this.txtHuongdieutri.Text;
				this._KcbChandoanKetluan.SongayDieutri = new short?((short)Utility.DecimaltoDbnull(this.txtSongaydieutri.Text, 0));
				this._KcbChandoanKetluan.SoNgayhen = new short?((short)Utility.DecimaltoDbnull(this.txtSoNgayHen.Text, 0));
				this._KcbChandoanKetluan.Ketluan = Utility.sDbnull(this.txtKet_Luan.Text, "");
				this._KcbChandoanKetluan.NhanXet = Utility.sDbnull(this.txtNhanxet.Text, "");
				this._KcbChandoanKetluan.ChedoDinhduong = Utility.sDbnull(this.txtCheDoAn.Text, "");
				this._KcbChandoanKetluan.ChisoIbm = new decimal?(Utility.DecimaltoDbnull(this.txtibm.Text, 0));
				this._KcbChandoanKetluan.ThilucMp = Utility.sDbnull(this.txtthiluc_mp.Text, "");
				this._KcbChandoanKetluan.ThilucMt = Utility.sDbnull(this.txtthiluc_mt.Text, "");
				this._KcbChandoanKetluan.NhanapMp = Utility.sDbnull(this.txtnhanap_mp.Text, "");
				this._KcbChandoanKetluan.NhanapMt = Utility.sDbnull(this.txtnhanap_mt.Text, "");
				if (Utility.Int16Dbnull(this.txtBacsi.MyID, -1) > 0)
				{
					this._KcbChandoanKetluan.IdBacsikham = Utility.Int16Dbnull(this.txtBacsi.MyID);
				}
				else
				{
					this._KcbChandoanKetluan.IdBacsikham = globalVariables.gv_intIDNhanvien;
				}
				string danhsachBenhphu = this.GetDanhsachBenhphu();
				this._KcbChandoanKetluan.MabenhPhu = Utility.sDbnull(danhsachBenhphu, "");
				if (this.objLuotkham != null)
				{
					this.objLuotkham.MabenhPhu = Utility.sDbnull(danhsachBenhphu, "");
					this.objLuotkham.MabenhChinh = Utility.sDbnull(this.txtMaBenhChinh.Text, "");
					this.objLuotkham.ChandoanKemtheo = Utility.sDbnull(this.txtChanDoanKemTheo, "");
				}
				if (this.objkcbdangky != null)
				{
					this._KcbChandoanKetluan.IdKhoanoitru = new int?(Utility.Int32Dbnull(this.objkcbdangky.IdKhoakcb, -1));
					this._KcbChandoanKetluan.IdPhongkham = new int?(Utility.Int32Dbnull(this.objkcbdangky.IdPhongkham, -1));
					DmucKhoaphong dmucKhoaphong = ReadOnlyRecord<DmucKhoaphong>.FetchByID(Utility.Int32Dbnull(this.objkcbdangky.IdPhongkham, -1));
					if (dmucKhoaphong != null)
					{
						this._KcbChandoanKetluan.TenPhongkham = Utility.sDbnull(dmucKhoaphong.TenKhoaphong, "");
					}
				}
				else
				{
					this._KcbChandoanKetluan.IdKhoanoitru = new int?((int)globalVariables.idKhoatheoMay);
					this._KcbChandoanKetluan.IdPhongkham = new int?((int)globalVariables.idKhoatheoMay);
				}
				this._KcbChandoanKetluan.NgayChandoan = this.dtpCreatedDate.Value;
				this._KcbChandoanKetluan.Ketluan = Utility.sDbnull(this.txtKet_Luan.Text);
				this._KcbChandoanKetluan.Chandoan = Utility.ReplaceString(this.txtChanDoan.Text);
				this._KcbChandoanKetluan.ChandoanKemtheo = Utility.sDbnull(this.txtChanDoanKemTheo.Text);
				this._KcbChandoanKetluan.IdPhieudieutri = new long?(-1L);
				this._KcbChandoanKetluan.Noitru = 0;
				result = this._KcbChandoanKetluan;
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001A22 RID: 6690 RVA: 0x00330DC4 File Offset: 0x0032EFC4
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
				else
				{
					if (this.objLuotkham != null && ((Utility.sDbnull(this.objLuotkham.MatheBhyt).Trim() != "" && THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THAMKHAM_BATNHAPSONGAYDIEUTRI_BHYT", "0", false) == "1") || (Utility.sDbnull(this.objLuotkham.MatheBhyt).Trim() == "" && THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THAMKHAM_BATNHAPSONGAYDIEUTRI_DV", "0", false) == "1")))
					{
						if (Utility.DecimaltoDbnull(this.txtSongaydieutri.Text) <= 0m)
						{
							Utility.SetMsg(this.lblMsg, "Bạn phải nhập ngày điều trị phải lớn hơn 0", true);
							this.txtSongaydieutri.Focus();
							this.tabDiagInfo.SelectedTab = this.tabPageChanDoan;
							return false;
						}
					}
					if (this.objLuotkham != null && this.objLuotkham.MaDoituongKcb == "BHYT" && (Utility.DoTrim(this.txtMaBenhChinh.Text) == "" || Utility.DoTrim(this.txtTenBenhChinh.Text) == ""))
					{
						Utility.SetMsg(this.lblMsg, "Bạn cần nhập Mã bệnh chính cho đối tượng BHYT trước khi kết thúc khám", true);
						this.tabDiagInfo.SelectedTab = this.tabPageChanDoan;
						this.txtMaBenhChinh.Focus();
						result = false;
					}
					else if (Utility.DoTrim(this.txtKet_Luan.Text) == "")
					{
						Utility.SetMsg(this.lblMsg, "Bạn cần nhập kết quả khám cho bệnh nhân", true);
						this.tabDiagInfo.SelectedTab = this.tabPageChanDoan;
						this.txtKet_Luan.Focus();
						result = false;
					}
					else if (Utility.DoTrim(this.txtHuongdieutri.myCode) == "")
					{
						Utility.SetMsg(this.lblMsg, "Bạn cần nhập hướng điều trị cho bệnh nhân", true);
						this.tabDiagInfo.SelectedTab = this.tabPageChanDoan;
						this.txtHuongdieutri.Focus();
						result = false;
					}
					else
					{
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_BATNHAP_NGUOILIENHE_TREEM", "0", false) == "1")
						{
							if (globalVariables.SysDate.Year - (int)this.objBenhnhan.NamSinh <= 6 && Utility.DoTrim(this.txtCannang.Text) == "")
							{
								if (Utility.AcceptQuestion("Bệnh nhân dưới 6 tuổi cần khai thác thêm thông tin cân nặng. \n Bạn có muốn dừng việc ghi dữ liệu không?", "Cảnh báo", true))
								{
									this.tabDiagInfo.SelectedTab = this.tabPageChanDoan;
									this.txtCannang.Focus();
									return false;
								}
							}
						}
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x06001A23 RID: 6691 RVA: 0x00331298 File Offset: 0x0032F498
		private void PerformAction()
		{
			try
			{
				this.cmdSave.Enabled = false;
				if (!this.IsValidData())
				{
					this.cmdSave.Enabled = true;
				}
				else
				{
					int num = Utility.Int32Dbnull(Convert.ToDateTime(this.objLuotkham.NgayketthucBhyt).Subtract(globalVariables.SysDate).TotalDays);
					if (Utility.Int32Dbnull(num) <= Utility.Int32Dbnull(this.txtSongaydieutri.Text) && this.objLuotkham.IdDoituongKcb == 2)
					{
						if (!Utility.AcceptQuestion(string.Format("Số ngày cho thuốc vượt quá hạn thẻ BHYT của bệnh nhân {0}. \n Có đồng ý tiếp tục kết thúc không?", this.objBenhnhan.TenBenhnhan), "Cảnh Báo", true))
						{
							return;
						}
					}
					if (this.objLuotkham != null)
					{
						this.chkDaThucHien.Visible = (this.chkDaThucHien.Checked = true);
					}
					this.objkcbdangky.TrangThai = new byte?(1);
					DataRow[] array = this.m_dtDanhsachbenhnhanthamkham.Select("id_kham=" + this.txtReg_ID.Text);
					if (array.Length > 0)
					{
						array[0]["trang_thai"] = (this.chkDaThucHien.Checked ? 1 : 0);
					}
					this.objkcbdangky.IdBacsikham = new short?(Utility.Int16Dbnull(this.txtBacsi.MyID, -1));
					this.objLuotkham.TrieuChung = this.txtTrieuChungBD.Text;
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
					else
					{
						this.objLuotkham.TrangthaiNgoaitru = new byte?(this.chkDaThucHien.Checked ? 1 : 0);
						this.objLuotkham.NguoiKetthuc = (this.chkDaThucHien.Checked ? globalVariables.UserName : "");
						this.objLuotkham.NgayKetthuc = new DateTime?(globalVariables.SysDate);
					}
					this.objLuotkham.SongayDieutri = new int?(Utility.Int32Dbnull(this.txtSongaydieutri.Text, 0));
					this.objLuotkham.HuongDieutri = Utility.sDbnull(this.txtHuongdieutri.Text, "");
					this.objLuotkham.KetLuan = Utility.sDbnull(this.txtKet_Luan.Text);
					ActionResult actionResult = this._KCB_THAMKHAM.UpdateExamInfo(this.TaoDulieuChandoanKetluan(), this.objkcbdangky, this.objLuotkham);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							this.chkDaThucHien.Visible = (this.chkDaThucHien.Checked = (this.objLuotkham.TrangthaiNgoaitru >= 1));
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
							this.cmdInTTDieuTri.Visible = (this.objLuotkham.TrangthaiNgoaitru >= 1);
							this.cmdInphieuhen.Visible = (this.objLuotkham.TrangthaiNgoaitru >= 1);
							this.txtbenhan.Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("BENH_AN", "0", false) == "1" && (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_ICD_BENH_AN_NGOAI_TRU", "ALL", false) == "ALL" || THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_ICD_BENH_AN_NGOAI_TRU", "ALL", false).Contains(Utility.DoTrim(this.txtMaBenhChinh.Text))));
							int num2 = this.radChuaKham.Checked ? 0 : 1;
							if (num2 == 0)
							{
								this.m_dtDanhsachbenhnhanthamkham.DefaultView.RowFilter = "1=1";
								this.m_dtDanhsachbenhnhanthamkham.DefaultView.RowFilter = "trang_thai=" + num2;
							}
							DataRow dataRow = (from p in globalVariables.gv_dtDmucNhanvien.AsEnumerable()
							where p[DmucNhanvien.Columns.UserName].Equals(this.objLuotkham.NguoiKetthuc)
							select p).FirstOrDefault<DataRow>();
							string text = this.objLuotkham.NguoiKetthuc;
							if (dataRow != null)
							{
								text = Utility.sDbnull(dataRow["ten_nhanvien"], "");
							}
							if (this.cmdNhapVien.Visible && this.objLuotkham.TrangthaiNoitru == 0 && this.txtHuongdieutri.myCode.ToUpper() == THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_MAHUONGDIEUTRI_NOITRU", false).ToUpper())
							{
								this.cmdNhapVien_Click(this.cmdNhapVien, new EventArgs());
							}
							THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Bệnh nhân có mã lần khám {0} và mã bệnh nhân {1} được kết thúc bởi {2}  ", this.objLuotkham.MaLuotkham, this.objLuotkham.IdBenhnhan, globalVariables.UserName), action.Update, "UI");
							this.cmdUnlock.Visible = (this.objLuotkham.TrangthaiNoitru == 0 && this.objLuotkham.Locked.ToString() == "1");
							this.cmdUnlock.Enabled = (this.cmdUnlock.Visible && (Utility.Coquyen("quyen_mokhoa_tatca") || this.objLuotkham.NguoiKetthuc == globalVariables.UserName));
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
						}
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá lưu thông tin ", "Thông báo lỗi", MessageBoxIcon.Hand);
					}
					this.ModifyCommmands();
					this.cmdNhapVien.Enabled = (this.objkcbdangky.TrangThai == 1);
					this.cmdHuyNhapVien.Enabled = (this.objLuotkham.TrangthaiNoitru >= 1);
					this.cmdNhapVien.Tag = ((this.objLuotkham.TrangthaiNoitru == 0) ? "0" : "1");
					this.cmdNhapVien.Text = ((this.objLuotkham.TrangthaiNoitru == 0) ? "Nhập viện" : "Cập nhật");
					Thread.Sleep(500);
					this.cmdSave.Enabled = true;
				}
			}
			catch (Exception ex)
			{
				this.log.Error(ex.ToString());
				this.cmdSave.Enabled = true;
			}
		}

		// Token: 0x06001A24 RID: 6692 RVA: 0x00331B64 File Offset: 0x0032FD64
		private void mnuDelVTTH_Click(object sender, EventArgs e)
		{
			if (this.IsValidDeleteSelectedVTTH())
			{
				this.PerformActionDeleteSelectedVTTH();
				this.ModifyCommmands();
			}
		}

		// Token: 0x06001A25 RID: 6693 RVA: 0x00331B8C File Offset: 0x0032FD8C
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

		// Token: 0x06001A26 RID: 6694 RVA: 0x00331BC0 File Offset: 0x0032FDC0
		private void cmdInphieuVT_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdVTTH))
			{
				int presID = Utility.Int32Dbnull(this.grdVTTH.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
				this.PrintPres(presID, "PHIẾU VẬT TƯ NGOÀI GÓI");
			}
		}

		// Token: 0x06001A27 RID: 6695 RVA: 0x00331C04 File Offset: 0x0032FE04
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

		// Token: 0x06001A28 RID: 6696 RVA: 0x00331C38 File Offset: 0x0032FE38
		private void cmdThemphieuVT_Click(object sender, EventArgs e)
		{
			if (this.CheckPatientSelected())
			{
				if (this.cmdThemphieuVT.Enabled)
				{
					if (Utility.Coquyen("quyen_suadonthuoc") || Utility.Int32Dbnull(this.objkcbdangky.IdBacsikham, -1) <= 0 || this.objkcbdangky.IdBacsikham == globalVariables.gv_intIDNhanvien)
					{
						this.ThemphieuVattu();
					}
					else
					{
						Utility.ShowMsg(string.Format("Bệnh nhân này đã được khám bởi Bác sĩ khác nên bạn không được phép thêm phiếu vật tư cho Bệnh nhân", new object[0]));
					}
				}
			}
		}

		// Token: 0x06001A29 RID: 6697 RVA: 0x00331CEC File Offset: 0x0032FEEC
		private void ThemphieuVattu()
		{
			try
			{
				frm_KCB_KE_DONTHUOC frm_KCB_KE_DONTHUOC = new frm_KCB_KE_DONTHUOC("VT");
				frm_KCB_KE_DONTHUOC.em_Action = action.Insert;
				frm_KCB_KE_DONTHUOC.objLuotkham = this.objLuotkham;
				frm_KCB_KE_DONTHUOC.KcbChandoanKetluan = this._KcbChandoanKetluan;
				frm_KCB_KE_DONTHUOC._MabenhChinh = this.txtMaBenhChinh.Text;
				frm_KCB_KE_DONTHUOC._Chandoan = this.txtChanDoan.Text;
				frm_KCB_KE_DONTHUOC.DtIcd = this.dt_ICD;
				frm_KCB_KE_DONTHUOC.dt_ICD_PHU = this.dt_ICD_PHU;
				frm_KCB_KE_DONTHUOC.id_kham = Utility.Int32Dbnull(this.txtExam_ID.Text);
				frm_KCB_KE_DONTHUOC.objPhieudieutriNoitru = null;
				frm_KCB_KE_DONTHUOC.txtPatientCode.Text = Utility.sDbnull(this.objLuotkham.MaLuotkham);
				frm_KCB_KE_DONTHUOC.txtPatientID.Text = Utility.sDbnull(this.objLuotkham.IdBenhnhan);
				frm_KCB_KE_DONTHUOC.txtPres_ID.Text = "-1";
				frm_KCB_KE_DONTHUOC.noitru = 0;
				frm_KCB_KE_DONTHUOC.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
				frm_KCB_KE_DONTHUOC.ShowDialog();
				if (!frm_KCB_KE_DONTHUOC.m_blnCancel)
				{
					this.txtMaBenhChinh.Text = frm_KCB_KE_DONTHUOC._MabenhChinh;
					this.txtChanDoan._Text = frm_KCB_KE_DONTHUOC._Chandoan;
					this.dt_ICD_PHU = frm_KCB_KE_DONTHUOC.dt_ICD_PHU;
					if (frm_KCB_KE_DONTHUOC.KcbChandoanKetluan != null)
					{
						this._KcbChandoanKetluan = frm_KCB_KE_DONTHUOC.KcbChandoanKetluan;
					}
					this.Laythongtinchidinhngoaitru();
					Utility.GotoNewRowJanus(this.grdVTTH, KcbDonthuoc.Columns.IdDonthuoc, Utility.sDbnull(frm_KCB_KE_DONTHUOC.txtPres_ID.Text));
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

		// Token: 0x06001A2A RID: 6698 RVA: 0x00331EDC File Offset: 0x003300DC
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
										frm_KCB_KE_DONTHUOC frm_KCB_KE_DONTHUOC = new frm_KCB_KE_DONTHUOC("VT");
										frm_KCB_KE_DONTHUOC.em_Action = action.Update;
										frm_KCB_KE_DONTHUOC.KcbChandoanKetluan = this._KcbChandoanKetluan;
										frm_KCB_KE_DONTHUOC._MabenhChinh = this.txtMaBenhChinh.Text;
										frm_KCB_KE_DONTHUOC._Chandoan = this.txtChanDoan.Text;
										frm_KCB_KE_DONTHUOC.DtIcd = this.dt_ICD;
										frm_KCB_KE_DONTHUOC.dt_ICD_PHU = this.dt_ICD_PHU;
										frm_KCB_KE_DONTHUOC.noitru = 0;
										frm_KCB_KE_DONTHUOC.objLuotkham = this.objLuotkham;
										frm_KCB_KE_DONTHUOC.id_kham = Utility.Int32Dbnull(this.txtExam_ID.Text);
										frm_KCB_KE_DONTHUOC.objPhieudieutriNoitru = null;
										frm_KCB_KE_DONTHUOC.txtPatientCode.Text = Utility.sDbnull(this.objLuotkham.MaLuotkham);
										frm_KCB_KE_DONTHUOC.txtPatientID.Text = Utility.sDbnull(this.objLuotkham.IdBenhnhan);
										frm_KCB_KE_DONTHUOC.txtPres_ID.Text = Utility.sDbnull(kcbDonthuoc.IdDonthuoc);
										frm_KCB_KE_DONTHUOC.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
										frm_KCB_KE_DONTHUOC.ShowDialog();
										if (!frm_KCB_KE_DONTHUOC.m_blnCancel)
										{
											this.txtMaBenhChinh.Text = frm_KCB_KE_DONTHUOC._MabenhChinh;
											this.txtChanDoan._Text = frm_KCB_KE_DONTHUOC._Chandoan;
											this.dt_ICD_PHU = frm_KCB_KE_DONTHUOC.dt_ICD_PHU;
											if (frm_KCB_KE_DONTHUOC.KcbChandoanKetluan != null)
											{
												this._KcbChandoanKetluan = frm_KCB_KE_DONTHUOC.KcbChandoanKetluan;
											}
											this.Laythongtinchidinhngoaitru();
											Utility.GotoNewRowJanus(this.grdVTTH, KcbDonthuocChitiet.Columns.IdDonthuoc, Utility.sDbnull(frm_KCB_KE_DONTHUOC.txtPres_ID.Text));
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

		// Token: 0x06001A2B RID: 6699 RVA: 0x003321BC File Offset: 0x003303BC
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

		// Token: 0x06001A2C RID: 6700 RVA: 0x003323C4 File Offset: 0x003305C4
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

		// Token: 0x06001A2D RID: 6701 RVA: 0x003324B0 File Offset: 0x003306B0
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

		// Token: 0x06001A2E RID: 6702 RVA: 0x003325DC File Offset: 0x003307DC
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

		// Token: 0x06001A2F RID: 6703 RVA: 0x00332898 File Offset: 0x00330A98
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

		// Token: 0x06001A30 RID: 6704 RVA: 0x00332BF8 File Offset: 0x00330DF8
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
				Utility.ShowMsg(ex.Message + "-->Bạn nên dùng chức năng xóa thuốc bằng cách chọn thuốc và sử dụng nút xóa thuốc");
			}
		}

		// Token: 0x06001A31 RID: 6705 RVA: 0x00332CF0 File Offset: 0x00330EF0
		private void frm_KCB_THAMKHAM_FormClosed(object sender, FormClosedEventArgs e)
		{
			this.m_blnCancel = false;
		}

		// Token: 0x06001A32 RID: 6706 RVA: 0x00332CFA File Offset: 0x00330EFA
		private void txtNhanxet_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001A33 RID: 6707 RVA: 0x00332D00 File Offset: 0x00330F00
		private void txtChieucao_Leave(object sender, EventArgs e)
		{
			if (Utility.DecimaltoDbnull(this.txtChieucao.Text, 0) > 0m && Utility.DecimaltoDbnull(this.txtChieucao.Text, 0) > 0m)
			{
				this.txtibm.Text = Utility.sDbnull((Utility.DecimaltoDbnull(this.txtCannang.Text, 0) / (Utility.DecimaltoDbnull(this.txtChieucao.Text, 0) / 100m * (Utility.DecimaltoDbnull(this.txtChieucao.Text, 0) / 100m))).ToString("N"));
			}
		}

		// Token: 0x06001A34 RID: 6708 RVA: 0x00332DE4 File Offset: 0x00330FE4
		private void txtCannang_Leave(object sender, EventArgs e)
		{
			if (Utility.DecimaltoDbnull(this.txtChieucao.Text, 0) > 0m && Utility.DecimaltoDbnull(this.txtChieucao.Text, 0) > 0m)
			{
				this.txtibm.Text = Utility.sDbnull((Utility.DecimaltoDbnull(this.txtCannang.Text, 0) / (Utility.DecimaltoDbnull(this.txtChieucao.Text, 0) / 100m * (Utility.DecimaltoDbnull(this.txtChieucao.Text, 0) / 100m))).ToString("N"));
			}
		}

		// Token: 0x06001A35 RID: 6709 RVA: 0x00332EC8 File Offset: 0x003310C8
		private void cmdphieupttt_Click(object sender, EventArgs e)
		{
			long num = Utility.Int64Dbnull(this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value);
			if (num > 0L)
			{
				FrmPhauThuatThuThuat frmPhauThuatThuThuat = new FrmPhauThuatThuThuat(num);
				frmPhauThuatThuThuat.ShowDialog();
			}
		}

		// Token: 0x06001A36 RID: 6710 RVA: 0x00332F17 File Offset: 0x00331117
		private void cmdgiaychapnhanpttt_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001A37 RID: 6711 RVA: 0x00332F1C File Offset: 0x0033111C
		private void txtbenhan__OnSelectionChanged()
		{
			string text = Utility.sDbnull(this.txtbenhan.MyID, "");
			if (text != null)
			{
				if (!(text == "BAT"))
				{
					if (text == "SPK")
					{
						this.BenhAnSanKhoa();
					}
				}
				else
				{
					this.BenhAnThuong();
				}
			}
		}

		// Token: 0x06001A38 RID: 6712 RVA: 0x00332F74 File Offset: 0x00331174
		private void cmdbenhan_Click(object sender, EventArgs e)
		{
			string text = Utility.sDbnull(this.txtbenhan.MyID, "");
			if (text != null)
			{
				if (!(text == "BAT"))
				{
					if (text == "SPK")
					{
						this.BenhAnSanKhoa();
					}
				}
				else
				{
					this.BenhAnThuong();
				}
			}
		}

		// Token: 0x06001A39 RID: 6713 RVA: 0x00332FCC File Offset: 0x003311CC
		private void cmdHuyChuyenCan_Click(object sender, EventArgs e)
		{
			int num = Utility.Int32Dbnull(this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
			if (num > 0)
			{
				new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrangThai).EqualTo(0).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).And(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(0).Execute();
			}
			this.ModifyCommmands();
		}

		// Token: 0x040029DA RID: 10714
		private readonly string Args = "ALL";

		// Token: 0x040029DB RID: 10715
		private readonly string FileName = string.Format("{0}/{1}", Application.StartupPath, "SplitterDistanceThamKham.txt");

		// Token: 0x040029DC RID: 10716
		public bool m_blnCancel = true;

		// Token: 0x040029DD RID: 10717
		private readonly MoneyByLetter MoneyByLetter = new MoneyByLetter();

		// Token: 0x040029DE RID: 10718
		private readonly KCB_CHIDINH_CANLAMSANG _KCB_CHIDINH_CANLAMSANG = new KCB_CHIDINH_CANLAMSANG();

		// Token: 0x040029DF RID: 10719
		private readonly KCB_KEDONTHUOC _KCB_KEDONTHUOC = new KCB_KEDONTHUOC();

		// Token: 0x040029E0 RID: 10720
		private readonly KCB_THAMKHAM _KCB_THAMKHAM = new KCB_THAMKHAM();

		// Token: 0x040029E1 RID: 10721
		private readonly Logger log;

		// Token: 0x040029E2 RID: 10722
		private readonly List<string> lstKQCochitietColumns = new List<string>
		{
			"ten_chitietdichvu",
			"Ket_qua",
			"bt_nam",
			"bt_nu"
		};

		// Token: 0x040029E3 RID: 10723
		private readonly List<string> lstKQKhongchitietColumns = new List<string>
		{
			"Ket_qua",
			"bt_nam",
			"bt_nu"
		};

		// Token: 0x040029E4 RID: 10724
		private readonly List<string> lstResultColumns = new List<string>
		{
			"ten_chitietdichvu",
			"ketqua_cls",
			"binhthuong_nam",
			"binhthuong_nu"
		};

		// Token: 0x040029E5 RID: 10725
		private readonly AutoCompleteStringCollection _namesCollection = new AutoCompleteStringCollection();

		// Token: 0x040029E6 RID: 10726
		private readonly AutoCompleteStringCollection _namesCollectionBenhChinh = new AutoCompleteStringCollection();

		// Token: 0x040029E7 RID: 10727
		private readonly AutoCompleteStringCollection namesCollectionBenhPhu = new AutoCompleteStringCollection();

		// Token: 0x040029E8 RID: 10728
		private readonly AutoCompleteStringCollection namesCollectionKetLuan = new AutoCompleteStringCollection();

		// Token: 0x040029E9 RID: 10729
		private readonly AutoCompleteStringCollection namesCollection_m_strMaLuotkham = new AutoCompleteStringCollection();

		// Token: 0x040029EA RID: 10730
		private readonly string strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\DefaultPrinter_PhieuHoaSinh.txt";

		// Token: 0x040029EB RID: 10731
		private int Distance = 488;

		// Token: 0x040029EC RID: 10732
		private string TEN_BENHPHU = "";

		// Token: 0x040029ED RID: 10733
		private DMUC_CHUNG _DMUC_CHUNG = new DMUC_CHUNG();

		// Token: 0x040029EE RID: 10734
		private KcbChandoanKetluan _KcbChandoanKetluan;

		// Token: 0x040029EF RID: 10735
		private bool _buttonClick;

		// Token: 0x040029F0 RID: 10736
		private DataSet ds = new DataSet();

		// Token: 0x040029F1 RID: 10737
		private DataTable dt_ICD = new DataTable();

		// Token: 0x040029F2 RID: 10738
		private DataTable dt_ICD_PHU = new DataTable();

		// Token: 0x040029F3 RID: 10739
		private bool hasLoaded;

		// Token: 0x040029F4 RID: 10740
		private bool hasMorethanOne = true;

		// Token: 0x040029F5 RID: 10741
		private bool isLike = true;

		// Token: 0x040029F6 RID: 10742
		private bool isNhapVien = false;

		// Token: 0x040029F7 RID: 10743
		private bool isRoom;

		// Token: 0x040029F8 RID: 10744
		private List<string> lstVisibleColumns = new List<string>();

		// Token: 0x040029F9 RID: 10745
		private DataTable m_dtAssignDetail;

		// Token: 0x040029FA RID: 10746
		private DataTable m_dtDanhsachbenhnhanthamkham = new DataTable();

		// Token: 0x040029FB RID: 10747
		private DataTable m_dtDoctorAssign;

		// Token: 0x040029FC RID: 10748
		private DataTable m_dtDonthuocChitiet_View = new DataTable();

		// Token: 0x040029FD RID: 10749
		private DataTable m_dtKhoaNoiTru = new DataTable();

		// Token: 0x040029FE RID: 10750
		private DataTable m_dtBenhAn = new DataTable();

		// Token: 0x040029FF RID: 10751
		private DataTable m_dtPresDetail = new DataTable();

		// Token: 0x04002A00 RID: 10752
		private DataTable m_dtReport = new DataTable();

		// Token: 0x04002A01 RID: 10753
		private DataTable m_dtVTTH = new DataTable();

		// Token: 0x04002A02 RID: 10754
		private DataTable m_dtVTTHChitiet_View = new DataTable();

		// Token: 0x04002A03 RID: 10755
		private DataTable m_hdt = new DataTable();

		// Token: 0x04002A04 RID: 10756
		private DataTable m_kl;

		// Token: 0x04002A05 RID: 10757
		private string m_strDefaultLazerPrinterName = "";

		// Token: 0x04002A06 RID: 10758
		private bool status = false;

		// Token: 0x04002A07 RID: 10759
		private string m_strMaLuotkham = "";

		// Token: 0x04002A08 RID: 10760
		public KcbDanhsachBenhnhan objBenhnhan = null;

		// Token: 0x04002A09 RID: 10761
		public KcbLuotkham objLuotkham = null;

		// Token: 0x04002A0A RID: 10762
		private frm_DanhSachKham objSoKham;

		// Token: 0x04002A0B RID: 10763
		private KcbDangkyKcb objkcbdangky;

		// Token: 0x04002A0C RID: 10764
		private GridEXRow row_Selected;

		// Token: 0x04002A0D RID: 10765
		private bool trieuchung;

		// Token: 0x04002A0E RID: 10766
		public string ma_luotkham = "";

		// Token: 0x04002A0F RID: 10767
		private string kieukham = "ALL";

		// Token: 0x04002A10 RID: 10768
		private int i = 0;

		// Token: 0x04002A11 RID: 10769
		private DataTable m_dtReportAssignInfo;
	}
}
