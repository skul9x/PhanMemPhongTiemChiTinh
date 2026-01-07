using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.Baocao;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Noitru
{
	// Token: 0x020000D2 RID: 210
	public partial class FrmTrichBienBanHoiChan : Form
	{
		// Token: 0x060012EC RID: 4844 RVA: 0x0025AF38 File Offset: 0x00259138
		public FrmTrichBienBanHoiChan()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitData();
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x0025AF8C File Offset: 0x0025918C
		private void InitData()
		{
			this.txtChanDoan._OnSaveAs += this.txtChanDoan__OnSaveAs;
			this.txtChanDoan._OnShowData += this.txtChanDoan__OnShowData;
			this.txtchutoa._OnSaveAs += this.txtchutoa__OnSaveAs;
			this.txtchutoa._OnShowData += this.txtchutoa__OnShowData;
			this.txtThuKy._OnSaveAs += this.txtThuKy__OnSaveAs;
			this.txtThuKy._OnShowData += this.txtThuKy__OnShowData;
			this.txtThanhvien._OnSaveAs += this.txtThanhvien__OnSaveAs;
			this.txtThanhvien._OnShowData += this.txtThanhvien__OnShowData;
			this.txtTomtatquatrinh._OnSaveAs += this.txtTomtatquatrinh__OnSaveAs;
			this.txtTomtatquatrinh._OnShowData += this.txtTomtatquatrinh__OnShowData;
			this.txtketluan._OnSaveAs += this.txtketluan__OnSaveAs;
			this.txtketluan._OnShowData += this.txtketluan__OnShowData;
			this.txthuongdieutri._OnSaveAs += this.txthuongdieutri__OnSaveAs;
			this.txthuongdieutri._OnShowData += this.txthuongdieutri__OnShowData;
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x0025B0EC File Offset: 0x002592EC
		private void InitDataDungchung()
		{
			this.txtchutoa.Init();
			this.txtchutoa.setDefaultValue();
			this.txtChanDoan.Init();
			this.txtChanDoan.setDefaultValue();
			this.txtThuKy.Init();
			this.txtThuKy.setDefaultValue();
			this.txtThanhvien.Init();
			this.txtThanhvien.setDefaultValue();
			this.txtTomtatquatrinh.Init();
			this.txtTomtatquatrinh.setDefaultValue();
			this.txtketluan.Init();
			this.txtketluan.setDefaultValue();
			this.txthuongdieutri.Init();
			this.txthuongdieutri.setDefaultValue();
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x0025B1A4 File Offset: 0x002593A4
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

		// Token: 0x060012F0 RID: 4848 RVA: 0x0025B208 File Offset: 0x00259408
		private void txtchutoa__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtchutoa.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtchutoa.myCode;
				this.txtchutoa.Init();
				this.txtchutoa.SetCode(myCode);
				this.txtchutoa.Focus();
			}
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x0025B26C File Offset: 0x0025946C
		private void txtThuKy__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtThuKy.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtThuKy.myCode;
				this.txtThuKy.Init();
				this.txtThuKy.SetCode(myCode);
				this.txtThuKy.Focus();
			}
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x0025B2D0 File Offset: 0x002594D0
		private void txtThanhvien__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtThanhvien.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtThanhvien.myCode;
				this.txtThanhvien.Init();
				this.txtThanhvien.SetCode(myCode);
				this.txtThanhvien.Focus();
			}
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x0025B334 File Offset: 0x00259534
		private void txtTomtatquatrinh__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtTomtatquatrinh.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtTomtatquatrinh.myCode;
				this.txtTomtatquatrinh.Init();
				this.txtTomtatquatrinh.SetCode(myCode);
				this.txtTomtatquatrinh.Focus();
			}
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x0025B398 File Offset: 0x00259598
		private void txtketluan__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtketluan.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtketluan.myCode;
				this.txtketluan.Init();
				this.txtketluan.SetCode(myCode);
				this.txtketluan.Focus();
			}
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x0025B3FC File Offset: 0x002595FC
		private void txthuongdieutri__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txthuongdieutri.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txthuongdieutri.myCode;
				this.txthuongdieutri.Init();
				this.txthuongdieutri.SetCode(myCode);
				this.txthuongdieutri.Focus();
			}
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x0025B460 File Offset: 0x00259660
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

		// Token: 0x060012F7 RID: 4855 RVA: 0x0025B4FC File Offset: 0x002596FC
		private void txtchutoa__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtchutoa.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtchutoa.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtchutoa.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtchutoa.myCode;
					this.txtchutoa.Init();
					this.txtchutoa.SetCode(myCode);
					this.txtchutoa.Focus();
				}
			}
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x0025B598 File Offset: 0x00259798
		private void txtThuKy__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtThuKy.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtThuKy.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtThuKy.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtThuKy.myCode;
					this.txtThuKy.Init();
					this.txtThuKy.SetCode(myCode);
					this.txtThuKy.Focus();
				}
			}
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x0025B634 File Offset: 0x00259834
		private void txtThanhvien__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtThanhvien.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtThanhvien.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtThanhvien.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtThanhvien.myCode;
					this.txtThanhvien.Init();
					this.txtThanhvien.SetCode(myCode);
					this.txtThanhvien.Focus();
				}
			}
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x0025B6D0 File Offset: 0x002598D0
		private void txtTomtatquatrinh__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtTomtatquatrinh.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtTomtatquatrinh.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtTomtatquatrinh.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtTomtatquatrinh.myCode;
					this.txtTomtatquatrinh.Init();
					this.txtTomtatquatrinh.SetCode(myCode);
					this.txtTomtatquatrinh.Focus();
				}
			}
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x0025B76C File Offset: 0x0025996C
		private void txtketluan__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtketluan.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtketluan.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtketluan.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtketluan.myCode;
					this.txtketluan.Init();
					this.txtketluan.SetCode(myCode);
					this.txtketluan.Focus();
				}
			}
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x0025B808 File Offset: 0x00259A08
		private void txthuongdieutri__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txthuongdieutri.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txthuongdieutri.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txthuongdieutri.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txthuongdieutri.myCode;
					this.txthuongdieutri.Init();
					this.txthuongdieutri.SetCode(myCode);
					this.txthuongdieutri.Focus();
				}
			}
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x0025B8A4 File Offset: 0x00259AA4
		private void FrmTrichBienBanHoiChan_Load(object sender, EventArgs e)
		{
			this.InitDataDungchung();
			DataTable dataTable = SPs.NoitruLaythongtinbenhnhan(this.malankham, new int?(this.idbenhnhan)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				this.txtPatient_ID.Text = this.idbenhnhan.ToString(CultureInfo.InvariantCulture);
				this.txtPatient_Code.Text = this.malankham.ToString(CultureInfo.InvariantCulture);
				this.txtPatient_Name.Text = Utility.sDbnull(dataTable.Rows[0]["ten_benhnhan"].ToString());
				this.txtTuoi.Text = Utility.sDbnull(dataTable.Rows[0]["tuoi"].ToString());
				this.txtGioitinh.Text = Utility.sDbnull(dataTable.Rows[0]["gioi_tinh"].ToString());
				this.txtSoBHYT.Text = Utility.sDbnull(dataTable.Rows[0]["mathe_bhyt"].ToString());
				this.txtBHTT.Text = Utility.sDbnull(dataTable.Rows[0]["ptram_bhyt"].ToString());
				this.txtDiaChi.Text = Utility.sDbnull(dataTable.Rows[0]["dia_chi"].ToString());
				this.txtChanDoan.Text = Utility.sDbnull(dataTable.Rows[0]["chan_doan"].ToString());
				this.dtpNgayhethanBHYT.Value = Convert.ToDateTime(dataTable.Rows[0]["ngayketthuc_bhyt"].ToString());
				this.txtBuong_lapphieu.Text = Utility.sDbnull(dataTable.Rows[0]["ten_buong"].ToString());
				this.txtGiuong_lapphieu.Text = Utility.sDbnull(dataTable.Rows[0]["ten_giuong"].ToString());
				this.txtidbuong.Text = Utility.sDbnull(dataTable.Rows[0]["id_buong"].ToString());
				this.txtidgiuong.Text = Utility.sDbnull(dataTable.Rows[0]["id_giuong"].ToString());
				NoitruBienbanHoichan noitruBienbanHoichan = new Select().From(NoitruBienbanHoichan.Schema).Where(NoitruBienbanHoichan.Columns.MaLuotkham).IsEqualTo(this.txtPatient_Code.Text).ExecuteSingle<NoitruBienbanHoichan>();
				if (noitruBienbanHoichan != null)
				{
					this.txtThanhvien.Text = Utility.sDbnull(noitruBienbanHoichan.ThanhVien);
					this.txtchutoa.Text = Utility.sDbnull(noitruBienbanHoichan.ChuToa);
					this.txtThuKy.Text = Utility.sDbnull(noitruBienbanHoichan.ThuKy);
					this.dtInput_Date.Value = Convert.ToDateTime(noitruBienbanHoichan.NgayLap);
					this.txtTomtatquatrinh.Text = Utility.sDbnull(noitruBienbanHoichan.TomtatQtrinh);
					this.txtketluan.Text = Utility.sDbnull(noitruBienbanHoichan.Ketluan);
					this.txthuongdieutri.Text = Utility.sDbnull(noitruBienbanHoichan.HuongDtri);
					this.txtid.Text = Utility.sDbnull(noitruBienbanHoichan.Id);
					this.MEnAction = action.Update;
				}
				else
				{
					this.MEnAction = action.Insert;
					this.ClearControl();
				}
			}
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x0025BC5C File Offset: 0x00259E5C
		private void ClearControl()
		{
			this.txtThanhvien.Text = "";
			this.txtchutoa.Text = "";
			this.txtThuKy.Text = "";
			this.dtInput_Date.Value = globalVariables.SysDate;
			this.txtTomtatquatrinh.Text = "";
			this.txtketluan.Text = "";
			this.txthuongdieutri.Text = "";
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x0025BCE4 File Offset: 0x00259EE4
		private NoitruBienbanHoichan CreateBienBanHoiChan()
		{
			if (this.MEnAction == action.Insert)
			{
				this._objBienbanHoichan = new NoitruBienbanHoichan();
				this._objBienbanHoichan.NgayTao = new DateTime?(globalVariables.SysDate);
				this._objBienbanHoichan.NguoiTao = globalVariables.UserName;
				this._objBienbanHoichan.IpMaytao = globalVariables.gv_strIPAddress;
				this._objBienbanHoichan.IsNew = true;
			}
			else
			{
				this._objBienbanHoichan = ReadOnlyRecord<NoitruBienbanHoichan>.FetchByID(Utility.Int64Dbnull(this.txtid.Text));
				this._objBienbanHoichan.NgaySua = new DateTime?(globalVariables.SysDate);
				this._objBienbanHoichan.NguoiSua = globalVariables.UserName;
				this._objBienbanHoichan.IpMaysua = globalVariables.gv_strIPAddress;
				this._objBienbanHoichan.IsNew = false;
			}
			this._objBienbanHoichan.IdBenhnhan = Utility.Int64Dbnull(this.txtPatient_ID.Text);
			this._objBienbanHoichan.MaLuotkham = Utility.sDbnull(this.txtPatient_Code.Text);
			this._objBienbanHoichan.IdBuong = new int?(Utility.Int32Dbnull(this.txtidbuong.Text));
			this._objBienbanHoichan.IdGiuong = new int?(Utility.Int32Dbnull(this.txtidgiuong.Text));
			this._objBienbanHoichan.ChuToa = Utility.sDbnull(this.txtchutoa.Text);
			this._objBienbanHoichan.ThanhVien = Utility.sDbnull(this.txtThanhvien.Text);
			this._objBienbanHoichan.ThuKy = Utility.sDbnull(this.txtThuKy.Text);
			this._objBienbanHoichan.TomtatQtrinh = Utility.sDbnull(this.txtTomtatquatrinh.Text);
			this._objBienbanHoichan.Ketluan = Utility.sDbnull(this.txtketluan.Text);
			this._objBienbanHoichan.HuongDtri = Utility.sDbnull(this.txthuongdieutri.Text);
			this._objBienbanHoichan.NgayLap = new DateTime?(this.dtInput_Date.Value);
			this._objBienbanHoichan.ChanDoan = Utility.sDbnull(this.txtChanDoan.Text);
			return this._objBienbanHoichan;
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x0025BF1C File Offset: 0x0025A11C
		private void cmdLuuHoichan_Click(object sender, EventArgs e)
		{
			this._objBienbanHoichan = this.CreateBienBanHoiChan();
			if (this.MEnAction == action.Insert)
			{
				this._objBienbanHoichan.IsNew = true;
				this._objBienbanHoichan.Save();
				this.txtid.Text = Utility.sDbnull(this._objBienbanHoichan.Id);
				this.MEnAction = action.Update;
				this.lblMsg.Text = "Thêm mới thành công biên bản hội chẩn";
			}
			else
			{
				this._objBienbanHoichan.IsNew = false;
				this._objBienbanHoichan.MarkOld();
				this._objBienbanHoichan.Save();
				this.txtid.Text = Utility.sDbnull(this._objBienbanHoichan.Id);
				this.MEnAction = action.Update;
				this.lblMsg.Text = "Cập nhật thành công biên bản hội chẩn";
			}
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x0025BFFC File Offset: 0x0025A1FC
		private void groupBox3_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x0025C000 File Offset: 0x0025A200
		private void cmdHuyBienban_Click(object sender, EventArgs e)
		{
			try
			{
				new Delete().From(NoitruBienbanHoichan.Schema).Where(NoitruBienbanHoichan.Columns.Id).IsEqualTo(this.txtid.Text).Execute();
				this.lblMsg.Text = "Xóa thành công biên bản hội chẩn";
				this.ClearControl();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x0025C088 File Offset: 0x0025A288
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x0025C094 File Offset: 0x0025A294
		private void cmdInPhieu_Click(object sender, EventArgs e)
		{
			try
			{
				string text = this.txtPatient_Code.Text;
				DataTable mDtReport = SPs.NoitruInBienbanHoichan(text, new int?(-1)).GetDataSet().Tables[0];
				noitru_baocao.InTricbienbanhoichan(mDtReport, "TRÍCH BIÊN BẢN HỘI CHẨN", this.dtInput_Date.Value);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x04002057 RID: 8279
		public string malankham = "";

		// Token: 0x04002058 RID: 8280
		public int idbenhnhan = -1;

		// Token: 0x04002059 RID: 8281
		public action MEnAction = action.Insert;

		// Token: 0x0400205A RID: 8282
		private NoitruBienbanHoichan _objBienbanHoichan = null;
	}
}
