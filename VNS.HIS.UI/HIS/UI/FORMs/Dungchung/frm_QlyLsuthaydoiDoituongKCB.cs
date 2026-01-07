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
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.Forms.Dungchung.UCs;
using VNS.HIS.UI.Forms.NGOAITRU;
using VNS.Libs;
using VNS.Properties;
using VNS.UCs;
using VNS.UI.QMS;

namespace VNS.HIS.UI.Forms.Dungchung
{
	// Token: 0x02000082 RID: 130
	public partial class frm_QlyLsuthaydoiDoituongKCB : Form
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060008F1 RID: 2289 RVA: 0x001260E0 File Offset: 0x001242E0
		// (remove) Token: 0x060008F2 RID: 2290 RVA: 0x0012611C File Offset: 0x0012431C
		public event frm_QlyLsuthaydoiDoituongKCB.OnActionSuccess _OnActionSuccess;

		// Token: 0x060008F3 RID: 2291 RVA: 0x00126158 File Offset: 0x00124358
		public frm_QlyLsuthaydoiDoituongKCB()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
			this.txtTEN_BN.CharacterCasing = ((globalVariables.CHARACTERCASING == 0) ? CharacterCasing.Normal : CharacterCasing.Upper);
			this.dtFromDate.Value = (this.dtToDate.Value = globalVariables.SysDate);
			this.ucBHYT1.Init();
			this.CauHinhKCB();
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x00126310 File Offset: 0x00124510
		private void InitEvents()
		{
			base.FormClosing += this.frm_QlyLsuthaydoiDoituongKCB_FormClosing;
			base.Load += this.frm_QlyLsuthaydoiDoituongKCB_Load;
			base.KeyDown += this.frm_QlyLsuthaydoiDoituongKCB_KeyDown;
			this.txtMaBN.KeyDown += this.txtMaBN_KeyDown;
			this.txtMaLankham.KeyDown += this.txtMaLankham_KeyDown;
			this.dtpBOD.TextChanged += this.dtpBOD_TextChanged;
			this.txtTEN_BN.LostFocus += this.txtTEN_BN_LostFocus;
			this.cboPatientSex.SelectedIndex = 0;
			this.cmdExit.Click += this.cmdExit_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			this.chkChuyenVien.CheckedChanged += this.chkChuyenVien_CheckedChanged;
			this.cboDoituongKCB.SelectedIndexChanged += this.cboDoituongKCB_SelectedIndexChanged;
			this.cmdGetBV.Click += this.cmdGetBV_Click;
			this.ucBHYT1._OnFindPatientByMatheBHYT += this.ucBHYT1__OnFindPatientByMatheBHYT;
			this.cmdthemmoi.Click += this.cmdthemmoi_Click;
			this.cmdSua.Click += this.cmdSua_Click;
			this.cmdxoa.Click += this.cmdxoa_Click;
			this.cmdHuy.Click += this.cmdHuy_Click;
			this.cmdGhi.Click += this.cmdGhi_Click;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
			this.grdList.MouseDoubleClick += this.grdList_MouseDoubleClick;
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x001264FC File Offset: 0x001246FC
		private void grdList_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.grdList_SelectionChanged(sender, new EventArgs());
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x0012650C File Offset: 0x0012470C
		private void cmdGhi_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdGhi.Enabled = false;
				this.PerformAction();
			}
			catch
			{
			}
			finally
			{
				this.cmdGhi.Enabled = true;
			}
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x00126568 File Offset: 0x00124768
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			if (this.AllowGridSelecttionChanged && Utility.isValidGrid(this.grdList))
			{
				try
				{
					this.newItem = Utility.getCurrentDataRow(this.grdList);
					this._MaDoituongKcb = Utility.sDbnull(this.newItem[KcbLichsuDoituongKcb.Columns.MaDoituongKcb]);
					this.AllowTextChanged = false;
					this.cboDoituongKCB.SelectedIndex = Utility.GetSelectedIndex(this.cboDoituongKCB, this._MaDoituongKcb);
					this.AllowTextChanged = true;
					this.ucBHYT1.SetValues(this.newItem);
					this.dtFromDate.Text = Utility.sDbnull(this.newItem["sngay_hieuluc"]);
					this.dtToDate.Text = Utility.sDbnull(this.newItem["sngay_hethieuluc"]);
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x0012665C File Offset: 0x0012485C
		private void cmdHuy_Click(object sender, EventArgs e)
		{
			this.m_enAct = action.FirstOrFinished;
			this.SetControlStatus();
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0012666D File Offset: 0x0012486D
		private void cmdxoa_Click(object sender, EventArgs e)
		{
			this.XoaLsu();
			this.m_enAct = action.FirstOrFinished;
			this.SetControlStatus();
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x00126688 File Offset: 0x00124888
		private void XoaLsu()
		{
			if (!Utility.isValidGrid(this.grdList) || this.newItem == null)
			{
				Utility.ShowMsg("Bạn cần chọn ít nhất một dòng dữ liệu để thực hiện xóa");
			}
			else if (this.m_dtData.Rows.Count == 1)
			{
				Utility.ShowMsg("Đây là dòng dữ liệu cuối cùng nên bạn chỉ có thể thay đổi và không được phép xóa");
			}
			else
			{
				string msg = string.Format("Bạn có chắc chắn muốn xóa dòng đối tượng {0} có hiệu lực từ ngày {1} đến ngày {2} hay không?", Utility.sDbnull(this.newItem["ten_doituong_kcb"]), Utility.sDbnull(this.newItem["sngay_hieuluc"]), Utility.sDbnull(this.newItem["sngay_hethieuluc"]));
				if (Utility.AcceptQuestion(msg, "Xác nhận xóa", true))
				{
					DataRow[] array = this.m_dtData.Select(KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb + "=" + Utility.sDbnull(this.newItem[KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb]));
					if (array.Length > 0)
					{
						this.lstIDDelete.Add(Utility.Int64Dbnull(this.newItem[KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb]));
						this.m_dtData.Rows.Remove(array[0]);
						this.m_dtData.AcceptChanges();
					}
				}
			}
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x001267D3 File Offset: 0x001249D3
		private void cmdSua_Click(object sender, EventArgs e)
		{
			this.m_enAct = action.Update;
			this.SetControlStatus();
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x001267E4 File Offset: 0x001249E4
		public void Themmoi()
		{
			if (this.objLuotkham == null)
			{
				Utility.ShowMsg("Bạn cần chọn bệnh nhân cần nộp tiền tạm ứng");
			}
			else if (Utility.Byte2Bool(this.objLuotkham.TthaiThopNoitru) && this.objLuotkham.TrangthaiNoitru == 5)
			{
				Utility.ShowMsg("Bệnh nhân đã hoàn ứng và ra viện nên bạn không thể nộp thêm tiền tạm ứng");
			}
			else
			{
				this.m_enAct = action.Insert;
				this.SetControlStatus();
			}
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x00126858 File Offset: 0x00124A58
		private void SetControlStatus()
		{
			try
			{
				this.grdList.Enabled = false;
				this.AllowGridSelecttionChanged = false;
				switch (this.m_enAct)
				{
				case action.Insert:
					this.cmdthemmoi.Enabled = false;
					this.cmdSua.Enabled = false;
					this.cmdxoa.Enabled = false;
					this.cmdGhi.Enabled = true;
					this.cmdHuy.Enabled = true;
					this.cmdGhi.BringToFront();
					this.cmdHuy.BringToFront();
					this.cboDoituongKCB.Enabled = true;
					this.dtFromDate.Enabled = true;
					this.dtToDate.Enabled = true;
					this.ChangeObjectRegion();
					this.ClearControl();
					this.cboDoituongKCB.Focus();
					this.AllowGridSelecttionChanged = false;
					break;
				case action.Update:
					this.cmdthemmoi.Enabled = false;
					this.cmdSua.Enabled = false;
					this.cmdxoa.Enabled = false;
					this.cmdGhi.Enabled = true;
					this.cmdHuy.Enabled = true;
					this.cmdGhi.BringToFront();
					this.cmdHuy.BringToFront();
					this.cmdHuy.Text = "Hủy";
					this.cboDoituongKCB.Enabled = true;
					this.dtFromDate.Enabled = true;
					this.dtToDate.Enabled = true;
					this.ChangeObjectRegion();
					this.cboDoituongKCB.Focus();
					this.AllowGridSelecttionChanged = false;
					break;
				case action.FirstOrFinished:
					this.grdList.Enabled = true;
					this.AllowGridSelecttionChanged = true;
					this.cboDoituongKCB.Enabled = false;
					this.dtFromDate.Enabled = false;
					this.dtToDate.Enabled = false;
					this.ucBHYT1.IsBHYT = false;
					this.cmdthemmoi.Enabled = true;
					this.cmdSua.Enabled = Utility.isValidGrid(this.grdList);
					this.cmdxoa.Enabled = Utility.isValidGrid(this.grdList);
					this.cmdGhi.Enabled = false;
					this.cmdHuy.Enabled = false;
					this.cmdGhi.SendToBack();
					this.cmdHuy.SendToBack();
					this.AllowGridSelecttionChanged = true;
					this.grdList_SelectionChanged(this.grdList, new EventArgs());
					this.cmdthemmoi.Focus();
					break;
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				this.grdList.Enabled = true;
			}
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x00126B28 File Offset: 0x00124D28
		private void cmdthemmoi_Click(object sender, EventArgs e)
		{
			this.Themmoi();
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x00126B32 File Offset: 0x00124D32
		private void ucBHYT1__OnFindPatientByMatheBHYT(string matheBHYT)
		{
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x00126B38 File Offset: 0x00124D38
		private void dtpBOD_TextChanged(object sender, EventArgs e)
		{
			if (PropertyLib._KCBProperties.Nhapngaythangnamsinh)
			{
				this.txtTuoi.Text = Utility.sDbnull(globalVariables.SysDate.Year - this.dtpBOD.Value.Year);
			}
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x00126B90 File Offset: 0x00124D90
		private void cmdGetBV_Click(object sender, EventArgs e)
		{
			frm_danhsachbenhvien frm_danhsachbenhvien = new frm_danhsachbenhvien();
			if (frm_danhsachbenhvien.ShowDialog() == DialogResult.OK)
			{
				this.txtNoichuyenden.SetId(frm_danhsachbenhvien.idBenhvien);
			}
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x00126BD0 File Offset: 0x00124DD0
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

		// Token: 0x06000903 RID: 2307 RVA: 0x00126C58 File Offset: 0x00124E58
		private void chkChuyenVien_CheckedChanged(object sender, EventArgs e)
		{
			this.txtNoichuyenden.Enabled = this.chkChuyenVien.Checked;
			this.cmdGetBV.Enabled = this.chkChuyenVien.Checked;
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x00126C8C File Offset: 0x00124E8C
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._KCBProperties);
			frm_Properties.ShowDialog();
			this.CauHinhKCB();
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x00126CB4 File Offset: 0x00124EB4
		// (set) Token: 0x06000906 RID: 2310 RVA: 0x00126CCC File Offset: 0x00124ECC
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

		// Token: 0x06000907 RID: 2311 RVA: 0x00126CD6 File Offset: 0x00124ED6
		private void txtTEN_BN_LostFocus(object sender, EventArgs e)
		{
			this.txtTEN_BN.Text = Utility.CapitalizeWords(this.txtTEN_BN.Text.Trim());
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x00126CFC File Offset: 0x00124EFC
		private void txtMaLankham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this.txtMaLankham.Text.Trim() != "")
			{
				this.ucBHYT1.ClearNoiDKKCBBD();
				this.isAutoFinding = true;
				string text = Utility.GetYY(globalVariables.SysDate) + Utility.FormatNumberToString(Utility.Int32Dbnull(this.txtMaLankham.Text, 0), "000000");
				this.txtMaLankham.Text = text;
				this.FindPatientIDbyMaLanKham(this.txtMaLankham.Text.Trim());
				this.isAutoFinding = false;
			}
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x00126DAC File Offset: 0x00124FAC
		private void txtMaBN_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this.txtMaBN.Text.Trim() != "")
			{
				this.ucBHYT1.ClearNoiDKKCBBD();
				this.isAutoFinding = true;
				this.FindPatient(this.txtMaBN.Text.Trim());
				this.isAutoFinding = false;
			}
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x00126E1C File Offset: 0x0012501C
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
					this.AutoFindLastExamandFetchIntoControls(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan].ToString(), string.Empty);
				}
				else
				{
					DataRow[] array = dataTable.Select("id_benhnhan=" + patient_ID);
					if (array.Length == 1)
					{
						this.AutoFindLastExamandFetchIntoControls(array[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan].ToString(), string.Empty);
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
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("FindPatient().Exception-->" + ex.Message);
			}
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x00126F54 File Offset: 0x00125154
		private void FindPatientIDbyMaLanKham(string malankham)
		{
			try
			{
				QueryCommand queryCommand = KcbDanhsachBenhnhan.CreateQuery().BuildCommand();
				queryCommand.CommandType = CommandType.Text;
				queryCommand.CommandSql = "Select id_benhnhan,ten_benhnhan,gioi_tinh from kcb_danhsach_benhnhan p where exists(select 1 from kcb_luotkham where id_benhnhan=P.id_benhnhan and ma_luotkham like '%" + malankham + "%')";
				DataTable dataTable = DataService.GetDataSet(queryCommand).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					if (dataTable.Rows.Count == 1)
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
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("FindPatient().Exception-->" + ex.Message);
			}
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x00127060 File Offset: 0x00125260
		private void AutoFindLastExamandFetchIntoControls(string patientID, string sobhyt)
		{
			try
			{
				if (Utility.CheckLockObject(this.m_strMaluotkham, "Tiếp đón", "TD"))
				{
					new Update(KcbDmucLuotkham.Schema).Set(KcbDmucLuotkham.Columns.TrangThai).EqualTo(0).Set(KcbDmucLuotkham.Columns.UsedBy).EqualTo(DBNull.Value).Set(KcbDmucLuotkham.Columns.StartTime).EqualTo(DBNull.Value).Set(KcbDmucLuotkham.Columns.EndTime).EqualTo(null).Where(KcbDmucLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.Int32Dbnull(this.m_strMaluotkham, "-1")).And(KcbDmucLuotkham.Columns.TrangThai).IsEqualTo(1).And(KcbDmucLuotkham.Columns.UsedBy).IsEqualTo(globalVariables.UserName).And(KcbDmucLuotkham.Columns.Nam).IsEqualTo(globalVariables.SysDate.Year).Execute();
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
						this.m_enAct = action.FirstOrFinished;
						this.AllowTextChanged = false;
						this.LoadThongtinBenhnhan();
						this.ModifyCommand();
					}
					else
					{
						Utility.ShowMsg("Không tìm thấy thông tin bệnh nhân. Đề nghị liên hệ với VMS để được giải đáp");
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("AutoFindLastExam().Exception-->" + ex.Message);
			}
			finally
			{
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x0012727C File Offset: 0x0012547C
		private void frm_QlyLsuthaydoiDoituongKCB_Load(object sender, EventArgs e)
		{
			try
			{
				this.AllowTextChanged = false;
				this.b_HasLoaded = false;
				this.XoathongtinBHYT(true);
				this.AddAutoCompleteDiaChi();
				this.AutocompleteBenhvien();
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.MaDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "", false);
				this.objDoituongKCB = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(this._MaDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
				this.cboDoituongKCB.SelectedIndex = Utility.GetSelectedIndex(this.cboDoituongKCB, this._MaDoituongKcb);
				this.ChangeObjectRegion();
				this.SetControlStatus();
			}
			catch
			{
			}
			finally
			{
				this.AllowTextChanged = true;
				this.b_HasLoaded = true;
				this.ModifyCommand();
			}
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x0012736C File Offset: 0x0012556C
		private void LoadThongtinBenhnhan()
		{
			this.PtramBhytCu = 0m;
			this.PtramBhytGocCu = 0m;
			this.AllowTextChanged = false;
			this.LstNoitruPhanbuonggiuong = new NoitruPhanbuonggiuongCollection();
			this.objBuonggiuong = null;
			this.objBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(this.txtMaBN.Text);
			if (this.objBenhnhan != null)
			{
				this.txtTEN_BN.Text = Utility.sDbnull(this.objBenhnhan.TenBenhnhan);
				this.txtNamSinh.Text = Utility.sDbnull(this.objBenhnhan.NamSinh);
				this.txtDiachi.Text = Utility.sDbnull(this.objBenhnhan.DiaChi);
				if (this.objBenhnhan.NgaySinh != null)
				{
					this.dtpBOD.Value = this.objBenhnhan.NgaySinh.Value;
				}
				else
				{
					this.dtpBOD.Value = new DateTime((int)this.objBenhnhan.NamSinh.Value, 1, 1);
				}
				this.txtNamSinh.Text = Utility.sDbnull(this.objBenhnhan.NamSinh);
				this.txtTuoi.Text = Utility.sDbnull(globalVariables.SysDate.Year - Utility.Int32Dbnull(this.objBenhnhan.NamSinh));
				this.cboPatientSex.SelectedIndex = Utility.GetSelectedIndex(this.cboPatientSex, Utility.sDbnull(this.objBenhnhan.IdGioitinh));
				this.txtCMT.Text = Utility.sDbnull(this.objBenhnhan.Cmt);
				this.objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.txtMaLankham.Text).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtMaBN.Text, -1)).ExecuteSingle<KcbLuotkham>();
				if (this.objLuotkham != null)
				{
					this.lstIDDelete = new List<long>();
					this.m_strMaluotkham = this.objLuotkham.MaLuotkham;
					this.txtSolankham.Text = Utility.sDbnull(this.objLuotkham.SolanKham);
					this._IdDoituongKcb = this.objLuotkham.IdDoituongKcb;
					this.dtpInputDate.Value = this.objLuotkham.NgayTiepdon;
					this.dtCreateDate.Value = this.objLuotkham.NgayTiepdon;
					this._MaDoituongKcb = Utility.sDbnull(this.objLuotkham.MaDoituongKcb);
					this.objDoituongKCB = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(this._MaDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
					this.ChangeObjectRegion();
					this.PtramBhytCu = Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0);
					this.PtramBhytGocCu = Utility.DecimaltoDbnull(this.objLuotkham.PtramBhytGoc, 0);
					this._IdDoituongKcb = this.objDoituongKCB.IdDoituongKcb;
					this._TenDoituongKcb = this.objDoituongKCB.TenDoituongKcb;
					this.cboDoituongKCB.SelectedIndex = Utility.GetSelectedIndex(this.cboDoituongKCB, this._MaDoituongKcb);
					this.chkChuyenVien.Checked = (Utility.Int32Dbnull(this.objLuotkham.TthaiChuyenden, 0) == 1);
					this.txtNoichuyenden.SetId(Utility.Int32Dbnull(this.objLuotkham.IdBenhvienDen, -1));
					if (!string.IsNullOrEmpty(this.objLuotkham.MatheBhyt))
					{
						this.ucBHYT1.SetValues(this.chkChuyenVien.Checked, this.objDoituongKCB, this.objLuotkham);
					}
					else
					{
						this.XoathongtinBHYT(true);
					}
					this.m_dtData = SPs.KcbLaythongtinLichsuDoituongKcb(new long?(this.objLuotkham.IdBenhnhan), this.objLuotkham.MaLuotkham).GetDataSet().Tables[0];
					this.ProcessData();
					Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtData, true, true, "1=1", " fromdate desc,enddate desc");
					this.AllowGridSelecttionChanged = true;
					Utility.GotoNewRowJanus(this.grdList, KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb, this.objLuotkham.IdLichsuDoituongKcb.ToString());
				}
			}
			this.chkChuyenVien_CheckedChanged(this.chkChuyenVien, new EventArgs());
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x00127824 File Offset: 0x00125A24
		private void XoathongtinBHYT(bool forcetodel)
		{
			if (forcetodel)
			{
				this._IdDoituongKcb = 1;
				this._MaDoituongKcb = "DV";
				this._TenDoituongKcb = "Dịch vụ";
				this.ucBHYT1.ClearMe();
			}
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x00127865 File Offset: 0x00125A65
		private void AddAutoCompleteDiaChi()
		{
			this.ucBHYT1.DoAutoComplete();
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x00127874 File Offset: 0x00125A74
		private void AutocompleteBenhvien()
		{
			try
			{
				DataTable dataTable = new Select().From(DmucBenhvien.Schema).ExecuteDataSet().Tables[0];
				if (dataTable != null)
				{
					this.txtNoichuyenden.Init(dataTable, new List<string>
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
			finally
			{
			}
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x00127938 File Offset: 0x00125B38
		private void ClearControl()
		{
			Utility.SetMsg(this.lblMsg, "", false);
			this.m_blnHasJustInsert = false;
			this.ModifyCommand();
			this.AllowTextChanged = false;
			this.XoathongtinBHYT(true);
			this._MaDoituongKcb = Utility.sDbnull(this.cboDoituongKCB.SelectedValue);
			this.objDoituongKCB = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(this._MaDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
			if (this.objDoituongKCB != null)
			{
				this._IdDoituongKcb = this.objDoituongKCB.IdDoituongKcb;
				this._IdLoaidoituongKcb = this.objDoituongKCB.IdLoaidoituongKcb;
				this._TenDoituongKcb = this.objDoituongKCB.TenDoituongKcb;
				this.PtramBhytCu = this.objDoituongKCB.PhantramTraituyen.Value;
				this.PtramBhytGocCu = this.PtramBhytCu;
				this.chkChuyenVien.Checked = false;
				this.AllowTextChanged = true;
				this.m_enAct = action.Insert;
				if (PropertyLib._KCBProperties.SexInput)
				{
					this.cboPatientSex.SelectedIndex = -1;
				}
				this.ucBHYT1.ResetMe(this.objDoituongKCB);
				if (!this.ucBHYT1.IsBHYT)
				{
					this.PtramBhytCu = this.objDoituongKCB.PhantramTraituyen.Value;
					this.PtramBhytGocCu = this.PtramBhytCu;
					this.cboDoituongKCB.Focus();
				}
				if (this.m_enAct == action.Insert)
				{
					this.dtFromDate.Text = this.m_dtData.AsEnumerable().Max((DataRow x) => x.Field("sngay_hethieuluc"));
					this.dtFromDate.Value = this.dtFromDate.Value.AddDays(1.0);
					this.dtToDate.Text = "";
				}
			}
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x00127B41 File Offset: 0x00125D41
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x00127B4C File Offset: 0x00125D4C
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				this.cmdSave.Enabled = false;
				if (this.m_dtData.Rows.Count <= 0)
				{
					Utility.SetMsg(this.lblMsg, "Không có dữ liệu để ghi. Đề nghị bạn kiểm tra lại", true);
				}
				else if (this.CheckDayRangeConflict())
				{
					List<KcbLichsuDoituongKcb> history = this.GetHistory();
					if (history.Count <= 0)
					{
						Utility.ShowMsg("Cần ít nhất 1 dòng lịch sử đối tượng KCB trước khi thực hiện nhấn nút chấp nhận");
					}
					else
					{
						ActionResult actionResult = ChuyenDoituongKCB.CapnhatLichsuDoituongKCB(history, this.lstIDDelete);
						if (actionResult == ActionResult.Success)
						{
							Utility.SetMsg(this.lblMsg, "Đã cập nhật lịch sử thay đổi đối tượng KCB của Bệnh nhân thành công", false);
							this.lstIDDelete.Clear();
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				this.cmdSave.Enabled = true;
			}
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x00127C50 File Offset: 0x00125E50
		private bool IsValidData()
		{
			Utility.SetMsg(this.lblMsg, "", false);
			bool result;
			if (this.objLuotkham == null)
			{
				this.txtMaLankham.Focus();
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập mã lượt khám", true);
				result = false;
			}
			else
			{
				if (THU_VIEN_CHUNG.IsBaoHiem(this._IdLoaidoituongKcb))
				{
					if (!this.ucBHYT1.IsValidBHYT())
					{
						return false;
					}
					if (!this.ucBHYT1.IsValidTheBHYT())
					{
						return false;
					}
					if (this.ucBHYT1.dtInsFromDate.Value > this.dtFromDate.Value)
					{
						Utility.ShowMsg(string.Format("Ngày bắt đầu hiệu lực của thẻ BHYT: {0} phải lớn hơn hoặc bằng ngày bắt đầu hiệu lực của đối tượng KCB: {1}", this.ucBHYT1.dtInsToDate.Text, this.dtFromDate.Text));
						this.ucBHYT1.dtInsToDate.Focus();
						return false;
					}
					if (this.ucBHYT1.dtInsToDate.Value < this.dtToDate.Value)
					{
						Utility.ShowMsg(string.Format("Ngày kết thúc hiệu lực của thẻ BHYT: {0} phải lớn hơn hoặc bằng ngày kết thúc hiệu lực của đối tượng KCB: {1}", this.ucBHYT1.dtInsToDate.Text, this.dtToDate.Text));
						this.ucBHYT1.dtInsToDate.Focus();
						return false;
					}
				}
				if (THU_VIEN_CHUNG.IsBaoHiem(this.objDoituongKCB.IdLoaidoituongKcb))
				{
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_BATNHAP_DIACHI_BHYT", "0", false) == "1")
					{
						if (Utility.DoTrim(this.ucBHYT1.txtDiachi_bhyt.Text) == "")
						{
							Utility.SetMsg(this.lblMsg, "Bạn phải nhập địa chỉ thẻ BHYT", true);
							this.ucBHYT1.txtDiachi_bhyt.Focus();
							return false;
						}
					}
					if (Utility.DoTrim(this.ucBHYT1.txtMaDTsinhsong.Text) != "" && this.ucBHYT1.txtMaDTsinhsong.myCode == "-1")
					{
						Utility.SetMsg(this.lblMsg, "Mã đối tượng sinh sống chưa đúng. Mời bạn nhập lại", true);
						this.ucBHYT1.txtMaDTsinhsong.SelectAll();
						this.ucBHYT1.txtMaDTsinhsong.Focus();
						return false;
					}
				}
				if (this.chkChuyenVien.Checked)
				{
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong("BATNHAPNOICHUYENDEN", "0", false) == "1")
					{
						if (this.txtNoichuyenden.MyCode == "-1")
						{
							Utility.SetMsg(this.lblMsg, "Bạn phải nhập bệnh viện chuyển đến", true);
							this.txtNoichuyenden.SelectAll();
							this.txtNoichuyenden.Focus();
							return false;
						}
					}
				}
				if (string.IsNullOrEmpty(this.txtTEN_BN.Text))
				{
					Utility.SetMsg(this.lblMsg, "Bạn phải nhập tên Bệnh nhân", true);
					this.txtTEN_BN.Focus();
					result = false;
				}
				else if (!PropertyLib._KCBProperties.Nhapngaythangnamsinh && string.IsNullOrEmpty(this.txtNamSinh.Text))
				{
					Utility.SetMsg(this.lblMsg, "Bạn phải nhập ngày tháng năm sinh, hoặc năm sinh cho bệnh nhân ", true);
					this.txtNamSinh.Focus();
					result = false;
				}
				else if (this.cboPatientSex.SelectedIndex < 0)
				{
					Utility.SetMsg(this.lblMsg, "Bạn phải chọn giới tính của Bệnh nhân", true);
					this.cboPatientSex.Focus();
					result = false;
				}
				else
				{
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_BATNHAP_DIACHI_BENHNHAN", "0", false) == "1")
					{
						if (Utility.DoTrim(this.txtDiachi.Text) == "")
						{
							Utility.SetMsg(this.lblMsg, "Bạn phải nhập địa chỉ Bệnh nhân", true);
							this.txtDiachi.Focus();
							return false;
						}
					}
					if (this.dtToDate.IsNullDate)
					{
						Utility.SetMsg(this.lblMsg, "Bạn phải nhập ngày hết hiệu lực của đối tượng", true);
						this.dtToDate.Focus();
						result = false;
					}
					else if (Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtFromDate.Value)) > Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtToDate.Value)))
					{
						Utility.SetMsg(this.lblMsg, "Ngày hiệu lực Đến phải lớn hơn hoặc bằng ngày hiệu lực Từ", true);
						this.dtToDate.Focus();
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

		// Token: 0x06000916 RID: 2326 RVA: 0x00128118 File Offset: 0x00126318
		private void ModifyCommand()
		{
			bool flag = this.objLuotkham != null;
			bool flag2 = Utility.isValidGrid(this.grdList);
			this.cmdSua.Enabled = (flag && flag2 && this.m_enAct == action.FirstOrFinished);
			this.cmdxoa.Enabled = (flag && flag2 && this.m_enAct == action.FirstOrFinished);
			this.cmdthemmoi.Enabled = flag;
			this.cmdGhi.Enabled = (this.m_enAct != action.FirstOrFinished);
			this.cmdHuy.Enabled = this.cmdGhi.Enabled;
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x001281BC File Offset: 0x001263BC
		private void PerformAction()
		{
			if (this.IsValidData())
			{
				this.TaoLichsu();
				this.m_enAct = action.FirstOrFinished;
				this.SetControlStatus();
				this.ModifyCommand();
			}
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x001281F4 File Offset: 0x001263F4
		private void ProcessData()
		{
			foreach (object obj in this.m_dtData.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["fromdate"] = Utility.Int32Dbnull(Utility.GetYYYYMMDD(dataRow["sngay_hieuluc"].ToString()));
				dataRow["enddate"] = Utility.Int32Dbnull(Utility.GetYYYYMMDD(dataRow["sngay_hethieuluc"].ToString()));
			}
			this.m_dtData.AcceptChanges();
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x001283AC File Offset: 0x001265AC
		private bool CheckDayRangeConflict()
		{
			bool flag = false;
			int num = -1;
			bool flag2 = false;
			int num2 = -1;
			string a = "";
			decimal d = 0m;
			decimal d2 = 0m;
			DataRow[] array = this.m_dtData.Select("1=1", "fromdate desc,enddate desc");
			int i = 0;
			while (i < array.Length)
			{
				DataRow dataRow = array[i];
				if (!flag && Utility.sDbnull(dataRow[KcbLichsuDoituongKcb.Columns.MaDoituongKcb]) == "DV")
				{
					flag = true;
					num = Utility.Int32Dbnull(dataRow[KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb]);
				}
				else if (Utility.Int32Dbnull(dataRow[KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb]) != num)
				{
					if (Utility.sDbnull(dataRow[KcbLichsuDoituongKcb.Columns.MaDoituongKcb]) == "DV")
					{
						Utility.ShowMsg("Các hồ sơ có đối tượng khác BHYT không được phép liền kề nhau(Vì không có ý nghĩa). Đề nghị bạn kiểm tra lại");
						return false;
					}
					flag = false;
					num = -1;
				}
				if (!flag2 && Utility.sDbnull(dataRow[KcbLichsuDoituongKcb.Columns.MaDoituongKcb]) == "BHYT")
				{
					flag2 = true;
					num2 = Utility.Int32Dbnull(dataRow[KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb]);
					a = Utility.sDbnull(dataRow[KcbLichsuDoituongKcb.Columns.MatheBhyt], "");
					d = Utility.DecimaltoDbnull(dataRow[KcbLichsuDoituongKcb.Columns.PtramBhyt], 0);
					d2 = Utility.DecimaltoDbnull(dataRow[KcbLichsuDoituongKcb.Columns.PtramBhytGoc], 0);
				}
				else if (Utility.Int32Dbnull(dataRow[KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb]) != num2)
				{
					if (Utility.sDbnull(dataRow[KcbLichsuDoituongKcb.Columns.MaDoituongKcb]) == "BHYT" && a == Utility.sDbnull(dataRow[KcbLichsuDoituongKcb.Columns.MatheBhyt], "") && d == Utility.DecimaltoDbnull(dataRow[KcbLichsuDoituongKcb.Columns.PtramBhyt], 0) && d2 == Utility.DecimaltoDbnull(dataRow[KcbLichsuDoituongKcb.Columns.PtramBhytGoc], 0))
					{
						Utility.ShowMsg("Các hồ sơ có đối tượng BHYT giống nhau về mã thẻ, % BHYT ngoại trú, % đầu thẻ không được phép liền kề nhau(Vì không có ý nghĩa). Đề nghị bạn kiểm tra lại");
						return false;
					}
					flag2 = false;
					num2 = -1;
				}
				int id = Utility.Int32Dbnull(dataRow[KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb]);
				int fromdate = Utility.Int32Dbnull(dataRow["fromdate"]);
				int enddate = Utility.Int32Dbnull(dataRow["enddate"]);
				OrderedEnumerableRowCollection<DataRow> source = from p in this.m_dtData.AsEnumerable()
				where Utility.Int32Dbnull(p["fromdate"]) > enddate
				orderby p["fromdate"]
				select p;
				if (source.Any<DataRow>())
				{
					if (Utility.Int32Dbnull(source.ToList<DataRow>()[0]["fromdate"]) > enddate + 1)
					{
						Utility.ShowMsg("Các hồ sơ thay đổi đối tượng KCB của Bệnh nhân phải tuân thủ nguyên tắc : Ngày liền kề liên tiếp nhau.\nĐề nghị bạn kiểm tra lại");
						return false;
					}
				}
				EnumerableRowCollection<DataRow> source2 = from p in this.m_dtData.AsEnumerable()
				where Utility.Int32Dbnull(p[KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb], -1) != id && ((fromdate >= Utility.Int32Dbnull(p["fromdate"]) && fromdate <= Utility.Int32Dbnull(p["enddate"])) || (enddate >= Utility.Int32Dbnull(p["fromdate"]) && fromdate <= Utility.Int32Dbnull(p["enddate"])))
				select p;
				if (!source2.Any<DataRow>())
				{
					i++;
					continue;
				}
				Utility.ShowMsg("Dữ liệu thời gian bị chồng chéo nhau. Đề nghị bạn kiểm tra lại toàn bộ các khoảng thời gian hiệu lực từ ngày....đến ngày của tất cả các lần thay đổi");
				return false;
			}
			return true;
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x001287DC File Offset: 0x001269DC
		private bool CheckDayRangeConflictImmediately(int id)
		{
			int fromdate = Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtFromDate.Value));
			int enddate = Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtToDate.Value));
			foreach (object obj in this.m_dtData.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				EnumerableRowCollection<DataRow> source = from p in this.m_dtData.AsEnumerable()
				where Utility.Int32Dbnull(p[KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb], -1) != id && ((fromdate >= Utility.Int32Dbnull(p["fromdate"]) && fromdate <= Utility.Int32Dbnull(p["enddate"])) || (enddate >= Utility.Int32Dbnull(p["fromdate"]) && fromdate <= Utility.Int32Dbnull(p["enddate"])))
				select p;
				if (source.Any<DataRow>())
				{
					Utility.ShowMsg(string.Format("Khoảng thời gian hiệu lực từ ngày {0} đến ngày {1} đang nằm trong một khoảng thời gian khác. Đề nghị bạn kiểm tra lại", this.dtFromDate.Value.ToString("dd/MM/yyyy"), this.dtToDate.Value.ToString("dd/MM/yyyy")));
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x0012891C File Offset: 0x00126B1C
		private void ChangeObjectRegion()
		{
			if (this.objDoituongKCB != null)
			{
				this._IdDoituongKcb = this.objDoituongKCB.IdDoituongKcb;
				this._IdLoaidoituongKcb = this.objDoituongKCB.IdLoaidoituongKcb;
				this._TenDoituongKcb = this.objDoituongKCB.TenDoituongKcb;
				this.PtramBhytCu = this.objDoituongKCB.PhantramTraituyen.Value;
				this.PtramBhytGocCu = this.PtramBhytCu;
				this.ucBHYT1.ChangeObjectRegion(this.objDoituongKCB);
				if (this.objDoituongKCB.IdLoaidoituongKcb == 0)
				{
					this.ucBHYT1.IsBHYT = (this.ucBHYT1.IsBHYT && this.m_enAct != action.FirstOrFinished);
				}
				else
				{
					this.XoathongtinBHYT(PropertyLib._KCBProperties.XoaBHYT);
					this.cboDoituongKCB.Focus();
				}
			}
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x00128A0C File Offset: 0x00126C0C
		private void frm_QlyLsuthaydoiDoituongKCB_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F3)
			{
				if (base.ActiveControl != null && base.ActiveControl.Name == this.txtTEN_BN.Name && Utility.DoTrim(this.txtTEN_BN.Text) != "")
				{
					frm_DSACH_BN_TKIEM frm_DSACH_BN_TKIEM = new frm_DSACH_BN_TKIEM("ALL");
					frm_DSACH_BN_TKIEM.AutoSearch = true;
					frm_DSACH_BN_TKIEM.FillAndSearchData(false, "", "", Utility.DoTrim(this.txtTEN_BN.Text), "", "", "-1");
					if (frm_DSACH_BN_TKIEM.ShowDialog() == DialogResult.OK)
					{
						this.ucBHYT1.ClearNoiDKKCBBD();
						this.isAutoFinding = true;
						this.FindPatient(frm_DSACH_BN_TKIEM.IdBenhnhan.ToString());
						this.isAutoFinding = false;
					}
				}
				else if (base.ActiveControl != null && base.ActiveControl.Name == this.txtCMT.Name && Utility.DoTrim(this.txtCMT.Text) != "")
				{
					frm_DSACH_BN_TKIEM frm_DSACH_BN_TKIEM = new frm_DSACH_BN_TKIEM("ALL");
					frm_DSACH_BN_TKIEM.AutoSearch = true;
					frm_DSACH_BN_TKIEM.FillAndSearchData(false, "", "", "", Utility.DoTrim(this.txtCMT.Text), "", "-1");
					if (frm_DSACH_BN_TKIEM.ShowDialog() == DialogResult.OK)
					{
						this.ucBHYT1.ClearNoiDKKCBBD();
						this.isAutoFinding = true;
						this.FindPatient(frm_DSACH_BN_TKIEM.IdBenhnhan.ToString());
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
			else if (e.Control && (e.KeyCode == Keys.C || e.KeyCode == Keys.P))
			{
				this.AllowTextChanged = false;
				this.txtDiachi.Text = this.ucBHYT1.txtDiachi_bhyt.Text;
				this.AllowTextChanged = true;
			}
			else
			{
				string text = globalVariables.SysDate.ToString("dd/MM/yyyy");
				if (e.Control && e.KeyCode == Keys.F)
				{
					this.txtMaBN.SelectAll();
					this.txtMaBN.Focus();
				}
				if (e.KeyCode == Keys.F11)
				{
					Utility.ShowMsg(base.ActiveControl.Name);
				}
				if (e.KeyCode == Keys.Escape && base.ActiveControl != null && (base.ActiveControl.GetType() != this.txtDiachi.GetType() || base.ActiveControl.GetType() != this.txtNoichuyenden.GetType()))
				{
					base.Close();
				}
				if (e.KeyCode == Keys.S && e.Control)
				{
					this.cmdSave.PerformClick();
				}
				if (e.KeyCode == Keys.N && e.Control)
				{
					this.cmdExit.PerformClick();
				}
				if (e.KeyCode == Keys.Return)
				{
					SendKeys.Send("{TAB}");
				}
			}
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x00128E00 File Offset: 0x00127000
		private void frm_QlyLsuthaydoiDoituongKCB_FormClosing(object sender, FormClosingEventArgs e)
		{
			try
			{
				Utility.FreeLockObject(this.m_strMaluotkham);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x00128E34 File Offset: 0x00127034
		private void CauHinhKCB()
		{
			this.dtpBOD.Value = globalVariables.SysDate;
			this.dtpBOD.Visible = PropertyLib._KCBProperties.Nhapngaythangnamsinh;
			this.txtNamSinh.Visible = !PropertyLib._KCBProperties.Nhapngaythangnamsinh;
			if (this.dtpBOD.Visible)
			{
				this.txtTuoi.Text = Utility.sDbnull(globalVariables.SysDate.Year - this.dtpBOD.Value.Year);
			}
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00128EC8 File Offset: 0x001270C8
		private List<KcbLichsuDoituongKcb> GetHistory()
		{
			List<KcbLichsuDoituongKcb> list = new List<KcbLichsuDoituongKcb>();
			foreach (object obj in this.m_dtData.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				KcbLichsuDoituongKcb kcbLichsuDoituongKcb;
				if (Utility.Int32Dbnull(dataRow[KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb], -1) > 0)
				{
					kcbLichsuDoituongKcb = ReadOnlyRecord<KcbLichsuDoituongKcb>.FetchByID(Utility.Int32Dbnull(dataRow[KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb], -1));
					kcbLichsuDoituongKcb.IsNew = false;
					kcbLichsuDoituongKcb.MarkOld();
					kcbLichsuDoituongKcb.NguoiSua = globalVariables.UserName;
					kcbLichsuDoituongKcb.NgaySua = new DateTime?(globalVariables.SysDate);
				}
				else
				{
					kcbLichsuDoituongKcb = new KcbLichsuDoituongKcb();
					kcbLichsuDoituongKcb.IsNew = true;
					kcbLichsuDoituongKcb.NguoiTao = globalVariables.UserName;
					kcbLichsuDoituongKcb.NgayTao = new DateTime?(globalVariables.SysDate);
				}
				kcbLichsuDoituongKcb.IdBenhnhan = this.objLuotkham.IdBenhnhan;
				kcbLichsuDoituongKcb.MaLuotkham = this.objLuotkham.MaLuotkham;
				kcbLichsuDoituongKcb.NgayHieuluc = Convert.ToDateTime(dataRow[KcbLichsuDoituongKcb.Columns.NgayHieuluc]);
				if (dataRow[KcbLichsuDoituongKcb.Columns.NgayHethieuluc].Equals(DBNull.Value))
				{
					kcbLichsuDoituongKcb.NgayHethieuluc = null;
				}
				else
				{
					kcbLichsuDoituongKcb.NgayHethieuluc = new DateTime?(Convert.ToDateTime(dataRow[KcbLichsuDoituongKcb.Columns.NgayHethieuluc]));
				}
				kcbLichsuDoituongKcb.IdDoituongKcb = new short?(Utility.Int16Dbnull(dataRow[KcbLichsuDoituongKcb.Columns.IdDoituongKcb]));
				kcbLichsuDoituongKcb.MaDoituongKcb = Utility.sDbnull(dataRow[KcbLichsuDoituongKcb.Columns.MaDoituongKcb]);
				kcbLichsuDoituongKcb.IdLoaidoituongKcb = new byte?(Utility.ByteDbnull(dataRow[KcbLichsuDoituongKcb.Columns.IdLoaidoituongKcb]));
				kcbLichsuDoituongKcb.MatheBhyt = Utility.sDbnull(dataRow[KcbLichsuDoituongKcb.Columns.MatheBhyt]);
				kcbLichsuDoituongKcb.PtramBhyt = new decimal?(Utility.DecimaltoDbnull(dataRow[KcbLichsuDoituongKcb.Columns.PtramBhyt]));
				kcbLichsuDoituongKcb.PtramBhytGoc = new decimal?(Utility.DecimaltoDbnull(dataRow[KcbLichsuDoituongKcb.Columns.PtramBhytGoc]));
				if (dataRow[KcbLichsuDoituongKcb.Columns.NgaybatdauBhyt].Equals(DBNull.Value))
				{
					kcbLichsuDoituongKcb.NgaybatdauBhyt = null;
				}
				else
				{
					kcbLichsuDoituongKcb.NgaybatdauBhyt = new DateTime?(Convert.ToDateTime(dataRow[KcbLichsuDoituongKcb.Columns.NgaybatdauBhyt]));
				}
				if (dataRow[KcbLichsuDoituongKcb.Columns.NgayketthucBhyt].Equals(DBNull.Value))
				{
					kcbLichsuDoituongKcb.NgayketthucBhyt = null;
				}
				else
				{
					kcbLichsuDoituongKcb.NgayketthucBhyt = new DateTime?(Convert.ToDateTime(dataRow[KcbLichsuDoituongKcb.Columns.NgayketthucBhyt]));
				}
				kcbLichsuDoituongKcb.NoicapBhyt = Utility.sDbnull(dataRow[KcbLichsuDoituongKcb.Columns.NoicapBhyt]);
				kcbLichsuDoituongKcb.MaNoicapBhyt = Utility.sDbnull(dataRow[KcbLichsuDoituongKcb.Columns.MaNoicapBhyt]);
				kcbLichsuDoituongKcb.MaDoituongBhyt = Utility.sDbnull(dataRow[KcbLichsuDoituongKcb.Columns.MaDoituongBhyt]);
				kcbLichsuDoituongKcb.MaQuyenloi = new int?(Utility.Int32Dbnull(dataRow[KcbLichsuDoituongKcb.Columns.MaQuyenloi]));
				kcbLichsuDoituongKcb.NoiDongtrusoKcbbd = Utility.sDbnull(dataRow[KcbLichsuDoituongKcb.Columns.NoiDongtrusoKcbbd]);
				kcbLichsuDoituongKcb.MaKcbbd = Utility.sDbnull(dataRow[KcbLichsuDoituongKcb.Columns.MaKcbbd]);
				kcbLichsuDoituongKcb.TrangthaiNoitru = new byte?(Utility.ByteDbnull(dataRow[KcbLichsuDoituongKcb.Columns.TrangthaiNoitru]));
				kcbLichsuDoituongKcb.DungTuyen = new byte?(Utility.ByteDbnull(dataRow[KcbLichsuDoituongKcb.Columns.DungTuyen]));
				kcbLichsuDoituongKcb.Cmt = Utility.sDbnull(dataRow[KcbLichsuDoituongKcb.Columns.Cmt]);
				kcbLichsuDoituongKcb.IdRavien = new long?(Utility.Int64Dbnull(dataRow[KcbLichsuDoituongKcb.Columns.IdRavien]));
				kcbLichsuDoituongKcb.IdBuong = new short?(Utility.Int16Dbnull(dataRow[KcbLichsuDoituongKcb.Columns.IdBuong]));
				kcbLichsuDoituongKcb.IdGiuong = new short?(Utility.Int16Dbnull(dataRow[KcbLichsuDoituongKcb.Columns.IdGiuong]));
				kcbLichsuDoituongKcb.IdKhoanoitru = new short?(Utility.Int16Dbnull(dataRow[KcbLichsuDoituongKcb.Columns.IdKhoanoitru]));
				kcbLichsuDoituongKcb.GiayBhyt = new byte?(Utility.ByteDbnull(dataRow[KcbLichsuDoituongKcb.Columns.GiayBhyt]));
				kcbLichsuDoituongKcb.MadtuongSinhsong = Utility.sDbnull(dataRow[KcbLichsuDoituongKcb.Columns.MadtuongSinhsong]);
				kcbLichsuDoituongKcb.DiachiBhyt = Utility.sDbnull(dataRow[KcbLichsuDoituongKcb.Columns.DiachiBhyt]);
				kcbLichsuDoituongKcb.TrangthaiCapcuu = new byte?(Utility.ByteDbnull(dataRow[KcbLichsuDoituongKcb.Columns.TrangthaiCapcuu]));
				list.Add(kcbLichsuDoituongKcb);
			}
			return list;
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x00129370 File Offset: 0x00127570
		private void TaoLichsu()
		{
			if (this.m_enAct == action.Insert)
			{
				this.newItem = this.m_dtData.NewRow();
			}
			if (this.newItem == null)
			{
				Utility.ShowMsg("Bạn phải chọn ít nhất 1 dòng dữ liệu cần sửa");
			}
			else
			{
				this.newItem[KcbLichsuDoituongKcb.Columns.IdBenhnhan] = this.objLuotkham.IdBenhnhan;
				this.newItem[KcbLichsuDoituongKcb.Columns.MaLuotkham] = this.objLuotkham.MaLuotkham;
				this.newItem[KcbLichsuDoituongKcb.Columns.NgayHieuluc] = this.dtFromDate.Value;
				this.newItem[KcbLichsuDoituongKcb.Columns.NgayHethieuluc] = this.dtToDate.Value;
				this.newItem["sngay_hieuluc"] = this.dtFromDate.Value.ToString("dd/MM/yyyy");
				if (this.dtToDate.IsNullDate)
				{
					this.newItem["sngay_hethieuluc"] = new DateTime(2099, 1, 1).ToString("dd/MM/yyyy");
				}
				else
				{
					this.newItem["sngay_hethieuluc"] = this.dtToDate.Value.ToString("dd/MM/yyyy");
				}
				this.ucBHYT1.GetData(ref this.newItem);
				this.newItem["fromdate"] = Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtFromDate.Value));
				this.newItem["enddate"] = Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtToDate.Value));
				DmucDoituongkcb dmucDoituongkcb = ReadOnlyRecord<DmucDoituongkcb>.FetchByID((int)this._IdDoituongKcb);
				if (dmucDoituongkcb != null)
				{
					this.newItem[KcbLichsuDoituongKcb.Columns.MaDoituongKcb] = Utility.sDbnull(dmucDoituongkcb.MaDoituongKcb, "");
					this.newItem[KcbLichsuDoituongKcb.Columns.IdLoaidoituongKcb] = Utility.sDbnull(dmucDoituongkcb.IdLoaidoituongKcb, "");
					this.newItem[KcbLichsuDoituongKcb.Columns.IdDoituongKcb] = Utility.sDbnull(dmucDoituongkcb.IdDoituongKcb, "");
					this.newItem["ten_doituong_kcb"] = dmucDoituongkcb.TenDoituongKcb;
				}
				this.newItem[KcbLichsuDoituongKcb.Columns.Cmt] = this.objLuotkham.Cmt;
				if (this.objLuotkham.NgayNhapvien.Equals(null))
				{
					this.newItem[KcbLichsuDoituongKcb.Columns.TrangthaiNoitru] = 0;
					this.newItem[KcbLichsuDoituongKcb.Columns.IdKhoanoitru] = -1;
					this.newItem[KcbLichsuDoituongKcb.Columns.IdRavien] = -1;
					this.newItem[KcbLichsuDoituongKcb.Columns.IdBuong] = -1;
					this.newItem[KcbLichsuDoituongKcb.Columns.IdGiuong] = -1;
				}
				else if (this.objLuotkham.NgayNhapvien.Value >= this.dtFromDate.Value)
				{
					this.newItem[KcbLichsuDoituongKcb.Columns.TrangthaiNoitru] = 1;
					this.newItem[KcbLichsuDoituongKcb.Columns.IdKhoanoitru] = -1;
					this.newItem[KcbLichsuDoituongKcb.Columns.IdRavien] = -1;
					this.newItem[KcbLichsuDoituongKcb.Columns.IdBuong] = -1;
					this.newItem[KcbLichsuDoituongKcb.Columns.IdGiuong] = -1;
				}
				else
				{
					this.newItem[KcbLichsuDoituongKcb.Columns.TrangthaiNoitru] = 0;
					this.newItem[KcbLichsuDoituongKcb.Columns.IdKhoanoitru] = -1;
					this.newItem[KcbLichsuDoituongKcb.Columns.IdRavien] = -1;
					this.newItem[KcbLichsuDoituongKcb.Columns.IdBuong] = -1;
					this.newItem[KcbLichsuDoituongKcb.Columns.IdGiuong] = -1;
				}
				int num;
				if (Utility.Int32Dbnull(this.newItem[KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb], -1) != -1)
				{
					num = Utility.Int32Dbnull(this.newItem[KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb], -1);
					this.m_dtData.AcceptChanges();
					Utility.SetMsg(this.lblMsg, "Sửa thông tin hồ sơ đối tượng KCB cho Bệnh nhân thành công", false);
				}
				else
				{
					num = Utility.Int32Dbnull(Utility.GetHHMMSS(DateTime.Now), 1) * -1;
					this.newItem[KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb] = num;
					this.m_dtData.Rows.Add(this.newItem);
					Utility.SetMsg(this.lblMsg, "Thêm mới thông tin hồ sơ đối tượng KCB cho Bệnh nhân thành công", false);
				}
				Utility.GotoNewRowJanus(this.grdList, KcbLichsuDoituongKcb.Columns.IdLichsuDoituongKcb, num.ToString());
			}
		}

		// Token: 0x04001092 RID: 4242
		private NoitruPhanbuonggiuong objBuonggiuong = null;

		// Token: 0x04001093 RID: 4243
		private NoitruPhanbuonggiuongCollection LstNoitruPhanbuonggiuong = new NoitruPhanbuonggiuongCollection();

		// Token: 0x04001094 RID: 4244
		private KCB_DANGKY _KCB_DANGKY = new KCB_DANGKY();

		// Token: 0x04001095 RID: 4245
		private KCB_QMS _KCB_QMS = new KCB_QMS();

		// Token: 0x04001096 RID: 4246
		private DMUC_CHUNG _DMUC_CHUNG = new DMUC_CHUNG();

		// Token: 0x04001097 RID: 4247
		private readonly AutoCompleteStringCollection namesCollectionThanhPho = new AutoCompleteStringCollection();

		// Token: 0x04001098 RID: 4248
		private readonly string strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\SaveAndPrintConfig.txt";

		// Token: 0x04001099 RID: 4249
		private readonly string strSaveandprintPath1 = Application.StartupPath + "\\CAUHINH\\DefaultPrinter_PhieuHoaSinh.txt";

		// Token: 0x0400109A RID: 4250
		private string MA_DTUONG = "DV";

		// Token: 0x0400109B RID: 4251
		private string SoBHYT = "";

		// Token: 0x0400109C RID: 4252
		private string TrongGio = "";

		// Token: 0x0400109D RID: 4253
		public bool m_blnCancel;

		// Token: 0x0400109E RID: 4254
		private bool b_HasLoaded;

		// Token: 0x0400109F RID: 4255
		private bool AllowTextChanged = true;

		// Token: 0x040010A0 RID: 4256
		private bool AllowGridSelecttionChanged = true;

		// Token: 0x040010A1 RID: 4257
		private string _rowFilter = "1=1";

		// Token: 0x040010A2 RID: 4258
		private bool b_NhapNamSinh;

		// Token: 0x040010A3 RID: 4259
		private bool hasjustpressBACKKey;

		// Token: 0x040010A4 RID: 4260
		private bool isAutoFinding;

		// Token: 0x040010A5 RID: 4261
		private bool m_blnHasJustInsert = false;

		// Token: 0x040010A6 RID: 4262
		public action m_enAct = action.FirstOrFinished;

		// Token: 0x040010A7 RID: 4263
		private frm_ScreenSoKham _QMSScreen;

		// Token: 0x040010A8 RID: 4264
		public DataTable m_dtData = new DataTable();

		// Token: 0x040010A9 RID: 4265
		private string m_strMaluotkham = "";

		// Token: 0x040010AA RID: 4266
		private KcbDanhsachBenhnhan objBenhnhan = null;

		// Token: 0x040010AB RID: 4267
		private DataRow newItem = null;

		// Token: 0x040010AC RID: 4268
		private List<long> lstIDDelete = new List<long>();

		// Token: 0x040010AD RID: 4269
		private bool AutoLoad = false;

		// Token: 0x040010AE RID: 4270
		private byte _IdLoaidoituongKcb = 1;

		// Token: 0x040010AF RID: 4271
		private short _IdDoituongKcb = 1;

		// Token: 0x040010B0 RID: 4272
		private string _MaDoituongKcb = "DV";

		// Token: 0x040010B1 RID: 4273
		private string _TenDoituongKcb = "Dịch vụ";

		// Token: 0x040010B2 RID: 4274
		private decimal PtramBhytCu = 0m;

		// Token: 0x040010B3 RID: 4275
		private decimal PtramBhytGocCu = 0m;

		// Token: 0x040010B4 RID: 4276
		private KcbLuotkham objLuotkham = null;

		// Token: 0x040010B5 RID: 4277
		private DmucDoituongkcb objDoituongKCB = null;

		// Token: 0x040010B6 RID: 4278
		private string mavuasinh = "";

		// Token: 0x02000083 RID: 131
		// (Invoke) Token: 0x06000926 RID: 2342
		public delegate void OnActionSuccess();
	}
}
