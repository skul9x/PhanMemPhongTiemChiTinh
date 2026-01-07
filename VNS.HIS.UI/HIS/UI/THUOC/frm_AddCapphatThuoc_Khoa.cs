using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x0200009C RID: 156
	public partial class frm_AddCapphatThuoc_Khoa : Form
	{
		// Token: 0x06000BDB RID: 3035 RVA: 0x0017D6D4 File Offset: 0x0017B8D4
		public frm_AddCapphatThuoc_Khoa()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.dtNgayNhap.Value = globalVariables.SysDate;
			this.cmdInPhieuNhap.Click += this.cmdInPhieuNhap_Click;
			this.cboKhoxuat.SelectedIndexChanged += this.cboKhoxuat_SelectedIndexChanged;
			this.cmdExit.Click += this.cmdExit_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			this.grdKhoXuat.KeyDown += this.grdKhoXuat_KeyDown;
			this.CauHinh();
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x0017D7E6 File Offset: 0x0017B9E6
		private void CauHinh()
		{
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x0017D7EC File Offset: 0x0017B9EC
		private void grdKhoXuat_KeyDown(object sender, KeyEventArgs e)
		{
			GridEXColumn gridEXColumn = this.grdKhoXuat.RootTable.Columns["SO_LUONG_CHUYEN"];
			if (e.Control && e.KeyCode == Keys.Return)
			{
				this.txtFilterName.Focus();
				this.grdKhoXuat.Focus();
				this.cmdNext_Click(this.cmdNext, new EventArgs());
				this.txtFilterName.Clear();
				this.txtFilterName.Focus();
			}
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x0017D878 File Offset: 0x0017BA78
		private void cmdXoaThongTin_Click(object sender, EventArgs e)
		{
			foreach (GridEXRow gridEXRow in this.grdPhieuXuatChiTiet.GetCheckedRows())
			{
				int num = Utility.Int32Dbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.IdPhieuchitiet].Value);
				ActiveRecord<TPhieuNhapxuatthuocChitiet>.Delete(num);
				gridEXRow.Delete();
				this.grdPhieuXuatChiTiet.UpdateData();
				this.m_dtDataPhieuChiTiet.AcceptChanges();
			}
			this.ModifyCommand();
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x0017D8FC File Offset: 0x0017BAFC
		private void ModifyCommand()
		{
			try
			{
				this.cmdSave.Enabled = (this.grdPhieuXuatChiTiet.RowCount > 0);
				this.cmdInPhieuNhap.Enabled = (this.grdPhieuXuatChiTiet.RowCount > 0);
				this.cboKhoxuat.Enabled = (this.grdPhieuXuatChiTiet.RowCount <= 0);
				this.cmdTaoNhanh.Visible = true;
				this.cmdTaoNhanh.Enabled = true;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x0017D990 File Offset: 0x0017BB90
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x0017D99C File Offset: 0x0017BB9C
		private void cmdInPhieuNhap_Click(object sender, EventArgs e)
		{
			int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(keyValue);
			if (tphieuNhapxuatthuoc != null)
			{
			}
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x0017D9D8 File Offset: 0x0017BBD8
		private void InitalData()
		{
			this.m_KhoaLinh = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
			DataBinding.BindDataCombobox(this.cboNhanVien, CommonLoadDuoc.LAYTHONGTIN_NHANVIEN(), DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.TenNhanvien, "---Chọn nhân viên---", true);
			this.cboNhanVien.Enabled = false;
			this.LoadKho();
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x0017DA2C File Offset: 0x0017BC2C
		private void LoadKho()
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE_NOITRU();
				this.m_dtKhoLinh = CommonLoadDuoc.LAYTHONGTIN_TUTHUOC();
			}
			else
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
				this.m_dtKhoLinh = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
				{
					"TATCA",
					"NOITRU"
				});
			}
			DataBinding.BindDataCombobox(this.cboKhonhan, this.m_dtKhoLinh, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Kho nhận---", true);
			this.cboNhanVien.SelectedValue = globalVariables.gv_intIDNhanvien;
			DataBinding.BindDataCombobox(this.cboKhoxuat, this.m_dtKhoXuat, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Kho xuất---", true);
			DataBinding.BindDataCombobox(this.cboKhoalinh, this.m_KhoaLinh, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "--Khoa lĩnh--", true);
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x0017DB20 File Offset: 0x0017BD20
		private void getData()
		{
			if (this.m_enAction == action.Update)
			{
				TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text));
				if (tphieuNhapxuatthuoc != null)
				{
					this.dtNgayNhap.Value = tphieuNhapxuatthuoc.NgayHoadon;
					this.txtMaPhieu.Text = Utility.sDbnull(tphieuNhapxuatthuoc.MaPhieu);
					this.cboKhoalinh.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoalinh, tphieuNhapxuatthuoc.IdKhoalinh.ToString());
					this.cboKhoxuat.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoxuat, tphieuNhapxuatthuoc.IdKhoxuat.ToString());
					this.cboKhonhan.SelectedIndex = Utility.GetSelectedIndex(this.cboKhonhan, tphieuNhapxuatthuoc.IdKhonhap.ToString());
					this.cboNhanVien.SelectedIndex = Utility.GetSelectedIndex(this.cboNhanVien, tphieuNhapxuatthuoc.IdNhanvien.ToString());
					this.m_dtDataPhieuChiTiet = new THUOC_NHAPKHO().LaythongtinChitietPhieunhapKho(new int?(Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text)));
					Utility.SetDataSourceForDataGridEx(this.grdPhieuXuatChiTiet, this.m_dtDataPhieuChiTiet, false, true, "1=1", "");
				}
			}
			if (this.m_enAction == action.Insert)
			{
				this.m_dtDataPhieuChiTiet = new THUOC_NHAPKHO().LaythongtinChitietPhieunhapKho(new int?(-100));
				Utility.SetDataSourceForDataGridEx(this.grdPhieuXuatChiTiet, this.m_dtDataPhieuChiTiet, false, true, "SO_LUONG>0", "");
			}
			this.UpdateWhenChanged();
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x0017DCCC File Offset: 0x0017BECC
		private void SetStatusControl()
		{
			Utility.ResetMessageError(this.errorProvider1);
			Utility.ResetMessageError(this.errorProvider2);
			if (this.cboKhoxuat.SelectedIndex <= 0)
			{
				Utility.SetMsgError(this.errorProvider2, this.cboKhoxuat, "Bạn chọn kho xuất");
			}
			if (this.cboKhoxuat.SelectedIndex <= 0)
			{
				Utility.SetMsgError(this.errorProvider2, this.cboKhoxuat, "Phải chọn kho nhập");
			}
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x0017DD48 File Offset: 0x0017BF48
		private void frm_AddCapphatThuoc_Khoa_Load(object sender, EventArgs e)
		{
			this.InitalData();
			this.getData();
			this.ModifyCommand();
			this.b_Hasloaded = true;
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x0017DD67 File Offset: 0x0017BF67
		private void cboKhoxuat_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.SetStatusControl();
			this.getThuocTrongKho();
			this.ModifyCommand();
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x0017DD80 File Offset: 0x0017BF80
		private void getThuocTrongKho()
		{
			try
			{
				this.m_dtDataThuocKho = SPs.ThuocLaythuoctrongkhoxuat(new int?(Utility.Int32Dbnull(this.cboKhoxuat.SelectedValue)), new int?(this.chkIsHetHan.Checked ? 1 : 0), this.KIEU_THUOC_VT).GetDataSet().Tables[0];
				Utility.AddColumToDataTable(ref this.m_dtDataThuocKho, "ShortName", typeof(string));
				foreach (object obj in this.m_dtDataThuocKho.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["ShortName"] = Utility.UnSignedCharacter(Utility.sDbnull(dataRow["Ten_Thuoc"]));
				}
				this.m_dtDataThuocKho.AcceptChanges();
				this.BindKhoThuoc(this.m_dtDataThuocKho);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x0017DE9C File Offset: 0x0017C09C
		private void BindKhoThuoc(DataTable dataTable)
		{
			Utility.SetDataSourceForDataGridEx(this.grdKhoXuat, dataTable, false, true, "So_luong>0", "");
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x0017DEB8 File Offset: 0x0017C0B8
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.InValiNhapKho())
			{
				this.PerformAction();
			}
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x0017DEDC File Offset: 0x0017C0DC
		private void PerformAction()
		{
			switch (this.m_enAction)
			{
			case action.Insert:
				this.ThemPhieuXuatKho();
				break;
			case action.Update:
				this.UpdatePhieuXuatKho();
				break;
			}
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x0017DF14 File Offset: 0x0017C114
		private TPhieuNhapxuatthuoc CreatePhieuNhapKho()
		{
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = new TPhieuNhapxuatthuoc();
			if (this.m_enAction == action.Update)
			{
				tphieuNhapxuatthuoc.MarkOld();
				tphieuNhapxuatthuoc.IsLoaded = true;
				tphieuNhapxuatthuoc.IdPhieu = (long)Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text, -1);
			}
			tphieuNhapxuatthuoc.Vat = new decimal?(0m);
			tphieuNhapxuatthuoc.SoHoadon = string.Empty;
			tphieuNhapxuatthuoc.IdKhonhap = new short?(Utility.Int16Dbnull(this.cboKhonhan.SelectedValue, -1));
			tphieuNhapxuatthuoc.IdKhoxuat = new short?(Utility.Int16Dbnull(this.cboKhoxuat.SelectedValue, -1));
			tphieuNhapxuatthuoc.MaNhacungcap = "";
			tphieuNhapxuatthuoc.MotaThem = "Trả thuốc từ khoa về kho lẻ";
			tphieuNhapxuatthuoc.TrangThai = new byte?(0);
			tphieuNhapxuatthuoc.IdKhoalinh = new short?(Utility.Int16Dbnull(this.cboKhoalinh.SelectedValue, 0));
			tphieuNhapxuatthuoc.IdNhanvien = new short?(Utility.Int16Dbnull(this.cboNhanVien.SelectedValue, -1));
			if (Utility.Int32Dbnull(tphieuNhapxuatthuoc.IdNhanvien, -1) <= 0)
			{
				tphieuNhapxuatthuoc.IdNhanvien = new short?(globalVariables.gv_intIDNhanvien);
			}
			tphieuNhapxuatthuoc.NgayHoadon = this.dtNgayNhap.Value;
			tphieuNhapxuatthuoc.NgayTao = new DateTime?(globalVariables.SysDate);
			tphieuNhapxuatthuoc.NguoiTao = globalVariables.UserName;
			tphieuNhapxuatthuoc.NguoiGiao = globalVariables.UserName;
			tphieuNhapxuatthuoc.LoaiPhieu = new byte?(6);
			tphieuNhapxuatthuoc.TenLoaiphieu = Utility.TenLoaiPhieu(LoaiPhieu.PhieuXuatKhoa);
			return tphieuNhapxuatthuoc;
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x0017E0BC File Offset: 0x0017C2BC
		private TPhieuNhapxuatthuocChitiet[] CreateArrPhieuChiTiet()
		{
			List<TPhieuNhapxuatthuocChitiet> list = new List<TPhieuNhapxuatthuocChitiet>();
			foreach (object obj in this.m_dtDataPhieuChiTiet.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				list.Add(new TPhieuNhapxuatthuocChitiet
				{
					IdThuoc = Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuoc]),
					NgayHethan = Convert.ToDateTime(dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan]).Date,
					GiaBan = Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBan]),
					GiaNhap = Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap]),
					SoLo = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLo], ""),
					SoLuong = new decimal?(Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong], 0)),
					ThanhTien = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap]) * Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong])),
					Vat = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.Vat], 0)),
					MotaThem = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.MotaThem]),
					IdPhieu = (long)Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu], -1),
					IdThuockho = new long?(Utility.Int64Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho], -1)),
					MaNhacungcap = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap])
				});
			}
			return list.ToArray();
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x0017E2CC File Offset: 0x0017C4CC
		private void ThemPhieuXuatKho()
		{
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = this.CreatePhieuNhapKho();
			ActionResult actionResult = new XuatThuoc().ThemPhieuXuatKho(tphieuNhapxuatthuoc, this.CreateArrPhieuChiTiet());
			ActionResult actionResult2 = actionResult;
			if (actionResult2 != ActionResult.Error)
			{
				if (actionResult2 == ActionResult.Success)
				{
					this.txtIDPhieuNhapKho.Text = Utility.sDbnull(tphieuNhapxuatthuoc.IdPhieu);
					this.txtMaPhieu.Text = Utility.sDbnull(tphieuNhapxuatthuoc.MaPhieu);
					TPhieuNhapxuatthuoc obj = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text));
					DataRow dataRow = this.p_mDataPhieuNhapKho.NewRow();
					Utility.FromObjectToDatarow(obj, ref dataRow);
					TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.cboKhonhan.SelectedValue, -1));
					if (tdmucKho != null)
					{
						dataRow["TEN_KHO_NHAP"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.cboKhoxuat.SelectedValue, -1));
					if (tdmucKho != null)
					{
						dataRow["TEN_KHO_XUAT"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					dataRow["ID_KHOA_LINH"] = Utility.Int16Dbnull(this.cboKhoalinh.SelectedValue, 0);
					dataRow["TEN_KHOA"] = this.cboKhoalinh.Text;
					this.p_mDataPhieuNhapKho.Rows.Add(dataRow);
					Utility.GonewRowJanus(this.grdList, TPhieuNhapxuatthuoc.Columns.IdPhieu, Utility.sDbnull(this.txtIDPhieuNhapKho.Text));
					Utility.ShowMsg("Bạn thêm mới phiếu trả thành công", "Thông báo");
					this.m_enAction = action.Insert;
					this.b_Cancel = true;
					base.Close();
				}
			}
			else
			{
				Utility.ShowMsg("Lỗi trong quá trình thêm phiếu trả", "Thông báo lỗi", MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x0017E494 File Offset: 0x0017C694
		private void UpdatePhieuXuatKho()
		{
			TPhieuNhapxuatthuoc objPhieuNhap = this.CreatePhieuNhapKho();
			ActionResult actionResult = new XuatThuoc().UpdatePhieuXuatKho(objPhieuNhap, this.CreateArrPhieuChiTiet());
			ActionResult actionResult2 = actionResult;
			if (actionResult2 != ActionResult.Error)
			{
				if (actionResult2 == ActionResult.Success)
				{
					TPhieuNhapxuatthuoc obj = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text));
					DataRow[] array = this.p_mDataPhieuNhapKho.Select(string.Format("{0}={1}", TPhieuNhapxuatthuoc.Columns.IdPhieu, Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text)));
					if (array.GetLength(0) > 0)
					{
						array[0].Delete();
					}
					DataRow dataRow = this.p_mDataPhieuNhapKho.NewRow();
					Utility.FromObjectToDatarow(obj, ref dataRow);
					TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.cboKhonhan.SelectedValue, -1));
					if (tdmucKho != null)
					{
						dataRow["TEN_KHO_NHAP"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.cboKhoxuat.SelectedValue, -1));
					if (tdmucKho != null)
					{
						dataRow["TEN_KHO_XUAT"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					dataRow["ID_KHOA_LINH"] = Utility.Int16Dbnull(this.cboKhoalinh.SelectedValue, 0);
					dataRow["TEN_KHOA"] = this.cboKhoalinh.Text;
					this.p_mDataPhieuNhapKho.Rows.Add(dataRow);
					Utility.GonewRowJanus(this.grdList, TPhieuNhapxuatthuoc.Columns.IdPhieu, Utility.sDbnull(this.txtIDPhieuNhapKho.Text));
					Utility.ShowMsg("Bạn sửa  phiếu trả thành công", "Thông báo");
					this.m_enAction = action.Insert;
					this.b_Cancel = true;
				}
			}
			else
			{
				Utility.ShowMsg("Lỗi trong quá trình sửa phiếu", "Thông báo lỗi", MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x0017E674 File Offset: 0x0017C874
		private bool InValiNhapKho()
		{
			bool result;
			if (this.cboKhoxuat.SelectedValue.ToString() == "-1")
			{
				Utility.ShowMsg("Bạn phải chọn kho xuất", "Thông báo", MessageBoxIcon.Exclamation);
				this.cboKhoxuat.Focus();
				result = false;
			}
			else if (this.cboKhoalinh.SelectedValue.ToString() == "-1")
			{
				Utility.ShowMsg("Bạn phải chọn khoa lĩnh", "Thông báo", MessageBoxIcon.Exclamation);
				this.cboKhoalinh.Focus();
				result = false;
			}
			else if (this.cboKhonhan.SelectedValue.ToString() == "-1")
			{
				Utility.ShowMsg("Bạn phải chọn kho để nhập thuốc", "Thông báo", MessageBoxIcon.Exclamation);
				this.cboKhonhan.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0017E756 File Offset: 0x0017C956
		private void cboKhoxuat_SelectedIndexChanged_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x0017E75C File Offset: 0x0017C95C
		private void chkIsHetHan_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				this.getThuocTrongKho();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x0017E78C File Offset: 0x0017C98C
		private void cmdGetData_Click(object sender, EventArgs e)
		{
			this.getThuocTrongKho();
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x0017E798 File Offset: 0x0017C998
		private void txtFilterName_TextChanged(object sender, EventArgs e)
		{
			try
			{
				this.FilterText(this.txtFilterName.Text.Trim());
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x0017E7D8 File Offset: 0x0017C9D8
		private void FilterText(string prefixText)
		{
			try
			{
				this.m_dtDataThuocKho.DefaultView.RowFilter = "1=1";
				if (!string.IsNullOrEmpty(prefixText))
				{
					this.m_dtDataThuocKho.DefaultView.RowFilter = string.Concat(new string[]
					{
						"TEN_THUOC like '%",
						prefixText,
						"%' OR ma_thuoc like '%",
						prefixText,
						"%' OR shortname like '%",
						prefixText,
						"%'"
					});
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x0017E86C File Offset: 0x0017CA6C
		private void txtFilterName_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return || e.KeyCode == Keys.Next)
			{
				this.grdKhoXuat.Focus();
				this.grdKhoXuat.MoveFirst();
				GridEXColumn gridEXColumn = this.grdKhoXuat.RootTable.Columns["SO_LUONG_CHUYEN"];
				this.grdKhoXuat.Col = gridEXColumn.Position;
			}
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x0017E8E0 File Offset: 0x0017CAE0
		private void grdKhoXuat_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			if (e.Column.Key == "SO_LUONG_CHUYEN")
			{
				int num = Utility.Int32Dbnull(e.Value);
				int num2 = Utility.Int32Dbnull(e.InitialValue);
				int num3 = Utility.Int32Dbnull(this.grdKhoXuat.GetValue("So_luong"));
				if (num < 0)
				{
					Utility.ShowMsg("Số lượng thuốc cần chuyển phải >=0", "Thông báo", MessageBoxIcon.Exclamation);
					e.Cancel = true;
				}
				else if (num > num3)
				{
					Utility.ShowMsg("Số lượng thuốc cần chuyển phải <= số lượng thuốc có trong kho", "Thông báo", MessageBoxIcon.Exclamation);
					e.Value = num2;
					e.Cancel = true;
				}
				else
				{
					this.grdKhoXuat.CurrentRow.IsChecked = (num > 0);
				}
			}
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x0017E9B5 File Offset: 0x0017CBB5
		private void cmdNext_Click(object sender, EventArgs e)
		{
			this.AddDetailNext();
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x0017E9C0 File Offset: 0x0017CBC0
		private void AddDetailNext()
		{
			try
			{
				foreach (GridEXRow gridEXRow in this.grdKhoXuat.GetDataRows())
				{
					int num = Utility.Int32Dbnull(gridEXRow.Cells["SO_LUONG_CHUYEN"].Value, 0);
					if (num > 0)
					{
						string value = Utility.sDbnull(gridEXRow.Cells["NGAY_HET_HAN"].Value);
						string value2 = Utility.sDbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoLo].Value);
						int num2 = Utility.Int32Dbnull(gridEXRow.Cells[TThuockho.Columns.IdThuoc].Value, -1);
						long num3 = (long)Utility.Int32Dbnull(gridEXRow.Cells[TThuockho.Columns.IdThuockho].Value, -1);
						decimal num4 = Utility.DecimaltoDbnull(gridEXRow.Cells[TThuockho.Columns.GiaNhap].Value, 0);
						decimal num5 = Utility.DecimaltoDbnull(gridEXRow.Cells[TThuockho.Columns.GiaBan].Value, 0);
						decimal num6 = Utility.DecimaltoDbnull(gridEXRow.Cells[TThuockho.Columns.Vat].Value, 0);
						int num7 = Utility.Int32Dbnull(gridEXRow.Cells["IsHetHan"].Value, 0);
						string value3 = Utility.sDbnull(gridEXRow.Cells[TThuockho.Columns.MaNhacungcap].Value, 0);
						DataRow[] array = this.m_dtDataPhieuChiTiet.Select(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho + "=" + num3.ToString());
						if (array.Length <= 0)
						{
							DataRow dataRow = this.m_dtDataPhieuChiTiet.NewRow();
							dataRow[TPhieuNhapxuatthuocChitiet.Columns.MotaThem] = string.Empty;
							dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuoc] = num2;
							dataRow["ten_donvitinh"] = Utility.sDbnull(gridEXRow.Cells["ten_donvitinh"].Value);
							dataRow["IsHetHan"] = num7;
							DmucThuoc dmucThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(num2);
							if (dmucThuoc != null)
							{
								dataRow[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(dmucThuoc.TenThuoc);
								dataRow[DmucThuoc.Columns.HamLuong] = Utility.sDbnull(dmucThuoc.HamLuong);
								dataRow[DmucThuoc.Columns.HoatChat] = Utility.sDbnull(dmucThuoc.HoatChat);
								dataRow[DmucThuoc.Columns.NuocSanxuat] = Utility.sDbnull(dmucThuoc.NuocSanxuat);
								dataRow[DmucThuoc.Columns.HangSanxuat] = Utility.sDbnull(dmucThuoc.HangSanxuat);
							}
							dataRow[TPhieuNhapxuatthuocChitiet.Columns.Vat] = num6;
							dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap] = num4;
							dataRow[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap] = value3;
							dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLo] = value2;
							dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho] = num3;
							dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBan] = num5;
							dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = num;
							dataRow[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = num4 * num;
							dataRow[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau] = 0;
							dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan] = value;
							dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu] = -1;
							this.m_dtDataPhieuChiTiet.Rows.Add(dataRow);
						}
						else
						{
							array[0]["SO_LUONG"] = Utility.Int32Dbnull(array[0]["SO_LUONG"]) + num;
							this.m_dtDataPhieuChiTiet.AcceptChanges();
						}
					}
				}
				this.UpdateWhenChanged();
				this.ResetValueInGridEx();
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi chuyển thuốc:\n" + ex.Message);
			}
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x0017EE48 File Offset: 0x0017D048
		private void RemoveDetails()
		{
			try
			{
				foreach (GridEXRow gridEXRow in this.grdPhieuXuatChiTiet.GetCheckedRows())
				{
					string value = Utility.sDbnull(gridEXRow.Cells["NGAY_HET_HAN"].Value);
					string value2 = Utility.sDbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoLo].Value);
					int num = Utility.Int32Dbnull(gridEXRow.Cells[TThuockho.Columns.IdThuoc].Value, -1);
					long num2 = (long)Utility.Int32Dbnull(gridEXRow.Cells[TThuockho.Columns.IdThuockho].Value, -1);
					decimal num3 = Utility.DecimaltoDbnull(gridEXRow.Cells[TThuockho.Columns.GiaNhap].Value, 0);
					decimal num4 = Utility.DecimaltoDbnull(gridEXRow.Cells[TThuockho.Columns.GiaBan].Value, 0);
					int num5 = Utility.Int32Dbnull(gridEXRow.Cells["SO_LUONG"].Value, 0);
					decimal num6 = Utility.DecimaltoDbnull(gridEXRow.Cells[TThuockho.Columns.Vat].Value, 0);
					int num7 = Utility.Int32Dbnull(gridEXRow.Cells["IsHetHan"].Value, 0);
					string value3 = Utility.sDbnull(gridEXRow.Cells[TThuockho.Columns.MaNhacungcap].Value, 0);
					DataRow[] array = this.m_dtDataThuocKho.Select(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho + "=" + num2.ToString());
					if (array.Length <= 0)
					{
						DataRow dataRow = this.m_dtDataThuocKho.NewRow();
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuoc] = num;
						dataRow["ten_donvitinh"] = Utility.sDbnull(gridEXRow.Cells["ten_donvitinh"].Value);
						dataRow["IsHetHan"] = num7;
						DmucThuoc dmucThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(num);
						if (dmucThuoc != null)
						{
							dataRow[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(dmucThuoc.TenThuoc);
							dataRow[DmucThuoc.Columns.HamLuong] = Utility.sDbnull(dmucThuoc.HamLuong);
							dataRow[DmucThuoc.Columns.HoatChat] = Utility.sDbnull(dmucThuoc.HoatChat);
							dataRow[DmucThuoc.Columns.NuocSanxuat] = Utility.sDbnull(dmucThuoc.NuocSanxuat);
							dataRow[DmucThuoc.Columns.HangSanxuat] = Utility.sDbnull(dmucThuoc.HangSanxuat);
						}
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.Vat] = num6;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap] = num3;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap] = value3;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLo] = value2;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho] = num2;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBan] = num4;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = num5;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = num3 * num5;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau] = 0;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan] = value;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu] = -1;
						this.m_dtDataThuocKho.Rows.Add(dataRow);
					}
					else
					{
						array[0]["SO_LUONG"] = Utility.Int32Dbnull(array[0]["SO_LUONG"]) + num5;
						array[0]["SO_LUONG_THAT"] = array[0]["SO_LUONG"];
						this.m_dtDataThuocKho.AcceptChanges();
					}
					gridEXRow.Delete();
					this.grdPhieuXuatChiTiet.UpdateData();
					this.grdPhieuXuatChiTiet.Refresh();
					this.m_dtDataPhieuChiTiet.AcceptChanges();
					this.m_dtDataThuocKho.AcceptChanges();
				}
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi hủy chuyển thuốc:\n" + ex.Message);
			}
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x0017F2F0 File Offset: 0x0017D4F0
		private void ResetValueInGridEx()
		{
			foreach (GridEXRow gridEXRow in this.grdKhoXuat.GetCheckedRows())
			{
				gridEXRow.BeginEdit();
				gridEXRow.Cells["SO_LUONG_CHUYEN"].Value = 0;
				gridEXRow.IsChecked = false;
				gridEXRow.BeginEdit();
			}
			this.grdKhoXuat.UpdateData();
			this.m_dtDataThuocKho.AcceptChanges();
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x0017F580 File Offset: 0x0017D780
		private void UpdateWhenChanged()
		{
			GridEXRow[] dataRows = this.grdKhoXuat.GetDataRows();
			for (int i = 0; i < dataRows.Length; i++)
			{
				GridEXRow gridExRow = dataRows[i];
				if (gridExRow.RowType == RowType.Record)
				{
					IEnumerable<int> source = from thuoc in this.grdPhieuXuatChiTiet.GetDataRows()
					let sl = Utility.Int32Dbnull(thuoc.Cells["SO_LUONG"].Value)
					let IdThuockho = Utility.Int32Dbnull(thuoc.Cells[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho].Value)
					where IdThuockho == Utility.Int32Dbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho].Value)
					select sl;
					if (source.Any<int>())
					{
						int num = Utility.Int32Dbnull(source.FirstOrDefault<int>());
						int num2 = Utility.Int32Dbnull(gridExRow.Cells["SO_LUONG_THAT"].Value);
						gridExRow.BeginEdit();
						gridExRow.Cells["SO_LUONG"].Value = num2 - num;
						gridExRow.EndEdit();
						this.grdKhoXuat.UpdateData();
						this.m_dtDataThuocKho.AcceptChanges();
					}
				}
			}
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x0017F71C File Offset: 0x0017D91C
		private void cmdPrevius_Click(object sender, EventArgs e)
		{
			this.RemoveDetails();
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x0017F726 File Offset: 0x0017D926
		private void cmdXoaThongTin_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x0017F729 File Offset: 0x0017D929
		private void cmdSave_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x0017F72C File Offset: 0x0017D92C
		private void cboKhoalinh_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.b_Hasloaded)
				{
					string str = this.cboKhoalinh.SelectedValue.ToString();
					DataRow[] array = this.m_dtKhoLinh.Select("ID_KHOA=" + str);
					DataTable dataTable = this.m_dtKhoLinh.Clone();
					if (array.Length > 0)
					{
						dataTable = array.CopyToDataTable<DataRow>();
					}
					DataBinding.BindDataCombobox(this.cboKhonhan, dataTable, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "--Chọn tủ thuốc--", false);
					if (dataTable.Rows.Count == 2)
					{
						this.cboKhonhan.SelectedIndex = 1;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x0017FFE0 File Offset: 0x0017E1E0
		private void cmdTaoNhanh_Click(object sender, EventArgs e)
		{
			if (this.cboKhonhan.Items.Count <= 0 || this.cboKhonhan.SelectedIndex <= -1 || this.cboKhonhan.SelectedValue.ToString() == "-1")
			{
				Utility.ShowMsg("Bạn cần chọn kho nhận trước khi thực hiện tính năng tạo phiếu dự trù(bổ sung) cho kho nhận");
			}
			else if (this.m_dtDataPhieuChiTiet.Rows.Count <= 0 || Utility.AcceptQuestion(string.Concat(new string[]
			{
				"Bạn có chắc chắn muốn tạo nhanh phiếu dự trù cho kho ",
				this.cboKhonhan.Text,
				"\nChú ý: Nếu đồng ý tạo nhanh thì toàn bộ chi tiết đang chuyển sang kho ",
				this.cboKhonhan.Text,
				" sẽ được xóa đi."
			}), "Xác nhận", true))
			{
				this.m_dtDataPhieuChiTiet.Clear();
				this.m_PhieuDuTru = SPs.ThuocLapphieudutru(new int?(Utility.Int32Dbnull(this.cboKhonhan.SelectedValue, -1)), this.KIEU_THUOC_VT).GetDataSet().Tables[0];
				Dictionary<int, string> dictionary = new Dictionary<int, string>();
				if (this.m_PhieuDuTru.Rows.Count <= 0)
				{
					Utility.ShowMsg("Chưa có dữ liệu dự trù. Bạn chỉ có thể sử dụng tính năng tạo nhanh sau khi đã lập dự trù cho Thuốc-Vật tư tiêu hao");
				}
				else
				{
					foreach (object obj in this.m_PhieuDuTru.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						int num = Utility.Int32Dbnull(dataRow[DmucThuoc.Columns.IdThuoc]);
						string str = Utility.sDbnull(dataRow[DmucThuoc.Columns.TenThuoc], "Unknown");
						int num2 = Utility.Int32Dbnull(dataRow["SO_LUONG_CHUYEN"]);
						if (num2 > 0)
						{
							DataRow[] array = this.m_dtDataThuocKho.Select(DmucThuoc.Columns.IdThuoc + "=" + num, "NGAY_HETHAN ASC");
							if (array.Length > 0)
							{
								int num3 = Utility.Int32Dbnull(array.CopyToDataTable<DataRow>().Compute("SUM(SO_LUONG)", "1=1"), 0);
								if (num3 >= num2)
								{
									DataRow[] array2 = array;
									for (int i = 0; i < array2.Length; i++)
									{
										DataRow gridExRow = array2[i];
										if (num2 > 0)
										{
											string NgayHethan = Utility.sDbnull(gridExRow["NGAY_HET_HAN"]);
											int id_thuoc = Utility.Int32Dbnull(gridExRow[DmucThuoc.Columns.IdThuoc], -1);
											decimal dongia = Utility.DecimaltoDbnull(gridExRow["DON_GIA"], 0);
											decimal num4 = Utility.DecimaltoDbnull(gridExRow["GIA_BAN"], 0);
											int num5 = Utility.Int32Dbnull(gridExRow["SO_LUONG"], 0);
											int num6;
											if (num5 > num2)
											{
												num6 = num2;
												num2 = 0;
											}
											else
											{
												num6 = num5;
												num2 -= num6;
											}
											IEnumerable<int> source = from thuoc in this.grdPhieuXuatChiTiet.GetDataRows()
											let sl = Utility.Int32Dbnull(thuoc.Cells["SO_LUONG"].Value)
											let x = Utility.Int32Dbnull(thuoc.Cells["ID_THUOC"].Value)
											let y = Utility.DecimaltoDbnull(thuoc.Cells["DON_GIA"].Value)
											let z = Convert.ToDateTime(thuoc.Cells["NGAY_HET_HAN"].Value)
											let w = Utility.DecimaltoDbnull(thuoc.Cells["VAT"].Value)
											where x == Utility.Int32Dbnull(gridExRow["ID_THUOC"], 0) && y == Utility.DecimaltoDbnull(gridExRow["DON_GIA"], 0) && z == Convert.ToDateTime(NgayHethan) && w == Utility.DecimaltoDbnull(gridExRow["VAT"], 0)
											select sl;
											decimal vat = Utility.DecimaltoDbnull(gridExRow["VAT"], 0);
											int num7 = Utility.Int32Dbnull(gridExRow["IsHetHan"], 0);
											if (source.Count<int>() <= 0)
											{
												DataRow dataRow2 = this.m_dtDataPhieuChiTiet.NewRow();
												dataRow2[TPhieuNhapxuatthuocChitiet.Columns.MotaThem] = string.Empty;
												dataRow2[TPhieuNhapxuatthuocChitiet.Columns.IdThuoc] = id_thuoc;
												dataRow2["ten_donvitinh"] = Utility.sDbnull(gridExRow["ten_donvitinh"]);
												dataRow2["IsHetHan"] = num7;
												DmucThuoc dmucThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(id_thuoc);
												if (dmucThuoc != null)
												{
													dataRow2[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(dmucThuoc.TenThuoc);
													dataRow2[DmucThuoc.Columns.HamLuong] = Utility.sDbnull(dmucThuoc.HamLuong);
													dataRow2[DmucThuoc.Columns.HoatChat] = Utility.sDbnull(dmucThuoc.HoatChat);
													dataRow2[DmucThuoc.Columns.NuocSanxuat] = Utility.sDbnull(dmucThuoc.NuocSanxuat);
													dataRow2[DmucThuoc.Columns.HangSanxuat] = Utility.sDbnull(dmucThuoc.HangSanxuat);
												}
												dataRow2[TPhieuNhapxuatthuocChitiet.Columns.Vat] = vat;
												dataRow2[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap] = dongia;
												dataRow2[TPhieuNhapxuatthuocChitiet.Columns.GiaBan] = num4;
												dataRow2[TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = num6;
												dataRow2[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = dongia * num6;
												dataRow2[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau] = 0;
												dataRow2[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan] = NgayHethan;
												dataRow2[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu] = -1;
												this.m_dtDataPhieuChiTiet.Rows.Add(dataRow2);
											}
											else
											{
												DataRow dataRow3 = this.m_dtDataPhieuChiTiet.AsEnumerable().First((DataRow r) => ((int)r[DmucThuoc.Columns.IdThuoc]).Equals(id_thuoc) && ((decimal)r["DON_GIA"]).Equals(dongia) && ((string)r["NGAY_HET_HAN"]).Equals(NgayHethan) && ((decimal)r["VAT"]).Equals(vat));
												dataRow3["SO_LUONG"] = Utility.Int32Dbnull(dataRow3["SO_LUONG"]) + num6;
												this.m_dtDataPhieuChiTiet.AcceptChanges();
											}
										}
									}
								}
								else if (!dictionary.ContainsKey(num))
								{
									dictionary.Add(num, str + string.Format("-->không đủ(Số lượng có:{0}-số lượng cần chuyển:{1}", num3.ToString(), num2.ToString()));
								}
								this.UpdateWhenChanged();
								this.ResetValueInGridEx();
								this.ModifyCommand();
							}
							else if (!dictionary.ContainsKey(num))
							{
								dictionary.Add(num, str + "-->Không có trong kho");
							}
						}
					}
					if (dictionary.Count > 0)
					{
						string str2 = string.Join("\n", dictionary.Values.ToArray<string>());
						Utility.ShowMsg("Hệ thống không tự động chuyển một số Thuốc(Vật tư) vì lý do sau đây:\n" + str2);
					}
					this.grdKhoXuat.UpdateData();
					this.grdPhieuXuatChiTiet.UpdateData();
					this.ModifyCommand();
				}
			}
		}

		// Token: 0x040014B6 RID: 5302
		private DataTable m_dtKhoXuat;

		// Token: 0x040014B7 RID: 5303
		private DataTable m_dtKhoLinh;

		// Token: 0x040014B8 RID: 5304
		private DataTable m_KhoaLinh = new DataTable();

		// Token: 0x040014B9 RID: 5305
		private bool b_Hasloaded = false;

		// Token: 0x040014BA RID: 5306
		public DataTable p_mDataPhieuNhapKho = new DataTable();

		// Token: 0x040014BB RID: 5307
		private DataTable m_dtDataPhieuChiTiet = new DataTable();

		// Token: 0x040014BC RID: 5308
		public action m_enAction = action.Insert;

		// Token: 0x040014BD RID: 5309
		public bool b_Cancel = false;

		// Token: 0x040014BE RID: 5310
		public GridEX grdList;

		// Token: 0x040014BF RID: 5311
		private HisDuocProperties HisDuocProperties;

		// Token: 0x040014C0 RID: 5312
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x040014C1 RID: 5313
		private DataTable m_PhieuDuTru = new DataTable();

		// Token: 0x040014C2 RID: 5314
		private DataTable m_dtDataThuocKho = new DataTable();

		// Token: 0x040014C5 RID: 5317
		private Label label2;

		// Token: 0x040014C8 RID: 5320
		private Label label9;
	}
}
