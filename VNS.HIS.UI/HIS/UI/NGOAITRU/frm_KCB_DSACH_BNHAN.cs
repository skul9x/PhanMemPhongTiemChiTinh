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
using VNS.HIS.UI.NOITRU;
using VNS.HIS.UI.THANHTOAN;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000F5 RID: 245
	public partial class frm_KCB_DSACH_BNHAN : BaseForm
	{
		// Token: 0x0600187A RID: 6266 RVA: 0x00303C84 File Offset: 0x00301E84
		public frm_KCB_DSACH_BNHAN(string Args)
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

		// Token: 0x0600187B RID: 6267 RVA: 0x00303E30 File Offset: 0x00302030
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
			base.FormClosing += this.frm_KCB_DSACH_BNHAN_FormClosing;
			base.Load += this.frm_KCB_DSACH_BNHAN_Load;
			base.KeyDown += this.frm_KCB_DSACH_BNHAN_KeyDown;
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

		// Token: 0x0600187C RID: 6268 RVA: 0x00304267 File Offset: 0x00302467
		private void grdList_MouseDoubleClick(object sender, MouseEventArgs e)
		{
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x0030426C File Offset: 0x0030246C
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

		// Token: 0x0600187E RID: 6270 RVA: 0x003044C4 File Offset: 0x003026C4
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

		// Token: 0x0600187F RID: 6271 RVA: 0x0030452C File Offset: 0x0030272C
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

		// Token: 0x06001880 RID: 6272 RVA: 0x003045A0 File Offset: 0x003027A0
		private void cboA4_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.CoGiayInBienlai = ((this.cboA4.SelectedIndex == 0) ? Papersize.A4 : Papersize.A5);
			PropertyLib.SaveProperty(PropertyLib._KCBProperties);
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x003045CC File Offset: 0x003027CC
		private void cboLaserPrinters_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.TenMayInPhieuKCB = this.cboLaserPrinters.Text;
				PropertyLib.SaveProperty(PropertyLib._KCBProperties);
			}
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x00304608 File Offset: 0x00302808
		private void cboPrintPreview_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.PreviewPhieuKCB = (this.cboPrintPreview.SelectedIndex == 0);
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x00304648 File Offset: 0x00302848
		private void chkInsaukhiluu_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.InPhieuKCBsaukhiluu = this.chkInsaukhiluu.Checked;
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x00304684 File Offset: 0x00302884
		private void cboKieuin_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasloaded)
			{
				PropertyLib._MayInProperties.KieuInPhieuKCB = ((this.cboKieuin.SelectedIndex == 0) ? KieuIn.Innhiet : KieuIn.InLaser);
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
		}

		// Token: 0x06001885 RID: 6277 RVA: 0x003046C6 File Offset: 0x003028C6
		private void txtExamtypeCode__OnSelectionChanged()
		{
			this.cboKieuKham.Text = this.txtMyNameEdit.Text;
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x003046E0 File Offset: 0x003028E0
		private void mnuMaDVu_Click(object sender, EventArgs e)
		{
			PropertyLib._KCBProperties.GoMaDvu = this.mnuMaDVu.Checked;
			this.pnlKieuPhongkham.Visible = !PropertyLib._KCBProperties.GoMaDvu;
			this.pnlGoMaDvu.Visible = PropertyLib._KCBProperties.GoMaDvu;
			PropertyLib.SaveProperty(PropertyLib._KCBProperties);
		}

		// Token: 0x06001887 RID: 6279 RVA: 0x0030473E File Offset: 0x0030293E
		private void txtPhongkham__OnSelectionChanged()
		{
			this.AutoLoadKieuKham();
		}

		// Token: 0x06001888 RID: 6280 RVA: 0x00304748 File Offset: 0x00302948
		private void txtKieuKham__OnSelectionChanged()
		{
			this.AutoLoadKieuKham();
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x00304754 File Offset: 0x00302954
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

		// Token: 0x0600188A RID: 6282 RVA: 0x003048C4 File Offset: 0x00302AC4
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

		// Token: 0x0600188B RID: 6283 RVA: 0x00304B88 File Offset: 0x00302D88
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtmTo.Enabled = (this.dtmFrom.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x00304BBC File Offset: 0x00302DBC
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

		// Token: 0x0600188D RID: 6285 RVA: 0x00304D88 File Offset: 0x00302F88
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

		// Token: 0x0600188E RID: 6286 RVA: 0x00304EE8 File Offset: 0x003030E8
		private void cmdTimKiem_Click(object sender, EventArgs e)
		{
			this.TimKiemThongTin(true);
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x00304EF3 File Offset: 0x003030F3
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x00304F00 File Offset: 0x00303100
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

		// Token: 0x06001891 RID: 6289 RVA: 0x00305078 File Offset: 0x00303278
		private void Get_PHONGKHAM(string MA_DTUONG)
		{
			this.m_PhongKham = THU_VIEN_CHUNG.Get_PHONGKHAM(MA_DTUONG);
		}

		// Token: 0x06001892 RID: 6290 RVA: 0x00305087 File Offset: 0x00303287
		private void Get_KIEUKHAM(string MA_DTUONG)
		{
			this.m_kieuKham = THU_VIEN_CHUNG.Get_KIEUKHAM(MA_DTUONG, -1m);
		}

		// Token: 0x06001893 RID: 6291 RVA: 0x0030509C File Offset: 0x0030329C
		private void frm_KCB_DSACH_BNHAN_Load(object sender, EventArgs e)
		{
			this.ModifyCommand();
			DataTable dataTable = THU_VIEN_CHUNG.LayDulieuDanhmucChung("NHOM_INPHIEU_CLS", true);
			DataBinding.BindDataCombox(this.cboServicePrint, dataTable, DmucChung.Columns.Ma, DmucChung.Columns.Ten, "Tất cả", true);
			if (this.cboServicePrint.Items.Count > 0)
			{
				this.cboServicePrint.SelectedIndex = 0;
			}
			this.AllowTextChanged = true;
			this.LayDsach_DoituongKCB();
			this.LayThongtinDVu_KCB();
			this.cboTrangThai.SelectedIndex = 0;
			this.TimKiemThongTin(true);
			this.AutoloadSaveAndPrintConfig();
			this.ModifyButtonCommandRegExam();
			this.LoadLaserPrinters();
			this.m_blnHasloaded = true;
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x00305148 File Offset: 0x00303348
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

		// Token: 0x06001895 RID: 6293 RVA: 0x003052A4 File Offset: 0x003034A4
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

		// Token: 0x06001896 RID: 6294 RVA: 0x00305338 File Offset: 0x00303538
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

		// Token: 0x06001897 RID: 6295 RVA: 0x00305488 File Offset: 0x00303688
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

		// Token: 0x06001898 RID: 6296 RVA: 0x00305554 File Offset: 0x00303754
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

		// Token: 0x06001899 RID: 6297 RVA: 0x00305624 File Offset: 0x00303824
		private void LayDsach_DoituongKCB()
		{
			DataBinding.BindDataCombobox(this.cboObjectType, globalVariables.gv_dtDoituong, DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "---Chọn đối tượng---", true);
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x00305648 File Offset: 0x00303848
		private void LoadChiDinh()
		{
			string maLuotkham = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
			int idBenhnhan = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
			this.m_dtChiDinhCLS = this._KCB_DANGKY.LayChiDinhCLS_KhongKham(maLuotkham, idBenhnhan, 200);
			Utility.SetDataSourceForDataGridEx(this.grdAssignDetail, this.m_dtChiDinhCLS, false, true, "1=1", "");
			this.UpdateWhanChanged();
			this.ModifycommandAssignDetail();
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x003056C8 File Offset: 0x003038C8
		private void BindRegExam()
		{
			string maLuotkham = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
			int num = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
			this.m_dtDangkyPhongkham = this._KCB_DANGKY.LayDsachDvuKCB(maLuotkham, (long)num);
			Utility.SetDataSourceForDataGridEx(this.grdRegExam, this.m_dtDangkyPhongkham, false, true, "", KcbDangkyKcb.Columns.IdKham + " desc");
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x00305740 File Offset: 0x00303940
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

		// Token: 0x0600189D RID: 6301 RVA: 0x00305810 File Offset: 0x00303A10
		private void UpdateSumOfChiDinh()
		{
			GridEXColumn column = this.grdAssignDetail.RootTable.Columns["TT"];
			GridEXColumn column2 = this.grdAssignDetail.RootTable.Columns[KcbChidinhclsChitiet.Columns.PhuThu];
			decimal num = Utility.DecimaltoDbnull(this.grdAssignDetail.GetTotal(column, Janus.Windows.GridEX.AggregateFunction.Sum));
			decimal num2 = Utility.DecimaltoDbnull(this.grdAssignDetail.GetTotal(column2, Janus.Windows.GridEX.AggregateFunction.Sum));
			this.txtTongChiPhi.Text = Utility.sDbnull(num);
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x00305894 File Offset: 0x00303A94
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

		// Token: 0x0600189F RID: 6303 RVA: 0x00305A08 File Offset: 0x00303C08
		private void ModifyCommand()
		{
			this.cmdSuaThongTinBN.Enabled = (this.cmdXoaBenhNhan.Enabled = (this.cmdThemLanKham.Enabled = Utility.isValidGrid(this.grdList)));
			this.plnAddDvuKCB.Enabled = Utility.isValidGrid(this.grdList);
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x00305A64 File Offset: 0x00303C64
		private void grdAssignDetail_FormattingRow(object sender, RowLoadEventArgs e)
		{
			if (e.Row.RowType == RowType.TotalRow)
			{
				e.Row.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value = "Tổng cộng :";
			}
		}

		// Token: 0x060018A1 RID: 6305 RVA: 0x00305AA9 File Offset: 0x00303CA9
		private void frm_KCB_DSACH_BNHAN_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x00305AAC File Offset: 0x00303CAC
		private void txtTongChiPhi_TextChanged(object sender, EventArgs e)
		{
			Utility.FormatCurrencyHIS(this.txtTongChiPhi);
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x00305ABB File Offset: 0x00303CBB
		private void cboKieuKham_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x00305B00 File Offset: 0x00303D00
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

		// Token: 0x060018A5 RID: 6309 RVA: 0x00305FF0 File Offset: 0x003041F0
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

		// Token: 0x060018A6 RID: 6310 RVA: 0x00306180 File Offset: 0x00304380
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

		// Token: 0x060018A7 RID: 6311 RVA: 0x003062A8 File Offset: 0x003044A8
		private KcbLuotkham CreatePatientExam()
		{
			string val = Utility.sDbnull(this.grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
			int num = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
			KcbLuotkham kcbLuotkham = new KcbLuotkham();
			SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(val).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(num);
			return sqlQuery.ExecuteSingle<KcbLuotkham>();
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x0030632C File Offset: 0x0030452C
		private KcbDanhsachBenhnhan CreatePatientInfo()
		{
			int num = Utility.Int32Dbnull(this.grdList.GetValue(KcbDanhsachBenhnhan.Columns.IdBenhnhan));
			KcbDanhsachBenhnhan kcbDanhsachBenhnhan = new KcbDanhsachBenhnhan();
			SqlQuery sqlQuery = new Select().From(KcbDanhsachBenhnhan.Schema).Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan).IsEqualTo(num);
			return sqlQuery.ExecuteSingle<KcbDanhsachBenhnhan>();
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x00306388 File Offset: 0x00304588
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

		// Token: 0x060018AA RID: 6314 RVA: 0x00306440 File Offset: 0x00304640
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

		// Token: 0x060018AB RID: 6315 RVA: 0x00306500 File Offset: 0x00304700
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

		// Token: 0x060018AC RID: 6316 RVA: 0x0030659C File Offset: 0x0030479C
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

		// Token: 0x060018AD RID: 6317 RVA: 0x003066A8 File Offset: 0x003048A8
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

		// Token: 0x060018AE RID: 6318 RVA: 0x0030693C File Offset: 0x00304B3C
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

		// Token: 0x060018AF RID: 6319 RVA: 0x00306A2C File Offset: 0x00304C2C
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

		// Token: 0x060018B0 RID: 6320 RVA: 0x00306B18 File Offset: 0x00304D18
		private void grdAssignDetail_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
			this.ModifycommandAssignDetail();
		}

		// Token: 0x060018B1 RID: 6321 RVA: 0x00306B22 File Offset: 0x00304D22
		private void grdAssignDetail_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
			this.ModifycommandAssignDetail();
		}

		// Token: 0x060018B2 RID: 6322 RVA: 0x00306B2C File Offset: 0x00304D2C
		private void txtTongChiPhiKham_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060018B3 RID: 6323 RVA: 0x00306B30 File Offset: 0x00304D30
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

		// Token: 0x060018B4 RID: 6324 RVA: 0x00306C1C File Offset: 0x00304E1C
		private void frm__OnActionSuccess()
		{
			this.UpdateGroup();
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x00306C28 File Offset: 0x00304E28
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

		// Token: 0x060018B6 RID: 6326 RVA: 0x00306E8C File Offset: 0x0030508C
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

		// Token: 0x060018B7 RID: 6327 RVA: 0x003070D8 File Offset: 0x003052D8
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

		// Token: 0x060018B8 RID: 6328 RVA: 0x00307130 File Offset: 0x00305330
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

		// Token: 0x060018B9 RID: 6329 RVA: 0x003071BC File Offset: 0x003053BC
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

		// Token: 0x060018BA RID: 6330 RVA: 0x0030738C File Offset: 0x0030558C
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
				this.cmdXoaKham.Enabled = (this.cmdInPhieuKham.Enabled = false);
				this.pnlPrint.Visible = false;
				this.cmdInBienlai.Visible = false;
				this.cmdInhoadon.Visible = false;
				this.cmdThanhToanKham.Visible = false;
			}
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x00307580 File Offset: 0x00305780
		private void cmdInPhieuKham_Click(object sender, EventArgs e)
		{
			this.InPhieu();
			this.ModifyButtonCommandRegExam();
		}

		// Token: 0x060018BC RID: 6332 RVA: 0x00307594 File Offset: 0x00305794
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

		// Token: 0x060018BD RID: 6333 RVA: 0x003075E4 File Offset: 0x003057E4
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

		// Token: 0x060018BE RID: 6334 RVA: 0x003076AC File Offset: 0x003058AC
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

		// Token: 0x060018BF RID: 6335 RVA: 0x00307740 File Offset: 0x00305940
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

		// Token: 0x060018C0 RID: 6336 RVA: 0x00307888 File Offset: 0x00305A88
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

		// Token: 0x060018C1 RID: 6337 RVA: 0x00307BE8 File Offset: 0x00305DE8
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

		// Token: 0x060018C2 RID: 6338 RVA: 0x00307DB8 File Offset: 0x00305FB8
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

		// Token: 0x060018C3 RID: 6339 RVA: 0x00307F70 File Offset: 0x00306170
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

		// Token: 0x060018C4 RID: 6340 RVA: 0x003080D4 File Offset: 0x003062D4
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

		// Token: 0x060018C5 RID: 6341 RVA: 0x00308548 File Offset: 0x00306748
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

		// Token: 0x060018C6 RID: 6342 RVA: 0x00308AC4 File Offset: 0x00306CC4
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

		// Token: 0x060018C7 RID: 6343 RVA: 0x00308E68 File Offset: 0x00307068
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

		// Token: 0x060018C8 RID: 6344 RVA: 0x00308F5C File Offset: 0x0030715C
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

		// Token: 0x060018C9 RID: 6345 RVA: 0x00309050 File Offset: 0x00307250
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

		// Token: 0x060018CA RID: 6346 RVA: 0x003090A8 File Offset: 0x003072A8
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

		// Token: 0x060018CB RID: 6347 RVA: 0x00309164 File Offset: 0x00307364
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

		// Token: 0x060018CC RID: 6348 RVA: 0x00309520 File Offset: 0x00307720
		private void frm_KCB_DSACH_BNHAN_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x060018CD RID: 6349 RVA: 0x00309688 File Offset: 0x00307888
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

		// Token: 0x060018CE RID: 6350 RVA: 0x003098C0 File Offset: 0x00307AC0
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

		// Token: 0x060018CF RID: 6351 RVA: 0x00309B74 File Offset: 0x00307D74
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

		// Token: 0x060018D0 RID: 6352 RVA: 0x00309C27 File Offset: 0x00307E27
		private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x060018D1 RID: 6353 RVA: 0x00309C31 File Offset: 0x00307E31
		private void grdList_AddingRecord(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x060018D2 RID: 6354 RVA: 0x00309C3B File Offset: 0x00307E3B
		private void lblDonGia_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x00309C3E File Offset: 0x00307E3E
		private void lblDonGia_TextChanged(object sender, EventArgs e)
		{
			Utility.FormatCurrencyHIS(this.lblDonGia);
		}

		// Token: 0x060018D4 RID: 6356 RVA: 0x00309C4D File Offset: 0x00307E4D
		private void lblPhuThu_TextChanged(object sender, EventArgs e)
		{
			Utility.FormatCurrencyHIS(this.lblPhuThu);
		}

		// Token: 0x060018D5 RID: 6357 RVA: 0x00309C5C File Offset: 0x00307E5C
		private void grdRegExam_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyButtonCommandRegExam();
		}

		// Token: 0x060018D6 RID: 6358 RVA: 0x00309C66 File Offset: 0x00307E66
		private void grdAssignDetail_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifycommandAssignDetail();
		}

		// Token: 0x060018D7 RID: 6359 RVA: 0x00309C70 File Offset: 0x00307E70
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

		// Token: 0x060018D8 RID: 6360 RVA: 0x00309D84 File Offset: 0x00307F84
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

		// Token: 0x060018D9 RID: 6361 RVA: 0x00309E58 File Offset: 0x00308058
		private void cmdCauhinh_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._KCBProperties);
			frm_Properties.ShowDialog();
			this.CauHinh();
		}

		// Token: 0x060018DA RID: 6362 RVA: 0x00309E80 File Offset: 0x00308080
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

		// Token: 0x060018DB RID: 6363 RVA: 0x00309EFC File Offset: 0x003080FC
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

		// Token: 0x060018DC RID: 6364 RVA: 0x00309F78 File Offset: 0x00308178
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

		// Token: 0x060018DD RID: 6365 RVA: 0x00309FC4 File Offset: 0x003081C4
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

		// Token: 0x060018DE RID: 6366 RVA: 0x0030A084 File Offset: 0x00308284
		private void mnuupdatengaykham_Click(object sender, EventArgs e)
		{
			FrmUpdateNgaykham frmUpdateNgaykham = new FrmUpdateNgaykham(Utility.sDbnull(this.grdList.CurrentRow.Cells["ma_luotkham"].Value));
			frmUpdateNgaykham.ShowDialog();
		}

		// Token: 0x060018DF RID: 6367 RVA: 0x0030A0C4 File Offset: 0x003082C4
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

		// Token: 0x060018E0 RID: 6368 RVA: 0x0030A31C File Offset: 0x0030851C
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

		// Token: 0x0400288D RID: 10381
		private KCB_CHIDINH_CANLAMSANG _KCB_CHIDINH_CANLAMSANG = new KCB_CHIDINH_CANLAMSANG();

		// Token: 0x0400288E RID: 10382
		private DataTable m_dtDanhsachDichvuKCB = new DataTable();

		// Token: 0x0400288F RID: 10383
		private DataTable m_dtPatient = new DataTable();

		// Token: 0x04002890 RID: 10384
		private DataTable m_PhongKham = new DataTable();

		// Token: 0x04002891 RID: 10385
		private DataTable m_kieuKham;

		// Token: 0x04002892 RID: 10386
		private DataTable m_dtChiDinhCLS = new DataTable();

		// Token: 0x04002893 RID: 10387
		private bool m_blnHasloaded = false;

		// Token: 0x04002894 RID: 10388
		private string Args = "ALL";

		// Token: 0x04002895 RID: 10389
		private string kieukham = "ALL";

		// Token: 0x04002896 RID: 10390
		private bool AllowTextChanged;

		// Token: 0x04002897 RID: 10391
		private DataTable m_dtDangkyPhongkham = new DataTable();

		// Token: 0x04002898 RID: 10392
		private string MA_DTUONG = "DV";

		// Token: 0x04002899 RID: 10393
		private KCB_DANGKY _KCB_DANGKY = new KCB_DANGKY();

		// Token: 0x0400289A RID: 10394
		private readonly string strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\SaveAndPrintConfig.txt";

		// Token: 0x0400289B RID: 10395
		private string m_strDefaultLazerPrinterName = "";

		// Token: 0x0400289C RID: 10396
		private readonly string strSaveandprintPath1 = Application.StartupPath + "\\CAUHINH\\DefaultPrinter_PhieuHoaSinh.txt";

		// Token: 0x0400289D RID: 10397
		private KcbLuotkham objLuotkham = null;
	}
}
