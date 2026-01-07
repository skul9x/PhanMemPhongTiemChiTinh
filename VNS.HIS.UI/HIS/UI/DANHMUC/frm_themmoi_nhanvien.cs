using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000104 RID: 260
	public partial class frm_themmoi_nhanvien : Form
	{
		// Token: 0x06001B49 RID: 6985 RVA: 0x0035D880 File Offset: 0x0035BA80
		public frm_themmoi_nhanvien()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
			this.txtName.LostFocus += this.txtName_LostFocus;
		}

		// Token: 0x06001B4A RID: 6986 RVA: 0x0035D949 File Offset: 0x0035BB49
		private void InitEvents()
		{
			this.grdKhoa.SelectionChanged += this.grdKhoa_SelectionChanged;
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x0035D964 File Offset: 0x0035BB64
		private void grdKhoa_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdKhoa))
				{
					this.m_dtPhongkham.DefaultView.RowFilter = "1=1";
				}
				else
				{
					this.m_dtPhongkham.DefaultView.RowFilter = "1=1";
					this.m_dtPhongkham.DefaultView.RowFilter = "ma_cha=" + Utility.sDbnull(this.grdKhoa.GetValue(DmucKhoaphong.Columns.MaCha), "-1");
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001B4C RID: 6988 RVA: 0x0035DA04 File Offset: 0x0035BC04
		private void uiGroupBox1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001B4D RID: 6989 RVA: 0x0035DA07 File Offset: 0x0035BC07
		private void txtName_LostFocus(object sender, EventArgs e)
		{
			this.txtName.Text = Utility.chuanhoachuoi(this.txtName.Text);
		}

		// Token: 0x06001B4E RID: 6990 RVA: 0x0035DA26 File Offset: 0x0035BC26
		private void txtSpecMoney_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06001B4F RID: 6991 RVA: 0x0035DA30 File Offset: 0x0035BC30
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001B50 RID: 6992 RVA: 0x0035DA3C File Offset: 0x0035BC3C
		private void InitialData()
		{
			try
			{
				DataTable dataTable = THU_VIEN_CHUNG.LayDulieuDanhmucChung("LOAINHANVIEN", true);
				this.cboStaffType.DataSource = dataTable.DefaultView;
				dataTable.DefaultView.Sort = DmucChung.Columns.SttHthi;
				this.cboStaffType.ValueMember = DmucChung.Columns.Ma;
				this.cboStaffType.DisplayMember = DmucChung.Columns.Ten;
				this.m_dtDepartmentList = THU_VIEN_CHUNG.Laydanhmuckhoa("ALL", -1);
				DataBinding.BindData(this.cboUpLevel, this.m_dtDepartmentList, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong);
				this.cboUpLevel_SelectedIndexChanged(this.cboUpLevel, new EventArgs());
				DataTable dataTable2 = new DataTable();
				if (this.em_Action == action.Insert)
				{
					dataTable2 = new Select().From(SysUser.Schema).Where(SysUser.Columns.PkSuid).NotIn(new object[]
					{
						new Select(new string[]
						{
							DmucNhanvien.Columns.UserName
						}).From(DmucNhanvien.Schema)
					}).ExecuteDataSet().Tables[0];
					DataBinding.BindData(this.cboUserName, dataTable2, SysUser.Columns.PkSuid, SysUser.Columns.PkSuid);
				}
				else
				{
					dataTable2 = new Select().From(SysUser.Schema).ExecuteDataSet().Tables[0];
					DataBinding.BindData(this.cboUserName, dataTable2, SysUser.Columns.PkSuid, SysUser.Columns.PkSuid);
				}
				this.txtUID.Init(dataTable2, new List<string>
				{
					SysUser.Columns.PkSuid,
					SysUser.Columns.PkSuid,
					SysUser.Columns.PkSuid
				});
				this.m_dtKhoThuoc = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOCVaTuThuoc();
				Utility.SetDataSourceForDataGridEx(this.grdKhoThuoc, this.m_dtKhoThuoc, true, true, "1=1", TDmucKho.Columns.SttHthi);
				this.m_dtPhongkham = THU_VIEN_CHUNG.LaydanhmucPhong(0);
				Utility.SetDataSourceForDataGridEx(this.grdPhongkham, this.m_dtPhongkham, false, true, "1=1", VDmucKhoaphong.Columns.SttHthi);
				this.m_dtKhoangoaitru = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				Utility.SetDataSourceForDataGridEx(this.grdKhoa, this.m_dtKhoangoaitru, false, true, "1=1", VDmucKhoaphong.Columns.SttHthi);
				this.m_dtKhoanoitru = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
				Utility.SetDataSourceForDataGridEx(this.grdKhoanoitru, this.m_dtKhoanoitru, false, true, "1=1", VDmucKhoaphong.Columns.SttHthi);
				DataTable dataSource = new Select().From(DmucChung.Schema).Where(DmucChung.Columns.Loai).IsEqualTo("QUYENNHANVIEN").ExecuteDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx_Basic(this.grdQuyen, dataSource, true, true, "1=1", DmucChung.Columns.SttHthi + "," + DmucChung.Columns.Ten);
				Utility.SetDataSourceForDataGridEx_Basic(this.grdLoaiThuoc, SPs.DmucLaydanhsachLoaithuoc("-1").GetDataSet().Tables[0], true, true, "1=1", "stt_nhomthuoc," + DmucLoaithuoc.Columns.SttHthi + "," + DmucLoaithuoc.Columns.TenLoaithuoc);
				Utility.SetDataSourceForDataGridEx_Basic(this.grdDichvuCls, new Select().From(DmucChung.Schema).Where(DmucChung.Columns.Loai).IsEqualTo("LOAIDICHVUCLS").ExecuteDataSet().Tables[0], true, true, "1=1", DmucChung.Columns.SttHthi + "," + DmucChung.Columns.Ten);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06001B51 RID: 6993 RVA: 0x0035DDC0 File Offset: 0x0035BFC0
		private void frm_themmoi_nhanvien_Load(object sender, EventArgs e)
		{
			this.InitialData();
			if (this.em_Action == action.Update)
			{
				this.GetData();
			}
			this.SetStatusAlter();
		}

		// Token: 0x06001B52 RID: 6994 RVA: 0x0035DDF4 File Offset: 0x0035BFF4
		private void frm_themmoi_nhanvien_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06001B53 RID: 6995 RVA: 0x0035DE64 File Offset: 0x0035C064
		private void SetStatusAlter()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			if (string.IsNullOrEmpty(this.txtStaffCode.Text.Trim()))
			{
				Utility.SetMsg(this.lblMsg, "Bạn nhập phải nhập mã nhân viên", true);
				this.txtStaffCode.Focus();
			}
			if (string.IsNullOrEmpty(this.txtName.Text))
			{
				Utility.SetMsg(this.lblMsg, "Bạn nhập tên nhân viên", true);
				this.txtName.Focus();
			}
			if (this.cboStaffType.SelectedIndex <= -1)
			{
				Utility.SetMsg(this.lblMsg, "Bạn nhập loại nhân viên", true);
				this.cboStaffType.Focus();
			}
		}

		// Token: 0x06001B54 RID: 6996 RVA: 0x0035DF2C File Offset: 0x0035C12C
		private void PerformAction()
		{
			switch (this.em_Action)
			{
			case action.Insert:
				if (this.isValidData())
				{
					this.PerformActionInsert();
				}
				break;
			case action.Update:
				if (this.isValidData())
				{
					this.PerformActionUpdate();
				}
				break;
			}
		}

		// Token: 0x06001B55 RID: 6997 RVA: 0x0035DF7C File Offset: 0x0035C17C
		private bool isValidData()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			bool result;
			if (string.IsNullOrEmpty(this.txtStaffCode.Text))
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập mã nhân viên", true);
				this.txtStaffCode.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtName.Text))
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập tên nhân viên", true);
				this.txtName.Focus();
				result = false;
			}
			else
			{
				SqlQuery sqlQuery = new Select().From(DmucNhanvien.Schema).Where(DmucNhanvien.Columns.MaNhanvien).IsEqualTo(this.txtStaffCode.Text);
				if (this.em_Action == action.Update)
				{
					sqlQuery.And(DmucNhanvien.Columns.IdNhanvien).IsNotEqualTo(Utility.Int32Dbnull(this.txtID.Text, -1));
				}
				if (sqlQuery.GetRecordCount() > 0)
				{
					Utility.SetMsg(this.lblMsg, "Tồn tại mã nhân viên", true);
					this.txtStaffCode.Focus();
					result = false;
				}
				else
				{
					if (this.txtUID.MyID != "-1")
					{
						SqlQuery sqlQuery2 = new Select().From(DmucNhanvien.Schema).Where(DmucNhanvien.Columns.UserName).IsEqualTo(this.txtUID.MyID);
						if (this.em_Action == action.Update)
						{
							sqlQuery2.And(DmucNhanvien.Columns.IdNhanvien).IsNotEqualTo(Utility.Int32Dbnull(this.txtID.Text, -1));
						}
						if (sqlQuery2.GetRecordCount() > 0)
						{
							Utility.SetMsg(this.lblMsg, "Tên đăng nhập đã gán cho một nhân viên khác", true);
							this.txtUID.Focus();
							return false;
						}
					}
					if (this.cboUserName.SelectedValue != "-1")
					{
						SqlQuery sqlQuery2 = new Select().From(DmucNhanvien.Schema).Where(DmucNhanvien.Columns.UserName).IsEqualTo(this.cboUserName.SelectedValue);
						if (this.em_Action == action.Update)
						{
							sqlQuery2.And(DmucNhanvien.Columns.IdNhanvien).IsNotEqualTo(Utility.Int32Dbnull(this.txtID.Text, -1));
						}
						if (sqlQuery2.GetRecordCount() > 0)
						{
							Utility.SetMsg(this.lblMsg, "Tên đăng nhập đã gán cho một nhân viên khác", true);
							this.cboUserName.Focus();
							return false;
						}
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001B56 RID: 6998 RVA: 0x0035E224 File Offset: 0x0035C424
		private void PerformActionInsert()
		{
			DmucNhanvien objDmucNhanvien = this.TaoDoituongNhanvien();
			QheNhanvienDanhmucCollection qheNhanvienDanhmuc = this.GetQheNhanvienDanhmuc(objDmucNhanvien);
			QheNhanvienKhoCollection quanheNhanVienKho = this.GetQuanheNhanVienKho(objDmucNhanvien);
			QheBacsiKhoaphongCollection quanheBsi_khoaphong = this.GetQuanheBsi_khoaphong(objDmucNhanvien);
			QheNhanvienQuyensudungCollection quanheNhanVienQuyen = this.GetQuanheNhanVienQuyen(objDmucNhanvien);
			string text = dmucnhanvien_busrule.Insert(objDmucNhanvien, quanheNhanVienKho, quanheBsi_khoaphong, quanheNhanVienQuyen, qheNhanvienDanhmuc);
			if (text == string.Empty)
			{
				DataRow dataRow = this.p_dtStaffList.NewRow();
				dataRow[DmucNhanvien.Columns.NguoiTao] = globalVariables.UserName;
				dataRow[DmucNhanvien.Columns.NgayTao] = globalVariables.SysDate;
				dataRow[DmucNhanvien.Columns.IdNhanvien] = Utility.Int32Dbnull(this._Query.GetMax(DmucNhanvien.Columns.IdNhanvien), -1);
				dataRow[DmucNhanvien.Columns.MaNhanvien] = this.txtStaffCode.Text;
				dataRow[DmucNhanvien.Columns.TrangThai] = (this.chkHienThi.Checked ? 1 : 0);
				dataRow[DmucNhanvien.Columns.TenNhanvien] = Utility.sDbnull(this.txtName.Text, "");
				dataRow[DmucNhanvien.Columns.MaChungchi] = Utility.sDbnull(this.txtMachungchi.Text, "");
				dataRow[DmucNhanvien.Columns.MotaThem] = Utility.DoTrim(this.txtmotathem.Text);
				dataRow[DmucNhanvien.Columns.IdKhoa] = Utility.Int16Dbnull(this.cboUpLevel.SelectedValue, 1);
				dataRow[DmucNhanvien.Columns.TrangThai] = (this.chkHienThi.Checked ? 1 : 0);
				dataRow["ten_khoa"] = Utility.sDbnull(this.cboUpLevel.Text, "");
				dataRow[DmucNhanvien.Columns.IdPhong] = Utility.Int16Dbnull(this.cboDepart.SelectedValue, 1);
				dataRow["ten_phong"] = Utility.sDbnull(this.cboDepart.Text, "");
				dataRow["ten_loainhanvien"] = Utility.sDbnull(this.cboStaffType.Text, "");
				dataRow[DmucNhanvien.Columns.UserName] = Utility.sDbnull(this.cboUserName.SelectedValue, "");
				dataRow[DmucNhanvien.Columns.MaLoainhanvien] = Utility.sDbnull(this.cboStaffType.SelectedValue, "");
				this.p_dtStaffList.Rows.InsertAt(dataRow, 0);
				base.Close();
			}
			else
			{
				Utility.ShowMsg(text);
			}
		}

		// Token: 0x06001B57 RID: 6999 RVA: 0x0035E4C8 File Offset: 0x0035C6C8
		private QheNhanvienKhoCollection GetQuanheNhanVienKho(DmucNhanvien objDmucNhanvien)
		{
			QheNhanvienKhoCollection qheNhanvienKhoCollection = new QheNhanvienKhoCollection();
			foreach (GridEXRow gridEXRow in this.grdKhoThuoc.GetCheckedRows())
			{
				qheNhanvienKhoCollection.Add(new QheNhanvienKho
				{
					IdKho = Utility.Int16Dbnull(gridEXRow.Cells[TDmucKho.Columns.IdKho].Value),
					IdNhanvien = objDmucNhanvien.IdNhanvien,
					IsNew = true
				});
			}
			return qheNhanvienKhoCollection;
		}

		// Token: 0x06001B58 RID: 7000 RVA: 0x0035E554 File Offset: 0x0035C754
		private QheNhanvienQuyensudungCollection GetQuanheNhanVienQuyen(DmucNhanvien objDmucNhanvien)
		{
			QheNhanvienQuyensudungCollection qheNhanvienQuyensudungCollection = new QheNhanvienQuyensudungCollection();
			foreach (GridEXRow gridEXRow in this.grdQuyen.GetCheckedRows())
			{
				qheNhanvienQuyensudungCollection.Add(new QheNhanvienQuyensudung
				{
					Ma = Utility.sDbnull(gridEXRow.Cells[QheNhanvienQuyensudung.Columns.Ma].Value),
					IdNhanvien = objDmucNhanvien.IdNhanvien,
					Loai = Utility.sDbnull(gridEXRow.Cells[QheNhanvienQuyensudung.Columns.Loai].Value),
					IsNew = true
				});
			}
			return qheNhanvienQuyensudungCollection;
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x0035E604 File Offset: 0x0035C804
		private QheBacsiKhoaphongCollection GetQuanheBsi_khoaphong(DmucNhanvien objDmucNhanvien)
		{
			QheBacsiKhoaphongCollection qheBacsiKhoaphongCollection = new QheBacsiKhoaphongCollection();
			foreach (GridEXRow gridEXRow in this.grdKhoanoitru.GetCheckedRows())
			{
				qheBacsiKhoaphongCollection.Add(new QheBacsiKhoaphong
				{
					IdKhoa = (int)Utility.Int16Dbnull(gridEXRow.Cells[DmucKhoaphong.Columns.IdKhoaphong].Value),
					IdBacsi = (int)objDmucNhanvien.IdNhanvien,
					Noitru = 1,
					IdPhong = -1,
					IsNew = true
				});
			}
			foreach (GridEXRow gridEXRow in this.grdPhongkham.GetCheckedRows())
			{
				qheBacsiKhoaphongCollection.Add(new QheBacsiKhoaphong
				{
					IdKhoa = (int)Utility.Int16Dbnull(gridEXRow.Cells[DmucKhoaphong.Columns.MaCha].Value),
					IdBacsi = (int)objDmucNhanvien.IdNhanvien,
					Noitru = 0,
					IdPhong = (int)Utility.Int16Dbnull(gridEXRow.Cells[DmucKhoaphong.Columns.IdKhoaphong].Value),
					IsNew = true
				});
			}
			return qheBacsiKhoaphongCollection;
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x0035E740 File Offset: 0x0035C940
		private QheNhanvienDanhmucCollection GetQheNhanvienDanhmuc(DmucNhanvien objDmucNhanvien)
		{
			QheNhanvienDanhmucCollection qheNhanvienDanhmucCollection = new QheNhanvienDanhmucCollection();
			foreach (GridEXRow gridEXRow in this.grdLoaiThuoc.GetCheckedRows())
			{
				qheNhanvienDanhmucCollection.Add(new QheNhanvienDanhmuc
				{
					IdDichvu = Utility.sDbnull(gridEXRow.Cells[DmucLoaithuoc.Columns.IdLoaithuoc].Value),
					IdNhanvien = objDmucNhanvien.IdNhanvien,
					Loai = 1,
					IsNew = true
				});
			}
			foreach (GridEXRow gridEXRow in this.grdDichvuCls.GetCheckedRows())
			{
				qheNhanvienDanhmucCollection.Add(new QheNhanvienDanhmuc
				{
					IdDichvu = Utility.sDbnull(gridEXRow.Cells[DmucChung.Columns.Ma].Value),
					IdNhanvien = objDmucNhanvien.IdNhanvien,
					Loai = 0,
					IsNew = true
				});
			}
			return qheNhanvienDanhmucCollection;
		}

		// Token: 0x06001B5B RID: 7003 RVA: 0x0035E850 File Offset: 0x0035CA50
		private DmucNhanvien TaoDoituongNhanvien()
		{
			DmucNhanvien dmucNhanvien;
			if (this.em_Action == action.Update)
			{
				dmucNhanvien = ReadOnlyRecord<DmucNhanvien>.FetchByID((int)Utility.Int16Dbnull(this.txtID.Text, -1));
				dmucNhanvien.MarkOld();
				dmucNhanvien.IsNew = false;
				dmucNhanvien.IsLoaded = true;
			}
			else
			{
				dmucNhanvien = new DmucNhanvien();
				dmucNhanvien.IsNew = true;
			}
			dmucNhanvien.MaNhanvien = Utility.sDbnull(this.txtStaffCode.Text);
			dmucNhanvien.MaChungchi = Utility.sDbnull(this.txtMachungchi.Text, "");
			dmucNhanvien.TenNhanvien = Utility.sDbnull(this.txtName.Text);
			dmucNhanvien.IdPhong = Utility.Int16Dbnull(this.cboDepart.SelectedValue, -1);
			dmucNhanvien.IdKhoa = new int?(Utility.Int32Dbnull(this.cboUpLevel.SelectedValue, -1));
			dmucNhanvien.MaLoainhanvien = Utility.sDbnull(this.cboStaffType.SelectedValue, "-1");
			dmucNhanvien.UserName = Utility.sDbnull(this.cboUserName.SelectedValue, "");
			dmucNhanvien.TrangThai = new byte?(Convert.ToByte(this.chkHienThi.Checked ? 1 : 0));
			dmucNhanvien.MotaThem = Utility.DoTrim(this.txtmotathem.Text);
			dmucNhanvien.NgayTao = new DateTime?(globalVariables.SysDate);
			dmucNhanvien.NguoiTao = globalVariables.UserName;
			return dmucNhanvien;
		}

		// Token: 0x06001B5C RID: 7004 RVA: 0x0035E9D4 File Offset: 0x0035CBD4
		private void PerformActionUpdate()
		{
			try
			{
				DmucNhanvien objDmucNhanvien = this.TaoDoituongNhanvien();
				QheNhanvienDanhmucCollection qheNhanvienDanhmuc = this.GetQheNhanvienDanhmuc(objDmucNhanvien);
				QheNhanvienKhoCollection quanheNhanVienKho = this.GetQuanheNhanVienKho(objDmucNhanvien);
				QheBacsiKhoaphongCollection quanheBsi_khoaphong = this.GetQuanheBsi_khoaphong(objDmucNhanvien);
				QheNhanvienQuyensudungCollection quanheNhanVienQuyen = this.GetQuanheNhanVienQuyen(objDmucNhanvien);
				string text = dmucnhanvien_busrule.Insert(objDmucNhanvien, quanheNhanVienKho, quanheBsi_khoaphong, quanheNhanVienQuyen, qheNhanvienDanhmuc);
				if (text == string.Empty)
				{
					DataRow[] array = this.p_dtStaffList.Select(DmucNhanvien.Columns.IdNhanvien + "=" + Utility.Int32Dbnull(this.txtID.Text, -1));
					if (array.GetLength(0) > 0)
					{
						array[0][DmucNhanvien.Columns.UserName] = Utility.sDbnull(this.cboUserName.SelectedValue);
						array[0][DmucNhanvien.Columns.MaLoainhanvien] = Utility.sDbnull(this.cboStaffType.SelectedValue, -1);
						array[0][DmucNhanvien.Columns.MaChungchi] = Utility.sDbnull(this.txtMachungchi.Text, "");
						array[0]["ten_loainhanvien"] = Utility.sDbnull(this.cboStaffType.Text, "");
						array[0]["ten_phong"] = Utility.sDbnull(this.cboDepart.Text, -1);
						array[0][DmucNhanvien.Columns.IdPhong] = Utility.Int32Dbnull(this.cboDepart.SelectedValue, -1);
						array[0]["ten_khoa"] = Utility.sDbnull(this.cboUpLevel.Text, -1);
						array[0][DmucNhanvien.Columns.IdKhoa] = Utility.Int32Dbnull(this.cboUpLevel.SelectedValue, -1);
						array[0][DmucNhanvien.Columns.MaNhanvien] = this.txtStaffCode.Text;
						array[0][DmucNhanvien.Columns.TenNhanvien] = Utility.sDbnull(this.txtName.Text, "");
						array[0][DmucNhanvien.Columns.MotaThem] = Utility.DoTrim(this.txtmotathem.Text);
						array[0][DmucNhanvien.Columns.TrangThai] = (this.chkHienThi.Checked ? 1 : 0);
						array[0][DmucNhanvien.Columns.NguoiSua] = globalVariables.UserName;
					}
					this.p_dtStaffList.AcceptChanges();
					base.Close();
				}
				else
				{
					Utility.ShowMsg(text);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x0035EC88 File Offset: 0x0035CE88
		private void AutocheckPhongkham(string danhmucphongkham)
		{
			try
			{
				if (!string.IsNullOrEmpty(danhmucphongkham))
				{
					string[] array = danhmucphongkham.Split(new char[]
					{
						','
					});
					foreach (GridEXRow gridEXRow in this.grdPhongkham.GetDataRows())
					{
						foreach (string text in array)
						{
							if (!string.IsNullOrEmpty(text))
							{
								if (Utility.sDbnull(gridEXRow.Cells[DmucKhoaphong.Columns.IdKhoaphong].Value, "-1") == Utility.sDbnull(text))
								{
									gridEXRow.IsChecked = true;
									break;
								}
								gridEXRow.IsChecked = false;
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x0035ED80 File Offset: 0x0035CF80
		private void GetData()
		{
			DmucNhanvien dmucNhanvien = ReadOnlyRecord<DmucNhanvien>.FetchByID(Utility.Int32Dbnull(this.txtID.Text, -1));
			if (dmucNhanvien != null)
			{
				this.txtName.Text = Utility.sDbnull(dmucNhanvien.TenNhanvien);
				this.txtStaffCode.Text = Utility.sDbnull(dmucNhanvien.MaNhanvien);
				this.txtMachungchi.Text = Utility.sDbnull(dmucNhanvien.MaChungchi, "");
				this.cboStaffType.SelectedIndex = Utility.GetSelectedIndex(this.cboStaffType, dmucNhanvien.MaLoainhanvien.ToString());
				this.txtUID.SetCode(dmucNhanvien.UserName);
				this.cboUserName.SelectedIndex = Utility.GetSelectedIndex(this.cboUserName, dmucNhanvien.UserName);
				this.cboUpLevel.SelectedIndex = Utility.GetSelectedIndex(this.cboUpLevel, dmucNhanvien.IdKhoa.ToString());
				this.cboDepart.SelectedIndex = Utility.GetSelectedIndex(this.cboDepart, dmucNhanvien.IdPhong.ToString());
				this.chkHienThi.Checked = (Utility.Int32Dbnull(dmucNhanvien.TrangThai, 0) == 1);
				this.LoadQuanHeNhanVienKho();
				this.LoadQuanHeNhanVienQuyen();
				this.LoadQheBS_khoanoitru();
				this.LoadQheBS_khoangoaitru();
				this.LoadQheLoaithuoc();
				this.LoadQheDichvuCLS();
			}
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x0035EF38 File Offset: 0x0035D138
		private void LoadQheLoaithuoc()
		{
			QheNhanvienDanhmucCollection source = new Select().From(QheNhanvienDanhmuc.Schema).Where(QheNhanvienDanhmuc.Columns.IdNhanvien).IsEqualTo(Utility.Int32Dbnull(this.txtID.Text)).And(QheNhanvienDanhmuc.Columns.Loai).IsEqualTo(1).ExecuteAsCollection<QheNhanvienDanhmucCollection>();
			GridEXRow[] dataRows = this.grdLoaiThuoc.GetDataRows();
			for (int i = 0; i < dataRows.Length; i++)
			{
				GridEXRow gridExRow = dataRows[i];
				gridExRow.BeginEdit();
				IEnumerable<QheNhanvienDanhmuc> source2 = from kho in source.AsEnumerable<QheNhanvienDanhmuc>()
				where kho.IdDichvu == Utility.sDbnull(gridExRow.Cells[DmucLoaithuoc.Columns.IdLoaithuoc].Value)
				select kho;
				if (source2.Count<QheNhanvienDanhmuc>() > 0)
				{
					gridExRow.IsChecked = true;
				}
				else
				{
					gridExRow.IsChecked = false;
				}
				gridExRow.EndEdit();
			}
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x0035F084 File Offset: 0x0035D284
		private void LoadQheDichvuCLS()
		{
			QheNhanvienDanhmucCollection source = new Select().From(QheNhanvienDanhmuc.Schema).Where(QheNhanvienDanhmuc.Columns.IdNhanvien).IsEqualTo(Utility.Int32Dbnull(this.txtID.Text)).And(QheNhanvienDanhmuc.Columns.Loai).IsEqualTo(0).ExecuteAsCollection<QheNhanvienDanhmucCollection>();
			GridEXRow[] dataRows = this.grdDichvuCls.GetDataRows();
			for (int i = 0; i < dataRows.Length; i++)
			{
				GridEXRow gridExRow = dataRows[i];
				gridExRow.BeginEdit();
				IEnumerable<QheNhanvienDanhmuc> source2 = from kho in source.AsEnumerable<QheNhanvienDanhmuc>()
				where kho.IdDichvu == Utility.sDbnull(gridExRow.Cells[DmucChung.Columns.Ma].Value)
				select kho;
				if (source2.Count<QheNhanvienDanhmuc>() > 0)
				{
					gridExRow.IsChecked = true;
				}
				else
				{
					gridExRow.IsChecked = false;
				}
				gridExRow.EndEdit();
			}
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x0035F1CC File Offset: 0x0035D3CC
		private void LoadQheBS_khoanoitru()
		{
			QheBacsiKhoaphongCollection source = new Select().From(QheBacsiKhoaphong.Schema).Where(QheBacsiKhoaphong.Columns.IdBacsi).IsEqualTo(Utility.Int32Dbnull(this.txtID.Text)).And(QheBacsiKhoaphong.Columns.Noitru).IsEqualTo(1).ExecuteAsCollection<QheBacsiKhoaphongCollection>();
			GridEXRow[] dataRows = this.grdKhoanoitru.GetDataRows();
			for (int i = 0; i < dataRows.Length; i++)
			{
				GridEXRow gridExRow = dataRows[i];
				gridExRow.BeginEdit();
				IEnumerable<QheBacsiKhoaphong> source2 = from kho in source.AsEnumerable<QheBacsiKhoaphong>()
				where kho.IdKhoa == Utility.Int32Dbnull(gridExRow.Cells[DmucKhoaphong.Columns.IdKhoaphong].Value)
				select kho;
				if (source2.Count<QheBacsiKhoaphong>() > 0)
				{
					gridExRow.IsChecked = true;
				}
				else
				{
					gridExRow.IsChecked = false;
				}
				gridExRow.EndEdit();
			}
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x0035F354 File Offset: 0x0035D554
		private void LoadQheBS_khoangoaitru()
		{
			QheBacsiKhoaphongCollection source = new Select().From(QheBacsiKhoaphong.Schema).Where(QheBacsiKhoaphong.Columns.IdBacsi).IsEqualTo(Utility.Int32Dbnull(this.txtID.Text)).And(QheBacsiKhoaphong.Columns.Noitru).IsEqualTo(0).ExecuteAsCollection<QheBacsiKhoaphongCollection>();
			GridEXRow[] dataRows = this.grdKhoa.GetDataRows();
			for (int i = 0; i < dataRows.Length; i++)
			{
				GridEXRow gridExRow = dataRows[i];
				gridExRow.BeginEdit();
				IEnumerable<QheBacsiKhoaphong> source2 = from kho in source.AsEnumerable<QheBacsiKhoaphong>()
				where kho.IdKhoa == Utility.Int32Dbnull(gridExRow.Cells[DmucKhoaphong.Columns.IdKhoaphong].Value)
				select kho;
				if (source2.Count<QheBacsiKhoaphong>() > 0)
				{
					gridExRow.IsChecked = true;
				}
				else
				{
					gridExRow.IsChecked = false;
				}
				gridExRow.EndEdit();
			}
			dataRows = this.grdPhongkham.GetDataRows();
			for (int i = 0; i < dataRows.Length; i++)
			{
				GridEXRow gridExRow = dataRows[i];
				gridExRow.BeginEdit();
				IEnumerable<QheBacsiKhoaphong> source2 = from kho in source.AsEnumerable<QheBacsiKhoaphong>()
				where kho.IdPhong == Utility.Int32Dbnull(gridExRow.Cells[DmucKhoaphong.Columns.IdKhoaphong].Value)
				select kho;
				if (source2.Count<QheBacsiKhoaphong>() > 0)
				{
					gridExRow.IsChecked = true;
				}
				else
				{
					gridExRow.IsChecked = false;
				}
				gridExRow.EndEdit();
			}
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x0035F558 File Offset: 0x0035D758
		private void LoadQuanHeNhanVienQuyen()
		{
			QheNhanvienQuyensudungCollection source = new Select().From(QheNhanvienQuyensudung.Schema).Where(QheNhanvienQuyensudung.Columns.IdNhanvien).IsEqualTo(Utility.Int32Dbnull(this.txtID.Text)).ExecuteAsCollection<QheNhanvienQuyensudungCollection>();
			GridEXRow[] dataRows = this.grdQuyen.GetDataRows();
			for (int i = 0; i < dataRows.Length; i++)
			{
				GridEXRow gridExRow = dataRows[i];
				gridExRow.BeginEdit();
				IEnumerable<QheNhanvienQuyensudung> source2 = from kho in source.AsEnumerable<QheNhanvienQuyensudung>()
				where kho.Ma == Utility.sDbnull(gridExRow.Cells[QheNhanvienQuyensudung.Columns.Ma].Value)
				select kho;
				if (source2.Count<QheNhanvienQuyensudung>() > 0)
				{
					gridExRow.IsChecked = true;
				}
				else
				{
					gridExRow.IsChecked = false;
				}
				gridExRow.EndEdit();
			}
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x0035F68C File Offset: 0x0035D88C
		private void LoadQuanHeNhanVienKho()
		{
			QheNhanvienKhoCollection source = new Select().From(QheNhanvienKho.Schema).Where(QheNhanvienKho.Columns.IdNhanvien).IsEqualTo(Utility.Int32Dbnull(this.txtID.Text)).ExecuteAsCollection<QheNhanvienKhoCollection>();
			GridEXRow[] dataRows = this.grdKhoThuoc.GetDataRows();
			for (int i = 0; i < dataRows.Length; i++)
			{
				GridEXRow gridExRow = dataRows[i];
				gridExRow.BeginEdit();
				IEnumerable<QheNhanvienKho> source2 = from kho in source.AsEnumerable<QheNhanvienKho>()
				where (int)kho.IdKho == Utility.Int32Dbnull(gridExRow.Cells[TDmucKho.Columns.IdKho].Value)
				select kho;
				if (source2.Count<QheNhanvienKho>() > 0)
				{
					gridExRow.Cells["IsChon"].Value = 1;
					gridExRow.IsChecked = true;
				}
				else
				{
					gridExRow.Cells["IsChon"].Value = 0;
					gridExRow.IsChecked = false;
				}
				gridExRow.EndEdit();
			}
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x0035F7C0 File Offset: 0x0035D9C0
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.PerformAction();
		}

		// Token: 0x06001B66 RID: 7014 RVA: 0x0035F7CC File Offset: 0x0035D9CC
		private void cboUpLevel_SelectedIndexChanged(object sender, EventArgs e)
		{
			DataTable data = new DataTable();
			data = THU_VIEN_CHUNG.Laydanhsachphongthuockhoa(Utility.Int32Dbnull(this.cboUpLevel.SelectedValue, -1), -1);
			DataBinding.BindData(this.cboDepart, data, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong);
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x0035F814 File Offset: 0x0035DA14
		private void cboUserName_SelectedValueChanged(object sender, EventArgs e)
		{
			DataTable dataTable = new Select(new string[]
			{
				"*"
			}).From(SysUser.Schema).Where(SysUser.Columns.PkSuid).IsEqualTo(Utility.sDbnull(this.cboUserName.SelectedValue)).ExecuteDataSet().Tables[0];
			if (dataTable != null && this.em_Action == action.Insert)
			{
				foreach (DataRow dataRow in dataTable.AsEnumerable())
				{
					this.txtName.Text = dataRow["sFullName"].ToString();
					this.txtStaffCode.Text = dataRow["PK_sUID"].ToString();
					this.txtKhoa.Text = dataRow["sDepart"].ToString();
				}
			}
		}

		// Token: 0x04002CB7 RID: 11447
		private DataTable m_dtDepartmentList = new DataTable();

		// Token: 0x04002CB8 RID: 11448
		private DataTable m_dtDepartmentListUp = new DataTable();

		// Token: 0x04002CB9 RID: 11449
		public bool m_blnCancel = true;

		// Token: 0x04002CBA RID: 11450
		public string UserName = "";

		// Token: 0x04002CBB RID: 11451
		public DataTable p_dtStaffList = new DataTable();

		// Token: 0x04002CBC RID: 11452
		public action em_Action = action.Insert;

		// Token: 0x04002CBD RID: 11453
		public bool m_blnCallFromMenu = true;

		// Token: 0x04002CBE RID: 11454
		public DmucNhanvien m_objObjectReturn = null;

		// Token: 0x04002CBF RID: 11455
		private DataTable m_dtPhongkham = new DataTable();

		// Token: 0x04002CC0 RID: 11456
		private DataTable m_dtKhoangoaitru = new DataTable();

		// Token: 0x04002CC1 RID: 11457
		private DataTable m_dtKhoanoitru = new DataTable();

		// Token: 0x04002CC2 RID: 11458
		private DataTable m_dtKhoThuoc = new DataTable();

		// Token: 0x04002CC3 RID: 11459
		private Query _Query = DmucNhanvien.CreateQuery();
	}
}
