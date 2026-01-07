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
using VNS.HIS.UI.Baocao;
using VNS.Libs;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x0200009D RID: 157
	public partial class frm_AddTrathuocKhoaveKho : Form
	{
		// Token: 0x06000C0D RID: 3085 RVA: 0x00182130 File Offset: 0x00180330
		public frm_AddTrathuocKhoaveKho(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
			this.dtNgayNhap.Value = globalVariables.SysDate;
			this.cmdInPhieuNhap.Click += this.cmdInPhieuNhap_Click;
			this.cboKhoXuat.SelectedIndexChanged += this.cboKhoXuat_SelectedIndexChanged;
			this.cmdExit.Click += this.cmdExit_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			this.grdKhoXuat.KeyDown += this.grdKhoXuat_KeyDown;
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x00182238 File Offset: 0x00180438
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

		// Token: 0x06000C0F RID: 3087 RVA: 0x001822C4 File Offset: 0x001804C4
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

		// Token: 0x06000C10 RID: 3088 RVA: 0x00182348 File Offset: 0x00180548
		private void ModifyCommand()
		{
			try
			{
				this.cmdSave.Enabled = (this.grdPhieuXuatChiTiet.RowCount > 0);
				this.cmdInPhieuNhap.Enabled = (this.grdPhieuXuatChiTiet.RowCount > 0);
				this.cboKhoXuat.Enabled = (this.grdPhieuXuatChiTiet.RowCount <= 0);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x001823C4 File Offset: 0x001805C4
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x001823D0 File Offset: 0x001805D0
		private void cmdInPhieuNhap_Click(object sender, EventArgs e)
		{
			int num = Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text, -1);
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(num);
			if (tphieuNhapxuatthuoc != null)
			{
				thuoc_phieuin_nhapxuat.InphieuXuatkho(num, "PHIẾU XUẤT", globalVariables.SysDate);
			}
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x00182418 File Offset: 0x00180618
		private void InitalData()
		{
			this.m_KhoaTra = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
			DataBinding.BindDataCombobox(this.cboNhanVien, CommonLoadDuoc.LAYTHONGTIN_NHANVIEN(), DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.TenNhanvien, "---Nhân viên---", true);
			this.cboNhanVien.Enabled = false;
			this.LoadKho();
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x0018246C File Offset: 0x0018066C
		private void LoadKho()
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.m_dtKhoNhap = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE_NOITRU();
				this.m_dtKhoTra = CommonLoadDuoc.LAYTHONGTIN_TUTHUOC();
			}
			else
			{
				this.m_dtKhoNhap = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
				this.m_dtKhoTra = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE_TUTRUC();
			}
			this.cboNhanVien.SelectedValue = globalVariables.gv_intIDNhanvien;
			DataBinding.BindDataCombobox(this.cboKhoNhap, this.m_dtKhoNhap, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Kho nhập---", false);
			DataBinding.BindDataCombobox(this.cboKhoaTra, this.m_KhoaTra, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Khoa trả---", false);
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x00182520 File Offset: 0x00180720
		private void getData()
		{
			if (this.m_enAction == action.Update)
			{
				TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text));
				if (tphieuNhapxuatthuoc != null)
				{
					this.dtNgayNhap.Value = tphieuNhapxuatthuoc.NgayHoadon;
					this.txtMaPhieu.Text = Utility.sDbnull(tphieuNhapxuatthuoc.MaPhieu);
					this.cboKhoaTra.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoaTra, tphieuNhapxuatthuoc.IdKhoalinh.ToString());
					this.cboKhoXuat.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoXuat, tphieuNhapxuatthuoc.IdKhoxuat.ToString());
					this.cboKhoNhap.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoNhap, tphieuNhapxuatthuoc.IdKhonhap.ToString());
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

		// Token: 0x06000C16 RID: 3094 RVA: 0x001826CC File Offset: 0x001808CC
		private void SetStatusControl()
		{
			Utility.ResetMessageError(this.errorProvider1);
			Utility.ResetMessageError(this.errorProvider2);
			if (this.cboKhoXuat.SelectedIndex <= 0)
			{
				Utility.SetMsgError(this.errorProvider2, this.cboKhoXuat, "Bạn chọn kho xuất");
			}
			if (this.cboKhoNhap.SelectedIndex <= 0)
			{
				Utility.SetMsgError(this.errorProvider2, this.cboKhoNhap, "Phải chọn kho nhập");
			}
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x00182748 File Offset: 0x00180948
		private void frm_AddTrathuocKhoaveKho_Load(object sender, EventArgs e)
		{
			this.InitalData();
			this.getData();
			this.ModifyCommand();
			this.b_Hasloaded = true;
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x00182768 File Offset: 0x00180968
		private void cboKhoXuat_SelectedIndexChanged(object sender, EventArgs e)
		{
			string rowFilter = "1=1";
			try
			{
				if (this.cboKhoXuat.SelectedIndex > 0)
				{
					rowFilter = string.Format("{0}<>{1}", TDmucKho.Columns.IdKho, Utility.Int32Dbnull(this.cboKhoXuat.SelectedValue));
				}
			}
			catch (Exception)
			{
				rowFilter = "1=1";
			}
			this.m_dtKhoNhap.DefaultView.RowFilter = rowFilter;
			this.m_dtKhoNhap.AcceptChanges();
			this.SetStatusControl();
			this.getThuocTrongKho();
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x00182804 File Offset: 0x00180A04
		private void getThuocTrongKho()
		{
			try
			{
				this.m_dtDataThuocKho = SPs.ThuocLaythuoctrongkhoxuat(new int?(Utility.Int32Dbnull(this.cboKhoXuat.SelectedValue)), new int?(this.chkIsHetHan.Checked ? 1 : 0), this.KIEU_THUOC_VT).GetDataSet().Tables[0];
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

		// Token: 0x06000C1A RID: 3098 RVA: 0x00182920 File Offset: 0x00180B20
		private void BindKhoThuoc(DataTable dataTable)
		{
			Utility.SetDataSourceForDataGridEx(this.grdKhoXuat, dataTable, false, true, "So_luong>0", "");
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x0018293C File Offset: 0x00180B3C
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.InValiNhapKho())
			{
				this.PerformAction();
			}
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x00182960 File Offset: 0x00180B60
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

		// Token: 0x06000C1D RID: 3101 RVA: 0x00182998 File Offset: 0x00180B98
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
			tphieuNhapxuatthuoc.IdKhonhap = new short?(Utility.Int16Dbnull(this.cboKhoNhap.SelectedValue, -1));
			tphieuNhapxuatthuoc.IdKhoxuat = new short?(Utility.Int16Dbnull(this.cboKhoXuat.SelectedValue, -1));
			tphieuNhapxuatthuoc.MaNhacungcap = "";
			tphieuNhapxuatthuoc.MotaThem = "Trả thuốc từ khoa về kho lẻ";
			tphieuNhapxuatthuoc.TrangThai = new byte?(0);
			tphieuNhapxuatthuoc.IdKhoalinh = new short?(Utility.Int16Dbnull(this.cboKhoaTra.SelectedValue, 0));
			tphieuNhapxuatthuoc.IdNhanvien = new short?(Utility.Int16Dbnull(this.cboNhanVien.SelectedValue, -1));
			if (Utility.Int32Dbnull(tphieuNhapxuatthuoc.IdNhanvien, -1) <= 0)
			{
				tphieuNhapxuatthuoc.IdNhanvien = new short?(globalVariables.gv_intIDNhanvien);
			}
			tphieuNhapxuatthuoc.NgayHoadon = this.dtNgayNhap.Value;
			tphieuNhapxuatthuoc.NgayTao = new DateTime?(globalVariables.SysDate);
			tphieuNhapxuatthuoc.NguoiTao = globalVariables.UserName;
			tphieuNhapxuatthuoc.NguoiGiao = globalVariables.UserName;
			tphieuNhapxuatthuoc.LoaiPhieu = new byte?(5);
			tphieuNhapxuatthuoc.TenLoaiphieu = Utility.TenLoaiPhieu(LoaiPhieu.PhieuNhapTraKhoLe);
			return tphieuNhapxuatthuoc;
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x00182B40 File Offset: 0x00180D40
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

		// Token: 0x06000C1F RID: 3103 RVA: 0x00182D50 File Offset: 0x00180F50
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
					TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.cboKhoNhap.SelectedValue, -1));
					if (tdmucKho != null)
					{
						dataRow["TEN_KHO_NHAP"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.cboKhoXuat.SelectedValue, -1));
					if (tdmucKho != null)
					{
						dataRow["TEN_KHO_XUAT"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					dataRow["ID_KHOA_LINH"] = Utility.Int16Dbnull(this.cboKhoaTra.SelectedValue, 0);
					dataRow["TEN_KHOA"] = this.cboKhoaTra.Text;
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

		// Token: 0x06000C20 RID: 3104 RVA: 0x00182F18 File Offset: 0x00181118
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
					TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.cboKhoNhap.SelectedValue, -1));
					if (tdmucKho != null)
					{
						dataRow["TEN_KHO_NHAP"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.cboKhoXuat.SelectedValue, -1));
					if (tdmucKho != null)
					{
						dataRow["TEN_KHO_XUAT"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					dataRow["ID_KHOA_LINH"] = Utility.Int16Dbnull(this.cboKhoaTra.SelectedValue, 0);
					dataRow["TEN_KHOA"] = this.cboKhoaTra.Text;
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

		// Token: 0x06000C21 RID: 3105 RVA: 0x001830F8 File Offset: 0x001812F8
		private bool InValiNhapKho()
		{
			bool result;
			if (this.cboKhoaTra.SelectedIndex <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn khoa trả", "Thông báo", MessageBoxIcon.Exclamation);
				this.cboKhoaTra.Focus();
				result = false;
			}
			else if (this.cboKhoXuat.SelectedIndex <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn kho xuất", "Thông báo", MessageBoxIcon.Exclamation);
				this.cboKhoXuat.Focus();
				result = false;
			}
			else if (this.cboKhoNhap.SelectedIndex <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn kho để nhập thuốc", "Thông báo", MessageBoxIcon.Exclamation);
				this.cboKhoNhap.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x001831AA File Offset: 0x001813AA
		private void cboKhoXuat_SelectedIndexChanged_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x001831B0 File Offset: 0x001813B0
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

		// Token: 0x06000C24 RID: 3108 RVA: 0x001831E0 File Offset: 0x001813E0
		private void cmdGetData_Click(object sender, EventArgs e)
		{
			this.getThuocTrongKho();
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x001831EC File Offset: 0x001813EC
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

		// Token: 0x06000C26 RID: 3110 RVA: 0x0018322C File Offset: 0x0018142C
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

		// Token: 0x06000C27 RID: 3111 RVA: 0x001832C0 File Offset: 0x001814C0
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

		// Token: 0x06000C28 RID: 3112 RVA: 0x00183334 File Offset: 0x00181534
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

		// Token: 0x06000C29 RID: 3113 RVA: 0x00183409 File Offset: 0x00181609
		private void cmdNext_Click(object sender, EventArgs e)
		{
			this.AddDetailNext();
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x00183414 File Offset: 0x00181614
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

		// Token: 0x06000C2B RID: 3115 RVA: 0x0018389C File Offset: 0x00181A9C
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

		// Token: 0x06000C2C RID: 3116 RVA: 0x00183D44 File Offset: 0x00181F44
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

		// Token: 0x06000C2D RID: 3117 RVA: 0x00183FD4 File Offset: 0x001821D4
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

		// Token: 0x06000C2E RID: 3118 RVA: 0x00184170 File Offset: 0x00182370
		private void cmdPrevius_Click(object sender, EventArgs e)
		{
			this.RemoveDetails();
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x0018417A File Offset: 0x0018237A
		private void cmdXoaThongTin_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x0018417D File Offset: 0x0018237D
		private void cmdSave_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x00184180 File Offset: 0x00182380
		private void cboKhoaTra_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.b_Hasloaded)
				{
					string str = this.cboKhoaTra.SelectedValue.ToString();
					DataRow[] array = this.m_dtKhoTra.Select("ID_KHOA=" + str);
					DataTable dataTable = this.m_dtKhoTra.Clone();
					if (array.Length > 0)
					{
						dataTable = array.CopyToDataTable<DataRow>();
					}
					DataBinding.BindDataCombobox(this.cboKhoXuat, dataTable, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "--Tủ thuốc--", false);
				}
			}
			catch
			{
			}
		}

		// Token: 0x040014F1 RID: 5361
		private DataTable m_dtKhoNhap;

		// Token: 0x040014F2 RID: 5362
		private DataTable m_dtKhoTra;

		// Token: 0x040014F3 RID: 5363
		private DataTable m_KhoaTra = new DataTable();

		// Token: 0x040014F4 RID: 5364
		private bool b_Hasloaded = false;

		// Token: 0x040014F5 RID: 5365
		public DataTable p_mDataPhieuNhapKho = new DataTable();

		// Token: 0x040014F6 RID: 5366
		private DataTable m_dtDataPhieuChiTiet = new DataTable();

		// Token: 0x040014F7 RID: 5367
		public action m_enAction = action.Insert;

		// Token: 0x040014F8 RID: 5368
		public bool b_Cancel = false;

		// Token: 0x040014F9 RID: 5369
		public GridEX grdList;

		// Token: 0x040014FA RID: 5370
		private string KIEU_THUOC_VT = "THUOC";

		// Token: 0x040014FB RID: 5371
		private DataTable m_dtDataThuocKho = new DataTable();

		// Token: 0x040014FE RID: 5374
		private Label label2;

		// Token: 0x04001501 RID: 5377
		private Label label9;
	}
}
