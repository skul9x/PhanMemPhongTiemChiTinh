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
using MaskedTextBox;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UCs;
using VNS.HIS.UI.Baocao;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000A5 RID: 165
	public partial class frm_themmoi_PhieutrathuocNhacungcap : Form
	{
		// Token: 0x06000D17 RID: 3351 RVA: 0x001A1CC8 File Offset: 0x0019FEC8
		public frm_themmoi_PhieutrathuocNhacungcap(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
			this.dtNgayNhap.Value = globalVariables.SysDate;
			this.cmdExit.Click += this.cmdExit_Click;
			this.grdKhoXuat.KeyDown += this.grdKhoXuat_KeyDown;
			base.KeyDown += this.frm_themmoi_PhieutrathuocNhacungcap_KeyDown;
			this.txtNhacungcap._OnEnterMe += this.txtNhacungcap__OnEnterMe;
			this.txtNhacungcap._OnShowData += this.txtNhacungcap__OnShowData;
			this.txtLyDoNhap._OnShowData += this.txtLyDoNhap__OnShowData;
			this.txtthuoc._OnEnterMe += this.txtthuoc__OnEnterMe;
			this.txtthuoc._OnSelectionChanged += this.txtthuoc__OnSelectionChanged;
			this.cmdAddDetail.Click += this.cmdAddDetail_Click;
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x001A1E38 File Offset: 0x001A0038
		private void cmdAddDetail_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.isValidDetailData())
				{
					if (Utility.isValidGrid(this.grdKhoXuat))
					{
						int value = Utility.Int32Dbnull(this.grdKhoXuat.CurrentRow.Cells["SO_LUONG"].Value, 0);
						if (Utility.DecimaltoDbnull(this.txtSoluongdutru.Text, -1) > value)
						{
							Utility.SetMsg(this.lblMsg, string.Format("Số lượng hủy {0} phải <= Số lượng có {1}", this.txtSoluongdutru.Text, value.ToString()), true);
							this.txtSoluongdutru.SelectAll();
							this.txtSoluongdutru.Focus();
						}
						else
						{
							this.grdKhoXuat.CurrentRow.BeginEdit();
							this.grdKhoXuat.CurrentRow.Cells["SO_LUONG_CHUYEN"].Value = Utility.DecimaltoDbnull(this.txtSoluongdutru.Text, -1);
							this.AddDetailNext(this.grdKhoXuat.CurrentRow);
							this.grdKhoXuat.CurrentRow.EndEdit();
							this.txtSoluongdutru.Clear();
							this.txtthuoc.ClearText();
							this.txtthuoc.Focus();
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
				this.ModifyCommand();
			}
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x001A1FEC File Offset: 0x001A01EC
		private bool isValidDetailData()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			bool result;
			if (this.txtthuoc.MyID == this.txtthuoc.DefaultID)
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn thuốc hủy", true);
				this.txtthuoc.Focus();
				result = false;
			}
			else if (Utility.DecimaltoDbnull(this.txtSoluongdutru.Text, -1) <= 0m)
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập số lượng hủy", true);
				this.txtSoluongdutru.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x001A2120 File Offset: 0x001A0320
		private void txtthuoc__OnSelectionChanged()
		{
			try
			{
				int _idthuoc = Utility.Int32Dbnull(this.txtthuoc.MyID, -1);
				if (_idthuoc > 0)
				{
					IEnumerable<GridEXRow> source = from p in this.grdKhoXuat.GetDataRows()
					where Utility.Int32Dbnull(p.Cells[DmucThuoc.Columns.IdThuoc].Value, 0) == _idthuoc
					select p;
					if (source.Count<GridEXRow>() > 0)
					{
						this.cmdAddDetail.Enabled = true;
						this.grdKhoXuat.MoveTo(source.First<GridEXRow>());
					}
					else
					{
						this.cmdAddDetail.Enabled = false;
					}
					IEnumerable<GridEXRow> source2 = from p in this.grdPhieuXuatChiTiet.GetDataRows()
					where Utility.Int32Dbnull(p.Cells[DmucThuoc.Columns.IdThuoc].Value, 0) == _idthuoc
					select p;
					if (source2.Count<GridEXRow>() > 0)
					{
						this.grdPhieuXuatChiTiet.MoveTo(source2.First<GridEXRow>());
					}
				}
				else
				{
					this.cmdAddDetail.Enabled = false;
					this.grdKhoXuat.MoveFirst();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x001A22E8 File Offset: 0x001A04E8
		private void txtthuoc__OnEnterMe()
		{
			try
			{
				int _idthuoc = Utility.Int32Dbnull(this.txtthuoc.MyID, -1);
				if (_idthuoc > 0)
				{
					IEnumerable<GridEXRow> source = from p in this.grdKhoXuat.GetDataRows()
					where Utility.Int32Dbnull(p.Cells[DmucThuoc.Columns.IdThuoc].Value, 0) == _idthuoc
					select p;
					if (source.Count<GridEXRow>() > 0)
					{
						this.cmdAddDetail.Enabled = true;
						this.grdKhoXuat.MoveTo(source.First<GridEXRow>());
					}
					else
					{
						this.cmdAddDetail.Enabled = false;
					}
					IEnumerable<GridEXRow> source2 = from p in this.grdPhieuXuatChiTiet.GetDataRows()
					where Utility.Int32Dbnull(p.Cells[DmucThuoc.Columns.IdThuoc].Value, 0) == _idthuoc
					select p;
					if (source2.Count<GridEXRow>() > 0)
					{
						this.grdPhieuXuatChiTiet.MoveTo(source2.First<GridEXRow>());
					}
				}
				else
				{
					this.cmdAddDetail.Enabled = false;
					this.grdKhoXuat.MoveFirst();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x001A2430 File Offset: 0x001A0630
		private void txtLyDoNhap__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLyDoNhap.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtLyDoNhap.myCode;
				this.txtLyDoNhap.Init();
				this.txtLyDoNhap.SetCode(myCode);
				this.txtLyDoNhap.Focus();
			}
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x001A2494 File Offset: 0x001A0694
		private void txtNhacungcap__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtNhacungcap.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtNhacungcap.myCode;
				this.txtNhacungcap.Init();
				this.txtNhacungcap.SetCode(myCode);
				this.txtNhacungcap.Focus();
			}
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x001A24F8 File Offset: 0x001A06F8
		private void txtNhacungcap__OnEnterMe()
		{
			this.m_dtDataThuocKho.DefaultView.RowFilter = "1=1";
			this.m_dtDataPhieuChiTiet.DefaultView.RowFilter = "1=1";
			if (this.txtNhacungcap.MyCode != "-1")
			{
				this.m_dtDataThuocKho.DefaultView.RowFilter = "ma_nhacungcap='" + this.txtNhacungcap.MyCode + "'";
				this.m_dtDataPhieuChiTiet.DefaultView.RowFilter = "ma_nhacungcap='" + this.txtNhacungcap.MyCode + "'";
			}
			this.m_dtDataThuocKho.AcceptChanges();
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x001A25B4 File Offset: 0x001A07B4
		private void frm_themmoi_PhieutrathuocNhacungcap_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit_Click(this.cmdExit, new EventArgs());
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdSave_Click(this.cmdSave, new EventArgs());
			}
			if (e.KeyCode == Keys.F2)
			{
				this.grdKhoXuat.Focus();
				this.grdKhoXuat.MoveFirst();
				GridEXColumn gridEXColumn = this.grdKhoXuat.RootTable.Columns["SO_LUONG_CHUYEN"];
				this.grdKhoXuat.Col = gridEXColumn.Position;
			}
			if (e.Control && e.Alt && e.Shift && e.KeyCode == Keys.Z)
			{
				this.Test();
			}
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x001A26A0 File Offset: 0x001A08A0
		private void Test()
		{
			if (globalVariables.IsAdmin && this.m_enAction == action.Insert && Utility.isValidGrid(this.grdKhoXuat))
			{
				foreach (object obj in this.m_dtDataThuocKho.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["SO_LUONG_CHUYEN"] = Utility.Int32Dbnull(dataRow["SO_LUONG"], 0) / 2;
				}
			}
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x001A2754 File Offset: 0x001A0954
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

		// Token: 0x06000D22 RID: 3362 RVA: 0x001A27E0 File Offset: 0x001A09E0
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

		// Token: 0x06000D23 RID: 3363 RVA: 0x001A2864 File Offset: 0x001A0A64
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

		// Token: 0x06000D24 RID: 3364 RVA: 0x001A28E0 File Offset: 0x001A0AE0
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x001A28EC File Offset: 0x001A0AEC
		private void cmdInPhieuNhap_Click(object sender, EventArgs e)
		{
			int num = Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text, -1);
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(num);
			if (tphieuNhapxuatthuoc != null)
			{
				thuoc_phieuin_nhapxuat.InphieuTranhacungcap(num, "Phiếu trả nhà cung cấp", globalVariables.SysDate);
			}
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x001A2934 File Offset: 0x001A0B34
		private void InitalData()
		{
			DataBinding.BindDataCombobox(this.cboNhanVien, CommonLoadDuoc.LAYTHONGTIN_NHANVIEN(), DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.TenNhanvien, "---Nhân viên---", false);
			this.cboNhanVien.Enabled = false;
			this.LoadKho();
			this.txtNhacungcap.Init();
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x001A2984 File Offset: 0x001A0B84
		private void LoadKho()
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN();
			}
			else
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
			}
			this.cboNhanVien.SelectedValue = globalVariables.gv_intIDNhanvien;
			DataBinding.BindDataCombobox(this.cboKhoXuat, this.m_dtKhoXuat, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Kho trả---", false);
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x001A2A00 File Offset: 0x001A0C00
		private void getData()
		{
			if (this.m_enAction == action.Update)
			{
				TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text));
				if (tphieuNhapxuatthuoc != null)
				{
					this.dtNgayNhap.Value = tphieuNhapxuatthuoc.NgayHoadon;
					this.txtMaPhieu.Text = Utility.sDbnull(tphieuNhapxuatthuoc.MaPhieu);
					this.dtNgayNhap.Value = Convert.ToDateTime(tphieuNhapxuatthuoc.NgayHoadon);
					this.txtNhacungcap.SetCode(tphieuNhapxuatthuoc.MaNhacungcap);
					this.txtLyDoNhap._Text = tphieuNhapxuatthuoc.MotaThem;
					if (Utility.Int32Dbnull(tphieuNhapxuatthuoc.IdKhoxuat) > 0)
					{
						this.cboKhoXuat.SelectedValue = Utility.sDbnull(tphieuNhapxuatthuoc.IdKhoxuat);
					}
					if (Utility.Int32Dbnull(tphieuNhapxuatthuoc.IdNhanvien) > 0)
					{
						this.cboNhanVien.SelectedValue = Utility.sDbnull(tphieuNhapxuatthuoc.IdNhanvien);
					}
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

		// Token: 0x06000D29 RID: 3369 RVA: 0x001A2BA7 File Offset: 0x001A0DA7
		private void frm_themmoi_PhieutrathuocNhacungcap_Load(object sender, EventArgs e)
		{
			this.InitalData();
			this.AutocompleteThuoc();
			this.getData();
			this.ModifyCommand();
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x001A2BC8 File Offset: 0x001A0DC8
		private void AutocompleteThuoc()
		{
			try
			{
				DataTable dataTable = SPs.ThuocLaythuoctrongkhoxuatAutocomplete(new int?(Utility.Int32Dbnull(this.cboKhoXuat.SelectedValue, -1)), this.KIEU_THUOC_VT).GetDataSet().Tables[0];
				if (dataTable == null)
				{
					this.txtthuoc.dtData = null;
				}
				else
				{
					this.txtthuoc.dtData = dataTable;
					this.txtthuoc.ChangeDataSource();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x001A2C5C File Offset: 0x001A0E5C
		private void cboKhoXuat_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.getThuocTrongKho();
			this.AutocompleteThuoc();
			this.ModifyCommand();
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x001A2C74 File Offset: 0x001A0E74
		private void getThuocTrongKho()
		{
			try
			{
				this.m_dtDataThuocKho = SPs.ThuocLaythuoctrongkhoxuat(new int?(Utility.Int32Dbnull(this.cboKhoXuat.SelectedValue)), new int?(this.statusHethan), PropertyLib._HisDuocProperties.KieuThuocVattu).GetDataSet().Tables[0];
				Utility.AddColumToDataTable(ref this.m_dtDataThuocKho, "ShortName", typeof(string));
				foreach (object obj in this.m_dtDataThuocKho.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["ShortName"] = Utility.UnSignedCharacter(Utility.sDbnull(dataRow["Ten_Thuoc"]));
				}
				this.m_dtDataThuocKho.DefaultView.RowFilter = "1=1";
				if (this.txtNhacungcap.MyCode != "-1")
				{
					this.m_dtDataThuocKho.DefaultView.RowFilter = "ma_nhacungcap='" + this.txtNhacungcap.MyCode + "'";
				}
				this.m_dtDataThuocKho.AcceptChanges();
				Utility.SetDataSourceForDataGridEx(this.grdKhoXuat, this.m_dtDataThuocKho, false, true, "So_luong>0", "");
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x001A2E10 File Offset: 0x001A1010
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.IsValidData())
			{
				this.PerformAction();
			}
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x001A2E34 File Offset: 0x001A1034
		private void PerformAction()
		{
			try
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
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x001A2E94 File Offset: 0x001A1094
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
			tphieuNhapxuatthuoc.IdKhoxuat = new short?(Utility.Int16Dbnull(this.cboKhoXuat.SelectedValue, -1));
			tphieuNhapxuatthuoc.MaNhacungcap = this.txtNhacungcap.myCode;
			tphieuNhapxuatthuoc.TrangThai = new byte?(0);
			tphieuNhapxuatthuoc.MotaThem = this.txtLyDoNhap.Text;
			tphieuNhapxuatthuoc.IdNhanvien = new short?(Utility.Int16Dbnull(this.cboNhanVien.SelectedValue, -1));
			if (Utility.Int32Dbnull(tphieuNhapxuatthuoc.IdNhanvien, -1) <= 0)
			{
				tphieuNhapxuatthuoc.IdNhanvien = new short?(globalVariables.gv_intIDNhanvien);
			}
			tphieuNhapxuatthuoc.NgayHoadon = this.dtNgayNhap.Value;
			tphieuNhapxuatthuoc.NgayTao = new DateTime?(globalVariables.SysDate);
			tphieuNhapxuatthuoc.NguoiTao = globalVariables.UserName;
			tphieuNhapxuatthuoc.NguoiGiao = globalVariables.UserName;
			tphieuNhapxuatthuoc.LoaiPhieu = new byte?(8);
			tphieuNhapxuatthuoc.TenLoaiphieu = Utility.TenLoaiPhieu(LoaiPhieu.PhieuTraNCC);
			tphieuNhapxuatthuoc.KieuThuocvattu = this.KIEU_THUOC_VT;
			return tphieuNhapxuatthuoc;
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x001A3010 File Offset: 0x001A1210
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
					DonGia = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBan])),
					GiaNhap = Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap]),
					SoLo = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLo], ""),
					SoDky = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoDky], ""),
					SoQdinhthau = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau], ""),
					SoLuong = new decimal?(Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong], 0)),
					ThanhTien = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap]) * Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong])),
					Vat = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.Vat], 0)),
					MotaThem = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.MotaThem]),
					IdPhieu = (long)Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu], -1),
					NgayNhap = new DateTime?(Convert.ToDateTime(dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap]).Date),
					GiaBhyt = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt])),
					GiaPhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuDungtuyen])),
					GiaPhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuTraituyen])),
					SluongChia = new decimal?(1m),
					IdThuockho = new long?(Utility.Int64Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho], -1)),
					IdChuyen = new long?(Utility.Int64Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdChuyen], -1)),
					MaNhacungcap = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap]),
					KieuThuocvattu = this.KIEU_THUOC_VT,
					ChietKhau = new decimal?(Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau], -1))
				});
			}
			return list.ToArray();
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x001A3354 File Offset: 0x001A1554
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
					DmucChung dmucChung = THU_VIEN_CHUNG.LaydoituongDmucChung("NHACUNGCAP", this.txtNhacungcap.myCode);
					if (dmucChung != null)
					{
						dataRow["ten_nhacungcap"] = Utility.sDbnull(dmucChung.Ten);
					}
					TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.cboKhoXuat.SelectedValue, -1));
					if (tdmucKho != null)
					{
						dataRow["ten_khoxuat"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					this.p_mDataPhieuNhapKho.Rows.Add(dataRow);
					Utility.GonewRowJanus(this.grdList, TPhieuNhapxuatthuoc.Columns.IdPhieu, Utility.sDbnull(this.txtIDPhieuNhapKho.Text));
					this.m_enAction = action.Insert;
					this.b_Cancel = true;
					base.Close();
				}
			}
			else
			{
				Utility.ShowMsg("Lỗi trong quá trình thêm phiếu", "Thông báo lỗi", MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x001A34C8 File Offset: 0x001A16C8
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
					DmucChung dmucChung = THU_VIEN_CHUNG.LaydoituongDmucChung("NHACUNGCAP", this.txtNhacungcap.myCode);
					if (dmucChung != null)
					{
						dataRow["ten_nhacungcap"] = Utility.sDbnull(dmucChung.Ten);
					}
					TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.cboKhoXuat.SelectedValue, -1));
					if (tdmucKho != null)
					{
						dataRow["ten_khoxuat"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					this.p_mDataPhieuNhapKho.Rows.Add(dataRow);
					Utility.GonewRowJanus(this.grdList, TPhieuNhapxuatthuoc.Columns.IdPhieu, Utility.sDbnull(this.txtIDPhieuNhapKho.Text));
					this.m_enAction = action.Insert;
					base.Close();
					this.b_Cancel = true;
				}
			}
			else
			{
				Utility.ShowMsg("Lỗi trong quá trình sửa phiếu", "Thông báo lỗi", MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x001A365C File Offset: 0x001A185C
		private bool IsValidData()
		{
			bool result;
			if (this.cboKhoXuat.SelectedValue.ToString() == "-1")
			{
				Utility.ShowMsg("Bạn phải chọn kho xuất", "Thông báo", MessageBoxIcon.Exclamation);
				this.cboKhoXuat.Focus();
				result = false;
			}
			else if (Utility.DoTrim(this.txtNhacungcap.Text) == "")
			{
				Utility.ShowMsg("Bạn phải nhập nhà cung cấp cần trả thuốc", "Thông báo", MessageBoxIcon.Exclamation);
				this.txtNhacungcap.Focus();
				result = false;
			}
			else if (Utility.DoTrim(this.txtNhacungcap.Text) == "")
			{
				Utility.ShowMsg("Bạn phải nhập lý do trả thuốc", "Thông báo", MessageBoxIcon.Exclamation);
				this.txtLyDoNhap.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x001A3740 File Offset: 0x001A1940
		private void chkIsHetHan_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.chkIsHetHan.Checked)
				{
					this.statusHethan = 1;
				}
				else
				{
					this.statusHethan = -1;
				}
				this.getThuocTrongKho();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x001A3794 File Offset: 0x001A1994
		private void cmdGetData_Click(object sender, EventArgs e)
		{
			this.getThuocTrongKho();
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x001A37A0 File Offset: 0x001A19A0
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

		// Token: 0x06000D37 RID: 3383 RVA: 0x001A37E0 File Offset: 0x001A19E0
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

		// Token: 0x06000D38 RID: 3384 RVA: 0x001A3874 File Offset: 0x001A1A74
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

		// Token: 0x06000D39 RID: 3385 RVA: 0x001A38E8 File Offset: 0x001A1AE8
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

		// Token: 0x06000D3A RID: 3386 RVA: 0x001A39BD File Offset: 0x001A1BBD
		private void cmdNext_Click(object sender, EventArgs e)
		{
			this.AddDetails();
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x001A39C8 File Offset: 0x001A1BC8
		private void AddDetails()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			if (this.txtNhacungcap.myCode == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần chọn nhà cung cấp trước khi thực hiện chọn thuốc trả", true);
				this.txtNhacungcap.Focus();
			}
			else
			{
				foreach (GridEXRow gridExRow in this.grdKhoXuat.GetDataRows())
				{
					this.AddDetailNext(gridExRow);
				}
				this.UpdateWhenChanged();
				this.ResetValueInGridEx();
				this.ModifyCommand();
			}
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x001A3A68 File Offset: 0x001A1C68
		private void AddDetailNext(GridEXRow gridExRow)
		{
			try
			{
				DateTime dateTime = DateTime.Now;
				int num = Utility.Int32Dbnull(gridExRow.Cells["SO_LUONG_THAT"].Value);
				int num2 = Utility.Int32Dbnull(gridExRow.Cells["SO_LUONG_CHUYEN"].Value, 0);
				if (num2 > 0)
				{
					string value = Utility.sDbnull(gridExRow.Cells["NGAY_HET_HAN"].Value);
					string value2 = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoLo].Value);
					int num3 = Utility.Int32Dbnull(gridExRow.Cells[TThuockho.Columns.IdThuoc].Value, -1);
					long num4 = (long)Utility.Int32Dbnull(gridExRow.Cells[TThuockho.Columns.IdThuockho].Value, -1);
					decimal num5 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaNhap].Value, 0);
					decimal num6 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBan].Value, 0);
					decimal num7 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBhyt].Value, 0);
					dateTime = Convert.ToDateTime(gridExRow.Cells[TThuockho.Columns.NgayNhap].Value).Date;
					decimal num8 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.Vat].Value, 0);
					int num9 = Utility.Int32Dbnull(gridExRow.Cells["IsHetHan"].Value, 0);
					string value3 = Utility.sDbnull(gridExRow.Cells[TThuockho.Columns.MaNhacungcap].Value, 0);
					DataRow[] array = this.m_dtDataPhieuChiTiet.Select(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho + "=" + num4.ToString());
					int num10;
					if (array.Length <= 0)
					{
						DataRow dataRow = this.m_dtDataPhieuChiTiet.NewRow();
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.MotaThem] = string.Empty;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuoc] = num3;
						dataRow["ten_donvitinh"] = Utility.sDbnull(gridExRow.Cells["ten_donvitinh"].Value);
						dataRow["IsHetHan"] = num9;
						DmucThuoc dmucThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(num3);
						if (dmucThuoc != null)
						{
							dataRow[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(dmucThuoc.TenThuoc);
							dataRow[DmucThuoc.Columns.HamLuong] = Utility.sDbnull(dmucThuoc.HamLuong);
							dataRow[DmucThuoc.Columns.HoatChat] = Utility.sDbnull(dmucThuoc.HoatChat);
							dataRow[DmucThuoc.Columns.NuocSanxuat] = Utility.sDbnull(dmucThuoc.NuocSanxuat);
							dataRow[DmucThuoc.Columns.HangSanxuat] = Utility.sDbnull(dmucThuoc.HangSanxuat);
						}
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap] = dateTime;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt] = num7;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuDungtuyen] = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.PhuthuDungtuyen].Value, 0);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuTraituyen] = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.PhuthuTraituyen].Value, 0);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.Vat] = num8;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap] = num5;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.DonGia] = num5;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap] = value3;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLo] = value2;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoDky] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoDky].Value);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau].Value);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho] = num4;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdChuyen] = num4;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBan] = num6;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = num2;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = num5 * num2;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau] = 0;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan] = value;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu] = -1;
						num10 = num2;
						this.m_dtDataPhieuChiTiet.Rows.Add(dataRow);
					}
					else
					{
						array[0]["SO_LUONG"] = Utility.Int32Dbnull(array[0]["SO_LUONG"]) + num2;
						array[0][TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = num5 * Utility.Int32Dbnull(array[0]["SO_LUONG"], 0);
						num10 = Utility.Int32Dbnull(array[0]["SO_LUONG"]);
						this.m_dtDataPhieuChiTiet.AcceptChanges();
					}
					gridExRow.BeginEdit();
					gridExRow.Cells["SO_LUONG"].Value = num - num10;
					gridExRow.Cells["SO_LUONG_CHUYEN"].Value = 0;
					gridExRow.IsChecked = false;
					gridExRow.EndEdit();
				}
				this.grdKhoXuat.UpdateData();
				this.m_dtDataThuocKho.AcceptChanges();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi chuyển thuốc:\n" + ex.Message);
			}
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x001A40D4 File Offset: 0x001A22D4
		private void RemoveDetails()
		{
			foreach (GridEXRow gridExRow in this.grdPhieuXuatChiTiet.GetCheckedRows())
			{
				this.RemoveDetail(gridExRow);
			}
			this.ModifyCommand();
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x001A4118 File Offset: 0x001A2318
		private void RemoveDetail(GridEXRow gridExRow)
		{
			try
			{
				DateTime date = Convert.ToDateTime(gridExRow.Cells[TThuockho.Columns.NgayNhap].Value).Date;
				decimal num = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBhyt].Value, 0);
				string value = Utility.sDbnull(gridExRow.Cells["NGAY_HET_HAN"].Value);
				string value2 = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoLo].Value);
				int num2 = Utility.Int32Dbnull(gridExRow.Cells[TThuockho.Columns.IdThuoc].Value, -1);
				long num3 = (long)Utility.Int32Dbnull(gridExRow.Cells[TThuockho.Columns.IdThuockho].Value, -1);
				decimal num4 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaNhap].Value, 0);
				decimal num5 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBan].Value, 0);
				int num6 = Utility.Int32Dbnull(gridExRow.Cells["SO_LUONG"].Value, 0);
				decimal num7 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.Vat].Value, 0);
				int num8 = Utility.Int32Dbnull(gridExRow.Cells["IsHetHan"].Value, 0);
				string value3 = Utility.sDbnull(gridExRow.Cells[TThuockho.Columns.MaNhacungcap].Value, 0);
				DataRow[] array = this.m_dtDataThuocKho.Select(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho + "=" + num3.ToString());
				if (array.Length <= 0)
				{
					DataRow dataRow = this.m_dtDataThuocKho.NewRow();
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuoc] = num2;
					dataRow["ten_donvitinh"] = Utility.sDbnull(gridExRow.Cells["ten_donvitinh"].Value);
					dataRow["IsHetHan"] = num8;
					DmucThuoc dmucThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(num2);
					if (dmucThuoc != null)
					{
						dataRow[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(dmucThuoc.TenThuoc);
						dataRow[DmucThuoc.Columns.HamLuong] = Utility.sDbnull(dmucThuoc.HamLuong);
						dataRow[DmucThuoc.Columns.HoatChat] = Utility.sDbnull(dmucThuoc.HoatChat);
						dataRow[DmucThuoc.Columns.NuocSanxuat] = Utility.sDbnull(dmucThuoc.NuocSanxuat);
						dataRow[DmucThuoc.Columns.HangSanxuat] = Utility.sDbnull(dmucThuoc.HangSanxuat);
					}
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap] = date;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt] = num;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.Vat] = num7;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap] = num4;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.DonGia] = num4;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap] = value3;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLo] = value2;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoDky] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoDky].Value);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau].Value);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho] = num3;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBan] = num5;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = num6;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = num4 * num6;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau] = 0;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan] = value;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu] = -1;
					this.m_dtDataThuocKho.Rows.Add(dataRow);
				}
				else
				{
					array[0]["SO_LUONG"] = Utility.Int32Dbnull(array[0]["SO_LUONG"]) + num6;
					array[0]["SO_LUONG_THAT"] = array[0]["SO_LUONG"];
					this.m_dtDataThuocKho.AcceptChanges();
				}
				gridExRow.Delete();
				this.grdPhieuXuatChiTiet.UpdateData();
				this.grdPhieuXuatChiTiet.Refresh();
				this.m_dtDataPhieuChiTiet.AcceptChanges();
				this.m_dtDataThuocKho.AcceptChanges();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi hủy chuyển thuốc:\n" + ex.Message);
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x001A466C File Offset: 0x001A286C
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

		// Token: 0x06000D40 RID: 3392 RVA: 0x001A47B4 File Offset: 0x001A29B4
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

		// Token: 0x06000D41 RID: 3393 RVA: 0x001A4950 File Offset: 0x001A2B50
		private void cmdPrevius_Click(object sender, EventArgs e)
		{
			this.RemoveDetails();
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x001A495A File Offset: 0x001A2B5A
		private void cmdXoaThongTin_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x001A495D File Offset: 0x001A2B5D
		private void cmdTonKhoXuat_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x001A4960 File Offset: 0x001A2B60
		private void cmdTonKhoLinh_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x001A4963 File Offset: 0x001A2B63
		private void cboKhoNhap_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x001A4970 File Offset: 0x001A2B70
		private DataTable CreateBangThuoc(int idthuoc)
		{
			DataTable dataTable = new DataTable();
			dataTable = this.m_dtDataThuocKho.Clone();
			foreach (object obj in this.m_dtDataThuocKho.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (Utility.Int32Dbnull(dataRow["ID_THUOC"]) == idthuoc)
				{
					dataTable.ImportRow(dataRow);
				}
			}
			return dataTable;
		}

		// Token: 0x040016A8 RID: 5800
		private DataTable m_dtKhoNhap;

		// Token: 0x040016A9 RID: 5801
		private DataTable m_dtKhoXuat = new DataTable();

		// Token: 0x040016AA RID: 5802
		private int statusHethan = 1;

		// Token: 0x040016AB RID: 5803
		public DataTable p_mDataPhieuNhapKho = new DataTable();

		// Token: 0x040016AC RID: 5804
		private DataTable m_dtDataPhieuChiTiet = new DataTable();

		// Token: 0x040016AD RID: 5805
		public action m_enAction = action.Insert;

		// Token: 0x040016AE RID: 5806
		public bool b_Cancel = false;

		// Token: 0x040016AF RID: 5807
		public string PerForm;

		// Token: 0x040016B0 RID: 5808
		public GridEX grdList;

		// Token: 0x040016B1 RID: 5809
		private string KIEU_THUOC_VT = "THUOC";

		// Token: 0x040016B2 RID: 5810
		private DataTable m_PhieuDuTru = new DataTable();

		// Token: 0x040016B3 RID: 5811
		private DataTable m_dtDataThuocKho = new DataTable();

		// Token: 0x040016B6 RID: 5814
		private Label label2;

		// Token: 0x040016B9 RID: 5817
		private Label label9;
	}
}
