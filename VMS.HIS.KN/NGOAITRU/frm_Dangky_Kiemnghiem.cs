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
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.Libs;
using VNS.Libs.AppType;
using VNS.Properties;
using VNS.UCs;

namespace VMS.HIS.KN.NGOAITRU
{
	// Token: 0x02000009 RID: 9
	public partial class frm_Dangky_Kiemnghiem : Form
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x00012120 File Offset: 0x00010320
		public frm_Dangky_Kiemnghiem(string Args)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Args = Args;
			this.dtCreateDate.Value = globalVariables.SysDate;
			this.InitEvents();
			this.CauHinhKCB();
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060000A3 RID: 163 RVA: 0x00012274 File Offset: 0x00010474
		// (remove) Token: 0x060000A4 RID: 164 RVA: 0x000122B0 File Offset: 0x000104B0
		public event frm_Dangky_Kiemnghiem.OnActionSuccess _OnActionSuccess;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060000A5 RID: 165 RVA: 0x000122EC File Offset: 0x000104EC
		// (remove) Token: 0x060000A6 RID: 166 RVA: 0x00012328 File Offset: 0x00010528
		public event frm_Dangky_Kiemnghiem.OnAssign _OnAssign;

		// Token: 0x060000A7 RID: 167 RVA: 0x00012364 File Offset: 0x00010564
		private void InitEvents()
		{
			base.FormClosing += this.frm_Dangky_Kiemnghiem_FormClosing;
			base.Load += this.frm_Dangky_Kiemnghiem_Load;
			base.KeyDown += this.frm_Dangky_Kiemnghiem_KeyDown;
			this.txtMaBN.KeyDown += this.txtMaBN_KeyDown;
			this.txtMaLankham.KeyDown += this.txtMaLankham_KeyDown;
			this.txtTenKH.TextChanged += this.txtTEN_BN_TextChanged;
			this.cmdConfig.Click += this.cmdConfig_Click;
			this.chkTudongthemmoi.CheckedChanged += this.chkTudongthemmoi_CheckedChanged;
			this.cboDoituongKCB.SelectedIndexChanged += this.cboDoituongKCB_SelectedIndexChanged;
			this.cmdThemmoiDiachinh.Click += this.cmdThemmoiDiachinh_Click;
			this.txtMaLankham.LostFocus += this.txtMaLankham_LostFocus;
			this.txtTenKH._OnShowData += this.txtTenKH__OnShowData;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00012484 File Offset: 0x00010684
		private void txtTenKH__OnShowData()
		{
			DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(this.txtTenKH.LOAI_DANHMUC);
			_DMUC_DCHUNG.ShowDialog();
			if (!_DMUC_DCHUNG.m_blnCancel)
			{
				string oldCode = this.txtTenKH.myCode;
				this.txtTenKH.Init();
				this.txtTenKH.SetCode(oldCode);
				this.txtTenKH.Focus();
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000124E8 File Offset: 0x000106E8
		private void txtMaLankham_LostFocus(object sender, EventArgs e)
		{
			if (Utility.DoTrim(this.txtMaLankham.Text).Length >= 8 && Utility.DoTrim(this.txtMaLankham.Text) != this.m_strMaluotkham)
			{
				int reval = 0;
				StoredProcedure spitem = SPs.KcbKiemtraMalankhamNhaptay(globalVariables.UserName, new byte?(1), this.m_strMaluotkham, Utility.DoTrim(this.txtMaLankham.Text), new int?(reval));
				spitem.Execute();
				reval = Utility.Int32Dbnull(spitem.OutputValues[0], -1);
				if (reval != 0)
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

		// Token: 0x060000AA RID: 170 RVA: 0x000125EC File Offset: 0x000107EC
		private void cmdThemmoiDiachinh_Click(object sender, EventArgs e)
		{
			frm_themmoi_diachinh_new _themmoi_diachinh = new frm_themmoi_diachinh_new();
			_themmoi_diachinh.ShowDialog();
			if (_themmoi_diachinh.m_blnHasChanged)
			{
				this.AddAutoCompleteDiaChi();
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00012620 File Offset: 0x00010820
		private void cboDoituongKCB_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.AllowTextChanged)
				{
					this._MaDoituongKcb = Utility.sDbnull(this.cboDoituongKCB.SelectedValue);
					this.objDoituongKCB = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(this._MaDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
					this.ChangeObjectRegion();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000126A8 File Offset: 0x000108A8
		private void chkTudongthemmoi_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._KCBProperties.Tudongthemmoi = this.chkTudongthemmoi.Checked;
			PropertyLib.SaveProperty(PropertyLib._KCBProperties);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000126CC File Offset: 0x000108CC
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			frm_Properties frm = new frm_Properties(PropertyLib._KCBProperties);
			frm.ShowDialog();
			this.CauHinhKCB();
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000126F4 File Offset: 0x000108F4
		private void txtMaLankham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this.txtMaLankham.Text.Trim() != "")
			{
				this.isAutoFinding = true;
				string patient_ID = Utility.GetYY(globalVariables.SysDate) + Utility.FormatNumberToString(Utility.Int32Dbnull(this.txtMaLankham.Text, 0), "000000");
				this.txtMaLankham.Text = patient_ID;
				this.ResetLuotkham();
				this.FindPatientIDbyMaLanKham(this.txtMaLankham.Text.Trim());
				this.isAutoFinding = false;
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0001279C File Offset: 0x0001099C
		private void txtMaBN_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this.txtMaBN.Text.Trim() != "")
			{
				this.isAutoFinding = true;
				this.FindPatient(this.txtMaBN.Text.Trim());
				this.isAutoFinding = false;
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00012800 File Offset: 0x00010A00
		private bool NotPayment(string patient_ID, ref string NgayKhamGanNhat)
		{
			bool result;
			try
			{
				DataTable temdt = this._KCB_DANGKY.KcbLaythongtinBenhnhan(Utility.Int64Dbnull(this.grdList.GetValue(KnDangkyXn.Columns.IdKhachhang)));
				if (temdt != null && temdt.Rows.Count <= 0)
				{
					NgayKhamGanNhat = "NOREG";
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

		// Token: 0x060000B1 RID: 177 RVA: 0x00012874 File Offset: 0x00010A74
		private void FindPatient(string patient_ID)
		{
			try
			{
				QueryCommand cmd = KnDanhsachKhachhang.CreateQuery().BuildCommand();
				cmd.CommandType = CommandType.Text;
				cmd.CommandSql = "Select id_benhnhan,ten_benhnhan,gioi_tinh from kcb_danhsach_benhnhan where id_benhnhan like '%" + patient_ID + "%'";
				DataTable temdt = DataService.GetDataSet(cmd).Tables[0];
				if (temdt.Rows.Count == 1)
				{
					this.AutoFindLastExamandFetchIntoControls(temdt.Rows[0][KnDanhsachKhachhang.Columns.IdKhachhang].ToString(), string.Empty);
				}
				else
				{
					DataRow[] arrDr = temdt.Select("id_benhnhan=" + patient_ID);
					if (arrDr.Length == 1)
					{
						this.AutoFindLastExamandFetchIntoControls(arrDr[0][KnDanhsachKhachhang.Columns.IdKhachhang].ToString(), string.Empty);
					}
					else
					{
						frm_CHON_BENHNHAN _ChonBN = new frm_CHON_BENHNHAN();
						_ChonBN.temdt = temdt;
						_ChonBN.ShowDialog();
						if (!_ChonBN.mv_bCancel)
						{
							this.AutoFindLastExamandFetchIntoControls(_ChonBN.Patient_ID, string.Empty);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("FindPatient().Exception-->" + ex.Message);
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x000129AC File Offset: 0x00010BAC
		private void FindPatientIDbyMaLanKham(string malankham)
		{
			try
			{
				QueryCommand cmd = KnDanhsachKhachhang.CreateQuery().BuildCommand();
				cmd.CommandType = CommandType.Text;
				cmd.CommandSql = "Select id_benhnhan,ten_benhnhan,gioi_tinh from kcb_danhsach_benhnhan p where exists(select 1 from kcb_luotkham where id_benhnhan=P.id_benhnhan and ma_luotkham like '%" + malankham + "%')";
				DataTable temdt = DataService.GetDataSet(cmd).Tables[0];
				if (temdt.Rows.Count > 0)
				{
					if (temdt.Rows.Count == 1)
					{
						this.AutoFindLastExamandFetchIntoControls(temdt.Rows[0][KnDanhsachKhachhang.Columns.IdKhachhang].ToString(), string.Empty);
					}
					else
					{
						frm_CHON_BENHNHAN _ChonBN = new frm_CHON_BENHNHAN();
						_ChonBN.temdt = temdt;
						_ChonBN.ShowDialog();
						if (!_ChonBN.mv_bCancel)
						{
							this.AutoFindLastExamandFetchIntoControls(_ChonBN.Patient_ID, string.Empty);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("FindPatient().Exception-->" + ex.Message);
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00012AB8 File Offset: 0x00010CB8
		private void AutoFindLastExamandFetchIntoControls(string patientID, string sobhyt)
		{
			try
			{
				if (Utility.CheckLockObject(this.m_strMaluotkham, "Tiếp đón", "TD"))
				{
					this.ResetLuotkham();
					SqlQuery sqlQuery = new Select().From(KnDangkyXn.Schema).Where(KnDangkyXn.Columns.IdKhachhang).IsEqualTo(patientID);
					KnDangkyXn objDangkyXn = sqlQuery.ExecuteSingle<KnDangkyXn>();
					if (objDangkyXn != null)
					{
						this.txtMaBN.Text = patientID;
						this.txtMaLankham.Text = Utility.sDbnull(objDangkyXn.MaDangky);
						this.m_strMaluotkham = objDangkyXn.MaDangky;
						this.m_enAction = action.Update;
						this.AllowTextChanged = false;
						this.LoadThongtinBenhnhan();
						string ngay_kham = globalVariables.SysDate.ToString("dd/MM/yyyy");
						if (!this.NotPayment(this.txtMaBN.Text.Trim(), ref ngay_kham))
						{
							KcbChandoanKetluan _Info = new Select().From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.MaLuotkhamColumn).IsEqualTo(objDangkyXn.MaDangky).ExecuteSingle<KcbChandoanKetluan>();
							bool flag;
							if (_Info != null)
							{
								short? songayDieutri = _Info.SongayDieutri;
								int? num = (songayDieutri != null) ? new int?((int)songayDieutri.GetValueOrDefault()) : null;
								flag = (num == null);
							}
							else
							{
								flag = true;
							}
							if (!flag)
							{
								int SoNgayDieuTri;
								if (_Info.SongayDieutri.Value.ToString() == "")
								{
									SoNgayDieuTri = 0;
								}
								else
								{
									SoNgayDieuTri = (int)_Info.SongayDieutri.Value;
								}
								DateTime ngaykhamcu = _Info.NgayTao;
								DateTime ngaykhammoi = globalVariables.SysDate;
								int kt = (ngaykhammoi - ngaykhamcu).Days;
								int kt2 = SoNgayDieuTri - kt;
								kt2 = Utility.Int32Dbnull(kt2);
								if (kt >= SoNgayDieuTri)
								{
									this.m_enAction = action.Add;
									this.SinhMaLanKham();
									this.chkPhongchuyenmon.Focus();
								}
								else if (kt < SoNgayDieuTri)
								{
									DialogResult dialogResult = MessageBox.Show(string.Concat(new object[]
									{
										"Bác Sỹ hẹn :  ",
										SoNgayDieuTri,
										"ngày\nNgày khám gần nhất:  ",
										ngaykhamcu,
										"\nCòn: ",
										kt2,
										" ngày nữa mới được tái khám\nBạn có muốn tiếp tục thêm lần đăng ký "
									}), "Thông Báo", MessageBoxButtons.YesNo);
									if (dialogResult == DialogResult.Yes)
									{
										this.m_enAction = action.Add;
										this.SinhMaLanKham();
										this.chkPhongchuyenmon.Focus();
									}
									else if (dialogResult == DialogResult.No)
									{
										this.ClearControl();
										return;
									}
								}
							}
						}
						else if (ngay_kham == "NOREG" || ngay_kham == globalVariables.SysDate.ToString("dd/MM/yyyy"))
						{
							if (ngay_kham == "NOREG")
							{
								if (globalVariables.SysDate.ToString("dd/MM/yyyy") == this.dtpInputDate.Value.ToString("dd/MM/yyyy"))
								{
									this.m_enAction = action.Update;
									Utility.ShowMsg("Khách hàng vừa được đăng ký ngày hôm nay nên hệ thống sẽ chuyển về chế độ Sửa thông tin. Nhấn OK để bắt đầu sửa");
									this.txtTenKH.Select();
								}
								else
								{
									this.m_enAction = action.Add;
									this.SinhMaLanKham();
								}
							}
							else
							{
								this.m_enAction = action.Update;
								Utility.ShowMsg("Khách hàng vừa được đăng ký ngày hôm nay nên hệ thống sẽ chuyển về chế độ Sửa thông tin. Nhấn OK để bắt đầu sửa");
								this.txtTenKH.Select();
							}
						}
						else
						{
							Utility.ShowMsg("Khách hàng đang có lần đăng ký chưa được thanh toán. Cần thanh toán hết các lần đến khám bệnh của Khách hàng trước khi thêm lần đăng ký mới. Nhấn OK để hệ thống chuyển về trạng thái thêm mới Khách hàng");
							this.cmdThemMoiBN_Click(this.cmdThemMoiBN, new EventArgs());
						}
						this.ModifyCommand();
					}
					else
					{
						Utility.ShowMsg("Khách hàng này chưa có lần đăng ký nào-->Có thể bị lỗi dữ liệu. Đề nghị liên hệ với VNS để được giải đáp");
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

		// Token: 0x060000B4 RID: 180 RVA: 0x00012EF4 File Offset: 0x000110F4
		private void frm_Dangky_Kiemnghiem_Load(object sender, EventArgs e)
		{
			try
			{
				this.AllowTextChanged = false;
				this.b_HasLoaded = false;
				Utility.SetColor(this.lblDiachiBN, (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_BATNHAP_DIACHI_BENHNHAN", "1", false) == "1") ? this.lblHoten.ForeColor : this.lblMaKH.ForeColor);
				this.AddAutoCompleteDiaChi();
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.MaDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "", false);
				this.objDoituongKCB = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(this._MaDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
				this.cboDoituongKCB.SelectedIndex = Utility.GetSelectedIndex(this.cboDoituongKCB, this._MaDoituongKcb);
				this.ChangeObjectRegion();
				if (this.m_enAction == action.Insert)
				{
					this.objDangkyXn = null;
					this.SinhMaLanKham();
					this.txtTenKH.Select();
				}
				else if (this.m_enAction == action.Update)
				{
					this.LoadThongtinBenhnhan();
					this.txtTenKH.Select();
				}
				else if (this.m_enAction == action.Add)
				{
					this.objDangkyXn = null;
					string ngay_kham = globalVariables.SysDate.ToString("dd/MM/yyyy");
					if (!this.NotPayment(this.txtMaBN.Text.Trim(), ref ngay_kham))
					{
						this.SinhMaLanKham();
						this.LoadThongtinBenhnhan();
						this.chkPhongchuyenmon.Focus();
					}
					else if (ngay_kham == "NOREG" || ngay_kham == globalVariables.SysDate.ToString("dd/MM/yyyy"))
					{
						this.LoadThongtinBenhnhan();
						if (ngay_kham == "NOREG")
						{
							if (globalVariables.SysDate.ToString("dd/MM/yyyy") == this.dtpInputDate.Value.ToString("dd/MM/yyyy"))
							{
								this.m_enAction = action.Update;
								Utility.ShowMsg("Khách hàng vừa được đăng ký ngày hôm nay nên hệ thống sẽ chuyển về chế độ Sửa thông tin. Nhấn OK để bắt đầu sửa");
								this.txtTenKH.Select();
							}
							else
							{
								this.m_enAction = action.Add;
								this.SinhMaLanKham();
								this.chkPhongchuyenmon.Focus();
							}
						}
						else
						{
							this.m_enAction = action.Update;
							Utility.ShowMsg("Khách hàng vừa được đăng ký ngày hôm nay nên hệ thống sẽ chuyển về chế độ Sửa thông tin. Nhấn OK để bắt đầu sửa");
							this.txtTenKH.Select();
						}
					}
					else
					{
						Utility.ShowMsg("Khách hàng đang có lần đăng ký chưa được thanh toán. Cần thanh toán hết các lần đến khám bệnh của Khách hàng trước khi thêm lần đăng ký mới. Nhấn OK để hệ thống chuyển về trạng thái thêm mới Khách hàng");
						this.cmdThemMoiBN_Click(this.cmdThemMoiBN, new EventArgs());
					}
				}
				this.ModifyCommand();
				this.AllowTextChanged = true;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				if (PropertyLib._ConfigProperties.HIS_AppMode != AppEnum.AppMode.License)
				{
					this.Text = "Đăng ký KCB -->Demo 1500";
				}
				this.SetActionStatus();
				this.ModifyCommand();
				this.b_HasLoaded = true;
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00013230 File Offset: 0x00011430
		private void LoadThongtinBenhnhan()
		{
			this.PtramBhytCu = 0m;
			this.PtramBhytGocCu = 0m;
			this.AllowTextChanged = false;
			KnDanhsachKhachhang objKhachhang = ReadOnlyRecord<KnDanhsachKhachhang>.FetchByID(this.txtMaBN.Text);
			if (objKhachhang != null)
			{
				this.txtTenKH._Text = Utility.sDbnull(objKhachhang.TenKhachhang);
				this.txtSoDT.Text = Utility.sDbnull(objKhachhang.DienThoai);
				this.txtDiachi._Text = Utility.sDbnull(objKhachhang.DiaChi);
				this.txtEmail.Text = Utility.sDbnull(objKhachhang.Email);
				this.txtFax.Text = objKhachhang.Fax;
				this.txtNguoiLienhe.Text = objKhachhang.NguoiLienhe;
				this.txtSoDT.Text = objKhachhang.DienThoai;
				this.objDangkyXn = new Select().From(KnDangkyXn.Schema).Where(KnDangkyXn.Columns.MaDangky).IsEqualTo(this.txtMaLankham.Text).And(KnDangkyXn.Columns.IdKhachhang).IsEqualTo(Utility.Int32Dbnull(this.txtMaBN.Text, -1)).ExecuteSingle<KnDangkyXn>();
				if (this.objDangkyXn != null)
				{
					this.m_strMaluotkham = this.objDangkyXn.MaDangky;
					this.txtSolankham.Text = Utility.sDbnull(objKhachhang.SolanDky);
					this.dtpInputDate.Value = this.objDangkyXn.NgayDangky;
					this.dtCreateDate.Value = this.objDangkyXn.NgayDangky;
					this.chkPhongchuyenmon.Checked = Utility.Byte2Bool(this.objDangkyXn.TrakqTaiphong);
					this.chkFax.Checked = Utility.Byte2Bool(this.objDangkyXn.TrakqFax);
					this.chkMail.Checked = Utility.Byte2Bool(this.objDangkyXn.TrakqGuithu);
					this.chkEmail.Checked = Utility.Byte2Bool(this.objDangkyXn.TrakqEmail);
					this.chkSosanh.Checked = Utility.Byte2Bool(this.objDangkyXn.KqQcvn);
					this.txtMotathem.Text = this.objDangkyXn.MotaThem;
					this.txtEmail.Text = objKhachhang.Email;
					this.txtMotathem.Text = objKhachhang.MotaThem;
					this.txtyeucaukhac.Text = this.objDangkyXn.YeucauKhac;
				}
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000134B8 File Offset: 0x000116B8
		private void AddAutoCompleteDiaChi()
		{
			this.txtDiachi.dtData = globalVariables.dtAutocompleteAddress.Copy();
			this.txtDiachi.AutoCompleteList = globalVariables.LstAutocompleteAddressSource;
			this.txtDiachi.CaseSensitive = false;
			this.txtDiachi.MinTypedCharacters = 1;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00013508 File Offset: 0x00011708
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

		// Token: 0x060000B8 RID: 184 RVA: 0x000135D8 File Offset: 0x000117D8
		private void SinhMaLanKham()
		{
			this.txtSolankham.Text = string.Empty;
			if (this.m_enAction == action.Insert)
			{
				this.txtMaBN.Text = "Tự sinh";
			}
			this.txtMaLankham.Text = THU_VIEN_CHUNG.KN_SINH_MADANGKY(1);
			this.m_strMaluotkham = this.txtMaLankham.Text;
			SqlQuery sqlQuery = new Select(new Aggregate[]
			{
				Aggregate.Count(KnDangkyXn.Columns.MaDangky)
			}).From(KnDangkyXn.Schema).Where(KnDangkyXn.Columns.IdKhachhang).IsEqualTo(Utility.Int32Dbnull(this.txtMaBN.Text, -1));
			int soThuTuKham = sqlQuery.ExecuteScalar<int>();
			this.txtSolankham.Text = Utility.sDbnull(soThuTuKham + 1);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000136AC File Offset: 0x000118AC
		private void ClearControl()
		{
			this.setMsg(this.uiStatusBar1.Panels["MSG"], "", false);
			this.m_blnHasJustInsert = false;
			this.txtSolankham.Text = "1";
			this.txtTenKH.ResetText();
			this.txtDiachi.Clear();
			this.txtSoDT.Clear();
			this.txtNguoiLienhe.Clear();
			this.txtEmail.Clear();
			this.txtFax.Clear();
			this.txtMotathem.Clear();
			this.ModifyCommand();
			this.AllowTextChanged = false;
			this._MaDoituongKcb = Utility.sDbnull(this.cboDoituongKCB.SelectedValue);
			this.objDoituongKCB = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(this._MaDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
			if (this.objDoituongKCB != null)
			{
				this._IdDoituongKcb = this.objDoituongKCB.IdDoituongKcb;
				this._IdLoaidoituongKcb = this.objDoituongKCB.IdLoaidoituongKcb;
				this._TenDoituongKcb = this.objDoituongKCB.TenDoituongKcb;
				this.PtramBhytCu = this.objDoituongKCB.PhantramTraituyen.Value;
				this.PtramBhytGocCu = this.PtramBhytCu;
				this.AllowTextChanged = true;
				this.m_enAction = action.Insert;
				this.SinhMaLanKham();
				this.PtramBhytCu = 0m;
				this.PtramBhytGocCu = 0m;
				if (this.m_enAction == action.Insert)
				{
					this.dtpInputDate.Value = globalVariables.SysDate;
					this.dtCreateDate.Value = globalVariables.SysDate;
				}
				this.SetActionStatus();
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00013870 File Offset: 0x00011A70
		private void cmdThemMoiBN_Click(object sender, EventArgs e)
		{
			this.ResetLuotkham();
			this.ClearControl();
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00013881 File Offset: 0x00011A81
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0001388C File Offset: 0x00011A8C
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdSave.Enabled = false;
				if (this.m_enAction != action.Update || this.IsValidData())
				{
					this.PerformAction();
					this.cmdSave.Enabled = true;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.DiachiBNCu = false;
				this.DiachiBHYTCu = false;
				this.cmdSave.Enabled = true;
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00013938 File Offset: 0x00011B38
		private bool isExceedData()
		{
			bool result;
			try
			{
				if (PropertyLib._ConfigProperties.HIS_AppMode != AppEnum.AppMode.License)
				{
					KnDangkyXnCollection lst = new Select().From(KnDangkyXn.Schema).ExecuteAsCollection<KnDangkyXnCollection>();
					result = (lst.Count >= 1500);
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

		// Token: 0x060000BE RID: 190 RVA: 0x000139AC File Offset: 0x00011BAC
		private bool IsValidData()
		{
			Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "", false);
			if (this.m_enAction == action.Insert && this.dtCreateDate.Value.ToString("dd/MM/yyyy") != globalVariables.SysDate.ToString("dd/MM/yyyy"))
			{
				if (!Utility.AcceptQuestion("Ngày tiếp đón khác ngày hiện tại. Bạn có chắc chắn hay không?", "Cảnh báo", true))
				{
					this.dtCreateDate.Focus();
					return false;
				}
			}
			bool result;
			if (string.IsNullOrEmpty(this.txtTenKH.Text))
			{
				Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn phải nhập tên Khách hàng", true);
				this.txtTenKH.Focus();
				result = false;
			}
			else
			{
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_BATNHAP_DIACHI_BENHNHAN", "0", false) == "1")
				{
					if (Utility.DoTrim(this.txtDiachi.Text) == "")
					{
						Utility.SetMsg(this.uiStatusBar1.Panels["MSG"], "Bạn phải nhập địa chỉ Khách hàng", true);
						this.txtDiachi.Focus();
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00013B08 File Offset: 0x00011D08
		private void ModifyCommand()
		{
			this.cmdSave.Enabled = (Utility.DoTrim(this.txtTenKH.Text).Length > 0);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00013B30 File Offset: 0x00011D30
		private void PerformAction()
		{
			action enAction = this.m_enAction;
			switch (enAction)
			{
			case action.Insert:
				this.InsertPatient();
				break;
			case action.Update:
				if (!this.InValiExistsBN())
				{
					return;
				}
				this.UpdatePatient();
				break;
			default:
				if (enAction == action.Add)
				{
					this.ThemLanKham();
				}
				break;
			}
			this.ModifyCommand();
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00013B88 File Offset: 0x00011D88
		private bool InValiExistsBN()
		{
			bool result;
			try
			{
				if (string.IsNullOrEmpty(this.txtMaLankham.Text))
				{
					Utility.ShowMsg("Mã đăng ký không bỏ trống", "Thông báo", MessageBoxIcon.Hand);
					this.txtMaLankham.Focus();
					this.txtMaLankham.SelectAll();
					result = false;
				}
				else
				{
					SqlQuery sqlQuery = new Select().From(KnDangkyXn.Schema).Where(KnDangkyXn.Columns.MaDangky).IsEqualTo(Utility.sDbnull(this.txtMaLankham.Text));
					if (sqlQuery.GetRecordCount() <= 0)
					{
						Utility.ShowMsg("Mã đăng ký này không tồn tại trong CSDL,Mời bạn xem lại", "Thông báo", MessageBoxIcon.Hand);
						this.txtMaLankham.Focus();
						this.txtMaLankham.SelectAll();
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi kiểm tra hợp lệ dữ liệu trước khi cập nhật Khách hàng", ex);
				result = false;
			}
			return result;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00013C74 File Offset: 0x00011E74
		private void ChangeObjectRegion()
		{
			if (this.objDoituongKCB != null)
			{
				this._IdDoituongKcb = this.objDoituongKCB.IdDoituongKcb;
				this._IdLoaidoituongKcb = this.objDoituongKCB.IdLoaidoituongKcb;
				this._TenDoituongKcb = this.objDoituongKCB.TenDoituongKcb;
				this.PtramBhytCu = this.objDoituongKCB.PhantramTraituyen.Value;
				this.PtramBhytGocCu = this.PtramBhytCu;
				if (this.objDoituongKCB.IdLoaidoituongKcb != 0)
				{
					this.txtTenKH.Focus();
				}
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00013D14 File Offset: 0x00011F14
		private void frm_Dangky_Kiemnghiem_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F3)
			{
				if (base.ActiveControl != null && base.ActiveControl.Name == this.txtTenKH.Name && Utility.DoTrim(this.txtTenKH.Text) != "")
				{
					frm_DSACH_BN_TKIEM Timkiem_Benhnhan = new frm_DSACH_BN_TKIEM(this.Args);
					Timkiem_Benhnhan.AutoSearch = true;
					Timkiem_Benhnhan.FillAndSearchData(false, "", "", Utility.DoTrim(this.txtTenKH.Text), "", "", "-1");
					if (Timkiem_Benhnhan.ShowDialog() == DialogResult.OK)
					{
						this.isAutoFinding = true;
						this.FindPatient(Timkiem_Benhnhan.IdBenhnhan.ToString());
						this.isAutoFinding = false;
					}
				}
				else if (base.ActiveControl != null && base.ActiveControl.Name == this.txtSoDT.Name && Utility.DoTrim(this.txtSoDT.Text) != "")
				{
					frm_DSACH_BN_TKIEM Timkiem_Benhnhan = new frm_DSACH_BN_TKIEM(this.Args);
					Timkiem_Benhnhan.AutoSearch = true;
					Timkiem_Benhnhan.FillAndSearchData(false, "", "", "", "", Utility.DoTrim(this.txtSoDT.Text), "-1");
					if (Timkiem_Benhnhan.ShowDialog() == DialogResult.OK)
					{
						this.isAutoFinding = true;
						this.FindPatient(Timkiem_Benhnhan.IdBenhnhan.ToString());
						this.isAutoFinding = false;
					}
				}
			}
			else if (e.Control && e.KeyCode == Keys.D)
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
				string ngay_kham = globalVariables.SysDate.ToString("dd/MM/yyyy");
				if (e.Control && e.KeyCode == Keys.K)
				{
					if (!this.NotPayment(this.txtMaBN.Text.Trim(), ref ngay_kham))
					{
						this.m_enAction = action.Add;
						this.SinhMaLanKham();
						this.chkPhongchuyenmon.Focus();
					}
					else if (ngay_kham == globalVariables.SysDate.ToString("dd/MM/yyyy"))
					{
						Utility.ShowMsg("Khách hàng đang có lần đăng ký chưa được thanh toán. Cần thanh toán hết các lần đến khám bệnh của Khách hàng trước khi thêm lần đăng ký mới.Nhấn OK để hệ thống quay về trạng thái sửa thông tin BN");
						this.m_enAction = action.Update;
						this.AllowTextChanged = false;
						this.LoadThongtinBenhnhan();
						this.txtTenKH.Focus();
					}
					else
					{
						Utility.ShowMsg("Khách hàng đang có lần đăng ký chưa được thanh toán. Cần thanh toán hết các lần đến khám bệnh của Khách hàng trước khi thêm lần đăng ký mới. Nhấn OK để hệ thống chuyển về trạng thái thêm mới Khách hàng");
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
					if (e.KeyCode == Keys.F11)
					{
						Utility.ShowMsg(base.ActiveControl.Name);
					}
					if (e.KeyCode == Keys.Escape && base.ActiveControl != null && base.ActiveControl.GetType() != this.txtDiachi.GetType())
					{
						base.Close();
					}
					if (e.KeyCode == Keys.S && e.Control)
					{
						this.cmdSave.PerformClick();
					}
					if (e.KeyCode == Keys.N && e.Control)
					{
						this.cmdThemMoiBN.PerformClick();
					}
					if (e.KeyCode == Keys.Return)
					{
						SendKeys.Send("{TAB}");
					}
				}
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00014140 File Offset: 0x00012340
		private void txtTEN_BN_TextChanged(object sender, EventArgs e)
		{
			try
			{
				this.cmdSave.Enabled = (Utility.DoTrim(this.txtTenKH.Text).Length > 0);
			}
			catch (Exception exception)
			{
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0001418C File Offset: 0x0001238C
		private void ResetLuotkham()
		{
			new Update(KcbDmucLuotkham.Schema).Set(KcbDmucLuotkham.Columns.TrangThai).EqualTo(0).Set(KcbDmucLuotkham.Columns.UsedBy).EqualTo(DBNull.Value).Set(KcbDmucLuotkham.Columns.StartTime).EqualTo(DBNull.Value).Set(KcbDmucLuotkham.Columns.EndTime).EqualTo(null).Where(KcbDmucLuotkham.Columns.MaLuotkham).IsEqualTo(this.m_strMaluotkham).And(KcbDmucLuotkham.Columns.TrangThai).IsEqualTo(1).And(KcbDmucLuotkham.Columns.UsedBy).IsEqualTo(globalVariables.UserName).And(KcbDmucLuotkham.Columns.Nam).IsEqualTo(globalVariables.SysDate.Year).Execute();
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00014254 File Offset: 0x00012454
		private void frm_Dangky_Kiemnghiem_FormClosing(object sender, FormClosingEventArgs e)
		{
			try
			{
				Utility.FreeLockObject(this.m_strMaluotkham);
				this.ResetLuotkham();
			}
			catch (Exception exception)
			{
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00014290 File Offset: 0x00012490
		private void SetActionStatus()
		{
			this.lblStatus.Text = ((this.m_enAction == action.Insert) ? "Khách hàng MỚI" : ((this.m_enAction == action.Add) ? "THÊM lần đăng ký" : "CẬP NHẬT"));
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x000142C8 File Offset: 0x000124C8
		private void CauHinhKCB()
		{
			if (PropertyLib._KCBProperties != null)
			{
				this.chkTudongthemmoi.Checked = PropertyLib._KCBProperties.Tudongthemmoi;
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000142FC File Offset: 0x000124FC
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

		// Token: 0x060000CA RID: 202 RVA: 0x00014360 File Offset: 0x00012560
		private void ThemMoiLanKhamVaoLuoi()
		{
			DataRow dr = this.m_dtPatient.NewRow();
			dr[KnDanhsachKhachhang.Columns.IdKhachhang] = Utility.sDbnull(this.txtMaBN.Text, "-1");
			dr[KnDanhsachKhachhang.Columns.TenKhachhang] = Utility.sDbnull(this.txtTenKH.Text, "");
			dr[KnDanhsachKhachhang.Columns.Email] = Utility.sDbnull(this.txtEmail.Text, "");
			dr[KnDanhsachKhachhang.Columns.DiaChi] = Utility.sDbnull(this.txtDiachi.Text, "");
			dr[KnDanhsachKhachhang.Columns.NguoiTao] = globalVariables.UserName;
			dr[KnDanhsachKhachhang.Columns.DienThoai] = Utility.sDbnull(this.txtSoDT.Text, "");
			dr[KnDangkyXn.Columns.MaDangky] = Utility.sDbnull(this.txtMaLankham.Text, "");
			dr["sNgay_tiepdon"] = this.dtCreateDate.Value;
			this.m_dtPatient.Rows.InsertAt(dr, 0);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000144B4 File Offset: 0x000126B4
		private void UpdateBNVaoTrenLuoi()
		{
			EnumerableRowCollection<DataRow> query = from bn in this.m_dtPatient.AsEnumerable()
			where Utility.sDbnull(bn[KnDangkyXn.Columns.MaDangky]) == this.txtMaLankham.Text
			select bn;
			if (query.Any<DataRow>())
			{
				DataRow dr = query.FirstOrDefault<DataRow>();
				dr[KnDanhsachKhachhang.Columns.IdKhachhang] = Utility.sDbnull(this.txtMaBN.Text, "-1");
				dr[KnDanhsachKhachhang.Columns.TenKhachhang] = Utility.sDbnull(this.txtTenKH.Text, "");
				dr[KnDanhsachKhachhang.Columns.Email] = Utility.sDbnull(this.txtEmail.Text, "");
				dr[KnDanhsachKhachhang.Columns.DiaChi] = Utility.sDbnull(this.txtDiachi.Text, "");
				dr[KnDanhsachKhachhang.Columns.NguoiTao] = globalVariables.UserName;
				dr[KnDanhsachKhachhang.Columns.DienThoai] = Utility.sDbnull(this.txtSoDT.Text, "");
				dr[KnDangkyXn.Columns.MaDangky] = Utility.sDbnull(this.txtMaLankham.Text, "");
				dr[DmucDoituongkcb.Columns.TenDoituongKcb] = this._TenDoituongKcb;
				dr[KnDangkyXn.Columns.TrangThai] = 0;
				dr[KnDangkyXn.Columns.NgayDangky] = this.dtCreateDate.Value;
				dr["sNgay_tiepdon"] = this.dtCreateDate.Value;
				this.m_dtPatient.AcceptChanges();
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00014638 File Offset: 0x00012838
		private void ThemLanKham()
		{
			KnDanhsachKhachhang objKhachhang = this.TaoBenhnhan();
			this.objDangkyXn = this.TaoLuotkham();
			string msg = "";
			this.errorProvider1.Clear();
			ActionResult actionResult = this._KCB_DANGKY.ThemLanDangkyKiemnghiem(objKhachhang, this.objDangkyXn, ref msg);
			ActionResult actionResult2 = actionResult;
			if (actionResult2 != ActionResult.Error)
			{
				if (actionResult2 == ActionResult.Success)
				{
					this.PtramBhytCu = 0m;
					this.PtramBhytGocCu = 0m;
					this.txtMaLankham.Text = Utility.sDbnull(this.objDangkyXn.MaDangky);
					this.txtMaBN.Text = Utility.sDbnull(this.objDangkyXn.IdKhachhang);
					this.m_blnHasJustInsert = true;
					this.m_enAction = action.Update;
					this.setMsg(this.uiStatusBar1.Panels["MSG"], "Bạn thêm mới lần đăng ký Khách hàng thành công", false);
					this.ThemMoiLanKhamVaoLuoi();
					if (this._OnActionSuccess != null)
					{
						this._OnActionSuccess();
					}
					Utility.GotoNewRowJanus(this.grdList, KnDangkyXn.Columns.MaDangky, this.txtMaLankham.Text);
					if (this._OnAssign != null)
					{
						this._OnAssign();
					}
					this.cmdThemMoiBN_Click(this.cmdThemMoiBN, new EventArgs());
					this.m_blnCancel = false;
				}
			}
			else
			{
				this.setMsg(this.uiStatusBar1.Panels["MSG"], "Lỗi trong quá trình thêm lần đăng ký !", true);
				this.cmdSave.Focus();
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000147C4 File Offset: 0x000129C4
		private void InsertPatient()
		{
			KnDanhsachKhachhang objKhachhang = this.TaoBenhnhan();
			this.objDangkyXn = this.TaoLuotkham();
			string msg = "";
			this.errorProvider1.Clear();
			ActionResult actionResult = this._KCB_DANGKY.ThemmoiDangkyKiemnghiem(objKhachhang, this.objDangkyXn, ref msg);
			ActionResult actionResult2 = actionResult;
			if (actionResult2 != ActionResult.Error)
			{
				if (actionResult2 == ActionResult.Success)
				{
					this.PtramBhytCu = 0m;
					this.PtramBhytGocCu = 0m;
					this.txtMaLankham.Text = Utility.sDbnull(this.objDangkyXn.MaDangky);
					this.txtMaBN.Text = Utility.sDbnull(this.objDangkyXn.IdKhachhang);
					this.mavuasinh = Utility.sDbnull(this.objDangkyXn.IdKhachhang);
					this.m_enAction = action.Update;
					this.m_blnHasJustInsert = true;
					this.m_strMaluotkham = this.txtMaLankham.Text;
					this.ThemMoiLanKhamVaoLuoi();
					if (this._OnActionSuccess != null)
					{
						this._OnActionSuccess();
					}
					this.setMsg(this.uiStatusBar1.Panels["MSG"], "Bạn thêm mới Khách hàng thành công", false);
					Utility.GotoNewRowJanus(this.grdList, KnDangkyXn.Columns.MaDangky, this.txtMaLankham.Text);
					this.m_blnCancel = false;
					if (PropertyLib._KCBProperties.Tudongthemmoi)
					{
						this.cmdThemMoiBN_Click(this.cmdThemMoiBN, new EventArgs());
					}
					this.txtMaBN.Text = Utility.sDbnull(this.mavuasinh);
				}
			}
			else
			{
				this.setMsg(this.uiStatusBar1.Panels["MSG"], "Bạn thực hiện thêm dữ liệu không thành công !", true);
				this.cmdSave.Focus();
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00014988 File Offset: 0x00012B88
		private void UpdatePatient()
		{
			KnDanhsachKhachhang objKhachhang = this.TaoBenhnhan();
			this.objDangkyXn = this.TaoLuotkham();
			string msg = "";
			this.errorProvider1.Clear();
			ActionResult actionResult = this._KCB_DANGKY.DangkymauKiemnghiem(objKhachhang, this.objDangkyXn, ref msg);
			ActionResult actionResult2 = actionResult;
			if (actionResult2 != ActionResult.Error)
			{
				if (actionResult2 != ActionResult.Success)
				{
					if (actionResult2 != ActionResult.Cancel)
					{
					}
				}
				else
				{
					this.m_blnHasJustInsert = false;
					this.PtramBhytCu = 0m;
					this.PtramBhytGocCu = 0m;
					this.setMsg(this.uiStatusBar1.Panels["MSG"], "Bạn sửa thông tin Khách hàng thành công", false);
					this.UpdateBNVaoTrenLuoi();
					if (this._OnActionSuccess != null)
					{
						this._OnActionSuccess();
					}
					Utility.GotoNewRowJanus(this.grdList, KnDangkyXn.Columns.MaDangky, this.txtMaLankham.Text);
					this.m_blnCancel = false;
				}
			}
			else
			{
				this.setMsg(this.uiStatusBar1.Panels["MSG"], "Bạn thực hiện sửa thông tin không thành công !", true);
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00014A98 File Offset: 0x00012C98
		private KnDanhsachKhachhang TaoBenhnhan()
		{
			KnDanhsachKhachhang objKhachhang = new KnDanhsachKhachhang();
			if (this.m_enAction == action.Add || this.m_enAction == action.Update)
			{
				objKhachhang = ReadOnlyRecord<KnDanhsachKhachhang>.FetchByID(Utility.Int64Dbnull(this.txtMaBN.Text, -1));
				if (objKhachhang == null)
				{
					return null;
				}
				objKhachhang.IsNew = false;
				objKhachhang.MarkOld();
			}
			objKhachhang.TenKhachhang = this.txtTenKH.Text;
			objKhachhang.DiaChi = this.txtDiachi.Text;
			objKhachhang.DienThoai = this.txtSoDT.Text;
			objKhachhang.Email = Utility.sDbnull(this.txtEmail.Text, "");
			objKhachhang.NguoiLienhe = Utility.sDbnull(this.txtNguoiLienhe.Text);
			objKhachhang.Fax = Utility.sDbnull(this.txtFax.Text);
			objKhachhang.NgayTao = new DateTime?(globalVariables.SysDate);
			objKhachhang.NguoiTao = globalVariables.UserName;
			objKhachhang.MotaThem = this.txtMotathem.Text;
			if (this.m_enAction == action.Insert)
			{
				objKhachhang.NgayDangky = new DateTime?(this.dtCreateDate.Value);
				objKhachhang.NguoiTao = globalVariables.UserName;
				objKhachhang.IpMaytao = globalVariables.gv_strIPAddress;
				objKhachhang.SolanDky = new short?(1);
			}
			if (this.m_enAction == action.Update)
			{
				objKhachhang.NgaySua = new DateTime?(globalVariables.SysDate);
				objKhachhang.NguoiSua = globalVariables.UserName;
				objKhachhang.IpMaysua = globalVariables.gv_strIPAddress;
				objKhachhang.SolanDky = new short?(Utility.Int16Dbnull(this.txtSolankham.Text, 1));
			}
			return objKhachhang;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00014C68 File Offset: 0x00012E68
		private KnDangkyXn TaoLuotkham()
		{
			this.objDangkyXn = new KnDangkyXn();
			if (this.m_enAction == action.Insert || this.m_enAction == action.Add)
			{
				this.objDangkyXn.IsNew = true;
			}
			else
			{
				this.objDangkyXn = ReadOnlyRecord<KnDangkyXn>.FetchByID(this.m_strMaluotkham);
				if (this.objDangkyXn == null)
				{
					return null;
				}
				this.objDangkyXn.MarkOld();
				this.objDangkyXn.IsNew = false;
			}
			this.objDangkyXn.NguoiTao = globalVariables.UserName;
			this.objDangkyXn.NgayTao = new DateTime?(globalVariables.SysDate);
			this.objDangkyXn.TrakqTaiphong = new byte?(Utility.Bool2byte(this.chkPhongchuyenmon.Checked));
			this.objDangkyXn.TrakqFax = new byte?(Utility.Bool2byte(this.chkFax.Checked));
			this.objDangkyXn.TrakqGuithu = new byte?(Utility.Bool2byte(this.chkMail.Checked));
			this.objDangkyXn.TrangThai = new short?(1);
			this.objDangkyXn.UuTien = new byte?(Utility.Bool2byte(this.chkuutien.Checked));
			this.objDangkyXn.TrakqEmail = new byte?(Utility.Bool2byte(this.chkEmail.Checked));
			this.objDangkyXn.KqQcvn = new byte?(Utility.Bool2byte(this.chkSosanh.Checked));
			this.objDangkyXn.YeucauKhac = Utility.DoTrim(this.txtyeucaukhac.Text);
			if (this.m_enAction == action.Update)
			{
				this.txtMaLankham.Text = this.m_strMaluotkham;
			}
			this.objDangkyXn.MaDangky = Utility.sDbnull(this.txtMaLankham.Text, "");
			this.objDangkyXn.IdKhachhang = Utility.Int64Dbnull(this.txtMaBN.Text, -1);
			if (this.m_enAction == action.Update)
			{
				this.objDangkyXn.NgayDangky = this.dtCreateDate.Value;
				this.objDangkyXn.NguoiSua = globalVariables.UserName;
				this.objDangkyXn.NgaySua = new DateTime?(globalVariables.SysDate);
				this.objDangkyXn.IpMaysua = globalVariables.gv_strIPAddress;
			}
			if (this.m_enAction == action.Add || this.m_enAction == action.Insert)
			{
				this.objDangkyXn.NgayDangky = this.dtCreateDate.Value;
				this.objDangkyXn.NguoiTao = globalVariables.UserName;
				this.objDangkyXn.IpMaytao = globalVariables.gv_strIPAddress;
			}
			return this.objDangkyXn;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00014F34 File Offset: 0x00013134
		private void txtTenKH_Leave(object sender, EventArgs e)
		{
			this.txtTenKH.Text = this.txtTenKH.Text.ToUpper();
		}

		// Token: 0x040000B6 RID: 182
		private readonly string Args = "ALL";

		// Token: 0x040000B7 RID: 183
		private readonly KCB_DANGKY _KCB_DANGKY = new KCB_DANGKY();

		// Token: 0x040000B8 RID: 184
		private readonly AutoCompleteStringCollection namesCollectionThanhPho = new AutoCompleteStringCollection();

		// Token: 0x040000B9 RID: 185
		private readonly string strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\SaveAndPrintConfig.txt";

		// Token: 0x040000BA RID: 186
		private readonly string strSaveandprintPath1 = Application.StartupPath + "\\CAUHINH\\DefaultPrinter_PhieuHoaSinh.txt";

		// Token: 0x040000BB RID: 187
		private bool AutoLoad = false;

		// Token: 0x040000BC RID: 188
		private string MA_DTUONG = "DV";

		// Token: 0x040000BD RID: 189
		private decimal PtramBhytCu;

		// Token: 0x040000BE RID: 190
		private decimal PtramBhytGocCu;

		// Token: 0x040000BF RID: 191
		private string SoBHYT = "";

		// Token: 0x040000C0 RID: 192
		private string TrongGio = "";

		// Token: 0x040000C1 RID: 193
		private DMUC_CHUNG _DMUC_CHUNG = new DMUC_CHUNG();

		// Token: 0x040000C2 RID: 194
		private short _IdDoituongKcb = 1;

		// Token: 0x040000C3 RID: 195
		private byte _IdLoaidoituongKcb = 1;

		// Token: 0x040000C4 RID: 196
		private KCB_QMS _KCB_QMS = new KCB_QMS();

		// Token: 0x040000C5 RID: 197
		private string _MaDoituongKcb = "DV";

		// Token: 0x040000C6 RID: 198
		private string _TenDoituongKcb = "Dịch vụ";

		// Token: 0x040000C7 RID: 199
		private bool b_HasLoaded;

		// Token: 0x040000C8 RID: 200
		private bool b_HasSecondScreen;

		// Token: 0x040000C9 RID: 201
		private bool b_NhapNamSinh;

		// Token: 0x040000CA RID: 202
		public GridEX grdList;

		// Token: 0x040000CB RID: 203
		private bool hasjustpressBACKKey;

		// Token: 0x040000CC RID: 204
		private bool isAutoFinding;

		// Token: 0x040000CD RID: 205
		private DataTable m_DC;

		// Token: 0x040000CE RID: 206
		public bool m_blnCancel;

		// Token: 0x040000CF RID: 207
		private bool m_blnHasJustInsert;

		// Token: 0x040000D0 RID: 208
		private DataTable m_dtDoiTuong = new DataTable();

		// Token: 0x040000D1 RID: 209
		public DataTable m_dtPatient = new DataTable();

		// Token: 0x040000D2 RID: 210
		public action m_enAction = action.Insert;

		// Token: 0x040000D3 RID: 211
		private string m_strDefaultLazerPrinterName = "";

		// Token: 0x040000D4 RID: 212
		private string m_strMaluotkham = "";

		// Token: 0x040000D5 RID: 213
		private DataTable mdt_DataQuyenhuyen;

		// Token: 0x040000D6 RID: 214
		private DmucDoituongkcb objDoituongKCB;

		// Token: 0x040000D7 RID: 215
		private KnDangkyXn objDangkyXn;

		// Token: 0x040000DA RID: 218
		private bool AllowTextChanged;

		// Token: 0x040000DB RID: 219
		private string _rowFilter = "1=1";

		// Token: 0x040000DC RID: 220
		private string _rowFilterQuanHuyen = "1=1";

		// Token: 0x040000DD RID: 221
		private bool DiachiBHYTCu;

		// Token: 0x040000DE RID: 222
		private bool DiachiBNCu;

		// Token: 0x040000DF RID: 223
		private string mavuasinh = "";

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x060000D6 RID: 214
		public delegate void OnActionSuccess();

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x060000DA RID: 218
		public delegate void OnAssign();
	}
}
