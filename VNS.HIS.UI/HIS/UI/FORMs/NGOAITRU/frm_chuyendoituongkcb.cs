using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.Ribbon;
using Janus.Windows.UI;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.NGOAITRU;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000EE RID: 238
	public partial class frm_chuyendoituongkcb : Form
	{
		// Token: 0x060016E5 RID: 5861 RVA: 0x002D168C File Offset: 0x002CF88C
		public frm_chuyendoituongkcb()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x002D1734 File Offset: 0x002CF934
		private void InitEvents()
		{
			base.FormClosing += this.frm_chuyendoituongkcb_FormClosing;
			base.Load += this.frm_chuyendoituongkcb_Load;
			base.KeyDown += this.frm_chuyendoituongkcb_KeyDown;
			this.txtMaDtuong_BHYT.KeyDown += this.txtMaDtuong_BHYT_KeyDown;
			this.txtMaDtuong_BHYT.TextChanged += this.txtMaDtuong_BHYT_TextChanged;
			this.txtMaQuyenloi_BHYT.KeyDown += this.txtMaQuyenloi_BHYT_KeyDown;
			this.txtMaQuyenloi_BHYT.TextChanged += this.txtMaQuyenloi_BHYT_TextChanged;
			this.txtNoiphattheBHYT.TextChanged += this.txtNoiphattheBHYT_TextChanged;
			this.txtNoiphattheBHYT.KeyDown += this.txtNoiphattheBHYT_KeyDown;
			this.txtOthu4.KeyDown += this.txtOthu4_KeyDown;
			this.txtOthu4.TextChanged += this.txtOthu4_TextChanged;
			this.txtOthu5.KeyDown += this.txtOthu5_KeyDown;
			this.txtOthu5.TextChanged += this.txtOthu5_TextChanged;
			this.txtOthu6.TextChanged += this.txtOthu6_TextChanged;
			this.txtOthu6.KeyDown += this.txtOthu6_KeyDown;
			this.txtOthu6.LostFocus += this._LostFocus;
			this.txtNoiDKKCBBD.KeyDown += this.txtNoiDKKCBBD_KeyDown;
			this.txtNoiDKKCBBD.TextChanged += this.txtNoiDKKCBBD_TextChanged;
			this.txtNoiDongtrusoKCBBD.TextChanged += this.txtNoiDongtrusoKCBBD_TextChanged;
			this.txtNoiDongtrusoKCBBD.KeyDown += this.txtNoiDongtrusoKCBBD_KeyDown;
			this.chkTraiTuyen.CheckedChanged += this.chkTraiTuyen_CheckedChanged;
			this.cmdSave.Click += this.cmdSave_Click;
			this.lnkThem.LinkClicked += this.lnkThem_LinkClicked;
			this.cmdClose.Click += this.cmdClose_Click;
			this.cboDoituongKCB.SelectedIndexChanged += this.cboDoituongKCB_SelectedIndexChanged;
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x002D198C File Offset: 0x002CFB8C
		private void cboDoituongKCB_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.AllowTextChanged)
			{
				this._MaDoituongKcb = Utility.sDbnull(this.cboDoituongKCB.SelectedValue);
				this.objDoituongKCB = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(this._MaDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
				this.ChangeObjectRegion();
			}
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x002D19F4 File Offset: 0x002CFBF4
		private void ChangeObjectRegion()
		{
			if (this.objDoituongKCB == null)
			{
				this._IdDoituongKcb = -1;
				this._MaDoituongKcb = "";
				this._TenDoituongKcb = "";
				this.PtramBhytCu = 0m;
				this.txtPtramBHYT.Text = "0";
				this.errorProvider1.SetError(this.cboDoituongKCB, "Mời bạn chọn đối tượng khám chữa bệnh cần chuyển đổi");
			}
			else
			{
				this._IdDoituongKcb = this.objDoituongKCB.IdDoituongKcb;
				this._TenDoituongKcb = this.objDoituongKCB.TenDoituongKcb;
				this.PtramBhytCu = this.objDoituongKCB.PhantramTraituyen.Value;
				this.txtPtramBHYT.Text = this.objDoituongKCB.PhantramTraituyen.ToString();
				if (this.objDoituongKCB.IdLoaidoituongKcb == 0)
				{
					this.pnlBHYT.Enabled = true;
					this.TinhPtramBHYT();
					this.txtMaDtuong_BHYT.SelectAll();
					this.txtMaDtuong_BHYT.Focus();
				}
				else
				{
					this.pnlBHYT.Enabled = false;
					this.XoathongtinBHYT(PropertyLib._KCBProperties.XoaBHYT);
				}
			}
		}

		// Token: 0x060016E9 RID: 5865 RVA: 0x002D1B2E File Offset: 0x002CFD2E
		private void cmdClose_Click(object sender, EventArgs e)
		{
			this.m_blnSuccess = false;
			base.Close();
		}

		// Token: 0x060016EA RID: 5866 RVA: 0x002D1B40 File Offset: 0x002CFD40
		private void frm_chuyendoituongkcb_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Control && e.KeyCode == Keys.D)
			{
				this._MaDoituongKcb = "DV";
				this.cboDoituongKCB.SelectedIndex = Utility.GetSelectedIndex(this.cboDoituongKCB, this._MaDoituongKcb);
			}
			else if (e.Control && e.KeyCode == Keys.B)
			{
				this._MaDoituongKcb = "BHYT";
				this.cboDoituongKCB.SelectedIndex = Utility.GetSelectedIndex(this.cboDoituongKCB, this._MaDoituongKcb);
			}
			else
			{
				if (e.KeyCode == Keys.Escape)
				{
					this.cmdClose_Click(this.cmdClose, new EventArgs());
				}
				if (e.KeyCode == Keys.S && e.Control)
				{
					this.cmdSave.PerformClick();
				}
				if (e.KeyCode == Keys.Return)
				{
					SendKeys.Send("{TAB}");
				}
			}
		}

		// Token: 0x060016EB RID: 5867 RVA: 0x002D1C48 File Offset: 0x002CFE48
		private void frm_chuyendoituongkcb_Load(object sender, EventArgs e)
		{
			try
			{
				this.m_blnhasLoaded = false;
				this.AllowTextChanged = false;
				this.chkTraiTuyen.Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_CHOPHEPTIEPDON_TRAITUYEN", "1", false) == "1");
				this.txtMaDTsinhsong.Init();
				this.AddAutoCompleteDiaChi();
				this.Getdata();
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.MaDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "", false);
			}
			catch
			{
			}
			finally
			{
				this.m_blnhasLoaded = true;
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x060016EC RID: 5868 RVA: 0x002D1D00 File Offset: 0x002CFF00
		private void AddAutoCompleteDiaChi()
		{
			this.txtDiachi_bhyt.dtData = globalVariables.dtAutocompleteAddress;
			this.txtDiachi_bhyt.AutoCompleteList = globalVariables.LstAutocompleteAddressSource;
			this.txtDiachi_bhyt.CaseSensitive = false;
			this.txtDiachi_bhyt.MinTypedCharacters = 1;
		}

		// Token: 0x060016ED RID: 5869 RVA: 0x002D1D40 File Offset: 0x002CFF40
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

		// Token: 0x060016EE RID: 5870 RVA: 0x002D1E0D File Offset: 0x002D000D
		private void frm_chuyendoituongkcb_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x060016EF RID: 5871 RVA: 0x002D1E10 File Offset: 0x002D0010
		private void Getdata()
		{
			this.AllowTextChanged = false;
			this.PtramBhytCu = 0m;
			KcbDanhsachBenhnhan kcbDanhsachBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(this.objLuotkham.IdBenhnhan);
			if (kcbDanhsachBenhnhan != null)
			{
				this.txtTEN_BN.Text = Utility.sDbnull(kcbDanhsachBenhnhan.TenBenhnhan);
				this.txtNamSinh.Text = Utility.sDbnull(kcbDanhsachBenhnhan.NamSinh);
				this.txtGioiTinh.Text = Utility.sDbnull(kcbDanhsachBenhnhan.GioiTinh);
				this.txtDiachi_bhyt._Text = Utility.sDbnull(kcbDanhsachBenhnhan.DiachiBhyt);
				if (!string.IsNullOrEmpty(Utility.sDbnull(kcbDanhsachBenhnhan.NgaySinh)))
				{
				}
				this.txtNamSinh.Text = Utility.sDbnull(kcbDanhsachBenhnhan.NamSinh);
			}
			if (this.objLuotkham != null)
			{
				this._IdDoituongKcb = this.objLuotkham.IdDoituongKcb;
				this.chkTraiTuyen.Checked = (Utility.Int32Dbnull(this.objLuotkham.DungTuyen, 0) == 0);
				this._IdDoituongKcb = this.objLuotkham.IdDoituongKcb;
				this._TenDoituongKcb = ((this._IdDoituongKcb == 1) ? "Dịch vụ" : "Bảo hiểm y tế");
				this._MaDoituongKcb = ((this._IdDoituongKcb == 1) ? "DV" : "BHYT");
				this.chkChuyenVien.Checked = (Utility.Int32Dbnull(this.objLuotkham.TthaiChuyenden, 0) == 1);
				this.txtOldName.Text = this._TenDoituongKcb;
				if (!string.IsNullOrEmpty(this.objLuotkham.MatheBhyt))
				{
					if (!string.IsNullOrEmpty(Utility.sDbnull(this.objLuotkham.NgaybatdauBhyt)))
					{
						this.dtInsFromDate.Value = Convert.ToDateTime(this.objLuotkham.NgaybatdauBhyt);
					}
					if (!string.IsNullOrEmpty(Utility.sDbnull(this.objLuotkham.NgayketthucBhyt)))
					{
						this.dtInsToDate.Value = Convert.ToDateTime(this.objLuotkham.NgayketthucBhyt);
					}
					this.txtPtramBHYT.Text = Utility.sDbnull(this.objLuotkham.PtramBhyt, "0");
					this.txtptramDauthe.Text = Utility.sDbnull(this.objLuotkham.PtramBhytGoc, "0");
					this.PtramBhytCu = Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0);
					this.PtramBhytGocCu = Utility.DecimaltoDbnull(this.objLuotkham.PtramBhytGoc, 0);
					this.txtMaDtuong_BHYT.Text = Utility.sDbnull(this.objLuotkham.MaDoituongBhyt);
					this.txtMaQuyenloi_BHYT.Text = Utility.sDbnull(this.objLuotkham.MaQuyenloi);
					this.txtNoiDongtrusoKCBBD.Text = Utility.sDbnull(this.objLuotkham.NoiDongtrusoKcbbd);
					this.txtOthu4.Text = Utility.sDbnull(this.objLuotkham.MatheBhyt).Substring(5, 2);
					this.txtOthu5.Text = Utility.sDbnull(this.objLuotkham.MatheBhyt).Substring(7, 3);
					this.txtOthu6.Text = Utility.sDbnull(this.objLuotkham.MatheBhyt).Substring(10, 5);
					this.txtNoiphattheBHYT.Text = Utility.sDbnull(this.objLuotkham.MaNoicapBhyt);
					this.txtNoiDKKCBBD.Text = Utility.sDbnull(this.objLuotkham.MaKcbbd);
					this.GetNoiDangKy();
					this.pnlBHYT.Enabled = true;
				}
				else
				{
					this.XoathongtinBHYT(true);
				}
			}
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x002D2200 File Offset: 0x002D0400
		private void XoathongtinBHYT(bool forcetodel)
		{
			if (forcetodel)
			{
				this._IdDoituongKcb = 1;
				this._MaDoituongKcb = "DV";
				this._TenDoituongKcb = "Dịch vụ";
				this.dtInsFromDate.Value = new DateTime(globalVariables.SysDate.Year, 1, 1);
				this.dtInsToDate.Value = new DateTime(globalVariables.SysDate.Year, 12, 31);
				this.txtPtramBHYT.Text = "";
				this.lblNoiCapThe.Text = "";
				this.lblClinicName.Text = "";
				this.txtMaDtuong_BHYT.Clear();
				this.txtMaQuyenloi_BHYT.Clear();
				this.txtNoiDongtrusoKCBBD.Clear();
				this.txtOthu4.Clear();
				this.txtOthu5.Clear();
				this.txtOthu6.Clear();
				this.chkTraiTuyen.Checked = false;
				this.chkChuyenVien.Checked = false;
				this.txtNoiphattheBHYT.Clear();
				this.txtDiachi_bhyt.Clear();
				this.txtNoiDKKCBBD.Clear();
				this.pnlBHYT.Enabled = false;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060016F1 RID: 5873 RVA: 0x002D233C File Offset: 0x002D053C
		// (set) Token: 0x060016F2 RID: 5874 RVA: 0x002D2354 File Offset: 0x002D0554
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

		// Token: 0x060016F3 RID: 5875 RVA: 0x002D2360 File Offset: 0x002D0560
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.EnableButton(this.cmdSave, false);
				if (this.pnlBHYT.Enabled)
				{
					if (!this.isValidData())
					{
						return;
					}
					if (!this.isValidMatheBHYT())
					{
						return;
					}
				}
				this.objLuotkhamMoi = this.GetNewInfor();
				string msg;
				if (this.objLuotkham.MaDoituongKcb != this.objLuotkhamMoi.MaDoituongKcb)
				{
					DmucDoituongkcb dmucDoituongkcb = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.Columns.MaDoituongKcb).IsEqualTo(this.objLuotkham.MaDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
					DmucDoituongkcb dmucDoituongkcb2 = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.Columns.MaDoituongKcb).IsEqualTo(this.objLuotkhamMoi.MaDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
					msg = string.Format("Bạn có muốn chuyển đối tượng từ {0} sang {1} hay không?", dmucDoituongkcb.TenDoituongKcb, dmucDoituongkcb2.TenDoituongKcb);
				}
				else
				{
					msg = "Bạn có chắc chắn muốn cập nhật lại thông tin không?";
				}
				if (Utility.AcceptQuestion(msg, "Xác nhận", true))
				{
					ActionResult actionResult = ChuyenDoituongKCB.Chuyendoituong(this.objLuotkhamMoi, this.objLuotkham, this.PtramBhytCu);
					ActionResult actionResult2 = actionResult;
					switch (actionResult2)
					{
					case ActionResult.Exception:
						Utility.ShowMsg("Có lỗi trong quá trình chuyển thông tin đối tượng.");
						break;
					case ActionResult.ExistedRecord:
						break;
					case ActionResult.Success:
						Utility.ShowMsg("Chuyển đổi đối tượng thành công. Nhấn nút OK để kết thúc", "Thành công");
						this.m_blnSuccess = true;
						Utility.EnableButton(this.cmdSave, true);
						base.Close();
						break;
					default:
						if (actionResult2 == ActionResult.Cancel)
						{
							Utility.ShowMsg("Bệnh nhân này đã được thanh toán một số dịch vụ.Bạn cần liên hệ bộ phận thanh toán hủy thanh toán trước khi thực hiện tính năng Chuyển đối tượng này", "Thông báo");
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.EnableButton(this.cmdSave, true);
				Utility.ShowMsg("Lỗi khi nhấn nút Chuyển đối tượng:\n" + ex.Message);
				throw;
			}
			finally
			{
				Utility.EnableButton(this.cmdSave, true);
			}
		}

		// Token: 0x060016F4 RID: 5876 RVA: 0x002D2580 File Offset: 0x002D0780
		private KcbLuotkham GetNewInfor()
		{
			KcbLuotkham kcbLuotkham = new KcbLuotkham();
			kcbLuotkham.IdBenhnhan = this.objLuotkham.IdBenhnhan;
			kcbLuotkham.MaLuotkham = this.objLuotkham.MaLuotkham;
			kcbLuotkham.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
			kcbLuotkham.IdDoituongKcb = this._IdDoituongKcb;
			DmucDoituongkcb dmucDoituongkcb = ReadOnlyRecord<DmucDoituongkcb>.FetchByID((int)this._IdDoituongKcb);
			if (dmucDoituongkcb != null)
			{
				kcbLuotkham.MaDoituongKcb = Utility.sDbnull(dmucDoituongkcb.MaDoituongKcb, "");
				kcbLuotkham.IdLoaidoituongKcb = new byte?(dmucDoituongkcb.IdLoaidoituongKcb);
			}
			if (dmucDoituongkcb.IdLoaidoituongKcb == 0)
			{
				this.Laymathe_BHYT();
				kcbLuotkham.MaKcbbd = Utility.sDbnull(this.txtNoiDKKCBBD.Text, "");
				kcbLuotkham.NoiDongtrusoKcbbd = Utility.sDbnull(this.txtNoiDongtrusoKCBBD.Text, "");
				kcbLuotkham.MaNoicapBhyt = Utility.sDbnull(this.txtNoiphattheBHYT.Text);
				kcbLuotkham.LuongCoban = new decimal?(globalVariables.LUONGCOBAN);
				kcbLuotkham.MatheBhyt = this.Laymathe_BHYT();
				kcbLuotkham.MaDoituongBhyt = Utility.sDbnull(this.txtMaDtuong_BHYT.Text);
				kcbLuotkham.MaQuyenloi = new int?(Utility.Int32Dbnull(this.txtMaQuyenloi_BHYT.Text, null));
				kcbLuotkham.DungTuyen = ((!this.chkTraiTuyen.Visible) ? new byte?(1) : new byte?(this.chkTraiTuyen.Checked ? 0 : 1));
				kcbLuotkham.TthaiChuyenden = new byte?(this.chkChuyenVien.Checked ? 1 : 0);
				kcbLuotkham.NgayketthucBhyt = new DateTime?(this.dtInsToDate.Value.Date);
				kcbLuotkham.NgaybatdauBhyt = new DateTime?(this.dtInsFromDate.Value.Date);
				kcbLuotkham.NoicapBhyt = Utility.GetValue(this.lblNoiCapThe.Text, false);
				kcbLuotkham.DiachiBhyt = Utility.sDbnull(this.txtDiachi_bhyt.Text);
				kcbLuotkham.GiayBhyt = new byte?(Utility.Bool2byte(this.chkGiayBHYT.Checked));
				kcbLuotkham.MadtuongSinhsong = Utility.sDbnull(this.txtMaDTsinhsong.myCode);
			}
			else
			{
				kcbLuotkham.GiayBhyt = new byte?(0);
				kcbLuotkham.MadtuongSinhsong = "";
				kcbLuotkham.MaKcbbd = "";
				kcbLuotkham.NoiDongtrusoKcbbd = "";
				kcbLuotkham.MaNoicapBhyt = "";
				kcbLuotkham.LuongCoban = new decimal?(globalVariables.LUONGCOBAN);
				kcbLuotkham.MatheBhyt = "";
				kcbLuotkham.MaDoituongBhyt = "";
				kcbLuotkham.MaQuyenloi = new int?(-1);
				kcbLuotkham.DungTuyen = new byte?(0);
				kcbLuotkham.TthaiChuyenden = new byte?(0);
				kcbLuotkham.NgayketthucBhyt = null;
				kcbLuotkham.NgaybatdauBhyt = null;
				kcbLuotkham.NoicapBhyt = "";
				kcbLuotkham.DiachiBhyt = "";
			}
			kcbLuotkham.PtramBhytGoc = new decimal?(Utility.DecimaltoDbnull(this.txtptramDauthe.Text, 0));
			kcbLuotkham.PtramBhyt = new decimal?(Utility.DecimaltoDbnull(this.txtPtramBHYT.Text, 0));
			kcbLuotkham.TrangthaiNoitru = this.objLuotkham.TrangthaiNoitru;
			kcbLuotkham.IdLichsuDoituongKcb = this.objLuotkham.IdLichsuDoituongKcb;
			return kcbLuotkham;
		}

		// Token: 0x060016F5 RID: 5877 RVA: 0x002D2900 File Offset: 0x002D0B00
		private bool isValidData()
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
			else if (this.dtInsToDate.Value < this.dtInsFromDate.Value)
			{
				Utility.ShowMsg("Ngày hết hạn thẻ BHYT phải lớn hơn hoặc bằng ngày đăng ký thẻ BHYT", "Thông báo");
				this.dtInsToDate.Focus();
				result = false;
			}
			else if (this.dtInsToDate.Value < globalVariables.SysDate)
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

		// Token: 0x060016F6 RID: 5878 RVA: 0x002D2B6F File Offset: 0x002D0D6F
		private void chkTraiTuyen_CheckedChanged(object sender, EventArgs e)
		{
			this.TinhPtramBHYT();
		}

		// Token: 0x060016F7 RID: 5879 RVA: 0x002D2B7C File Offset: 0x002D0D7C
		private void _LostFocus(object sender, EventArgs e)
		{
			if (!this.isAutoFinding)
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
					this.FindPatientIDbyBHYT(text, text2);
				}
			}
		}

		// Token: 0x060016F8 RID: 5880 RVA: 0x002D2C6C File Offset: 0x002D0E6C
		private void txtNoiDKKCBBD_KeyDown(object sender, KeyEventArgs e)
		{
			this.hasjustpressBACKKey = false;
			if (e.KeyCode != Keys.Return)
			{
				if (e.KeyCode == Keys.Back)
				{
					this.hasjustpressBACKKey = true;
					if (this.txtNoiDKKCBBD.Text.Length <= 0)
					{
						this.txtNoiDongtrusoKCBBD.Focus();
						this.txtNoiDongtrusoKCBBD.Select(this.txtNoiDongtrusoKCBBD.Text.Length, 0);
					}
				}
			}
		}

		// Token: 0x060016F9 RID: 5881 RVA: 0x002D2CF0 File Offset: 0x002D0EF0
		private void txtNoiDongtrusoKCBBD_TextChanged(object sender, EventArgs e)
		{
			if (this.m_blnhasLoaded)
			{
				if (!(this._MaDoituongKcb == "DV"))
				{
					if (this.hasjustpressBACKKey && this.txtNoiDongtrusoKCBBD.Text.Length <= 0)
					{
						this.txtOthu6.Focus();
						if (this.txtOthu6.Text.Length > 0)
						{
							this.txtOthu6.Select(this.txtOthu6.Text.Length, 0);
						}
					}
					else if (this.txtNoiDongtrusoKCBBD.Text.Length >= 2)
					{
						if (this.isValidMatheBHYT())
						{
							this.LoadClinicCode();
							this.txtNoiDKKCBBD.Focus();
							this.txtNoiDKKCBBD.SelectAll();
						}
					}
				}
			}
		}

		// Token: 0x060016FA RID: 5882 RVA: 0x002D2DDC File Offset: 0x002D0FDC
		private void txtOthu4_TextChanged(object sender, EventArgs e)
		{
			if (this.m_blnhasLoaded)
			{
				if (!(this._MaDoituongKcb == "DV"))
				{
					if (this.hasjustpressBACKKey && this.txtOthu4.Text.Length <= 0)
					{
						this.txtNoiphattheBHYT.Focus();
						if (this.txtNoiphattheBHYT.Text.Length > 0)
						{
							this.txtNoiphattheBHYT.Select(this.txtNoiphattheBHYT.Text.Length, 0);
						}
					}
					else if (this.txtOthu4.Text.Length >= 2)
					{
						if (this.isValidMatheBHYT())
						{
							this.txtOthu5.Focus();
							this.txtOthu5.SelectAll();
						}
					}
				}
			}
		}

		// Token: 0x060016FB RID: 5883 RVA: 0x002D2EC0 File Offset: 0x002D10C0
		private void txtOthu5_TextChanged(object sender, EventArgs e)
		{
			if (this.m_blnhasLoaded)
			{
				if (!(this._MaDoituongKcb == "DV"))
				{
					if (this.hasjustpressBACKKey && this.txtOthu5.Text.Length <= 0)
					{
						this.txtOthu4.Focus();
						if (this.txtOthu4.Text.Length > 0)
						{
							this.txtOthu4.Select(this.txtOthu4.Text.Length, 0);
						}
					}
					else if (this.txtOthu5.Text.Length >= 3)
					{
						if (this.isValidMatheBHYT())
						{
							this.txtOthu6.Focus();
							this.txtOthu6.SelectAll();
						}
					}
				}
			}
		}

		// Token: 0x060016FC RID: 5884 RVA: 0x002D2FA4 File Offset: 0x002D11A4
		private void txtOthu6_TextChanged(object sender, EventArgs e)
		{
			if (this.m_blnhasLoaded)
			{
				if (!(this._MaDoituongKcb == "DV"))
				{
					if (this.hasjustpressBACKKey && this.txtOthu6.Text.Length <= 0)
					{
						this.txtOthu5.Focus();
						if (this.txtOthu5.Text.Length > 0)
						{
							this.txtOthu5.Select(this.txtOthu5.Text.Length, 0);
						}
					}
					else if (this.txtOthu6.Text.Length >= 5)
					{
						if (this.isValidMatheBHYT())
						{
							this.txtNoiDongtrusoKCBBD.Focus();
							this.txtNoiDongtrusoKCBBD.SelectAll();
						}
					}
				}
			}
		}

		// Token: 0x060016FD RID: 5885 RVA: 0x002D3088 File Offset: 0x002D1288
		private void GetNoiDangKy()
		{
			SqlQuery sqlQuery = new Select().From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.MaDiachinh).IsEqualTo(this.txtNoiphattheBHYT.Text);
			DmucDiachinh dmucDiachinh = sqlQuery.ExecuteSingle<DmucDiachinh>();
			if (dmucDiachinh != null)
			{
				this.lblNoiCapThe.Visible = true;
				Utility.SetMsg(this.lblNoiCapThe, Utility.sDbnull(dmucDiachinh.TenDiachinh), true);
			}
			else
			{
				this.lblNoiCapThe.Visible = false;
			}
		}

		// Token: 0x060016FE RID: 5886 RVA: 0x002D3108 File Offset: 0x002D1308
		private void txtNoiDKKCBBD_TextChanged(object sender, EventArgs e)
		{
			if (!(this._MaDoituongKcb == "DV"))
			{
				if (this.txtNoiDKKCBBD.Text.Length < 3)
				{
					Utility.SetMsg(this.lblClinicName, "", false);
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

		// Token: 0x060016FF RID: 5887 RVA: 0x002D3194 File Offset: 0x002D1394
		private void LaySoTheBHYT()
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

		// Token: 0x06001700 RID: 5888 RVA: 0x002D3230 File Offset: 0x002D1430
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

		// Token: 0x06001701 RID: 5889 RVA: 0x002D32C4 File Offset: 0x002D14C4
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

		// Token: 0x06001702 RID: 5890 RVA: 0x002D3388 File Offset: 0x002D1588
		private bool isValidMatheBHYT()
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
					if (Utility.Int32Dbnull(this.txtMaQuyenloi_BHYT.Text, 0) < 0 || Utility.Int32Dbnull(this.txtMaQuyenloi_BHYT.Text, 0) > 9)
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
					select this.objDoituongKCB;
					if (source.Count<DmucDoituongkcb>() <= 0)
					{
						Utility.ShowMsg(string.Format("Đầu thẻ :{0} chưa được tạo quan hệ với mã quyền lợi {1}\n Đề nghị bạn kiểm tra lại danh mục đối tượng tham gia BHYT", this.txtMaDtuong_BHYT.Text, this.txtMaQuyenloi_BHYT.Text));
						this.txtMaQuyenloi_BHYT.Focus();
						this.txtMaQuyenloi_BHYT.SelectAll();
						return false;
					}
				}
				if (!string.IsNullOrEmpty(this.txtNoiphattheBHYT.Text))
				{
				}
				if (!string.IsNullOrEmpty(this.txtOthu4.Text))
				{
				}
				if (!string.IsNullOrEmpty(this.txtOthu5.Text))
				{
					if (this.txtOthu5.Text.Length <= 2)
					{
						Utility.ShowMsg("3 kí tự ô số 5 của mã bảo hiểm nằm trong khoảng từ 001->999", "Thông báo", MessageBoxIcon.Asterisk);
						this.txtOthu5.Focus();
						this.txtOthu5.SelectAll();
						return false;
					}
					if (Utility.Int32Dbnull(this.txtOthu5.Text, 0) <= 0)
					{
						Utility.ShowMsg("3 kí tự ô số 5 của mã bảo hiểm không được phép có chữ cái và phải nằm trong khoảng từ 001->999", "Thông báo", MessageBoxIcon.Asterisk);
						this.txtOthu5.Focus();
						this.txtOthu5.SelectAll();
						return false;
					}
				}
				if (!string.IsNullOrEmpty(this.txtOthu6.Text))
				{
					if (this.txtOthu6.Text.Length <= 4)
					{
						Utility.ShowMsg("5 kí tự ô số 6 của mã bảo hiểm nằm trong khoảng từ 00001->99999", "Thông báo", MessageBoxIcon.Asterisk);
						this.txtOthu6.Focus();
						this.txtOthu6.SelectAll();
						return false;
					}
					if (Utility.Int32Dbnull(this.txtOthu6.Text, 0) <= 0)
					{
						Utility.ShowMsg("5 kí tự ô số 6 của mã bảo hiểm không được phép có chữ cái và phải nằm trong khoảng từ 00001->99999", "Thông báo", MessageBoxIcon.Asterisk);
						this.txtOthu6.Focus();
						this.txtOthu6.SelectAll();
						return false;
					}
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
				string val = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_DANGKY_CACHXACDINH_NOIDKKCBBD", true) == "0") ? this.txtNoiphattheBHYT.Text : this.txtNoiDongtrusoKCBBD.Text;
				SqlQuery sqlQuery = new Select().From(DmucNoiKCBBD.Schema).Where(DmucNoiKCBBD.Columns.MaKcbbd).IsEqualTo(this.txtNoiDKKCBBD.Text).And(DmucNoiKCBBD.Columns.MaDiachinh).IsEqualTo(val);
				if (sqlQuery.GetRecordCount() <= 0)
				{
					Utility.ShowMsg("Mã  nơi đăng ký khám hiện không tồn tại trong CSDL\n Mời bạn liên hệ với quản trị mạng để nhập thêm", "Thông báo", MessageBoxIcon.Asterisk);
					this.txtNoiDKKCBBD.Focus();
					this.txtNoiDKKCBBD.SelectAll();
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001703 RID: 5891 RVA: 0x002D3A84 File Offset: 0x002D1C84
		private void FindPatientIDbyBHYT(string insuranceNum, string noiDangky)
		{
			try
			{
				DataTable dataTable = SPs.KcbTimkiembenhnhantheomathebhyt(insuranceNum + noiDangky).GetDataSet().Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					if (dataTable.Rows.Count != 1)
					{
						DataRow[] array = dataTable.Select(string.Concat(new string[]
						{
							KcbLuotkham.Columns.MatheBhyt,
							"='",
							insuranceNum,
							"' AND ",
							KcbLuotkham.Columns.NoiDongtrusoKcbbd,
							"= '",
							noiDangky.Substring(0, 2),
							"' AND ",
							KcbLuotkham.Columns.MaKcbbd,
							"= '",
							noiDangky.Substring(2, 3),
							"'"
						}));
						if (array.Length != 1)
						{
							frm_CHON_BENHNHAN frm_CHON_BENHNHAN = new frm_CHON_BENHNHAN();
							frm_CHON_BENHNHAN.temdt = dataTable;
							frm_CHON_BENHNHAN.ShowDialog();
							if (!frm_CHON_BENHNHAN.mv_bCancel)
							{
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

		// Token: 0x06001704 RID: 5892 RVA: 0x002D3BE4 File Offset: 0x002D1DE4
		private void TinhPtramBHYT()
		{
			try
			{
				this.LaySoTheBHYT();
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
						kcbLuotkham.MaKcbbd = Utility.sDbnull(this.txtNoiDKKCBBD.Text);
						kcbLuotkham.IdDoituongKcb = this._IdDoituongKcb;
						kcbLuotkham.MaQuyenloi = new int?(Utility.Int32Dbnull(this.txtMaQuyenloi_BHYT.Text));
						kcbLuotkham.MadtuongSinhsong = this.txtMaDTsinhsong.myCode;
						kcbLuotkham.GiayBhyt = new byte?(Utility.Bool2byte(this.chkGiayBHYT.Checked));
						THU_VIEN_CHUNG.TinhPtramBhyt(kcbLuotkham);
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

		// Token: 0x06001705 RID: 5893 RVA: 0x002D3E20 File Offset: 0x002D2020
		private void LoadClinicCode()
		{
			try
			{
				string str = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_DANGKY_CACHXACDINH_NOIDKKCBBD", true) == "0") ? this.txtNoiphattheBHYT.Text : this.txtNoiDongtrusoKCBBD.Text;
				string clinicCode = str + this.txtNoiDKKCBBD.Text.Trim();
				string message = "";
				DataTable clinicCode2 = this._KCB_DANGKY.GetClinicCode(clinicCode);
				if (clinicCode2.Rows.Count > 0)
				{
					message = clinicCode2.Rows[0][DmucNoiKCBBD.Columns.TenKcbbd].ToString();
					Utility.SetMsg(this.lblClinicName, message, !string.IsNullOrEmpty(this.txtNoiDKKCBBD.Text));
				}
				else
				{
					Utility.SetMsg(this.lblClinicName, message, false);
				}
				this.lblClinicName.Visible = (clinicCode2.Rows.Count > 0);
				this.lnkThem.Visible = (clinicCode2.Rows.Count <= 0);
				if (globalVariables.gv_intBHYT_TUDONGCHECKTRAITUYEN == 1)
				{
					this.chkTraiTuyen.Checked = (!THU_VIEN_CHUNG.KiemtraDungtuyenTraituyen(this.txtNoiDongtrusoKCBBD.Text.Trim() + this.txtNoiDKKCBBD.Text.Trim()) && (THU_VIEN_CHUNG.KiemtraDungtuyenTraituyen(this.txtNoiDongtrusoKCBBD.Text.Trim() + this.txtNoiDKKCBBD.Text.Trim()) || !this.chkChuyenVien.Checked));
				}
				this.TinhPtramBHYT();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x002D3FE0 File Offset: 0x002D21E0
		private void txtNoiphattheBHYT_KeyDown(object sender, KeyEventArgs e)
		{
			this.hasjustpressBACKKey = false;
			if (e.KeyCode != Keys.Return)
			{
				if (e.KeyCode == Keys.Back)
				{
					this.hasjustpressBACKKey = true;
					if (this.txtNoiphattheBHYT.Text.Length <= 0)
					{
						this.txtMaQuyenloi_BHYT.Focus();
						this.txtMaQuyenloi_BHYT.Select(this.txtMaQuyenloi_BHYT.Text.Length, 0);
					}
				}
			}
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x002D4064 File Offset: 0x002D2264
		private void txtNoiphattheBHYT_TextChanged(object sender, EventArgs e)
		{
			if (this.m_blnhasLoaded)
			{
				if (!(this._MaDoituongKcb == "DV"))
				{
					if (this.txtNoiphattheBHYT.Text.Length < 2)
					{
						Utility.SetMsg(this.lblNoiCapThe, "", false);
					}
					else
					{
						this.GetNoiDangKy();
						if (this.isValidMatheBHYT())
						{
							this.txtOthu4.Focus();
							this.txtOthu4.SelectAll();
						}
					}
				}
			}
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x002D40F4 File Offset: 0x002D22F4
		private void txtMaQuyenloi_BHYT_TextChanged(object sender, EventArgs e)
		{
			if (this.m_blnhasLoaded)
			{
				if (!(this._MaDoituongKcb == "DV"))
				{
					if (this.hasjustpressBACKKey && this.txtMaQuyenloi_BHYT.Text.Length <= 0)
					{
						this.txtMaDtuong_BHYT.Focus();
						if (this.txtMaDtuong_BHYT.Text.Length > 0)
						{
							this.txtMaDtuong_BHYT.Select(this.txtMaDtuong_BHYT.Text.Length, 0);
						}
					}
					if (this.txtMaQuyenloi_BHYT.Text.Length >= 1)
					{
						if (this.isValidMatheBHYT())
						{
							this.TinhPtramBHYT();
							this.txtNoiphattheBHYT.Focus();
							this.txtNoiphattheBHYT.SelectAll();
						}
					}
				}
			}
		}

		// Token: 0x06001709 RID: 5897 RVA: 0x002D41DC File Offset: 0x002D23DC
		private void txtMaDtuong_BHYT_TextChanged(object sender, EventArgs e)
		{
			if (this.m_blnhasLoaded)
			{
				if (!(this._MaDoituongKcb == "DV"))
				{
					if (this.txtMaDtuong_BHYT.Text.Length >= 2)
					{
						if (this.isValidMatheBHYT())
						{
							this.TinhPtramBHYT();
							this.txtMaQuyenloi_BHYT.Focus();
						}
					}
				}
			}
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x002D424C File Offset: 0x002D244C
		private void txtMaDtuong_BHYT_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				string text = string.Concat(new string[]
				{
					this.txtMaDtuong_BHYT.Text.Trim(),
					this.txtMaQuyenloi_BHYT.Text.Trim(),
					this.txtNoiDongtrusoKCBBD.Text.Trim(),
					this.txtOthu4.Text.Trim(),
					this.txtOthu5.Text.Trim(),
					this.txtOthu6.Text.Trim()
				});
				string text2 = this.txtNoiDongtrusoKCBBD.Text.Trim() + this.txtNoiDKKCBBD.Text.Trim();
				if (text.Length == 15 && text2.Length == 5)
				{
					this.FindPatientIDbyBHYT(text, text2);
				}
			}
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x002D4340 File Offset: 0x002D2540
		private void txtMaQuyenloi_BHYT_KeyDown(object sender, KeyEventArgs e)
		{
			this.hasjustpressBACKKey = false;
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
					this.FindPatientIDbyBHYT(text, text2);
				}
			}
			else if (e.KeyCode == Keys.Back)
			{
				this.hasjustpressBACKKey = true;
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

		// Token: 0x0600170C RID: 5900 RVA: 0x002D450C File Offset: 0x002D270C
		private void txtNoiDongtrusoKCBBD_KeyDown(object sender, KeyEventArgs e)
		{
			this.hasjustpressBACKKey = false;
			if (e.KeyCode != Keys.Return)
			{
				if (e.KeyCode == Keys.Back)
				{
					this.hasjustpressBACKKey = true;
					if (this.txtNoiDongtrusoKCBBD.Text.Length <= 0)
					{
						this.txtOthu6.Focus();
						this.txtOthu6.Select(this.txtOthu6.Text.Length, 0);
					}
				}
			}
		}

		// Token: 0x0600170D RID: 5901 RVA: 0x002D4594 File Offset: 0x002D2794
		private void txtOthu4_KeyDown(object sender, KeyEventArgs e)
		{
			this.hasjustpressBACKKey = false;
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
					this.FindPatientIDbyBHYT(text, text2);
				}
			}
			else if (e.KeyCode == Keys.Back)
			{
				this.hasjustpressBACKKey = true;
				if (this.txtOthu4.Text.Length <= 0)
				{
					this.txtNoiphattheBHYT.Focus();
					this.txtNoiphattheBHYT.Select(this.txtNoiphattheBHYT.Text.Length, 0);
				}
			}
		}

		// Token: 0x0600170E RID: 5902 RVA: 0x002D46E8 File Offset: 0x002D28E8
		private void txtOthu5_KeyDown(object sender, KeyEventArgs e)
		{
			this.hasjustpressBACKKey = false;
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
					this.FindPatientIDbyBHYT(text, text2);
				}
			}
			else if (e.KeyCode == Keys.Back)
			{
				this.hasjustpressBACKKey = true;
				if (this.txtOthu5.Text.Length <= 0)
				{
					this.txtOthu4.Focus();
					this.txtOthu4.Select(this.txtOthu4.Text.Length, 0);
				}
			}
		}

		// Token: 0x0600170F RID: 5903 RVA: 0x002D4840 File Offset: 0x002D2A40
		private void txtOthu6_KeyDown(object sender, KeyEventArgs e)
		{
			this.hasjustpressBACKKey = false;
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
					this.FindPatientIDbyBHYT(text, text2);
				}
			}
			else if (e.KeyCode == Keys.Back)
			{
				this.hasjustpressBACKKey = true;
				if (this.txtOthu6.Text.Length <= 0)
				{
					this.txtOthu5.Focus();
					this.txtOthu5.Select(this.txtOthu5.Text.Length, 0);
				}
			}
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x002D4994 File Offset: 0x002D2B94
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

		// Token: 0x040026A1 RID: 9889
		private KCB_DANGKY _KCB_DANGKY = new KCB_DANGKY();

		// Token: 0x040026A2 RID: 9890
		private bool AllowTextChanged;

		// Token: 0x040026A3 RID: 9891
		private bool m_blnhasLoaded = false;

		// Token: 0x040026A4 RID: 9892
		private DataTable m_DC;

		// Token: 0x040026A5 RID: 9893
		private bool isAutoFinding;

		// Token: 0x040026A6 RID: 9894
		private bool hasjustpressBACKKey;

		// Token: 0x040026A7 RID: 9895
		private byte _IdLoaidoituongKcb = 1;

		// Token: 0x040026A8 RID: 9896
		private short _IdDoituongKcb = 1;

		// Token: 0x040026A9 RID: 9897
		private string _MaDoituongKcb = "DV";

		// Token: 0x040026AA RID: 9898
		private string _TenDoituongKcb = "Dịch vụ";

		// Token: 0x040026AB RID: 9899
		private decimal PtramBhytCu = 0m;

		// Token: 0x040026AC RID: 9900
		private decimal PtramBhytGocCu = 0m;

		// Token: 0x040026AD RID: 9901
		public KcbLuotkham objLuotkham = null;

		// Token: 0x040026AE RID: 9902
		public KcbLuotkham objLuotkhamMoi = null;

		// Token: 0x040026AF RID: 9903
		private string SoBHYT = "";

		// Token: 0x040026B0 RID: 9904
		public bool m_blnSuccess = false;

		// Token: 0x040026B1 RID: 9905
		private DmucDoituongkcb objDoituongKCB = null;
	}
}
