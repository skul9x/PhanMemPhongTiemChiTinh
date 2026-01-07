using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.NGOAITRU;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung.UCs
{
	// Token: 0x02000084 RID: 132
	public class ucBHYT_H : UserControl
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000929 RID: 2345 RVA: 0x0012C8EC File Offset: 0x0012AAEC
		// (remove) Token: 0x0600092A RID: 2346 RVA: 0x0012C928 File Offset: 0x0012AB28
		public event ucBHYT_H.OnFindPatientByMatheBHYT _OnFindPatientByMatheBHYT;

		// Token: 0x0600092B RID: 2347 RVA: 0x0012C964 File Offset: 0x0012AB64
		public ucBHYT_H()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x0012C9C8 File Offset: 0x0012ABC8
		// (set) Token: 0x0600092C RID: 2348 RVA: 0x0012C9B6 File Offset: 0x0012ABB6
		public bool IsBHYT
		{
			get
			{
				return this.pnlBHYT.Enabled;
			}
			set
			{
				this.pnlBHYT.Enabled = value;
			}
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0012C9E8 File Offset: 0x0012ABE8
		public void Init()
		{
			this.dtInsFromDate.Value = new DateTime(globalVariables.SysDate.Year, 1, 1);
			this.dtInsToDate.Value = new DateTime(globalVariables.SysDate.Year, 12, 31);
			Utility.SetColor(this.lblDiachiBHYT, (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_BATNHAP_DIACHI_BHYT", "1", false) == "1") ? this.lblMatheBHYT.ForeColor : this.lblDoituongSinhsong.ForeColor);
			this.chkTraiTuyen.Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_CHOPHEPTIEPDON_TRAITUYEN", "1", false) == "1");
			this.txtMaDTsinhsong.Init();
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0012CAA8 File Offset: 0x0012ACA8
		public void DoAutoComplete()
		{
			try
			{
				this.txtDiachi_bhyt.dtData = globalVariables.dtAutocompleteAddress;
				this.txtDiachi_bhyt.AutoCompleteList = globalVariables.LstAutocompleteAddressSource;
				this.txtDiachi_bhyt.CaseSensitive = false;
				this.txtDiachi_bhyt.MinTypedCharacters = 1;
				DataTable dataTable = new Select().From(DmucDoituongbhyt.Schema).ExecuteDataSet().Tables[0];
				this.txtMaDtuong_BHYT2.Init(dataTable, new List<string>
				{
					DmucDoituongbhyt.Columns.IdDoituongbhyt,
					DmucDoituongbhyt.Columns.MaDoituongbhyt,
					DmucDoituongbhyt.Columns.TenDoituongbhyt
				});
			}
			catch
			{
			}
			finally
			{
			}
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0012CB78 File Offset: 0x0012AD78
		public void SetValues(bool Chuyenvien, DmucDoituongkcb objDoituongKCB, KcbLuotkham objLuotkham)
		{
			this.Chuyenvien = Chuyenvien;
			this.objDoituongKCB = objDoituongKCB;
			this.objLuotkham = objLuotkham;
			this.chkCapCuu.Checked = (Utility.Int32Dbnull(objLuotkham.TrangthaiCapcuu, 0) == 1);
			this.chkTraiTuyen.Checked = (Utility.Int32Dbnull(objLuotkham.DungTuyen, 0) == 0);
			this.lblTuyenBHYT.Text = (this.chkTraiTuyen.Checked ? "TRÁI TUYẾN" : "ĐÚNG TUYẾN");
			this.txtDiachi_bhyt._Text = Utility.sDbnull(objLuotkham.DiachiBhyt);
			if (!string.IsNullOrEmpty(Utility.sDbnull(objLuotkham.NgaybatdauBhyt)))
			{
				this.dtInsFromDate.Value = Convert.ToDateTime(objLuotkham.NgaybatdauBhyt);
			}
			if (!string.IsNullOrEmpty(Utility.sDbnull(objLuotkham.NgayketthucBhyt)))
			{
				this.dtInsToDate.Value = Convert.ToDateTime(objLuotkham.NgayketthucBhyt);
			}
			this.txtPtramBHYT.Text = Utility.sDbnull(objLuotkham.PtramBhyt, "0");
			this.txtptramDauthe.Text = Utility.sDbnull(objLuotkham.PtramBhytGoc, "0");
			this.txtMaDtuong_BHYT.Text = Utility.sDbnull(objLuotkham.MaDoituongBhyt);
			this.txtMaQuyenloi_BHYT.Text = Utility.sDbnull(objLuotkham.MaQuyenloi);
			this.txtNoiDongtrusoKCBBD.Text = Utility.sDbnull(objLuotkham.NoiDongtrusoKcbbd);
			this.txtOthu4.Text = Utility.sDbnull(objLuotkham.MatheBhyt).Substring(5, 2);
			this.txtOthu5.Text = Utility.sDbnull(objLuotkham.MatheBhyt).Substring(7, 3);
			this.txtOthu6.Text = Utility.sDbnull(objLuotkham.MatheBhyt).Substring(10, 5);
			this.txtMaDTsinhsong.SetCode(objLuotkham.MadtuongSinhsong);
			this.chkGiayBHYT.Checked = Utility.Byte2Bool(objLuotkham.GiayBhyt);
			this.txtNoiphattheBHYT.Text = Utility.sDbnull(objLuotkham.MaNoicapBhyt);
			this.txtNoiDKKCBBD.Text = Utility.sDbnull(objLuotkham.MaKcbbd);
			this.pnlBHYT.Enabled = true;
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0012CDD8 File Offset: 0x0012AFD8
		public void ChangeObjectRegion(DmucDoituongkcb objDoituongKCB)
		{
			this.objDoituongKCB = objDoituongKCB;
			this.txtPtramBHYT.Text = objDoituongKCB.PhantramTraituyen.ToString();
			this.txtptramDauthe.Text = objDoituongKCB.PhantramTraituyen.ToString();
			if (objDoituongKCB.IdLoaidoituongKcb == 0)
			{
				this.pnlBHYT.Enabled = true;
				this.lblPtram.Text = "% BHYT ngoại trú";
				this.TinhPtramBHYT();
				this.lblTuyenBHYT.Visible = true;
				this.txtMaDtuong_BHYT.SelectAll();
				this.txtMaDtuong_BHYT.Focus();
			}
			else
			{
				this.lblTuyenBHYT.Visible = false;
				this.pnlBHYT.Enabled = false;
				this.lblPtram.Text = "% giảm giá";
			}
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0012CEB8 File Offset: 0x0012B0B8
		public void ClearNoiDKKCBBD()
		{
			this.txtNoiDKKCBBD.Clear();
			this.txtNoiphattheBHYT.Clear();
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0012CED4 File Offset: 0x0012B0D4
		public void ResetMe(DmucDoituongkcb objDoituongKCB)
		{
			this.objDoituongKCB = objDoituongKCB;
			this.txtPtramBHYT.Text = objDoituongKCB.PhantramTraituyen.ToString();
			this.txtptramDauthe.Text = objDoituongKCB.PhantramTraituyen.ToString();
			if (objDoituongKCB.IdLoaidoituongKcb == 0)
			{
				this.pnlBHYT.Enabled = true;
				this.lblPtram.Text = "% BHYT ngoại trú";
				this.TinhPtramBHYT();
				this.txtMaDtuong_BHYT.SelectAll();
				this.txtMaDtuong_BHYT.Focus();
			}
			else
			{
				this.pnlBHYT.Enabled = false;
				this.lblPtram.Text = "% giảm giá";
			}
			this.chkTraiTuyen.Checked = false;
			this.lblTuyenBHYT.Text = (this.chkTraiTuyen.Checked ? "TRÁI TUYẾN" : "ĐÚNG TUYẾN");
			this.lblPtramdauthe.Visible = (objDoituongKCB.IdLoaidoituongKcb == 0);
			this.txtptramDauthe.Visible = (objDoituongKCB.IdLoaidoituongKcb == 0);
			this.chkCapCuu.Checked = false;
			this.txtPtramBHYT.Text = "0";
			this.txtptramDauthe.Text = "0";
			this.lnkThem.Visible = false;
			if (this.IsBHYT)
			{
				this.lblPtram.Text = "% BHYT ngoại trú";
				this.txtMaDtuong_BHYT.Focus();
			}
			else
			{
				this.lblPtram.Text = "% giảm giá";
				this.txtPtramBHYT.Text = objDoituongKCB.PhantramTraituyen.ToString();
				this.txtptramDauthe.Text = objDoituongKCB.PhantramTraituyen.ToString();
			}
			this.dtInsFromDate.Value = new DateTime(globalVariables.SysDate.Year, 1, 1);
			this.dtInsToDate.Value = new DateTime(globalVariables.SysDate.Year, 12, 31);
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x0012D0F0 File Offset: 0x0012B2F0
		public void ClearMe()
		{
			this.dtInsFromDate.Value = new DateTime(globalVariables.SysDate.Year, 1, 1);
			this.dtInsToDate.Value = new DateTime(globalVariables.SysDate.Year, 12, 31);
			this.txtPtramBHYT.Text = "";
			this.txtptramDauthe.Text = "";
			this.lblNoiCapThe.Text = "";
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

		// Token: 0x06000935 RID: 2357 RVA: 0x0012D238 File Offset: 0x0012B438
		private void InitEvents()
		{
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
			this.lnkThem.LinkClicked += this.lnkThem_LinkClicked;
			this.txtMaDTsinhsong._OnEnterMe += this.txtMaDTsinhsong__OnEnterMe;
			this.chkGiayBHYT.CheckedChanged += this.chkGiayBHYT_CheckedChanged;
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0012D440 File Offset: 0x0012B640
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
				if (text.Length == 15 && this._OnFindPatientByMatheBHYT != null)
				{
					this._OnFindPatientByMatheBHYT(text);
				}
			}
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0012D508 File Offset: 0x0012B708
		private void chkGiayBHYT_CheckedChanged(object sender, EventArgs e)
		{
			this.TinhPtramBHYT();
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0012D514 File Offset: 0x0012B714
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
			this.TinhPtramBHYT();
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x0012D58E File Offset: 0x0012B78E
		private void chkTraiTuyen_CheckedChanged(object sender, EventArgs e)
		{
			this.lblTuyenBHYT.Text = (this.chkTraiTuyen.Checked ? "TRÁI TUYẾN" : "ĐÚNG TUYẾN");
			this.TinhPtramBHYT();
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0012D5C0 File Offset: 0x0012B7C0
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

		// Token: 0x0600093B RID: 2363 RVA: 0x0012D644 File Offset: 0x0012B844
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

		// Token: 0x0600093C RID: 2364 RVA: 0x0012D6C8 File Offset: 0x0012B8C8
		private void txtMaDtuong_BHYT_TextChanged(object sender, EventArgs e)
		{
			if (this.objDoituongKCB != null && !(this.objDoituongKCB.MaDoituongKcb == "DV"))
			{
				if (this.txtMaDtuong_BHYT.Text.Length >= 2)
				{
					if (this.IsValidTheBHYT())
					{
						this.TinhPtramBHYT();
						this.txtMaQuyenloi_BHYT.Focus();
						this.txtMaQuyenloi_BHYT.SelectAll();
					}
				}
			}
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0012D790 File Offset: 0x0012B990
		public bool IsValidTheBHYT()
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
					if (this.txtOthu4.Text.Length <= 1)
					{
						Utility.ShowMsg("Hai kí tự ô số 4 của mã bảo hiểm nằm trong khoảng từ 01->99", "Thông báo", MessageBoxIcon.Asterisk);
						this.txtOthu4.Focus();
						this.txtOthu4.SelectAll();
						return false;
					}
					if (Utility.Int32Dbnull(this.txtOthu4.Text, 0) <= 0)
					{
						Utility.ShowMsg("Hai kí tự ô số 4 của mã bảo hiểm không được phép có chữ cái và phải nằm trong khoảng từ 01->99", "Thông báo", MessageBoxIcon.Asterisk);
						this.txtOthu4.Focus();
						this.txtOthu4.SelectAll();
						return false;
					}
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

		// Token: 0x0600093E RID: 2366 RVA: 0x0012DFCC File Offset: 0x0012C1CC
		public bool IsValidBHYT()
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

		// Token: 0x0600093F RID: 2367 RVA: 0x0012E23C File Offset: 0x0012C43C
		private void txtMaQuyenloi_BHYT_TextChanged(object sender, EventArgs e)
		{
			if (this.objDoituongKCB != null && !(this.objDoituongKCB.MaDoituongKcb == "DV"))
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
					if (this.IsValidTheBHYT())
					{
						this.TinhPtramBHYT();
						this.txtNoiphattheBHYT.Focus();
						this.txtNoiphattheBHYT.SelectAll();
					}
				}
			}
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0012E328 File Offset: 0x0012C528
		private void txtNoiDongtrusoKCBBD_TextChanged(object sender, EventArgs e)
		{
			if (this.objDoituongKCB != null && !(this.objDoituongKCB.MaDoituongKcb == "DV"))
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
					if (this.IsValidTheBHYT())
					{
						this.LoadClinicCode();
						this.txtNoiDKKCBBD.Focus();
						this.txtNoiDKKCBBD.SelectAll();
					}
				}
			}
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0012E414 File Offset: 0x0012C614
		private void txtOthu4_TextChanged(object sender, EventArgs e)
		{
			if (this.objDoituongKCB != null && !(this.objDoituongKCB.MaDoituongKcb == "DV"))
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
					if (this.IsValidTheBHYT())
					{
						this.txtOthu5.Focus();
						this.txtOthu5.SelectAll();
					}
				}
			}
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0012E4F8 File Offset: 0x0012C6F8
		private void txtOthu5_TextChanged(object sender, EventArgs e)
		{
			if (this.objDoituongKCB != null && !(this.objDoituongKCB.MaDoituongKcb == "DV"))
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
					if (this.IsValidTheBHYT())
					{
						this.txtOthu6.Focus();
						this.txtOthu6.SelectAll();
					}
				}
			}
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0012E5DC File Offset: 0x0012C7DC
		private void txtOthu6_TextChanged(object sender, EventArgs e)
		{
			if (this.objDoituongKCB != null && !(this.objDoituongKCB.MaDoituongKcb == "DV"))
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
					if (this.IsValidTheBHYT())
					{
						this.txtNoiDongtrusoKCBBD.Focus();
						this.txtNoiDongtrusoKCBBD.SelectAll();
					}
				}
			}
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0012E6C0 File Offset: 0x0012C8C0
		private void txtNoiphattheBHYT_TextChanged(object sender, EventArgs e)
		{
			if (this.objDoituongKCB != null && !(this.objDoituongKCB.MaDoituongKcb == "DV"))
			{
				if (this.txtNoiphattheBHYT.Text.Length < 2)
				{
					Utility.SetMsg(this.lblNoiCapThe, "", false);
				}
				else
				{
					this.GetNoiDangKy();
					if (this.IsValidTheBHYT())
					{
						this.txtOthu4.Focus();
						this.txtOthu4.SelectAll();
					}
				}
			}
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0012E754 File Offset: 0x0012C954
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

		// Token: 0x06000946 RID: 2374 RVA: 0x0012E7D4 File Offset: 0x0012C9D4
		private void txtNoiDKKCBBD_TextChanged(object sender, EventArgs e)
		{
			if (this.objDoituongKCB != null && !(this.objDoituongKCB.MaDoituongKcb == "DV"))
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

		// Token: 0x06000947 RID: 2375 RVA: 0x0012E870 File Offset: 0x0012CA70
		public void LaySoTheBHYT()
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

		// Token: 0x06000948 RID: 2376 RVA: 0x0012E90C File Offset: 0x0012CB0C
		public string mathe_bhyt_full()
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

		// Token: 0x06000949 RID: 2377 RVA: 0x0012E9A0 File Offset: 0x0012CBA0
		public string Laymathe_BHYT()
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

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x0012EA1C File Offset: 0x0012CC1C
		// (set) Token: 0x0600094B RID: 2379 RVA: 0x0012EA34 File Offset: 0x0012CC34
		public string GetSoBHYT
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

		// Token: 0x0600094C RID: 2380 RVA: 0x0012EA40 File Offset: 0x0012CC40
		public void TinhPtramBHYT()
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
						kcbLuotkham.MadtuongSinhsong = this.txtMaDTsinhsong.myCode;
						kcbLuotkham.GiayBhyt = new byte?(Utility.Bool2byte(this.chkGiayBHYT.Checked));
						kcbLuotkham.MaKcbbd = Utility.sDbnull(this.txtNoiDKKCBBD.Text);
						kcbLuotkham.IdDoituongKcb = this.objDoituongKCB.IdDoituongKcb;
						kcbLuotkham.MaQuyenloi = new int?(Utility.Int32Dbnull(this.txtMaQuyenloi_BHYT.Text));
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
			finally
			{
			}
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0012EC9C File Offset: 0x0012CE9C
		public void GetData(ref DataRow drData)
		{
			if (this.pnlBHYT.Enabled)
			{
				drData[KcbLichsuDoituongKcb.Columns.TrangthaiCapcuu] = Utility.Bool2byte(this.chkCapCuu.Checked);
				drData[KcbLichsuDoituongKcb.Columns.DungTuyen] = ((!this.chkTraiTuyen.Visible) ? new byte?(1) : new byte?(this.chkTraiTuyen.Checked ? 0 : 1));
				drData[KcbLichsuDoituongKcb.Columns.DiachiBhyt] = Utility.DoTrim(this.txtDiachi_bhyt.Text);
				drData[KcbLichsuDoituongKcb.Columns.NgaybatdauBhyt] = this.dtInsFromDate.Value;
				drData[KcbLichsuDoituongKcb.Columns.NgayketthucBhyt] = this.dtInsToDate.Value;
				drData[KcbLichsuDoituongKcb.Columns.PtramBhyt] = Utility.DecimaltoDbnull(this.txtPtramBHYT.Text, 0);
				drData[KcbLichsuDoituongKcb.Columns.PtramBhytGoc] = Utility.DecimaltoDbnull(this.txtptramDauthe.Text, 0);
				drData[KcbLichsuDoituongKcb.Columns.MaDoituongBhyt] = this.txtMaDtuong_BHYT.Text;
				drData[KcbLichsuDoituongKcb.Columns.MaQuyenloi] = Utility.Int32Dbnull(this.txtMaQuyenloi_BHYT.Text, -1);
				drData[KcbLichsuDoituongKcb.Columns.NoiDongtrusoKcbbd] = this.txtNoiDongtrusoKCBBD.Text;
				drData[KcbLichsuDoituongKcb.Columns.MatheBhyt] = this.Laymathe_BHYT();
				drData[KcbLichsuDoituongKcb.Columns.MadtuongSinhsong] = this.txtMaDTsinhsong.myCode;
				drData[KcbLichsuDoituongKcb.Columns.GiayBhyt] = Utility.Bool2byte(this.chkGiayBHYT.Checked);
				drData[KcbLichsuDoituongKcb.Columns.MaNoicapBhyt] = this.txtNoiphattheBHYT.Text;
				drData[KcbLichsuDoituongKcb.Columns.NoicapBhyt] = this.lblNoiCapThe.Text;
				drData[KcbLichsuDoituongKcb.Columns.MaKcbbd] = this.txtNoiDKKCBBD.Text;
			}
			else
			{
				drData[KcbLichsuDoituongKcb.Columns.TrangthaiCapcuu] = Utility.Bool2byte(this.chkCapCuu.Checked);
				drData[KcbLichsuDoituongKcb.Columns.DungTuyen] = 0;
				drData[KcbLichsuDoituongKcb.Columns.DiachiBhyt] = "";
				drData[KcbLichsuDoituongKcb.Columns.NgaybatdauBhyt] = DBNull.Value;
				drData[KcbLichsuDoituongKcb.Columns.NgayketthucBhyt] = DBNull.Value;
				drData[KcbLichsuDoituongKcb.Columns.PtramBhyt] = 0;
				drData[KcbLichsuDoituongKcb.Columns.PtramBhytGoc] = 0;
				drData[KcbLichsuDoituongKcb.Columns.MaDoituongBhyt] = "";
				drData[KcbLichsuDoituongKcb.Columns.MaQuyenloi] = 1;
				drData[KcbLichsuDoituongKcb.Columns.NoiDongtrusoKcbbd] = "";
				drData[KcbLichsuDoituongKcb.Columns.MatheBhyt] = "";
				drData[KcbLichsuDoituongKcb.Columns.MadtuongSinhsong] = "";
				drData[KcbLichsuDoituongKcb.Columns.GiayBhyt] = 0;
				drData[KcbLichsuDoituongKcb.Columns.MaNoicapBhyt] = "";
				drData[KcbLichsuDoituongKcb.Columns.NoicapBhyt] = "";
				drData[KcbLichsuDoituongKcb.Columns.MaKcbbd] = "";
			}
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0012EFF4 File Offset: 0x0012D1F4
		private void LoadClinicCode()
		{
			try
			{
				string str = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_DANGKY_CACHXACDINH_NOIDKKCBBD", true) == "0") ? this.txtNoiphattheBHYT.Text : this.txtNoiDongtrusoKCBBD.Text;
				string clinicCode = str + this.txtNoiDKKCBBD.Text.Trim();
				string message = "";
				DataTable clinicCode2 = new KCB_DANGKY().GetClinicCode(clinicCode);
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
				if (!this.chkCapCuu.Checked)
				{
					if (globalVariables.gv_intBHYT_TUDONGCHECKTRAITUYEN == 1)
					{
						this.chkTraiTuyen.Checked = (!THU_VIEN_CHUNG.KiemtraDungtuyenTraituyen(this.txtNoiDongtrusoKCBBD.Text.Trim() + this.txtNoiDKKCBBD.Text.Trim()) && (THU_VIEN_CHUNG.KiemtraDungtuyenTraituyen(this.txtNoiDongtrusoKCBBD.Text.Trim() + this.txtNoiDKKCBBD.Text.Trim()) || !this.Chuyenvien));
					}
				}
				else if (globalVariables.gv_intBHYT_TUDONGCHECKTRAITUYEN == 1)
				{
					this.chkTraiTuyen.Checked = (!THU_VIEN_CHUNG.KiemtraDungtuyenTraituyen(this.txtNoiDongtrusoKCBBD.Text.Trim() + this.txtNoiDKKCBBD.Text.Trim()) && (THU_VIEN_CHUNG.KiemtraDungtuyenTraituyen(this.txtNoiDongtrusoKCBBD.Text.Trim() + this.txtNoiDKKCBBD.Text.Trim()) || !this.Chuyenvien) && !this.chkCapCuu.Checked);
				}
				if (this.txtMaDTsinhsong.myCode != "-1")
				{
					if (this.chkTraiTuyen.Checked)
					{
						this.chkTraiTuyen.Checked = false;
					}
				}
				this.TinhPtramBHYT();
			}
			catch (Exception ex)
			{
			}
			finally
			{
				this.lblTuyenBHYT.Text = (this.chkTraiTuyen.Checked ? "TRÁI TUYẾN" : "ĐÚNG TUYẾN");
			}
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0012F2E0 File Offset: 0x0012D4E0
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
				if (text.Length == 15 && this._OnFindPatientByMatheBHYT != null)
				{
					this._OnFindPatientByMatheBHYT(text);
				}
			}
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0012F3AC File Offset: 0x0012D5AC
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
				if (text.Length == 15 && this._OnFindPatientByMatheBHYT != null)
				{
					this._OnFindPatientByMatheBHYT(text);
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

		// Token: 0x06000951 RID: 2385 RVA: 0x0012F554 File Offset: 0x0012D754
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

		// Token: 0x06000952 RID: 2386 RVA: 0x0012F5DC File Offset: 0x0012D7DC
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
				if (text.Length == 15 && this._OnFindPatientByMatheBHYT != null)
				{
					this._OnFindPatientByMatheBHYT(text);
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

		// Token: 0x06000953 RID: 2387 RVA: 0x0012F70C File Offset: 0x0012D90C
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
				if (text.Length == 15 && this._OnFindPatientByMatheBHYT != null)
				{
					this._OnFindPatientByMatheBHYT(text);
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

		// Token: 0x06000954 RID: 2388 RVA: 0x0012F83C File Offset: 0x0012DA3C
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
				if (text.Length == 15 && this._OnFindPatientByMatheBHYT != null)
				{
					this._OnFindPatientByMatheBHYT(text);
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

		// Token: 0x06000955 RID: 2389 RVA: 0x0012F96C File Offset: 0x0012DB6C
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

		// Token: 0x06000956 RID: 2390 RVA: 0x0012FA20 File Offset: 0x0012DC20
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x0012FA58 File Offset: 0x0012DC58
		private void InitializeComponent()
		{
			this.components = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(ucBHYT_H));
			this.pnlBHYT = new Panel();
			this.lblPtramdauthe = new Label();
			this.txtptramDauthe = new TextBox();
			this.lblTuyenBHYT = new Label();
			this.lblDoituongSinhsong = new Label();
			this.txtMaDTsinhsong = new AutoCompleteTextbox_Danhmucchung();
			this.chkGiayBHYT = new UICheckBox();
			this.txtMaDtuong_BHYT2 = new AutoCompleteTextbox();
			this.txtMaQuyenloi_BHYT = new TextBox();
			this.txtPtramBHYT = new TextBox();
			this.txtMaDtuong_BHYT = new TextBox();
			this.txtNoiDKKCBBD = new TextBox();
			this.label39 = new Label();
			this.txtDiachi_bhyt = new AutoCompleteTextbox_Diachi();
			this.dtInsToDate = new CalendarCombo();
			this.txtNoiDongtrusoKCBBD = new TextBox();
			this.label40 = new Label();
			this.lblMatheBHYT = new Label();
			this.dtInsFromDate = new CalendarCombo();
			this.txtOthu6 = new TextBox();
			this.label20 = new Label();
			this.lnkThem = new LinkLabel();
			this.lblClinicName = new Label();
			this.txtOthu5 = new TextBox();
			this.label24 = new Label();
			this.label25 = new Label();
			this.lblPtram = new Label();
			this.txtOthu4 = new TextBox();
			this.lblNoiCapThe = new Label();
			this.lblDiachiBHYT = new Label();
			this.txtNoiphattheBHYT = new TextBox();
			this.chkTraiTuyen = new UICheckBox();
			this.chkCapCuu = new UICheckBox();
			this.toolTip1 = new ToolTip(this.components);
			this.pnlBHYT.SuspendLayout();
			base.SuspendLayout();
			this.pnlBHYT.Controls.Add(this.lblPtramdauthe);
			this.pnlBHYT.Controls.Add(this.txtptramDauthe);
			this.pnlBHYT.Controls.Add(this.lblTuyenBHYT);
			this.pnlBHYT.Controls.Add(this.lblDoituongSinhsong);
			this.pnlBHYT.Controls.Add(this.txtMaDTsinhsong);
			this.pnlBHYT.Controls.Add(this.chkGiayBHYT);
			this.pnlBHYT.Controls.Add(this.txtMaDtuong_BHYT2);
			this.pnlBHYT.Controls.Add(this.txtPtramBHYT);
			this.pnlBHYT.Controls.Add(this.txtMaDtuong_BHYT);
			this.pnlBHYT.Controls.Add(this.txtNoiDKKCBBD);
			this.pnlBHYT.Controls.Add(this.label39);
			this.pnlBHYT.Controls.Add(this.txtDiachi_bhyt);
			this.pnlBHYT.Controls.Add(this.dtInsToDate);
			this.pnlBHYT.Controls.Add(this.txtNoiDongtrusoKCBBD);
			this.pnlBHYT.Controls.Add(this.label40);
			this.pnlBHYT.Controls.Add(this.lblMatheBHYT);
			this.pnlBHYT.Controls.Add(this.dtInsFromDate);
			this.pnlBHYT.Controls.Add(this.txtOthu6);
			this.pnlBHYT.Controls.Add(this.label20);
			this.pnlBHYT.Controls.Add(this.lnkThem);
			this.pnlBHYT.Controls.Add(this.lblClinicName);
			this.pnlBHYT.Controls.Add(this.txtOthu5);
			this.pnlBHYT.Controls.Add(this.label24);
			this.pnlBHYT.Controls.Add(this.label25);
			this.pnlBHYT.Controls.Add(this.lblPtram);
			this.pnlBHYT.Controls.Add(this.txtOthu4);
			this.pnlBHYT.Controls.Add(this.lblNoiCapThe);
			this.pnlBHYT.Controls.Add(this.lblDiachiBHYT);
			this.pnlBHYT.Controls.Add(this.txtMaQuyenloi_BHYT);
			this.pnlBHYT.Controls.Add(this.txtNoiphattheBHYT);
			this.pnlBHYT.Controls.Add(this.chkTraiTuyen);
			this.pnlBHYT.Controls.Add(this.chkCapCuu);
			this.pnlBHYT.Dock = DockStyle.Fill;
			this.pnlBHYT.Location = new Point(0, 0);
			this.pnlBHYT.Name = "pnlBHYT";
			this.pnlBHYT.Size = new Size(478, 218);
			this.pnlBHYT.TabIndex = 1;
			this.pnlBHYT.TabStop = true;
			this.lblPtramdauthe.BackColor = Color.Transparent;
			this.lblPtramdauthe.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.lblPtramdauthe.Location = new Point(205, 116);
			this.lblPtramdauthe.Name = "lblPtramdauthe";
			this.lblPtramdauthe.Size = new Size(95, 21);
			this.lblPtramdauthe.TabIndex = 545;
			this.lblPtramdauthe.Text = "% Đầu thẻ:";
			this.lblPtramdauthe.TextAlign = ContentAlignment.MiddleRight;
			this.txtptramDauthe.BackColor = Color.White;
			this.txtptramDauthe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtptramDauthe.Font = new Font("Arial", 14.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtptramDauthe.ForeColor = Color.Blue;
			this.txtptramDauthe.Location = new Point(301, 111);
			this.txtptramDauthe.MaxLength = 3;
			this.txtptramDauthe.Name = "txtptramDauthe";
			this.txtptramDauthe.ReadOnly = true;
			this.txtptramDauthe.Size = new Size(50, 29);
			this.txtptramDauthe.TabIndex = 544;
			this.txtptramDauthe.TabStop = false;
			this.txtptramDauthe.Text = "100";
			this.txtptramDauthe.TextAlign = HorizontalAlignment.Center;
			this.lblTuyenBHYT.Font = new Font("Arial", 10f, FontStyle.Bold);
			this.lblTuyenBHYT.Location = new Point(360, 110);
			this.lblTuyenBHYT.Name = "lblTuyenBHYT";
			this.lblTuyenBHYT.Size = new Size(111, 32);
			this.lblTuyenBHYT.TabIndex = 542;
			this.lblTuyenBHYT.Text = "ĐÚNG TUYẾN";
			this.lblTuyenBHYT.TextAlign = ContentAlignment.MiddleCenter;
			this.lblTuyenBHYT.Visible = false;
			this.lblDoituongSinhsong.BackColor = Color.Transparent;
			this.lblDoituongSinhsong.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.lblDoituongSinhsong.Location = new Point(8, 83);
			this.lblDoituongSinhsong.Name = "lblDoituongSinhsong";
			this.lblDoituongSinhsong.Size = new Size(111, 21);
			this.lblDoituongSinhsong.TabIndex = 541;
			this.lblDoituongSinhsong.Text = "Mã ĐT sinh sống:";
			this.lblDoituongSinhsong.TextAlign = ContentAlignment.MiddleRight;
			this.txtMaDTsinhsong._backcolor = Color.WhiteSmoke;
			this.txtMaDTsinhsong._Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtMaDTsinhsong.AutoCompleteList = (List<string>)componentResourceManager.GetObject("txtMaDTsinhsong.AutoCompleteList");
			this.txtMaDTsinhsong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaDTsinhsong.CaseSensitive = false;
			this.txtMaDTsinhsong.CompareNoID = true;
			this.txtMaDTsinhsong.DefaultCode = "-1";
			this.txtMaDTsinhsong.DefaultID = "-1";
			this.txtMaDTsinhsong.Drug_ID = null;
			this.txtMaDTsinhsong.ExtraWidth = 0;
			this.txtMaDTsinhsong.FillValueAfterSelect = false;
			this.txtMaDTsinhsong.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtMaDTsinhsong.LOAI_DANHMUC = "MADOITUONGSINHSONG";
			this.txtMaDTsinhsong.Location = new Point(123, 84);
			this.txtMaDTsinhsong.MaxHeight = -1;
			this.txtMaDTsinhsong.MinTypedCharacters = 2;
			this.txtMaDTsinhsong.MyCode = "-1";
			this.txtMaDTsinhsong.MyID = "-1";
			this.txtMaDTsinhsong.Name = "txtMaDTsinhsong";
			this.txtMaDTsinhsong.RaiseEvent = false;
			this.txtMaDTsinhsong.RaiseEventEnter = true;
			this.txtMaDTsinhsong.RaiseEventEnterWhenEmpty = false;
			this.txtMaDTsinhsong.SelectedIndex = -1;
			this.txtMaDTsinhsong.Size = new Size(348, 21);
			this.txtMaDTsinhsong.splitChar = '@';
			this.txtMaDTsinhsong.splitCharIDAndCode = '#';
			this.txtMaDTsinhsong.TabIndex = 540;
			this.txtMaDTsinhsong.TakeCode = false;
			this.toolTip1.SetToolTip(this.txtMaDTsinhsong, "Đối tượng khám BHYT sẽ mặc định là đúng tuyến nếu được gắn mã đối tượng");
			this.txtMaDTsinhsong.txtMyCode = null;
			this.txtMaDTsinhsong.txtMyCode_Edit = null;
			this.txtMaDTsinhsong.txtMyID = null;
			this.txtMaDTsinhsong.txtMyID_Edit = null;
			this.txtMaDTsinhsong.txtMyName = null;
			this.txtMaDTsinhsong.txtMyName_Edit = null;
			this.txtMaDTsinhsong.txtNext = null;
			this.chkGiayBHYT.Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.chkGiayBHYT.Location = new Point(219, 190);
			this.chkGiayBHYT.Name = "chkGiayBHYT";
			this.chkGiayBHYT.Size = new Size(118, 23);
			this.chkGiayBHYT.TabIndex = 539;
			this.chkGiayBHYT.TabStop = false;
			this.chkGiayBHYT.Text = "Có giấy BHYT?";
			this.toolTip1.SetToolTip(this.chkGiayBHYT, "Chọn mục này sẽ được BHYT chi trả 100%");
			this.txtMaDtuong_BHYT2._backcolor = Color.FromArgb(192, 255, 255);
			this.txtMaDtuong_BHYT2._Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtMaDtuong_BHYT2._TextAlign = HorizontalAlignment.Left;
			this.txtMaDtuong_BHYT2.AutoCompleteList = (List<string>)componentResourceManager.GetObject("txtMaDtuong_BHYT2.AutoCompleteList");
			this.txtMaDtuong_BHYT2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaDtuong_BHYT2.CaseSensitive = false;
			this.txtMaDtuong_BHYT2.CompareNoID = true;
			this.txtMaDtuong_BHYT2.DefaultCode = "-1";
			this.txtMaDtuong_BHYT2.DefaultID = "-1";
			this.txtMaDtuong_BHYT2.Drug_ID = null;
			this.txtMaDtuong_BHYT2.ExtraWidth = 250;
			this.txtMaDtuong_BHYT2.FillValueAfterSelect = true;
			this.txtMaDtuong_BHYT2.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtMaDtuong_BHYT2.Location = new Point(477, 11);
			this.txtMaDtuong_BHYT2.MaxHeight = 289;
			this.txtMaDtuong_BHYT2.MinTypedCharacters = 2;
			this.txtMaDtuong_BHYT2.MyCode = "-1";
			this.txtMaDtuong_BHYT2.MyID = "-1";
			this.txtMaDtuong_BHYT2.MyText = "";
			this.txtMaDtuong_BHYT2.Name = "txtMaDtuong_BHYT2";
			this.txtMaDtuong_BHYT2.RaiseEvent = false;
			this.txtMaDtuong_BHYT2.RaiseEventEnter = false;
			this.txtMaDtuong_BHYT2.RaiseEventEnterWhenEmpty = false;
			this.txtMaDtuong_BHYT2.SelectedIndex = -1;
			this.txtMaDtuong_BHYT2.Size = new Size(10, 21);
			this.txtMaDtuong_BHYT2.splitChar = '@';
			this.txtMaDtuong_BHYT2.splitCharIDAndCode = '#';
			this.txtMaDtuong_BHYT2.TabIndex = 2;
			this.txtMaDtuong_BHYT2.TakeCode = true;
			this.txtMaDtuong_BHYT2.txtMyCode = null;
			this.txtMaDtuong_BHYT2.txtMyCode_Edit = null;
			this.txtMaDtuong_BHYT2.txtMyID = null;
			this.txtMaDtuong_BHYT2.txtMyID_Edit = null;
			this.txtMaDtuong_BHYT2.txtMyName = null;
			this.txtMaDtuong_BHYT2.txtMyName_Edit = null;
			this.txtMaDtuong_BHYT2.txtNext = this.txtMaQuyenloi_BHYT;
			this.txtMaDtuong_BHYT2.Visible = false;
			this.txtMaQuyenloi_BHYT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaQuyenloi_BHYT.CharacterCasing = CharacterCasing.Upper;
			this.txtMaQuyenloi_BHYT.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtMaQuyenloi_BHYT.ForeColor = Color.FromArgb(64, 64, 64);
			this.txtMaQuyenloi_BHYT.Location = new Point(183, 10);
			this.txtMaQuyenloi_BHYT.MaxLength = 1;
			this.txtMaQuyenloi_BHYT.Name = "txtMaQuyenloi_BHYT";
			this.txtMaQuyenloi_BHYT.Size = new Size(24, 22);
			this.txtMaQuyenloi_BHYT.TabIndex = 3;
			this.txtMaQuyenloi_BHYT.Text = "3";
			this.txtMaQuyenloi_BHYT.TextAlign = HorizontalAlignment.Center;
			this.txtPtramBHYT.BackColor = Color.White;
			this.txtPtramBHYT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPtramBHYT.Font = new Font("Arial", 14.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtPtramBHYT.ForeColor = Color.Blue;
			this.txtPtramBHYT.Location = new Point(123, 111);
			this.txtPtramBHYT.MaxLength = 3;
			this.txtPtramBHYT.Name = "txtPtramBHYT";
			this.txtPtramBHYT.ReadOnly = true;
			this.txtPtramBHYT.Size = new Size(50, 29);
			this.txtPtramBHYT.TabIndex = 9;
			this.txtPtramBHYT.TabStop = false;
			this.txtPtramBHYT.Text = "100";
			this.txtPtramBHYT.TextAlign = HorizontalAlignment.Center;
			this.txtMaDtuong_BHYT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtMaDtuong_BHYT.CharacterCasing = CharacterCasing.Upper;
			this.txtMaDtuong_BHYT.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtMaDtuong_BHYT.ForeColor = Color.FromArgb(64, 64, 64);
			this.txtMaDtuong_BHYT.Location = new Point(124, 10);
			this.txtMaDtuong_BHYT.MaxLength = 2;
			this.txtMaDtuong_BHYT.Name = "txtMaDtuong_BHYT";
			this.txtMaDtuong_BHYT.Size = new Size(58, 22);
			this.txtMaDtuong_BHYT.TabIndex = 2;
			this.txtMaDtuong_BHYT.Text = "DN";
			this.txtMaDtuong_BHYT.TextAlign = HorizontalAlignment.Center;
			this.txtNoiDKKCBBD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNoiDKKCBBD.CharacterCasing = CharacterCasing.Upper;
			this.txtNoiDKKCBBD.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtNoiDKKCBBD.ForeColor = Color.FromArgb(64, 64, 64);
			this.txtNoiDKKCBBD.Location = new Point(410, 10);
			this.txtNoiDKKCBBD.MaxLength = 3;
			this.txtNoiDKKCBBD.Name = "txtNoiDKKCBBD";
			this.txtNoiDKKCBBD.Size = new Size(61, 22);
			this.txtNoiDKKCBBD.TabIndex = 9;
			this.txtNoiDKKCBBD.Text = "M34";
			this.txtNoiDKKCBBD.TextAlign = HorizontalAlignment.Center;
			this.label39.BackColor = Color.Transparent;
			this.label39.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label39.ForeColor = Color.Red;
			this.label39.Location = new Point(6, 35);
			this.label39.Name = "label39";
			this.label39.Size = new Size(115, 21);
			this.label39.TabIndex = 432;
			this.label39.Text = "Ngày đăng ký:";
			this.label39.TextAlign = ContentAlignment.MiddleRight;
			this.txtDiachi_bhyt._backcolor = SystemColors.Control;
			this.txtDiachi_bhyt._Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtDiachi_bhyt.AutoCompleteList = (List<string>)componentResourceManager.GetObject("txtDiachi_bhyt.AutoCompleteList");
			this.txtDiachi_bhyt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtDiachi_bhyt.CaseSensitive = false;
			this.txtDiachi_bhyt.Drug_ID = null;
			this.txtDiachi_bhyt.ExtraWidth = 0;
			this.txtDiachi_bhyt.FillValueAfterSelect = false;
			this.txtDiachi_bhyt.Location = new Point(123, 60);
			this.txtDiachi_bhyt.MaxHeight = 289;
			this.txtDiachi_bhyt.MinTypedCharacters = 2;
			this.txtDiachi_bhyt.Name = "txtDiachi_bhyt";
			this.txtDiachi_bhyt.RaiseEvent = false;
			this.txtDiachi_bhyt.SelectedIndex = -1;
			this.txtDiachi_bhyt.Size = new Size(348, 20);
			this.txtDiachi_bhyt.splitChar = '\0';
			this.txtDiachi_bhyt.splitCharIDAndCode = '\0';
			this.txtDiachi_bhyt.TabIndex = 12;
			this.txtDiachi_bhyt.txtMyCode = null;
			this.txtDiachi_bhyt.txtMyCode_Edit = null;
			this.txtDiachi_bhyt.txtMyID = null;
			this.txtDiachi_bhyt.txtMyID_Edit = null;
			this.txtDiachi_bhyt.txtMyName = null;
			this.txtDiachi_bhyt.txtMyName_Edit = null;
			this.txtDiachi_bhyt.txtNext = null;
			this.dtInsToDate.CustomFormat = "dd/MM/yyyy";
			this.dtInsToDate.DateFormat = DateFormat.Custom;
			this.dtInsToDate.DropDownCalendar.Name = "";
			this.dtInsToDate.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.dtInsToDate.Location = new Point(317, 35);
			this.dtInsToDate.Name = "dtInsToDate";
			this.dtInsToDate.ShowUpDown = true;
			this.dtInsToDate.Size = new Size(154, 21);
			this.dtInsToDate.TabIndex = 11;
			this.dtInsToDate.Value = new DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.txtNoiDongtrusoKCBBD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNoiDongtrusoKCBBD.CharacterCasing = CharacterCasing.Upper;
			this.txtNoiDongtrusoKCBBD.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtNoiDongtrusoKCBBD.ForeColor = Color.FromArgb(64, 64, 64);
			this.txtNoiDongtrusoKCBBD.Location = new Point(380, 10);
			this.txtNoiDongtrusoKCBBD.MaxLength = 2;
			this.txtNoiDongtrusoKCBBD.Name = "txtNoiDongtrusoKCBBD";
			this.txtNoiDongtrusoKCBBD.Size = new Size(28, 22);
			this.txtNoiDongtrusoKCBBD.TabIndex = 8;
			this.txtNoiDongtrusoKCBBD.Text = "01";
			this.txtNoiDongtrusoKCBBD.TextAlign = HorizontalAlignment.Center;
			this.label40.AutoSize = true;
			this.label40.BackColor = SystemColors.Control;
			this.label40.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label40.ForeColor = Color.Red;
			this.label40.Location = new Point(258, 38);
			this.label40.Name = "label40";
			this.label40.Size = new Size(57, 15);
			this.label40.TabIndex = 433;
			this.label40.Text = "đến ngày";
			this.lblMatheBHYT.ForeColor = Color.Red;
			this.lblMatheBHYT.Location = new Point(8, 9);
			this.lblMatheBHYT.Name = "lblMatheBHYT";
			this.lblMatheBHYT.Size = new Size(113, 21);
			this.lblMatheBHYT.TabIndex = 421;
			this.lblMatheBHYT.Text = "Mã thẻ BHYT:";
			this.lblMatheBHYT.TextAlign = ContentAlignment.MiddleRight;
			this.dtInsFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtInsFromDate.DateFormat = DateFormat.Custom;
			this.dtInsFromDate.DropDownCalendar.Name = "";
			this.dtInsFromDate.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.dtInsFromDate.Location = new Point(124, 36);
			this.dtInsFromDate.Name = "dtInsFromDate";
			this.dtInsFromDate.ShowUpDown = true;
			this.dtInsFromDate.Size = new Size(112, 21);
			this.dtInsFromDate.TabIndex = 10;
			this.dtInsFromDate.Value = new DateTime(2013, 9, 23, 0, 0, 0, 0);
			this.txtOthu6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtOthu6.CharacterCasing = CharacterCasing.Upper;
			this.txtOthu6.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtOthu6.ForeColor = Color.FromArgb(64, 64, 64);
			this.txtOthu6.Location = new Point(317, 10);
			this.txtOthu6.MaxLength = 5;
			this.txtOthu6.Name = "txtOthu6";
			this.txtOthu6.Size = new Size(62, 22);
			this.txtOthu6.TabIndex = 7;
			this.txtOthu6.Text = "00001";
			this.txtOthu6.TextAlign = HorizontalAlignment.Center;
			this.label20.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label20.Location = new Point(12, 143);
			this.label20.Name = "label20";
			this.label20.Size = new Size(109, 21);
			this.label20.TabIndex = 438;
			this.label20.Text = "Nơi cấp thẻ :";
			this.label20.TextAlign = ContentAlignment.MiddleRight;
			this.lnkThem.AutoSize = true;
			this.lnkThem.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.lnkThem.Location = new Point(130, 166);
			this.lnkThem.Name = "lnkThem";
			this.lnkThem.Size = new Size(130, 15);
			this.lnkThem.TabIndex = 538;
			this.lnkThem.TabStop = true;
			this.lnkThem.Text = "Thêm mới nơi KCBBĐ";
			this.lnkThem.Visible = false;
			this.lblClinicName.Location = new Point(121, 166);
			this.lblClinicName.Name = "lblClinicName";
			this.lblClinicName.Size = new Size(350, 21);
			this.lblClinicName.TabIndex = 439;
			this.lblClinicName.Text = "ClinicName";
			this.lblClinicName.TextAlign = ContentAlignment.MiddleLeft;
			this.lblClinicName.Visible = false;
			this.txtOthu5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtOthu5.CharacterCasing = CharacterCasing.Upper;
			this.txtOthu5.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtOthu5.ForeColor = Color.FromArgb(64, 64, 64);
			this.txtOthu5.Location = new Point(277, 10);
			this.txtOthu5.MaxLength = 3;
			this.txtOthu5.Name = "txtOthu5";
			this.txtOthu5.Size = new Size(38, 22);
			this.txtOthu5.TabIndex = 6;
			this.txtOthu5.Text = "001";
			this.txtOthu5.TextAlign = HorizontalAlignment.Center;
			this.label24.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label24.Location = new Point(12, 166);
			this.label24.Name = "label24";
			this.label24.Size = new Size(109, 21);
			this.label24.TabIndex = 440;
			this.label24.Text = "Nơi ĐKKCBBĐ :";
			this.label24.TextAlign = ContentAlignment.MiddleRight;
			this.label25.AutoSize = true;
			this.label25.BackColor = Color.Transparent;
			this.label25.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label25.Location = new Point(173, 115);
			this.label25.Name = "label25";
			this.label25.Size = new Size(26, 15);
			this.label25.TabIndex = 411;
			this.label25.Text = "(%)";
			this.lblPtram.BackColor = Color.Transparent;
			this.lblPtram.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.lblPtram.Location = new Point(10, 113);
			this.lblPtram.Name = "lblPtram";
			this.lblPtram.Size = new Size(109, 21);
			this.lblPtram.TabIndex = 410;
			this.lblPtram.Text = "% BHYT:";
			this.lblPtram.TextAlign = ContentAlignment.MiddleRight;
			this.txtOthu4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtOthu4.CharacterCasing = CharacterCasing.Upper;
			this.txtOthu4.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtOthu4.ForeColor = Color.FromArgb(64, 64, 64);
			this.txtOthu4.Location = new Point(237, 10);
			this.txtOthu4.MaxLength = 2;
			this.txtOthu4.Name = "txtOthu4";
			this.txtOthu4.Size = new Size(38, 22);
			this.txtOthu4.TabIndex = 5;
			this.txtOthu4.Text = "01";
			this.txtOthu4.TextAlign = HorizontalAlignment.Center;
			this.lblNoiCapThe.Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.lblNoiCapThe.Location = new Point(121, 143);
			this.lblNoiCapThe.Name = "lblNoiCapThe";
			this.lblNoiCapThe.Size = new Size(221, 21);
			this.lblNoiCapThe.TabIndex = 441;
			this.lblNoiCapThe.Text = "Hà Nội";
			this.lblNoiCapThe.TextAlign = ContentAlignment.MiddleLeft;
			this.lblDiachiBHYT.BackColor = Color.Transparent;
			this.lblDiachiBHYT.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.lblDiachiBHYT.Location = new Point(6, 58);
			this.lblDiachiBHYT.Name = "lblDiachiBHYT";
			this.lblDiachiBHYT.Size = new Size(115, 21);
			this.lblDiachiBHYT.TabIndex = 537;
			this.lblDiachiBHYT.Text = "Địa chỉ BHYT:";
			this.lblDiachiBHYT.TextAlign = ContentAlignment.MiddleRight;
			this.txtNoiphattheBHYT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNoiphattheBHYT.CharacterCasing = CharacterCasing.Upper;
			this.txtNoiphattheBHYT.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtNoiphattheBHYT.ForeColor = Color.FromArgb(64, 64, 64);
			this.txtNoiphattheBHYT.Location = new Point(208, 10);
			this.txtNoiphattheBHYT.MaxLength = 2;
			this.txtNoiphattheBHYT.Name = "txtNoiphattheBHYT";
			this.txtNoiphattheBHYT.Size = new Size(28, 22);
			this.txtNoiphattheBHYT.TabIndex = 4;
			this.txtNoiphattheBHYT.Text = "01";
			this.txtNoiphattheBHYT.TextAlign = HorizontalAlignment.Center;
			this.chkTraiTuyen.Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.chkTraiTuyen.Location = new Point(356, 190);
			this.chkTraiTuyen.Name = "chkTraiTuyen";
			this.chkTraiTuyen.Size = new Size(99, 23);
			this.chkTraiTuyen.TabIndex = 12;
			this.chkTraiTuyen.TabStop = false;
			this.chkTraiTuyen.Text = "Trái tuyến?";
			this.chkCapCuu.Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.chkCapCuu.ForeColor = Color.FromArgb(0, 0, 64);
			this.chkCapCuu.Location = new Point(123, 190);
			this.chkCapCuu.Name = "chkCapCuu";
			this.chkCapCuu.Size = new Size(82, 23);
			this.chkCapCuu.TabIndex = 12;
			this.chkCapCuu.TabStop = false;
			this.chkCapCuu.Text = "Cấp cứu?";
			this.chkCapCuu.ToolTipText = "Dành cho bệnh nhân cấp cứu";
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			base.AutoScaleMode = AutoScaleMode.None;
			base.Controls.Add(this.pnlBHYT);
			base.Name = "ucBHYT_H";
			base.Size = new Size(478, 218);
			this.pnlBHYT.ResumeLayout(false);
			this.pnlBHYT.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040010F2 RID: 4338
		public string SoBHYT = "";

		// Token: 0x040010F3 RID: 4339
		private bool hasjustpressBACKKey;

		// Token: 0x040010F4 RID: 4340
		private bool isAutoFinding;

		// Token: 0x040010F5 RID: 4341
		private bool Chuyenvien = false;

		// Token: 0x040010F6 RID: 4342
		private DmucDoituongkcb objDoituongKCB = null;

		// Token: 0x040010F7 RID: 4343
		private KcbLuotkham objLuotkham = null;

		// Token: 0x040010F8 RID: 4344
		private IContainer components = null;

		// Token: 0x040010F9 RID: 4345
		private Panel pnlBHYT;

		// Token: 0x040010FA RID: 4346
		private Label lblPtramdauthe;

		// Token: 0x040010FB RID: 4347
		private Label lblTuyenBHYT;

		// Token: 0x040010FC RID: 4348
		private Label lblDoituongSinhsong;

		// Token: 0x040010FD RID: 4349
		private AutoCompleteTextbox txtMaDtuong_BHYT2;

		// Token: 0x040010FE RID: 4350
		private Label label39;

		// Token: 0x040010FF RID: 4351
		private Label label40;

		// Token: 0x04001100 RID: 4352
		private Label lblMatheBHYT;

		// Token: 0x04001101 RID: 4353
		private Label label20;

		// Token: 0x04001102 RID: 4354
		private Label lblClinicName;

		// Token: 0x04001103 RID: 4355
		private Label label24;

		// Token: 0x04001104 RID: 4356
		private Label label25;

		// Token: 0x04001105 RID: 4357
		private Label lblPtram;

		// Token: 0x04001106 RID: 4358
		private Label lblDiachiBHYT;

		// Token: 0x04001107 RID: 4359
		public AutoCompleteTextbox_Danhmucchung txtMaDTsinhsong;

		// Token: 0x04001108 RID: 4360
		public UICheckBox chkGiayBHYT;

		// Token: 0x04001109 RID: 4361
		public TextBox txtMaQuyenloi_BHYT;

		// Token: 0x0400110A RID: 4362
		public TextBox txtMaDtuong_BHYT;

		// Token: 0x0400110B RID: 4363
		public TextBox txtNoiDKKCBBD;

		// Token: 0x0400110C RID: 4364
		public AutoCompleteTextbox_Diachi txtDiachi_bhyt;

		// Token: 0x0400110D RID: 4365
		public CalendarCombo dtInsToDate;

		// Token: 0x0400110E RID: 4366
		public TextBox txtNoiDongtrusoKCBBD;

		// Token: 0x0400110F RID: 4367
		public CalendarCombo dtInsFromDate;

		// Token: 0x04001110 RID: 4368
		public TextBox txtOthu6;

		// Token: 0x04001111 RID: 4369
		public LinkLabel lnkThem;

		// Token: 0x04001112 RID: 4370
		public TextBox txtOthu5;

		// Token: 0x04001113 RID: 4371
		public TextBox txtOthu4;

		// Token: 0x04001114 RID: 4372
		public TextBox txtNoiphattheBHYT;

		// Token: 0x04001115 RID: 4373
		public UICheckBox chkTraiTuyen;

		// Token: 0x04001116 RID: 4374
		public UICheckBox chkCapCuu;

		// Token: 0x04001117 RID: 4375
		public TextBox txtptramDauthe;

		// Token: 0x04001118 RID: 4376
		public TextBox txtPtramBHYT;

		// Token: 0x04001119 RID: 4377
		public Label lblNoiCapThe;

		// Token: 0x0400111A RID: 4378
		private ToolTip toolTip1;

		// Token: 0x02000085 RID: 133
		// (Invoke) Token: 0x0600095B RID: 2395
		public delegate void OnFindPatientByMatheBHYT(string matheBHYT);
	}
}
