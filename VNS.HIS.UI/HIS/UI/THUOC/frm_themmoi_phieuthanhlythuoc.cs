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
using RicherTextBox;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UCs;
using VNS.HIS.UI.Baocao;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x02000098 RID: 152
	public partial class frm_themmoi_phieuthanhlythuoc : Form
	{
		// Token: 0x06000B41 RID: 2881 RVA: 0x0016D2A0 File Offset: 0x0016B4A0
		public frm_themmoi_phieuthanhlythuoc()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
			this.dtNgayNhap.Value = globalVariables.SysDate;
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x0016D344 File Offset: 0x0016B544
		private void InitEvents()
		{
			this.cmdThemnguoinhuy.Click += this.cmdThemnguoinhuy_Click;
			this.txtthuoc._OnEnterMe += this.txtthuoc__OnEnterMe;
			this.txtthuoc._OnSelectionChanged += this.txtthuoc__OnSelectionChanged;
			this.txtMotathem.KeyDown += this.txtMotathem_KeyDown;
			this.grdKhoXuat.UpdatingCell += this.grdKhoXuat_UpdatingCell;
			this.cmdPrevius.Click += this.cmdPrevius_Click;
			this.cmdNext.Click += this.cmdNext_Click;
			this.cmdInPhieuNhap.Click += this.cmdInPhieuNhap_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			base.Load += this.frm_themmoi_phieuthanhlythuoc_Load;
			this.cmdExit.Click += this.cmdExit_Click;
			this.grdKhoXuat.KeyDown += this.grdKhoXuat_KeyDown;
			this.grdKhoXuat.SelectionChanged += this.grdKhoXuat_SelectionChanged;
			base.KeyDown += this.frm_themmoi_phieuthanhlythuoc_KeyDown;
			this.cboKhohuy.SelectedIndexChanged += this.cboKhohuy_SelectedIndexChanged;
			this.txtLydohuy._OnShowData += this.txtLydohuy__OnShowData;
			this.cmdAddDetail.Click += this.cmdAddDetail_Click;
			this.txtLydohuy.KeyDown += this.txtLydohuy_KeyDown;
			this.txtDiadiem._OnShowData += this.txtDiadiem__OnShowData;
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x0016D510 File Offset: 0x0016B710
		private void txtDiadiem__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtDiadiem.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtDiadiem.myCode;
				this.txtDiadiem.Init();
				this.txtDiadiem.SetCode(myCode);
				this.txtDiadiem.Focus();
			}
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x0016D574 File Offset: 0x0016B774
		private void grdKhoXuat_SelectionChanged(object sender, EventArgs e)
		{
			if (this.AllowedChanged)
			{
				if (!Utility.isValidGrid(this.grdList))
				{
				}
			}
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x0016D5A0 File Offset: 0x0016B7A0
		private void txtLydohuy_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.txtSoluongdutru.Clear();
				this.txtLydohuy.ClearText();
				this.txtthuoc.ClearText();
				this.txtthuoc.Focus();
			}
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x0016D5F4 File Offset: 0x0016B7F4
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
							Utility.SetMsg(this.lblMsg, string.Format("Số lượng thanh lý {0} phải <= Số lượng có {1}", this.txtSoluongdutru.Text, value.ToString()), true);
							this.txtSoluongdutru.SelectAll();
							this.txtSoluongdutru.Focus();
						}
						else
						{
							this.grdKhoXuat.CurrentRow.BeginEdit();
							this.grdKhoXuat.CurrentRow.Cells["SO_LUONG_CHUYEN"].Value = Utility.DecimaltoDbnull(this.txtSoluongdutru.Text, -1);
							this.grdKhoXuat.CurrentRow.Cells["DON_GIA"].Value = Utility.DecimaltoDbnull(this.txtDongia.Text, -1);
							this.AddDetailNext(this.grdKhoXuat.CurrentRow);
							this.grdKhoXuat.CurrentRow.EndEdit();
							this.txtSoluongdutru.Clear();
							this.txtLydohuy.ClearText();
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

		// Token: 0x06000B47 RID: 2887 RVA: 0x0016D7F0 File Offset: 0x0016B9F0
		private bool isValidDetailData()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			bool result;
			if (this.txtthuoc.MyID == this.txtthuoc.DefaultID)
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn thuốc thanh lý", true);
				this.txtthuoc.Focus();
				result = false;
			}
			else if (Utility.DecimaltoDbnull(this.txtSoluongdutru.Text, -1) <= 0m)
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập số lượng thanh lý", true);
				this.txtSoluongdutru.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x0016D8A4 File Offset: 0x0016BAA4
		private void txtLydohuy__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLydohuy.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtLydohuy.myCode;
				this.txtLydohuy.Init();
				this.txtLydohuy.SetCode(myCode);
				this.txtLydohuy.Focus();
			}
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x0016D907 File Offset: 0x0016BB07
		private void txtMotathem_KeyDown(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x0016D98C File Offset: 0x0016BB8C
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

		// Token: 0x06000B4B RID: 2891 RVA: 0x0016DAD4 File Offset: 0x0016BCD4
		private void txtSoluongdutru_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyCode == Keys.Return && Utility.Int32Dbnull(this.txtthuoc.MyID, -1) > 0)
				{
				}
			}
			catch
			{
			}
			finally
			{
				this.txtthuoc.ResetText();
				this.txtthuoc.Focus();
			}
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x0016DBD8 File Offset: 0x0016BDD8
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

		// Token: 0x06000B4D RID: 2893 RVA: 0x0016DD20 File Offset: 0x0016BF20
		private void cmdLydohuy_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0016DD24 File Offset: 0x0016BF24
		private void cmdThemnguoinhuy_Click(object sender, EventArgs e)
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtDiadiem.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtDiadiem.myCode;
				this.txtDiadiem.Init();
				this.txtDiadiem.SetCode(myCode);
				this.txtDiadiem.Focus();
			}
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x0016DD88 File Offset: 0x0016BF88
		private void frm_themmoi_phieuthanhlythuoc_KeyDown(object sender, KeyEventArgs e)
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
			if (e.KeyCode == Keys.Return)
			{
				if (base.ActiveControl.Name == this.txtHoidong.Name)
				{
					return;
				}
				SendKeys.Send("{TAB}");
			}
			if (e.Control && e.Alt && e.Shift && e.KeyCode == Keys.Z)
			{
				this.Test();
			}
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x0016DEB8 File Offset: 0x0016C0B8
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

		// Token: 0x06000B51 RID: 2897 RVA: 0x0016DF6C File Offset: 0x0016C16C
		private void grdKhoXuat_KeyDown(object sender, KeyEventArgs e)
		{
			GridEXColumn gridEXColumn = this.grdKhoXuat.RootTable.Columns["SO_LUONG_CHUYEN"];
			if (e.Control && e.KeyCode == Keys.Return)
			{
				this.txtthuoc.Focus();
				this.grdKhoXuat.Focus();
				this.cmdNext_Click(this.cmdNext, new EventArgs());
				this.txtthuoc.ResetText();
			}
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0016DFEC File Offset: 0x0016C1EC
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

		// Token: 0x06000B53 RID: 2899 RVA: 0x0016E070 File Offset: 0x0016C270
		private void ModifyCommand()
		{
			try
			{
				this.cmdSave.Enabled = (this.grdPhieuXuatChiTiet.RowCount > 0);
				this.cmdInPhieuNhap.Enabled = (this.grdPhieuXuatChiTiet.RowCount > 0);
				this.cboKhohuy.Enabled = (this.grdPhieuXuatChiTiet.RowCount <= 0);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0016E0EC File Offset: 0x0016C2EC
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x0016E0F8 File Offset: 0x0016C2F8
		private void cmdInPhieuNhap_Click(object sender, EventArgs e)
		{
			int num = Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text, -1);
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(num);
			if (tphieuNhapxuatthuoc != null)
			{
				thuoc_phieuin_nhapxuat.InphieuThanhly(num, "BIÊN BẢN THANH LÝ", globalVariables.SysDate);
			}
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x0016E140 File Offset: 0x0016C340
		private void InitalData()
		{
			DataBinding.BindDataCombobox(this.cboNhanVien, CommonLoadDuoc.LAYTHONGTIN_NHANVIEN(), DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.TenNhanvien, "---Nhân viên---", false);
			this.cboNhanVien.Enabled = false;
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.m_dtKhohuy = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA();
			}
			else
			{
				this.m_dtKhohuy = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_TATCA();
			}
			this.cboNhanVien.SelectedValue = globalVariables.gv_intIDNhanvien;
			DataBinding.BindDataCombobox(this.cboKhohuy, this.m_dtKhohuy, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Kho nhập---", false);
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x0016E1E8 File Offset: 0x0016C3E8
		private void getData()
		{
			if (this.m_enAction == action.Update)
			{
				TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text));
				if (tphieuNhapxuatthuoc != null)
				{
					this.dtNgayNhap.Value = tphieuNhapxuatthuoc.NgayHoadon;
					this.txtIDPhieuNhapKho.Text = tphieuNhapxuatthuoc.IdPhieu.ToString();
					this.txtMaPhieu.Text = Utility.sDbnull(tphieuNhapxuatthuoc.MaPhieu);
					this.dtNgayNhap.Value = Convert.ToDateTime(tphieuNhapxuatthuoc.NgayHoadon);
					if (Utility.Int32Dbnull(tphieuNhapxuatthuoc.IdKhoxuat) > 0)
					{
						this.cboKhohuy.SelectedValue = Utility.sDbnull(tphieuNhapxuatthuoc.IdKhoxuat);
					}
					if (Utility.Int32Dbnull(tphieuNhapxuatthuoc.IdNhanvien) > 0)
					{
						this.cboNhanVien.SelectedValue = Utility.sDbnull(tphieuNhapxuatthuoc.IdNhanvien);
					}
					this.txtMotathem.Text = tphieuNhapxuatthuoc.YkienDexuat;
					this.txtDiadiem._Text = tphieuNhapxuatthuoc.DiadiemThanhly;
					this.txtHoidong.Rtf = tphieuNhapxuatthuoc.HoidongThanhly;
					this.dtpFrom.Value = tphieuNhapxuatthuoc.ThoigianThanhlyTu.Value;
					this.dtpTo.Value = tphieuNhapxuatthuoc.ThoigianThanhlyDen.Value;
					this.m_dtDataPhieuChiTiet = new THUOC_NHAPKHO().LaythongtinChitietPhieunhapKho(new int?(Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text)));
					Utility.SetDataSourceForDataGridEx_Basic(this.grdPhieuXuatChiTiet, this.m_dtDataPhieuChiTiet, true, true, "1=1", "");
				}
			}
			if (this.m_enAction == action.Insert)
			{
				this.m_dtDataPhieuChiTiet = new THUOC_NHAPKHO().LaythongtinChitietPhieunhapKho(new int?(-100));
				Utility.SetDataSourceForDataGridEx_Basic(this.grdPhieuXuatChiTiet, this.m_dtDataPhieuChiTiet, true, true, "SO_LUONG>0", "");
			}
			this.UpdateWhenChanged();
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x0016E3EF File Offset: 0x0016C5EF
		private void frm_themmoi_phieuthanhlythuoc_Load(object sender, EventArgs e)
		{
			this.txtLydohuy.Init();
			this.txtDiadiem.Init();
			this.InitalData();
			this.getData();
			this.AutocompleteThuoc();
			this.ModifyCommand();
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x0016E428 File Offset: 0x0016C628
		private void AutocompleteThuoc()
		{
			try
			{
				DataTable dataTable = SPs.ThuocLaythuoctrongkhoxuatAutocomplete(new int?(Utility.Int32Dbnull(this.cboKhohuy.SelectedValue, -1)), this.KIEU_THUOC_VT).GetDataSet().Tables[0];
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

		// Token: 0x06000B5A RID: 2906 RVA: 0x0016E4BC File Offset: 0x0016C6BC
		private void cboKhohuy_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.getThuocTrongKho();
			this.AutocompleteThuoc();
			this.ModifyCommand();
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x0016E4D4 File Offset: 0x0016C6D4
		private void getThuocTrongKho()
		{
			try
			{
				this.m_dtDataThuocKho = SPs.ThuocLaythuoctrongkhoxuat(new int?(Utility.Int32Dbnull(this.cboKhohuy.SelectedValue)), new int?(-1), this.KIEU_THUOC_VT).GetDataSet().Tables[0];
				Utility.AddColumToDataTable(ref this.m_dtDataThuocKho, "ShortName", typeof(string));
				foreach (object obj in this.m_dtDataThuocKho.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["ShortName"] = Utility.UnSignedCharacter(Utility.sDbnull(dataRow["Ten_Thuoc"]));
				}
				this.m_dtDataThuocKho.AcceptChanges();
				Utility.SetDataSourceForDataGridEx_Basic(this.grdKhoXuat, this.m_dtDataThuocKho, true, true, "So_luong>0", "");
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0016E5F0 File Offset: 0x0016C7F0
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.isValidData())
			{
				this.PerformAction();
			}
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x0016E614 File Offset: 0x0016C814
		private void PerformAction()
		{
			try
			{
				switch (this.m_enAction)
				{
				case action.Insert:
					this.ThemPhieuthanhly();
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

		// Token: 0x06000B5E RID: 2910 RVA: 0x0016E674 File Offset: 0x0016C874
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
			tphieuNhapxuatthuoc.IdKhoxuat = new short?(Utility.Int16Dbnull(this.cboKhohuy.SelectedValue, -1));
			tphieuNhapxuatthuoc.MaNhacungcap = "";
			tphieuNhapxuatthuoc.MotaThem = Utility.DoTrim(this.txtMotathem.Text);
			tphieuNhapxuatthuoc.TrangThai = new byte?(0);
			tphieuNhapxuatthuoc.KieuThuocvattu = this.KIEU_THUOC_VT;
			tphieuNhapxuatthuoc.IdNhanvien = new short?(Utility.Int16Dbnull(this.cboNhanVien.SelectedValue, -1));
			if (Utility.Int32Dbnull(tphieuNhapxuatthuoc.IdNhanvien, -1) <= 0)
			{
				tphieuNhapxuatthuoc.IdNhanvien = new short?(globalVariables.gv_intIDNhanvien);
			}
			tphieuNhapxuatthuoc.NgayHoadon = this.dtNgayNhap.Value;
			tphieuNhapxuatthuoc.NgayTao = new DateTime?(globalVariables.SysDate);
			tphieuNhapxuatthuoc.NguoiTao = globalVariables.UserName;
			tphieuNhapxuatthuoc.NguoiGiao = globalVariables.UserName;
			tphieuNhapxuatthuoc.DiadiemThanhly = this.txtDiadiem.Text;
			tphieuNhapxuatthuoc.HoidongThanhly = this.txtHoidong.Rtf;
			tphieuNhapxuatthuoc.ThoigianThanhlyTu = new DateTime?(this.dtpFrom.Value);
			tphieuNhapxuatthuoc.ThoigianThanhlyDen = new DateTime?(this.dtpTo.Value);
			tphieuNhapxuatthuoc.YkienDexuat = Utility.DoTrim(this.txtMotathem.Text);
			tphieuNhapxuatthuoc.LoaiPhieu = new byte?(10);
			tphieuNhapxuatthuoc.TenLoaiphieu = Utility.TenLoaiPhieu(LoaiPhieu.PhieuThanhly);
			tphieuNhapxuatthuoc.DuTru = new byte?(Utility.Bool2byte(false));
			return tphieuNhapxuatthuoc;
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x0016E86C File Offset: 0x0016CA6C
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
					DonGia = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.DonGia])),
					GiaNhap = Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap]),
					SoLo = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLo], ""),
					SoDky = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoDky], ""),
					SoQdinhthau = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau], ""),
					SoLuong = new decimal?(Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong], 0)),
					ThanhTien = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.DonGia]) * Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong])),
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

		// Token: 0x06000B60 RID: 2912 RVA: 0x0016EBB0 File Offset: 0x0016CDB0
		private void ThemPhieuthanhly()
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
					TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.cboKhohuy.SelectedValue, -1));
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

		// Token: 0x06000B61 RID: 2913 RVA: 0x0016ECE8 File Offset: 0x0016CEE8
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
					TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.cboKhohuy.SelectedValue, -1));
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

		// Token: 0x06000B62 RID: 2914 RVA: 0x0016EE40 File Offset: 0x0016D040
		private bool isValidData()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			bool result;
			if (this.cboKhohuy.SelectedValue.ToString() == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn kho thanh lý", true);
				this.cboKhohuy.Focus();
				result = false;
			}
			else if (Utility.DoTrim(this.txtHoidong.Text) == "")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập thông tin hội đồng thanh lý", true);
				this.txtHoidong.Focus();
				result = false;
			}
			else if (this.txtDiadiem.myCode == this.txtDiadiem.DefaultCode)
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn nơi thanh lý", true);
				this.txtDiadiem.Focus();
				result = false;
			}
			else if (Utility.DoTrim(this.txtMotathem.Text) == "")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập ý kiến đề xuất", true);
				this.txtMotathem.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0016EF7C File Offset: 0x0016D17C
		private void cmdGetData_Click(object sender, EventArgs e)
		{
			this.getThuocTrongKho();
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0016EF88 File Offset: 0x0016D188
		private void grdKhoXuat_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			if (e.Column.Key == "SO_LUONG_CHUYEN")
			{
				int num = Utility.Int32Dbnull(e.Value);
				int num2 = Utility.Int32Dbnull(e.InitialValue);
				int num3 = Utility.Int32Dbnull(this.grdKhoXuat.GetValue("So_luong"));
				if (num < 0)
				{
					Utility.ShowMsg("Số lượng thuốc cần thanh lý phải >=0", "Thông báo", MessageBoxIcon.Exclamation);
					e.Cancel = true;
				}
				else if (num > num3)
				{
					Utility.ShowMsg("Số lượng thuốc cần thanh lý phải <= số lượng thuốc có trong kho", "Thông báo", MessageBoxIcon.Exclamation);
					e.Value = num2;
					e.Cancel = true;
				}
				else
				{
					this.grdKhoXuat.CurrentRow.IsChecked = (num > 0);
				}
			}
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x0016F05D File Offset: 0x0016D25D
		private void cmdNext_Click(object sender, EventArgs e)
		{
			this.AddDetailNext();
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x0016F068 File Offset: 0x0016D268
		private void AddDetailNext()
		{
			try
			{
				foreach (GridEXRow gridExRow in this.grdKhoXuat.GetDataRows())
				{
					this.AddDetailNext(gridExRow);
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

		// Token: 0x06000B67 RID: 2919 RVA: 0x0016F0EC File Offset: 0x0016D2EC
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
					decimal num4 = Utility.DecimaltoDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.DonGia].Value, 0);
					decimal num5 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaNhap].Value, 0);
					decimal num6 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBan].Value, 0);
					decimal num7 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBhyt].Value, 0);
					dateTime = Convert.ToDateTime(gridExRow.Cells[TThuockho.Columns.NgayNhap].Value).Date;
					decimal num8 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.Vat].Value, 0);
					int num9 = Utility.Int32Dbnull(gridExRow.Cells["IsHetHan"].Value, 0);
					string value3 = Utility.sDbnull(gridExRow.Cells[TThuockho.Columns.MaNhacungcap].Value, 0);
					long num10 = (long)Utility.Int32Dbnull(gridExRow.Cells[TThuockho.Columns.IdThuockho].Value, -1);
					DataRow[] array = this.m_dtDataPhieuChiTiet.Select(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho + "=" + num10.ToString());
					int num11;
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
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.MotaThem] = this.txtLydohuy.Text;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap] = num5;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap] = value3;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLo] = value2;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoDky] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoDky].Value);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau].Value);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho] = num10;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBan] = num6;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdChuyen] = num10;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = num2;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.DonGia] = num4;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = num4 * num2;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau] = 0;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan] = value;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu] = -1;
						num11 = num2;
						this.m_dtDataPhieuChiTiet.Rows.Add(dataRow);
					}
					else
					{
						array[0]["SO_LUONG"] = Utility.Int32Dbnull(array[0]["SO_LUONG"]) + num2;
						array[0][TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = num4 * Utility.Int32Dbnull(array[0]["SO_LUONG"], 0);
						num11 = Utility.Int32Dbnull(array[0]["SO_LUONG"]);
						this.m_dtDataPhieuChiTiet.AcceptChanges();
					}
					gridExRow.BeginEdit();
					gridExRow.Cells["SO_LUONG"].Value = num - num11;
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

		// Token: 0x06000B68 RID: 2920 RVA: 0x0016F79C File Offset: 0x0016D99C
		private void RemoveDetails()
		{
			try
			{
				foreach (GridEXRow gridExRow in this.grdPhieuXuatChiTiet.GetCheckedRows())
				{
					this.RemoveDetails(gridExRow);
				}
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi thanh lý chuyển thuốc:\n" + ex.Message);
			}
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0016F810 File Offset: 0x0016DA10
		private void RemoveDetails(GridEXRow gridExRow)
		{
			string arg = "";
			try
			{
				DateTime date = Convert.ToDateTime(gridExRow.Cells[TThuockho.Columns.NgayNhap].Value).Date;
				decimal num = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBhyt].Value, 0);
				arg = Utility.sDbnull(gridExRow.Cells["TEN_THUOC"].Value);
				string value = Utility.sDbnull(gridExRow.Cells["NGAY_HET_HAN"].Value);
				string value2 = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoLo].Value);
				int num2 = Utility.Int32Dbnull(gridExRow.Cells[TThuockho.Columns.IdThuoc].Value, -1);
				long num3 = (long)Utility.Int32Dbnull(gridExRow.Cells[TThuockho.Columns.IdThuockho].Value, -1);
				decimal num4 = Utility.DecimaltoDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.DonGia].Value, 0);
				decimal num5 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaNhap].Value, 0);
				decimal num6 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBan].Value, 0);
				int num7 = Utility.Int32Dbnull(gridExRow.Cells["SO_LUONG"].Value, 0);
				decimal num8 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.Vat].Value, 0);
				int num9 = Utility.Int32Dbnull(gridExRow.Cells["IsHetHan"].Value, 0);
				string value3 = Utility.sDbnull(gridExRow.Cells[TThuockho.Columns.MaNhacungcap].Value, 0);
				DataRow[] array = this.m_dtDataThuocKho.Select(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho + "=" + num3.ToString());
				if (array.Length <= 0)
				{
					DataRow dataRow = this.m_dtDataThuocKho.NewRow();
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuoc] = num2;
					dataRow["ten_donvitinh"] = Utility.sDbnull(gridExRow.Cells["ten_donvitinh"].Value);
					dataRow["IsHetHan"] = num9;
					DmucThuoc dmucThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(num2);
					if (dmucThuoc != null)
					{
						dataRow[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(dmucThuoc.TenThuoc);
						dataRow[DmucThuoc.Columns.HamLuong] = Utility.sDbnull(dmucThuoc.HamLuong);
						dataRow[DmucThuoc.Columns.HoatChat] = Utility.sDbnull(dmucThuoc.HoatChat);
						dataRow[DmucThuoc.Columns.NuocSanxuat] = Utility.sDbnull(dmucThuoc.NuocSanxuat);
						dataRow[DmucThuoc.Columns.HangSanxuat] = Utility.sDbnull(dmucThuoc.HangSanxuat);
					}
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.Vat] = num8;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap] = num5;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap] = value3;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLo] = value2;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoDky] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoDky].Value);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau].Value);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho] = num3;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBan] = num6;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.DonGia] = num4;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap] = date;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt] = num;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = num7;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = num4 * num7;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau] = 0;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan] = value;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu] = -1;
					this.m_dtDataThuocKho.Rows.Add(dataRow);
				}
				else
				{
					array[0]["SO_LUONG"] = Utility.Int32Dbnull(array[0]["SO_LUONG"]) + num7;
					array[0]["SO_LUONG_THAT"] = array[0]["SO_LUONG"];
					this.m_dtDataThuocKho.AcceptChanges();
				}
				gridExRow.Delete();
				this.grdPhieuXuatChiTiet.UpdateData();
				this.grdPhieuXuatChiTiet.Refresh();
				this.m_dtDataPhieuChiTiet.AcceptChanges();
				this.m_dtDataThuocKho.AcceptChanges();
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.CatchException(string.Format("Lỗi khi thanh lý thanh lý thuốc {0}:\n", arg), ex);
			}
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x0016FD90 File Offset: 0x0016DF90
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

		// Token: 0x06000B6B RID: 2923 RVA: 0x00170020 File Offset: 0x0016E220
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

		// Token: 0x06000B6C RID: 2924 RVA: 0x001701BC File Offset: 0x0016E3BC
		private void cmdPrevius_Click(object sender, EventArgs e)
		{
			this.RemoveDetails();
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x001701C6 File Offset: 0x0016E3C6
		private void cmdXoaThongTin_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x001701C9 File Offset: 0x0016E3C9
		private void cboKhoNhap_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x040013F1 RID: 5105
		private DataTable m_dtKhohuy = new DataTable();

		// Token: 0x040013F2 RID: 5106
		private int statusHethan = 1;

		// Token: 0x040013F3 RID: 5107
		public DataTable p_mDataPhieuNhapKho = new DataTable();

		// Token: 0x040013F4 RID: 5108
		private DataTable m_dtDataPhieuChiTiet = new DataTable();

		// Token: 0x040013F5 RID: 5109
		public action m_enAction = action.Insert;

		// Token: 0x040013F6 RID: 5110
		public bool b_Cancel = false;

		// Token: 0x040013F7 RID: 5111
		public string PerForm;

		// Token: 0x040013F8 RID: 5112
		public GridEX grdList;

		// Token: 0x040013F9 RID: 5113
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x040013FA RID: 5114
		private DataTable m_PhieuDuTru = new DataTable();

		// Token: 0x040013FB RID: 5115
		public bool AllowedChanged = true;

		// Token: 0x040013FC RID: 5116
		private DataTable m_dtDataThuocKho = new DataTable();

		// Token: 0x040013FF RID: 5119
		private Label label2;

		// Token: 0x04001402 RID: 5122
		private Label label9;
	}
}
