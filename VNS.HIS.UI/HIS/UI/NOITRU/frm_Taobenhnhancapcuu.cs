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
using NLog;
using SubSonic;
using SubSonic.Sugar;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU;
using VNS.HIS.UCs;
using VNS.HIS.UCs.Noitru;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.Forms.Dungchung.UCs;
using VNS.HIS.UI.Forms.NGOAITRU;
using VNS.Libs;
using VNS.Libs.AppType;
using VNS.Properties;
using VNS.UCs;
using VNS.UI.QMS;

namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000D5 RID: 213
	public partial class frm_Taobenhnhancapcuu : BaseForm
	{
		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600135B RID: 4955 RVA: 0x0026B718 File Offset: 0x00269918
		// (remove) Token: 0x0600135C RID: 4956 RVA: 0x0026B754 File Offset: 0x00269954
		public event frm_Taobenhnhancapcuu.OnActionSuccess _OnActionSuccess;

		// Token: 0x0600135D RID: 4957 RVA: 0x0026B790 File Offset: 0x00269990
		public frm_Taobenhnhancapcuu()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
			this.txtTEN_BN.CharacterCasing = ((globalVariables.CHARACTERCASING == 0) ? CharacterCasing.Normal : CharacterCasing.Upper);
			this.dtCreateDate.Value = (this.dtNgayChuyen.Value = globalVariables.SysDate);
			this.ucBHYT1.Init();
			this.CauHinhKCB();
			this.log = LogManager.GetLogger(base.Name);
		}

		// Token: 0x0600135E RID: 4958 RVA: 0x0026B990 File Offset: 0x00269B90
		private void InitEvents()
		{
			base.FormClosing += this.frm_Taobenhnhancapcuu_FormClosing;
			base.Load += this.frm_Taobenhnhancapcuu_Load;
			base.KeyDown += this.frm_Taobenhnhancapcuu_KeyDown;
			this.txtMaBN.KeyDown += this.txtMaBN_KeyDown;
			this.txtMaLankham.KeyDown += this.txtMaLankham_KeyDown;
			this.dtpBOD.TextChanged += this.dtpBOD_TextChanged;
			this.txtTEN_BN.TextChanged += this.txtTEN_BN_TextChanged;
			this.txtTEN_BN.LostFocus += this.txtTEN_BN_LostFocus;
			this.txtCMT.KeyDown += this.txtCMT_KeyDown;
			this.cboPatientSex.SelectedIndex = 0;
			this.cmdThemMoiBN.Click += this.cmdThemMoiBN_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			this.txtTuoi.TextChanged += this.txtTuoi_TextChanged;
			this.txtTuoi.Click += this.txtTuoi_Click;
			this.txtTuoi.KeyDown += this.txtTuoi_KeyDown;
			this.txtTuoi.LostFocus += this.txtTuoi_LostFocus;
			this.txtNamSinh.TextChanged += this.txtNamSinh_TextChanged;
			this.txtNamSinh.LostFocus += this.txtNamSinh_LostFocus;
			this.chkChuyenVien.CheckedChanged += this.chkChuyenVien_CheckedChanged;
			this.cboDoituongKCB.SelectedIndexChanged += this.cboDoituongKCB_SelectedIndexChanged;
			this.txtTrieuChungBD._OnShowData += this.txtTrieuChungBD__OnShowData;
			this.txtDantoc._OnShowData += this.txtDantoc__OnShowData;
			this.txtNgheNghiep._OnShowData += this.txtNgheNghiep__OnShowData;
			this.cmdGetBV.Click += this.cmdGetBV_Click;
			this.cmdThemmoiDiachinh.Click += this.cmdThemmoiDiachinh_Click;
			this.chkLaysokham.CheckedChanged += this.chkLaysokham_CheckedChanged;
			this.dtNgayChuyen.TextChanged += this.dtNgayChuyen_TextChanged;
			this.dtNgayChuyen.ValueChanged += this.dtNgayChuyen_ValueChanged;
			this.txtGia._OnSelectionChanged += this.txtGia__OnSelectionChanged;
			this.txtKhoanoitru._OnEnterMe += this.txtKhoanoitru__OnEnterMe;
			this.txtRoom_code._OnEnterMe += this.txtRoom_code__OnEnterMe;
			this.grdBuong.SelectionChanged += this.grdBuong_SelectionChanged;
			this.grdBuong.KeyDown += this.grdBuong_KeyDown;
			this.grdGiuong.KeyDown += this.grdGiuong_KeyDown;
			this.grdGiuong.SelectionChanged += this.grdGiuong_SelectionChanged;
			this.grdGiuong.MouseDoubleClick += this.grdGiuong_MouseDoubleClick;
			this.txtBedCode._OnEnterMe += this.txtBedCode__OnEnterMe;
			this.cmdLaysoBANoitru.Click += this.cmdLaysoBANoitru_Click;
			this.ucBHYT1._OnFindPatientByMatheBHYT += this.ucBHYT1__OnFindPatientByMatheBHYT;
		}

		// Token: 0x0600135F RID: 4959 RVA: 0x0026BD2C File Offset: 0x00269F2C
		private void ucBHYT1__OnFindPatientByMatheBHYT(string matheBHYT)
		{
			this.FindPatientIDbyBhyt(matheBHYT);
		}

		// Token: 0x06001360 RID: 4960 RVA: 0x0026BD37 File Offset: 0x00269F37
		private void cmdLaysoBANoitru_Click(object sender, EventArgs e)
		{
			this.txtSoBenhAn.Text = THU_VIEN_CHUNG.LaySoBenhAn();
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x0026BD4C File Offset: 0x00269F4C
		private void grdGiuong_SelectionChanged(object sender, EventArgs e)
		{
			if (this.AllowGridSelecttionChanged && Utility.isValidGrid(this.grdGiuong))
			{
				this.ChonGiuong();
			}
		}

		// Token: 0x06001362 RID: 4962 RVA: 0x0026BD80 File Offset: 0x00269F80
		private void ChonGiuong()
		{
			string id = Utility.sDbnull(this.grdGiuong.GetValue(NoitruDmucGiuongbenh.Columns.IdGiuong), -1);
			this.txtBedCode.SetId(id);
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x0026BDB7 File Offset: 0x00269FB7
		private void txtBedCode__OnEnterMe()
		{
			Utility.GotoNewRowJanus(this.grdGiuong, NoitruDmucGiuongbenh.Columns.IdGiuong, Utility.sDbnull(this.txtBedCode.MyID, ""));
		}

		// Token: 0x06001364 RID: 4964 RVA: 0x0026BDE0 File Offset: 0x00269FE0
		private void txtRoom_code__OnEnterMe()
		{
			Utility.GotoNewRowJanus(this.grdBuong, NoitruDmucBuong.Columns.IdBuong, Utility.sDbnull(this.txtRoom_code.MyID, ""));
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x0026BE09 File Offset: 0x0026A009
		private void grdGiuong_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.grdGiuong_KeyDown(sender, new KeyEventArgs(Keys.Return));
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x0026BE1C File Offset: 0x0026A01C
		private void grdGiuong_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && Utility.isValidGrid(this.grdGiuong))
			{
				this.cmdSave_Click(this.cmdSave, new EventArgs());
			}
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x0026BE60 File Offset: 0x0026A060
		private void grdBuong_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.txtBedCode.Focus();
				this.txtRoom_code.Text = Utility.sDbnull(this.grdBuong.GetValue(NoitruDmucBuong.Columns.TenBuong));
			}
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x0026BEB0 File Offset: 0x0026A0B0
		private void grdBuong_SelectionChanged(object sender, EventArgs e)
		{
			if (this.AllowGridSelecttionChanged && Utility.isValidGrid(this.grdBuong))
			{
				this.ChonBuong();
			}
		}

		// Token: 0x06001369 RID: 4969 RVA: 0x0026BEE4 File Offset: 0x0026A0E4
		private void ChonBuong()
		{
			string text = Utility.sDbnull(this.grdBuong.GetValue(NoitruDmucBuong.Columns.IdBuong), -1);
			this.txtRoom_code.SetId(text);
			this.m_dtDatabed = THU_VIEN_CHUNG.NoitruTimkiemgiuongTheobuong(Utility.Int32Dbnull(this.txtKhoanoitru.MyID), Utility.Int32Dbnull(text));
			Utility.SetDataSourceForDataGridEx(this.grdGiuong, this.m_dtDatabed, true, true, "1=1", "isFull asc,dang_nam ASC,ten_giuong");
			string myCode = this.txtBedCode.MyCode;
			this.txtBedCode.Init(this.m_dtDatabed, new List<string>
			{
				NoitruDmucGiuongbenh.Columns.IdGiuong,
				NoitruDmucGiuongbenh.Columns.MaGiuong,
				NoitruDmucGiuongbenh.Columns.TenGiuong
			});
			this.txtBedCode.SetCode(myCode);
			if (this.grdGiuong.DataSource != null)
			{
				this.grdGiuong.MoveFirst();
			}
			if (this.txtBedCode.MyCode == "-1")
			{
				string id = Utility.sDbnull(this.grdGiuong.GetValue(NoitruDmucGiuongbenh.Columns.IdGiuong), -1);
				this.txtBedCode.SetId(id);
			}
		}

		// Token: 0x0600136A RID: 4970 RVA: 0x0026C01C File Offset: 0x0026A21C
		private void txtKhoanoitru__OnEnterMe()
		{
			this.m_dtDataRoom = THU_VIEN_CHUNG.NoitruTimkiembuongTheokhoa(Utility.Int32Dbnull(this.txtKhoanoitru.MyID));
			Utility.SetDataSourceForDataGridEx(this.grdBuong, this.m_dtDataRoom, true, true, "1=1", "sluong_giuong_trong desc,ten_buong");
			this.txtRoom_code.Init(this.m_dtDataRoom, new List<string>
			{
				NoitruDmucBuong.Columns.IdBuong,
				NoitruDmucBuong.Columns.MaBuong,
				NoitruDmucBuong.Columns.TenBuong
			});
			if (this.grdBuong.DataSource != null)
			{
				this.grdBuong.MoveFirst();
			}
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x0026C0C0 File Offset: 0x0026A2C0
		private void txtGia__OnSelectionChanged()
		{
			this.cboGia.Text = this.txtGia.MyText;
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x0026C0DC File Offset: 0x0026A2DC
		private void dtNgayChuyen_ValueChanged(object sender, EventArgs e)
		{
			this.txtGio.Text = Utility.sDbnull(this.dtNgayChuyen.Value.Hour);
			this.txtPhut.Text = Utility.sDbnull(this.dtNgayChuyen.Value.Minute);
		}

		// Token: 0x0600136D RID: 4973 RVA: 0x0026C13C File Offset: 0x0026A33C
		private void dtNgayChuyen_TextChanged(object sender, EventArgs e)
		{
			this.txtGio.Text = Utility.sDbnull(this.dtNgayChuyen.Value.Hour);
			this.txtPhut.Text = Utility.sDbnull(this.dtNgayChuyen.Value.Minute);
		}

		// Token: 0x0600136E RID: 4974 RVA: 0x0026C19C File Offset: 0x0026A39C
		private void chkLaysokham_CheckedChanged(object sender, EventArgs e)
		{
			this.txtSoKcb.Enabled = (this.chkLaysokham.Enabled && this.chkLaysokham.Checked);
		}

		// Token: 0x0600136F RID: 4975 RVA: 0x0026C1C8 File Offset: 0x0026A3C8
		private void cmdThemmoiDiachinh_Click(object sender, EventArgs e)
		{
			frm_themmoi_diachinh_new frm_themmoi_diachinh_new = new frm_themmoi_diachinh_new();
			frm_themmoi_diachinh_new.ShowDialog();
			if (frm_themmoi_diachinh_new.m_blnHasChanged)
			{
				this.AddAutoCompleteDiaChi();
			}
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x0026C1FC File Offset: 0x0026A3FC
		private void dtpBOD_TextChanged(object sender, EventArgs e)
		{
			if (PropertyLib._KCBProperties.Nhapngaythangnamsinh)
			{
				this.txtTuoi.Text = Utility.sDbnull(globalVariables.SysDate.Year - this.dtpBOD.Value.Year);
			}
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x0026C254 File Offset: 0x0026A454
		private void cmdGetBV_Click(object sender, EventArgs e)
		{
			frm_danhsachbenhvien frm_danhsachbenhvien = new frm_danhsachbenhvien();
			if (frm_danhsachbenhvien.ShowDialog() == DialogResult.OK)
			{
				this.txtNoichuyenden.SetId(frm_danhsachbenhvien.idBenhvien);
			}
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x0026C294 File Offset: 0x0026A494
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

		// Token: 0x06001373 RID: 4979 RVA: 0x0026C2F8 File Offset: 0x0026A4F8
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

		// Token: 0x06001374 RID: 4980 RVA: 0x0026C35C File Offset: 0x0026A55C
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

		// Token: 0x06001375 RID: 4981 RVA: 0x0026C3C0 File Offset: 0x0026A5C0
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

		// Token: 0x06001376 RID: 4982 RVA: 0x0026C448 File Offset: 0x0026A648
		private void chkChuyenVien_CheckedChanged(object sender, EventArgs e)
		{
			this.txtNoichuyenden.Enabled = this.chkChuyenVien.Checked;
			this.cmdGetBV.Enabled = this.chkChuyenVien.Checked;
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x0026C47C File Offset: 0x0026A67C
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._KCBProperties);
			frm_Properties.ShowDialog();
			this.CauHinhKCB();
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06001378 RID: 4984 RVA: 0x0026C4A4 File Offset: 0x0026A6A4
		// (set) Token: 0x06001379 RID: 4985 RVA: 0x0026C4BC File Offset: 0x0026A6BC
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

		// Token: 0x0600137A RID: 4986 RVA: 0x0026C4C6 File Offset: 0x0026A6C6
		private void txtTEN_BN_LostFocus(object sender, EventArgs e)
		{
			this.txtTEN_BN.Text = Utility.CapitalizeWords(this.txtTEN_BN.Text.Trim());
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x0026C4EC File Offset: 0x0026A6EC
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

		// Token: 0x0600137C RID: 4988 RVA: 0x0026C59C File Offset: 0x0026A79C
		private void FindPatientIDbyBhyt(string insuranceNum)
		{
			try
			{
				DataTable dataTable = SPs.KcbTimkiembenhnhantheomathebhyt(insuranceNum).GetDataSet().Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					if (dataTable.Rows.Count == 1)
					{
						this.AutoFindLastExamandFetchIntoControls(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan].ToString(), insuranceNum);
					}
					else
					{
						DataRow[] array = dataTable.Select(KcbLuotkham.Columns.MatheBhyt + "='" + insuranceNum + "'");
						if (array.Length == 1)
						{
							this.AutoFindLastExamandFetchIntoControls(array[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan].ToString(), insuranceNum);
						}
						else
						{
							frm_CHON_BENHNHAN frm_CHON_BENHNHAN = new frm_CHON_BENHNHAN();
							frm_CHON_BENHNHAN.temdt = dataTable;
							frm_CHON_BENHNHAN.ShowDialog();
							if (!frm_CHON_BENHNHAN.mv_bCancel)
							{
								this.AutoFindLastExamandFetchIntoControls(frm_CHON_BENHNHAN.Patient_ID, insuranceNum);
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

		// Token: 0x0600137D RID: 4989 RVA: 0x0026C6C4 File Offset: 0x0026A8C4
		private void FindPatientIDbyCMT(string CMT)
		{
			try
			{
				DataTable dataTable = SPs.KcbTimkiembenhnhantheosocmt(CMT).GetDataSet().Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					if (dataTable.Rows.Count == 1)
					{
						this.AutoFindLastExamandFetchIntoControls(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan].ToString(), string.Empty);
					}
					else
					{
						DataRow[] array = dataTable.Select(KcbDanhsachBenhnhan.Columns.Cmt + "='" + CMT + "'");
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
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("FindPatient().Exception-->" + ex.Message);
			}
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x0026C7FC File Offset: 0x0026A9FC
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

		// Token: 0x0600137F RID: 4991 RVA: 0x0026C86C File Offset: 0x0026AA6C
		private bool NotPayment(string patient_ID, ref string NgayKhamGanNhat)
		{
			bool result;
			try
			{
				DataTable dataTable = this._KCB_DANGKY.KcbLaythongtinBenhnhan(Utility.Int64Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan)));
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

		// Token: 0x06001380 RID: 4992 RVA: 0x0026C9A8 File Offset: 0x0026ABA8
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

		// Token: 0x06001381 RID: 4993 RVA: 0x0026CAE0 File Offset: 0x0026ACE0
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

		// Token: 0x06001382 RID: 4994 RVA: 0x0026CBEC File Offset: 0x0026ADEC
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
						this.m_enAction = action.Update;
						this.AllowTextChanged = false;
						this.LoadThongtinBenhnhan();
						this.CanhbaoInphoi();
						string text = globalVariables.SysDate.ToString("dd/MM/yyyy");
						if (globalVariables.SysDate.ToString("dd/MM/yyyy") == this.dtpInputDate.Value.ToString("dd/MM/yyyy"))
						{
							this.m_enAction = action.Update;
							Utility.ShowMsg("Bệnh nhân vừa được đăng ký ngày hôm nay nên hệ thống sẽ chuyển về chế độ Sửa thông tin. Nhấn OK để bắt đầu sửa");
							this.txtTEN_BN.Select();
						}
						else
						{
							this.m_enAction = action.Add;
							this.SinhMaLanKham();
							this.m_dataDataRegExam.Rows.Clear();
						}
						this.StatusControl();
						this.ModifyCommand();
					}
					else
					{
						Utility.ShowMsg("Bệnh nhân này chưa có lần khám nào-->Có thể bị lỗi dữ liệu. Đề nghị liên hệ với VMS để được giải đáp");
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

		// Token: 0x06001383 RID: 4995 RVA: 0x0026CEB0 File Offset: 0x0026B0B0
		private void frm_Taobenhnhancapcuu_Load(object sender, EventArgs e)
		{
			try
			{
				this.AllowTextChanged = false;
				this.b_HasLoaded = false;
				Utility.SetColor(this.lblDiachiBN, (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_BATNHAP_DIACHI_BENHNHAN", "1", false) == "1") ? this.lblHoten.ForeColor : this.lblNgheNghiep.ForeColor);
				this.chkLaysokham.Enabled = (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_BATBUOCLAY_SOKHAMCHUABENH", "0", false) == "0");
				this.txtSoKcb.Enabled = (this.chkLaysokham.Enabled && this.chkLaysokham.Checked);
				this.XoathongtinBHYT(true);
				this.AddAutoCompleteDiaChi();
				this.Get_DanhmucChung();
				this.AutocompleteBenhvien();
				this.txtKhoanoitru.Init(THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0), new List<string>
				{
					DmucKhoaphong.Columns.IdKhoaphong,
					DmucKhoaphong.Columns.MaKhoaphong,
					DmucKhoaphong.Columns.TenKhoaphong
				});
				DataTable dataTable = new dmucgiagiuong_busrule().dsGetList("-1").Tables[0];
				dataTable.DefaultView.Sort = NoitruGiabuonggiuong.Columns.SttHthi + "," + NoitruGiabuonggiuong.Columns.TenGia;
				this.txtGia.Init(dataTable, new List<string>
				{
					NoitruGiabuonggiuong.Columns.IdGia,
					NoitruGiabuonggiuong.Columns.MaGia,
					NoitruGiabuonggiuong.Columns.TenGia
				});
				this.cboGia.DataSource = dataTable;
				this.cboGia.DataMember = NoitruGiabuonggiuong.Columns.IdGia;
				this.cboGia.ValueMember = NoitruGiabuonggiuong.Columns.IdGia;
				this.cboGia.DisplayMember = NoitruGiabuonggiuong.Columns.TenGia;
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.MaDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "", false);
				this.objDoituongKCB = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(this._MaDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
				this.cboDoituongKCB.SelectedIndex = Utility.GetSelectedIndex(this.cboDoituongKCB, this._MaDoituongKcb);
				this.ChangeObjectRegion();
				if (this.m_enAction == action.Insert)
				{
					this.objLuotkham = null;
					if (PropertyLib._KCBProperties.SexInput)
					{
						this.cboPatientSex.SelectedIndex = -1;
					}
					this.SinhMaLanKham();
					this.txtSoBenhAn.Text = THU_VIEN_CHUNG.LaySoBenhAn();
					this.txtTEN_BN.Select();
				}
				else if (this.m_enAction == action.Update)
				{
					this.LoadThongtinBenhnhan();
					this.txtTEN_BN.Select();
				}
				else if (this.m_enAction == action.Add)
				{
					this.objLuotkham = null;
					string a = globalVariables.SysDate.ToString("dd/MM/yyyy");
					if (!this.NotPayment(this.txtMaBN.Text.Trim(), ref a))
					{
						this.SinhMaLanKham();
						this.LoadThongtinBenhnhan();
					}
					else if (a == "NOREG" || a == globalVariables.SysDate.ToString("dd/MM/yyyy"))
					{
						this.LoadThongtinBenhnhan();
						if (a == "NOREG")
						{
							if (globalVariables.SysDate.ToString("dd/MM/yyyy") == this.dtpInputDate.Value.ToString("dd/MM/yyyy"))
							{
								this.m_enAction = action.Update;
								Utility.ShowMsg("Bệnh nhân vừa được đăng ký ngày hôm nay nên hệ thống sẽ chuyển về chế độ Sửa thông tin. Nhấn OK để bắt đầu sửa");
								this.txtTEN_BN.Select();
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
							Utility.ShowMsg("Bệnh nhân vừa được đăng ký ngày hôm nay nên hệ thống sẽ chuyển về chế độ Sửa thông tin. Nhấn OK để bắt đầu sửa");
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
			catch
			{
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
				this.CanhbaoInphoi();
			}
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x0026D364 File Offset: 0x0026B564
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
			catch
			{
			}
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x0026D438 File Offset: 0x0026B638
		private void LoadThongtinBenhnhan()
		{
			this.PtramBhytCu = 0m;
			this.PtramBhytGocCu = 0m;
			this.AllowTextChanged = false;
			this._lstNoitruPhanbuonggiuong = new NoitruPhanbuonggiuongCollection();
			this._objBuonggiuong = null;
			this.objBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(this.txtMaBN.Text);
			if (this.objBenhnhan != null)
			{
				this.txtTEN_BN.Text = Utility.sDbnull(this.objBenhnhan.TenBenhnhan);
				this.txtNamSinh.Text = Utility.sDbnull(this.objBenhnhan.NamSinh);
				this.txtSoDT.Text = Utility.sDbnull(this.objBenhnhan.DienThoai);
				this.txtDiachi._Text = Utility.sDbnull(this.objBenhnhan.DiaChi);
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
				this.txtNgheNghiep._Text = Utility.sDbnull(this.objBenhnhan.NgheNghiep);
				this.cboPatientSex.SelectedIndex = Utility.GetSelectedIndex(this.cboPatientSex, Utility.sDbnull(this.objBenhnhan.IdGioitinh));
				if (Utility.Int32Dbnull(this.objBenhnhan.DanToc) > 0)
				{
					this.txtDantoc._Text = this.objBenhnhan.DanToc;
				}
				this.txtCMT.Text = Utility.sDbnull(this.objBenhnhan.Cmt);
				this.objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.txtMaLankham.Text).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtMaBN.Text, -1)).ExecuteSingle<KcbLuotkham>();
				if (this.objLuotkham != null)
				{
					this._lstNoitruPhanbuonggiuong = new Select().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.NoiTru).IsEqualTo(1).And(NoitruPhanbuonggiuong.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(NoitruPhanbuonggiuong.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).ExecuteAsCollection<NoitruPhanbuonggiuongCollection>();
					if (this._lstNoitruPhanbuonggiuong.Count > 0)
					{
						this._objBuonggiuong = this._lstNoitruPhanbuonggiuong[0];
					}
					this.ucTamung1.ChangePatients(this.objLuotkham, "LYDOTAMUNGCAPCUU");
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
					if (string.IsNullOrEmpty(Utility.sDbnull(this.objLuotkham.SoBenhAn, "")))
					{
						this.txtSoBenhAn.Text = THU_VIEN_CHUNG.LaySoBenhAn();
					}
					else
					{
						this.txtSoBenhAn.Text = Utility.sDbnull(this.objLuotkham.SoBenhAn, "");
					}
					this.m_strMaluotkham = this.objLuotkham.MaLuotkham;
					if (this._objBuonggiuong != null)
					{
						this.AllowGridSelecttionChanged = false;
						this.txtKhoanoitru.SetId(this._objBuonggiuong.IdKhoanoitru);
						this.txtKhoanoitru__OnEnterMe();
						this.txtGia.SetId(this._objBuonggiuong.IdGia);
						this.txtRoom_code.SetId(this._objBuonggiuong.IdBuong);
						this.txtRoom_code__OnEnterMe();
						this.ChonBuong();
						this.txtBedCode.SetId(this._objBuonggiuong.IdGiuong);
						this.txtBedCode__OnEnterMe();
						this.AllowGridSelecttionChanged = true;
						this.dtNgayChuyen.Value = Convert.ToDateTime(this._objBuonggiuong.NgayVaokhoa);
						this.txtGio.Text = Utility.sDbnull(this.dtNgayChuyen.Value.Hour);
						this.txtPhut.Text = Utility.sDbnull(this.dtNgayChuyen.Value.Minute);
					}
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
						this.txtTrieuChungBD._Text = Utility.sDbnull(this.objLuotkham.TrieuChung);
						this.ucBHYT1.SetValues(this.chkChuyenVien.Checked, this.objDoituongKCB, this.objLuotkham);
					}
					else
					{
						this.XoathongtinBHYT(true);
					}
				}
			}
			this.chkChuyenVien_CheckedChanged(this.chkChuyenVien, new EventArgs());
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x0026DB8C File Offset: 0x0026BD8C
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

		// Token: 0x06001387 RID: 4999 RVA: 0x0026DBCD File Offset: 0x0026BDCD
		private void Get_DanhmucChung()
		{
			this.AutoCompleteDmucChung();
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x0026DBD8 File Offset: 0x0026BDD8
		private void AddAutoCompleteDiaChi()
		{
			this.ucBHYT1.DoAutoComplete();
			this.txtDiachi.dtData = globalVariables.dtAutocompleteAddress.Copy();
			this.txtDiachi.AutoCompleteList = globalVariables.LstAutocompleteAddressSource;
			this.txtDiachi.CaseSensitive = false;
			this.txtDiachi.MinTypedCharacters = 1;
		}

		// Token: 0x06001389 RID: 5001 RVA: 0x0026DC32 File Offset: 0x0026BE32
		private void AutoCompleteDmucChung()
		{
			this.txtDantoc.Init();
			this.txtNgheNghiep.Init();
			this.txtTrieuChungBD.Init();
			this.txtSoKcb.Init();
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x0026DC68 File Offset: 0x0026BE68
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

		// Token: 0x0600138B RID: 5003 RVA: 0x0026DD10 File Offset: 0x0026BF10
		private void pnlBHYT_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600138C RID: 5004 RVA: 0x0026DD14 File Offset: 0x0026BF14
		private void txtNamSinh_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (!PropertyLib._KCBProperties.Nhapngaythangnamsinh)
				{
					if (this.txtNamSinh.Text.Length >= 4)
					{
						if (!string.IsNullOrEmpty(this.txtNamSinh.Text))
						{
							this.txtTuoi.Text = Utility.sDbnull(globalVariables.SysDate.Year - Utility.Int32Dbnull(this.txtNamSinh.Text, 0));
						}
						else
						{
							this.txtTuoi.Clear();
						}
						if (this.txtNamSinh.Focused)
						{
							this.txtTuoi.Focus();
							this.txtTuoi.SelectAll();
						}
						this.StatusControl();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600138D RID: 5005 RVA: 0x0026DE04 File Offset: 0x0026C004
		private void txtTuoi_LostFocus(object sender, EventArgs e)
		{
		}

		// Token: 0x0600138E RID: 5006 RVA: 0x0026DE08 File Offset: 0x0026C008
		private void txtTuoi_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (!string.IsNullOrEmpty(this.txtTuoi.Text))
				{
					if (!PropertyLib._KCBProperties.Nhapngaythangnamsinh)
					{
						this.txtNamSinh.Text = Utility.sDbnull(globalVariables.SysDate.Year - Utility.Int32Dbnull(this.txtTuoi.Text, 0));
					}
					else
					{
						this.dtpBOD.Value = new DateTime(Utility.Int32Dbnull(globalVariables.SysDate.Year - Utility.Int32Dbnull(this.txtTuoi.Text, 0)), this.dtpBOD.Value.Month, this.dtpBOD.Value.Day);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x0026DF08 File Offset: 0x0026C108
		private void SinhMaLanKham()
		{
			this.txtSolankham.Text = string.Empty;
			if (this.m_enAction == action.Insert)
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

		// Token: 0x06001390 RID: 5008 RVA: 0x0026DFDC File Offset: 0x0026C1DC
		private void LaySoThuTuDoiTuong()
		{
			this.txtSolankham.Text = THU_VIEN_CHUNG.LaySTTKhamTheoDoituong(this._IdDoituongKcb).ToString();
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x0026E00C File Offset: 0x0026C20C
		private void txtMaQuan_TextChanged(object sender, EventArgs e)
		{
			try
			{
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001392 RID: 5010 RVA: 0x0026E034 File Offset: 0x0026C234
		private void ClearControl()
		{
			Utility.SetMsg(this.lblMsg, "", false);
			this.tabControl1.SelectedTab = this.tabControl1.TabPages[0];
			this._objBuonggiuong = null;
			this.objLuotkham = null;
			this._lstNoitruPhanbuonggiuong = new NoitruPhanbuonggiuongCollection();
			this.m_blnHasJustInsert = false;
			this.txtSolankham.Text = "1";
			this.txtTEN_BN.Clear();
			this.txtNamSinh.Clear();
			this.dtpBOD.Value = globalVariables.SysDate;
			this.txtTuoi.Clear();
			this.txtCMT.Clear();
			this.txtNgheNghiep.Clear();
			this.txtDiachi.Clear();
			this.txtDantoc.Clear();
			this.txtTrieuChungBD.Clear();
			this.txtSoDT.Clear();
			this.chkChuyenVien.Checked = false;
			this.txtNoichuyenden.SetCode("-1");
			this.txtKhoanoitru.SetCode("-1");
			this.txtGia.SetCode("-1");
			this.txtRoom_code.SetCode("-1");
			this.txtBedCode.SetCode("-1");
			if (this.m_dtDataRoom != null)
			{
				this.m_dtDataRoom.Clear();
			}
			if (this.m_dtDatabed != null)
			{
				this.m_dtDatabed.Clear();
			}
			if (THU_VIEN_CHUNG.IsNgoaiGio())
			{
				this.Text = "Bệnh nhân đang khám dịch vụ ngoài giờ";
			}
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
				this.m_enAction = action.Insert;
				if (PropertyLib._KCBProperties.SexInput)
				{
					this.cboPatientSex.SelectedIndex = -1;
				}
				this.SinhMaLanKham();
				this.txtSoBenhAn.Text = THU_VIEN_CHUNG.LaySoBenhAn();
				this.m_dataDataRegExam.Clear();
				this.ucBHYT1.ResetMe(this.objDoituongKCB);
				if (!this.ucBHYT1.IsBHYT)
				{
					this.PtramBhytCu = this.objDoituongKCB.PhantramTraituyen.Value;
					this.PtramBhytGocCu = this.PtramBhytCu;
					this.txtTEN_BN.Focus();
				}
				if (this.m_enAction == action.Insert)
				{
					this.dtpInputDate.Value = globalVariables.SysDate;
					this.dtCreateDate.Value = globalVariables.SysDate;
				}
				this.SetActionStatus();
			}
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x0026E388 File Offset: 0x0026C588
		private void cmdThemMoiBN_Click(object sender, EventArgs e)
		{
			new Update(KcbDmucLuotkham.Schema).Set(KcbDmucLuotkham.Columns.TrangThai).EqualTo(0).Set(KcbDmucLuotkham.Columns.UsedBy).EqualTo(DBNull.Value).Set(KcbDmucLuotkham.Columns.StartTime).EqualTo(DBNull.Value).Set(KcbDmucLuotkham.Columns.EndTime).EqualTo(null).Where(KcbDmucLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.Int32Dbnull(this.m_strMaluotkham, "-1")).And(KcbDmucLuotkham.Columns.TrangThai).IsEqualTo(1).And(KcbDmucLuotkham.Columns.UsedBy).IsEqualTo(globalVariables.UserName).And(KcbDmucLuotkham.Columns.Nam).IsEqualTo(globalVariables.SysDate.Year).Execute();
			this.ClearControl();
		}

		// Token: 0x06001394 RID: 5012 RVA: 0x0026E465 File Offset: 0x0026C665
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x0026E470 File Offset: 0x0026C670
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.isExceedData())
				{
					Utility.ShowMsg("Phiên bản Demo chỉ cho phép bạn tiếp đón tối đa 1500 lượt khám. Mời bạn liên hệ để được trợ giúp");
				}
				else
				{
					this.cmdSave.Enabled = false;
					this.PerformAction();
					this.cmdSave.Enabled = true;
				}
			}
			catch (Exception ex)
			{
				this.log.Trace("Lỗi:" + ex.Message);
			}
			finally
			{
				this.cmdSave.Enabled = true;
			}
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x0026E510 File Offset: 0x0026C710
		private bool isExceedData()
		{
			bool result;
			try
			{
				if (PropertyLib._ConfigProperties.HIS_AppMode != AppEnum.AppMode.License)
				{
					KcbLuotkhamCollection kcbLuotkhamCollection = new Select().From(KcbLuotkham.Schema).ExecuteAsCollection<KcbLuotkhamCollection>();
					result = (kcbLuotkhamCollection.Count >= 1500);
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

		// Token: 0x06001397 RID: 5015 RVA: 0x0026E584 File Offset: 0x0026C784
		private void StatusControl()
		{
			if (THU_VIEN_CHUNG.IsNgoaiGio())
			{
				this.Text = "Bệnh nhân đang khám dịch vụ ngoài giờ";
			}
		}

		// Token: 0x06001398 RID: 5016 RVA: 0x0026E5AC File Offset: 0x0026C7AC
		private bool IsValidData()
		{
			if (this.m_enAction == action.Insert && this.dtCreateDate.Value.ToString("dd/MM/yyyy") != globalVariables.SysDate.ToString("dd/MM/yyyy"))
			{
				if (!Utility.AcceptQuestion("Ngày tiếp đón khác ngày hiện tại. Bạn có chắc chắn hay không?", "Cảnh báo", true))
				{
					this.dtCreateDate.Focus();
					return false;
				}
			}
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
			bool result;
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
				if (this.txtKhoanoitru.MyCode == "-1")
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần chọn khoa nội trú nhập viện", true);
					this.txtKhoanoitru.Focus();
					result = false;
				}
				else if (this.txtRoom_code.MyCode != "-1" && this.txtBedCode.MyCode != "-1" && this.txtGia.MyCode == "-1")
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần chọn giá buồng giường", true);
					this.txtGia.Focus();
					result = false;
				}
				else
				{
					if (this.txtRoom_code.MyCode == "-1" || this.txtBedCode.MyCode == "-1")
					{
						if (!Utility.AcceptQuestion("Chú ý: Bạn chưa phân buồng giường cho Bệnh nhân. Nhấn No để quay lại phân buồng giường, nhấn YES để tiếp tục lưu Bệnh nhân mà không có thông tin Buồng giường", "Cảnh báo chưa phân buồng giường cho BN cấp cứu", true))
						{
							if (this.txtRoom_code.MyCode == "-1")
							{
								this.txtRoom_code.Focus();
							}
							else if (this.txtBedCode.MyCode == "-1")
							{
								this.txtBedCode.Focus();
							}
							return false;
						}
					}
					result = this.isValidIdentifyNum();
				}
			}
			return result;
		}

		// Token: 0x06001399 RID: 5017 RVA: 0x0026EA91 File Offset: 0x0026CC91
		private void ModifyCommand()
		{
			this.cmdSave.Enabled = (Utility.DoTrim(this.txtTEN_BN.Text).Length > 0);
		}

		// Token: 0x0600139A RID: 5018 RVA: 0x0026EAB8 File Offset: 0x0026CCB8
		private void PerformAction()
		{
			if (this.IsValidData())
			{
				action enAction = this.m_enAction;
				switch (enAction)
				{
				case action.Insert:
					this.InsertPatient();
					break;
				case action.Update:
					if (!this.IsValid4Update())
					{
						return;
					}
					this.CapnhatthongtinBenhnhan();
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
		}

		// Token: 0x0600139B RID: 5019 RVA: 0x0026EB1C File Offset: 0x0026CD1C
		private bool IsValid4Update()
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
						if (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) != Utility.DecimaltoDbnull(this.ucBHYT1.txtPtramBHYT.Text))
						{
							KcbThanhtoanCollection kcbThanhtoanCollection = new Select().From(KcbThanhtoan.Schema).Where(KcbThanhtoan.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(KcbThanhtoan.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(KcbThanhtoan.Columns.PtramBhyt).IsEqualTo(Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0)).ExecuteAsCollection<KcbThanhtoanCollection>();
							if (kcbThanhtoanCollection.Count > 0)
							{
								Utility.ShowMsg(string.Format("Bệnh nhân này đã thanh toán với mức BHYT {0}. Do đó hệ thống không cho phép bạn thay đổi phần trăm BHYT.\nMuốn thay đổi đề nghị bạn hủy hết các thanh toán", Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0).ToString()));
								return false;
							}
						}
						if (this._lstNoitruPhanbuonggiuong != null && this._lstNoitruPhanbuonggiuong.Count > 1)
						{
							Utility.SetMsg(this.lblMsg, "Bệnh nhân đã chuyển khoa hoặc chuyển giường nên bạn không thể thay đổi thông tin Khoa - Buồng - Giường nội trú", true);
							result = false;
						}
						else
						{
							if (this.objLuotkham.SoBenhAn != this.txtSoBenhAn.Text)
							{
								if (!Utility.AcceptQuestion(string.Format("Số bệnh án nội trú cũ {0} khác với số BA nội trú mới bạn vừa thay đổi. Bạn có chắc chắn lấy số BA mới này để cập nhật cho Bệnh nhân hay không?\nNhấn Yes để đồng ý. Nhấn No để lưu Bệnh nhân với số Bệnh án cũ", this.objLuotkham.SoBenhAn), "Cảnh báo thay đổi số Bệnh án nội trú", true))
								{
									this.txtSoBenhAn.Text = this.objLuotkham.SoBenhAn;
								}
							}
							result = true;
						}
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

		// Token: 0x0600139C RID: 5020 RVA: 0x0026EDC8 File Offset: 0x0026CFC8
		private void txtTuoi_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Tab)
			{
				this.cboPatientSex.Focus();
			}
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x0026EDF4 File Offset: 0x0026CFF4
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
				if (this.objDoituongKCB.IdLoaidoituongKcb != 0)
				{
					this.XoathongtinBHYT(PropertyLib._KCBProperties.XoaBHYT);
					this.txtTEN_BN.Focus();
				}
			}
		}

		// Token: 0x0600139E RID: 5022 RVA: 0x0026EEBC File Offset: 0x0026D0BC
		private void frm_Taobenhnhancapcuu_KeyDown(object sender, KeyEventArgs e)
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
				else if (base.ActiveControl != null && base.ActiveControl.Name == this.txtSoDT.Name && Utility.DoTrim(this.txtSoDT.Text) != "")
				{
					frm_DSACH_BN_TKIEM frm_DSACH_BN_TKIEM = new frm_DSACH_BN_TKIEM("ALL");
					frm_DSACH_BN_TKIEM.AutoSearch = true;
					frm_DSACH_BN_TKIEM.FillAndSearchData(false, "", "", "", "", Utility.DoTrim(this.txtSoDT.Text), "-1");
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
				this.txtDiachi._Text = this.ucBHYT1.txtDiachi_bhyt.Text;
				this.AllowTextChanged = true;
			}
			else
			{
				string a = globalVariables.SysDate.ToString("dd/MM/yyyy");
				if (e.Control && e.KeyCode == Keys.K)
				{
					if (!this.NotPayment(this.txtMaBN.Text.Trim(), ref a))
					{
						this.m_enAction = action.Add;
						this.SinhMaLanKham();
						this.txtKhoanoitru.Focus();
					}
					else if (a == globalVariables.SysDate.ToString("dd/MM/yyyy"))
					{
						Utility.ShowMsg("Bệnh nhân đang có lần khám chưa được thanh toán. Cần thanh toán hết các lần đến khám bệnh của Bệnh nhân trước khi thêm lần khám mới.Nhấn OK để hệ thống quay về trạng thái sửa thông tin BN");
						this.m_enAction = action.Update;
						this.AllowTextChanged = false;
						this.LoadThongtinBenhnhan();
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
						if (e.KeyCode == Keys.Escape && base.ActiveControl != null && (base.ActiveControl.GetType() != this.txtDantoc.GetType() || base.ActiveControl.GetType() != this.txtGia.GetType()))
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
						if (base.ActiveControl != null && base.ActiveControl.Name != this.ucTamung1.Name && e.KeyCode == Keys.Return)
						{
							SendKeys.Send("{TAB}");
						}
					}
				}
			}
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x0026F4E2 File Offset: 0x0026D6E2
		private void cboThanhPho_SelectedIndexChanged_1(object sender, EventArgs e)
		{
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x0026F4E8 File Offset: 0x0026D6E8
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

		// Token: 0x060013A1 RID: 5025 RVA: 0x0026F534 File Offset: 0x0026D734
		private void txtNamSinh_LostFocus(object sender, EventArgs e)
		{
			if (!PropertyLib._KCBProperties.Nhapngaythangnamsinh)
			{
				if (!string.IsNullOrEmpty(this.txtNamSinh.Text))
				{
					if (this.txtNamSinh.Text.Length < 4)
					{
						Utility.ShowMsg("Năm sinh của bệnh nhân phải là 4 số", "Thông báo", MessageBoxIcon.Asterisk);
						this.txtNamSinh.Focus();
						this.txtNamSinh.SelectAll();
					}
				}
			}
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x0026F5B1 File Offset: 0x0026D7B1
		private void txtTuoi_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x0026F5B4 File Offset: 0x0026D7B4
		private void txtMaQuyenloi_BHYT_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060013A4 RID: 5028 RVA: 0x0026F5B7 File Offset: 0x0026D7B7
		private void lnkCungDC_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			this.AllowTextChanged = false;
			this.txtDiachi._Text = this.ucBHYT1.txtDiachi_bhyt.Text;
			this.AllowTextChanged = true;
		}

		// Token: 0x060013A5 RID: 5029 RVA: 0x0026F5E4 File Offset: 0x0026D7E4
		private void txtCMT_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Control && e.KeyCode == Keys.Return && this.txtCMT.Text.Trim() != "")
			{
				this.FindPatientIDbyCMT(this.txtCMT.Text.Trim());
			}
		}

		// Token: 0x060013A6 RID: 5030 RVA: 0x0026F644 File Offset: 0x0026D844
		private void txtKieuKham_Enter(object sender, EventArgs e)
		{
			if (THU_VIEN_CHUNG.IsNgoaiGio())
			{
				this.Text = "Bệnh nhân đang khám dịch vụ ngoài giờ";
			}
		}

		// Token: 0x060013A7 RID: 5031 RVA: 0x0026F66C File Offset: 0x0026D86C
		private void txtPhongkham_Enter(object sender, EventArgs e)
		{
			if (THU_VIEN_CHUNG.IsNgoaiGio())
			{
				this.Text = "Bệnh nhân đang khám dịch vụ ngoài giờ";
			}
		}

		// Token: 0x060013A8 RID: 5032 RVA: 0x0026F694 File Offset: 0x0026D894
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

		// Token: 0x060013A9 RID: 5033 RVA: 0x0026F71C File Offset: 0x0026D91C
		private void frm_Taobenhnhancapcuu_FormClosing(object sender, FormClosingEventArgs e)
		{
			try
			{
				Utility.FreeLockObject(this.m_strMaluotkham);
				new Update(KcbDmucLuotkham.Schema).Set(KcbDmucLuotkham.Columns.TrangThai).EqualTo(0).Set(KcbDmucLuotkham.Columns.UsedBy).EqualTo(DBNull.Value).Set(KcbDmucLuotkham.Columns.StartTime).EqualTo(DBNull.Value).Set(KcbDmucLuotkham.Columns.EndTime).EqualTo(null).Where(KcbDmucLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.Int32Dbnull(this.m_strMaluotkham, "-1")).And(KcbDmucLuotkham.Columns.TrangThai).IsEqualTo(1).And(KcbDmucLuotkham.Columns.UsedBy).IsEqualTo(globalVariables.UserName).And(KcbDmucLuotkham.Columns.Nam).IsEqualTo(globalVariables.SysDate.Year).Execute();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060013AA RID: 5034 RVA: 0x0026F818 File Offset: 0x0026DA18
		private void SetActionStatus()
		{
			this.Text = ((this.m_enAction == action.Insert) ? "BỆNH NHÂN MỚI" : ((this.m_enAction == action.Add) ? "THÊM LẦN KHÁM" : "CẬP NHẬT"));
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x0026F848 File Offset: 0x0026DA48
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

		// Token: 0x060013AC RID: 5036 RVA: 0x0026F8DC File Offset: 0x0026DADC
		private void txtSoDT_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.txtKhoanoitru.Focus();
			}
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x0026F908 File Offset: 0x0026DB08
		private void ThemMoiLanKhamVaoLuoi()
		{
			try
			{
				DataRow dataRow = this.m_dtPatient.NewRow();
				dataRow[KcbDanhsachBenhnhan.Columns.IdBenhnhan] = this.objBenhnhan.IdBenhnhan;
				dataRow[KcbDanhsachBenhnhan.Columns.TenBenhnhan] = this.objBenhnhan.TenBenhnhan;
				dataRow[KcbDanhsachBenhnhan.Columns.GioiTinh] = this.objBenhnhan.GioiTinh;
				dataRow[KcbDanhsachBenhnhan.Columns.IdGioitinh] = this.objBenhnhan.IdGioitinh;
				dataRow[KcbDanhsachBenhnhan.Columns.NamSinh] = this.objBenhnhan.NamSinh;
				dataRow[KcbLuotkham.Columns.MatheBhyt] = this.objLuotkham.MatheBhyt;
				dataRow[KcbDanhsachBenhnhan.Columns.DiaChi] = this.objLuotkham.DiaChi;
				dataRow["SO_HSBA"] = this.objLuotkham.MaLuotkham;
				dataRow["Tuoi"] = Utility.Int32Dbnull(this.txtTuoi.Text, 0);
				dataRow[KcbLuotkham.Columns.NgayTiepdon] = this.dtCreateDate.Value;
				dataRow[KcbLuotkham.Columns.NgayRavien] = null;
				dataRow[KcbLuotkham.Columns.NgayNhapvien] = new DateTime(this.dtNgayChuyen.Value.Year, this.dtNgayChuyen.Value.Month, this.dtNgayChuyen.Value.Day, Utility.Int32Dbnull(this.txtGio.Text), Utility.Int32Dbnull(this.txtPhut.Text), 0);
				dataRow[KcbLuotkham.Columns.IdKhoanoitru] = this.objLuotkham.IdKhoanoitru;
				dataRow[KcbLuotkham.Columns.IdDoituongKcb] = this.objLuotkham.IdDoituongKcb;
				dataRow[KcbLuotkham.Columns.MaLuotkham] = this.objLuotkham.MaLuotkham;
				dataRow[KcbLuotkham.Columns.MaDoituongKcb] = this.objLuotkham.MaDoituongKcb;
				dataRow["Id"] = ((this._objBuonggiuong != null) ? this._objBuonggiuong.Id : -1L);
				dataRow[KcbLuotkham.Columns.TrangthaiNoitru] = 1;
				dataRow[KcbLuotkham.Columns.TthaiThopNoitru] = 0;
				dataRow[KcbLuotkham.Columns.TrangthaiCapcuu] = 1;
				dataRow[KcbLuotkham.Columns.IdBuong] = ((this._objBuonggiuong != null) ? this._objBuonggiuong.IdBuong : new short?(-1));
				dataRow[KcbLuotkham.Columns.IdGiuong] = ((this._objBuonggiuong != null) ? this._objBuonggiuong.IdGiuong : new short?(-1));
				dataRow["ten_doituong_kcb"] = ((this.objDoituongKCB != null) ? this.objDoituongKCB.TenDoituongKcb : "");
				dataRow["ten_trangthai_kcb"] = "Nội trú";
				dataRow["ten_buong"] = Utility.GetValueFromGridColumn(this.grdBuong, NoitruDmucBuong.Columns.TenBuong);
				dataRow["ten_giuong"] = Utility.GetValueFromGridColumn(this.grdGiuong, NoitruDmucGiuongbenh.Columns.TenGiuong);
				dataRow["ten_khoanoitru"] = this.txtKhoanoitru.Text;
				dataRow["songay"] = 0;
				dataRow["id_chuyen"] = -1;
				this.m_dtPatient.Rows.InsertAt(dataRow, 0);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x0026FCE0 File Offset: 0x0026DEE0
		private void UpdateBNVaoTrenLuoi()
		{
			try
			{
				EnumerableRowCollection<DataRow> source = from bn in this.m_dtPatient.AsEnumerable()
				where Utility.sDbnull(bn[KcbLuotkham.Columns.MaLuotkham]) == this.txtMaLankham.Text
				select bn;
				if (source.Count<DataRow>() > 0)
				{
					DataRow dataRow = source.FirstOrDefault<DataRow>();
					dataRow[KcbDanhsachBenhnhan.Columns.IdBenhnhan] = this.objBenhnhan.IdBenhnhan;
					dataRow[KcbDanhsachBenhnhan.Columns.TenBenhnhan] = this.objBenhnhan.TenBenhnhan;
					dataRow[KcbDanhsachBenhnhan.Columns.GioiTinh] = this.objBenhnhan.GioiTinh;
					dataRow[KcbDanhsachBenhnhan.Columns.IdGioitinh] = this.objBenhnhan.IdGioitinh;
					dataRow[KcbDanhsachBenhnhan.Columns.NamSinh] = this.objBenhnhan.NamSinh;
					dataRow[KcbLuotkham.Columns.MatheBhyt] = this.objLuotkham.MatheBhyt;
					dataRow[KcbDanhsachBenhnhan.Columns.DiaChi] = this.objLuotkham.DiaChi;
					dataRow["SO_HSBA"] = this.objLuotkham.MaLuotkham;
					dataRow["Tuoi"] = Utility.Int32Dbnull(this.txtTuoi.Text, 0);
					dataRow[KcbLuotkham.Columns.NgayTiepdon] = this.dtCreateDate.Value;
					dataRow[KcbLuotkham.Columns.NgayRavien] = null;
					dataRow[KcbLuotkham.Columns.NgayNhapvien] = new DateTime(this.dtNgayChuyen.Value.Year, this.dtNgayChuyen.Value.Month, this.dtNgayChuyen.Value.Day, Utility.Int32Dbnull(this.txtGio.Text), Utility.Int32Dbnull(this.txtPhut.Text), 0);
					dataRow[KcbLuotkham.Columns.IdKhoanoitru] = this.objLuotkham.IdKhoanoitru;
					dataRow[KcbLuotkham.Columns.IdDoituongKcb] = this.objLuotkham.IdDoituongKcb;
					dataRow[KcbLuotkham.Columns.MaLuotkham] = this.objLuotkham.MaLuotkham;
					dataRow[KcbLuotkham.Columns.MaDoituongKcb] = this.objLuotkham.MaDoituongKcb;
					dataRow["Id"] = ((this._objBuonggiuong != null) ? this._objBuonggiuong.Id : -1L);
					dataRow[KcbLuotkham.Columns.TrangthaiNoitru] = 1;
					dataRow[KcbLuotkham.Columns.TthaiThopNoitru] = 0;
					dataRow[KcbLuotkham.Columns.TrangthaiCapcuu] = 1;
					dataRow[KcbLuotkham.Columns.IdBuong] = ((this._objBuonggiuong != null) ? this._objBuonggiuong.IdBuong : new short?(-1));
					dataRow[KcbLuotkham.Columns.IdGiuong] = ((this._objBuonggiuong != null) ? this._objBuonggiuong.IdGiuong : new short?(-1));
					dataRow["ten_doituong_kcb"] = ((this.objDoituongKCB != null) ? this.objDoituongKCB.TenDoituongKcb : "");
					dataRow["ten_trangthai_kcb"] = "Nội trú";
					dataRow["ten_buong"] = Utility.GetValueFromGridColumn(this.grdBuong, NoitruDmucBuong.Columns.TenBuong);
					dataRow["ten_giuong"] = Utility.GetValueFromGridColumn(this.grdGiuong, NoitruDmucGiuongbenh.Columns.TenGiuong);
					dataRow["ten_khoanoitru"] = this.txtKhoanoitru.Text;
					dataRow["songay"] = 0;
					dataRow["id_chuyen"] = -1;
					this.m_dtPatient.AcceptChanges();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x002700B8 File Offset: 0x0026E2B8
		private void ThemLanKham()
		{
			DateTime ngaychuyenkhoa = new DateTime(this.dtNgayChuyen.Value.Year, this.dtNgayChuyen.Value.Month, this.dtNgayChuyen.Value.Day, Utility.Int32Dbnull(this.txtGio.Text), Utility.Int32Dbnull(this.txtPhut.Text), 0);
			this.objBenhnhan = this.TaoBenhNhan();
			this.objLuotkham = this.TaoLuotkham();
			this._objBuonggiuong = this.TaodulieuBuonggiuong();
			KcbDangkySokham objSoKCB = this.TaosoKCB();
			string text = "";
			this.errorProvider1.Clear();
			ActionResult actionResult = this._KCB_DANGKY.ThemmoiLuotkhamCapcuu(this.myTrace, this.objBenhnhan, this.objLuotkham, objSoKCB, this._objBuonggiuong, ngaychuyenkhoa, ref text);
			if (text.Trim() != "")
			{
				this.errorProvider1.SetError(this.txtSoKcb, text);
			}
			ActionResult actionResult2 = actionResult;
			if (actionResult2 != ActionResult.Error)
			{
				if (actionResult2 == ActionResult.Success)
				{
					if (this.objLuotkham.SoBenhAn != null && this.objLuotkham.SoBenhAn != this.txtSoBenhAn.Text)
					{
						Utility.ShowMsg(string.Format("Chú ý: Số bệnh án nội trú {0} đã được Bệnh nhân khác sử dụng nên số bệnh án nội trú mới của Bệnh nhân là {1}", this.txtSoBenhAn.Text, this.objLuotkham.SoBenhAn));
					}
					this.txtSoBenhAn.Text = this.objLuotkham.SoBenhAn;
					this.PtramBhytCu = Utility.DecimaltoDbnull(this.ucBHYT1.txtPtramBHYT.Text, 0);
					this.PtramBhytGocCu = Utility.DecimaltoDbnull(this.ucBHYT1.txtptramDauthe.Text, 0);
					this.txtMaLankham.Text = Utility.sDbnull(this.objLuotkham.MaLuotkham);
					this.txtMaBN.Text = Utility.sDbnull(this.objLuotkham.IdBenhnhan);
					this.m_blnHasJustInsert = true;
					this.m_enAction = action.Update;
					Utility.SetMsg(this.lblMsg, "Bạn thêm mới lần khám bệnh nhân thành công", false);
					this.ThemMoiLanKhamVaoLuoi();
					if (this._OnActionSuccess != null)
					{
						this._OnActionSuccess();
					}
					Utility.GotoNewRowJanus(this.grdList, KcbLuotkham.Columns.MaLuotkham, this.txtMaLankham.Text);
					if (this.chkTudongthemmoi.Checked)
					{
						this.cmdThemMoiBN_Click(this.cmdThemMoiBN, new EventArgs());
					}
					else
					{
						this.ucTamung1.ChangePatients(this.objLuotkham, "LYDOTAMUNGCAPCUU");
						this.tabControl1.SelectedTab = this.tabControl1.TabPages[1];
						this.ucTamung1.Themmoi();
					}
					this.m_blnCancel = false;
				}
			}
			else
			{
				Utility.SetMsg(this.lblMsg, "Lỗi trong quá trình thêm lần khám !", true);
				this.cmdSave.Focus();
			}
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x002703BC File Offset: 0x0026E5BC
		private KcbDangkySokham TaosoKCB()
		{
			KcbDangkySokham kcbDangkySokham = null;
			KcbDangkySokham result;
			if (this.objDoituongKCB == null)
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
						if (this.objDoituongKCB != null)
						{
							kcbDangkySokham.IdLoaidoituongkcb = this.objDoituongKCB.IdLoaidoituongKcb;
							kcbDangkySokham.MaDoituongkcb = this.objDoituongKCB.MaDoituongKcb;
							kcbDangkySokham.IdDoituongkcb = this.objDoituongKCB.IdDoituongKcb;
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

		// Token: 0x060013B1 RID: 5041 RVA: 0x00270590 File Offset: 0x0026E790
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
					if (this.m_enAction == action.Insert)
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

		// Token: 0x060013B2 RID: 5042 RVA: 0x002706FC File Offset: 0x0026E8FC
		private void InsertPatient()
		{
			DateTime ngaychuyenkhoa = new DateTime(this.dtNgayChuyen.Value.Year, this.dtNgayChuyen.Value.Month, this.dtNgayChuyen.Value.Day, Utility.Int32Dbnull(this.txtGio.Text), Utility.Int32Dbnull(this.txtPhut.Text), 0);
			this.objBenhnhan = this.TaoBenhNhan();
			this.objLuotkham = this.TaoLuotkham();
			this._objBuonggiuong = this.TaodulieuBuonggiuong();
			KcbDangkySokham objSoKcb = this.TaosoKCB();
			string text = "";
			this.errorProvider1.Clear();
			ActionResult actionResult = this._KCB_DANGKY.ThemmoiBenhnhanCapcuu(this.myTrace, this.objBenhnhan, this.objLuotkham, objSoKcb, this._objBuonggiuong, ngaychuyenkhoa, ref text);
			if (text.Trim() != "")
			{
				this.errorProvider1.SetError(this.txtSoKcb, text);
			}
			ActionResult actionResult2 = actionResult;
			if (actionResult2 != ActionResult.Error)
			{
				if (actionResult2 == ActionResult.Success)
				{
					if (this.objLuotkham.SoBenhAn != null && this.objLuotkham.SoBenhAn != this.txtSoBenhAn.Text)
					{
						Utility.ShowMsg(string.Format("Chú ý: Số bệnh án nội trú {0} đã được Bệnh nhân khác sử dụng nên số bệnh án nội trú mới của Bệnh nhân là {1}", this.txtSoBenhAn.Text, this.objLuotkham.SoBenhAn));
					}
					this.txtSoBenhAn.Text = this.objLuotkham.SoBenhAn;
					this.PtramBhytCu = Utility.DecimaltoDbnull(this.ucBHYT1.txtPtramBHYT.Text, 0);
					this.PtramBhytGocCu = Utility.DecimaltoDbnull(this.ucBHYT1.txtptramDauthe.Text, 0);
					this.txtMaLankham.Text = Utility.sDbnull(this.objLuotkham.MaLuotkham);
					this.txtMaBN.Text = Utility.sDbnull(this.objLuotkham.IdBenhnhan);
					this.mavuasinh = Utility.sDbnull(this.objLuotkham.IdBenhnhan);
					this.m_enAction = action.Update;
					this.m_blnHasJustInsert = true;
					this.m_strMaluotkham = this.txtMaLankham.Text;
					this.ThemMoiLanKhamVaoLuoi();
					if (this._OnActionSuccess != null)
					{
						this._OnActionSuccess();
					}
					Utility.SetMsg(this.lblMsg, "Bạn thêm mới bệnh nhân thành công", false);
					Utility.GotoNewRowJanus(this.grdList, KcbLuotkham.Columns.MaLuotkham, this.txtMaLankham.Text);
					this.m_blnCancel = false;
					if (this.chkTudongthemmoi.Checked)
					{
						this.cmdThemMoiBN_Click(this.cmdThemMoiBN, new EventArgs());
					}
					else
					{
						this.ucTamung1.ChangePatients(this.objLuotkham, "LYDOTAMUNGCAPCUU");
						this.tabControl1.SelectedTab = this.tabControl1.TabPages[1];
						this.ucTamung1.Themmoi();
					}
					this.txtMaBN.Text = Utility.sDbnull(this.mavuasinh);
				}
			}
			else
			{
				Utility.SetMsg(this.lblMsg, "Bạn thực hiện thêm dữ liệu không thành công !", true);
				this.cmdSave.Focus();
			}
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x00270A48 File Offset: 0x0026EC48
		private NoitruPhanbuonggiuong TaodulieuBuonggiuong()
		{
			NoitruPhanbuonggiuong noitruPhanbuonggiuong;
			if (this._objBuonggiuong != null)
			{
				noitruPhanbuonggiuong = ReadOnlyRecord<NoitruPhanbuonggiuong>.FetchByID(this._objBuonggiuong.Id);
			}
			else
			{
				noitruPhanbuonggiuong = new NoitruPhanbuonggiuong();
			}
			if (noitruPhanbuonggiuong == null)
			{
				noitruPhanbuonggiuong = new NoitruPhanbuonggiuong();
			}
			noitruPhanbuonggiuong.MaLuotkham = Utility.sDbnull(this.objLuotkham.MaLuotkham);
			noitruPhanbuonggiuong.IdBenhnhan = (long)Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan, -1);
			noitruPhanbuonggiuong.IdKhoanoitru = Utility.Int16Dbnull(this.txtKhoanoitru.MyID, -1);
			noitruPhanbuonggiuong.NgayTao = globalVariables.SysDate;
			noitruPhanbuonggiuong.NgayVaokhoa = new DateTime(this.dtNgayChuyen.Value.Year, this.dtNgayChuyen.Value.Month, this.dtNgayChuyen.Value.Day, Utility.Int32Dbnull(this.txtGio.Text), Utility.Int32Dbnull(this.txtPhut.Text), 0);
			noitruPhanbuonggiuong.IdKham = new int?(-1);
			noitruPhanbuonggiuong.NguoiTao = globalVariables.UserName;
			noitruPhanbuonggiuong.IdBacsiChidinh = new short?(globalVariables.gv_intIDNhanvien);
			noitruPhanbuonggiuong.NoiTru = new int?(1);
			noitruPhanbuonggiuong.TrangthaiThanhtoan = new int?(0);
			noitruPhanbuonggiuong.TrangThai = 0;
			noitruPhanbuonggiuong.DuyetBhyt = new int?(0);
			noitruPhanbuonggiuong.CachtinhSoluong = new byte?(0);
			noitruPhanbuonggiuong.SoluongGio = new int?(0);
			noitruPhanbuonggiuong.IdBuong = new short?(Utility.Int16Dbnull(this.txtRoom_code.MyID, -1));
			noitruPhanbuonggiuong.IdGiuong = new short?(Utility.Int16Dbnull(this.txtBedCode.MyID, -1));
			noitruPhanbuonggiuong.IdGia = new int?(Utility.Int32Dbnull(this.txtGia.MyID, -1));
			return noitruPhanbuonggiuong;
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x00270C38 File Offset: 0x0026EE38
		private void CapnhatthongtinBenhnhan()
		{
			DateTime ngaychuyenkhoa = new DateTime(this.dtNgayChuyen.Value.Year, this.dtNgayChuyen.Value.Month, this.dtNgayChuyen.Value.Day, Utility.Int32Dbnull(this.txtGio.Text), Utility.Int32Dbnull(this.txtPhut.Text), 0);
			this.objBenhnhan = this.TaoBenhNhan();
			this.objLuotkham = this.TaoLuotkham();
			this._objBuonggiuong = this.TaodulieuBuonggiuong();
			KcbDangkySokham objSoKCB = this.TaosoKCB();
			string text = "";
			this.errorProvider1.Clear();
			ActionResult actionResult = this._KCB_DANGKY.UpdateBenhnhanCapcuu(this.myTrace, this.objBenhnhan, this.objLuotkham, objSoKCB, this._objBuonggiuong, ngaychuyenkhoa, this.PtramBhytCu, this.PtramBhytGocCu, ref text);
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
						Utility.ShowMsg(string.Format("Bệnh nhân này đã thanh toán một số dịch vụ nên bạn không được phép chuyển đối tượng hoặc thay đổi phần trăm BHYT\nPhần trăm cũ {0} % - Phần trăm mới {1} %", this.PtramBhytCu.ToString(), this.ucBHYT1.txtPtramBHYT.Text), "Cảnh báo");
					}
				}
				else
				{
					if (this.objLuotkham.SoBenhAn != null && this.objLuotkham.SoBenhAn != this.txtSoBenhAn.Text)
					{
						Utility.ShowMsg(string.Format("Chú ý: Số bệnh án nội trú {0} đã được Bệnh nhân khác sử dụng nên số bệnh án nội trú mới của Bệnh nhân là {1}", this.txtSoBenhAn.Text, this.objLuotkham.SoBenhAn));
					}
					this.txtSoBenhAn.Text = this.objLuotkham.SoBenhAn;
					this.m_blnHasJustInsert = false;
					this.PtramBhytCu = Utility.DecimaltoDbnull(this.ucBHYT1.txtPtramBHYT.Text, 0);
					this.PtramBhytGocCu = Utility.DecimaltoDbnull(this.ucBHYT1.txtptramDauthe.Text, 0);
					Utility.SetMsg(this.lblMsg, "Bạn sửa thông tin Bệnh nhân thành công", false);
					this.UpdateBNVaoTrenLuoi();
					if (this._OnActionSuccess != null)
					{
						this._OnActionSuccess();
					}
					if (string.IsNullOrEmpty(this.objLuotkham.MatheBhyt))
					{
						this.ucBHYT1.ClearMe();
						this.chkChuyenVien.Checked = false;
					}
					Utility.GotoNewRowJanus(this.grdList, KcbLuotkham.Columns.MaLuotkham, this.txtMaLankham.Text);
					this.m_blnCancel = false;
				}
			}
			else
			{
				Utility.SetMsg(this.lblMsg, "Bạn thực hiện sửa thông tin không thành công !", true);
			}
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x00270EF8 File Offset: 0x0026F0F8
		private KcbDanhsachBenhnhan TaoBenhNhan()
		{
			KcbDanhsachBenhnhan kcbDanhsachBenhnhan = new KcbDanhsachBenhnhan();
			if (this.m_enAction == action.Add)
			{
				kcbDanhsachBenhnhan.IdBenhnhan = Utility.Int64Dbnull(this.txtMaBN.Text, -1);
			}
			if (this.m_enAction == action.Update)
			{
				kcbDanhsachBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(Utility.Int64Dbnull(this.txtMaBN.Text, -1));
			}
			kcbDanhsachBenhnhan.TenBenhnhan = this.txtTEN_BN.Text;
			kcbDanhsachBenhnhan.DiaChi = this.txtDiachi.Text;
			kcbDanhsachBenhnhan.DiachiBhyt = Utility.sDbnull(this.ucBHYT1.txtDiachi_bhyt.Text);
			kcbDanhsachBenhnhan.DienThoai = this.txtSoDT.Text;
			kcbDanhsachBenhnhan.Email = "";
			kcbDanhsachBenhnhan.KieuBenhnhan = new byte?(0);
			kcbDanhsachBenhnhan.NgayTao = new DateTime?(globalVariables.SysDate);
			kcbDanhsachBenhnhan.NguoiTao = globalVariables.UserName;
			kcbDanhsachBenhnhan.NguonGoc = "KCB";
			kcbDanhsachBenhnhan.Cmt = Utility.sDbnull(this.txtCMT.Text, "");
			kcbDanhsachBenhnhan.CoQuan = string.Empty;
			kcbDanhsachBenhnhan.NgheNghiep = this.txtNgheNghiep.Text;
			kcbDanhsachBenhnhan.GioiTinh = this.cboPatientSex.Text;
			kcbDanhsachBenhnhan.IdGioitinh = new byte?(Utility.ByteDbnull(this.cboPatientSex.SelectedValue, 0));
			kcbDanhsachBenhnhan.NamSinh = new short?(this.txtNamSinh.Visible ? Utility.Int16Dbnull(this.txtNamSinh.Text, null) : Utility.Int16Dbnull(this.dtpBOD.Value.Year));
			string text = this.txtNamSinh.Visible ? string.Format("{0}/{1}/{2}", 1, 1, this.txtNamSinh.Text) : this.dtpBOD.Value.ToString("dd/MM/yyyy");
			if (Dates.IsDate(text))
			{
				kcbDanhsachBenhnhan.NgaySinh = new DateTime?(Convert.ToDateTime(text));
			}
			else
			{
				kcbDanhsachBenhnhan.NgaySinh = null;
			}
			if (this.m_enAction == action.Insert)
			{
				kcbDanhsachBenhnhan.NgayTiepdon = this.dtCreateDate.Value;
				kcbDanhsachBenhnhan.NguoiTao = globalVariables.UserName;
				kcbDanhsachBenhnhan.IpMaytao = globalVariables.gv_strIPAddress;
				kcbDanhsachBenhnhan.TenMaytao = globalVariables.gv_strComputerName;
			}
			if (this.m_enAction == action.Update)
			{
				kcbDanhsachBenhnhan.NgaySua = new DateTime?(globalVariables.SysDate);
				kcbDanhsachBenhnhan.NguoiSua = globalVariables.UserName;
				kcbDanhsachBenhnhan.NgayTiepdon = this.dtCreateDate.Value;
				kcbDanhsachBenhnhan.IpMaysua = globalVariables.gv_strIPAddress;
				kcbDanhsachBenhnhan.TenMaysua = globalVariables.gv_strComputerName;
			}
			kcbDanhsachBenhnhan.DanToc = this.txtDantoc.Text;
			return kcbDanhsachBenhnhan;
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x002711EC File Offset: 0x0026F3EC
		private KcbLuotkham TaoLuotkham()
		{
			if (this.m_enAction == action.Insert || this.m_enAction == action.Add)
			{
				this.objLuotkham = new KcbLuotkham();
				this.objLuotkham.IsNew = true;
			}
			else
			{
				this.objLuotkham.IsLoaded = true;
				this.objLuotkham.MarkOld();
				this.objLuotkham.IsNew = false;
			}
			if (string.IsNullOrEmpty(Utility.sDbnull(this.objLuotkham.SoBenhAn, "")))
			{
				this.txtSoBenhAn.Text = THU_VIEN_CHUNG.LaySoBenhAn();
			}
			else
			{
				this.txtSoBenhAn.Text = Utility.sDbnull(this.objLuotkham.SoBenhAn, "");
			}
			this.objLuotkham.SoBenhAn = Utility.sDbnull(this.txtSoBenhAn.Text);
			this.objLuotkham.MotaNhapvien = Utility.DoTrim(this.txtGhiChu.Text);
			this.objLuotkham.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
			this.objLuotkham.Noitru = new byte?(Utility.ByteDbnull(TrangthaiNoitru.NoiTru));
			this.objLuotkham.IdDoituongKcb = this._IdDoituongKcb;
			this.objLuotkham.IdLoaidoituongKcb = new byte?(this._IdLoaidoituongKcb);
			this.objLuotkham.Locked = 0;
			this.objLuotkham.HienthiBaocao = 1;
			this.objLuotkham.TrangthaiCapcuu = new int?(1);
			this.objLuotkham.CachTao = new byte?(1);
			this.objLuotkham.IdKhoatiepnhan = new short?(globalVariables.idKhoatheoMay);
			this.objLuotkham.NguoiTao = globalVariables.UserName;
			this.objLuotkham.NgayTao = globalVariables.SysDate;
			this.objLuotkham.Cmt = Utility.sDbnull(this.txtCMT.Text, "");
			this.objLuotkham.DiaChi = this.txtDiachi.Text;
			this.objLuotkham.Email = "";
			this.objLuotkham.NoiGioithieu = "";
			this.objLuotkham.NhomBenhnhan = "-1";
			this.objLuotkham.KieuKham = "KT";
			this.objLuotkham.IdBenhvienDen = new short?(Utility.Int16Dbnull(this.txtNoichuyenden.MyID, -1));
			this.objLuotkham.TthaiChuyenden = new byte?(this.chkChuyenVien.Checked ? 1 : 0);
			if (THU_VIEN_CHUNG.IsBaoHiem(this._IdLoaidoituongKcb))
			{
				this.ucBHYT1.Laymathe_BHYT();
				this.objLuotkham.MaKcbbd = Utility.sDbnull(this.ucBHYT1.txtNoiDKKCBBD.Text, "");
				this.objLuotkham.NoiDongtrusoKcbbd = Utility.sDbnull(this.ucBHYT1.txtNoiDongtrusoKCBBD.Text, "");
				this.objLuotkham.MaNoicapBhyt = Utility.sDbnull(this.ucBHYT1.txtNoiphattheBHYT.Text);
				this.objLuotkham.LuongCoban = new decimal?(globalVariables.LUONGCOBAN);
				this.objLuotkham.MatheBhyt = this.ucBHYT1.Laymathe_BHYT();
				this.objLuotkham.MaDoituongBhyt = Utility.sDbnull(this.ucBHYT1.txtMaDtuong_BHYT.Text);
				this.objLuotkham.MaQuyenloi = new int?(Utility.Int32Dbnull(this.ucBHYT1.txtMaQuyenloi_BHYT.Text, null));
				this.objLuotkham.DungTuyen = ((!this.ucBHYT1.chkTraiTuyen.Visible) ? new byte?(1) : new byte?(this.ucBHYT1.chkTraiTuyen.Checked ? 0 : 1));
				this.objLuotkham.MadtuongSinhsong = this.ucBHYT1.txtMaDTsinhsong.myCode;
				this.objLuotkham.GiayBhyt = new byte?(Utility.Bool2byte(this.ucBHYT1.chkGiayBHYT.Checked));
				this.objLuotkham.NgayketthucBhyt = new DateTime?(this.ucBHYT1.dtInsToDate.Value.Date);
				this.objLuotkham.NgaybatdauBhyt = new DateTime?(this.ucBHYT1.dtInsFromDate.Value.Date);
				this.objLuotkham.NoicapBhyt = Utility.GetValue(this.ucBHYT1.lblNoiCapThe.Text, false);
				this.objLuotkham.DiachiBhyt = Utility.sDbnull(this.ucBHYT1.txtDiachi_bhyt.Text);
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
			if (this.m_enAction == action.Update)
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
			if (this.m_enAction == action.Update)
			{
				this.objLuotkham.NgayTiepdon = this.dtCreateDate.Value;
				this.objLuotkham.NguoiSua = globalVariables.UserName;
				this.objLuotkham.NgaySua = new DateTime?(globalVariables.SysDate);
				this.objLuotkham.IpMaysua = globalVariables.gv_strIPAddress;
				this.objLuotkham.TenMaysua = globalVariables.gv_strComputerName;
			}
			if (this.m_enAction == action.Add || this.m_enAction == action.Insert)
			{
				this.objLuotkham.NgayTiepdon = this.dtCreateDate.Value;
				this.objLuotkham.NguoiTiepdon = globalVariables.UserName;
				this.objLuotkham.IpMaytao = globalVariables.gv_strIPAddress;
				this.objLuotkham.TenMaytao = globalVariables.gv_strComputerName;
			}
			this.objLuotkham.PtramBhytGoc = new decimal?(Utility.DecimaltoDbnull(this.ucBHYT1.txtptramDauthe.Text, 0));
			this.objLuotkham.PtramBhyt = new decimal?(Utility.DecimaltoDbnull(this.ucBHYT1.txtPtramBHYT.Text, 0));
			return this.objLuotkham;
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x002719BC File Offset: 0x0026FBBC
		private void txtEmail_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.txtDantoc.Focus();
			}
		}

		// Token: 0x04002131 RID: 8497
		private NoitruPhanbuonggiuong _objBuonggiuong = null;

		// Token: 0x04002132 RID: 8498
		private NoitruPhanbuonggiuongCollection _lstNoitruPhanbuonggiuong = new NoitruPhanbuonggiuongCollection();

		// Token: 0x04002133 RID: 8499
		private KCB_DANGKY _KCB_DANGKY = new KCB_DANGKY();

		// Token: 0x04002134 RID: 8500
		private KCB_QMS _KCB_QMS = new KCB_QMS();

		// Token: 0x04002135 RID: 8501
		private DMUC_CHUNG _DMUC_CHUNG = new DMUC_CHUNG();

		// Token: 0x04002136 RID: 8502
		private readonly AutoCompleteStringCollection _namesCollectionThanhPho = new AutoCompleteStringCollection();

		// Token: 0x04002137 RID: 8503
		private readonly string _strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\SaveAndPrintConfig.txt";

		// Token: 0x04002138 RID: 8504
		private readonly string _strSaveandprintPath1 = Application.StartupPath + "\\CAUHINH\\DefaultPrinter_PhieuHoaSinh.txt";

		// Token: 0x04002139 RID: 8505
		private string MA_DTUONG = "DV";

		// Token: 0x0400213A RID: 8506
		private string SoBHYT = "";

		// Token: 0x0400213B RID: 8507
		private string TrongGio = "";

		// Token: 0x0400213C RID: 8508
		public bool m_blnCancel;

		// Token: 0x0400213D RID: 8509
		private bool b_HasLoaded;

		// Token: 0x0400213E RID: 8510
		private bool AllowTextChanged;

		// Token: 0x0400213F RID: 8511
		private bool AllowGridSelecttionChanged = true;

		// Token: 0x04002140 RID: 8512
		private string _rowFilter = "1=1";

		// Token: 0x04002141 RID: 8513
		private bool b_NhapNamSinh;

		// Token: 0x04002142 RID: 8514
		public GridEX grdList;

		// Token: 0x04002143 RID: 8515
		private bool hasjustpressBACKKey;

		// Token: 0x04002144 RID: 8516
		private bool isAutoFinding;

		// Token: 0x04002145 RID: 8517
		private bool m_blnHasJustInsert = false;

		// Token: 0x04002146 RID: 8518
		private DataTable m_DC;

		// Token: 0x04002147 RID: 8519
		public SysTrace myTrace;

		// Token: 0x04002148 RID: 8520
		private DataTable m_dtDataRoom = new DataTable();

		// Token: 0x04002149 RID: 8521
		private DataTable m_dtDatabed = new DataTable();

		// Token: 0x0400214A RID: 8522
		private DataTable m_PhongKham = new DataTable();

		// Token: 0x0400214B RID: 8523
		private DataTable m_kieuKham;

		// Token: 0x0400214C RID: 8524
		private DataTable m_dtChoKham = new DataTable();

		// Token: 0x0400214D RID: 8525
		private DataTable m_dtDoiTuong = new DataTable();

		// Token: 0x0400214E RID: 8526
		private DataTable m_dtTrieuChung = new DataTable();

		// Token: 0x0400214F RID: 8527
		public action m_enAction = action.Insert;

		// Token: 0x04002150 RID: 8528
		private Logger log;

		// Token: 0x04002151 RID: 8529
		private DataTable m_dataDataRegExam = new DataTable();

		// Token: 0x04002152 RID: 8530
		private DataTable mdt_DataQuyenhuyen;

		// Token: 0x04002153 RID: 8531
		private frm_ScreenSoKham _QMSScreen;

		// Token: 0x04002154 RID: 8532
		public DataTable m_dtPatient = new DataTable();

		// Token: 0x04002155 RID: 8533
		private string m_strMaluotkham = "";

		// Token: 0x04002156 RID: 8534
		private KcbDanhsachBenhnhan objBenhnhan = null;

		// Token: 0x04002157 RID: 8535
		private bool AutoLoad = false;

		// Token: 0x04002158 RID: 8536
		private byte _IdLoaidoituongKcb = 1;

		// Token: 0x04002159 RID: 8537
		private short _IdDoituongKcb = 1;

		// Token: 0x0400215A RID: 8538
		private string _MaDoituongKcb = "DV";

		// Token: 0x0400215B RID: 8539
		private string _TenDoituongKcb = "Dịch vụ";

		// Token: 0x0400215C RID: 8540
		private decimal PtramBhytCu = 0m;

		// Token: 0x0400215D RID: 8541
		private decimal PtramBhytGocCu = 0m;

		// Token: 0x0400215E RID: 8542
		private KcbLuotkham objLuotkham = null;

		// Token: 0x0400215F RID: 8543
		private DmucDoituongkcb objDoituongKCB = null;

		// Token: 0x04002160 RID: 8544
		private string mavuasinh = "";

		// Token: 0x020000D6 RID: 214
		// (Invoke) Token: 0x060013BC RID: 5052
		public delegate void OnActionSuccess();
	}
}
