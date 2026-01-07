using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.UI;
using MaskedTextBox;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200010B RID: 267
	public partial class frm_themmoi_dichvu_kcb : Form
	{
		// Token: 0x06001BF3 RID: 7155 RVA: 0x0036EECC File Offset: 0x0036D0CC
		public frm_themmoi_dichvu_kcb()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.cboRoomDept.SelectedIndexChanged += this.cboRoomDept_SelectedIndexChanged;
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06001BF4 RID: 7156 RVA: 0x0036EF60 File Offset: 0x0036D160
		public TextBox _txtInsObject_ID
		{
			get
			{
				return this.txtInsObject_ID;
			}
		}

		// Token: 0x06001BF5 RID: 7157 RVA: 0x0036EF78 File Offset: 0x0036D178
		private void frm_themmoi_dichvu_kcb_Load(object sender, EventArgs e)
		{
			this.InitData();
			if (this.m_enAction == action.Update)
			{
				this.GetData();
			}
			else
			{
				this.nmrSTT.Value = Utility.DecimaltoDbnull(DmucDichvucl.CreateQuery().GetMax(DmucDichvukcb.Columns.SttHthi), 0);
			}
			this.m_blnLoaded = true;
		}

		// Token: 0x06001BF6 RID: 7158 RVA: 0x0036EFD8 File Offset: 0x0036D1D8
		private void frm_themmoi_dichvu_kcb_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdSave.PerformClick();
			}
		}

		// Token: 0x06001BF7 RID: 7159 RVA: 0x0036F048 File Offset: 0x0036D248
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001BF8 RID: 7160 RVA: 0x0036F052 File Offset: 0x0036D252
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.PerformAction();
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x0036F05C File Offset: 0x0036D25C
		private void PerformAction()
		{
			switch (this.m_enAction)
			{
			case action.Insert:
				if (this.IsValidData())
				{
					this.PerformActionInsert();
				}
				break;
			case action.Update:
				if (this.IsValidData())
				{
					this.PerformActionUpdate();
				}
				break;
			}
		}

		// Token: 0x06001BFA RID: 7162 RVA: 0x0036F0AC File Offset: 0x0036D2AC
		private void InitData()
		{
			try
			{
				this.dtDept = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				DataTable dataTable = new DmucKieukhamCollection().Load().ToDataTable();
				this.cboLoaiKham.DataSource = dataTable.DefaultView;
				this.cboLoaiKham.ValueMember = DmucDichvukcb.Columns.IdKieukham;
				this.cboLoaiKham.DisplayMember = DmucKieukham.Columns.TenKieukham;
				this.v_ObjectTypeList = new Select().From(DmucDoituongkcb.Schema).ExecuteDataSet().Tables[0];
				DataBinding.BindDataCombox(this.cboDoituong, this.v_ObjectTypeList, DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb);
				this.BindDepartment();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x0036F188 File Offset: 0x0036D388
		private void BindStaffList(int departmentID)
		{
			try
			{
				DataTable dataTable = THU_VIEN_CHUNG.Laydanhsachnhanvienthuockhoa(departmentID);
				Utility.AddColumnAlltoDataTable(ref dataTable, DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.TenNhanvien, "====Chọn====");
				dataTable.DefaultView.Sort = DmucNhanvien.Columns.IdNhanvien + " ASC";
				this.cboBacSy.DataSource = dataTable.DefaultView;
				this.cboBacSy.ValueMember = DmucNhanvien.Columns.IdNhanvien;
				this.cboBacSy.DisplayMember = DmucNhanvien.Columns.TenNhanvien;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x0036F234 File Offset: 0x0036D434
		private void BindDepartment()
		{
			DataBinding.BindDataCombox(this.cboDepartment1, this.dtDept, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong);
			if (this.cboDepartment1.Items.Count >= 0)
			{
				this.BindRoomDept(Utility.Int32Dbnull(this.cboDepartment1.SelectedValue, -1));
			}
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x0036F294 File Offset: 0x0036D494
		private void BindRoomDept(int Dept_Id)
		{
			DataTable dataTable = THU_VIEN_CHUNG.Laydanhsachphongthuockhoa(Dept_Id, 0);
			Utility.AddColumnAlltoDataTable(ref dataTable, DmucDichvukcb.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "====Chọn====");
			this.cmdSave.Enabled = (dataTable.Rows.Count > 0);
			dataTable.DefaultView.Sort = DmucKhoaphong.Columns.TenKhoaphong + " ASC";
			this.cboRoomDept.DataSource = dataTable.DefaultView;
			this.cboRoomDept.ValueMember = DmucKhoaphong.Columns.IdKhoaphong;
			this.cboRoomDept.DisplayMember = DmucKhoaphong.Columns.TenKhoaphong;
		}

		// Token: 0x06001BFE RID: 7166 RVA: 0x0036F32C File Offset: 0x0036D52C
		private void PerformActionInsert()
		{
			DmucDichvukcb dmucDichvukcb = new DmucDichvukcb();
			dmucDichvukcb.MaDichvukcb = Utility.sDbnull(this.txtCode.Text.Trim(), "");
			dmucDichvukcb.MaBhyt = Utility.sDbnull(this.txtMaBhyt.Text.Trim(), "");
			dmucDichvukcb.MaGia = Utility.sDbnull(this.txtmagiabhyt.Text.Trim(), "");
			dmucDichvukcb.HoatDong = new bool?(this.chkhoatdong.Checked);
			dmucDichvukcb.TenDichvukcb = Utility.sDbnull(this.txtName.Text, "");
			dmucDichvukcb.IdKieukham = Utility.Int16Dbnull(this.cboLoaiKham.SelectedValue, -1);
			dmucDichvukcb.IdKhoaphong = Utility.Int16Dbnull(this.cboDepartment1.SelectedValue, -1);
			dmucDichvukcb.IdBacsy = Convert.ToInt16((int)((this.cboBacSy.Items.Count > 0) ? Utility.Int16Dbnull(this.cboBacSy.SelectedValue, -1) : -1));
			dmucDichvukcb.MotaThem = Utility.DoTrim(this.txtDesc.Text);
			dmucDichvukcb.SttHthi = new short?(Utility.Int16Dbnull(this.nmrSTT.Value));
			dmucDichvukcb.IdDoituongKcb = Utility.Int16Dbnull(this.cboDoituong.SelectedValue, -1);
			DmucDoituongkcb dmucDoituongkcb = ReadOnlyRecord<DmucDoituongkcb>.FetchByID((int)dmucDichvukcb.IdDoituongKcb);
			if (dmucDoituongkcb != null)
			{
				dmucDichvukcb.MaDoituongKcb = Utility.sDbnull(dmucDoituongkcb.MaDoituongKcb, "");
			}
			else
			{
				dmucDichvukcb.MaDoituongKcb = "ALL";
			}
			DmucKieukham dmucKieukham = ReadOnlyRecord<DmucKieukham>.FetchByID((int)Utility.Int16Dbnull(this.cboLoaiKham.SelectedValue, -1));
			if (dmucKieukham != null)
			{
				dmucDichvukcb.NhomBaocao = Utility.sDbnull(dmucKieukham.NhomBaocao, "");
			}
			else
			{
				dmucDichvukcb.NhomBaocao = "-1";
			}
			dmucDichvukcb.IdPhongkham = Utility.Int16Dbnull(this.cboRoomDept.SelectedValue);
			dmucDichvukcb.PhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(this.txtPTDT.Text, 0));
			dmucDichvukcb.PhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(this.txtPTTT.Text, 0));
			dmucDichvukcb.DonGia = Utility.DecimaltoDbnull(this.txtDongia.Text, 0);
			dmucDichvukcb.DongiaNgoaigio = new decimal?(Utility.DecimaltoDbnull(this.txtGiangoaigio.Text, 0));
			dmucDichvukcb.PhuthuNgoaigio = new decimal?(Utility.DecimaltoDbnull(this.txtPhuthungoaigio.Text, 0));
			dmucDichvukcb.TuTuc = new byte?(Utility.Bool2byte(this.chkTutuc.Checked));
			dmucDichvukcb.IsNew = true;
			dmucDichvukcb.Save();
			DataRow dataRow = this.m_dtDataRelation.NewRow();
			dataRow[DmucDichvukcb.Columns.IdDichvukcb] = Utility.Int32Dbnull(this._Query.GetMax(DmucDichvukcb.Columns.IdDichvukcb), -1);
			dataRow[DmucDichvukcb.Columns.IdDoituongKcb] = Utility.DecimaltoDbnull(this.cboDoituong.SelectedValue);
			dataRow[DmucDichvukcb.Columns.IdKhoaphong] = Utility.Int16Dbnull(this.cboDepartment1.SelectedValue, -1);
			dataRow[DmucDichvukcb.Columns.IdPhongkham] = Utility.Int16Dbnull(this.cboRoomDept.SelectedValue, -1);
			dataRow[DmucDichvukcb.Columns.IdBacsy] = (int)((this.cboBacSy.Items.Count > 0) ? Utility.Int16Dbnull(this.cboBacSy.SelectedValue, -1) : -1);
			dataRow[DmucDichvukcb.Columns.DonGia] = Utility.DecimaltoDbnull(this.txtDongia.Text, 0);
			dataRow[DmucDichvukcb.Columns.PhuthuDungtuyen] = Utility.DecimaltoDbnull(this.txtPTDT.Text, 0);
			dataRow[DmucDichvukcb.Columns.PhuthuTraituyen] = Utility.DecimaltoDbnull(this.txtPTTT.Text, 0);
			dataRow[DmucDichvukcb.Columns.DongiaNgoaigio] = Utility.DecimaltoDbnull(this.txtGiangoaigio.Text, 0);
			dataRow[DmucDichvukcb.Columns.PhuthuNgoaigio] = Utility.DecimaltoDbnull(this.txtPhuthungoaigio.Text, 0);
			dataRow[DmucDichvukcb.Columns.MotaThem] = Utility.DoTrim(this.txtDesc.Text);
			dataRow[DmucDichvukcb.Columns.SttHthi] = Utility.Int16Dbnull(this.nmrSTT.Value, 1);
			dataRow[DmucDichvukcb.Columns.TuTuc] = Utility.Bool2byte(this.chkTutuc.Checked);
			dataRow[DmucDichvukcb.Columns.HoatDong] = Utility.Bool2byte(this.chkhoatdong.Checked);
			dataRow["ten_phong"] = this.cboRoomDept.Text;
			dataRow[DmucDichvukcb.Columns.IdKieukham] = Utility.Int16Dbnull(this.cboLoaiKham.SelectedValue, -1);
			dataRow[DmucKieukham.Columns.TenKieukham] = this.cboLoaiKham.Text;
			dataRow[DmucDichvukcb.Columns.MaDichvukcb] = this.txtCode.Text.Trim();
			dataRow[DmucDichvukcb.Columns.MaBhyt] = this.txtMaBhyt.Text.Trim();
			dataRow[DmucDichvukcb.Columns.MaGia] = this.txtmagiabhyt.Text.Trim();
			dataRow[DmucDichvukcb.Columns.TenDichvukcb] = this.txtName.Text.Trim();
			dataRow["ten_khoa"] = ((this.cboDepartment1.SelectedIndex <= -1) ? "Tất cả các khoa KCB" : this.cboDepartment1.Text);
			dataRow["ten_bacsi"] = ((this.cboBacSy.SelectedIndex > 0) ? this.cboBacSy.Text : "");
			dataRow[DmucDoituongkcb.Columns.TenDoituongKcb] = ((dmucDoituongkcb != null) ? this.cboDoituong.Text : "Tất cả các đối tượng");
			this.m_dtDataRelation.Rows.Add(dataRow);
		}

		// Token: 0x06001BFF RID: 7167 RVA: 0x0036F990 File Offset: 0x0036DB90
		private void PerformActionUpdate()
		{
			DmucDoituongkcb dmucDoituongkcb = ReadOnlyRecord<DmucDoituongkcb>.FetchByID((int)Utility.Int16Dbnull(this.cboDoituong.SelectedValue, -1));
			string value;
			if (dmucDoituongkcb != null)
			{
				value = dmucDoituongkcb.MaDoituongKcb;
			}
			else
			{
				value = "ALL";
			}
			DmucKieukham dmucKieukham = ReadOnlyRecord<DmucKieukham>.FetchByID((int)Utility.Int16Dbnull(this.cboLoaiKham.SelectedValue, -1));
			string value2;
			if (dmucKieukham != null)
			{
				value2 = Utility.sDbnull(dmucKieukham.NhomBaocao, "");
			}
			else
			{
				value2 = "-1";
			}
			int num = new Update(DmucDichvukcb.Schema).Set(DmucDichvukcb.Columns.IdKhoaphong).EqualTo(Utility.Int16Dbnull(this.cboDepartment1.SelectedValue, 1)).Set(DmucDichvukcb.Columns.MaDichvukcb).EqualTo(this.txtCode.Text.Trim()).Set(DmucDichvukcb.Columns.HoatDong).EqualTo(this.chkhoatdong.Checked).Set(DmucDichvukcb.Columns.MaGia).EqualTo(this.txtmagiabhyt.Text.Trim()).Set(DmucDichvukcb.Columns.MaBhyt).EqualTo(this.txtMaBhyt.Text.Trim()).Set(DmucDichvukcb.Columns.TenDichvukcb).EqualTo(this.txtName.Text.Trim()).Set(DmucDichvukcb.Columns.MotaThem).EqualTo(this.txtDesc.Text.Trim()).Set(DmucDichvukcb.Columns.SttHthi).EqualTo(Utility.Int16Dbnull(this.nmrSTT.Value)).Set(DmucDichvukcb.Columns.NhomBaocao).EqualTo(value2).Set(DmucDichvukcb.Columns.MaDoituongKcb).EqualTo(value).Set(DmucDichvukcb.Columns.IdPhongkham).EqualTo(Utility.Int16Dbnull(this.cboRoomDept.SelectedValue, 1)).Set(DmucDichvukcb.Columns.IdBacsy).EqualTo(Convert.ToInt16((int)((this.cboBacSy.Items.Count > 0) ? Utility.Int16Dbnull(this.cboBacSy.SelectedValue, 1) : -1))).Set(DmucDichvukcb.Columns.IdKieukham).EqualTo(Utility.Int16Dbnull(this.cboLoaiKham.SelectedValue, 1)).Set(DmucDichvukcb.Columns.IdDoituongKcb).EqualTo(Utility.Int16Dbnull(this.cboDoituong.SelectedValue, -1)).Set(DmucDichvukcb.Columns.DonGia).EqualTo(Utility.DecimaltoDbnull(this.txtDongia.Text, 0)).Set(DmucDichvukcb.Columns.DongiaNgoaigio).EqualTo(Utility.DecimaltoDbnull(this.txtGiangoaigio.Text, 0)).Set(DmucDichvukcb.Columns.PhuthuNgoaigio).EqualTo(Utility.DecimaltoDbnull(this.txtPhuthungoaigio.Text, 0)).Set(DmucDichvukcb.Columns.TuTuc).EqualTo(Utility.Bool2byte(this.chkTutuc.Checked)).Set(DmucDichvukcb.Columns.PhuthuDungtuyen).EqualTo(Utility.DecimaltoDbnull(this.txtPTDT.Text, 0)).Set(DmucDichvukcb.Columns.PhuthuTraituyen).EqualTo(Utility.DecimaltoDbnull(this.txtPTTT.Text, 0)).Where(DmucDichvukcb.Columns.IdDichvukcb).IsEqualTo(Utility.DecimaltoDbnull(this.txtInsObject_ID.Text, -1)).Execute();
			if (num > 0)
			{
				DataRow[] array = this.m_dtDataRelation.Select(DmucDichvukcb.Columns.IdDichvukcb + "=" + Utility.Int32Dbnull(this.txtInsObject_ID.Text, -1));
				if (array.GetLength(0) > 0)
				{
					array[0][DmucDichvukcb.Columns.IdDoituongKcb] = Utility.DecimaltoDbnull(this.cboDoituong.SelectedValue);
					array[0][DmucDichvukcb.Columns.IdKhoaphong] = Utility.Int16Dbnull(this.cboDepartment1.SelectedValue, -1);
					array[0][DmucDichvukcb.Columns.IdPhongkham] = Utility.Int16Dbnull(this.cboRoomDept.SelectedValue, -1);
					array[0][DmucDichvukcb.Columns.IdBacsy] = (int)((this.cboBacSy.Items.Count > 0) ? Utility.Int16Dbnull(this.cboBacSy.SelectedValue, -1) : -1);
					array[0][DmucDichvukcb.Columns.IdKieukham] = Utility.Int16Dbnull(this.cboLoaiKham.SelectedValue, -1);
					array[0][DmucKieukham.Columns.TenKieukham] = this.cboLoaiKham.Text;
					array[0]["ten_khoa"] = ((this.cboDepartment1.SelectedIndex <= -1) ? "Tất cả các khoa KCB" : this.cboDepartment1.Text);
					array[0]["ten_phong"] = this.cboRoomDept.Text;
					array[0][DmucDichvukcb.Columns.MaDichvukcb] = this.txtCode.Text.Trim();
					array[0][DmucDichvukcb.Columns.MaBhyt] = this.txtMaBhyt.Text.Trim();
					array[0][DmucDichvukcb.Columns.MaGia] = this.txtmagiabhyt.Text.Trim();
					array[0][DmucDichvukcb.Columns.TenDichvukcb] = this.txtName.Text.Trim();
					array[0]["ten_bacsi"] = ((this.cboBacSy.SelectedIndex > 0) ? this.cboBacSy.Text : "");
					array[0][DmucDichvukcb.Columns.MaDoituongKcb] = ((dmucDoituongkcb != null) ? dmucDoituongkcb.MaDoituongKcb : "ALL");
					array[0][DmucDoituongkcb.Columns.TenDoituongKcb] = ((dmucDoituongkcb != null) ? this.cboDoituong.Text : "Tất cả các đối tượng");
					array[0][DmucDichvukcb.Columns.MotaThem] = Utility.DoTrim(this.txtDesc.Text);
					array[0][DmucDichvukcb.Columns.SttHthi] = Utility.Int16Dbnull(this.nmrSTT.Value, 1);
					array[0][DmucDichvukcb.Columns.DonGia] = Utility.DecimaltoDbnull(this.txtDongia.Text, 0);
					array[0][DmucDichvukcb.Columns.DongiaNgoaigio] = Utility.DecimaltoDbnull(this.txtGiangoaigio.Text, 0);
					array[0][DmucDichvukcb.Columns.PhuthuNgoaigio] = Utility.DecimaltoDbnull(this.txtPhuthungoaigio.Text, 0);
					array[0][DmucDichvukcb.Columns.TuTuc] = Utility.Bool2byte(this.chkTutuc.Checked);
					array[0][DmucDichvukcb.Columns.HoatDong] = Utility.Bool2byte(this.chkhoatdong.Checked);
					array[0][DmucDichvukcb.Columns.PhuthuDungtuyen] = Utility.DecimaltoDbnull(this.txtPTDT.Text, 0);
					array[0][DmucDichvukcb.Columns.PhuthuTraituyen] = Utility.DecimaltoDbnull(this.txtPTTT.Text, 0);
				}
				this.m_dtDataRelation.AcceptChanges();
				base.Close();
			}
			else
			{
				Utility.ShowMsg("Lỗi trong quá trình cập nhập dữ liệu");
			}
		}

		// Token: 0x06001C00 RID: 7168 RVA: 0x00370168 File Offset: 0x0036E368
		private bool IsValidData()
		{
			Utility.SetMsg(this.lblMsg, "", false);
			bool result;
			if (this.cboLoaiKham.Items.Count <= 0)
			{
				Utility.SetMsg(this.lblMsg, "Phải khởi tạo danh mục loại khám trước khi thực hiện chức năng này", true);
				this.cboLoaiKham.Focus();
				result = false;
			}
			else if (this.cboDoituong.Items.Count <= 0)
			{
				Utility.SetMsg(this.lblMsg, "Phải khởi tạo danh mục Đối tượng trước khi thực hiện chức năng này", true);
				this.cboDoituong.Focus();
				result = false;
			}
			else if (this.cboDepartment1.Items.Count <= 0)
			{
				Utility.SetMsg(this.lblMsg, "Phải khởi tạo danh mục Khoa trước khi thực hiện chức năng này", true);
				this.cboDepartment1.Focus();
				result = false;
			}
			else if (this.cboRoomDept.Items.Count <= 0)
			{
				Utility.SetMsg(this.lblMsg, "Phải khởi tạo danh mục Phòng ban thuộc Khoa " + this.cboDepartment1.Text + " trước khi thực hiện chức năng này", true);
				this.cboRoomDept.Focus();
				result = false;
			}
			else
			{
				SqlQuery sqlQuery = new Select().From(DmucDichvukcb.Schema).Where(DmucDichvukcb.Columns.MaDichvukcb).IsEqualTo(Utility.DoTrim(this.txtCode.Text));
				if (this.m_enAction == action.Update)
				{
					sqlQuery.And(DmucDichvukcb.Columns.IdDichvukcb).IsNotEqualTo(Utility.Int32Dbnull(this.txtInsObject_ID.Text, -1));
				}
				if (sqlQuery.GetRecordCount() > 0)
				{
					Utility.SetMsg(this.lblMsg, "Đã tồn tại dịch vụ KCB có mã " + Utility.DoTrim(this.txtCode.Text) + ". Mời bạn nhập mã khác", true);
					this.txtCode.Focus();
					result = false;
				}
				else if (this.blnIsExisted(this.Id, this.txtCode.Text.Trim(), Convert.ToInt32(this.cboDoituong.SelectedValue), Convert.ToInt32(this.cboRoomDept.SelectedValue), Convert.ToInt32(this.cboLoaiKham.SelectedValue), Convert.ToInt32(this.cboBacSy.SelectedValue)))
				{
					Utility.SetMsg(this.lblMsg, "Đã tồn tại quan hệ này. Đề nghị bạn chọn các cặp đối tượng khác! " + this.cboDepartment1.Text + " trước khi thực hiện chức năng này", true);
					this.cboRoomDept.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001C01 RID: 7169 RVA: 0x003703EC File Offset: 0x0036E5EC
		public bool blnIsExisted(int ID, string code, int objectType_Id, int Department_Id, int ExamType_ID, int Doctor_ID)
		{
			bool result;
			try
			{
				DmucDichvukcbCollection dmucDichvukcbCollection = new DmucDichvukcbController().FetchByQuery(DmucDichvukcb.CreateQuery().AddWhere(DmucDichvukcb.Columns.MaDichvukcb, Comparison.Equals, this.txtCode.Text.Trim()).AND(DmucDichvukcb.Columns.IdPhongkham, Comparison.Equals, Department_Id).AND(DmucDichvukcb.Columns.IdDoituongKcb, Comparison.Equals, objectType_Id).AND(DmucDichvukcb.Columns.IdKieukham, Comparison.Equals, ExamType_ID).AND(DmucDichvukcb.Columns.IdBacsy, Comparison.Equals, Doctor_ID).AND(DmucDichvukcb.Columns.IdDichvukcb, Comparison.NotEquals, ID));
				result = (dmucDichvukcbCollection.Count > 0);
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06001C02 RID: 7170 RVA: 0x003704A4 File Offset: 0x0036E6A4
		private void GetData()
		{
			try
			{
				DmucDichvukcb dmucDichvukcb = ReadOnlyRecord<DmucDichvukcb>.FetchByID(Utility.Int32Dbnull(this.txtInsObject_ID.Text, -1));
				if (dmucDichvukcb != null)
				{
					this.Id = dmucDichvukcb.IdDichvukcb;
					this.cboDepartment1.SelectedIndex = Utility.GetSelectedIndex(this.cboDepartment1, dmucDichvukcb.IdKhoaphong.ToString());
					this.BindRoomDept((int)dmucDichvukcb.IdKhoaphong);
					this.cboRoomDept.SelectedValue = Utility.Int32Dbnull(dmucDichvukcb.IdPhongkham);
					this.BindStaffList((int)dmucDichvukcb.IdKhoaphong);
					this.cboBacSy.SelectedValue = Utility.Int32Dbnull(dmucDichvukcb.IdBacsy);
					this.cboLoaiKham.SelectedIndex = Utility.GetSelectedIndex(this.cboLoaiKham, dmucDichvukcb.IdKieukham.ToString());
					this.cboDoituong.SelectedIndex = Utility.GetSelectedIndex(this.cboDoituong, dmucDichvukcb.IdDoituongKcb.ToString());
					this.txtDongia.Text = Utility.DecimaltoDbnull(dmucDichvukcb.DonGia, 0).ToString();
					this.txtGiangoaigio.Text = Utility.DecimaltoDbnull(dmucDichvukcb.DongiaNgoaigio, 0).ToString();
					this.txtPhuthungoaigio.Text = Utility.DecimaltoDbnull(dmucDichvukcb.PhuthuNgoaigio, 0).ToString();
					this.txtPTDT.Text = Utility.DecimaltoDbnull(dmucDichvukcb.PhuthuDungtuyen, 0).ToString();
					this.txtPTTT.Text = Utility.DecimaltoDbnull(dmucDichvukcb.PhuthuTraituyen, 0).ToString();
					this.chkTutuc.Checked = Utility.Byte2Bool(dmucDichvukcb.TuTuc);
					this.chkhoatdong.Checked = Utility.Byte2Bool(dmucDichvukcb.HoatDong);
					this.txtmagiabhyt.Text = Utility.sDbnull(dmucDichvukcb.MaGia);
					this.txtMaBhyt.Text = Utility.sDbnull(dmucDichvukcb.MaBhyt);
					this.txtDesc.Text = dmucDichvukcb.MotaThem;
					this.nmrSTT.Value = Utility.DecimaltoDbnull(dmucDichvukcb.SttHthi, 1);
					this.txtCode.Text = dmucDichvukcb.MaDichvukcb;
					this.txtName.Text = dmucDichvukcb.TenDichvukcb;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001C03 RID: 7171 RVA: 0x00370780 File Offset: 0x0036E980
		private void cboDepartment1_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.m_blnLoaded)
				{
					this.BindRoomDept(Utility.Int32Dbnull(this.cboDepartment1.SelectedValue, -1));
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001C04 RID: 7172 RVA: 0x003707E8 File Offset: 0x0036E9E8
		private void cboRoomDept_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.m_blnLoaded)
				{
					this.BindStaffList(Utility.Int32Dbnull(this.cboDepartment1.SelectedValue));
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001C05 RID: 7173 RVA: 0x0037084C File Offset: 0x0036EA4C
		private void cboLoaiKham_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.m_blnLoaded)
				{
					string rowFilter = "1=1";
					DmucKieukham dmucKieukham = ReadOnlyRecord<DmucKieukham>.FetchByID(Utility.Int32Dbnull(this.cboLoaiKham.SelectedValue));
					if (dmucKieukham != null)
					{
						if (dmucKieukham.MaDoituongkcb == "ALL")
						{
							rowFilter = string.Format("{0}", "1=1");
						}
						else
						{
							rowFilter = string.Format("{0}='{1}'", DmucDoituongkcb.Columns.MaDoituongKcb, dmucKieukham.MaDoituongkcb);
						}
					}
					this.v_ObjectTypeList.DefaultView.RowFilter = rowFilter;
					this.v_ObjectTypeList.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x04002DC1 RID: 11713
		public DataTable m_dtDataRelation = new DataTable();

		// Token: 0x04002DC2 RID: 11714
		private DataTable m_dtGroupInsurance = new DataTable();

		// Token: 0x04002DC3 RID: 11715
		private DataTable m_dtObjectType = new DataTable();

		// Token: 0x04002DC4 RID: 11716
		public action m_enAction = action.Insert;

		// Token: 0x04002DC5 RID: 11717
		private decimal DeptFee;

		// Token: 0x04002DC6 RID: 11718
		private bool m_blnLoaded;

		// Token: 0x04002DC7 RID: 11719
		private readonly Query _Query = DmucDichvukcb.CreateQuery();

		// Token: 0x04002DC8 RID: 11720
		private int Id = -1;

		// Token: 0x04002DC9 RID: 11721
		private DataTable dtDept = new DataTable();

		// Token: 0x04002DCA RID: 11722
		private DataTable v_ObjectTypeList = new DataTable();
	}
}
