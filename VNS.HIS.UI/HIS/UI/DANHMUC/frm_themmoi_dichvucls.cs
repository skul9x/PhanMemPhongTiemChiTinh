using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using MaskedTextBox;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;
using VNS.UCs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000102 RID: 258
	public partial class frm_themmoi_dichvucls : Form
	{
		// Token: 0x06001B16 RID: 6934 RVA: 0x00356240 File Offset: 0x00354440
		public frm_themmoi_dichvucls()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			this.cmdThoat.Click += this.cmdThoat_Click;
			this.cmdGhi.Click += this.cmdGhi_Click;
			this.txtServiceName.LostFocus += this.txtServiceName_LostFocus;
			this.cboDepartment.SelectedIndexChanged += this.cboDepartment_SelectedIndexChanged;
			this.txtDonvitinh._OnShowData += this.txtDonvitinh__OnShowData;
			this.txtQuychuan._OnShowData += this.txtQuychuan__OnShowData;
			this.txtNhominphoiBHYT._OnShowData += this.txtNhominphoiBHYT__OnShowData;
			this.chkKiemnghiem.CheckedChanged += this.chkKiemnghiem_CheckedChanged;
			this.txtServiceCode.LostFocus += this.txtServiceCode_LostFocus;
		}

		// Token: 0x06001B17 RID: 6935 RVA: 0x00356388 File Offset: 0x00354588
		private void txtNhominphoiBHYT__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtNhominphoiBHYT.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtNhominphoiBHYT.myCode;
				this.txtNhominphoiBHYT.Init();
				this.txtNhominphoiBHYT.SetCode(myCode);
				this.txtNhominphoiBHYT.Focus();
			}
		}

		// Token: 0x06001B18 RID: 6936 RVA: 0x003563EC File Offset: 0x003545EC
		private void txtServiceCode_LostFocus(object sender, EventArgs e)
		{
			if (Utility.DoTrim(this.txtMaBHYT.Text) == "")
			{
				this.txtMaBHYT.Text = this.txtServiceCode.Text;
			}
		}

		// Token: 0x06001B19 RID: 6937 RVA: 0x00356434 File Offset: 0x00354634
		private void chkKiemnghiem_CheckedChanged(object sender, EventArgs e)
		{
			this.txtThetichtoithieu.Enabled = (this.txtQuychuan.Enabled = (this.txtSongaytraKQ.Enabled = (this.txtDonvitinh.Enabled = (this.chkCososanh.Enabled = (this.chkTinhthetichtheochitieu.Enabled = this.chkKiemnghiem.Checked)))));
			if (this.chkKiemnghiem.Checked)
			{
				this.txtThetichtoithieu.Focus();
			}
			else
			{
				this.txtThetichtoithieu.Clear();
				this.txtQuychuan.SetCode("-1");
				this.txtSongaytraKQ.Clear();
				this.txtDonvitinh.SetCode("-1");
				this.chkCososanh.Checked = false;
				this.chkTinhthetichtheochitieu.Checked = false;
			}
		}

		// Token: 0x06001B1A RID: 6938 RVA: 0x0035651C File Offset: 0x0035471C
		private void txtQuychuan__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtQuychuan.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtQuychuan.myCode;
				this.txtQuychuan.Init();
				this.txtQuychuan.SetCode(myCode);
				this.txtQuychuan.Focus();
			}
		}

		// Token: 0x06001B1B RID: 6939 RVA: 0x00356580 File Offset: 0x00354780
		private void txtDonvitinh__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtDonvitinh.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtDonvitinh.myCode;
				this.txtDonvitinh.Init();
				this.txtDonvitinh.SetCode(myCode);
				this.txtDonvitinh.Focus();
			}
		}

		// Token: 0x06001B1C RID: 6940 RVA: 0x003565E4 File Offset: 0x003547E4
		private void cboDepartment_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnLoaded)
			{
				DataTable dataTable = THU_VIEN_CHUNG.Laydanhsachphongthuockhoa(Utility.Int32Dbnull(this.cboDepartment.SelectedValue, -1), 1);
				DataBinding.BindDataCombobox(this.cboPhongthuchien, dataTable, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa phòng", true);
			}
		}

		// Token: 0x06001B1D RID: 6941 RVA: 0x00356638 File Offset: 0x00354838
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001B1E RID: 6942 RVA: 0x00356642 File Offset: 0x00354842
		private void txtServicePrice_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001B1F RID: 6943 RVA: 0x00356648 File Offset: 0x00354848
		private void InitData()
		{
			DataTable dataTable = new Select().From(DmucChung.Schema).Where(DmucChung.Columns.Loai).IsEqualTo(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_STT_INPHOI", "STT_INPHOIBHYT", true)).And(DmucChung.Columns.MotaThem).IsEqualTo("2").ExecuteDataSet().Tables[0];
			this.txtNhominphoiBHYT.Init(dataTable, new List<string>
			{
				DmucChung.Columns.Ma,
				DmucChung.Columns.Ma,
				DmucChung.Columns.Ten
			});
			this.txtQuychuan.Init();
			this.txtDonvitinh.Init();
			this.m_dtLoaiDichvuCLS = THU_VIEN_CHUNG.LayDulieuDanhmucChung("LOAIDICHVUCLS", true);
			DataTable dataTable2 = this.m_dtLoaiDichvuCLS.Clone();
			if (globalVariables.gv_dtQuyenNhanvien_Dmuc.Select(QheNhanvienDanhmuc.Columns.Loai + "= 0").Length <= 0)
			{
				dataTable2 = this.m_dtLoaiDichvuCLS.Copy();
			}
			else
			{
				foreach (object obj in this.m_dtLoaiDichvuCLS.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (Utility.CoquyenTruycapDanhmuc(Utility.sDbnull(dataRow[DmucChung.Columns.Ma]), "0"))
					{
						dataTable2.ImportRow(dataRow);
					}
				}
			}
			DataBinding.BindDataCombox(this.cboServiceType, dataTable2, DmucChung.Columns.Ma, DmucChung.Columns.Ten, "Chọn", false);
			this.m_dtNhomDichVu = THU_VIEN_CHUNG.LayDulieuDanhmucChung("NHOMBAOCAOCLS", true);
			DataBinding.BindDataCombox(this.cbonhombaocao, this.m_dtNhomDichVu, DmucChung.Columns.Ma, DmucChung.Columns.Ten);
			DataTable data = THU_VIEN_CHUNG.LayDulieuDanhmucChung("NHOM_INPHIEU_CLS", true);
			DataBinding.BindDataCombox(this.cboNhomin, data, DmucChung.Columns.Ma, DmucChung.Columns.Ten);
			this.m_dtKhoaChucNang = THU_VIEN_CHUNG.Laydanhmuckhoa("ALL", 1);
			DataBinding.BindDataCombobox(this.cboDepartment, this.m_dtKhoaChucNang, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Chọn---", true);
		}

		// Token: 0x06001B20 RID: 6944 RVA: 0x00356880 File Offset: 0x00354A80
		private void ClearControl()
		{
			foreach (object obj in this.grpControl.Controls)
			{
				Control control = (Control)obj;
				if (control is EditBox)
				{
					((EditBox)control).Clear();
				}
				this.em_Action = action.Insert;
				this.txtServiceCode.Focus();
			}
		}

		// Token: 0x06001B21 RID: 6945 RVA: 0x00356918 File Offset: 0x00354B18
		private void frm_themmoi_dichvucls_Load(object sender, EventArgs e)
		{
			try
			{
				this.InitData();
				this.m_blnLoaded = true;
				if (this.em_Action == action.Update)
				{
					this.GetData();
				}
				if (this.em_Action == action.Insert)
				{
					this.txtServiceOrder.Value = Utility.DecimaltoDbnull(this.query.GetMax(DmucDichvucl.Columns.SttHthi), 0);
					this.txtID.Text = (++Utility.DecimaltoDbnull(this.query.GetMax(DmucDichvucl.Columns.SttHthi), 0)).ToString();
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				this.m_blnLoaded = true;
			}
		}

		// Token: 0x06001B22 RID: 6946 RVA: 0x003569EC File Offset: 0x00354BEC
		private void BindServiceCode()
		{
		}

		// Token: 0x06001B23 RID: 6947 RVA: 0x003569EF File Offset: 0x00354BEF
		private void frm_themmoi_dichvucls_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		// Token: 0x06001B24 RID: 6948 RVA: 0x003569F4 File Offset: 0x00354BF4
		private void frm_themmoi_dichvucls_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdThoat.PerformClick();
			}
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdGhi.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.ClearControl();
			}
		}

		// Token: 0x06001B25 RID: 6949 RVA: 0x00356A7C File Offset: 0x00354C7C
		private void cmdGhi_Click(object sender, EventArgs e)
		{
			if (this.IsValidData())
			{
				switch (this.em_Action)
				{
				case action.Insert:
					this.Insert();
					break;
				case action.Update:
					this.Update();
					break;
				}
			}
		}

		// Token: 0x06001B26 RID: 6950 RVA: 0x00356AC0 File Offset: 0x00354CC0
		private bool IsValidData()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			bool result;
			if (string.IsNullOrEmpty(this.txtServiceCode.Text))
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập Mã dịch vụ", true);
				this.txtServiceCode.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtMaBHYT.Text))
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập Mã dịch vụ theo QĐ 29", true);
				this.txtMaBHYT.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtServiceName.Text))
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập tên dịch vụ", true);
				this.txtServiceName.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtTenBHYT.Text))
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập tên dịch vụ theo QĐ 29", true);
				this.txtTenBHYT.Focus();
				result = false;
			}
			else if (this.cboServiceType.SelectedIndex <= 0)
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn loại dịch vụ", true);
				this.cboServiceType.Focus();
				result = false;
			}
			else
			{
				if (this.em_Action == action.Insert)
				{
					SqlQuery sqlQuery = new Select().From(DmucDichvucl.Schema).Where(DmucDichvucl.Columns.MaDichvu).IsEqualTo(Utility.DoTrim(this.txtServiceCode.Text));
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.SetMsg(this.lblMsg, "Đã tồn tại dịch vụ có mã như vậy. Mời bạn kiểm tra lại", true);
						this.txtServiceCode.Focus();
						return false;
					}
					sqlQuery = new Select().From(DmucDichvucl.Schema).Where(DmucDichvucl.Columns.MaBhyt).IsEqualTo(Utility.DoTrim(this.txtMaBHYT.Text));
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.SetMsg(this.lblMsg, "Đã tồn tại dịch vụ có Mã QĐ 29 như vậy. Mời bạn kiểm tra lại", true);
						this.txtMaBHYT.Focus();
						return false;
					}
					sqlQuery = new Select().From(DmucDichvucl.Schema).Where(DmucDichvucl.Columns.TenDichvu).IsEqualTo(Utility.DoTrim(this.txtServiceName.Text));
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.SetMsg(this.lblMsg, "Đã tồn tại dịch vụ có tên như vậy. Mời bạn kiểm tra lại", true);
						this.txtServiceName.Focus();
						return false;
					}
					sqlQuery = new Select().From(DmucDichvucl.Schema).Where(DmucDichvucl.Columns.TenBhyt).IsEqualTo(Utility.DoTrim(this.txtTenBHYT.Text));
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.SetMsg(this.lblMsg, "Đã tồn tại dịch vụ có Tên QĐ 29 như vậy. Mời bạn kiểm tra lại", true);
						this.txtTenBHYT.Focus();
						return false;
					}
				}
				if (this.em_Action == action.Update)
				{
					SqlQuery sqlQuery = new Select().From(DmucDichvucl.Schema).Where(DmucDichvucl.Columns.MaDichvu).IsEqualTo(Utility.DoTrim(this.txtServiceCode.Text)).And(DmucDichvucl.Columns.IdDichvu).IsNotEqualTo(Utility.Int32Dbnull(this.txtID.Text, -1));
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.SetMsg(this.lblMsg, "Đã tồn tại dịch vụ có Mã như vậy. Mời bạn kiểm tra lại", true);
						this.txtServiceCode.Focus();
						return false;
					}
					sqlQuery = new Select().From(DmucDichvucl.Schema).Where(DmucDichvucl.Columns.MaBhyt).IsEqualTo(Utility.DoTrim(this.txtMaBHYT.Text)).And(DmucDichvucl.Columns.IdDichvu).IsNotEqualTo(Utility.Int32Dbnull(this.txtID.Text, -1));
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.SetMsg(this.lblMsg, "Đã tồn tại dịch vụ có Mã QĐ 29 như vậy. Mời bạn kiểm tra lại", true);
						this.txtMaBHYT.Focus();
						return false;
					}
					sqlQuery = new Select().From(DmucDichvucl.Schema).Where(DmucDichvucl.Columns.TenDichvu).IsEqualTo(Utility.DoTrim(this.txtServiceName.Text)).And(DmucDichvucl.Columns.IdDichvu).IsNotEqualTo(Utility.Int32Dbnull(this.txtID.Text, -1));
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.SetMsg(this.lblMsg, "Đã tồn tại dịch vụ có tên như vậy. Mời bạn kiểm tra lại", true);
						this.txtServiceName.Focus();
						return false;
					}
					sqlQuery = new Select().From(DmucDichvucl.Schema).Where(DmucDichvucl.Columns.TenBhyt).IsEqualTo(Utility.DoTrim(this.txtTenBHYT.Text)).And(DmucDichvucl.Columns.IdDichvu).IsNotEqualTo(Utility.Int32Dbnull(this.txtID.Text, -1));
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.SetMsg(this.lblMsg, "Đã tồn tại dịch vụ có Tên QĐ 29 như vậy. Mời bạn kiểm tra lại", true);
						this.txtTenBHYT.Focus();
						return false;
					}
				}
				if (Utility.sDbnull(this.cboNhomin.SelectedValue, "-1") == "-1")
				{
					Utility.SetMsg(this.lblMsg, "Bạn phải chọn nhóm in phiếu", true);
					this.cboNhomin.Focus();
					result = false;
				}
				else if (Utility.sDbnull(this.cbonhombaocao.SelectedValue, "-1") == "-1")
				{
					Utility.SetMsg(this.lblMsg, "Bạn phải chọn nhóm báo cáo", true);
					this.cbonhombaocao.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001B27 RID: 6951 RVA: 0x003570A0 File Offset: 0x003552A0
		private void GetData()
		{
			DmucDichvucl dmucDichvucl = ReadOnlyRecord<DmucDichvucl>.FetchByID(Utility.Int32Dbnull(this.txtID.Text, -1));
			if (dmucDichvucl != null)
			{
				this.txtID.Text = dmucDichvucl.IdDichvu.ToString();
				this.txtServiceCode.Text = Utility.sDbnull(dmucDichvucl.MaDichvu, "");
				this.txtServiceName.Text = Utility.sDbnull(dmucDichvucl.TenDichvu, "");
				this.txtMaBHYT.Text = Utility.sDbnull(dmucDichvucl.MaBhyt, "");
				this.txtTenBHYT.Text = Utility.sDbnull(dmucDichvucl.TenBhyt, "");
				this.nmrDongia.Value = Utility.DecimaltoDbnull(dmucDichvucl.DonGia, 0);
				if (Utility.Int32Dbnull(dmucDichvucl.IdKhoaThuchien, -1) > 0)
				{
					this.cboDepartment.SelectedIndex = Utility.GetSelectedIndex(this.cboDepartment, dmucDichvucl.IdKhoaThuchien.Value.ToString());
				}
				if (Utility.Int32Dbnull(dmucDichvucl.IdPhongThuchien, -1) > 0)
				{
					this.cboPhongthuchien.SelectedIndex = Utility.GetSelectedIndex(this.cboPhongthuchien, dmucDichvucl.IdPhongThuchien.Value.ToString());
				}
				this.txtDonvitinh.SetCode(dmucDichvucl.MaDonvichitieu);
				this.txtQuychuan.SetCode(dmucDichvucl.MaQuychuanSosanh);
				this.txtNhominphoiBHYT.SetCode(dmucDichvucl.NhomInphoiBHYT);
				this.txtSongaytraKQ.Text = Utility.sDbnull(dmucDichvucl.SongayTraketqua, 0);
				this.txtThetichtoithieu.Text = Utility.sDbnull(dmucDichvucl.ThetichToithieu, 0);
				this.chkTinhthetichtheochitieu.Checked = Utility.Byte2Bool(dmucDichvucl.TinhthetichTheochitieu);
				this.chkCososanh.Checked = Utility.Byte2Bool(dmucDichvucl.CoSosanh);
				this.chkKiemnghiem.Checked = Utility.Byte2Bool(dmucDichvucl.LaDvuKiemnghiem);
				this.txtDesc.Text = Utility.sDbnull(dmucDichvucl.MotaThem, "");
				this.txtchidan.Text = dmucDichvucl.ChiDan;
				this.txtServiceOrder.Value = Utility.DecimaltoDbnull(dmucDichvucl.SttHthi, "1");
				this.cbonhombaocao.SelectedIndex = Utility.GetSelectedIndex(this.cbonhombaocao, dmucDichvucl.NhomBaocao);
				this.cboNhomin.SelectedIndex = Utility.GetSelectedIndex(this.cboNhomin, dmucDichvucl.NhomInCls);
				this.chkTrangthai.Checked = (Utility.Int16Dbnull(dmucDichvucl.TrangThai, 0) == 1);
				this.chkHaveDetail.Checked = (dmucDichvucl.HienthiChitiet == 1);
				this.chkHighTech.Checked = (dmucDichvucl.DichvuKtc == 1);
				this.cboServiceType.SelectedIndex = Utility.GetSelectedIndex(this.cboServiceType, Utility.sDbnull(dmucDichvucl.IdLoaidichvu, "-1"));
				this.chkKiemnghiem_CheckedChanged(this.chkKiemnghiem, new EventArgs());
			}
		}

		// Token: 0x06001B28 RID: 6952 RVA: 0x00357428 File Offset: 0x00355628
		private void Insert()
		{
			try
			{
				DmucDichvucl dmucDichvucl = new DmucDichvucl();
				dmucDichvucl.MotaThem = this.txtDesc.Text;
				dmucDichvucl.MaDonvichitieu = this.txtDonvitinh.myCode;
				dmucDichvucl.NhomInphoiBHYT = this.txtNhominphoiBHYT.myCode;
				dmucDichvucl.MaQuychuanSosanh = this.txtQuychuan.myCode;
				dmucDichvucl.SongayTraketqua = new byte?((byte)Utility.DecimaltoDbnull(this.txtSongaytraKQ.Text, 0));
				dmucDichvucl.ThetichToithieu = new int?((int)Utility.DecimaltoDbnull(this.txtThetichtoithieu.Text, 0));
				dmucDichvucl.TinhthetichTheochitieu = new byte?(Utility.Bool2byte(this.chkTinhthetichtheochitieu.Checked));
				dmucDichvucl.CoSosanh = new byte?(Utility.Bool2byte(this.chkCososanh.Checked));
				dmucDichvucl.LaDvuKiemnghiem = new byte?(Utility.Bool2byte(this.chkKiemnghiem.Checked));
				dmucDichvucl.IdKhoaThuchien = new short?(Utility.Int16Dbnull(this.cboDepartment.SelectedValue, -1));
				dmucDichvucl.IdPhongThuchien = new short?(Utility.Int16Dbnull(this.cboDepartment.SelectedValue, -1));
				dmucDichvucl.MaDichvu = Utility.sDbnull(this.txtServiceCode.Text, "");
				dmucDichvucl.TenDichvu = Utility.sDbnull(this.txtServiceName.Text, "");
				dmucDichvucl.MaBhyt = Utility.sDbnull(this.txtMaBHYT.Text, "");
				dmucDichvucl.TenBhyt = Utility.sDbnull(this.txtTenBHYT.Text, "");
				dmucDichvucl.IdLoaidichvu = Utility.sDbnull(this.cboServiceType.SelectedValue, "-1");
				dmucDichvucl.SttHthi = Utility.Int16Dbnull(this.txtServiceOrder.Value, 0);
				dmucDichvucl.DichvuKtc = new short?(this.chkHighTech.Checked ? Convert.ToInt16(1) : Convert.ToInt16(0));
				dmucDichvucl.HienthiChitiet = new byte?(this.chkHaveDetail.Checked ? Convert.ToByte(1) : Convert.ToByte(0));
				dmucDichvucl.NgayTao = new DateTime?(globalVariables.SysDate);
				dmucDichvucl.NguoiTao = globalVariables.UserName;
				dmucDichvucl.ChiDan = Utility.DoTrim(this.txtchidan.Text);
				dmucDichvucl.TrangThai = (this.chkTrangthai.Checked ? 1 : 0);
				dmucDichvucl.NhomInCls = Utility.sDbnull(this.cboNhomin.SelectedValue, "ALL");
				dmucDichvucl.NhomBaocao = Utility.sDbnull(this.cbonhombaocao.SelectedValue, "-1");
				dmucDichvucl.DonGia = this.nmrDongia.Value;
				dmucDichvucl.IsNew = true;
				dmucDichvucl.Save();
				this.ProcessData((int)dmucDichvucl.IdDichvu);
			}
			catch
			{
			}
		}

		// Token: 0x06001B29 RID: 6953 RVA: 0x00357744 File Offset: 0x00355944
		private void ProcessData(int id)
		{
			DataRow dataRow = this.dsService.NewRow();
			dataRow[VDmucDichvucl.Columns.IdDichvu] = id;
			dataRow[VDmucDichvucl.Columns.TenLoaidichvu] = Utility.sDbnull(this.cboServiceType.Text, "");
			dataRow[DmucDichvucl.Columns.NguoiTao] = globalVariables.UserName;
			dataRow[DmucDichvucl.Columns.NgayTao] = globalVariables.SysDate;
			dataRow[DmucDichvucl.Columns.IdDichvu] = Utility.Int32Dbnull(this.query.GetMax(DmucDichvucl.Columns.IdDichvu), -1);
			dataRow[DmucDichvucl.Columns.TenDichvu] = Utility.sDbnull(this.txtServiceName.Text, "");
			dataRow[DmucDichvucl.Columns.MaDichvu] = Utility.sDbnull(this.txtServiceCode.Text, "");
			dataRow[DmucDichvucl.Columns.TenBhyt] = Utility.sDbnull(this.txtTenBHYT.Text, "");
			dataRow[DmucDichvucl.Columns.MaBhyt] = Utility.sDbnull(this.txtMaBHYT.Text, "");
			dataRow[DmucDichvucl.Columns.HienthiChitiet] = (this.chkHaveDetail.Checked ? Convert.ToByte(1) : Convert.ToByte(0));
			dataRow[DmucDichvucl.Columns.DichvuKtc] = (this.chkHighTech.Checked ? Convert.ToInt16(1) : Convert.ToInt16(0));
			dataRow[DmucDichvucl.Columns.IdLoaidichvu] = Utility.sDbnull(this.cboServiceType.SelectedValue, "-1");
			dataRow[DmucDichvucl.Columns.SttHthi] = Utility.Int32Dbnull(this.txtServiceOrder.Text, 1);
			dataRow[DmucDichvucl.Columns.IdKhoaThuchien] = Utility.Int16Dbnull(this.cboDepartment.SelectedValue, -1);
			dataRow[DmucDichvucl.Columns.IdPhongThuchien] = Utility.Int16Dbnull(this.cboPhongthuchien.SelectedValue, -1);
			if (this.cboDepartment.SelectedIndex > 0)
			{
				dataRow[VDmucDichvucl.Columns.TenKhoaThuchien] = Utility.sDbnull(this.cboDepartment.Text);
			}
			else
			{
				dataRow[VDmucDichvucl.Columns.TenKhoaThuchien] = "";
			}
			if (this.cboPhongthuchien.SelectedIndex > 0)
			{
				dataRow[VDmucDichvucl.Columns.TenPhongThuchien] = Utility.sDbnull(this.cboPhongthuchien.Text);
			}
			else
			{
				dataRow[VDmucDichvucl.Columns.TenPhongThuchien] = "";
			}
			dataRow[DmucDichvucl.Columns.TrangThai] = (this.chkTrangthai.Checked ? 1 : 0);
			dataRow[DmucDichvucl.Columns.NhomBaocao] = Utility.sDbnull(this.cbonhombaocao.SelectedValue, "-1");
			dataRow[VDmucDichvucl.Columns.TenNhombaocaoDichvu] = Utility.sDbnull(this.cbonhombaocao.Text, "");
			dataRow[VDmucDichvucl.Columns.TenNhominphieucls] = Utility.sDbnull(this.cbonhombaocao.Text, "");
			dataRow[DmucDichvucl.Columns.NhomInCls] = Utility.sDbnull(this.cboNhomin.SelectedValue, "ALL");
			dataRow[DmucDichvucl.Columns.DonGia] = this.nmrDongia.Value;
			dataRow[DmucDichvucl.Columns.NhomInphoiBHYT] = this.txtNhominphoiBHYT.myCode;
			dataRow[DmucDichvucl.Columns.MaDonvichitieu] = this.txtDonvitinh.myCode;
			dataRow[DmucDichvucl.Columns.MaQuychuanSosanh] = this.txtQuychuan.myCode;
			dataRow[DmucDichvucl.Columns.SongayTraketqua] = (byte)Utility.DecimaltoDbnull(this.txtSongaytraKQ.Text, 0);
			dataRow[DmucDichvucl.Columns.ThetichToithieu] = (int)Utility.DecimaltoDbnull(this.txtThetichtoithieu.Text, 0);
			dataRow[DmucDichvucl.Columns.TinhthetichTheochitieu] = Utility.Bool2byte(this.chkTinhthetichtheochitieu.Checked);
			dataRow[DmucDichvucl.Columns.CoSosanh] = Utility.Bool2byte(this.chkCososanh.Checked);
			dataRow[DmucDichvucl.Columns.LaDvuKiemnghiem] = Utility.Bool2byte(this.chkKiemnghiem.Checked);
			this.dsService.Rows.Add(dataRow);
			this.dsService.AcceptChanges();
			Utility.GotoNewRowJanus(this.grdService, DmucDichvucl.Columns.IdDichvu, id.ToString());
			base.Close();
		}

		// Token: 0x06001B2A RID: 6954 RVA: 0x00357BE0 File Offset: 0x00355DE0
		private string getNhominCLS(int index)
		{
			string result;
			switch (index)
			{
			case 0:
				result = "XN";
				break;
			case 1:
				result = "XQ";
				break;
			case 2:
				result = "SA";
				break;
			case 3:
				result = "DIEN_TIM";
				break;
			case 4:
				result = "NS";
				break;
			case 5:
				result = "DIEN_NAODO";
				break;
			default:
				result = "XN";
				break;
			}
			return result;
		}

		// Token: 0x06001B2B RID: 6955 RVA: 0x00357C4C File Offset: 0x00355E4C
		private int getselectedIndex(string strNhomin)
		{
			switch (strNhomin)
			{
			case "XN":
				return 0;
			case "XQ":
				return 1;
			case "SA":
				return 2;
			case "DIEN_TIM":
				return 3;
			case "NS":
				return 4;
			case "DIEN_NAODO":
				return 5;
			}
			return 0;
		}

		// Token: 0x06001B2C RID: 6956 RVA: 0x00357D10 File Offset: 0x00355F10
		private new void Update()
		{
			new Update(DmucDichvucl.Schema).Set(DmucDichvucl.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(DmucDichvucl.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(DmucDichvucl.Columns.DonGia).EqualTo(Utility.DecimaltoDbnull(this.nmrDongia.Value, 0)).Set(DmucDichvucl.Columns.TenDichvu).EqualTo(Utility.sDbnull(this.txtServiceName.Text, "")).Set(DmucDichvucl.Columns.MaDichvu).EqualTo(Utility.sDbnull(this.txtServiceCode.Text, "")).Set(DmucDichvucl.Columns.TenBhyt).EqualTo(Utility.sDbnull(this.txtTenBHYT.Text, "")).Set(DmucDichvucl.Columns.MaBhyt).EqualTo(Utility.sDbnull(this.txtMaBHYT.Text, "")).Set(DmucDichvucl.Columns.MotaThem).EqualTo(Utility.sDbnull(this.txtDesc.Text, "")).Set(DmucDichvucl.Columns.IdLoaidichvu).EqualTo(Utility.sDbnull(this.cboServiceType.SelectedValue, "-1")).Set(DmucDichvucl.Columns.TrangThai).EqualTo(this.chkTrangthai.Checked ? 1 : 0).Set(DmucDichvucl.Columns.HienthiChitiet).EqualTo(this.chkHaveDetail.Checked ? 1 : 0).Set(DmucDichvucl.Columns.SttHthi).EqualTo(Utility.Int16Dbnull(this.txtServiceOrder.Text, 0)).Set(DmucDichvucl.Columns.IdKhoaThuchien).EqualTo(Utility.Int16Dbnull(this.cboDepartment.SelectedValue, -1)).Set(DmucDichvucl.Columns.IdPhongThuchien).EqualTo(Utility.Int16Dbnull(this.cboPhongthuchien.SelectedValue, -1)).Set(DmucDichvucl.Columns.DichvuKtc).EqualTo(this.chkHighTech.Checked ? 1 : 0).Set(DmucDichvucl.Columns.ChiDan).EqualTo(Utility.DoTrim(this.txtchidan.Text)).Set(DmucDichvucl.Columns.NhomBaocao).EqualTo(Utility.sDbnull(this.cbonhombaocao.SelectedValue, "-1")).Set(DmucDichvucl.Columns.MaDonvichitieu).EqualTo(this.txtDonvitinh.myCode).Set(DmucDichvucl.Columns.MaQuychuanSosanh).EqualTo(this.txtQuychuan.myCode).Set(DmucDichvucl.Columns.NhomInphoiBHYT).EqualTo(this.txtNhominphoiBHYT.myCode).Set(DmucDichvucl.Columns.SongayTraketqua).EqualTo((byte)Utility.DecimaltoDbnull(this.txtSongaytraKQ.Text, 0)).Set(DmucDichvucl.Columns.ThetichToithieu).EqualTo((int)Utility.DecimaltoDbnull(this.txtThetichtoithieu.Text, 0)).Set(DmucDichvucl.Columns.TinhthetichTheochitieu).EqualTo(Utility.Bool2byte(this.chkTinhthetichtheochitieu.Checked)).Set(DmucDichvucl.Columns.CoSosanh).EqualTo(Utility.Bool2byte(this.chkCososanh.Checked)).Set(DmucDichvucl.Columns.LaDvuKiemnghiem).EqualTo(Utility.Bool2byte(this.chkKiemnghiem.Checked)).Set(DmucDichvucl.Columns.NhomInCls).EqualTo(Utility.sDbnull(this.cboNhomin.SelectedValue, "ALL")).Where(DmucDichvucl.Columns.IdDichvu).IsEqualTo(Utility.Int32Dbnull(this.txtID.Text, -1)).Execute();
			this.ProcessData1();
		}

		// Token: 0x06001B2D RID: 6957 RVA: 0x00358104 File Offset: 0x00356304
		private void ProcessData1()
		{
			DataRow[] array = this.dsService.Select(DmucDichvucl.Columns.IdDichvu + "=" + this.txtID.Text);
			if (array.Length > 0)
			{
				if (array[0][DmucDichvucl.Columns.IdDichvu].ToString().Equals(this.txtID.Text))
				{
					array[0][DmucDichvucl.Columns.NguoiSua] = globalVariables.UserName;
					array[0][DmucDichvucl.Columns.NgaySua] = globalVariables.SysDate;
					array[0][DmucDichvucl.Columns.TrangThai] = (this.chkTrangthai.Checked ? 1 : 0);
					array[0][DmucDichvucl.Columns.NhomBaocao] = Utility.sDbnull(this.cbonhombaocao.SelectedValue, "-1");
					array[0][VDmucDichvucl.Columns.TenNhombaocaoDichvu] = Utility.sDbnull(this.cbonhombaocao.Text, "");
					array[0][VDmucDichvucl.Columns.TenNhominphieucls] = Utility.sDbnull(this.cboNhomin.Text, "");
					array[0][DmucDichvucl.Columns.NhomInCls] = Utility.sDbnull(this.cboNhomin.SelectedValue, "ALL");
					array[0][DmucDichvucl.Columns.DonGia] = Utility.DecimaltoDbnull(this.nmrDongia.Value, 0);
					array[0][DmucDichvucl.Columns.TenDichvu] = Utility.sDbnull(this.txtServiceName.Text, "");
					array[0][DmucDichvucl.Columns.TenBhyt] = Utility.sDbnull(this.txtTenBHYT.Text, "");
					array[0][DmucDichvucl.Columns.MaDichvu] = Utility.sDbnull(this.txtServiceCode.Text, "");
					array[0][DmucDichvucl.Columns.MaBhyt] = Utility.sDbnull(this.txtMaBHYT.Text, "");
					array[0][DmucDichvucl.Columns.MotaThem] = Utility.sDbnull(this.txtDesc.Text, "");
					array[0][DmucDichvucl.Columns.IdLoaidichvu] = Utility.sDbnull(this.cboServiceType.SelectedValue, "-1");
					array[0][DmucDichvucl.Columns.HienthiChitiet] = (this.chkHaveDetail.Checked ? 1 : 0);
					array[0][DmucDichvucl.Columns.SttHthi] = Utility.Int16Dbnull(this.txtServiceOrder.Text, 0);
					array[0][DmucDichvucl.Columns.DichvuKtc] = (this.chkHighTech.Checked ? 1 : 0);
					array[0][VDmucDichvucl.Columns.TenLoaidichvu] = Utility.sDbnull(this.cboServiceType.Text, "");
					array[0][DmucDichvucl.Columns.IdKhoaThuchien] = Utility.Int16Dbnull(this.cboDepartment.SelectedValue, -1);
					array[0][DmucDichvucl.Columns.IdPhongThuchien] = Utility.Int16Dbnull(this.cboPhongthuchien.SelectedValue, -1);
					array[0][DmucDichvucl.Columns.ChiDan] = Utility.DoTrim(this.txtchidan.Text);
					if (this.cboDepartment.SelectedIndex > 0)
					{
						array[0][VDmucDichvucl.Columns.TenKhoaThuchien] = Utility.sDbnull(this.cboDepartment.Text);
					}
					else
					{
						array[0][VDmucDichvucl.Columns.TenKhoaThuchien] = "";
					}
					if (this.cboDepartment.SelectedIndex > 0)
					{
						array[0][VDmucDichvucl.Columns.TenPhongThuchien] = Utility.sDbnull(this.cboPhongthuchien.Text);
					}
					else
					{
						array[0][VDmucDichvucl.Columns.TenPhongThuchien] = "";
					}
					array[0][DmucDichvucl.Columns.NhomInphoiBHYT] = this.txtNhominphoiBHYT.myCode;
					array[0][DmucDichvucl.Columns.MaDonvichitieu] = this.txtDonvitinh.myCode;
					array[0][DmucDichvucl.Columns.MaQuychuanSosanh] = this.txtQuychuan.myCode;
					array[0][DmucDichvucl.Columns.SongayTraketqua] = (byte)Utility.DecimaltoDbnull(this.txtSongaytraKQ.Text, 0);
					array[0][DmucDichvucl.Columns.ThetichToithieu] = (int)Utility.DecimaltoDbnull(this.txtThetichtoithieu.Text, 0);
					array[0][DmucDichvucl.Columns.TinhthetichTheochitieu] = Utility.Bool2byte(this.chkTinhthetichtheochitieu.Checked);
					array[0][DmucDichvucl.Columns.LaDvuKiemnghiem] = Utility.Bool2byte(this.chkKiemnghiem.Checked);
					array[0][DmucDichvucl.Columns.CoSosanh] = Utility.Bool2byte(this.chkCososanh.Checked);
				}
			}
			this.dsService.AcceptChanges();
			base.Close();
		}

		// Token: 0x06001B2E RID: 6958 RVA: 0x00358610 File Offset: 0x00356810
		private void txtServiceName_LostFocus(object sender, EventArgs e)
		{
			if (Utility.DoTrim(this.txtTenBHYT.Text) == "")
			{
				this.txtTenBHYT.Text = this.txtServiceName.Text;
			}
		}

		// Token: 0x06001B2F RID: 6959 RVA: 0x00358656 File Offset: 0x00356856
		private void txtServicePrice_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		// Token: 0x06001B30 RID: 6960 RVA: 0x00358659 File Offset: 0x00356859
		private void cmdClear_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			this.ClearControl();
		}

		// Token: 0x06001B31 RID: 6961 RVA: 0x00358663 File Offset: 0x00356863
		private void cmdGhi_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x04002C4C RID: 11340
		public GridEX grdService;

		// Token: 0x04002C4D RID: 11341
		private DataTable m_dtLoaiDichvuCLS = new DataTable();

		// Token: 0x04002C4E RID: 11342
		public DataRow drServiceInfo;

		// Token: 0x04002C4F RID: 11343
		public DataTable dsService = new DataTable();

		// Token: 0x04002C50 RID: 11344
		public action em_Action = action.Insert;

		// Token: 0x04002C51 RID: 11345
		private bool m_blnLoaded = false;

		// Token: 0x04002C52 RID: 11346
		private DataTable m_dtNhomDichVu;

		// Token: 0x04002C53 RID: 11347
		private DataTable m_dtKhoaChucNang = new DataTable();

		// Token: 0x04002C54 RID: 11348
		private Query query = DmucDichvucl.CreateQuery();
	}
}
