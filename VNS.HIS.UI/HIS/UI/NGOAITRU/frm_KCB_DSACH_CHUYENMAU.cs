using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using Janus.Windows.UI.Tab;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.Classess;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.Forms.Dungchung;
using VNS.HIS.UI.Forms.NGOAITRU;
using VNS.HIS.UI.NOITRU;
using VNS.HIS.UI.THANHTOAN;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000C7 RID: 199
	public partial class frm_KCB_DSACH_CHUYENMAU : BaseForm
	{
		// Token: 0x0600109A RID: 4250 RVA: 0x00204A10 File Offset: 0x00202C10
		public frm_KCB_DSACH_CHUYENMAU(string Args)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Args = Args;
			List<string> list = Args.Split(new char[]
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
			base.InitTrace();
			base.KeyPreview = true;
			this.dtmFrom.Value = globalVariables.SysDate;
			this.dtmTo.Value = globalVariables.SysDate;
			this.InitEvents();
			this.CauHinh();
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x00204BBC File Offset: 0x00202DBC
		private void InitEvents()
		{
			this.txtPatientCode.KeyDown += this.txtPatientCode_KeyDown;
			this.txtPatient_ID.KeyDown += this.txtPatient_ID_KeyDown;
			this.cmdTimKiem.Click += this.cmdTimKiem_Click;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
			this.grdList.MouseDoubleClick += this.grdList_MouseDoubleClick;
			this.grdRegExam.ColumnButtonClick += this.grdRegExam_ColumnButtonClick;
			this.grdRegExam.SelectionChanged += this.grdRegExam_SelectionChanged;
			this.cmdThemMoiBN.Click += this.cmdThemMoiBN_Click;
			this.cmdSuaThongTinBN.Click += this.cmdSuaThongTinBN_Click;
			this.cmdThemLanKham.Click += this.cmdThemLanKham_Click;
			this.cmdXoaBenhNhan.Click += this.cmdXoaBenhNhan_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			this.cboKieuKham.ValueChanged += this.cboKieuKham_ValueChanged;
			this.cmdAddDvuKCB.Click += this.cmdAddDvuKCB_Click;
			this.lblPhuThu.TextChanged += this.lblPhuThu_TextChanged;
			this.lblDonGia.TextChanged += this.lblDonGia_TextChanged;
			this.lblDonGia.Click += this.lblDonGia_Click;
			this.cmdThanhToanKham.Click += this.cmdThanhToanKham_Click;
			this.cmdInPhieuKham.Click += this.cmdInPhieuKham_Click;
			this.cmdXoaKham.Click += this.cmdXoaKham_Click;
			this.grdAssignDetail.CellValueChanged += this.grdAssignDetail_CellValueChanged;
			this.grdAssignDetail.FormattingRow += this.grdAssignDetail_FormattingRow;
			this.grdAssignDetail.ColumnHeaderClick += this.grdAssignDetail_ColumnHeaderClick;
			this.grdAssignDetail.SelectionChanged += this.grdAssignDetail_SelectionChanged;
			this.txtTongChiPhi.TextChanged += this.txtTongChiPhi_TextChanged;
			this.cmdXoaChiDinh.Click += this.cmdXoaChiDinh_Click;
			this.cmdSuaChiDinh.Click += this.cmdSuaChiDinh_Click;
			this.cmdThemChiDinh.Click += this.cmdThemChiDinh_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			this.cmdCauhinh.Click += this.cmdCauhinh_Click;
			base.FormClosing += this.frm_KCB_DSACH_CHUYENMAU_FormClosing;
			base.Load += this.frm_KCB_DSACH_CHUYENMAU_Load;
			base.KeyDown += this.frm_KCB_DSACH_CHUYENMAU_KeyDown;
			this.txtPhongkham._OnSelectionChanged += this.txtPhongkham__OnSelectionChanged;
			this.txtKieuKham._OnSelectionChanged += this.txtKieuKham__OnSelectionChanged;
			this.txtExamtypeCode._OnSelectionChanged += this.txtExamtypeCode__OnSelectionChanged;
			this.mnuMaDVu.Click += this.mnuMaDVu_Click;
			this.cboKieuin.SelectedIndexChanged += this.cboKieuin_SelectedIndexChanged;
			this.chkInsaukhiluu.CheckedChanged += this.chkInsaukhiluu_CheckedChanged;
			this.cboPrintPreview.SelectedIndexChanged += this.cboPrintPreview_SelectedIndexChanged;
			this.cboLaserPrinters.SelectedIndexChanged += this.cboLaserPrinters_SelectedIndexChanged;
			this.cboA4.SelectedIndexChanged += this.cboA4_SelectedIndexChanged;
			this.cmdInBienlai.Click += this.cmdInlaihoadon_Click;
			this.cmdInhoadon.Click += this.cmdInhoadon_Click;
			this.cmdPrintAssign.Click += this.cmdPrintAssign_Click;
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x00204FF3 File Offset: 0x002031F3
		private void grdList_MouseDoubleClick(object sender, MouseEventArgs e)
		{
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x00204FF8 File Offset: 0x002031F8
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
				string text2 = "ALL";
				if (this.cboServicePrint.SelectedIndex > 0)
				{
					text2 = Utility.sDbnull(this.cboServicePrint.SelectedValue, "ALL");
					if (text2 == "-1")
					{
						text2 = "DV";
					}
				}
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THAMKHAM_INTACHTOANBO_CLS", "0", false) == "1" && this.chkIntach.Checked && this.cboServicePrint.SelectedIndex <= 0)
				{
					KcbInphieu.InTachToanBoPhieuCls((int)this.objLuotkham.IdBenhnhan, this.objLuotkham.MaLuotkham, num, vAssignCode, list, this.cboServicePrint.SelectedIndex, this.chkIntach.Checked, ref text);
				}
				else
				{
					KcbInphieu.InphieuChidinhCls((int)this.objLuotkham.IdBenhnhan, this.objLuotkham.MaLuotkham, num, vAssignCode, text2, this.cboServicePrint.SelectedIndex, this.chkIntach.Checked, ref text);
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
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x00205250 File Offset: 0x00203450
		private void cmdInhoadon_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdRegExam))
				{
					int payment_ID = Utility.Int32Dbnull(this.grdRegExam.CurrentRow.Cells[KcbDangkyKcb.Columns.IdThanhtoan].Value);
					this.InHoadon(payment_ID);
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x002052B8 File Offset: 0x002034B8
		private void cmdInlaihoadon_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdRegExam))
				{
					int payment_ID = Utility.Int32Dbnull(this.grdRegExam.CurrentRow.Cells[KcbDangkyKcb.Columns.IdThanhtoan].Value);
					new INPHIEU_THANHTOAN_NGOAITRU().InBienlai(false, payment_ID, this.objLuotkham);
				}
			}
			catch
			{
			}
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x0020532C File Offset: 0x0020352C
		private void cboA4_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.CoGiayInBienlai = ((this.cboA4.SelectedIndex == 0) ? Papersize.A4 : Papersize.A5);
			PropertyLib.SaveProperty(PropertyLib._KCBProperties);
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x00205358 File Offset: 0x00203558
		private void cboLaserPrinters_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.TenMayInPhieuKCB = this.cboLaserPrinters.Text;
				PropertyLib.SaveProperty(PropertyLib._KCBProperties);
			}
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x00205394 File Offset: 0x00203594
		private void cboPrintPreview_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.PreviewPhieuKCB = (this.cboPrintPreview.SelectedIndex == 0);
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
		}

		// Token: 0x060010A3 RID: 4259 RVA: 0x002053D4 File Offset: 0x002035D4
		private void chkInsaukhiluu_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.InPhieuKCBsaukhiluu = this.chkInsaukhiluu.Checked;
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x00205410 File Offset: 0x00203610
		private void cboKieuin_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.KieuInPhieuKCB = ((this.cboKieuin.SelectedIndex == 0) ? KieuIn.Innhiet : KieuIn.InLaser);
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x00205452 File Offset: 0x00203652
		private void txtExamtypeCode__OnSelectionChanged()
		{
			this.cboKieuKham.Text = this.txtMyNameEdit.Text;
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x0020546C File Offset: 0x0020366C
		private void mnuMaDVu_Click(object sender, EventArgs e)
		{
			PropertyLib._KCBProperties.GoMaDvu = this.mnuMaDVu.Checked;
			this.pnlKieuPhongkham.Visible = !PropertyLib._KCBProperties.GoMaDvu;
			this.pnlGoMaDvu.Visible = PropertyLib._KCBProperties.GoMaDvu;
			PropertyLib.SaveProperty(PropertyLib._KCBProperties);
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x002054CA File Offset: 0x002036CA
		private void txtPhongkham__OnSelectionChanged()
		{
			this.AutoLoadKieuKham();
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x002054D4 File Offset: 0x002036D4
		private void txtKieuKham__OnSelectionChanged()
		{
			this.AutoLoadKieuKham();
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x002054E0 File Offset: 0x002036E0
		private void AutoLoadKieuKham()
		{
			try
			{
				if (Utility.Int32Dbnull(this.txtIDKieuKham, -1) == -1 || Utility.Int32Dbnull(this.txtIDPkham, -1) == -1)
				{
					this.cboKieuKham.Text = "CHỌN PHÒNG KHÁM";
					this.cboKieuKham.SelectedIndex = -1;
				}
				DataRow[] array = this.m_dtDanhsachDichvuKCB.Select(string.Concat(new string[]
				{
					DmucDoituongkcb.Columns.MaDoituongKcb,
					"='ALL' OR ",
					DmucDoituongkcb.Columns.MaDoituongKcb,
					"='",
					this.MA_DTUONG,
					"' AND ",
					DmucKieukham.Columns.IdKieukham,
					"=",
					this.txtIDKieuKham.Text.Trim(),
					" AND ",
					DmucDichvukcb.Columns.IdPhongkham,
					"=",
					this.txtIDPkham.Text.Trim()
				}));
				if (array.Length <= 0)
				{
					this.cboKieuKham.Text = "CHỌN PHÒNG KHÁM";
					this.cboKieuKham.SelectedIndex = -1;
				}
				else
				{
					this.cboKieuKham.Text = array[0][DmucDichvukcb.Columns.TenDichvukcb].ToString();
				}
			}
			catch
			{
			}
		}

		// Token: 0x060010AA RID: 4266 RVA: 0x00205650 File Offset: 0x00203850
		private void CauHinh()
		{
			if (PropertyLib._KCBProperties != null)
			{
				this.cmdThanhToanKham.Enabled = PropertyLib._KCBProperties.Chophepthanhtoan;
				this.cmdThanhToanKham.Visible = this.cmdThanhToanKham.Enabled;
				this.grdRegExam.RootTable.Columns["colThanhtoan"].Visible = (PropertyLib._KCBProperties.Chophepthanhtoan && (PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Trenluoi || PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Cahai));
				this.grdRegExam.RootTable.Columns["colDelete"].Visible = (PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Trenluoi || PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Cahai);
				this.grdRegExam.RootTable.Columns["colIn"].Visible = (PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Trenluoi || PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Cahai);
				this.pnlnutchucnang.Visible = (PropertyLib._KCBProperties.Kieuhienthi != Kieuhienthi.Trenluoi);
				this.pnlnutchucnang.Height = ((PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Trenluoi) ? 0 : 33);
				this.tabPageChiDinh.TabVisible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_CHOPHEP_CHIDINH_KHONGQUAPHONGKHAM", "0", false) == "1");
				this.tabChiDinh.Width = ((THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_CHOPHEP_CHIDINH_KHONGQUAPHONGKHAM", "0", false) == "0") ? 0 : PropertyLib._KCBProperties.Chieurong);
				this.pnlKieuPhongkham.Visible = !PropertyLib._KCBProperties.GoMaDvu;
				this.pnlGoMaDvu.Visible = PropertyLib._KCBProperties.GoMaDvu;
				this.mnuMaDVu.Checked = PropertyLib._KCBProperties.GoMaDvu;
				this.cboA4.Text = ((PropertyLib._MayInProperties.CoGiayInBienlai == Papersize.A4) ? "A4" : "A5");
				this.cboPrintPreview.SelectedIndex = (PropertyLib._MayInProperties.PreviewPhieuKCB ? 0 : 1);
				this.cboLaserPrinters.Text = PropertyLib._MayInProperties.TenMayInBienlai;
				this.cboKieuin.SelectedIndex = ((PropertyLib._MayInProperties.KieuInPhieuKCB == KieuIn.Innhiet) ? 0 : 1);
				this.chkInsaukhiluu.Checked = PropertyLib._MayInProperties.InPhieuKCBsaukhiluu;
			}
			this.mnuUpdateMaBenhAn.Visible = (this.mnuUpdateMaBenhNhan.Visible = (this.mnuUpdateMalankham.Visible = (this.mnuupdatengaykham.Visible = Utility.Coquyen("tiepdon_update_thongtinbenhnhan"))));
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x00205914 File Offset: 0x00203B14
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtmTo.Enabled = (this.dtmFrom.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x00205948 File Offset: 0x00203B48
		private void TimKiemThongTin(bool theongay)
		{
			try
			{
				DateTime value = this.dtmFrom.Value;
				DateTime value2 = this.dtmTo.Value;
				if (!theongay)
				{
					value = new DateTime(1990, 1, 1);
				}
				int value3 = (int)Utility.Int16Dbnull(this.cboTrangThai.SelectedValue, -1);
				this.m_dtPatient = this._KCB_DANGKY.KcbTiepdonTimkiemBenhnhan(value, value2, new int?(Utility.Int32Dbnull(this.cboObjectType.SelectedValue, -1)), new int?(value3), Utility.sDbnull(this.txtPatientName.Text), new int?(Utility.Int32Dbnull(this.txtPatient_ID.Text, -1)), Utility.sDbnull(this.txtPatientCode.Text), "", "", globalVariables.MA_KHOA_THIEN, 0, 100, this.kieukham);
				Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtPatient, true, true, "1=1", KcbDanhsachBenhnhan.Columns.IdBenhnhan + " desc");
				if (this.grdList.GetDataRows().Length <= 0)
				{
					this.m_dtDangkyPhongkham.Rows.Clear();
				}
				this.UpdateGroup();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x060010AD RID: 4269 RVA: 0x00205B14 File Offset: 0x00203D14
		private void UpdateGroup()
		{
			try
			{
				var source = from x in this.m_dtPatient.AsEnumerable()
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

		// Token: 0x060010AE RID: 4270 RVA: 0x00205C74 File Offset: 0x00203E74
		private void cmdTimKiem_Click(object sender, EventArgs e)
		{
			this.TimKiemThongTin(true);
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x00205C7F File Offset: 0x00203E7F
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x00205C8C File Offset: 0x00203E8C
		private void NapThongtinDichvuKCB()
		{
			bool allowTextChanged = this.AllowTextChanged;
			try
			{
				this.cboKieuKham.DataSource = null;
				string ma_DTUONG = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaDoituongKcb));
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
					if (this.m_dtDanhsachDichvuKCB.Rows.Count == 1)
					{
						this.cboKieuKham.SelectedIndex = 0;
					}
					this.AllowTextChanged = allowTextChanged;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x00205E04 File Offset: 0x00204004
		private void Get_PHONGKHAM(string MA_DTUONG)
		{
			this.m_PhongKham = THU_VIEN_CHUNG.Get_PHONGKHAM(MA_DTUONG);
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x00205E13 File Offset: 0x00204013
		private void Get_KIEUKHAM(string MA_DTUONG)
		{
			this.m_kieuKham = THU_VIEN_CHUNG.Get_KIEUKHAM(MA_DTUONG, -1m);
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x00205E28 File Offset: 0x00204028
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

		// Token: 0x060010B4 RID: 4276 RVA: 0x00205ED8 File Offset: 0x002040D8
		private void frm_KCB_DSACH_CHUYENMAU_Load(object sender, EventArgs e)
		{
			this.ModifyCommand();
			DataTable dataTable = THU_VIEN_CHUNG.LayDulieuDanhmucChung("NHOM_INPHIEU_CLS", true);
			DataBinding.BindDataCombox(this.cboServicePrint, dataTable, DmucChung.Columns.Ma, DmucChung.Columns.Ten, "Tất cả", true);
			if (this.cboServicePrint.Items.Count > 0)
			{
				this.cboServicePrint.SelectedIndex = 0;
			}
			this.AllowTextChanged = true;
			this.AutocompleteBenhvien();
			this.LayDsach_DoituongKCB();
			this.LayThongtinDVu_KCB();
			this.cboTrangThai.SelectedIndex = 0;
			this.TimKiemThongTin(true);
			this.AutoloadSaveAndPrintConfig();
			this.ModifyButtonCommandRegExam();
			this.LoadLaserPrinters();
			this.m_blnHasloaded = true;
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x00205F8C File Offset: 0x0020418C
		private void LoadLaserPrinters()
		{
			if (string.IsNullOrEmpty(PropertyLib._MayInProperties.TenMayInPhieuKCB))
			{
				PropertyLib._MayInProperties.TenMayInPhieuKCB = Utility.GetDefaultPrinter();
				this.m_strDefaultLazerPrinterName = Utility.sDbnull(PropertyLib._MayInProperties.TenMayInPhieuKCB);
			}
			if (PropertyLib._KCBProperties != null)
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
					Utility.ShowMsg("Lỗi:" + ex.Message);
				}
				finally
				{
					this.m_strDefaultLazerPrinterName = Utility.sDbnull(PropertyLib._MayInProperties.TenMayInPhieuKCB);
					this.cboLaserPrinters.Text = this.m_strDefaultLazerPrinterName;
				}
			}
			if (File.Exists(Application.StartupPath + "\\CAUHINH\\chkintachphieu.txt"))
			{
				this.chkIntach.Checked = (Convert.ToInt16(File.ReadAllText(Application.StartupPath + "\\CAUHINH\\chkintachphieu.txt")) == 1);
			}
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x002060E8 File Offset: 0x002042E8
		private void LayThongtinDVu_KCB()
		{
			try
			{
				this.m_dtDanhsachDichvuKCB = THU_VIEN_CHUNG.LayDsach_Dvu_KCB("ALL", this.Args.Split(new char[]
				{
					'-'
				})[1], -1m);
				this.m_kieuKham = THU_VIEN_CHUNG.Get_KIEUKHAM("ALL", -1m);
				this.m_PhongKham = THU_VIEN_CHUNG.Get_PHONGKHAM("ALL");
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x0020617C File Offset: 0x0020437C
		private void AutocompleteMaDvu()
		{
			try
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
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x002062CC File Offset: 0x002044CC
		private void AutocompletePhongKham()
		{
			try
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
			catch
			{
			}
			finally
			{
			}
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x00206398 File Offset: 0x00204598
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
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x00206468 File Offset: 0x00204668
		private void LayDsach_DoituongKCB()
		{
			DataBinding.BindDataCombobox(this.cboObjectType, globalVariables.gv_dtDoituong, DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "---Chọn đối tượng---", true);
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x0020648C File Offset: 0x0020468C
		private void LoadChiDinh()
		{
			string maLuotkham = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
			int idBenhnhan = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
			this.m_dtChiDinhCLS = this._KCB_DANGKY.LayChiDinhCLS_KhongKham(maLuotkham, idBenhnhan, 200);
			Utility.SetDataSourceForDataGridEx(this.grdAssignDetail, this.m_dtChiDinhCLS, false, true, "1=1", "");
			this.UpdateWhanChanged();
			this.ModifycommandAssignDetail();
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x0020650C File Offset: 0x0020470C
		private void BindRegExam()
		{
			string maLuotkham = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
			int num = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
			this.m_dtDangkyPhongkham = this._KCB_DANGKY.LayDsachDvuKCB(maLuotkham, (long)num);
			Utility.SetDataSourceForDataGridEx(this.grdRegExam, this.m_dtDangkyPhongkham, false, true, "", KcbDangkyKcb.Columns.IdKham + " desc");
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x00206584 File Offset: 0x00204784
		private void UpdateWhanChanged()
		{
			foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetDataRows())
			{
				if (gridEXRow.RowType == RowType.Record)
				{
					gridEXRow.BeginEdit();
					gridEXRow.Cells["TT"].Value = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0) * Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.SoLuong].Value);
				}
			}
			this.grdList.UpdateData();
			this.m_dtChiDinhCLS.AcceptChanges();
			this.UpdateSumOfChiDinh();
		}

		// Token: 0x060010BE RID: 4286 RVA: 0x00206654 File Offset: 0x00204854
		private void UpdateSumOfChiDinh()
		{
			GridEXColumn column = this.grdAssignDetail.RootTable.Columns["TT"];
			GridEXColumn column2 = this.grdAssignDetail.RootTable.Columns[KcbChidinhclsChitiet.Columns.PhuThu];
			decimal num = Utility.DecimaltoDbnull(this.grdAssignDetail.GetTotal(column, Janus.Windows.GridEX.AggregateFunction.Sum));
			decimal num2 = Utility.DecimaltoDbnull(this.grdAssignDetail.GetTotal(column2, Janus.Windows.GridEX.AggregateFunction.Sum));
			this.txtTongChiPhi.Text = Utility.sDbnull(num);
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x002066D8 File Offset: 0x002048D8
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					if (this.m_dtDangkyPhongkham != null)
					{
						this.m_dtDangkyPhongkham.Clear();
					}
					this.objLuotkham = null;
				}
				else if (this.grdList.CurrentRow != null)
				{
					this.objLuotkham = this.CreatePatientExam();
					this.MA_DTUONG = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaDoituongKcb));
					this.txtKieuKham._Text = "";
					this.txtPhongkham._Text = "";
					this.txtIDKieuKham.Text = "-1";
					this.txtIDPkham.Text = "-1";
					this.cboKieuKham.Text = "CHỌN PHÒNG KHÁM";
					this.cboKieuKham.SelectedIndex = -1;
					this.NapThongtinDichvuKCB();
					this.cboKieuKham_SelectedIndexChanged(this.cboKieuKham, new EventArgs());
					this.BindRegExam();
					this.LoadChiDinh();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.ModifyButtonCommandRegExam();
				this.ModifyCommand();
			}
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x0020684C File Offset: 0x00204A4C
		private void ModifyCommand()
		{
			this.cmdSuaThongTinBN.Enabled = (this.cmdXoaBenhNhan.Enabled = (this.cmdThemLanKham.Enabled = Utility.isValidGrid(this.grdList)));
			this.plnAddDvuKCB.Enabled = Utility.isValidGrid(this.grdList);
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x002068A8 File Offset: 0x00204AA8
		private void grdAssignDetail_FormattingRow(object sender, RowLoadEventArgs e)
		{
			if (e.Row.RowType == RowType.TotalRow)
			{
				e.Row.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value = "Tổng cộng :";
			}
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x002068ED File Offset: 0x00204AED
		private void frm_KCB_DSACH_CHUYENMAU_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x002068F0 File Offset: 0x00204AF0
		private void txtTongChiPhi_TextChanged(object sender, EventArgs e)
		{
			Utility.FormatCurrencyHIS(this.txtTongChiPhi);
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x002068FF File Offset: 0x00204AFF
		private void cboKieuKham_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x00206944 File Offset: 0x00204B44
		private KcbDangkyKcb CreateNewRegExam()
		{
			EnumerableRowCollection<DataRow> source = from DataRow phong in this.m_dtDangkyPhongkham.AsEnumerable()
			where Utility.Int32Dbnull(phong[KcbDangkyKcb.Columns.IdDichvuKcb], -100) == Utility.Int32Dbnull(this.cboKieuKham.Value, -1)
			select phong;
			bool flag;
			if (source.Count<DataRow>() > 0)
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
				DmucKhoaphong dmucKhoaphong = new Select().From(DmucKhoaphong.Schema).Where(DmucKhoaphong.MaKhoaphongColumn).IsEqualTo(globalVariables.MA_KHOA_THIEN).ExecuteSingle<DmucKhoaphong>();
				DmucDoituongkcb dmucDoituongkcb = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(this.MA_DTUONG).ExecuteSingle<DmucDoituongkcb>();
				if (dmucDichvukcb != null)
				{
					string maLuotkham = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
					int num = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
					int num2 = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.DungTuyen), 0);
					kcbDangkyKcb.IdDichvuKcb = new short?(Utility.Int16Dbnull(dmucDichvukcb.IdDichvukcb, -1));
					kcbDangkyKcb.IdKieukham = new int?((int)dmucDichvukcb.IdKieukham);
					kcbDangkyKcb.NhomBaocao = dmucDichvukcb.NhomBaocao;
					kcbDangkyKcb.LaPhidichvukemtheo = new byte?(0);
					kcbDangkyKcb.SttKham = new short?(-1);
					kcbDangkyKcb.IdCha = new long?(-1L);
					if (this.objLuotkham != null)
					{
						kcbDangkyKcb.MadoituongGia = this.objLuotkham.MadoituongGia;
					}
					kcbDangkyKcb.DonGia = Utility.DecimaltoDbnull(dmucDichvukcb.DonGia, 0);
					kcbDangkyKcb.NguoiTao = globalVariables.UserName;
					if (dmucKhoaphong != null)
					{
						kcbDangkyKcb.IdKhoakcb = new short?(dmucKhoaphong.IdKhoaphong);
						kcbDangkyKcb.MaPhongStt = dmucKhoaphong.MaPhongStt;
					}
					if (dmucDoituongkcb != null)
					{
						kcbDangkyKcb.IdLoaidoituongkcb = new byte?(dmucDoituongkcb.IdLoaidoituongKcb);
						kcbDangkyKcb.MaDoituongkcb = dmucDoituongkcb.MaDoituongKcb;
						kcbDangkyKcb.IdDoituongkcb = new short?(dmucDoituongkcb.IdDoituongKcb);
					}
					if (Utility.Int16Dbnull(dmucDichvukcb.IdPhongkham, -1) > -1)
					{
						kcbDangkyKcb.IdPhongkham = new short?(Utility.Int16Dbnull(dmucDichvukcb.IdPhongkham, -1));
					}
					else
					{
						kcbDangkyKcb.IdPhongkham = new short?(Utility.Int16Dbnull(this.txtIDPkham.Text, -1));
					}
					if (Utility.Int32Dbnull(dmucDichvukcb.IdBacsy) > 0)
					{
						kcbDangkyKcb.IdBacsikham = new short?(Utility.Int16Dbnull(dmucDichvukcb.IdBacsy));
					}
					else
					{
						kcbDangkyKcb.IdBacsikham = new short?(globalVariables.gv_intIDNhanvien);
					}
					kcbDangkyKcb.PhuThu = new decimal?(THU_VIEN_CHUNG.IsBaoHiem(this.objLuotkham.IdLoaidoituongKcb) ? ((num2 == 1) ? Utility.DecimaltoDbnull(dmucDichvukcb.PhuthuDungtuyen) : Utility.DecimaltoDbnull(dmucDichvukcb.PhuthuTraituyen)) : 0m);
					kcbDangkyKcb.NgayDangky = new DateTime?(globalVariables.SysDate);
					kcbDangkyKcb.IdBenhnhan = (long)num;
					kcbDangkyKcb.TrangthaiThanhtoan = 0;
					kcbDangkyKcb.TrangthaiHuy = new byte?(0);
					kcbDangkyKcb.Noitru = new byte?(0);
					kcbDangkyKcb.TrangthaiIn = new byte?(0);
					kcbDangkyKcb.TuTuc = new byte?(Utility.ByteDbnull(dmucDichvukcb.TuTuc, 0));
					kcbDangkyKcb.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
					kcbDangkyKcb.TenDichvuKcb = this.cboKieuKham.Text;
					kcbDangkyKcb.NgayTiepdon = new DateTime?(globalVariables.SysDate);
					kcbDangkyKcb.IpMaytao = globalVariables.gv_strIPAddress;
					kcbDangkyKcb.TenMaytao = globalVariables.gv_strComputerName;
					kcbDangkyKcb.MaLuotkham = maLuotkham;
					if (THU_VIEN_CHUNG.IsNgoaiGio())
					{
						kcbDangkyKcb.KhamNgoaigio = new byte?(1);
						kcbDangkyKcb.DonGia = Utility.DecimaltoDbnull(dmucDichvukcb.DongiaNgoaigio, 0);
						kcbDangkyKcb.PhuThu = new decimal?(Utility.Byte2Bool(this.objLuotkham.DungTuyen) ? Utility.DecimaltoDbnull(dmucDichvukcb.PhuthuNgoaigio, 0) : Utility.DecimaltoDbnull(dmucDichvukcb.PhuthuDungtuyen));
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
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHGIAKHAM_THONGTU37", "0", false) == "1")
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

		// Token: 0x060010C6 RID: 4294 RVA: 0x00206E34 File Offset: 0x00205034
		private void ProcessData()
		{
			long num = -1L;
			if (this.objLuotkham == null)
			{
				this.objLuotkham = this.CreatePatientExam();
			}
			if (this.objLuotkham != null)
			{
				KcbDangkyKcb kcbDangkyKcb = this.CreateNewRegExam();
				if (kcbDangkyKcb != null)
				{
					kcbDangkyKcb.MaLuotkham = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
					kcbDangkyKcb.IdBenhnhan = (long)Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
					ActionResult actionResult = this._KCB_DANGKY.InsertRegExam(kcbDangkyKcb, this.objLuotkham, ref num, Utility.Int32Dbnull(this.cboKieuKham.Value));
					if (actionResult == ActionResult.Success)
					{
						if (this.m_dtDangkyPhongkham != null)
						{
							this.BindRegExam();
							Utility.GonewRowJanus(this.grdRegExam, KcbDangkyKcb.Columns.IdKham, num.ToString());
							this.cmdInPhieuKham.Focus();
						}
						this.cboKieuKham.Text = "CHỌN PHÒNG KHÁM";
						this.cboKieuKham.SelectedIndex = -1;
						this.txtKieuKham.Clear();
						this.txtPhongkham.Clear();
						this.txtIDPkham.Text = "-1";
						this.txtIDKieuKham.Text = "-1";
						this.txtExamtypeCode.Text = "-1";
						this.m_dtDangkyPhongkham.AcceptChanges();
					}
					if (actionResult == ActionResult.Error)
					{
						Utility.ShowMsg("Lỗi trong quá trình cập nhập thông tin ", "Thông báo lỗi", MessageBoxIcon.Hand);
					}
				}
			}
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x00206FC4 File Offset: 0x002051C4
		private void cmdAddDvuKCB_Click(object sender, EventArgs e)
		{
			if (Utility.Int32Dbnull(this.cboKieuKham.Value) <= -1)
			{
				Utility.ShowMsg("Bạn phải chọn dịch vụ khám cần thêm cho bệnh nhân", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				DmucDichvukcb dmucDichvukcb = ReadOnlyRecord<DmucDichvukcb>.FetchByID(Utility.Int32Dbnull(this.cboKieuKham.Value));
				if (dmucDichvukcb != null)
				{
					Utility.SetMsg(this.lblDonGia, Utility.sDbnull(dmucDichvukcb.DonGia), true);
					Utility.SetMsg(this.lblPhuThu, Utility.sDbnull((Utility.Int32Dbnull(this.objLuotkham.DungTuyen.Value, 0) == 1) ? dmucDichvukcb.PhuthuDungtuyen : dmucDichvukcb.PhuthuTraituyen), true);
					if (this.m_dtDangkyPhongkham.Select(KcbDangkyKcb.Columns.IdPhongkham + "=" + dmucDichvukcb.IdPhongkham).GetLength(0) <= 0)
					{
						this.ProcessData();
					}
					else if (Utility.AcceptQuestion("Bệnh nhân đã được đăng ký khám chữa bệnh tại phòng khám này. Bạn có muốn tiếp tục đăng ký dịch vụ KCB mới vừa chọn hay không?", "Thông báo", true))
					{
						this.ProcessData();
					}
				}
			}
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x002070EC File Offset: 0x002052EC
		private KcbLuotkham CreatePatientExam()
		{
			string val = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
			int num = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
			KcbLuotkham kcbLuotkham = new KcbLuotkham();
			SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(val).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(num);
			return sqlQuery.ExecuteSingle<KcbLuotkham>();
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x00207170 File Offset: 0x00205370
		private KcbDanhsachBenhnhan CreatePatientInfo()
		{
			int num = Utility.Int32Dbnull(this.grdList.GetValue(KcbDanhsachBenhnhan.Columns.IdBenhnhan));
			KcbDanhsachBenhnhan kcbDanhsachBenhnhan = new KcbDanhsachBenhnhan();
			SqlQuery sqlQuery = new Select().From(KcbDanhsachBenhnhan.Schema).Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan).IsEqualTo(num);
			return sqlQuery.ExecuteSingle<KcbDanhsachBenhnhan>();
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x002071CC File Offset: 0x002053CC
		private void ModifycommandAssignDetail()
		{
			try
			{
				this.cmdSuaChiDinh.Enabled = Utility.isValidGrid(this.grdAssignDetail);
				this.cmdXoaChiDinh.Enabled = (this.grdAssignDetail.GetCheckedRows().Length > 0);
				this.cmdPrintAssign.Enabled = Utility.isValidGrid(this.grdAssignDetail);
				this.chkIntach.Enabled = this.cmdPrintAssign.Enabled;
				this.cboServicePrint.Enabled = this.cmdPrintAssign.Enabled;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x00207284 File Offset: 0x00205484
		private void cmdThemChiDinh_Click(object sender, EventArgs e)
		{
			KcbLuotkham kcbLuotkham = this.CreatePatientExam();
			KcbDanhsachBenhnhan objBenhnhan = this.CreatePatientInfo();
			if (kcbLuotkham != null)
			{
				frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("-GOI,-TIEN,-CHIPHITHEM", 0);
				frm_KCB_CHIDINH_CLS.Exam_ID = -1;
				frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-100";
				frm_KCB_CHIDINH_CLS.objLuotkham = kcbLuotkham;
				frm_KCB_CHIDINH_CLS.objBenhnhan = objBenhnhan;
				frm_KCB_CHIDINH_CLS.txtidkham.Text = Utility.sDbnull(this.grdRegExam.GetValue("id_kham"), -1);
				frm_KCB_CHIDINH_CLS.m_eAction = action.Insert;
				frm_KCB_CHIDINH_CLS.HosStatus = 0;
				frm_KCB_CHIDINH_CLS.ShowDialog();
				if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
				{
					this.LoadChiDinh();
					this.UpdateSumOfChiDinh();
				}
				this.ModifycommandAssignDetail();
			}
			this.ModifyCommand();
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x00207344 File Offset: 0x00205544
		private bool InValiUpdateChiDinh()
		{
			int num = Utility.Int32Dbnull(this.grdAssignDetail.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), "-1");
			SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChidinh).IsEqualTo(num).And(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan).IsGreaterThanOrEqualTo(1);
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.ShowMsg("Phiếu chỉ định này đã thanh toán, Bạn không được phép sửa(Có thể liên hệ với Quầy thanh toán để hủy thanh toán trước khi sửa lại)", "Thông báo");
				this.cmdThemChiDinh.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x002073E0 File Offset: 0x002055E0
		private void cmdSuaChiDinh_Click(object sender, EventArgs e)
		{
			try
			{
				KcbLuotkham kcbLuotkham = this.CreatePatientExam();
				KcbDanhsachBenhnhan objBenhnhan = this.CreatePatientInfo();
				if (kcbLuotkham != null)
				{
					if (!this.InValiUpdateChiDinh())
					{
						return;
					}
					frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("-GOI,-TIEN", 0);
					frm_KCB_CHIDINH_CLS.HosStatus = 0;
					frm_KCB_CHIDINH_CLS.Exam_ID = Utility.Int32Dbnull(-1, -1);
					frm_KCB_CHIDINH_CLS.objLuotkham = this.CreatePatientExam();
					frm_KCB_CHIDINH_CLS.objBenhnhan = objBenhnhan;
					frm_KCB_CHIDINH_CLS.m_eAction = action.Update;
					frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = Utility.sDbnull(this.grdAssignDetail.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), "-1");
					frm_KCB_CHIDINH_CLS.ShowDialog();
					if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
					{
						this.LoadChiDinh();
						this.UpdateSumOfChiDinh();
					}
					this.ModifycommandAssignDetail();
				}
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x002074EC File Offset: 0x002056EC
		private bool InValiAssign()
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
					int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
					SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).And(KcbChidinhclsChitiet.Columns.NguoiTao).IsNotEqualTo(globalVariables.UserName);
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Trong các chỉ định bạn chọn xóa, có một số chỉ định được kê bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các chỉ định do chính bạn kê để thực hiện xóa");
						return false;
					}
				}
				foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
				{
					int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
					SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).And(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1);
					if (sqlQuery.GetRecordCount() > 0)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					Utility.ShowMsg("Chỉ định bạn chọn đã được thanh toán nên bạn không thể xóa. Đề nghị kiểm tra lại");
					result = false;
				}
				else
				{
					foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
					{
						int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
						SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).And(KcbChidinhclsChitiet.Columns.TrangThai).IsGreaterThanOrEqualTo(1);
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

		// Token: 0x060010CF RID: 4303 RVA: 0x00207780 File Offset: 0x00205980
		private void PerforActionDeleteAssign()
		{
			foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
			{
				int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
				int num2 = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChidinh].Value, -1);
				this._KCB_CHIDINH_CANLAMSANG.XoaChiDinhCLSChitiet((long)num);
				gridEXRow.Delete();
				this.m_dtChiDinhCLS.AcceptChanges();
			}
			this.UpdateSumOfChiDinh();
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x002079BC File Offset: 0x00205BBC
		private void cmdXoaChiDinh_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.InValiAssign())
				{
					string[] value = (from chidinh in this.grdAssignDetail.GetCheckedRows().AsEnumerable<GridEXRow>()
					let x = Utility.sDbnull(chidinh.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value)
					select x).ToArray<string>();
					string arg = string.Join("; ", value);
					string msg = string.Format("Bạn có muốn xóa thông tin chỉ đinh {0} \n đang chọn không", arg);
					if (Utility.AcceptQuestion(msg, "Thông báo", true))
					{
						this.PerforActionDeleteAssign();
						this.ModifycommandAssignDetail();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x00207AA8 File Offset: 0x00205CA8
		private void grdAssignDetail_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
			this.ModifycommandAssignDetail();
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x00207AB2 File Offset: 0x00205CB2
		private void grdAssignDetail_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
			this.ModifycommandAssignDetail();
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x00207ABC File Offset: 0x00205CBC
		private void txtTongChiPhiKham_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x00207AC0 File Offset: 0x00205CC0
		private void cmdThemMoiBN_Click(object sender, EventArgs e)
		{
			try
			{
				frm_KCB_DANGKY frm_KCB_DANGKY = new frm_KCB_DANGKY(this.Args);
				frm_KCB_DANGKY.MEnAction = action.Insert;
				frm_KCB_DANGKY.m_dtPatient = this.m_dtPatient;
				this.myTrace.FunctionID = globalVariables.FunctionID;
				this.myTrace.FunctionName = globalVariables.FunctionName;
				frm_KCB_DANGKY.myTrace = this.myTrace;
				frm_KCB_DANGKY._OnActionSuccess += this.frm__OnActionSuccess;
				frm_KCB_DANGKY.grdList = this.grdList;
				frm_KCB_DANGKY.ShowDialog();
				if (!frm_KCB_DANGKY.MBlnCancel)
				{
					this.UpdateGroup();
					this.grdList_SelectionChanged(this.grdList, new EventArgs());
				}
				this.ModifyCommand();
				this.ModifycommandAssignDetail();
				this.ModifyButtonCommandRegExam();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x00207BAC File Offset: 0x00205DAC
		private void frm__OnActionSuccess()
		{
			this.UpdateGroup();
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x00207BB8 File Offset: 0x00205DB8
		private void cmdThemLanKham_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					Utility.ShowMsg("Bạn phải chọn bệnh nhân để thêm lượt khám mới");
				}
				else
				{
					DataTable dataTable = this._KCB_DANGKY.KcbLaythongtinBenhnhan(Utility.Int64Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan)));
					if (dataTable != null && Utility.ByteDbnull(dataTable.Rows[0][KcbLuotkham.Columns.TrangthaiNoitru], 0) > 0 && Utility.ByteDbnull(dataTable.Rows[0][KcbLuotkham.Columns.TrangthaiNoitru], 0) < 4)
					{
						Utility.ShowMsg("Bệnh nhân đang ở trạng thái nội trú và chưa ra viện nên không thể thêm lần khám mới. Đề nghị bạn xem lại");
					}
					else
					{
						frm_KCB_DANGKY frm_KCB_DANGKY = new frm_KCB_DANGKY(this.Args);
						frm_KCB_DANGKY.txtMaBN.Text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
						frm_KCB_DANGKY.txtMaLankham.Text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
						frm_KCB_DANGKY.txtMaBN.Enabled = false;
						frm_KCB_DANGKY._mabenhnhan = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
						frm_KCB_DANGKY.Maluotkham = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
						this.myTrace.FunctionID = globalVariables.FunctionID;
						this.myTrace.FunctionName = globalVariables.FunctionName;
						frm_KCB_DANGKY.myTrace = this.myTrace;
						frm_KCB_DANGKY.MEnAction = action.Add;
						frm_KCB_DANGKY._OnActionSuccess += this.frm__OnActionSuccess;
						frm_KCB_DANGKY.m_dtPatient = this.m_dtPatient;
						frm_KCB_DANGKY.grdList = this.grdList;
						frm_KCB_DANGKY.ShowDialog();
						if (!frm_KCB_DANGKY.MBlnCancel)
						{
							this.UpdateGroup();
							this.grdList_SelectionChanged(this.grdList, new EventArgs());
							THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Thêm lần khám của bệnh nhân có mã lượt khám là: {0}, và mã bệnh nhân là {1}", this.objLuotkham.MaLuotkham, this.objLuotkham.IdBenhnhan), action.Insert, "UI");
						}
						this.ModifyCommand();
						this.ModifycommandAssignDetail();
						this.ModifyButtonCommandRegExam();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x00207E1C File Offset: 0x0020601C
		private void cmdSuaThongTinBN_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					Utility.ShowMsg("Bạn phải chọn ít nhất 1 bệnh nhân để sửa thông tin");
				}
				else
				{
					SqlQuery sqlQuery = new Select().From(KcbThanhtoan.Schema).Where(KcbThanhtoan.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham)));
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Bệnh nhân này đã được thanh toán! Bạn cần thực hiện hủy thanh toán để tiếp tục chức năng");
					}
					else
					{
						frm_KCB_DANGKY frm_KCB_DANGKY = new frm_KCB_DANGKY(this.Args);
						frm_KCB_DANGKY.txtMaBN.Text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
						frm_KCB_DANGKY.txtMaLankham.Text = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
						frm_KCB_DANGKY._mabenhnhan = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
						frm_KCB_DANGKY.Maluotkham = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
						frm_KCB_DANGKY.txtMaBN.Enabled = false;
						frm_KCB_DANGKY.txtMaLankham.Enabled = false;
						this.myTrace.FunctionID = globalVariables.FunctionID;
						this.myTrace.FunctionName = globalVariables.FunctionName;
						frm_KCB_DANGKY.myTrace = this.myTrace;
						frm_KCB_DANGKY._OnActionSuccess += this.frm__OnActionSuccess;
						frm_KCB_DANGKY.MEnAction = action.Update;
						frm_KCB_DANGKY.m_dtPatient = this.m_dtPatient;
						frm_KCB_DANGKY.grdList = this.grdList;
						frm_KCB_DANGKY.ShowDialog();
						if (!frm_KCB_DANGKY.MBlnCancel)
						{
							this.UpdateGroup();
							this.grdList_SelectionChanged(this.grdList, new EventArgs());
							THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Sửa bệnh nhân có mã lượt khám là: {0}, và mã bệnh nhân là {1}", Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham)), Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan))), action.Update, "UI");
						}
						this.ModifyCommand();
						this.ModifycommandAssignDetail();
						this.ModifyButtonCommandRegExam();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x00208068 File Offset: 0x00206268
		private void cboKieuKham_TextChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.cboKieuKham.Text) && this.m_blnHasloaded)
			{
				this.cboKieuKham.DroppedDown = true;
			}
			else
			{
				this.cboKieuKham.DroppedDown = false;
			}
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x002080C0 File Offset: 0x002062C0
		private void cmdXoaKham_Click(object sender, EventArgs e)
		{
			if (!Utility.isValidGrid(this.grdList))
			{
				Utility.ShowMsg("Bạn phải chọn ít nhất 1 bệnh nhân để xóa khám");
			}
			else if (this.IsValidData())
			{
				if (Utility.AcceptQuestion("Bạn có muốn thực hiện việc xóa thông tin khám đang chọn không ?", "Thông báo", true))
				{
					this.HuyThamKham();
				}
				this.ModifyButtonCommandRegExam();
			}
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x0020814C File Offset: 0x0020634C
		private void HuyThamKham()
		{
			if (this.grdRegExam.CurrentRow != null)
			{
				int num = Utility.Int32Dbnull(this.grdRegExam.CurrentRow.Cells[KcbDangkyKcb.Columns.IdKham].Value, -1);
				if (Utility.AcceptQuestion("Bạn muốn hủy dịch vụ khám đang chọn ", "Thông báo", true))
				{
					ActionResult actionResult = this._KCB_DANGKY.PerformActionDeleteRegExam(num);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							DataRow[] array = this.m_dtDangkyPhongkham.Select(string.Concat(new object[]
							{
								KcbDangkyKcb.Columns.IdKham,
								"=",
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
									DataRow[] array2 = this.m_dtDangkyPhongkham.Select(KcbDangkyKcb.Columns.IdKham + "=" + list[i - 1]);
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

		// Token: 0x060010DB RID: 4315 RVA: 0x0020831C File Offset: 0x0020651C
		private void ModifyButtonCommandRegExam()
		{
			if (Utility.isValidGrid(this.grdRegExam))
			{
				this.cmdXoaKham.Enabled = (Utility.Int32Dbnull(this.grdRegExam.GetValue(KcbDangkyKcb.Columns.TrangthaiThanhtoan), 0) == 0);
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

		// Token: 0x060010DC RID: 4316 RVA: 0x00208501 File Offset: 0x00206701
		private void cmdInPhieuKham_Click(object sender, EventArgs e)
		{
			this.InPhieu();
			this.ModifyButtonCommandRegExam();
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x00208514 File Offset: 0x00206714
		private void Try2CreateFolder()
		{
			try
			{
				if (!Directory.Exists(Path.GetDirectoryName(this.strSaveandprintPath)))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(this.strSaveandprintPath));
				}
			}
			catch
			{
			}
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x00208564 File Offset: 0x00206764
		private void AutoloadSaveAndPrintConfig()
		{
			try
			{
				this.Try2CreateFolder();
				if (File.Exists(this.strSaveandprintPath1))
				{
					using (StreamReader streamReader = new StreamReader(this.strSaveandprintPath1))
					{
						if (streamReader.ReadLine().Trim() != "")
						{
							this.m_strDefaultLazerPrinterName = streamReader.ReadLine().Trim();
							streamReader.BaseStream.Flush();
							streamReader.Close();
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x0020862C File Offset: 0x0020682C
		private void InPhieu()
		{
			try
			{
				if (this.grdRegExam.GetDataRows().Count<GridEXRow>() > 0 && this.grdRegExam.CurrentRow.RowType == RowType.Record)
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
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi in phiếu khám\n" + ex.Message);
			}
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x002086C0 File Offset: 0x002068C0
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

		// Token: 0x060010E1 RID: 4321 RVA: 0x00208808 File Offset: 0x00206A08
		private void InPhieuKCB()
		{
			string text = "";
			string text2 = "";
			ReportDocument report = Utility.GetReport("tiepdon_PHIEUKHAM_NHIET", ref text, ref text2);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview("IN PHIẾU KHÁM", report, true, true);
				int keyValue = this.GetrealRegID();
				try
				{
					KcbDangkyKcb kcbDangkyKcb = ReadOnlyRecord<KcbDangkyKcb>.FetchByID(keyValue);
					short? idPhongkham = kcbDangkyKcb.IdPhongkham;
					DmucKhoaphong dmucKhoaphong = ReadOnlyRecord<DmucKhoaphong>.FetchByID((idPhongkham != null) ? new int?((int)idPhongkham.GetValueOrDefault()) : null);
					Utility.SetParameterValue(report, "PHONGKHAM", Utility.sDbnull(dmucKhoaphong.MaKhoaphong));
					Utility.SetParameterValue(report, "STT", Utility.sDbnull(kcbDangkyKcb.SttKham, ""));
					Utility.SetParameterValue(report, "BENHAN", Utility.sDbnull(this.grdList.CurrentRow.Cells[KcbLuotkham.Columns.MaLuotkham].Value, ""));
					Utility.SetParameterValue(report, "TENBN", Utility.sDbnull(this.grdList.CurrentRow.Cells[KcbDanhsachBenhnhan.Columns.TenBenhnhan].Value, ""));
					Utility.SetParameterValue(report, "GT_TUOI", Utility.sDbnull(this.grdList.CurrentRow.Cells[KcbDanhsachBenhnhan.Columns.GioiTinh].Value, "") + " - " + Utility.sDbnull(this.grdList.CurrentRow.Cells["Tuoi"].Value, "") + " tuổi");
					string pVal = "Không có thẻ";
					string pVal2 = "Không có hạn";
					if (Utility.sDbnull(this.grdList.CurrentRow.Cells[KcbLuotkham.Columns.MaDoituongKcb].Value) == "BHYT")
					{
						pVal = Utility.sDbnull(this.grdList.CurrentRow.Cells[KcbLuotkham.Columns.MatheBhyt].Value, "Không có thẻ");
						pVal2 = Utility.sDbnull(this.grdList.CurrentRow.Cells[KcbLuotkham.Columns.NgayketthucBhyt].Value);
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
				catch (Exception ex)
				{
					Utility.ShowMsg("Có lỗi trong quá trình in phiếu khám-->\n" + ex.Message);
				}
				finally
				{
					Utility.FreeMemory(report);
				}
			}
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x00208B68 File Offset: 0x00206D68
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
				DataTable dataTable = this._KCB_DANGKY.LayThongtinInphieuKcb(num);
				Utility.CreateBarcodeData(ref dataTable, Utility.sDbnull(this.grdRegExam.GetValue(KcbDangkyKcb.Columns.MaLuotkham)));
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy bản ghi nào", "Thông báo");
				}
				else
				{
					KcbLuotkham kcbLuotkham = this.CreatePatientExam();
					if (kcbLuotkham != null)
					{
						KcbInphieu.INPHIEU_KHAM(Utility.sDbnull(kcbLuotkham.MaDoituongKcb), dataTable, "PHIẾU KHÁM BỆNH", (this.cboA4.Text == "A5") ? "A5" : "A4");
					}
				}
			}
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x00208D38 File Offset: 0x00206F38
		private KcbThanhtoan CreatePayment()
		{
			KcbLuotkham kcbLuotkham = this.CreatePatientExam();
			KcbThanhtoan kcbThanhtoan = new KcbThanhtoan();
			if (kcbLuotkham != null)
			{
				kcbThanhtoan.IdThanhtoan = -1L;
				kcbThanhtoan.MaLuotkham = Utility.sDbnull(kcbLuotkham.MaLuotkham);
				kcbThanhtoan.IdBenhnhan = (long)Utility.Int32Dbnull(kcbLuotkham.IdBenhnhan, -1);
				kcbThanhtoan.NgayThanhtoan = globalVariables.SysDate;
				kcbThanhtoan.IdNhanvienThanhtoan = (int)globalVariables.gv_intIDNhanvien;
				kcbThanhtoan.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
				kcbThanhtoan.KieuThanhtoan = 0;
				kcbThanhtoan.TrangthaiIn = new int?(0);
				kcbThanhtoan.NgayIn = null;
				kcbThanhtoan.NguoiIn = string.Empty;
				kcbThanhtoan.NgayTonghop = null;
				kcbThanhtoan.NguoiTonghop = string.Empty;
				kcbThanhtoan.NgayChot = null;
				kcbThanhtoan.TrangthaiChot = new byte?(0);
				kcbThanhtoan.TongTien = 0m;
				kcbThanhtoan.BnhanChitra = -1m;
				kcbThanhtoan.NoiTru = 0;
				kcbThanhtoan.BhytChitra = -1m;
				kcbThanhtoan.TileChietkhau = 0m;
				kcbThanhtoan.KieuChietkhau = "%";
				kcbThanhtoan.TongtienChietkhau = 0m;
				kcbThanhtoan.TongtienChietkhauChitiet = new decimal?(0m);
				kcbThanhtoan.TongtienChietkhauHoadon = new decimal?(0m);
				kcbThanhtoan.MaLydoChietkhau = "";
				kcbThanhtoan.NgayTao = globalVariables.SysDate;
				kcbThanhtoan.NguoiTao = globalVariables.UserName;
				kcbThanhtoan.IpMaytao = globalVariables.gv_strIPAddress;
				kcbThanhtoan.TenMaytao = globalVariables.gv_strComputerName;
				kcbThanhtoan.MaPttt = "TM";
			}
			return kcbThanhtoan;
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x00208EF0 File Offset: 0x002070F0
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

		// Token: 0x060010E5 RID: 4325 RVA: 0x00209054 File Offset: 0x00207254
		private KcbThanhtoanChitiet[] Taodulieuthanhtoanchitiet(ref List<int> lstRegID)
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
				if (Utility.Int32Dbnull(dataRow[KcbDangkyKcb.Columns.IdThanhtoan], -1) <= 0)
				{
					KcbThanhtoanChitiet kcbThanhtoanChitiet = new KcbThanhtoanChitiet();
					kcbThanhtoanChitiet.IdThanhtoan = -1L;
					kcbThanhtoanChitiet.IdChitiet = -1L;
					kcbThanhtoanChitiet.TinhChiphi = new byte?(1);
					if (!lstRegID.Contains(item))
					{
						lstRegID.Add(item);
					}
					kcbThanhtoanChitiet.PtramBhyt = this.objLuotkham.PtramBhyt.Value;
					kcbThanhtoanChitiet.SoLuong = new decimal?(1m);
					kcbThanhtoanChitiet.BnhanChitra = -1m;
					kcbThanhtoanChitiet.BhytChitra = -1m;
					kcbThanhtoanChitiet.DonGia = Utility.DecimaltoDbnull(dataRow[KcbDangkyKcb.Columns.DonGia], 0);
					kcbThanhtoanChitiet.PhuThu = Utility.DecimaltoDbnull(dataRow[KcbDangkyKcb.Columns.PhuThu], 0);
					kcbThanhtoanChitiet.TuTuc = Utility.ByteDbnull(dataRow[KcbDangkyKcb.Columns.TuTuc], 0);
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
					kcbThanhtoanChitiet.MaDoituongKcb = this.objLuotkham.MaDoituongKcb;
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
			}
			return list.ToArray();
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x002094A4 File Offset: 0x002076A4
		private void HuyThanhtoan()
		{
			try
			{
				string lydohuy = "";
				if (Utility.isValidGrid(this.grdRegExam))
				{
					if (this.objLuotkham == null)
					{
						this.objLuotkham = this.CreatePatientExam();
					}
					if (this.objLuotkham == null)
					{
						Utility.ShowMsg("Không lấy được thông tin bệnh nhân dựa vào dữ liệu trên lưới danh sách bệnh nhân. Liên hệ bộ phận IT để được trợ giúp");
					}
					else if (Utility.Int32Dbnull(this.objLuotkham.TrangthaiNoitru, 0) >= Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CHAN_THANHTOANNGOAITRU", "2", false), 2))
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
									frm_HuyThanhtoan.objLuotkham = this.objLuotkham;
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
									ActionResult actionResult = new KCB_THANHTOAN().HuyThanhtoan(ReadOnlyRecord<KcbThanhtoan>.FetchByID(num), this.objLuotkham, lydohuy, Utility.Int32Dbnull(this.grdRegExam.CurrentRow.Cells[KcbThanhtoan.Columns.IdHdonLog], -1), huyBienlai);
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

		// Token: 0x060010E7 RID: 4327 RVA: 0x00209A20 File Offset: 0x00207C20
		private void Thanhtoan()
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				if (this.grdRegExam.RowCount <= 0)
				{
					Utility.ShowMsg("Chọn phòng khám để thanh toán,Mời bạn xem lại", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					int num = Utility.Int32Dbnull(this.grdRegExam.GetValue(KcbDangkyKcb.Columns.IdKham));
					SqlQuery sqlQuery = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(num).And(KcbDangkyKcb.Columns.TrangthaiThanhtoan).IsEqualTo(1);
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Bản ghi này đã thanh toán,Mời bạn xem lại", "Thông báo", MessageBoxIcon.Exclamation);
					}
					else if (!PropertyLib._KCBProperties.Hoitruockhithanhtoan || Utility.AcceptQuestion("Bạn có muốn thực hiện việc thanh toán khám bệnh cho bệnh nhân không ?", "Thông báo", true))
					{
						int num2 = -1;
						this.objLuotkham = this.CreatePatientExam();
						if (Utility.Int32Dbnull(this.objLuotkham.TrangthaiNoitru, 0) >= Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CHAN_THANHTOANNGOAITRU", "2", false), 2))
						{
							Utility.ShowMsg("Bệnh nhân này đã ở trạng thái nội trú nên hệ thống không cho phép hủy thanh toán ngoại trú nữa");
						}
						else
						{
							KcbThanhtoan kcbThanhtoan = this.CreatePayment();
							List<int> list = new List<int>();
							decimal d = 0m;
							string message = "";
							ActionResult actionResult = new KCB_THANHTOAN().ThanhtoanChiphiDvuKcb(kcbThanhtoan, this.objLuotkham, this.Taodulieuthanhtoanchitiet(ref list).ToList<KcbThanhtoanChitiet>(), ref num2, -1L, false, ref d, ref message);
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
											new INPHIEU_THANHTOAN_NGOAITRU().InBienlai(false, num2, this.objLuotkham);
										}
									}
									Utility.SetMsg(this.lblMsg, "Thanh toán thành công", false);
								}
							}
							else
							{
								Utility.SetMsg(this.lblMsg, "Lỗi khi thanh toán", true);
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

		// Token: 0x060010E8 RID: 4328 RVA: 0x00209DC4 File Offset: 0x00207FC4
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
				IdBenhnhan = new long?(objPayment.IdBenhnhan),
				MaLuotkham = objPayment.MaLuotkham,
				TaikhoanCo = "",
				TaikhoanNo = "",
				LydoNop = "Thu phí KCB bệnh nhân",
				NguoiTao = globalVariables.UserName,
				NgayTao = globalVariables.SysDate
			};
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x00209EB8 File Offset: 0x002080B8
		private void InHoadon(int _Payment_ID)
		{
			try
			{
				KcbThanhtoan kcbThanhtoan = new Select().From(KcbThanhtoan.Schema).Where(KcbThanhtoan.IdThanhtoanColumn).IsEqualTo(_Payment_ID).ExecuteSingle<KcbThanhtoan>();
				if (kcbThanhtoan == null)
				{
					Utility.ShowMsg("Không lấy được thông tin hóa đơn thanh toán", "Thông báo lỗi", MessageBoxIcon.Exclamation);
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
							new INPHIEU_THANHTOAN_NGOAITRU().IN_HOADON(_Payment_ID);
						}
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá trình in hóa đơn", "Thông báo lỗi", MessageBoxIcon.Exclamation);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi trong quá trình in hóa đơn\n" + ex.Message, "Thông báo lỗi");
			}
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x00209FAC File Offset: 0x002081AC
		private void cmdThanhToanKham_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdRegExam))
			{
				if (Utility.sDbnull(this.cmdThanhToanKham.Tag, "ABCD") == "TT")
				{
					this.Thanhtoan();
				}
				else
				{
					this.HuyThanhtoan();
				}
			}
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x0020A004 File Offset: 0x00208204
		private void grdRegExam_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == "colDelete")
			{
				if (!this.IsValidData())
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
					this.Thanhtoan();
				}
				else
				{
					this.HuyThanhtoan();
				}
			}
		}

		// Token: 0x060010EC RID: 4332 RVA: 0x0020A0C0 File Offset: 0x002082C0
		private bool IsValidData()
		{
			bool result;
			if (!Utility.isValidGrid(this.grdRegExam))
			{
				result = false;
			}
			else if (this.grdRegExam.CurrentRow == null)
			{
				result = false;
			}
			else
			{
				int keyValue = Utility.Int32Dbnull(this.grdRegExam.CurrentRow.Cells[KcbDangkyKcb.Columns.IdKham].Value, -1);
				string val = Utility.sDbnull(this.grdList.CurrentRow.Cells[KcbDangkyKcb.Columns.MaLuotkham].Value, -1);
				int num = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[KcbDangkyKcb.Columns.IdBenhnhan].Value, -1);
				KcbDangkyKcb kcbDangkyKcb = ReadOnlyRecord<KcbDangkyKcb>.FetchByID(keyValue);
				if (kcbDangkyKcb != null)
				{
					if (Utility.Int32Dbnull(kcbDangkyKcb.TrangthaiThanhtoan, 0) > 0)
					{
						Utility.ShowMsg("Đăng ký khám đang chọn đã thanh toán, Bạn không thể xóa", "Thông báo");
						this.grdRegExam.Focus();
						return false;
					}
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
						return true;
					}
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
				}
				result = true;
			}
			return result;
		}

		// Token: 0x060010ED RID: 4333 RVA: 0x0020A47C File Offset: 0x0020867C
		private void frm_KCB_DSACH_CHUYENMAU_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F11)
			{
				Utility.ShowMsg(base.ActiveControl.Name);
			}
			if (e.KeyCode == Keys.F3)
			{
				this.cmdTimKiem.PerformClick();
			}
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.F1)
			{
				this.tabChiDinh.SelectedTab = this.Tabpagedangky;
			}
			if (e.KeyCode == Keys.F2)
			{
				this.tabChiDinh.SelectedTab = this.tabPageChiDinh;
			}
			if (e.KeyCode == Keys.N && e.Control)
			{
				this.cmdThemMoiBN.PerformClick();
			}
			if (e.KeyCode == Keys.U && e.Control)
			{
				this.cmdSuaThongTinBN.PerformClick();
			}
			if (e.KeyCode == Keys.D && e.Control)
			{
				this.cmdXoaBenhNhan.PerformClick();
			}
			if (e.KeyCode == Keys.K && e.Control)
			{
				this.cmdThemLanKham.PerformClick();
			}
		}

		// Token: 0x060010EE RID: 4334 RVA: 0x0020A5E4 File Offset: 0x002087E4
		private void cmdXoaBenhNhan_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					Utility.ShowMsg("Bạn phải chọn ít nhất 1 bệnh nhân để xóa");
				}
				else
				{
					string text = "";
					string text2 = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham), "");
					int num = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
					if (this.IsValidDeleteData())
					{
						if (Utility.AcceptQuestion("Bạn có muốn xóa thông tin lần khám này không", "Thông báo", true))
						{
							this.myTrace.FunctionID = globalVariables.FunctionID;
							this.myTrace.FunctionName = globalVariables.FunctionName;
							switch (this._KCB_DANGKY.PerformActionDeletePatientExam(this.myTrace, text2, num, ref text))
							{
							case ActionResult.Error:
								Utility.ShowMsg("Có lỗi trong quá trình xóa thông tin", "Thông báo");
								break;
							case ActionResult.Exception:
								if (text != "")
								{
									Utility.ShowMsg(text);
								}
								else
								{
									Utility.ShowMsg("Bệnh nhân đã có thông tin chỉ định dịch vụ hoặc đơn thuốc... /n bạn không thể xóa lần khám này", "Thông báo");
								}
								break;
							case ActionResult.Success:
								this.grdList.CurrentRow.BeginEdit();
								this.grdList.CurrentRow.Delete();
								this.grdList.CurrentRow.EndEdit();
								this.grdList.UpdateData();
								this.grdList_SelectionChanged(this.grdList, e);
								this.m_dtPatient.AcceptChanges();
								this.UpdateGroup();
								THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Xóa bệnh nhân có mã lượt khám là: {0}, và mã bệnh nhân là {1}", text2, num), action.Delete, "UI");
								break;
							}
						}
						this.ModifyButtonCommandRegExam();
						this.ModifyCommand();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				GC.Collect();
			}
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x0020A81C File Offset: 0x00208A1C
		private bool IsValidDeleteData()
		{
			string val = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham), "");
			int num = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
			if (this.objLuotkham != null)
			{
				if (this.objLuotkham.TrangthaiNgoaitru > 0)
				{
					Utility.ShowMsg("Bệnh nhân đang chọn đã thực hiện khám ngoại trú nên bạn không được phép xóa");
					return false;
				}
				if (this.objLuotkham.TrangthaiNoitru > 0)
				{
					Utility.ShowMsg("Bệnh nhân đang chọn đã nhập viện nội trú nên bạn không được phép xóa");
					return false;
				}
			}
			SqlQuery sqlQuery = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.MaLuotkham).IsEqualTo(val).And(KcbDangkyKcb.Columns.IdBenhnhan).IsEqualTo(num).And(KcbDangkyKcb.Columns.TrangthaiThanhtoan).IsEqualTo(1);
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.ShowMsg("Bản ghi trong đăng ký khám đã thanh toán, Bạn không xóa được");
				result = false;
			}
			else
			{
				sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChidinh).In(new object[]
				{
					new Select(new string[]
					{
						KcbChidinhcl.Columns.IdChidinh
					}).From(KcbChidinhcl.Schema).Where(KcbChidinhcl.Columns.MaLuotkham).IsEqualTo(val).And(KcbChidinhcl.Columns.IdBenhnhan).IsEqualTo(num)
				}).And(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1);
				if (sqlQuery.GetRecordCount() > 0)
				{
					Utility.ShowMsg("Bạn không thể xóa bệnh nhân trên vì bệnh nhân đã thanh toán một số dịch vụ cận lâm sàng", "Thông báo");
					result = false;
				}
				else
				{
					sqlQuery = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.Columns.MaLuotkham).IsEqualTo(val).And(KcbDonthuoc.Columns.IdBenhnhan).IsEqualTo(num).And(KcbDonthuoc.Columns.TrangthaiThanhtoan).IsEqualTo(1);
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Bạn không thể xóa bệnh nhân trên vì bệnh nhân đã có đơn thuốc được thanh toán", "Thông báo");
						result = false;
					}
					else
					{
						sqlQuery = new Select().From(KcbThanhtoan.Schema).Where(KcbThanhtoan.Columns.MaLuotkham).IsEqualTo(val).And(KcbThanhtoan.Columns.IdBenhnhan).IsEqualTo(num);
						if (sqlQuery.GetRecordCount() > 0)
						{
							Utility.ShowMsg("Bệnh nhân đã có hóa đơn. Mời bạn qua hủy hóa đơn trước khi thực hiện xóa bệnh nhân", "Thông báo");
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

		// Token: 0x060010F0 RID: 4336 RVA: 0x0020AAD0 File Offset: 0x00208CD0
		private void cboKieuKham_ValueChanged(object sender, EventArgs e)
		{
			if (this.cboKieuKham.SelectedIndex >= 0)
			{
				DmucDichvukcb dmucDichvukcb = ReadOnlyRecord<DmucDichvukcb>.FetchByID(Utility.Int32Dbnull(this.cboKieuKham.Value));
				if (dmucDichvukcb != null)
				{
					Utility.SetMsg(this.lblDonGia, Utility.sDbnull(dmucDichvukcb.DonGia), true);
					Utility.SetMsg(this.lblPhuThu, Utility.sDbnull(dmucDichvukcb.PhuthuDungtuyen), true);
				}
				else
				{
					Utility.SetMsg(this.lblDonGia, Utility.sDbnull(0), true);
					Utility.SetMsg(this.lblPhuThu, Utility.sDbnull(0), true);
				}
			}
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x0020AB83 File Offset: 0x00208D83
		private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x0020AB8D File Offset: 0x00208D8D
		private void grdList_AddingRecord(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x0020AB97 File Offset: 0x00208D97
		private void lblDonGia_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x0020AB9A File Offset: 0x00208D9A
		private void lblDonGia_TextChanged(object sender, EventArgs e)
		{
			Utility.FormatCurrencyHIS(this.lblDonGia);
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x0020ABA9 File Offset: 0x00208DA9
		private void lblPhuThu_TextChanged(object sender, EventArgs e)
		{
			Utility.FormatCurrencyHIS(this.lblPhuThu);
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x0020ABB8 File Offset: 0x00208DB8
		private void grdRegExam_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyButtonCommandRegExam();
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x0020ABC2 File Offset: 0x00208DC2
		private void grdAssignDetail_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifycommandAssignDetail();
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x0020ABCC File Offset: 0x00208DCC
		private void txtPatientCode_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				this.errorProvider1.Clear();
				DataTable dataTable = new DataTable();
				if (e.KeyCode == Keys.Return && Utility.DoTrim(this.txtPatientCode.Text.Trim()) != "")
				{
					string text = this.txtPatient_ID.Text.Trim();
					string text2 = Utility.GetYY(DateTime.Now) + Utility.FormatNumberToString(Utility.Int32Dbnull(this.txtPatientCode.Text, 0), "000000");
					this.txtPatient_ID.Clear();
					this.txtPatientCode.Text = text2;
					this.TimKiemThongTin(false);
					if (this.grdList.RowCount == 1)
					{
						this.grdList_SelectionChanged(this.grdList, new EventArgs());
					}
					this.txtPatient_ID.Text = text;
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin bệnh nhân");
			}
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x0020ACE0 File Offset: 0x00208EE0
		private void txtPatient_ID_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				this.errorProvider1.Clear();
				DataTable dataTable = new DataTable();
				if (e.KeyCode == Keys.Return && Utility.DoTrim(this.txtPatient_ID.Text.Trim()) != "")
				{
					string text = this.txtPatientCode.Text.Trim();
					this.txtPatientCode.Clear();
					this.TimKiemThongTin(false);
					if (this.grdList.RowCount == 1)
					{
						this.grdList_SelectionChanged(this.grdList, new EventArgs());
					}
					this.txtPatientCode.Text = text;
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin bệnh nhân");
			}
		}

		// Token: 0x060010FA RID: 4346 RVA: 0x0020ADB4 File Offset: 0x00208FB4
		private void cmdCauhinh_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._KCBProperties);
			frm_Properties.ShowDialog();
			this.CauHinh();
		}

		// Token: 0x060010FB RID: 4347 RVA: 0x0020ADDC File Offset: 0x00208FDC
		private void mnuUpdateMalankham_Click(object sender, EventArgs e)
		{
			new frmUpdateMaLanKham
			{
				txtmabenhnhancu = 
				{
					Text = Utility.sDbnull(this.grdList.CurrentRow.Cells[KcbLuotkham.Columns.MaLuotkham].Value)
				},
				txtidbenhnhancu = 
				{
					Text = Utility.sDbnull(this.grdList.CurrentRow.Cells[KcbLuotkham.Columns.IdBenhnhan].Value)
				}
			}.ShowDialog();
		}

		// Token: 0x060010FC RID: 4348 RVA: 0x0020AE58 File Offset: 0x00209058
		private void mnuUpdateMaBenhAn_Click(object sender, EventArgs e)
		{
			new frmUpdateMaBenhAn
			{
				txtmalankham = 
				{
					Text = Utility.sDbnull(this.grdList.CurrentRow.Cells[KcbLuotkham.Columns.MaLuotkham].Value)
				},
				txtidbenhnhancu = 
				{
					Text = Utility.sDbnull(this.grdList.CurrentRow.Cells[KcbLuotkham.Columns.IdBenhnhan].Value)
				}
			}.ShowDialog();
		}

		// Token: 0x060010FD RID: 4349 RVA: 0x0020AED4 File Offset: 0x002090D4
		private void mnuUpdateMaBenhNhan_Click(object sender, EventArgs e)
		{
			new frmUpdateMaBenhNhan
			{
				txtmabenhnhancu = 
				{
					Text = Utility.sDbnull(this.grdList.CurrentRow.Cells[KcbLuotkham.Columns.IdBenhnhan].Value)
				}
			}.ShowDialog();
		}

		// Token: 0x060010FE RID: 4350 RVA: 0x0020AF20 File Offset: 0x00209120
		private void cmdNhapVien_Click(object sender, EventArgs e)
		{
			string text = THU_VIEN_CHUNG.thamkham_soluong_khambenh_theobacsy(globalVariables.SysDate, (int)globalVariables.gv_intIDNhanvien);
			if (text != "")
			{
				Utility.ShowMsg(text, "Cảnh báo", MessageBoxIcon.Exclamation);
			}
			if (this.objLuotkham.TrangthaiNoitru > 1)
			{
				Utility.ShowMsg("Bệnh nhân đã được điều trị nội trú nên bạn chỉ có thể xem và không được phép sửa các thông tin thăm khám");
			}
			else
			{
				frm_Nhapvien frm_Nhapvien = new frm_Nhapvien();
				frm_Nhapvien.id_kham = Utility.Int32Dbnull(this.grdRegExam.CurrentRow.Cells["id_kham"].Value);
				frm_Nhapvien.objLuotkham = this.objLuotkham;
				frm_Nhapvien.ShowDialog();
				if (frm_Nhapvien.b_Cancel)
				{
					this.TimKiemThongTin(true);
				}
			}
		}

		// Token: 0x060010FF RID: 4351 RVA: 0x0020AFE0 File Offset: 0x002091E0
		private void mnuupdatengaykham_Click(object sender, EventArgs e)
		{
			FrmUpdateNgaykham frmUpdateNgaykham = new FrmUpdateNgaykham(Utility.sDbnull(this.grdList.CurrentRow.Cells["ma_luotkham"].Value));
			frmUpdateNgaykham.ShowDialog();
		}

		// Token: 0x06001100 RID: 4352 RVA: 0x0020B020 File Offset: 0x00209220
		private void cmdInphieuravien_Click(object sender, EventArgs e)
		{
			try
			{
				string value = Utility.sDbnull(this.grdList.CurrentRow.Cells[KcbLuotkham.Columns.MaLuotkham].Value);
				Utility.WaitNow(this);
				DataTable dataTable = SPs.NoitruInphieuravien(Utility.DoTrim(value)).GetDataSet().Tables[0];
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu cho báo cáo", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					THU_VIEN_CHUNG.CreateXML(dataTable, "noitru_phieuravien.XML");
					Utility.UpdateLogotoDatatable(ref dataTable);
					string pVal = globalVariables.gv_strTenNhanvien;
					if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
					{
						pVal = globalVariables.UserName;
					}
					string text = "";
					string path = "";
					ReportDocument report = Utility.GetReport("noitru_phieuravien", ref text, ref path);
					if (report != null)
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview(text, report, true, dataTable.Rows.Count > 0);
						report.SetDataSource(dataTable);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = "noitru_phieuravien";
						Utility.SetParameterValue(report, "StaffName", pVal);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
						Utility.SetParameterValue(report, "sTitleReport", text);
						Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(Convert.ToDateTime(dataTable.Rows[0]["ngay_ravien"].ToString())));
						Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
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

		// Token: 0x06001101 RID: 4353 RVA: 0x0020B278 File Offset: 0x00209478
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

		// Token: 0x06001102 RID: 4354 RVA: 0x0020B2D4 File Offset: 0x002094D4
		private void cmdbbtuchoi_Click(object sender, EventArgs e)
		{
			try
			{
				this.objLuotkham = this.CreatePatientExam();
				if (this.objLuotkham != null)
				{
					new frm_BienBan_TuChoi
					{
						ObjKcbLuotkham = this.objLuotkham
					}.ShowDialog();
				}
				else
				{
					Utility.ShowMsg("Không có dữ liệu người bệnh để lập biên bản", "Thông báo", MessageBoxIcon.Exclamation);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x04001C31 RID: 7217
		private KCB_CHIDINH_CANLAMSANG _KCB_CHIDINH_CANLAMSANG = new KCB_CHIDINH_CANLAMSANG();

		// Token: 0x04001C32 RID: 7218
		private DataTable m_dtDanhsachDichvuKCB = new DataTable();

		// Token: 0x04001C33 RID: 7219
		private DataTable m_dtPatient = new DataTable();

		// Token: 0x04001C34 RID: 7220
		private DataTable m_PhongKham = new DataTable();

		// Token: 0x04001C35 RID: 7221
		private DataTable m_kieuKham;

		// Token: 0x04001C36 RID: 7222
		private DataTable m_dtChiDinhCLS = new DataTable();

		// Token: 0x04001C37 RID: 7223
		private bool m_blnHasloaded = false;

		// Token: 0x04001C38 RID: 7224
		private string Args = "ALL";

		// Token: 0x04001C39 RID: 7225
		private string kieukham = "ALL";

		// Token: 0x04001C3A RID: 7226
		private bool AllowTextChanged;

		// Token: 0x04001C3B RID: 7227
		private DataTable m_dtDangkyPhongkham = new DataTable();

		// Token: 0x04001C3C RID: 7228
		private string MA_DTUONG = "DV";

		// Token: 0x04001C3D RID: 7229
		private KCB_DANGKY _KCB_DANGKY = new KCB_DANGKY();

		// Token: 0x04001C3E RID: 7230
		private readonly string strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\SaveAndPrintConfig.txt";

		// Token: 0x04001C3F RID: 7231
		private string m_strDefaultLazerPrinterName = "";

		// Token: 0x04001C40 RID: 7232
		private readonly string strSaveandprintPath1 = Application.StartupPath + "\\CAUHINH\\DefaultPrinter_PhieuHoaSinh.txt";

		// Token: 0x04001C41 RID: 7233
		private KcbLuotkham objLuotkham = null;
	}
}
