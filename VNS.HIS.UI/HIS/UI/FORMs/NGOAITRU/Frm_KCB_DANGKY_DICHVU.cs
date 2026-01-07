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
using Janus.Windows.UI.StatusBar;
using Janus.Windows.UI.Tab;
using Microsoft.VisualBasic;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.Classess;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.THANHTOAN;
using VNS.Libs;
using VNS.Libs.AppUI;
using VNS.Properties;
using VNS.UI.QMS;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000C5 RID: 197
	public partial class Frm_KCB_DANGKY_DICHVU : Form
	{
		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06001044 RID: 4164 RVA: 0x001F8008 File Offset: 0x001F6208
		// (remove) Token: 0x06001045 RID: 4165 RVA: 0x001F8044 File Offset: 0x001F6244
		public event Frm_KCB_DANGKY_DICHVU.OnActionSuccess _OnActionSuccess;

		// Token: 0x06001046 RID: 4166 RVA: 0x001F8080 File Offset: 0x001F6280
		public Frm_KCB_DANGKY_DICHVU(string Agrs)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			try
			{
				this.Args = this.Args;
				this.txtTEN_BN.CharacterCasing = ((globalVariables.CHARACTERCASING == 0) ? CharacterCasing.Normal : CharacterCasing.Upper);
				this.dtCreateDate.Value = globalVariables.SysDate;
				this.InitEvents();
				this.CauHinhQMS();
				this.CauHinhKCB();
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001047 RID: 4167 RVA: 0x001F825C File Offset: 0x001F645C
		private void InitEvents()
		{
			this.txtMaLankham.LostFocus += this.txtMaLankham_LostFocus;
			this.txtExamtypeCode._OnSelectionChanged += this.txtExamtypeCode__OnSelectionChanged;
			this.txtPhongkham._OnEnterMe += this.txtPhongkham__OnEnterMe;
			this.txtKieuKham._OnEnterMe += this.txtKieuKham__OnEnterMe;
			this.txtTrieuChungBD._OnShowData += this.txtTrieuChungBD__OnShowData;
			this.txtDantoc._OnShowData += this.txtDantoc__OnShowData;
			this.txtNgheNghiep._OnShowData += this.txtNgheNghiep__OnShowData;
			this.txtLoaiBN._OnShowData += this.txtLoaiBN__OnShowData;
			this.txtLoaiBN._OnSaveAs += this.txtLoaiBN__OnSaveAs;
			this.txtKieuKham._OnSelectionChanged += this.txtKieuKham__OnSelectionChanged;
			this.cboPatientSex.SelectedIndex = 0;
			this.txtPhongkham._OnSelectionChanged += this.txtPhongkham__OnSelectionChanged;
		}

		// Token: 0x06001048 RID: 4168 RVA: 0x001F8380 File Offset: 0x001F6580
		private void AutoLoadKieuKham()
		{
			try
			{
				if (Utility.Int32Dbnull(this.txtIDKieuKham.Text, -1) == -1 || Utility.Int32Dbnull(this.txtIDPkham.Text, -1) == -1)
				{
					this.cboKieuKham.Text = "CHỌN PHÒNG KHÁM";
					this.cboKieuKham.SelectedIndex = -1;
				}
				else
				{
					DataRow[] array = this.m_dtDanhsachDichvuKCB.Select(string.Concat(new string[]
					{
						"(ma_doituong_kcb='ALL' OR ma_doituong_kcb='",
						this.MA_DTUONG,
						"') AND id_kieukham=",
						this.txtIDKieuKham.Text.Trim(),
						" AND  id_phongkham=",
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
							" AND id_phongkham=-1 "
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

		// Token: 0x06001049 RID: 4169 RVA: 0x001F8570 File Offset: 0x001F6770
		private void txtPhongkham__OnEnterMe()
		{
			this.AutoLoad = true;
			this.AutoLoadKieuKham();
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x001F8581 File Offset: 0x001F6781
		private void txtKieuKham__OnEnterMe()
		{
			this.AutoLoad = true;
			this.AutoLoadKieuKham();
		}

		// Token: 0x0600104B RID: 4171 RVA: 0x001F8592 File Offset: 0x001F6792
		private void txtPhongkham__OnSelectionChanged()
		{
			this.AutoLoadKieuKham();
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x001F859C File Offset: 0x001F679C
		private void txtKieuKham__OnSelectionChanged()
		{
			this.AutoLoadKieuKham();
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x001F85A8 File Offset: 0x001F67A8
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

		// Token: 0x0600104E RID: 4174 RVA: 0x001F860C File Offset: 0x001F680C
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

		// Token: 0x0600104F RID: 4175 RVA: 0x001F8670 File Offset: 0x001F6870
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

		// Token: 0x06001050 RID: 4176 RVA: 0x001F870C File Offset: 0x001F690C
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

		// Token: 0x06001051 RID: 4177 RVA: 0x001F8770 File Offset: 0x001F6970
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

		// Token: 0x06001052 RID: 4178 RVA: 0x001F87D4 File Offset: 0x001F69D4
		private void txtExamtypeCode__OnSelectionChanged()
		{
			this.cboKieuKham.Text = this.txtMyNameEdit.Text;
			this.cboKieuKham.Value = this.txtExamtypeCode.MyID;
			this.txtKieuKham.Text = this.cboKieuKham.Text;
			this.txtIDKieuKham.Text = Utility.sDbnull(this.txtExamtypeCode.MyID);
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x001F8844 File Offset: 0x001F6A44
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

		// Token: 0x06001054 RID: 4180 RVA: 0x001F8A48 File Offset: 0x001F6C48
		private void CauHinhQMS()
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
						this.try2StopQMS();
					}
					else
					{
						this.try2StopQMS();
						this.ShowScreen();
					}
					this.currentQMS = PropertyLib._HISQMSProperties.IsQMS;
				}
			}
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x001F8B00 File Offset: 0x001F6D00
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

		// Token: 0x06001056 RID: 4182 RVA: 0x001F8B9C File Offset: 0x001F6D9C
		private void ShowQMSOnScreen2()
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

		// Token: 0x06001057 RID: 4183 RVA: 0x001F8DC4 File Offset: 0x001F6FC4
		private void txtSoQMS_TextChanged(object sender, EventArgs e)
		{
			this._QMSScreen.SetQmsValue(this.txtSoQMS.Text, this.chkUuTien.Checked ? 1 : 0);
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x001F8DF0 File Offset: 0x001F6FF0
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
							this.ShowQMSOnScreen2();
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

		// Token: 0x06001059 RID: 4185 RVA: 0x001F8E84 File Offset: 0x001F7084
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

		// Token: 0x0600105A RID: 4186 RVA: 0x001F92A4 File Offset: 0x001F74A4
		private bool Nhieuhon2Manhinh()
		{
			IEnumerable<Screen> source = from mh in Screen.AllScreens
			select mh;
			return PropertyLib._HISQMSProperties.TestMode || source.Count<Screen>() >= 2;
		}

		// Token: 0x0600105B RID: 4187 RVA: 0x001F9304 File Offset: 0x001F7504
		private void try2StopQMS()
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
			catch
			{
			}
		}

		// Token: 0x0600105C RID: 4188 RVA: 0x001F9480 File Offset: 0x001F7680
		private void grdListKhoa_FormattingRow(object sender, RowLoadEventArgs e)
		{
		}

		// Token: 0x0600105D RID: 4189 RVA: 0x001F9484 File Offset: 0x001F7684
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._KCBProperties);
			frm_Properties.ShowDialog();
			this.CauHinhKCB();
		}

		// Token: 0x0600105E RID: 4190 RVA: 0x001F94AC File Offset: 0x001F76AC
		private void cmdQMSProperty_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._HISQMSProperties);
			frm_Properties.ShowDialog();
			this.CauHinhQMS();
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x001F94D4 File Offset: 0x001F76D4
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

		// Token: 0x06001060 RID: 4192 RVA: 0x001F956C File Offset: 0x001F776C
		private void ResetLuotkham()
		{
			new Update(KcbDmucLuotkham.Schema).Set(KcbDmucLuotkham.Columns.TrangThai).EqualTo(0).Set(KcbDmucLuotkham.Columns.UsedBy).EqualTo(DBNull.Value).Set(KcbDmucLuotkham.Columns.StartTime).EqualTo(DBNull.Value).Set(KcbDmucLuotkham.Columns.EndTime).EqualTo(null).Where(KcbDmucLuotkham.Columns.MaLuotkham).IsEqualTo(this.m_strMaluotkham).And(KcbDmucLuotkham.Columns.TrangThai).IsEqualTo(1).And(KcbDmucLuotkham.Columns.UsedBy).IsEqualTo(globalVariables.UserName).And(KcbDmucLuotkham.Columns.Nam).IsEqualTo(globalVariables.SysDate.Year).Execute();
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x001F9634 File Offset: 0x001F7834
		private void txtMaLankham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && Utility.DoTrim(this.txtMaLankham.Text) != "" && Utility.DoTrim(this.txtMaLankham.Text) != this.m_strMaluotkham)
			{
				this.isAutoFinding = true;
				string text = Utility.GetYY(globalVariables.SysDate) + Utility.FormatNumberToString(Utility.Int32Dbnull(this.txtMaLankham.Text, 0), "000000");
				this.txtMaLankham.Text = text;
				this.ResetLuotkham();
				this.FindPatientIDbyMaLanKham(this.txtMaLankham.Text.Trim());
				this.isAutoFinding = false;
			}
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x001F96FC File Offset: 0x001F78FC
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

		// Token: 0x06001063 RID: 4195 RVA: 0x001F98E4 File Offset: 0x001F7AE4
		private void ModifyCommand()
		{
			this.cmdXoaKham.Enabled = (this.grdRegExam.RowCount > 0);
			this.cmdInPhieuKham.Enabled = (this.grdRegExam.RowCount > 0);
			this.cmdSave.Enabled = (Utility.DoTrim(this.txtTEN_BN.Text).Length > 0);
			this.ModifyButtonCommandRegExam();
			this.ModifyQms();
		}

		// Token: 0x06001064 RID: 4196 RVA: 0x001F9958 File Offset: 0x001F7B58
		private void ModifyQms()
		{
			this.cmdStop.Enabled = !globalVariables.b_QMS_Stop;
			this.cmdStart.Enabled = globalVariables.b_QMS_Stop;
			this.cmdGoiSoKham.Enabled = !globalVariables.b_QMS_Stop;
			this.cmdXoaSoKham.Enabled = !globalVariables.b_QMS_Stop;
			this.txtSoQMS.Enabled = !globalVariables.b_QMS_Stop;
		}

		// Token: 0x06001065 RID: 4197 RVA: 0x001F99C8 File Offset: 0x001F7BC8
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

		// Token: 0x06001066 RID: 4198 RVA: 0x001F9A2C File Offset: 0x001F7C2C
		private void SetActionStatus()
		{
			this.lblStatus.Text = ((this.MEnAction == action.Insert) ? "BỆNH NHÂN MỚI" : ((this.MEnAction == action.Add) ? "THÊM LẦN KHÁM" : "CẬP NHẬT"));
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x001F9A78 File Offset: 0x001F7C78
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
			this.txtKieuKham.ClearMe();
			this.txtPhongkham.ClearMe();
			this.txtSoBA.Clear();
			this.txtLoaiBN.SetCode("-1");
			this.txtNoigioithieu.Clear();
			this.txtEmail.Clear();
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
			this.txtTEN_BN.Focus();
			this.AllowTextChanged = true;
			this.MEnAction = action.Insert;
			if (PropertyLib._KCBProperties.SexInput)
			{
				this.cboPatientSex.SelectedIndex = -1;
			}
			this.m_dtDangkyPhongkham.Clear();
			if (this.MEnAction == action.Insert)
			{
				this.dtpInputDate.Value = globalVariables.SysDate;
				this.dtCreateDate.Value = globalVariables.SysDate;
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

		// Token: 0x06001068 RID: 4200 RVA: 0x001F9D1C File Offset: 0x001F7F1C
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
					this.AutoFindLastExamandFetchIntoControls(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan].ToString(), string.Empty);
				}
				else
				{
					frm_CHON_BENHNHAN frm_CHON_BENHNHAN = new frm_CHON_BENHNHAN();
					frm_CHON_BENHNHAN.temdt = dataTable;
					frm_CHON_BENHNHAN.ShowDialog();
					if (!frm_CHON_BENHNHAN.mv_bCancel)
					{
						this.AutoFindLastExamandFetchIntoControls(frm_CHON_BENHNHAN.Patient_ID, string.Empty);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("FindPatient().Exception-->" + ex.Message);
			}
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x001F9E5C File Offset: 0x001F805C
		private void LoadThongtinBenhnhan()
		{
			this.PtramBhytCu = 0m;
			this.PtramBhytGocCu = 0m;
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
					this.dtpBOD.Value = new DateTime((int)this.objBenhnhan.NamSinh.Value, 1, 1);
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
				this.objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtMaLankham.Text.Trim(), "")).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtMaBN.Text.Trim(), -1)).ExecuteSingle<KcbLuotkham>();
				if (this.objLuotkham != null)
				{
					KcbDangkySokham kcbDangkySokham = new Select().From(KcbDangkySokham.Schema).Where(KcbDangkySokham.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(KcbDangkySokham.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).ExecuteSingle<KcbDangkySokham>();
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
					this.txtSoBA.Text = Utility.sDbnull(this.objLuotkham.SoBenhAn, "-1");
					this.m_strMaluotkham = this.objLuotkham.MaLuotkham;
					this.txtLoaikham.SetCode(this.objLuotkham.KieuKham);
					this.txtSolankham.Text = Utility.sDbnull(this.objLuotkham.SolanKham);
					this._IdDoituongKcb = this.objLuotkham.IdDoituongKcb;
					this.dtpInputDate.Value = this.objLuotkham.NgayTiepdon;
					this.txtEmail.Text = this.objLuotkham.Email;
					this.txtNguoiLienhe.Text = this.objBenhnhan.NguoiLienhe;
					this.txtNoigioithieu.Text = this.objLuotkham.NoiGioithieu;
					this.txtLoaiBN.SetCode(this.objLuotkham.NhomBenhnhan);
					if (this.objLuotkham.LoaiTuoi > 0)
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
						this.txtTuoi.Text = Utility.sDbnull(this.objLuotkham.Tuoi, "0");
						UIAction.SetText(this.lblLoaituoi, (this.objLuotkham.LoaiTuoi == 0) ? "" : ((this.objLuotkham.LoaiTuoi == 1) ? "Tháng" : "Tuần"));
					}
					else
					{
						this.txtTuoi.Text = Utility.sDbnull(globalVariables.SysDate.Year - Utility.Int32Dbnull(this.objBenhnhan.NamSinh, 0));
					}
					this._allowAgeChanged = true;
					this._MaDoituongKcb = Utility.sDbnull(this.objLuotkham.MaDoituongKcb);
					this._objDoituongKcb = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(this._MaDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
					this.ChangeObjectRegion();
					this.PtramBhytCu = Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0);
					this.PtramBhytGocCu = Utility.DecimaltoDbnull(this.objLuotkham.PtramBhytGoc, 0);
					this._IdDoituongKcb = this._objDoituongKcb.IdDoituongKcb;
					this._TenDoituongKcb = this._objDoituongKcb.TenDoituongKcb;
					this.cboDoituongKCB.SelectedIndex = Utility.GetSelectedIndex(this.cboDoituongKCB, this._MaDoituongKcb);
					this.txtTrieuChungBD._Text = Utility.sDbnull(this.objLuotkham.TrieuChung);
				}
			}
		}

		// Token: 0x0600106A RID: 4202 RVA: 0x001FA4A4 File Offset: 0x001F86A4
		private void ChangeObjectRegion()
		{
			if (this._objDoituongKcb != null)
			{
				this._IdDoituongKcb = this._objDoituongKcb.IdDoituongKcb;
				this._IdLoaidoituongKcb = this._objDoituongKcb.IdLoaidoituongKcb;
				this._TenDoituongKcb = this._objDoituongKcb.TenDoituongKcb;
				this.PtramBhytCu = this._objDoituongKcb.PhantramTraituyen.Value;
				this.PtramBhytGocCu = this.PtramBhytCu;
				this.txtTEN_BN.Focus();
			}
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x001FA528 File Offset: 0x001F8728
		private void LaydanhsachdangkyKcb()
		{
			this.m_dtDangkyPhongkham = this._kcbDangky.LayDsachDvuKCB(this.txtMaLankham.Text, Utility.Int64Dbnull(this.txtMaBN.Text));
			Utility.SetDataSourceForDataGridEx(this.grdRegExam, this.m_dtDangkyPhongkham, false, true, "", "Id_kham desc");
			this.ModifyButtonCommandRegExam();
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x001FA588 File Offset: 0x001F8788
		private bool NotPayment(string patient_ID, ref string NgayKhamGanNhat)
		{
			bool result;
			try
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
			catch (Exception ex)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x001FA6A8 File Offset: 0x001F88A8
		private void AutoFindLastExamandFetchIntoControls(string patientID, string sobhyt)
		{
			try
			{
				if (Utility.CheckLockObject(this.m_strMaluotkham, "Tiếp đón", "TD"))
				{
					SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(patientID);
					if (!string.IsNullOrEmpty(sobhyt))
					{
						sqlQuery.And(KcbLuotkham.Columns.MatheBhyt).IsEqualTo(sobhyt);
					}
					sqlQuery.OrderDesc(new string[]
					{
						KcbLuotkham.Columns.NgayTiepdon
					});
					KcbLuotkham kcbLuotkham = sqlQuery.ExecuteSingle<KcbLuotkham>();
					if (kcbLuotkham != null)
					{
						this.txtMaBN.Text = patientID;
						this.txtMaLankham.Text = Utility.sDbnull(kcbLuotkham.MaLuotkham);
						this.m_strMaluotkham = kcbLuotkham.MaLuotkham;
						this.MEnAction = action.Update;
						this.AllowTextChanged = false;
						this.LoadThongtinBenhnhan();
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
									this.m_dtDangkyPhongkham.Rows.Clear();
									this.txtKieuKham.Select();
								}
								else if (days < num2)
								{
									DialogResult dialogResult = MessageBox.Show(string.Concat(new object[]
									{
										"Bác Sỹ hẹn :  ",
										num2,
										"ngày\nNgày khám gần nhất:  ",
										ngayTao,
										"\nCòn: ",
										num3,
										" ngày nữa mới được tái khám\nBạn có muốn tiếp tục thêm lần khám "
									}), "Thông Báo", MessageBoxButtons.YesNo);
									if (dialogResult == DialogResult.Yes)
									{
										this.MEnAction = action.Add;
										this.SinhMaLanKham();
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

		// Token: 0x0600106E RID: 4206 RVA: 0x001FABDC File Offset: 0x001F8DDC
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

		// Token: 0x0600106F RID: 4207 RVA: 0x001FACB0 File Offset: 0x001F8EB0
		private void StatusControl()
		{
			if (THU_VIEN_CHUNG.IsNgoaiGio())
			{
				this.Text = "Bệnh nhân đang khám dịch vụ ngoài giờ";
			}
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x001FACD8 File Offset: 0x001F8ED8
		private void cmdThemMoiBN_Click(object sender, EventArgs e)
		{
			this.ResetLuotkham();
			this.ClearControl();
			this.SinhMaLanKham();
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x001FACF0 File Offset: 0x001F8EF0
		private void cmdThemmoiDiachinh_Click(object sender, EventArgs e)
		{
			frm_themmoi_diachinh_new frm_themmoi_diachinh_new = new frm_themmoi_diachinh_new();
			frm_themmoi_diachinh_new.ShowDialog();
			if (frm_themmoi_diachinh_new.m_blnHasChanged)
			{
				this.AddAutoCompleteDiaChi();
			}
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x001FAD24 File Offset: 0x001F8F24
		private void AddAutoCompleteDiaChi()
		{
			this.txtDiachi.dtData = globalVariables.dtAutocompleteAddress.Copy();
			this.txtDiachi.AutoCompleteList = globalVariables.LstAutocompleteAddressSource;
			this.txtDiachi.CaseSensitive = false;
			this.txtDiachi.MinTypedCharacters = 1;
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x001FAD74 File Offset: 0x001F8F74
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

		// Token: 0x06001074 RID: 4212 RVA: 0x001FAFB8 File Offset: 0x001F91B8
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
			}
			this.ModifyQms();
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x001FB168 File Offset: 0x001F9368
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

		// Token: 0x06001076 RID: 4214 RVA: 0x001FB330 File Offset: 0x001F9530
		private void cmdStart_Click(object sender, EventArgs e)
		{
			globalVariables.b_QMS_Stop = false;
			this.ShowQMSOnScreen2();
			this.ModifyQms();
		}

		// Token: 0x06001077 RID: 4215 RVA: 0x001FB347 File Offset: 0x001F9547
		private void chkTudongthemmoi_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._KCBProperties.Tudongthemmoi = this.chkTudongthemmoi.Checked;
			PropertyLib.SaveProperty(PropertyLib._KCBProperties);
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x001FB36C File Offset: 0x001F956C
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

		// Token: 0x06001079 RID: 4217 RVA: 0x001FB3C4 File Offset: 0x001F95C4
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

		// Token: 0x0600107A RID: 4218 RVA: 0x001FB528 File Offset: 0x001F9728
		private void HuyThanhtoan()
		{
			try
			{
				string lydohuy = "";
				if (Utility.isValidGrid(this.grdRegExam))
				{
					if (this.objLuotkham == null)
					{
						this.objLuotkham = this.TaoLuotkham();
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

		// Token: 0x0600107B RID: 4219 RVA: 0x001FBAA4 File Offset: 0x001F9CA4
		private KcbLuotkham TaoLuotkham()
		{
			KcbLuotkham result;
			try
			{
				if (this.MEnAction == action.Insert || this.MEnAction == action.Add)
				{
					this.objLuotkham = new KcbLuotkham();
					this.objLuotkham.IsNew = true;
				}
				else
				{
					if (this.objLuotkham == null)
					{
						this.objLuotkham = ReadOnlyRecord<KcbLuotkham>.FetchByID(this.m_strMaluotkham);
					}
					this.objLuotkham.MarkOld();
					this.objLuotkham.IsNew = false;
				}
				this.objLuotkham.KieuKham = this.txtLoaikham.myCode;
				this.objLuotkham.NhomBenhnhan = this.objLuotkham.KieuKham;
				this.objLuotkham.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
				this.objLuotkham.Noitru = new byte?(0);
				this.objLuotkham.IdDoituongKcb = this._IdDoituongKcb;
				this.objLuotkham.IdLoaidoituongKcb = new byte?(this._IdLoaidoituongKcb);
				this.objLuotkham.Locked = 0;
				this.objLuotkham.HienthiBaocao = 1;
				this.objLuotkham.TrangthaiCapcuu = new int?(0);
				this.objLuotkham.IdKhoatiepnhan = new short?(globalVariables.idKhoatheoMay);
				this.objLuotkham.NguoiTao = globalVariables.UserName;
				this.objLuotkham.NgayTao = globalVariables.SysDate;
				this.objLuotkham.Cmt = Utility.sDbnull(this.txtCMT.Text, "");
				this.objLuotkham.DiaChi = this.txtDiachi.Text;
				this.objLuotkham.CachTao = new byte?(0);
				this.objLuotkham.SoBenhAn = Utility.sDbnull(this.txtSoBA.Text, "-1");
				this.objLuotkham.Email = this.txtEmail.Text;
				this.objLuotkham.NoiGioithieu = this.txtNoigioithieu.Text;
				long num = DateAndTime.DateDiff(DateInterval.WeekOfYear, this.dtpBOD.Value, this.dtCreateDate.Value, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
				long num2 = DateAndTime.DateDiff(DateInterval.Month, this.dtpBOD.Value, this.dtCreateDate.Value, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
				long num3 = DateAndTime.DateDiff(DateInterval.Year, this.dtpBOD.Value, this.dtCreateDate.Value, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
				int num4 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHTUOI_THEOTUAN", "6", false));
				int num5 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHTUOI_THEOTHANG", "17", false));
				this.objLuotkham.Tuoi = (int)((this.dtpBOD.CustomFormat == "yyyy") ? num3 : ((num2 <= (long)num4) ? num : ((num2 <= (long)num5) ? num2 : num3)));
				this.objLuotkham.LoaiTuoi = ((this.dtpBOD.CustomFormat == "yyyy") ? 0 : ((num2 <= (long)num4) ? 2 : ((num2 <= (long)num5) ? 1 : 0)));
				this.objLuotkham.NhomBenhnhan = this.txtLoaiBN.myCode;
				this.objLuotkham.IdBenhvienDen = new short?(-1);
				this.objLuotkham.TthaiChuyenden = new byte?(0);
				if (THU_VIEN_CHUNG.IsBaoHiem(this._IdLoaidoituongKcb))
				{
					this.objLuotkham.MaKcbbd = "";
					this.objLuotkham.NoiDongtrusoKcbbd = "";
					this.objLuotkham.MaNoicapBhyt = "";
					this.objLuotkham.LuongCoban = new decimal?(globalVariables.LUONGCOBAN);
					this.objLuotkham.MatheBhyt = "";
					this.objLuotkham.MaDoituongBhyt = "";
					this.objLuotkham.MaQuyenloi = null;
					this.objLuotkham.DungTuyen = new byte?(1);
					this.objLuotkham.MadtuongSinhsong = "";
					this.objLuotkham.GiayBhyt = new byte?(0);
					this.objLuotkham.NgayketthucBhyt = null;
					this.objLuotkham.NgaybatdauBhyt = null;
					this.objLuotkham.NoicapBhyt = "";
					this.objLuotkham.DiachiBhyt = "";
				}
				else
				{
					this.objLuotkham.GiayBhyt = new byte?(0);
					this.objLuotkham.MadtuongSinhsong = "";
					this.objLuotkham.MaKcbbd = "";
					this.objLuotkham.NoiDongtrusoKcbbd = "";
					this.objLuotkham.MaNoicapBhyt = "";
					this.objLuotkham.LuongCoban = new decimal?(globalVariables.LUONGCOBAN);
					this.objLuotkham.MatheBhyt = "";
					this.objLuotkham.MaDoituongBhyt = "";
					this.objLuotkham.MaQuyenloi = new int?(-1);
					this.objLuotkham.DungTuyen = new byte?(0);
					this.objLuotkham.NgayketthucBhyt = null;
					this.objLuotkham.NgaybatdauBhyt = null;
					this.objLuotkham.NoicapBhyt = "";
					this.objLuotkham.DiachiBhyt = "";
				}
				this.objLuotkham.SolanKham = new short?(Utility.Int16Dbnull(this.txtSolankham.Text, 0));
				this.objLuotkham.TrieuChung = Utility.ReplaceStr(this.txtTrieuChungBD.Text);
				if (this.MEnAction == action.Update)
				{
					this.txtMaLankham.Text = this.m_strMaluotkham;
				}
				this.objLuotkham.MaLuotkham = Utility.sDbnull(this.txtMaLankham.Text, "");
				this.objLuotkham.IdBenhnhan = Utility.Int64Dbnull(this.txtMaBN.Text, -1);
				DmucDoituongkcb dmucDoituongkcb = ReadOnlyRecord<DmucDoituongkcb>.FetchByID((int)this._IdDoituongKcb);
				if (dmucDoituongkcb != null)
				{
					this.objLuotkham.MaDoituongKcb = Utility.sDbnull(dmucDoituongkcb.MaDoituongKcb, "");
				}
				if (this.MEnAction == action.Update)
				{
					this.objLuotkham.NgayTiepdon = this.dtCreateDate.Value;
					this.objLuotkham.NguoiSua = globalVariables.UserName;
					this.objLuotkham.NgaySua = new DateTime?(globalVariables.SysDate);
					this.objLuotkham.IpMaysua = globalVariables.gv_strIPAddress;
					this.objLuotkham.TenMaysua = globalVariables.gv_strComputerName;
				}
				if (this.MEnAction == action.Add || this.MEnAction == action.Insert)
				{
					this.objLuotkham.NgayTiepdon = this.dtCreateDate.Value;
					this.objLuotkham.NguoiTiepdon = globalVariables.UserName;
					this.objLuotkham.IpMaytao = globalVariables.gv_strIPAddress;
					this.objLuotkham.TenMaytao = globalVariables.gv_strComputerName;
				}
				this.objLuotkham.PtramBhytGoc = new decimal?(0m);
				this.objLuotkham.PtramBhyt = new decimal?(0m);
				result = this.objLuotkham;
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi tạo thông tin lượt khám", ex);
				result = null;
			}
			return result;
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x001FC230 File Offset: 0x001FA430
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

		// Token: 0x0600107D RID: 4221 RVA: 0x001FC3D8 File Offset: 0x001FA5D8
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
						if (this.objLuotkham == null)
						{
							this.objLuotkham = this.TaoLuotkham();
						}
						if (Utility.Int32Dbnull(this.objLuotkham.TrangthaiNoitru, 0) >= Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CHAN_THANHTOANNGOAITRU", "2", false), 2))
						{
							Utility.ShowMsg("Bệnh nhân này đã ở trạng thái nội trú nên hệ thống không cho phép thanh toán ngoại trú nữa");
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
											new INPHIEU_THANHTOAN_NGOAITRU().InBienlai(false, num2, this.objLuotkham);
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

		// Token: 0x0600107E RID: 4222 RVA: 0x001FC780 File Offset: 0x001FA980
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
				kcbThanhtoanChitiet.PtramBhyt = this.objLuotkham.PtramBhyt.Value;
				kcbThanhtoanChitiet.PtramBhytGoc = new decimal?(this.objLuotkham.PtramBhytGoc.Value);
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
				kcbThanhtoanChitiet.MaDoituongKcb = this._MaDoituongKcb;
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

		// Token: 0x0600107F RID: 4223 RVA: 0x001FCBE4 File Offset: 0x001FADE4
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

		// Token: 0x06001080 RID: 4224 RVA: 0x001FCDB8 File Offset: 0x001FAFB8
		private KcbThanhtoanChitiet Taodulieuthanhtoansokham()
		{
			KcbThanhtoanChitiet kcbThanhtoanChitiet = null;
			KcbDangkySokham kcbDangkySokham = this.TaosoKCB();
			KcbDangkySokham kcbDangkySokham2 = new Select().From(KcbDangkySokham.Schema).Where(KcbDangkySokham.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(KcbDangkySokham.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).ExecuteSingle<KcbDangkySokham>();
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
					kcbThanhtoanChitiet.MaDoituongKcb = this._MaDoituongKcb;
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

		// Token: 0x06001081 RID: 4225 RVA: 0x001FD0AC File Offset: 0x001FB2AC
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

		// Token: 0x06001082 RID: 4226 RVA: 0x001FD1A0 File Offset: 0x001FB3A0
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

		// Token: 0x06001083 RID: 4227 RVA: 0x001FD294 File Offset: 0x001FB494
		private void cmdInPhieuKham_Click(object sender, EventArgs e)
		{
			this.InPhieu();
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x001FD2A0 File Offset: 0x001FB4A0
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

		// Token: 0x06001085 RID: 4229 RVA: 0x001FD344 File Offset: 0x001FB544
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

		// Token: 0x06001086 RID: 4230 RVA: 0x001FD4E8 File Offset: 0x001FB6E8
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
					if (this.objLuotkham == null)
					{
						this.objLuotkham = this.TaoLuotkham();
					}
					if (this.objLuotkham != null)
					{
						KcbInphieu.INPHIEU_KHAM(Utility.sDbnull(this.objLuotkham.MaDoituongKcb), dataTable, "PHIẾU KHÁM BỆNH", (PropertyLib._MayInProperties.CoGiayInPhieuKCB == Papersize.A5) ? "A5" : "A4");
					}
				}
			}
		}

		// Token: 0x06001087 RID: 4231 RVA: 0x001FD728 File Offset: 0x001FB928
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
					Utility.SetParameterValue(report, "GT_TUOI", this.cboPatientSex.Text + " - " + this.txtTuoi.Text + " tuổi");
					string pVal = "Không có thẻ";
					string pVal2 = "Không có hạn";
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

		// Token: 0x06001088 RID: 4232 RVA: 0x001FDA20 File Offset: 0x001FBC20
		private void cmdXoaKham_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdRegExam))
			{
				this.HuyThamKham();
			}
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x001FDA74 File Offset: 0x001FBC74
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

		// Token: 0x0600108A RID: 4234 RVA: 0x001FDC38 File Offset: 0x001FBE38
		private void cmdInBienlai_Click(object sender, EventArgs e)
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

		// Token: 0x0600108B RID: 4235 RVA: 0x001FDCAC File Offset: 0x001FBEAC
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

		// Token: 0x0600108C RID: 4236 RVA: 0x001FDD14 File Offset: 0x001FBF14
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

		// Token: 0x0600108D RID: 4237 RVA: 0x001FDE38 File Offset: 0x001FC038
		private void ctxBOD_Click(object sender, EventArgs e)
		{
			this.dtpBOD.CustomFormat = (this.mnuBOD.Checked ? "dd/MM/yyyy HH:mm" : "yyyy");
			this.txtTuoi.Enabled = (this.dtpBOD.CustomFormat == "yyyy");
			this.lblLoaituoi.Visible = (this.dtpBOD.CustomFormat != "yyyy");
			this.dtpBOD_TextChanged(this.dtpBOD, e);
		}

		// Token: 0x0600108E RID: 4238 RVA: 0x001FDEBC File Offset: 0x001FC0BC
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

		// Token: 0x04001B92 RID: 7058
		public string Maluotkham = "";

		// Token: 0x04001B93 RID: 7059
		public int _mabenhnhan = -1;

		// Token: 0x04001B94 RID: 7060
		private readonly KCB_DANGKY _kcbDangky = new KCB_DANGKY();

		// Token: 0x04001B95 RID: 7061
		private readonly KCB_QMS _KCB_QMS = new KCB_QMS();

		// Token: 0x04001B96 RID: 7062
		private readonly string strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\SaveAndPrintConfig.txt";

		// Token: 0x04001B97 RID: 7063
		private string MA_DTUONG = "DV";

		// Token: 0x04001B98 RID: 7064
		private string SoBHYT = "";

		// Token: 0x04001B99 RID: 7065
		private string TrongGio = "";

		// Token: 0x04001B9A RID: 7066
		public bool m_blnCancel;

		// Token: 0x04001B9B RID: 7067
		private bool b_HasLoaded;

		// Token: 0x04001B9C RID: 7068
		private bool b_HasSecondScreen;

		// Token: 0x04001B9D RID: 7069
		private bool b_NhapNamSinh;

		// Token: 0x04001B9E RID: 7070
		public SysTrace myTrace;

		// Token: 0x04001B9F RID: 7071
		public GridEX grdList;

		// Token: 0x04001BA0 RID: 7072
		private bool hasjustpressBACKKey;

		// Token: 0x04001BA1 RID: 7073
		private bool isAutoFinding;

		// Token: 0x04001BA2 RID: 7074
		private bool m_blnHasJustInsert = false;

		// Token: 0x04001BA3 RID: 7075
		private DataTable m_DC;

		// Token: 0x04001BA4 RID: 7076
		private bool currentQMS = false;

		// Token: 0x04001BA5 RID: 7077
		private DataTable m_dtDanhsachDichvuKCB = new DataTable();

		// Token: 0x04001BA6 RID: 7078
		private DataTable m_PhongKham = new DataTable();

		// Token: 0x04001BA7 RID: 7079
		private DataTable m_kieuKham;

		// Token: 0x04001BA8 RID: 7080
		private DataTable m_dtChoKham = new DataTable();

		// Token: 0x04001BA9 RID: 7081
		public action MEnAction = action.Insert;

		// Token: 0x04001BAA RID: 7082
		private DataTable m_dtDangkyPhongkham = new DataTable();

		// Token: 0x04001BAB RID: 7083
		private DataTable mdt_DataQuyenhuyen;

		// Token: 0x04001BAC RID: 7084
		private frm_ScreenSoKham _QMSScreen;

		// Token: 0x04001BAD RID: 7085
		public DataTable m_dtPatient = new DataTable();

		// Token: 0x04001BAE RID: 7086
		private string m_strMaluotkham = "";

		// Token: 0x04001BAF RID: 7087
		private string Args = "ALL";

		// Token: 0x04001BB0 RID: 7088
		private bool AutoLoad = false;

		// Token: 0x04001BB1 RID: 7089
		private int QMS_IdDichvuKcb = 0;

		// Token: 0x04001BB2 RID: 7090
		private int IdQMS = 0;

		// Token: 0x04001BB3 RID: 7091
		private bool AllowTextChanged;

		// Token: 0x04001BB4 RID: 7092
		private string _rowFilter = "1=1";

		// Token: 0x04001BB5 RID: 7093
		private string _rowFilterQuanHuyen = "1=1";

		// Token: 0x04001BB6 RID: 7094
		private byte _IdLoaidoituongKcb = 1;

		// Token: 0x04001BB7 RID: 7095
		private short _IdDoituongKcb = 1;

		// Token: 0x04001BB8 RID: 7096
		private string _MaDoituongKcb = "DV";

		// Token: 0x04001BB9 RID: 7097
		private string _TenDoituongKcb = "Dịch vụ";

		// Token: 0x04001BBA RID: 7098
		private bool _allowAgeChanged = true;

		// Token: 0x04001BBB RID: 7099
		private decimal PtramBhytCu = 0m;

		// Token: 0x04001BBC RID: 7100
		private decimal PtramBhytGocCu = 0m;

		// Token: 0x04001BBD RID: 7101
		private KcbLuotkham objLuotkham = null;

		// Token: 0x04001BBE RID: 7102
		private DmucDoituongkcb _objDoituongKcb = null;

		// Token: 0x04001BBF RID: 7103
		private KcbDanhsachBenhnhan objBenhnhan = null;

		// Token: 0x04001BC0 RID: 7104
		private bool blnManual;

		// Token: 0x020000C6 RID: 198
		// (Invoke) Token: 0x06001097 RID: 4247
		public delegate void OnActionSuccess();
	}
}
