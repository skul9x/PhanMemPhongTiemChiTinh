using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using MaskedTextBox;
using Microsoft.VisualBasic;
using SubSonic;
using SubSonic.Sugar;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UCs;
using VNS.HIS.UI.Baocao;
using VNS.HIS.UI.Classess;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000AA RID: 170
	public partial class frm_Themmoi_Phieunhapkho : Form
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000DB0 RID: 3504 RVA: 0x001B2308 File Offset: 0x001B0508
		// (remove) Token: 0x06000DB1 RID: 3505 RVA: 0x001B2344 File Offset: 0x001B0544
		public event frm_Themmoi_Phieunhapkho.OnActionSuccess _OnActionSuccess;

		// Token: 0x06000DB2 RID: 3506 RVA: 0x001B2380 File Offset: 0x001B0580
		public frm_Themmoi_Phieunhapkho()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			if (PropertyLib._NhapkhoProperties.autosaveAfter > 0)
			{
				this._worker = new BackgroundWorker();
				this._worker.DoWork += this._worker_DoWork;
				if (!this._worker.IsBusy)
				{
					this._worker.RunWorkerAsync();
				}
			}
			this.txtDrugName._OnGridSelectionChanged += this.txtdrug__OnGridSelectionChanged;
			this.txtDrugName._OnChangedView += this.txtdrug__OnChangedView;
			this.dtNgayHetHan.Value = (this.dtNgayNhap.Value = globalVariables.SysDate);
			this.InitEvents();
			this.CauHinh();
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x001B2534 File Offset: 0x001B0734
		private void _worker_DoWork(object sender, DoWorkEventArgs e)
		{
			while (this.isActive)
			{
				Thread.Sleep(PropertyLib._NhapkhoProperties.autosaveAfter * 1000);
				this._Autosave = true;
				if (this.IsValidNhapKho_Auto())
				{
					this.AutoSave();
				}
			}
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x001B2584 File Offset: 0x001B0784
		private void InitEvents()
		{
			this.txtChietkhau.TextChanged += this.txtChietkhau_TextChanged;
			this.nmrThangDu.ValueChanged += this.nmrThangDu_ValueChanged;
			this.txtTongTien.KeyDown += this.txtTongTien_KeyDown;
			base.FormClosing += this.frm_Themmoi_Phieunhapkho_FormClosing;
			this.txtSoluong.TextChanged += this.txtSoluong_TextChanged;
			this.txtTongTien.TextChanged += this.txtTongTien_TextChanged;
			this.txtTongTien.KeyPress += this.txtTongTien_KeyPress;
			this.txtVAT.TextChanged += this.txtVAT_TextChanged;
			this.txtSoHoaDon.TextChanged += this.txtSoHoaDon_TextChanged;
			this.cmdXoaThongTin.Click += this.cmdXoaThongTin_Click;
			this.cmdInPhieuNhap.Click += this.cmdInPhieuNhap_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			this.txtDrug_ID.TextChanged += this.txtDrug_ID_TextChanged;
			this.grdPhieuNhapChiTiet.CellUpdated += this.grdPhieuNhapChiTiet_CellUpdated;
			this.grdPhieuNhapChiTiet.UpdatingCell += this.grdPhieuNhapChiTiet_UpdatingCell;
			this.cmdAddDetail.Click += this.cmdAddDetail_Click;
			this.cmdHuyThongTin.Click += this.cmdHuyThongTin_Click;
			this.txtThanhTien.TextChanged += this.txtThanhTien_TextChanged;
			this.txtThanhTien.KeyPress += this.txtThanhTien_KeyPress;
			this.nmrThangDu.Click += this.nmrThangDu_Click;
			base.Load += this.frm_Themmoi_Phieunhapkho_Load;
			base.KeyDown += this.frm_Themmoi_Phieunhapkho_KeyDown;
			this.cmdCauHinh.Click += this.cmdCauHinh_Click;
			this.cmdThemPhieuNhap.Click += this.cmdThemPhieuNhap_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			this.chkCloseAfterSaving.CheckedChanged += this.chkCloseAfterSaving_CheckedChanged;
			this.txtDrugName._OnEnterMe += this.txtDrugName__OnEnterMe;
			this.grdPhieuNhapChiTiet.EditingCell += this.grdPhieuNhapChiTiet_EditingCell;
			this.grdPhieuNhapChiTiet.CurrentCellChanged += this.grdPhieuNhapChiTiet_CurrentCellChanged;
			this.txtLyDoNhap._OnShowData += this.txtLyDoNhap__OnShowData;
			this.txtNhacungcap._OnShowData += this.txtNhacungcap__OnShowData;
			this.txtNguoiGiao._OnShowData += this.txtNguoiGiao__OnShowData;
			this.txtNguoinhan._OnShowData += this.txtNguoinhan__OnShowData;
			this.txtDongia._OnTextChanged += this.txtDongia__OnTextChanged;
			this.txtGiaban._OnTextChanged += this.txtGiaban__OnTextChanged;
			this.txtKhonhap._OnEnterMe += this.txtKhonhap__OnEnterMe;
			this.txtsoDK._OnShowData += this.txtsoDK__OnShowData;
			this.txtsoQDthau._OnShowData += this.txtsoQDthau__OnShowData;
			this.cmdNewDrug.Click += this.cmdNewDrug_Click;
			this.cmdNewStock.Click += this.cmdNewStock_Click;
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x001B2944 File Offset: 0x001B0B44
		private void cmdNewStock_Click(object sender, EventArgs e)
		{
			frm_DanhmucKhothuoc frm_DanhmucKhothuoc = new frm_DanhmucKhothuoc(this.KIEU_THUOC_VT);
			frm_DanhmucKhothuoc.AutoNew = true;
			frm_DanhmucKhothuoc.ShowDialog();
			if (!frm_DanhmucKhothuoc.m_blnCancel)
			{
				this.InitStocks();
			}
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x001B2980 File Offset: 0x001B0B80
		private void cmdNewDrug_Click(object sender, EventArgs e)
		{
			frm_qhe_doituong_thuoc_coban frm_qhe_doituong_thuoc_coban = new frm_qhe_doituong_thuoc_coban(this.KIEU_THUOC_VT);
			frm_qhe_doituong_thuoc_coban.AutoNew = true;
			frm_qhe_doituong_thuoc_coban.ShowDialog();
			if (!frm_qhe_doituong_thuoc_coban.m_blnCancel)
			{
				this.LoadAuCompleteThuoc();
			}
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x001B29BB File Offset: 0x001B0BBB
		private void txtsoQDthau__OnShowData()
		{
			dmucchunghelper.ShowMe(this.txtsoQDthau);
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x001B29CA File Offset: 0x001B0BCA
		private void txtsoDK__OnShowData()
		{
			dmucchunghelper.ShowMe(this.txtsoDK);
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x001B29D9 File Offset: 0x001B0BD9
		private void txtKhonhap__OnEnterMe()
		{
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x001B29DC File Offset: 0x001B0BDC
		private void txtGiaban__OnTextChanged(string text)
		{
			if (this._bhytGiabhytBangGiaban)
			{
				this.txtGiaBHYT.Text = this.txtGiaban.Text;
			}
			else
			{
				this.txtGiaBHYT.Text = this.txtDongia.Text;
			}
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x001B2A28 File Offset: 0x001B0C28
		private void txtDongia__OnTextChanged(string text)
		{
			if (this._phuongphapTinhgiaban == "0")
			{
				this.nmrThangDu.Value = this.TinhThangDutheoQuyetDinhBYT(Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtDongia.Text, 0), 0));
			}
			else
			{
				this.nmrThangDu.Value = 0m;
			}
			this.TinhGiaBan();
			this.ThanhTien();
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x001B2AB1 File Offset: 0x001B0CB1
		private void frm_Themmoi_Phieunhapkho_FormClosing(object sender, FormClosingEventArgs e)
		{
			this.isActive = false;
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x001B2ABB File Offset: 0x001B0CBB
		private void txtNguoinhan__OnShowData()
		{
			dmucchunghelper.ShowMe(this.txtNguoinhan);
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x001B2ACA File Offset: 0x001B0CCA
		private void txtNguoiGiao__OnShowData()
		{
			dmucchunghelper.ShowMe(this.txtNguoiGiao);
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x001B2AD9 File Offset: 0x001B0CD9
		private void txtNhacungcap__OnShowData()
		{
			dmucchunghelper.ShowMe(this.txtNhacungcap);
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x001B2AE8 File Offset: 0x001B0CE8
		private void txtLyDoNhap__OnShowData()
		{
			dmucchunghelper.ShowMe(this.txtLyDoNhap);
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x001B2AF8 File Offset: 0x001B0CF8
		private void grdPhieuNhapChiTiet_EditingCell(object sender, EditingCellEventArgs e)
		{
			if (this.grdPhieuNhapChiTiet.CurrentColumn != null)
			{
				this.grdPhieuNhapChiTiet.CurrentColumn.InputMask = "";
			}
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x001B2B2E File Offset: 0x001B0D2E
		private void grdPhieuNhapChiTiet_CurrentCellChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x001B2B34 File Offset: 0x001B0D34
		private void txtDrugName__OnEnterMe()
		{
			int num = Utility.Int32Dbnull(this.txtDrugName.MyID, -1);
			this.txtDrug_ID.Text = num.ToString();
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x001B2B6C File Offset: 0x001B0D6C
		private void chkCloseAfterSaving_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._NhapkhoProperties.Themmoilientuc = !this.chkCloseAfterSaving.Checked;
			PropertyLib.SaveProperty(PropertyLib._NhapkhoProperties);
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x001B2B94 File Offset: 0x001B0D94
		private void CauHinh()
		{
			this.nmrThangDu.Enabled = (this._phuongphapTinhgiaban == "0");
			this.chkCloseAfterSaving.Checked = !PropertyLib._NhapkhoProperties.Themmoilientuc;
			if (this._phuongphapTinhgiaban != "0")
			{
				this.nmrThangDu.Value = 0m;
			}
			this.txtGiaban.Enabled = this._chophepNhapgiaban;
			this.txtGiaban.BackColor = (this._chophepNhapgiaban ? this.txtSoluong.BackColor : this.txtThanhTien.BackColor);
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x001B2C40 File Offset: 0x001B0E40
		private void txtTongTien_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.txtDrugName.Focus();
			}
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x001B2C6B File Offset: 0x001B0E6B
		private void nmrThangDu_ValueChanged(object sender, EventArgs e)
		{
			this.TinhGiaBan();
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x001B2C75 File Offset: 0x001B0E75
		private void txtChietkhau_TextChanged(object sender, EventArgs e)
		{
			this.ThanhTien();
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x001B2C7F File Offset: 0x001B0E7F
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x001B2C89 File Offset: 0x001B0E89
		private void frm_Themmoi_Phieunhapkho_Load(object sender, EventArgs e)
		{
			this.LoadData();
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x001B2C94 File Offset: 0x001B0E94
		private void InitStocks()
		{
			this.m_dtDataKhoNhap = ((this.KIEU_THUOC_VT == "THUOC") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN());
			this.txtKhonhap.Init(this.m_dtDataKhoNhap, new List<string>
			{
				TDmucKho.Columns.IdKho,
				TDmucKho.Columns.MaKho,
				TDmucKho.Columns.TenKho
			});
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x001B2D04 File Offset: 0x001B0F04
		private void LoadData()
		{
			try
			{
				this._phuongphapTinhgiaban = THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NHAPKHO_PHUONGPHAP_TINHGIABAN", "1", false);
				this._phantramSovoigianhap = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NHAPKHO_PHANTRAM_SOVOIGIANHAP", "0", false), 0);
				this._chophepNhapgiaban = (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NHAPKHO_CHOPHEP_NHAPGIABAN", "1", false) == "1");
				this.lblChietkhau.Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NHAPKHO_HIENTHI_CHIETKHAUCHITIET", "0", false) == "1");
				this.txtChietkhau.Visible = this.lblChietkhau.Visible;
				this.txtPhuthuDT.TabStop = (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NHAPKHO_TABSTOP_PHUTHU", "0", false) == "1");
				this.txtPhuthuTT.TabStop = this.txtPhuthuDT.TabStop;
				this.lblTongtien.Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NHAPKHO_KIEMTRATONGTIEN", "0", false) == "1");
				this.txtTongHoaDon.Visible = this.lblTongtien.Visible;
				DataTable dtData = THU_VIEN_CHUNG.LayDulieuDanhmucChung(new List<string>
				{
					this.txtNhacungcap.LOAI_DANHMUC,
					this.txtNguoiGiao.LOAI_DANHMUC,
					this.txtLyDoNhap.LOAI_DANHMUC
				}, true);
				this.txtNhacungcap.Init();
				this.txtNguoiGiao.Init(dtData);
				this.txtNguoinhan.Init();
				this.txtsoDK.Init();
				this.txtsoQDthau.Init();
				this.txtLyDoNhap.Init(dtData);
				this.songaycanhbao = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NHAPKHO_KHOANGTHOIGIAN_CANHBAONGAYHETHAN", "10", false), 10);
				this.lblSTTThau.Enabled = (this.lblQDthau.Enabled = (this.txtsoDK.Enabled = (this.txtsoQDthau.Enabled = (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NHAPKHO_BATNHAPTHONGTIN_QDTHAU", "0", false) == "1"))));
				if (!this.txtsoDK.Enabled)
				{
					this.lblSTTThau.ForeColor = (this.lblQDthau.ForeColor = this.lblThangdu.ForeColor);
				}
				this.InitStocks();
				this.txtNhanvien.Init(CommonLoadDuoc.LAYTHONGTIN_NHANVIEN(), new List<string>
				{
					DmucNhanvien.Columns.IdNhanvien,
					DmucNhanvien.Columns.MaNhanvien,
					DmucNhanvien.Columns.TenNhanvien
				});
				if (globalVariables.gv_intIDNhanvien <= 0)
				{
					this.txtNhanvien.SetId(-1);
				}
				else
				{
					this.txtNhanvien.SetId(globalVariables.gv_intIDNhanvien);
				}
				bool flag = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KEDONTHUOC_SUDUNGLUOI", "0", true), 0) == 1;
				if (!flag)
				{
					flag = PropertyLib._AppProperties.GridView;
				}
				this.txtDrugName.GridView = flag;
				this.LoadAuCompleteThuoc();
				this.getData();
				this.SetStatusControl();
				this.ModifyCommand();
				this.CauHinh();
				this.ConfigBHYT();
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x001B307C File Offset: 0x001B127C
		private void ConfigBHYT()
		{
			this._bhytCanhbaoGiamoikhacgiacu = (Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_CANHBAO_GIAMOIKHACGIACU", "0", true), 0) == 1);
			this._bhytGiabhytBangGiaban = (Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_GIABHYT_BANG_GIABAN", "0", true), 0) == 1);
			this._bhytChophepnhapgia = (Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_CHOPHEPNHAPGIA", "0", true), 0) == 1);
			this._bhytLuachonApdung = (Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_LUACHON_APDUNG", "0", true), 0) == 1);
			this._bhytChophepnhapgiaphuthu = (Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_CHOPHEPNHAPGIAPHUTHU", "0", true), 0) == 1);
			this._bhytHienthigia = (Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_HIENTHIGIA", "0", true), 0) == 1);
			this._nhapkhothuocChophepNhapchietkhau = (Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("NHAPKHOTHUOC_CHOPHEP_NHAPCHIETKHAU", "0", true), 0) == 1);
			this.txtGiaBHYT.Visible = this._bhytLuachonApdung;
			this.txtGiaBHYT_cu.Visible = this._bhytLuachonApdung;
			this.txtPhuthuDT.Visible = this._bhytLuachonApdung;
			this.txtPhuthuTT.Visible = this._bhytLuachonApdung;
			this.lblPhuthuDt.Visible = this._bhytLuachonApdung;
			this.lblPhuthuTT.Visible = this._bhytLuachonApdung;
			this.lblBHYTcu.Visible = this._bhytLuachonApdung;
			if (this._bhytLuachonApdung)
			{
				this.txtGiaBHYT.Visible = this._bhytHienthigia;
				this.txtGiaBHYT_cu.Visible = this._bhytHienthigia;
				this.txtPhuthuDT.Visible = this._bhytHienthigia;
				this.txtPhuthuTT.Visible = this._bhytHienthigia;
				this.lblPhuthuDt.Visible = this._bhytHienthigia;
				this.lblPhuthuTT.Visible = this._bhytHienthigia;
				this.lblBHYTcu.Visible = this._bhytHienthigia;
				this.txtGiaBHYT.Enabled = this._bhytChophepnhapgia;
				this.txtGiaBHYT.BackColor = (this._bhytChophepnhapgia ? this.txtSoluong.BackColor : this.txtThanhTien.BackColor);
				this.txtPhuthuDT.Enabled = this._bhytChophepnhapgiaphuthu;
				this.txtPhuthuDT.BackColor = (this._bhytChophepnhapgiaphuthu ? this.txtSoluong.BackColor : this.txtThanhTien.BackColor);
				this.txtPhuthuTT.Enabled = this._bhytChophepnhapgiaphuthu;
				this.txtPhuthuTT.BackColor = (this._bhytChophepnhapgiaphuthu ? this.txtSoluong.BackColor : this.txtThanhTien.BackColor);
			}
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x001B3350 File Offset: 0x001B1550
		private void ClearControlPhieu()
		{
			foreach (object obj in this.grpControl.Controls)
			{
				Control control = (Control)obj;
				if (control is EditBox)
				{
					((EditBox)control).Clear();
				}
			}
			this.txtNhanvien.SetCode("-1");
			this.txtNhacungcap.SetCode("-1");
			this.txtTongHoaDon.Clear();
			this.dtNgayNhap.Value = globalVariables.SysDate;
			this.txtSoHoaDon.Focus();
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x001B3420 File Offset: 0x001B1620
		private void getData()
		{
			if (this.em_Action == action.Update)
			{
				TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text));
				if (tphieuNhapxuatthuoc != null)
				{
					this.txtSoHoaDon.Text = Utility.sDbnull(tphieuNhapxuatthuoc.SoHoadon);
					this.dtNgayNhap.Value = tphieuNhapxuatthuoc.NgayHoadon;
					this.txtMaPhieu.Text = Utility.sDbnull(tphieuNhapxuatthuoc.MaPhieu);
					this.txtLyDoNhap._Text = Utility.sDbnull(tphieuNhapxuatthuoc.MotaThem);
					this.txtNguoiGiao._Text = Utility.sDbnull(tphieuNhapxuatthuoc.NguoiGiao);
					this.txtNguoinhan._Text = Utility.sDbnull(tphieuNhapxuatthuoc.NguoiNhan);
					this.dtNgayNhap.Value = Convert.ToDateTime(tphieuNhapxuatthuoc.NgayHoadon);
					this.txtTongTien.Text = Utility.sDbnull(tphieuNhapxuatthuoc.TongTien);
					this.txtKhonhap.SetId(tphieuNhapxuatthuoc.IdKhonhap);
					this.txtNo.Text = tphieuNhapxuatthuoc.TkNo;
					this.txtCo.Text = tphieuNhapxuatthuoc.TkCo;
					this.txtSoCTkemtheo.Text = tphieuNhapxuatthuoc.SoChungtuKemtheo;
					this.chkPhieuvay.Checked = Utility.Byte2Bool(tphieuNhapxuatthuoc.PhieuVay);
					this.txtNhacungcap.SetCode(tphieuNhapxuatthuoc.MaNhacungcap);
					this.txtNhanvien.SetId(tphieuNhapxuatthuoc.IdNhanvien);
					this.m_dtDataPhieuChiTiet = new THUOC_NHAPKHO().LaythongtinChitietPhieunhapKho(new int?(Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text)));
					Utility.SetDataSourceForDataGridEx(this.grdPhieuNhapChiTiet, this.m_dtDataPhieuChiTiet, false, true, "1=1", "");
				}
			}
			if (this.em_Action == action.Insert)
			{
				this.m_dtDataPhieuChiTiet = new THUOC_NHAPKHO().LaythongtinChitietPhieunhapKho(new int?(-100));
				Utility.SetDataSourceForDataGridEx(this.grdPhieuNhapChiTiet, this.m_dtDataPhieuChiTiet, false, true, "1=1", "");
			}
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x001B3635 File Offset: 0x001B1835
		private void LoadAuCompleteThuoc()
		{
			this.txtDrugName.dtData = CommonLoadDuoc.LayThongTinThuoc(this.KIEU_THUOC_VT);
			this.txtDrugName.ChangeDataSource();
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x001B365A File Offset: 0x001B185A
		private void txtdrug__OnGridSelectionChanged(string ID, int id_thuockho, string _name, string Dongia, string phuthu, int tutuc)
		{
			this.id_thuockho = id_thuockho;
			this._allowDrugChanged = false;
			this.txtDrug_ID.Text = ID;
			this.txtGiaban.Text = Dongia;
			this.txtPhuthuDT.Text = phuthu;
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x001B3694 File Offset: 0x001B1894
		private void txtdrug__OnChangedView(bool gridview)
		{
			PropertyLib._AppProperties.GridView = gridview;
			PropertyLib.SaveProperty(PropertyLib._AppProperties);
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x001B36B0 File Offset: 0x001B18B0
		private void frm_Themmoi_Phieunhapkho_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F11)
			{
				Utility.ShowMsg(base.ActiveControl.Name);
			}
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdInPhieuNhap.PerformClick();
			}
			if (e.KeyCode == Keys.F2)
			{
				this.txtDrugName.Focus();
				this.txtDrugName.SelectAll();
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.A && e.Control)
			{
				this.cmdAddDetail.PerformClick();
			}
			if (e.KeyCode == Keys.S && e.Control)
			{
				this.cmdSave.PerformClick();
			}
			if (e.KeyCode == Keys.F1 && e.Control)
			{
				this.ConfigBHYT();
			}
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x001B37D4 File Offset: 0x001B19D4
		private void txtDrug_ID_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (Utility.Int32Dbnull(this.txtDrug_ID.Text, -1) > 0)
				{
					this.objThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(Utility.Int32Dbnull(this.txtDrug_ID.Text));
					if (this.objThuoc != null)
					{
						this.txtsoDK.Text = this.objThuoc.SoDangky;
						this.txtsoQDthau.Text = string.Format("{0};{1};{2}", Utility.sDbnull(this.objThuoc.QD31, ""), Utility.sDbnull(this.objThuoc.LoaiThau), Utility.sDbnull(this.objThuoc.NhomThau));
						DmucChung dmucChung = THU_VIEN_CHUNG.LaydoituongDmucChung("DONVITINH", Utility.sDbnull(this.objThuoc.MaDonvitinh));
						if (dmucChung != null)
						{
							this.txtDonViTinh.Text = Utility.sDbnull(dmucChung.Ten);
							this.txtMaDonvitinh.Text = Utility.sDbnull(dmucChung.Ma);
						}
						this.txtDongia.Text = Utility.sDbnull(this.objThuoc.DonGia, "0");
						QheDoituongThuoc qheDoituongThuoc = new Select().From(QheDoituongThuoc.Schema).Where(QheDoituongThuoc.Columns.IdThuoc).IsEqualTo(this.objThuoc.IdThuoc).And(QheDoituongThuoc.Columns.IdLoaidoituongKcb).IsEqualTo(0).ExecuteSingle<QheDoituongThuoc>();
						if (qheDoituongThuoc != null)
						{
							if (!this._bhytGiabhytBangGiaban)
							{
								this.txtGiaBHYT.Text = qheDoituongThuoc.DonGia.ToString();
							}
							this.txtGiaBHYT_cu.Text = qheDoituongThuoc.DonGia.ToString();
							this.txtPhuthuDT.Text = Utility.DecimaltoDbnull(qheDoituongThuoc.PhuthuDungtuyen, 0).ToString();
							this.txtPhuthuTT.Text = Utility.DecimaltoDbnull(qheDoituongThuoc.PhuthuTraituyen, 0).ToString();
						}
						else
						{
							DataRow[] array = this.m_dtDataPhieuChiTiet.Select(TPhieuNhapxuatthuocChitiet.Columns.IdThuoc + "=" + this.txtDrug_ID.Text);
							if (array.Length > 0)
							{
								this.txtGiaBHYT.Text = Utility.DecimaltoDbnull(array[0][TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt], 0).ToString();
								this.txtGiaBHYT_cu.Text = Utility.DecimaltoDbnull(array[0][TPhieuNhapxuatthuocChitiet.Columns.GiaBhytCu], 0).ToString();
								this.txtPhuthuDT.Text = Utility.DecimaltoDbnull(array[0][TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuDungtuyen], 0).ToString();
								this.txtPhuthuTT.Text = Utility.DecimaltoDbnull(array[0][TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuTraituyen], 0).ToString();
							}
							else
							{
								this.txtGiaBHYT_cu.Text = this.objThuoc.GiaBhyt.ToString();
								this.txtPhuthuDT.Text = this.objThuoc.PhuthuDungtuyen.ToString();
								this.txtPhuthuTT.Text = this.objThuoc.PhuthuTraituyen.ToString();
							}
						}
						this.txtGiaBHYT.BackColor = (this._bhytChophepnhapgia ? this.txtSoluong.BackColor : this.txtThanhTien.BackColor);
						this.txtPhuthuDT.BackColor = (this._bhytChophepnhapgiaphuthu ? this.txtSoluong.BackColor : this.txtThanhTien.BackColor);
						this.txtPhuthuTT.BackColor = (this._bhytChophepnhapgiaphuthu ? this.txtSoluong.BackColor : this.txtThanhTien.BackColor);
					}
					else
					{
						this.txtDongia.Clear();
						this.txtsoDK.Clear();
						this.txtsoQDthau.Clear();
					}
				}
				else
				{
					this.txtsoDK.Clear();
					this.txtsoQDthau.Clear();
					this.txtDongia.Clear();
					this.txtDonViTinh.Clear();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x001B3C70 File Offset: 0x001B1E70
		private void cmdThemPhieuNhap_Click(object sender, EventArgs e)
		{
			this.em_Action = action.Insert;
			this.ClearControlPhieu();
			this.ClearControl();
			this.txtSoHoaDon.Focus();
			this.m_dtDataPhieuChiTiet.Clear();
			this.m_dtDataPhieuChiTiet.AcceptChanges();
			this.ModifyCommand();
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x001B3CC0 File Offset: 0x001B1EC0
		private void cmdAddDetail_Click(object sender, EventArgs e)
		{
			if (this.IsValidChiTiet())
			{
				this.ThemchitietNhapkho();
				this.ClearControl();
				this.TinhSumThanhTien();
				this.ModifyCommand();
			}
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x001B3CF8 File Offset: 0x001B1EF8
		private bool IsValidChiTiet()
		{
			Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "", false);
			SqlQuery sqlQuery = new Select().From(DmucThuoc.Schema).Where(DmucThuoc.Columns.IdThuoc).IsEqualTo(Utility.Int32Dbnull(this.txtDrug_ID.Text));
			bool result;
			if (sqlQuery.GetRecordCount() <= 0)
			{
				Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn cần chọn thuốc để nhập", true);
				this.txtDrugName.Focus();
				result = false;
			}
			else
			{
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NHAPKHO_BATNHAPTHONGTIN_QDTHAU", "0", false) == "1")
				{
					if (Utility.DoTrim(this.txtsoQDthau.Text) == "")
					{
						Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn phải nhập thông tin số QĐ thầu", true);
						this.txtsoQDthau.Focus();
						return false;
					}
					if (Utility.DoTrim(this.txtsoDK.Text) == "")
					{
						Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn phải nhập thông tin số thứ tự thầu", true);
						this.txtsoDK.Focus();
						return false;
					}
				}
				if (DateAndTime.DateDiff(DateInterval.Day, globalVariables.SysDate, this.dtNgayHetHan.Value, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1) <= (long)this.songaycanhbao)
				{
					if (Utility.AcceptQuestion("Ngày hết hạn của thuốc so với ngày hiện tại rất gần. Bạn có chắc chắn", "Cảnh báo ngày hết hạn", true))
					{
						this.dtNgayHetHan.Focus();
						return false;
					}
				}
				if (Utility.DoTrim(this.txtSoLo.Text) == "")
				{
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn phải nhập thông tin số lô", true);
					this.txtSoLo.Focus();
					result = false;
				}
				else if (Utility.DecimaltoDbnull(this.txtSoluong.Text) <= 0m)
				{
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Số lượng >0", true);
					this.txtSoluong.Focus();
					result = false;
				}
				else
				{
					if (this.txtDongia.Text.Length == 0)
					{
						this.txtDongia.Text = "0";
					}
					if (this.txtGiaban.Text.Length == 0)
					{
						this.txtGiaban.Text = "0";
					}
					if (Utility.DecimaltoDbnull(this.txtDongia.Text, 0) < 0m)
					{
						Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Đơn giá phải >=0", true);
						this.txtDongia.Focus();
						result = false;
					}
					else if (Utility.DecimaltoDbnull(this.txtGiaban.Text, 0) < 0m)
					{
						Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Giá bán phải >=0", true);
						this.txtGiaban.Focus();
						result = false;
					}
					else
					{
						if (this._bhytLuachonApdung && this._bhytHienthigia && THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NHAPKHO_CANHBAO_KHACGIA", "1", false) == "1" && Utility.DecimaltoDbnull(this.txtGiaBHYT_cu.Text, -1) <= 0m && Utility.DecimaltoDbnull(this.txtGiaBHYT.Text) != Utility.DecimaltoDbnull(this.txtGiaBHYT_cu.Text))
						{
							if (!Utility.AcceptQuestion("Giá BHYT cũ khác giá BHYT mới. Bạn có chắc chắn điều chỉnh giá BHYT thành giá mới hay không?", "Cảnh báo", true))
							{
								this.txtGiaBHYT.Focus();
								return false;
							}
						}
						if (this._bhytChophepnhapgia && Utility.DecimaltoDbnull(this.txtPhuthuDT.Text) > Utility.DecimaltoDbnull(this.txtGiaBHYT.Text))
						{
							Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Giá phụ thu đúng tuyến phải < giá BHYT mới", true);
							this.txtPhuthuDT.Focus();
							result = false;
						}
						else if (this._bhytChophepnhapgia && Utility.DecimaltoDbnull(this.txtPhuthuTT.Text) > Utility.DecimaltoDbnull(this.txtGiaBHYT.Text))
						{
							Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Giá phụ thu trái tuyến phải < giá BHYT mới", true);
							this.txtPhuthuTT.Focus();
							result = false;
						}
						else
						{
							string a = THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_CANHBAO_NHAPVUOTTRAN_BHYT", "0", false);
							if (a != "0" && this.objThuoc != null)
							{
								int num = Utility.Int32Dbnull(this.objThuoc.SluongVuottran, 0);
								if (num > 0)
								{
									int value = THUOC_NHAPKHO.ThuocTongnhapngoaiTrongNam(new int?(this.dtNgayNhap.Value.Year), new int?(Utility.Int32Dbnull(this.txtDrug_ID.Text, 0)));
									if (value + Utility.DecimaltoDbnull(this.txtSoluong.Text, 0) > num)
									{
										string message = string.Format("Thuốc {0} được cấu hình nhập mỗi năm không quá {1} {2}. Tổng số lượng đã nhập: {3} + Số lượng nhập lần này: {4} đang vượt quá số lượng vượt trần. Đề nghị bạn kiểm tra lại", new object[]
										{
											this.txtDrugName.Text,
											num.ToString(),
											this.txtDonViTinh.Text,
											value.ToString(),
											this.txtSoluong.Text
										});
										Utility.ShowMsg(message);
										if (a == "2")
										{
											this.txtSoluong.SelectAll();
											this.txtSoluong.Focus();
											return false;
										}
									}
								}
							}
							result = true;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000DD8 RID: 3544 RVA: 0x001B43B4 File Offset: 0x001B25B4
		private void ThemchitietNhapkho()
		{
			try
			{
				DataRow[] array = this.m_dtDataPhieuChiTiet.Select(string.Concat(new object[]
				{
					TPhieuNhapxuatthuocChitiet.Columns.IdThuoc,
					"=",
					this.txtDrug_ID.Text,
					" AND ",
					TPhieuNhapxuatthuocChitiet.Columns.GiaNhap,
					"=",
					Utility.DecimaltoDbnull(this.txtDongia.Text, 0),
					" AND ",
					TPhieuNhapxuatthuocChitiet.Columns.SoLo,
					"='",
					Utility.DoTrim(this.txtSoLo.Text),
					"' AND ",
					TPhieuNhapxuatthuocChitiet.Columns.Vat,
					"=",
					Utility.Int32Dbnull(this.txtVAT.Text, 0),
					" AND ",
					TPhieuNhapxuatthuocChitiet.Columns.NgayHethan,
					"='",
					this.dtNgayHetHan.Text,
					"' AND ",
					TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt,
					"='",
					Utility.DecimaltoDbnull(this.txtGiaBHYT.Text, 0),
					"' AND ",
					TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuDungtuyen,
					"=",
					Utility.DecimaltoDbnull(this.txtPhuthuDT.Text, 0),
					" AND ",
					TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuTraituyen,
					"=",
					Utility.DecimaltoDbnull(this.txtPhuthuTT.Text, 0),
					" AND ",
					TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau,
					"='",
					Utility.sDbnull(this.txtsoQDthau.Text, ""),
					"' AND ",
					TPhieuNhapxuatthuocChitiet.Columns.SoDky,
					"='",
					Utility.sDbnull(this.txtsoDK.Text, ""),
					"' AND ",
					TPhieuNhapxuatthuocChitiet.Columns.GiaBan,
					"=",
					Utility.DecimaltoDbnull(this.txtGiaban.Text, 0)
				}));
				if (array.Length > 0)
				{
					int num = (int)(Utility.DecimaltoDbnull(array[0][TPhieuNhapxuatthuocChitiet.Columns.SoLuong], 0) + Utility.DecimaltoDbnull(this.txtSoluong.Text));
					array[0][TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = num;
					this.m_dtDataPhieuChiTiet.AcceptChanges();
				}
				else
				{
					DataRow dataRow = this.m_dtDataPhieuChiTiet.NewRow();
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuoc] = this.txtDrug_ID.Text;
					dataRow["ten_donvitinh"] = Utility.sDbnull(this.txtDonViTinh.Text);
					DmucThuoc dmucThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(Utility.Int32Dbnull(this.txtDrug_ID.Text));
					if (dmucThuoc != null)
					{
						dataRow[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(dmucThuoc.TenThuoc);
					}
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuDungtuyen] = Utility.DecimaltoDbnull(this.txtPhuthuDT.Text);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuTraituyen] = Utility.DecimaltoDbnull(this.txtPhuthuTT.Text);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt] = Utility.DecimaltoDbnull(this.txtGiaBHYT.Text);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.CoBhyt] = this._bhytLuachonApdung;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap] = Utility.DoTrim(this.txtNhacungcap.myCode);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLo] = Utility.DoTrim(this.txtSoLo.Text);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau] = Utility.DoTrim(this.txtsoQDthau.Text);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoDky] = Utility.DoTrim(this.txtsoDK.Text);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap] = Utility.DecimaltoDbnull(this.txtDongia.Text, 0);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = Utility.DecimaltoDbnull(this.txtSoluong.Text);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = Utility.DecimaltoDbnull(this.txtThanhTien.Text);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau] = Utility.DecimaltoDbnull(Utility.DecimaltoDbnull(this.txtChietkhau.Text));
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.ThangDu] = Utility.Int32Dbnull(this.nmrThangDu.Value, 0);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.Vat] = Utility.DecimaltoDbnull(this.txtVAT.Text, 0);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBan] = Utility.DecimaltoDbnull(this.txtGiaban.Text, 0);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.DonGia] = Utility.DecimaltoDbnull(this.txtDongia.Text, 0);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan] = this.dtNgayHetHan.Text;
					dataRow["NGAY_HET_HAN"] = this.dtNgayHetHan.Value.Date;
					this.m_dtDataPhieuChiTiet.Rows.Add(dataRow);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x001B49CC File Offset: 0x001B2BCC
		private void SetStatusControl()
		{
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x001B49D0 File Offset: 0x001B2BD0
		private bool IsValidNhapKho()
		{
			Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "", false);
			bool result;
			if (string.IsNullOrEmpty(this.txtSoHoaDon.Text))
			{
				if (!this._Autosave)
				{
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn phải nhập số hóa đơn", true);
				}
				this.txtSoHoaDon.Focus();
				result = false;
			}
			else if (this.txtNhacungcap.myCode == "-1")
			{
				if (!this._Autosave)
				{
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn phải chọn nhà cung cấp", true);
				}
				this.txtNhacungcap.Focus();
				result = false;
			}
			else if (Utility.Int32Dbnull(this.txtKhonhap.MyID, -1) <= 0)
			{
				if (!this._Autosave)
				{
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn phải chọn kho để nhập thuốc", true);
				}
				this.txtKhonhap.Focus();
				result = false;
			}
			else if (Utility.DecimaltoDbnull(this.txtTongHoaDon.Text) != Utility.DecimaltoDbnull(this.txtTongTien.Text) && THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NHAPKHO_KIEMTRATONGTIEN", "0", false) == "1")
			{
				this.txtTongTien.Focus();
				this.txtTongTien.SelectAll();
				if (!this._Autosave)
				{
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Tổng tiền hóa đơn phải bằng tổng tiền nhập", true);
				}
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x001B4BA8 File Offset: 0x001B2DA8
		private bool IsValidNhapKho_Auto()
		{
			Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "", false);
			return !string.IsNullOrEmpty(this.txtSoHoaDon.Text) && !(this.txtNhacungcap.myCode == "-1") && Utility.Int32Dbnull(this.txtKhonhap.MyID, -1) > 0 && (!(Utility.DecimaltoDbnull(this.txtTongHoaDon.Text) != Utility.DecimaltoDbnull(this.txtTongTien.Text)) || !(THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NHAPKHO_KIEMTRATONGTIEN", "0", false) == "1"));
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x001B4C8F File Offset: 0x001B2E8F
		private void txtSoHoaDon_TextChanged(object sender, EventArgs e)
		{
			this.SetStatusControl();
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x001B4C99 File Offset: 0x001B2E99
		private void cboNhaCungCap_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.SetStatusControl();
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x001B4CA3 File Offset: 0x001B2EA3
		private void cboKhoNhap_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.SetStatusControl();
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x001B4CAD File Offset: 0x001B2EAD
		private void cmdHuyThongTin_Click(object sender, EventArgs e)
		{
			this.ClearControl();
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x001B4CB8 File Offset: 0x001B2EB8
		private void ClearControl()
		{
			this.txtDrugName.Clear();
			this.txtDrugName.Focus();
			this.txtSoLo.Clear();
			this.txtSoluong.Clear();
			this.txtDongia.Clear();
			this.txtGiaban.Clear();
			this.txtThanhTien.Clear();
			this.nmrThangDu.Value = 0m;
			this.txtChietkhau.Clear();
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x001B4D38 File Offset: 0x001B2F38
		private void cmdXoaThongTin_Click(object sender, EventArgs e)
		{
			foreach (GridEXRow gridEXRow in this.grdPhieuNhapChiTiet.GetCheckedRows())
			{
				int num = Utility.Int32Dbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.IdPhieuchitiet].Value);
				ActiveRecord<TPhieuNhapxuatthuocChitiet>.Delete(num);
				gridEXRow.Delete();
				this.grdPhieuNhapChiTiet.UpdateData();
				this.m_dtDataPhieuChiTiet.AcceptChanges();
			}
			this.ModifyCommand();
			this.TinhSumThanhTien();
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x001B4DC4 File Offset: 0x001B2FC4
		private void ModifyCommand()
		{
			this.cmdSave.Enabled = (this.grdPhieuNhapChiTiet.RowCount > 0);
			this.cmdInPhieuNhap.Enabled = (this.grdPhieuNhapChiTiet.RowCount > 0);
			this.cmdXoaThongTin.Enabled = (this.grdPhieuNhapChiTiet.RowCount > 0);
			this.TinhSumThanhTien();
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x001B4FC0 File Offset: 0x001B31C0
		private void TinhSumThanhTien()
		{
			IEnumerable<decimal> source = from thuoc in this.grdPhieuNhapChiTiet.GetDataRows()
			let y = Utility.DecimaltoDbnull(thuoc.Cells[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien].Value)
			select y;
			this.txtTongTien.Text = Utility.sDbnull(source.Sum());
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x001B5040 File Offset: 0x001B3240
		private void ThanhTien()
		{
			decimal num = Utility.DecimaltoDbnull(this.txtDongia.Text, 0) * Utility.DecimaltoDbnull(this.txtSoluong.Text);
			num += num * Utility.DecimaltoDbnull(this.txtVAT.Text) / 100m;
			decimal d = Utility.DecimaltoDbnull(this.txtChietkhau.Text);
			if (num < d)
			{
				this.txtChietkhau.Text = num.ToString();
			}
			else
			{
				num -= d;
			}
			this.txtThanhTien.Text = Utility.sDbnull(num);
			this.TinhSumThanhTien();
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x001B50FF File Offset: 0x001B32FF
		private void txtDongia_Click(object sender, EventArgs e)
		{
			this.ThanhTien();
		}

		// Token: 0x06000DE6 RID: 3558 RVA: 0x001B5109 File Offset: 0x001B3309
		private void txtSoluong_TextChanged(object sender, EventArgs e)
		{
			this.ThanhTien();
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x001B5114 File Offset: 0x001B3314
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.IsValidNhapKho())
			{
				this.cmdSave.Enabled = false;
				this.PerformAction();
				this.cmdSave.Enabled = true;
			}
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x001B5150 File Offset: 0x001B3350
		private void PerformAction()
		{
			switch (this.em_Action)
			{
			case action.Insert:
				this.ThemPhieuNhapKho();
				break;
			case action.Update:
				this.UpdatePhieuNhapKho();
				break;
			}
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x001B5188 File Offset: 0x001B3388
		private void AutoSave()
		{
			Utility.WaitNow(this);
			switch (this.em_Action)
			{
			case action.Insert:
				this.AutoInsert();
				break;
			case action.Update:
				this.AutoUpdate();
				break;
			}
			Utility.DefaultNow(this);
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x001B51D0 File Offset: 0x001B33D0
		private TPhieuNhapxuatthuoc TaophieuNhapkho()
		{
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = new TPhieuNhapxuatthuoc();
			if (this.em_Action == action.Update)
			{
				tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text, -1));
			}
			if (tphieuNhapxuatthuoc != null)
			{
				if (tphieuNhapxuatthuoc.IdPhieu > 0L)
				{
					tphieuNhapxuatthuoc.MarkOld();
					tphieuNhapxuatthuoc.IsNew = false;
				}
				tphieuNhapxuatthuoc.SoHoadon = Utility.sDbnull(this.txtSoHoaDon.Text);
				tphieuNhapxuatthuoc.IdKhonhap = new short?(Utility.Int16Dbnull(this.txtKhonhap.MyID, -1));
				tphieuNhapxuatthuoc.MaNhacungcap = this.txtNhacungcap.myCode;
				tphieuNhapxuatthuoc.MotaThem = Utility.DoTrim(this.txtLyDoNhap.Text);
				tphieuNhapxuatthuoc.TrangThai = new byte?(0);
				tphieuNhapxuatthuoc.PhieuVay = new byte?(Utility.Bool2byte(this.chkPhieuvay.Checked));
				tphieuNhapxuatthuoc.IdNhanvien = new short?(Utility.Int16Dbnull(this.txtNhanvien.MyID, -1));
				tphieuNhapxuatthuoc.IdNhanvien = new short?(Utility.Int16Dbnull(this.txtNhanvien.MyID, globalVariables.gv_intIDNhanvien));
				tphieuNhapxuatthuoc.NgayHoadon = this.dtNgayNhap.Value;
				tphieuNhapxuatthuoc.NgayTao = new DateTime?(globalVariables.SysDate);
				tphieuNhapxuatthuoc.NguoiTao = globalVariables.UserName;
				tphieuNhapxuatthuoc.NguoiGiao = Utility.DoTrim(this.txtNguoiGiao.Text);
				tphieuNhapxuatthuoc.NguoiNhan = Utility.DoTrim(this.txtNguoinhan.Text);
				tphieuNhapxuatthuoc.TkNo = Utility.DoTrim(this.txtNo.Text);
				tphieuNhapxuatthuoc.TkCo = Utility.DoTrim(this.txtCo.Text);
				tphieuNhapxuatthuoc.SoChungtuKemtheo = Utility.DoTrim(this.txtSoCTkemtheo.Text);
				tphieuNhapxuatthuoc.Vat = new decimal?(Utility.DecimaltoDbnull(this.txtVAT.Text));
				tphieuNhapxuatthuoc.LoaiPhieu = new byte?(1);
				tphieuNhapxuatthuoc.TenLoaiphieu = Utility.TenLoaiPhieu(LoaiPhieu.PhieuNhapKho);
				tphieuNhapxuatthuoc.KieuThuocvattu = this.KIEU_THUOC_VT;
			}
			return tphieuNhapxuatthuoc;
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x001B5400 File Offset: 0x001B3600
		private List<TPhieuNhapxuatthuocChitiet> TaoChitietNhapkho()
		{
			List<TPhieuNhapxuatthuocChitiet> list = new List<TPhieuNhapxuatthuocChitiet>();
			List<TPhieuNhapxuatthuocChitiet> result;
			try
			{
				foreach (GridEXRow gridEXRow in this.grdPhieuNhapChiTiet.GetDataRows())
				{
					if (gridEXRow.RowType == RowType.Record)
					{
						list.Add(new TPhieuNhapxuatthuocChitiet
						{
							MaNhacungcap = this.txtNhacungcap.myCode,
							IdThuoc = Utility.Int32Dbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.IdThuoc].Value),
							NgayHethan = Convert.ToDateTime(gridEXRow.Cells["NGAY_HET_HAN"].Value).Date,
							GiaNhap = Utility.DecimaltoDbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap].Value),
							SoLo = Utility.sDbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoLo].Value),
							SoDky = Utility.sDbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoDky].Value),
							SoQdinhthau = Utility.sDbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau].Value),
							SoLuong = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoLuong].Value)),
							ThanhTien = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien].Value)),
							ChietKhau = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau].Value)),
							Vat = new decimal?(Utility.DecimaltoDbnull(this.txtVAT.Text)),
							GiaBan = Utility.DecimaltoDbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.GiaBan].Value, 0),
							DonGia = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.DonGia].Value, 0)),
							SluongChia = new decimal?(1m),
							GiaBhyt = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt].Value)),
							GiaBhytCu = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.GiaBhytCu].Value)),
							CoBhyt = new byte?(Utility.ByteDbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.CoBhyt].Value)),
							GiaPhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuDungtuyen].Value)),
							GiaPhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuTraituyen].Value)),
							ThangDu = Utility.Int16Dbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.ThangDu].Value, 0),
							KieuThuocvattu = this.KIEU_THUOC_VT
						});
					}
				}
				result = list;
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi tạo dữ liệu phiếu chi tiết. Đề nghị kiểm tra lại\n", ex);
				result = list;
			}
			return result;
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x001B576C File Offset: 0x001B396C
		private void ThemPhieuNhapKho()
		{
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = this.TaophieuNhapkho();
			List<TPhieuNhapxuatthuocChitiet> list = this.TaoChitietNhapkho();
			if (list.Count > 0)
			{
				ActionResult actionResult = new THUOC_NHAPKHO().ThemPhieuNhapKho(tphieuNhapxuatthuoc, list);
				ActionResult actionResult2 = actionResult;
				if (actionResult2 != ActionResult.Error)
				{
					if (actionResult2 == ActionResult.Success)
					{
						this.txtIDPhieuNhapKho.Text = Utility.sDbnull(tphieuNhapxuatthuoc.IdPhieu);
						this.txtMaPhieu.Text = Utility.sDbnull(tphieuNhapxuatthuoc.MaPhieu);
						TPhieuNhapxuatthuoc obj = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text));
						DataRow dataRow = this.p_mDataPhieuNhapKho.NewRow();
						Utility.FromObjectToDatarow(obj, ref dataRow);
						TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.txtKhonhap.MyID, -1));
						if (tdmucKho != null)
						{
							dataRow["ten_khonhap"] = Utility.sDbnull(tdmucKho.TenKho);
						}
						this.p_mDataPhieuNhapKho.Rows.Add(dataRow);
						Utility.GonewRowJanus(this.grdList, TPhieuNhapxuatthuoc.Columns.IdPhieu, Utility.sDbnull(this.txtIDPhieuNhapKho.Text));
						Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Thêm mới phiếu thành công", false);
						this.em_Action = action.Update;
						this.ClearControl();
						if (!this._Autosave)
						{
							this.ClearControlPhieu();
							this.txtSoHoaDon.Focus();
						}
						this.b_Cancel = false;
						if (PropertyLib._NhapkhoProperties.Themmoilientuc && !this._Autosave)
						{
							this.cmdThemPhieuNhap.PerformClick();
						}
						else if (!this._Autosave)
						{
							base.Close();
						}
						this._Autosave = false;
					}
				}
				else
				{
					Utility.ShowMsg("Lỗi trong quá trình thêm phiếu", "Thông báo lỗi", MessageBoxIcon.Hand);
				}
			}
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x001B5944 File Offset: 0x001B3B44
		private void UpdatePhieuNhapKho()
		{
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = this.TaophieuNhapkho();
			List<TPhieuNhapxuatthuocChitiet> list = this.TaoChitietNhapkho();
			if (list.Count > 0)
			{
				ActionResult actionResult = new THUOC_NHAPKHO().UpdatePhieuNhapKho(tphieuNhapxuatthuoc, list);
				ActionResult actionResult2 = actionResult;
				if (actionResult2 != ActionResult.Error)
				{
					if (actionResult2 == ActionResult.Success)
					{
						TPhieuNhapxuatthuoc obj = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text));
						DataRow[] array = this.p_mDataPhieuNhapKho.Select(string.Format("{0}={1}", TPhieuNhapxuatthuoc.Columns.IdPhieu, Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text)));
						if (array.GetLength(0) > 0)
						{
							array[0].Delete();
						}
						DataRow dataRow = this.p_mDataPhieuNhapKho.NewRow();
						Utility.FromObjectToDatarow(obj, ref dataRow);
						TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.txtKhonhap.MyID, -1));
						if (tdmucKho != null)
						{
							dataRow["ten_khonhap"] = Utility.sDbnull(tdmucKho.TenKho);
						}
						this.p_mDataPhieuNhapKho.Rows.Add(dataRow);
						Utility.GonewRowJanus(this.grdList, TPhieuNhapxuatthuoc.Columns.IdPhieu, Utility.sDbnull(this.txtIDPhieuNhapKho.Text));
						Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn sửa  phiếu thành công", false);
						this.em_Action = action.Insert;
						this.ClearControl();
						if (!this._Autosave)
						{
							this.ClearControlPhieu();
						}
						this.b_Cancel = false;
						if (!this._Autosave)
						{
							base.Close();
						}
						this._Autosave = false;
						THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Sửa phiếu nhập kho với số phiếu là :{0} - Tại kho {1} ", tphieuNhapxuatthuoc.IdPhieu, tphieuNhapxuatthuoc.IdKhonhap), action.Update, "UI");
					}
				}
				else
				{
					Utility.ShowMsg("Lỗi trong quá trình sửa phiếu", "Thông báo lỗi", MessageBoxIcon.Hand);
				}
			}
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x001B5B3C File Offset: 0x001B3D3C
		private void AutoInsert()
		{
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = this.TaophieuNhapkho();
			List<TPhieuNhapxuatthuocChitiet> list = this.TaoChitietNhapkho();
			if (list.Count > 0 && tphieuNhapxuatthuoc != null)
			{
				ActionResult actionResult = new THUOC_NHAPKHO().ThemPhieuNhapKho(tphieuNhapxuatthuoc, list);
				ActionResult actionResult2 = actionResult;
				if (actionResult2 == ActionResult.Success)
				{
					this.txtIDPhieuNhapKho.Text = Utility.sDbnull(tphieuNhapxuatthuoc.IdPhieu);
					this.txtMaPhieu.Text = Utility.sDbnull(tphieuNhapxuatthuoc.MaPhieu);
					TPhieuNhapxuatthuoc obj = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text));
					DataRow dataRow = this.p_mDataPhieuNhapKho.NewRow();
					Utility.FromObjectToDatarow(obj, ref dataRow);
					TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.txtKhonhap.MyID, -1));
					if (tdmucKho != null)
					{
						dataRow["ten_khonhap"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					this.p_mDataPhieuNhapKho.Rows.Add(dataRow);
					Utility.GonewRowJanus(this.grdList, TPhieuNhapxuatthuoc.Columns.IdPhieu, Utility.sDbnull(this.txtIDPhieuNhapKho.Text));
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Tự động thêm mới phiếu nhập kho thành công", false);
					this.em_Action = action.Update;
					this._Autosave = false;
					this.b_Cancel = false;
				}
			}
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x001B5CA0 File Offset: 0x001B3EA0
		private void AutoUpdate()
		{
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = this.TaophieuNhapkho();
			List<TPhieuNhapxuatthuocChitiet> list = this.TaoChitietNhapkho();
			if (list.Count > 0 && tphieuNhapxuatthuoc != null)
			{
				ActionResult actionResult = new THUOC_NHAPKHO().UpdatePhieuNhapKho(tphieuNhapxuatthuoc, list);
				ActionResult actionResult2 = actionResult;
				if (actionResult2 == ActionResult.Success)
				{
					if (this._OnActionSuccess != null)
					{
						this._OnActionSuccess();
					}
					Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Tự động cập nhật phiếu nhập kho thành công", false);
					this._Autosave = false;
				}
			}
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x001B5D34 File Offset: 0x001B3F34
		private void cmdInPhieuNhap_Click(object sender, EventArgs e)
		{
			int idphieuNhap = Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text, -1);
			thuoc_phieuin_nhapxuat.InphieuNhapkho(idphieuNhap, "PHIẾU NHẬP KHO", globalVariables.SysDate);
			if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_INBIENBAN_GIAONHANHANG", "0", false) == "1")
			{
				thuoc_phieuin_nhapxuat.InBienBanGiaoHang(idphieuNhap, "BIÊN BẢN GIAO NHẬN HÀNG HÓA", globalVariables.SysDate);
			}
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x001B5D9E File Offset: 0x001B3F9E
		private void txtTongHoaDon_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x001B5DA8 File Offset: 0x001B3FA8
		private void txtTongHoaDon_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x001B5DAB File Offset: 0x001B3FAB
		private void txtTongTien_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x001B5DB5 File Offset: 0x001B3FB5
		private void txtTongTien_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x001B5DB8 File Offset: 0x001B3FB8
		private void grdPhieuNhapChiTiet_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			if (e.Column.Key.ToUpper() == TPhieuNhapxuatthuocChitiet.Columns.SoLuong.ToUpper())
			{
				decimal soluong = Utility.DecimaltoDbnull(e.Value);
				decimal num = Utility.DecimaltoDbnull(this.grdPhieuNhapChiTiet.GetValue(TPhieuNhapxuatthuocChitiet.Columns.GiaNhap));
				decimal chietkhau = Utility.DecimaltoDbnull(this.grdPhieuNhapChiTiet.GetValue(TPhieuNhapxuatthuocChitiet.Columns.ChietKhau));
				this.grdPhieuNhapChiTiet.CurrentRow.BeginEdit();
				decimal num2 = this.ThanhTienTrenLuoi(num, soluong, chietkhau);
				this.grdPhieuNhapChiTiet.CurrentRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien].Value = num2;
				this.grdPhieuNhapChiTiet.CurrentRow.EndEdit();
				this.grdPhieuNhapChiTiet.UpdateData();
				this.m_dtDataPhieuChiTiet.AcceptChanges();
			}
			if (e.Column.Key.ToUpper() == TPhieuNhapxuatthuocChitiet.Columns.GiaNhap.ToUpper())
			{
				decimal soluong = Utility.DecimaltoDbnull(this.grdPhieuNhapChiTiet.GetValue(TPhieuNhapxuatthuocChitiet.Columns.SoLuong));
				decimal num = Utility.DecimaltoDbnull(e.Value);
				decimal chietkhau = Utility.DecimaltoDbnull(this.grdPhieuNhapChiTiet.GetValue(TPhieuNhapxuatthuocChitiet.Columns.ChietKhau));
				int thangDu = this.TinhThangDutheoQuyetDinhBYT(num);
				if (this._phuongphapTinhgiaban != "0")
				{
					thangDu = 0;
				}
				decimal num3 = this.TinhGiaBan(num, Utility.Int32Dbnull(this.txtVAT.Text, 0), thangDu);
				this.grdPhieuNhapChiTiet.CurrentRow.BeginEdit();
				decimal num2 = this.ThanhTienTrenLuoi(num, soluong, chietkhau);
				this.grdPhieuNhapChiTiet.CurrentRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien].Value = num2;
				this.grdPhieuNhapChiTiet.CurrentRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.GiaBan].Value = num3;
				this.grdPhieuNhapChiTiet.CurrentRow.EndEdit();
				this.grdPhieuNhapChiTiet.UpdateData();
				this.m_dtDataPhieuChiTiet.AcceptChanges();
			}
			if (e.Column.Key.ToUpper() == TPhieuNhapxuatthuocChitiet.Columns.ChietKhau.ToUpper())
			{
				decimal soluong = Utility.DecimaltoDbnull(this.grdPhieuNhapChiTiet.GetValue(TPhieuNhapxuatthuocChitiet.Columns.SoLuong));
				decimal chietkhau = Utility.DecimaltoDbnull(e.Value);
				decimal num = Utility.DecimaltoDbnull(this.grdPhieuNhapChiTiet.GetValue(TPhieuNhapxuatthuocChitiet.Columns.GiaNhap));
				this.grdPhieuNhapChiTiet.CurrentRow.BeginEdit();
				decimal num2 = this.ThanhTienTrenLuoi(num, soluong, chietkhau);
				this.grdPhieuNhapChiTiet.CurrentRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien].Value = num2;
				this.grdPhieuNhapChiTiet.CurrentRow.EndEdit();
				this.grdPhieuNhapChiTiet.UpdateData();
				this.m_dtDataPhieuChiTiet.AcceptChanges();
			}
			if (e.Column.Key.ToUpper() == TPhieuNhapxuatthuocChitiet.Columns.ThangDu.ToUpper())
			{
				int thangDu = Utility.Int32Dbnull(e.Value, 0);
				if (this._phuongphapTinhgiaban != "0")
				{
					thangDu = 0;
				}
				decimal num = Utility.Int32Dbnull(this.grdPhieuNhapChiTiet.GetValue(TPhieuNhapxuatthuocChitiet.Columns.GiaNhap), 0);
				decimal num3 = this.TinhGiaBan(num, Utility.Int32Dbnull(this.txtVAT.Text, 0), thangDu);
				this.grdPhieuNhapChiTiet.CurrentRow.BeginEdit();
				this.grdPhieuNhapChiTiet.CurrentRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.GiaBan].Value = num3;
				this.grdPhieuNhapChiTiet.CurrentRow.EndEdit();
				this.grdPhieuNhapChiTiet.UpdateData();
				this.m_dtDataPhieuChiTiet.AcceptChanges();
			}
			if (e.Column.Key.ToUpper() == TPhieuNhapxuatthuocChitiet.Columns.NgayHethan.ToUpper())
			{
				if (string.IsNullOrEmpty(Utility.sDbnull(e.Value)))
				{
					Utility.ShowMsg("Ngày hết hạn không thể bỏ trống \n Mời bạn xem lại", "Thông báo", MessageBoxIcon.Exclamation);
					e.Cancel = true;
				}
				else
				{
					DateTime dateTime = Convert.ToDateTime(e.InitialValue);
					DateTime dateTime2 = Convert.ToDateTime(e.Value);
					if (!Dates.IsDate(dateTime2))
					{
						Utility.ShowMsg("Ngày hết hạn không đúng định dạng \n Mời bạn xem lại", "Thông báo", MessageBoxIcon.Exclamation);
						e.Cancel = true;
					}
				}
			}
			this.TinhSumThanhTien();
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x001B6254 File Offset: 0x001B4454
		private decimal ThanhTienTrenLuoi(decimal GiaNhap, decimal soluong, decimal chietkhau)
		{
			decimal d = GiaNhap * soluong;
			return d + d * Utility.DecimaltoDbnull(this.txtVAT.Text) / 100m - chietkhau;
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x001B62A0 File Offset: 0x001B44A0
		private void txtVAT_TextChanged(object sender, EventArgs e)
		{
			try
			{
				this.UpdateWhenChanged();
				this.ThanhTien();
				this.TinhGiaBan();
			}
			catch
			{
			}
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x001B62E0 File Offset: 0x001B44E0
		private void UpdateWhenChanged()
		{
			try
			{
				foreach (GridEXRow gridEXRow in this.grdPhieuNhapChiTiet.GetDataRows())
				{
					int value = Utility.Int32Dbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoLuong].Value);
					int thangDu = Utility.Int32Dbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.ThangDu].Value, 0);
					decimal num = Utility.DecimaltoDbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap].Value);
					decimal d = Utility.DecimaltoDbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau].Value);
					decimal num2 = value * num + value * num * Utility.Int32Dbnull(this.txtVAT.Text, 0) / 100m - d;
					decimal num3 = this.TinhGiaBan(num, Utility.Int32Dbnull(this.txtVAT.Text, 0), thangDu);
					gridEXRow.BeginEdit();
					gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien].Value = num2;
					gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.GiaBan].Value = num3;
					gridEXRow.EndEdit();
				}
				this.grdPhieuNhapChiTiet.UpdateData();
				this.m_dtDataPhieuChiTiet.AcceptChanges();
				this.TinhSumThanhTien();
			}
			catch
			{
			}
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x001B6498 File Offset: 0x001B4698
		private void TinhGiaBan()
		{
			try
			{
				if (!Utility.IsNumeric(this.txtDongia.Text))
				{
					this.txtGiaban.Text = "0";
				}
				else
				{
					decimal num = Utility.DecimaltoDbnull(this.txtDongia.Text, 0);
					decimal num3;
					if (this._phuongphapTinhgiaban == "0")
					{
						decimal num2 = num;
						decimal d = num2 * this.nmrThangDu.Value / 100m;
						num3 = d + num2;
					}
					else if (this._phuongphapTinhgiaban == "1")
					{
						decimal num2 = num + num * Utility.DecimaltoDbnull(this.txtVAT.Text) / 100m;
						decimal d = num2 * this.nmrThangDu.Value / 100m;
						num3 = d + num2;
					}
					else
					{
						num3 = num + num * this._phantramSovoigianhap / 100m;
					}
					this.txtGiaban.Text = num3.ToString();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000DFA RID: 3578 RVA: 0x001B6610 File Offset: 0x001B4810
		private decimal TinhGiaBan(decimal GiaNhap, int VAT, int ThangDu)
		{
			decimal result;
			try
			{
				decimal num;
				if (this._phuongphapTinhgiaban == "0")
				{
					decimal d = GiaNhap * ThangDu / 100m;
					num = d + GiaNhap;
				}
				else if (this._phuongphapTinhgiaban == "1")
				{
					decimal num2 = GiaNhap + GiaNhap * VAT / 100m;
					decimal d = num2 * ThangDu / 100m;
					num = d + num2;
				}
				else
				{
					num = GiaNhap + GiaNhap * this._phantramSovoigianhap / 100m;
				}
				result = num;
			}
			catch
			{
				result = GiaNhap;
			}
			return result;
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x001B670C File Offset: 0x001B490C
		private int TinhThangDutheoQuyetDinhBYT(decimal GiaMua)
		{
			int result;
			if (GiaMua <= 1000m)
			{
				result = 15;
			}
			else if (GiaMua > 1000m && GiaMua <= 5000m)
			{
				result = 10;
			}
			else if (GiaMua > 5000m && GiaMua <= 100000m)
			{
				result = 7;
			}
			else if (GiaMua > 100000m && GiaMua <= 1000000m)
			{
				result = 5;
			}
			else if (GiaMua > 1000000m)
			{
				result = 2;
			}
			else
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x001B67F0 File Offset: 0x001B49F0
		private void txtDongia_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x001B67FA File Offset: 0x001B49FA
		private void txtThanhTien_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x001B67FD File Offset: 0x001B49FD
		private void txtThanhTien_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x001B6808 File Offset: 0x001B4A08
		private void grdPhieuNhapChiTiet_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key.ToUpper() == TPhieuNhapxuatthuocChitiet.Columns.SoLuong.ToUpper() || e.Column.Key.ToUpper() == TPhieuNhapxuatthuocChitiet.Columns.GiaNhap.ToUpper() || e.Column.Key.ToUpper() == TPhieuNhapxuatthuocChitiet.Columns.GiaBan.ToUpper() || e.Column.Key.ToUpper() == TPhieuNhapxuatthuocChitiet.Columns.ChietKhau.ToUpper() || e.Column.Key.ToUpper() == TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuDungtuyen.ToUpper() || e.Column.Key.ToUpper() == TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuTraituyen.ToUpper() || e.Column.Key.ToUpper() == TPhieuNhapxuatthuocChitiet.Columns.ThangDu.ToUpper())
			{
				e.Column.InputMask = "{0:#,#.##}";
			}
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x001B6924 File Offset: 0x001B4B24
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
			try
			{
				frm_Properties frm_Properties = new frm_Properties(PropertyLib._NhapkhoProperties);
				frm_Properties.ShowDialog();
				this.CauHinh();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x001B697C File Offset: 0x001B4B7C
		private void nmrThangDu_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x04001781 RID: 6017
		private string _phuongphapTinhgiaban = "2";

		// Token: 0x04001782 RID: 6018
		private decimal _phantramSovoigianhap = 0m;

		// Token: 0x04001783 RID: 6019
		private bool _chophepNhapgiaban = true;

		// Token: 0x04001784 RID: 6020
		public DataTable p_mDataPhieuNhapKho = new DataTable();

		// Token: 0x04001785 RID: 6021
		private DataTable m_dtDataPhieuChiTiet = new DataTable();

		// Token: 0x04001786 RID: 6022
		private DataTable m_dtDataKhoNhap = new DataTable();

		// Token: 0x04001787 RID: 6023
		private DataTable m_dtDataNhaCungCap = new DataTable();

		// Token: 0x04001789 RID: 6025
		public action em_Action = action.Insert;

		// Token: 0x0400178A RID: 6026
		public bool b_Cancel = true;

		// Token: 0x0400178B RID: 6027
		public GridEX grdList;

		// Token: 0x0400178C RID: 6028
		private AutoCompleteStringCollection namesCollection = new AutoCompleteStringCollection();

		// Token: 0x0400178D RID: 6029
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x0400178E RID: 6030
		private int songaycanhbao = 10;

		// Token: 0x0400178F RID: 6031
		private BackgroundWorker _worker = null;

		// Token: 0x04001790 RID: 6032
		private bool _Autosave = false;

		// Token: 0x04001791 RID: 6033
		private bool isActive = true;

		// Token: 0x04001792 RID: 6034
		private string oldInpustMask = "";

		// Token: 0x04001793 RID: 6035
		private bool _bhytChophepnhapgia = false;

		// Token: 0x04001794 RID: 6036
		private bool _bhytHienthigia = false;

		// Token: 0x04001795 RID: 6037
		private bool _bhytChophepnhapgiaphuthu = false;

		// Token: 0x04001796 RID: 6038
		private bool _bhytLuachonApdung = false;

		// Token: 0x04001797 RID: 6039
		private bool _bhytGiabhytBangGiaban = false;

		// Token: 0x04001798 RID: 6040
		private bool _bhytCanhbaoGiamoikhacgiacu = true;

		// Token: 0x04001799 RID: 6041
		private bool _nhapkhothuocChophepNhapchietkhau = true;

		// Token: 0x0400179A RID: 6042
		private int id_thuockho = -1;

		// Token: 0x0400179B RID: 6043
		private bool _allowDrugChanged;

		// Token: 0x0400179C RID: 6044
		private DmucThuoc objThuoc = null;

		// Token: 0x020000AB RID: 171
		// (Invoke) Token: 0x06000E07 RID: 3591
		public delegate void OnActionSuccess();
	}
}
