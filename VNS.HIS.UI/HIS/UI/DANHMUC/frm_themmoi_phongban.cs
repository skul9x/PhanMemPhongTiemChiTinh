using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using MaskedTextBox;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200010D RID: 269
	public partial class frm_themmoi_phongban : Form
	{
		// Token: 0x06001C21 RID: 7201 RVA: 0x0037475C File Offset: 0x0037295C
		public frm_themmoi_phongban()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.txtDepartment_Name.LostFocus += this.txtDepartment_Name_LostFocus;
			base.KeyPreview = true;
			base.KeyDown += this.frm_themmoi_phongban_KeyDown;
			this.txtDepartment_Code.CharacterCasing = CharacterCasing.Upper;
			this.txtDonvitinh._OnShowData += this.txtDonvitinh__OnShowData;
		}

		// Token: 0x06001C22 RID: 7202 RVA: 0x00374814 File Offset: 0x00372A14
		private void txtDonvitinh__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG("DONVITINH");
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtDonvitinh.myCode;
				this.txtDonvitinh.Init();
				this.txtDonvitinh.SetCode(myCode);
				this.txtDonvitinh.Focus();
			}
		}

		// Token: 0x06001C23 RID: 7203 RVA: 0x00374871 File Offset: 0x00372A71
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001C24 RID: 7204 RVA: 0x0037487C File Offset: 0x00372A7C
		private void frm_themmoi_phongban_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdThoat.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdGhi.PerformClick();
			}
		}

		// Token: 0x06001C25 RID: 7205 RVA: 0x003748EC File Offset: 0x00372AEC
		private void frm_themmoi_phongban_Load(object sender, EventArgs e)
		{
			this.BindParent_ID();
			this.txtDonvitinh.Init();
			this.cboParent_ID.SelectedIndex = 0;
			if (this.m_enAction == action.Update)
			{
				this.GetData();
			}
			if (string.IsNullOrEmpty(this.txtID.Text))
			{
				this.txtintOrder.Text = Utility.sDbnull(new Select(new Aggregate[]
				{
					Aggregate.Max(DmucKhoaphong.Columns.SttHthi)
				}).From(DmucKhoaphong.Schema).ExecuteScalar<int>() + 1);
			}
		}

		// Token: 0x06001C26 RID: 7206 RVA: 0x0037498C File Offset: 0x00372B8C
		private void cmdGhi_Click(object sender, EventArgs e)
		{
			if (this.isValidData())
			{
				switch (this.m_enAction)
				{
				case action.Insert:
					this.Insert();
					break;
				case action.Update:
					this.Update();
					break;
				}
				base.Close();
			}
		}

		// Token: 0x06001C27 RID: 7207 RVA: 0x003749D8 File Offset: 0x00372BD8
		private void Insert()
		{
			try
			{
				short num = this.CreateDepartment();
				if (num > 0)
				{
					this.ProcessData(this.chkParent.Checked ? Utility.Int32Dbnull(this.cboParent_ID.SelectedValue, 0) : 0);
				}
				else
				{
					Utility.ShowMsg("Lỗi trong quá trình cập nhập thông tin");
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001C28 RID: 7208 RVA: 0x00374A5C File Offset: 0x00372C5C
		private void ProcessData(int Parent_ID)
		{
			int num = Utility.Int32Dbnull(this.m_Query.GetMax(DmucKhoaphong.Columns.IdKhoaphong));
			DataRow dataRow = this.dsDepartment.NewRow();
			dataRow[DmucKhoaphong.Columns.IdKhoaphong] = num;
			dataRow[DmucKhoaphong.Columns.MaPhongStt] = Utility.sDbnull(this.txtMaphongXepStt.Text);
			dataRow[DmucKhoaphong.Columns.ChiDan] = Utility.sDbnull(this.txtPhong_Thien.Text);
			dataRow["ten_khoaphong_captren"] = (this.chkParent.Checked ? this.cboParent_ID.Text : "CÁC KHOA");
			dataRow[DmucKhoaphong.Columns.TenKhoaphong] = this.txtDepartment_Name.Text;
			dataRow[DmucKhoaphong.Columns.MaKhoaphong] = this.txtDepartment_Code.Text;
			dataRow[DmucKhoaphong.Columns.NoitruNgoaitru] = (this.optNgoaitru.Checked ? "NGOAI" : (this.optNoitru.Checked ? "NOI" : "CAHAI"));
			dataRow[DmucKhoaphong.Columns.KieuKhoaphong] = (this.optPhong.Checked ? "PHONG" : "KHOA");
			dataRow["ten_kieukhoaphong"] = (this.optPhong.Checked ? "Phòng" : "Khoa");
			dataRow[DmucKhoaphong.Columns.MotaThem] = this.txtDesc.Text;
			dataRow[DmucKhoaphong.Columns.SttHthi] = this.txtintOrder.Value;
			dataRow[DmucKhoaphong.Columns.MaCha] = Parent_ID;
			dataRow[DmucKhoaphong.Columns.DonGia] = Utility.DecimaltoDbnull(this.txtDeptFee.Text, 0);
			dataRow[DmucKhoaphong.Columns.TamUng] = Utility.DecimaltoDbnull(this.txtTIEN_TAM_UNG.Text, 0);
			dataRow[DmucKhoaphong.Columns.NgayTao] = globalVariables.SysDate;
			dataRow[DmucKhoaphong.Columns.NguoiTao] = globalVariables.UserName;
			dataRow[DmucKhoaphong.Columns.LaKhoacapcuu] = (this.chkKhoaCapCuu.Checked ? 1 : 0);
			dataRow[DmucKhoaphong.Columns.MaDonvitinh] = this.txtDonvitinh.myCode;
			dataRow[DmucKhoaphong.Columns.PhongChucnang] = (this.optChucnang.Checked ? 1 : 0);
			dataRow["ten_donvitinh"] = this.txtDonvitinh.Text;
			this.dsDepartment.Rows.Add(dataRow);
			this.dsDepartment.AcceptChanges();
		}

		// Token: 0x06001C29 RID: 7209 RVA: 0x00374D04 File Offset: 0x00372F04
		private short CreateDepartment()
		{
			short result;
			try
			{
				DmucKhoaphong dmucKhoaphong = new DmucKhoaphong();
				dmucKhoaphong.MaKhoaphong = this.txtDepartment_Code.Text;
				dmucKhoaphong.SttHthi = Utility.Int16Dbnull(this.txtintOrder.Value, 0);
				dmucKhoaphong.TenKhoaphong = this.txtDepartment_Name.Text;
				dmucKhoaphong.DonGia = new decimal?(Utility.DecimaltoDbnull(this.txtDeptFee.Text, 0));
				dmucKhoaphong.MotaThem = Utility.sDbnull(this.txtDesc.Text, "");
				dmucKhoaphong.NoitruNgoaitru = (this.optNgoaitru.Checked ? "NGOAI" : (this.optNoitru.Checked ? "NOI" : "CAHAI"));
				dmucKhoaphong.MaCha = new short?(this.chkParent.Checked ? Utility.Int16Dbnull(this.cboParent_ID.SelectedValue, -1) : 0);
				dmucKhoaphong.TamUng = new decimal?(Utility.DecimaltoDbnull(this.txtTIEN_TAM_UNG.Text, 0));
				dmucKhoaphong.MaDonvitinh = this.txtDonvitinh.myCode;
				dmucKhoaphong.NgayTao = new DateTime?(globalVariables.SysDate);
				dmucKhoaphong.NguoiTao = globalVariables.UserName;
				dmucKhoaphong.MaPhongStt = Utility.sDbnull(this.txtMaphongXepStt.Text);
				dmucKhoaphong.ChiDan = Utility.sDbnull(this.txtPhong_Thien.Text);
				dmucKhoaphong.KieuKhoaphong = (this.optPhong.Checked ? "PHONG" : "KHOA");
				dmucKhoaphong.PhongChucnang = new byte?(this.optChucnang.Checked ? 1 : 0);
				dmucKhoaphong.LaKhoacapcuu = new byte?(this.chkKhoaCapCuu.Checked ? 1 : 0);
				dmucKhoaphong.IsNew = true;
				dmucKhoaphong.Save();
				result = dmucKhoaphong.IdKhoaphong;
			}
			catch
			{
				result = -1;
			}
			return result;
		}

		// Token: 0x06001C2A RID: 7210 RVA: 0x00374F24 File Offset: 0x00373124
		private new void Update()
		{
			try
			{
				int num = new Update(DmucKhoaphong.Schema).Set(DmucKhoaphong.Columns.MaPhongStt).EqualTo(Utility.sDbnull(this.txtMaphongXepStt.Text)).Set(DmucKhoaphong.Columns.ChiDan).EqualTo(this.txtPhong_Thien.Text).Set(DmucKhoaphong.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(DmucKhoaphong.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(DmucKhoaphong.Columns.TenKhoaphong).EqualTo(this.txtDepartment_Name.Text).Set(DmucKhoaphong.Columns.LaKhoacapcuu).EqualTo(this.chkKhoaCapCuu.Checked ? 1 : 0).Set(DmucKhoaphong.Columns.MaKhoaphong).EqualTo(this.txtDepartment_Code.Text).Set(DmucKhoaphong.Columns.PhongChucnang).EqualTo(this.optChucnang.Checked ? 1 : 0).Set(DmucKhoaphong.Columns.KieuKhoaphong).EqualTo(this.optPhong.Checked ? "PHONG" : "KHOA").Set(DmucKhoaphong.Columns.NoitruNgoaitru).EqualTo(this.optNgoaitru.Checked ? "NGOAI" : (this.optNoitru.Checked ? "NOI" : "CAHAI")).Set(DmucKhoaphong.Columns.SttHthi).EqualTo(this.txtintOrder.Value).Set(DmucKhoaphong.Columns.MotaThem).EqualTo(this.txtDesc.Text).Set(DmucKhoaphong.Columns.MaCha).EqualTo(this.chkParent.Checked ? Utility.Int32Dbnull(this.cboParent_ID.SelectedValue, -1) : 0).Set(DmucKhoaphong.Columns.DonGia).EqualTo(Utility.DecimaltoDbnull(this.txtDeptFee.Text, 0)).Set(DmucKhoaphong.Columns.TamUng).EqualTo(Utility.DecimaltoDbnull(this.txtTIEN_TAM_UNG.Text, 0)).Set(DmucKhoaphong.Columns.MaDonvitinh).EqualTo(this.txtDonvitinh.myCode).Where(DmucKhoaphong.Columns.IdKhoaphong).IsEqualTo(Utility.Int32Dbnull(this.txtID.Text, -1)).Execute();
				if (num > 0)
				{
					foreach (object obj in this.dsDepartment.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataRow[DmucKhoaphong.Columns.IdKhoaphong].ToString() == Utility.sDbnull(this.txtID.Text, -1))
						{
							dataRow[DmucKhoaphong.Columns.MaPhongStt] = Utility.sDbnull(this.txtMaphongXepStt.Text);
							dataRow[DmucKhoaphong.Columns.ChiDan] = Utility.sDbnull(this.txtPhong_Thien.Text);
							dataRow[DmucKhoaphong.Columns.NgaySua] = globalVariables.SysDate;
							dataRow[DmucKhoaphong.Columns.NguoiSua] = globalVariables.UserName;
							dataRow[DmucKhoaphong.Columns.TenKhoaphong] = Utility.sDbnull(this.txtDepartment_Name.Text, "");
							dataRow[DmucKhoaphong.Columns.MaKhoaphong] = Utility.sDbnull(this.txtDepartment_Code.Text, "");
							dataRow[DmucKhoaphong.Columns.LaKhoacapcuu] = (this.chkKhoaCapCuu.Checked ? 1 : 0);
							dataRow[DmucKhoaphong.Columns.NoitruNgoaitru] = (this.optNgoaitru.Checked ? "NGOAI" : (this.optNoitru.Checked ? "NOI" : "CAHAI"));
							dataRow[DmucKhoaphong.Columns.SttHthi] = Utility.Int32Dbnull(this.txtintOrder.Text, 0);
							dataRow[DmucKhoaphong.Columns.MaCha] = (this.chkParent.Checked ? Utility.Int32Dbnull(this.cboParent_ID.SelectedValue, -1) : 0);
							dataRow[DmucKhoaphong.Columns.DonGia] = Utility.DecimaltoDbnull(this.txtDeptFee.Text, 0);
							dataRow[DmucKhoaphong.Columns.MotaThem] = Utility.sDbnull(this.txtDesc.Text, "");
							dataRow[DmucKhoaphong.Columns.TamUng] = Utility.DecimaltoDbnull(this.txtTIEN_TAM_UNG.Text, 0);
							dataRow[DmucKhoaphong.Columns.KieuKhoaphong] = (this.optPhong.Checked ? "PHONG" : "KHOA");
							dataRow[DmucKhoaphong.Columns.MaDonvitinh] = this.txtDonvitinh.myCode;
							dataRow[DmucKhoaphong.Columns.PhongChucnang] = (this.optChucnang.Checked ? 1 : 0);
							dataRow["ten_donvitinh"] = this.txtDonvitinh.Text;
							dataRow["ten_kieukhoaphong"] = (this.optPhong.Checked ? "Phòng" : "Khoa");
							dataRow["ten_khoaphong_captren"] = (this.chkParent.Checked ? this.cboParent_ID.Text : "CÁC KHOA");
							break;
						}
					}
					this.dsDepartment.AcceptChanges();
				}
				else
				{
					Utility.ShowMsg("Lỗi trong quá trình cập nhập thông tin ");
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001C2B RID: 7211 RVA: 0x00375538 File Offset: 0x00373738
		private void txtDeptFee_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001C2C RID: 7212 RVA: 0x0037553B File Offset: 0x0037373B
		private void txtDeptFee_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x0037553E File Offset: 0x0037373E
		private void chkParent_CheckedChanged(object sender, EventArgs e)
		{
			this.cboParent_ID.Enabled = this.chkParent.Checked;
		}

		// Token: 0x06001C2E RID: 7214 RVA: 0x00375558 File Offset: 0x00373758
		private void txtDepartment_Name_LostFocus(object sender, EventArgs e)
		{
			this.txtDepartment_Name.Text = Utility.chuanhoachuoi(this.txtDepartment_Name.Text);
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x00375577 File Offset: 0x00373777
		private void txtTIEN_TAM_UNG_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x0037557A File Offset: 0x0037377A
		private void txtTIEN_TAM_UNG_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		// Token: 0x06001C31 RID: 7217 RVA: 0x0037557D File Offset: 0x0037377D
		private void cboParent_ID_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001C32 RID: 7218 RVA: 0x00375580 File Offset: 0x00373780
		private void BindParent_ID()
		{
			this.dtDepartment = new Select().From(DmucKhoaphong.Schema).Where(DmucKhoaphong.Columns.MaCha).IsEqualTo(0).OrderDesc(new string[]
			{
				DmucKhoaphong.Columns.SttHthi
			}).ExecuteDataSet().Tables[0];
			DataBinding.BindDataCombox(this.cboParent_ID, this.dtDepartment, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong);
		}

		// Token: 0x06001C33 RID: 7219 RVA: 0x003755FC File Offset: 0x003737FC
		private bool isValidData()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			bool result;
			if (string.IsNullOrEmpty(this.txtDepartment_Code.Text.Trim()))
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập mã khoa phòng", true);
				this.txtDepartment_Code.Focus();
				result = false;
			}
			else
			{
				SqlQuery sqlQuery = new Select().From(DmucKhoaphong.Schema).Where(DmucKhoaphong.Columns.MaKhoaphong).IsEqualTo(Utility.DoTrim(this.txtDepartment_Code.Text));
				if (this.m_enAction == action.Update)
				{
					sqlQuery.And(DmucKhoaphong.Columns.IdKhoaphong).IsNotEqualTo(Utility.Int32Dbnull(this.txtID.Text, -1));
				}
				if (sqlQuery.GetRecordCount() > 0)
				{
					Utility.SetMsg(this.lblMsg, "Đã tồn tại khoa phòng có mã " + Utility.DoTrim(this.txtDepartment_Code.Text) + ". Mời bạn nhập mã khác", true);
					this.txtDepartment_Code.Focus();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtDepartment_Name.Text.Trim()))
				{
					Utility.SetMsg(this.lblMsg, "Bạn phải nhập tên khoa phòng", true);
					this.txtDepartment_Name.Focus();
					result = false;
				}
				else
				{
					if (this.chkParent.Checked)
					{
						if (this.cboParent_ID.SelectedIndex <= 0)
						{
							Utility.SetMsg(this.lblMsg, "Bạn phải chọn khoa/phòng cấp trên", true);
							this.cboParent_ID.Focus();
							return false;
						}
					}
					if (this.txtDonvitinh.myCode == "-1")
					{
						Utility.SetMsg(this.lblMsg, "Bạn phải chọn đơn vị tính", true);
						this.txtDonvitinh.Focus();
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

		// Token: 0x06001C34 RID: 7220 RVA: 0x003757E8 File Offset: 0x003739E8
		private void GetData()
		{
			DmucKhoaphong dmucKhoaphong = ReadOnlyRecord<DmucKhoaphong>.FetchByID(Utility.Int32Dbnull(this.txtID.Text, -1));
			if (dmucKhoaphong != null)
			{
				this.txtDepartment_Code.Text = dmucKhoaphong.MaKhoaphong;
				this.txtDepartment_Name.Text = dmucKhoaphong.TenKhoaphong;
				this.txtintOrder.Text = Utility.sDbnull(dmucKhoaphong.SttHthi);
				this.chkParent.Checked = !(dmucKhoaphong.MaCha.ToString() == "0");
				this.cboParent_ID.SelectedIndex = Utility.GetSelectedIndex(this.cboParent_ID, Utility.sDbnull(dmucKhoaphong.MaCha, "-1"));
				this.txtDesc.Text = Utility.sDbnull(dmucKhoaphong.MotaThem, "");
				this.optPhong.Checked = (dmucKhoaphong.KieuKhoaphong == "PHONG");
				if (dmucKhoaphong.NoitruNgoaitru == "NOI")
				{
					this.optNoitru.Checked = true;
				}
				else if (dmucKhoaphong.NoitruNgoaitru == "NGOAI")
				{
					this.optNgoaitru.Checked = true;
				}
				else
				{
					this.optKhac.Checked = true;
				}
				if (dmucKhoaphong.PhongChucnang == 1)
				{
					this.optChucnang.Checked = true;
				}
				else
				{
					this.optChuyenmon.Checked = true;
				}
				this.txtTIEN_TAM_UNG.Text = Utility.sDbnull(dmucKhoaphong.TamUng, 0);
				this.txtDeptFee.Text = Utility.sDbnull(dmucKhoaphong.DonGia, "0");
				this.chkKhoaCapCuu.Checked = (Utility.Int32Dbnull(dmucKhoaphong.LaKhoacapcuu, 0) == 1);
				this.txtDonvitinh.SetCode(dmucKhoaphong.MaDonvitinh);
				this.txtMaphongXepStt.Text = Utility.sDbnull(dmucKhoaphong.MaPhongStt);
				this.txtPhong_Thien.Text = Utility.sDbnull(dmucKhoaphong.ChiDan);
			}
		}

		// Token: 0x04002E13 RID: 11795
		private readonly Query m_Query = DmucKhoaphong.CreateQuery();

		// Token: 0x04002E14 RID: 11796
		public DataRow drDepartment;

		// Token: 0x04002E15 RID: 11797
		public DataTable dsDepartment = new DataTable();

		// Token: 0x04002E16 RID: 11798
		public DataGridView grdList = new DataGridView();

		// Token: 0x04002E17 RID: 11799
		public action m_enAction = action.Insert;

		// Token: 0x04002E18 RID: 11800
		private DataTable dtDepartment = new DataTable();
	}
}
