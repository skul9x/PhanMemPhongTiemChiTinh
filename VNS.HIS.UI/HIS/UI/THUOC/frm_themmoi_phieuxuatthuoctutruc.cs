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

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x02000095 RID: 149
	public partial class frm_themmoi_phieuxuatthuoctutruc : Form
	{
		// Token: 0x06000AF0 RID: 2800 RVA: 0x001632AC File Offset: 0x001614AC
		public frm_themmoi_phieuxuatthuoctutruc()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.dtNgayNhap.Value = globalVariables.SysDate;
			this.Initevents();
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x00163350 File Offset: 0x00161550
		private void Initevents()
		{
			this.cmdExit.Click += this.cmdExit_Click;
			this.grdKhoXuat.KeyDown += this.grdKhoXuat_KeyDown;
			base.KeyDown += this.frm_themmoi_phieuxuatthuoctutruc_KeyDown;
			this.txtLyDoXuat._OnShowData += this.txtLyDoXuat__OnShowData;
			this.txtNguoinhan._OnShowData += this.txtNguoinhan__OnShowData;
			this.txtNguoigiao._OnShowData += this.txtNguoigiao__OnShowData;
			this.txtthuoc._OnEnterMe += this.txtthuoc__OnEnterMe;
			this.txtthuoc._OnSelectionChanged += this.txtthuoc__OnSelectionChanged;
			this.cmdAddDetail.Click += this.cmdAddDetail_Click;
			this.cboKhoalinh.SelectedIndexChanged += this.cboKhoalinh_SelectedIndexChanged;
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x0016344C File Offset: 0x0016164C
		private void cboKhoalinh_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.b_Hasloaded)
				{
					string str = this.cboKhoalinh.SelectedValue.ToString();
					DataRow[] array = this.m_dtKhoNhap.Select("ID_KHOAPHONG=" + str);
					DataTable dataTable = this.m_dtKhoNhap.Clone();
					if (array.Length > 0)
					{
						dataTable = array.CopyToDataTable<DataRow>();
					}
					DataBinding.BindDataCombobox(this.cboKhoNhap, dataTable, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Chọn tủ thuốc---", true);
					if (dataTable.Rows.Count == 2)
					{
						this.cboKhoNhap.SelectedIndex = 1;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x00163510 File Offset: 0x00161710
		private void txtNguoigiao__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtNguoigiao.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtNguoigiao.myCode;
				this.txtNguoigiao.Init();
				this.txtNguoigiao.SetCode(myCode);
				this.txtNguoigiao.Focus();
			}
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00163574 File Offset: 0x00161774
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
							this.AddDetail(this.grdKhoXuat.CurrentRow);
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

		// Token: 0x06000AF5 RID: 2805 RVA: 0x00163728 File Offset: 0x00161928
		private bool isValidDetailData()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			bool result;
			if (this.txtthuoc.MyID == this.txtthuoc.DefaultID)
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn thuốc chuyển", true);
				this.txtthuoc.Focus();
				result = false;
			}
			else if (Utility.DecimaltoDbnull(this.txtSoluongdutru.Text, -1) <= 0m)
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập số lượng chuyển", true);
				this.txtSoluongdutru.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x0016385C File Offset: 0x00161A5C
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
			finally
			{
				Utility.SetMsg(this.lblMsg, this.cmdAddDetail.Enabled ? "" : ("Chú ý: Thuốc bạn chọn không có trong " + this.cboKhoXuat.Text + " Đề nghị chọn lại thuốc!"), false);
			}
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x00163A7C File Offset: 0x00161C7C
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

		// Token: 0x06000AF8 RID: 2808 RVA: 0x00163BC4 File Offset: 0x00161DC4
		private void txtNguoinhan__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtNguoinhan.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtNguoinhan.myCode;
				this.txtNguoinhan.Init();
				this.txtNguoinhan.SetCode(myCode);
				this.txtNguoinhan.Focus();
			}
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x00163C28 File Offset: 0x00161E28
		private void txtLyDoXuat__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLyDoXuat.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtNguoinhan.myCode;
				this.txtLyDoXuat.Init();
				this.txtLyDoXuat.SetCode(myCode);
				this.txtLyDoXuat.Focus();
			}
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x00163C8C File Offset: 0x00161E8C
		private void frm_themmoi_phieuxuatthuoctutruc_KeyDown(object sender, KeyEventArgs e)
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
				SendKeys.Send("{TAB}");
			}
			if (e.Control && e.Alt && e.Shift && e.KeyCode == Keys.Z)
			{
				this.Test();
			}
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x00163D94 File Offset: 0x00161F94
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

		// Token: 0x06000AFC RID: 2812 RVA: 0x00163E48 File Offset: 0x00162048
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

		// Token: 0x06000AFD RID: 2813 RVA: 0x00163ED4 File Offset: 0x001620D4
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

		// Token: 0x06000AFE RID: 2814 RVA: 0x00163F58 File Offset: 0x00162158
		private void ModifyCommand()
		{
			try
			{
				this.cmdSave.Enabled = (this.grdPhieuXuatChiTiet.RowCount > 0);
				this.cmdInPhieuNhap.Enabled = (this.grdPhieuXuatChiTiet.RowCount > 0);
				this.cboKhoXuat.Enabled = (this.grdPhieuXuatChiTiet.RowCount <= 0);
				this.cmdTaoNhanh.Visible = true;
				if (Utility.Int32Dbnull(this.cboKhoNhap.SelectedValue) > 0 && this.m_enAction == action.Insert)
				{
					this.cmdTaoNhanh.Enabled = true;
				}
				else
				{
					this.cmdTaoNhanh.Enabled = false;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x00164024 File Offset: 0x00162224
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x00164030 File Offset: 0x00162230
		private void cmdInPhieuNhap_Click(object sender, EventArgs e)
		{
			int num = Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text, -1);
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(num);
			if (tphieuNhapxuatthuoc != null)
			{
				if (Utility.Byte2Bool(tphieuNhapxuatthuoc.DuTru.Value))
				{
					thuoc_phieuin_nhapxuat.InphieuDutru(num, "PHIẾU DỰ TRÙ", globalVariables.SysDate);
				}
				else if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_INPHIEUXUATKHO _2LIEN", "0", false) == "1")
				{
					thuoc_phieuin_nhapxuat.InphieuXuatkho_2lien(num, "PHIẾU XUẤT THUỐC TỦ TRỰC", globalVariables.SysDate);
				}
				else
				{
					thuoc_phieuin_nhapxuat.InphieuXuatkho(num, "PHIẾU XUẤT THUỐC TỦ TRỰC", globalVariables.SysDate);
				}
			}
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x001640DC File Offset: 0x001622DC
		private void InitData()
		{
			this.m_KhoaLinh = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
			DataBinding.BindDataCombobox(this.cboNhanVien, CommonLoadDuoc.LAYTHONGTIN_NHANVIEN(), DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.TenNhanvien, "---Nhân viên---", false);
			this.cboNhanVien.Enabled = false;
			this.LoadKho();
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x00164130 File Offset: 0x00162330
		private void LoadKho()
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE_NOITRU();
				this.m_dtKhoNhap = CommonLoadDuoc.LAYTHONGTIN_TUTHUOC();
			}
			else
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
				this.m_dtKhoNhap = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
				{
					"TATCA",
					"NOITRU"
				});
			}
			DataBinding.BindDataCombobox(this.cboKhoNhap, this.m_dtKhoNhap, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Chọn tủ thuốc---", true);
			this.cboNhanVien.SelectedValue = globalVariables.gv_intIDNhanvien;
			DataBinding.BindDataCombobox(this.cboKhoXuat, this.m_dtKhoXuat, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Kho xuất---", true);
			DataBinding.BindDataCombobox(this.cboKhoalinh, this.m_KhoaLinh, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "--Chọn khoa lĩnh--", true);
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x00164224 File Offset: 0x00162424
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
					this.cboKhoalinh.SelectedValue = Utility.sDbnull(tphieuNhapxuatthuoc.IdKhoalinh);
					this.cboKhoXuat.SelectedValue = Utility.sDbnull(tphieuNhapxuatthuoc.IdKhoxuat);
					this.cboKhoNhap.SelectedValue = Utility.sDbnull(tphieuNhapxuatthuoc.IdKhonhap);
					this.cboNhanVien.SelectedValue = Utility.sDbnull(tphieuNhapxuatthuoc.IdNhanvien);
					this.txtNo.Text = tphieuNhapxuatthuoc.TkNo;
					this.txtCo.Text = tphieuNhapxuatthuoc.TkCo;
					this.txtSoCT.Text = tphieuNhapxuatthuoc.SoChungtuKemtheo;
					this.txtNguoinhan._Text = tphieuNhapxuatthuoc.NguoiNhan;
					this.txtNguoigiao._Text = tphieuNhapxuatthuoc.NguoiGiao;
					this.txtLyDoXuat._Text = tphieuNhapxuatthuoc.MotaThem;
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

		// Token: 0x06000B04 RID: 2820 RVA: 0x00164417 File Offset: 0x00162617
		private void SetStatusControl()
		{
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x0016441C File Offset: 0x0016261C
		private void frm_themmoi_phieuxuatthuoctutruc_Load(object sender, EventArgs e)
		{
			this.txtLyDoXuat.Init();
			this.txtNguoinhan.Init();
			this.txtNguoigiao.Init();
			this.AutocompleteThuoc();
			this.InitData();
			this.getData();
			this.b_Hasloaded = true;
			this.ModifyCommand();
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x00164474 File Offset: 0x00162674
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

		// Token: 0x06000B07 RID: 2823 RVA: 0x00164508 File Offset: 0x00162708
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
			this.AutocompleteThuoc();
			this.ModifyCommand();
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x001645B4 File Offset: 0x001627B4
		private void getThuocTrongKho()
		{
			try
			{
				this.m_dtDataThuocKho = SPs.ThuocLaythuoctrongkhoxuat(new int?(Utility.Int32Dbnull(this.cboKhoXuat.SelectedValue)), new int?(this.statusHethan), this.KIEU_THUOC_VT).GetDataSet().Tables[0];
				foreach (object obj in this.m_dtDataThuocKho.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (Utility.sDbnull(dataRow[DmucThuoc.Columns.CoChiathuoc], "0") == "1")
					{
						dataRow["SO_LUONG"] = dataRow["SO_LUONG_THEODONVI_CHIA"];
						dataRow["SO_LUONG_THAT"] = dataRow["SO_LUONG_THAT_THEODONVI_CHIA"];
						if (Utility.sDbnull(dataRow["ten_donvichia"], "") != "")
						{
							dataRow["ten_donvitinh"] = dataRow["ten_donvichia"];
						}
					}
				}
				this.m_dtDataThuocKho.AcceptChanges();
				Utility.SetDataSourceForDataGridEx_Basic(this.grdKhoXuat, this.m_dtDataThuocKho, true, true, "So_luong>0", "");
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x0016474C File Offset: 0x0016294C
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.InValiNhapKho())
			{
				this.PerformAction();
			}
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x00164770 File Offset: 0x00162970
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

		// Token: 0x06000B0B RID: 2827 RVA: 0x001647D0 File Offset: 0x001629D0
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
			tphieuNhapxuatthuoc.MotaThem = this.txtLyDoXuat.Text;
			tphieuNhapxuatthuoc.TrangThai = new byte?(0);
			tphieuNhapxuatthuoc.KieuThuocvattu = this.KIEU_THUOC_VT;
			tphieuNhapxuatthuoc.IdKhoalinh = new short?(Utility.Int16Dbnull(this.cboKhoalinh.SelectedValue, 0));
			tphieuNhapxuatthuoc.MotaThem = "Xuất thuốc tủ trực khoa nội trú";
			tphieuNhapxuatthuoc.IdNhanvien = new short?(Utility.Int16Dbnull(this.cboNhanVien.SelectedValue, -1));
			if (Utility.Int32Dbnull(tphieuNhapxuatthuoc.IdNhanvien, -1) <= 0)
			{
				tphieuNhapxuatthuoc.IdNhanvien = new short?(globalVariables.gv_intIDNhanvien);
			}
			tphieuNhapxuatthuoc.TkNo = Utility.DoTrim(this.txtNo.Text);
			tphieuNhapxuatthuoc.TkCo = Utility.DoTrim(this.txtCo.Text);
			tphieuNhapxuatthuoc.SoChungtuKemtheo = Utility.DoTrim(this.txtSoCT.Text);
			tphieuNhapxuatthuoc.NgayHoadon = this.dtNgayNhap.Value;
			tphieuNhapxuatthuoc.NgayTao = new DateTime?(globalVariables.SysDate);
			tphieuNhapxuatthuoc.NguoiTao = globalVariables.UserName;
			tphieuNhapxuatthuoc.NguoiGiao = Utility.DoTrim(this.txtNguoigiao.Text);
			tphieuNhapxuatthuoc.NguoiNhan = Utility.DoTrim(this.txtNguoinhan.Text);
			tphieuNhapxuatthuoc.LoaiPhieu = new byte?(6);
			tphieuNhapxuatthuoc.TenLoaiphieu = Utility.TenLoaiPhieu(LoaiPhieu.PhieuXuatKhoa);
			tphieuNhapxuatthuoc.DuTru = new byte?(Utility.Bool2byte(this.chkPhieudutru.Checked));
			return tphieuNhapxuatthuoc;
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x00164A18 File Offset: 0x00162C18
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
					DonGia = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.DonGia])),
					SoLo = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLo], ""),
					SoDky = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoDky], ""),
					SoQdinhthau = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau], ""),
					SoLuong = new decimal?(Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong], 0)),
					SluongChia = new decimal?(Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SluongChia], 0)),
					ThanhTien = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap]) * Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong])),
					Vat = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.Vat], 0)),
					MotaThem = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.MotaThem]),
					IdPhieu = (long)Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu], -1),
					NgayNhap = new DateTime?(Convert.ToDateTime(dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap]).Date),
					GiaBhyt = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt])),
					GiaPhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuDungtuyen])),
					GiaPhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuTraituyen])),
					IdThuockho = new long?(Utility.Int64Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho], -1)),
					IdChuyen = new long?(Utility.Int64Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdChuyen], -1)),
					MaNhacungcap = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap]),
					KieuThuocvattu = this.KIEU_THUOC_VT,
					ChietKhau = new decimal?(Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau], -1))
				});
			}
			return list.ToArray();
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x00164D70 File Offset: 0x00162F70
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
						dataRow["ten_khonhap"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.cboKhoXuat.SelectedValue, -1));
					if (tdmucKho != null)
					{
						dataRow["ten_khoxuat"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					dataRow["ten_khoa"] = Utility.sDbnull(this.cboKhoalinh.Text);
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

		// Token: 0x06000B0E RID: 2830 RVA: 0x00164F04 File Offset: 0x00163104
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
						dataRow["ten_khonhap"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.cboKhoXuat.SelectedValue, -1));
					if (tdmucKho != null)
					{
						dataRow["ten_khoxuat"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					dataRow["ten_khoa"] = Utility.sDbnull(this.cboKhoalinh.Text);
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

		// Token: 0x06000B0F RID: 2831 RVA: 0x001650B8 File Offset: 0x001632B8
		private bool InValiNhapKho()
		{
			Utility.SetMsg(this.lblMsg, "", false);
			bool result;
			if (this.cboKhoXuat.SelectedValue.ToString() == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn kho xuất", true);
				this.cboKhoXuat.Focus();
				result = false;
			}
			else if (this.cboKhoalinh.SelectedValue.ToString() == "-1")
			{
				Utility.ShowMsg("Bạn phải chọn khoa lĩnh", "Thông báo", MessageBoxIcon.Exclamation);
				this.cboKhoalinh.Focus();
				result = false;
			}
			else if (this.cboKhoNhap.SelectedValue.ToString() == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn tủ thuốc để nhập thuốc", true);
				this.cboKhoNhap.Focus();
				result = false;
			}
			else
			{
				if (this.m_enAction == action.Insert)
				{
					if (this.grdPhieuXuatChiTiet.GetDataRows().Length <= 0)
					{
						Utility.SetMsg(this.lblMsg, "Bạn phải chọn thuốc cần xuất từ kho lẻ nội trú sang tủ trực", true);
						this.cmdNext.Focus();
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x001651F8 File Offset: 0x001633F8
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

		// Token: 0x06000B11 RID: 2833 RVA: 0x0016524C File Offset: 0x0016344C
		private void cmdGetData_Click(object sender, EventArgs e)
		{
			this.getThuocTrongKho();
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x00165258 File Offset: 0x00163458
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

		// Token: 0x06000B13 RID: 2835 RVA: 0x00165298 File Offset: 0x00163498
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

		// Token: 0x06000B14 RID: 2836 RVA: 0x0016532C File Offset: 0x0016352C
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

		// Token: 0x06000B15 RID: 2837 RVA: 0x001653A0 File Offset: 0x001635A0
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

		// Token: 0x06000B16 RID: 2838 RVA: 0x00165475 File Offset: 0x00163675
		private void cmdNext_Click(object sender, EventArgs e)
		{
			this.AddDetails();
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x00165480 File Offset: 0x00163680
		private void AddDetails()
		{
			try
			{
				foreach (GridEXRow gridExRow in this.grdKhoXuat.GetDataRows())
				{
					this.AddDetail(gridExRow);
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

		// Token: 0x06000B18 RID: 2840 RVA: 0x00165504 File Offset: 0x00163704
		private void AddDetail(GridEXRow gridExRow)
		{
			try
			{
				DateTime dateTime = DateTime.Now;
				DateTime dateTime2 = DateTime.Now;
				int num = Utility.Int32Dbnull(gridExRow.Cells["sLuongAo"].Value, 0);
				int num2 = Utility.Int32Dbnull(gridExRow.Cells["SO_LUONG_THAT"].Value);
				int num3 = Utility.Int32Dbnull(gridExRow.Cells["SO_LUONG_CHUYEN"].Value, 0);
				if (num3 > 0)
				{
					string value = Utility.sDbnull(gridExRow.Cells["NGAY_HET_HAN"].Value);
					dateTime = Convert.ToDateTime(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan].Value).Date;
					dateTime2 = Convert.ToDateTime(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap].Value).Date;
					string value2 = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoLo].Value);
					int num4 = Utility.Int32Dbnull(gridExRow.Cells[TThuockho.Columns.IdThuoc].Value, -1);
					decimal num5 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaNhap].Value, 0);
					decimal num6 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBan].Value, 0);
					decimal num7 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBhyt].Value, 0);
					decimal num8 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.Vat].Value, 0);
					int num9 = Utility.Int32Dbnull(gridExRow.Cells["IsHetHan"].Value, 0);
					string value3 = Utility.sDbnull(gridExRow.Cells[TThuockho.Columns.MaNhacungcap].Value, 0);
					long num10 = (long)Utility.Int32Dbnull(gridExRow.Cells[TThuockho.Columns.IdThuockho].Value, -1);
					DataRow[] array = this.m_dtDataPhieuChiTiet.Select(TPhieuNhapxuatthuocChitiet.Columns.IdChuyen + "=" + num10.ToString());
					int num11;
					if (array.Length <= 0)
					{
						DataRow dataRow = this.m_dtDataPhieuChiTiet.NewRow();
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.MotaThem] = string.Empty;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuoc] = num4;
						dataRow["ten_donvitinh"] = Utility.sDbnull(gridExRow.Cells["ten_donvitinh"].Value);
						dataRow["IsHetHan"] = num9;
						DmucThuoc dmucThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(num4);
						if (dmucThuoc != null)
						{
							dataRow[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(dmucThuoc.TenThuoc);
							dataRow[DmucThuoc.Columns.HamLuong] = Utility.sDbnull(dmucThuoc.HamLuong);
							dataRow[DmucThuoc.Columns.HoatChat] = Utility.sDbnull(dmucThuoc.HoatChat);
							dataRow[DmucThuoc.Columns.NuocSanxuat] = Utility.sDbnull(dmucThuoc.NuocSanxuat);
							dataRow[DmucThuoc.Columns.HangSanxuat] = Utility.sDbnull(dmucThuoc.HangSanxuat);
						}
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.Vat] = num8;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt] = num7;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuDungtuyen] = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.PhuthuDungtuyen].Value, 0);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuTraituyen] = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.PhuthuTraituyen].Value, 0);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap] = dateTime2;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap] = num5;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.DonGia] = num5;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap] = value3;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLo] = value2;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoDky] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoDky].Value);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau].Value);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho] = num10;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBan] = num6;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdChuyen] = num10;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = num3;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = num5 * num3;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau] = 0;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SluongChia] = Utility.Int32Dbnull(gridExRow.Cells[DmucThuoc.Columns.SluongChia].Value, 0);
						dataRow["NGAY_HET_HAN"] = value;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan] = dateTime;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu] = -1;
						num11 = num3;
						this.m_dtDataPhieuChiTiet.Rows.Add(dataRow);
					}
					else
					{
						array[0]["SO_LUONG"] = Utility.Int32Dbnull(array[0]["SO_LUONG"]) + num3;
						num11 = Utility.Int32Dbnull(array[0]["SO_LUONG"]);
						this.m_dtDataPhieuChiTiet.AcceptChanges();
					}
					gridExRow.BeginEdit();
					gridExRow.Cells["SO_LUONG"].Value = num2 - num11 - num;
					gridExRow.Cells["SO_LUONG_CHUYEN"].Value = 0;
					gridExRow.IsChecked = false;
					gridExRow.EndEdit();
				}
				this.grdKhoXuat.UpdateData();
				this.m_dtDataThuocKho.AcceptChanges();
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi chuyển thuốc:\n" + ex.Message);
			}
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x00165BD4 File Offset: 0x00163DD4
		private void RemoveDetails()
		{
			try
			{
				foreach (GridEXRow gridExRow in this.grdPhieuXuatChiTiet.GetCheckedRows())
				{
					this.RemoveDetail(gridExRow);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi hủy chuyển thuốc:\n" + ex.Message);
			}
			finally
			{
				this.UpdateWhenChanged();
				this.ResetValueInGridEx();
				this.ModifyCommand();
			}
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00165C68 File Offset: 0x00163E68
		private void RemoveDetail(GridEXRow gridExRow)
		{
			try
			{
				DateTime dateTime = DateTime.Now;
				DateTime dateTime2 = DateTime.Now;
				dateTime2 = Convert.ToDateTime(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap].Value).Date;
				dateTime = Convert.ToDateTime(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan].Value).Date;
				string value = Utility.sDbnull(gridExRow.Cells["NGAY_HET_HAN"].Value);
				string value2 = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoLo].Value);
				int num = Utility.Int32Dbnull(gridExRow.Cells[TThuockho.Columns.IdThuoc].Value, -1);
				long num2 = (long)Utility.Int32Dbnull(gridExRow.Cells[TThuockho.Columns.IdChuyen].Value, -1);
				decimal num3 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaNhap].Value, 0);
				decimal num4 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBhyt].Value, 0);
				decimal num5 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBan].Value, 0);
				int num6 = Utility.Int32Dbnull(gridExRow.Cells["SO_LUONG"].Value, 0);
				decimal num7 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.Vat].Value, 0);
				int num8 = Utility.Int32Dbnull(gridExRow.Cells["IsHetHan"].Value, 0);
				string value3 = Utility.sDbnull(gridExRow.Cells[TThuockho.Columns.MaNhacungcap].Value, 0);
				DataRow[] array = this.m_dtDataThuocKho.Select(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho + "=" + num2.ToString());
				if (array.Length <= 0)
				{
					DataRow dataRow = this.m_dtDataThuocKho.NewRow();
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuoc] = num;
					dataRow["ten_donvitinh"] = Utility.sDbnull(gridExRow.Cells["ten_donvitinh"].Value);
					dataRow["IsHetHan"] = num8;
					DmucThuoc dmucThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(num);
					if (dmucThuoc != null)
					{
						dataRow[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(dmucThuoc.TenThuoc);
						dataRow[DmucThuoc.Columns.HamLuong] = Utility.sDbnull(dmucThuoc.HamLuong);
						dataRow[DmucThuoc.Columns.HoatChat] = Utility.sDbnull(dmucThuoc.HoatChat);
						dataRow[DmucThuoc.Columns.NuocSanxuat] = Utility.sDbnull(dmucThuoc.NuocSanxuat);
						dataRow[DmucThuoc.Columns.HangSanxuat] = Utility.sDbnull(dmucThuoc.HangSanxuat);
					}
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.Vat] = num7;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt] = num4;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap] = dateTime2;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap] = num3;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.DonGia] = num3;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap] = value3;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLo] = value2;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoDky] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoDky].Value);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau].Value);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho] = num2;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBan] = num5;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SluongChia] = Utility.Int32Dbnull(gridExRow.Cells[DmucThuoc.Columns.SluongChia].Value, 0);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = num6;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = num3 * num6;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau] = 0;
					dataRow["NGAY_HET_HAN"] = value;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan] = dateTime;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu] = -1;
					this.m_dtDataThuocKho.Rows.Add(dataRow);
				}
				else
				{
					array[0]["SO_LUONG"] = Utility.Int32Dbnull(array[0]["SO_LUONG"]) + num6;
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
				Utility.ShowMsg("Lỗi khi hủy chuyển thuốc:\n" + ex.Message);
			}
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x00166204 File Offset: 0x00164404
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

		// Token: 0x06000B1C RID: 2844 RVA: 0x0016634C File Offset: 0x0016454C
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
					let idchuyen = Utility.Int32Dbnull(thuoc.Cells[TPhieuNhapxuatthuocChitiet.Columns.IdChuyen].Value)
					where idchuyen == Utility.Int32Dbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho].Value)
					select sl;
					if (source.Any<int>())
					{
						int num = Utility.Int32Dbnull(source.FirstOrDefault<int>());
						int num2 = Utility.Int32Dbnull(gridExRow.Cells["SO_LUONG_THAT"].Value);
						int num3 = Utility.Int32Dbnull(gridExRow.Cells["SLuongAo"].Value);
						gridExRow.BeginEdit();
						gridExRow.Cells["SO_LUONG"].Value = num2 - num - num3;
						gridExRow.Cells["SO_LUONG_CHUYEN"].Value = 0;
						gridExRow.EndEdit();
						this.grdKhoXuat.UpdateData();
						this.m_dtDataThuocKho.AcceptChanges();
					}
				}
			}
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x00166531 File Offset: 0x00164731
		private void cmdPrevius_Click(object sender, EventArgs e)
		{
			this.RemoveDetails();
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0016653B File Offset: 0x0016473B
		private void cboKhoNhap_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x00166548 File Offset: 0x00164748
		private void cmdTaoNhanh_Click(object sender, EventArgs e)
		{
			if (this.cboKhoNhap.Items.Count <= 0 || this.cboKhoNhap.SelectedIndex <= -1 || this.cboKhoNhap.SelectedValue.ToString() == "-1")
			{
				Utility.ShowMsg("Bạn cần chọn kho nhận trước khi thực hiện tính năng tạo phiếu dự trù(bổ sung) cho kho nhận");
			}
			else if (this.m_dtDataPhieuChiTiet.Rows.Count <= 0 || Utility.AcceptQuestion(string.Concat(new string[]
			{
				"Bạn có chắc chắn muốn tạo nhanh phiếu dự trù cho kho ",
				this.cboKhoNhap.Text,
				"\nChú ý: Nếu đồng ý tạo nhanh thì toàn bộ chi tiết đang chuyển sang kho ",
				this.cboKhoNhap.Text,
				" sẽ được xóa đi."
			}), "Xác nhận", true))
			{
				this.m_dtDataPhieuChiTiet.Clear();
				this.m_PhieuDuTru = SPs.ThuocLapphieudutru(new int?(Utility.Int32Dbnull(this.cboKhoNhap.SelectedValue, -1)), this.KIEU_THUOC_VT).GetDataSet().Tables[0];
				Dictionary<int, string> dictionary = new Dictionary<int, string>();
				if (this.m_PhieuDuTru.Rows.Count <= 0)
				{
					Utility.ShowMsg("Chưa có dữ liệu dự trù. Bạn chỉ có thể sử dụng tính năng này sau khi đã lập dự trù cho Thuốc-Vật tư tiêu hao");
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
								int num3 = 0;
								DateTime dateTime = DateTime.Now;
								int num4 = Utility.Int32Dbnull(array.CopyToDataTable<DataRow>().Compute("SUM(SO_LUONG)", "1=1"), 0);
								if (num4 >= num2)
								{
									foreach (DataRow dataRow2 in array)
									{
										int num5 = 0;
										if (num2 > 0)
										{
											int num6 = Utility.Int32Dbnull(dataRow2["SO_LUONG"], 0);
											int num7;
											if (num6 > num2)
											{
												num7 = num2;
												num2 = 0;
											}
											else
											{
												num7 = num6;
												num2 -= num7;
											}
											string value = Utility.sDbnull(dataRow2["NGAY_HET_HAN"]);
											string value2 = Utility.sDbnull(dataRow2[TPhieuNhapxuatthuocChitiet.Columns.SoLo]);
											int num8 = Utility.Int32Dbnull(dataRow2[TThuockho.Columns.IdThuoc], -1);
											dateTime = Convert.ToDateTime(dataRow2[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap]).Date;
											decimal num9 = Utility.DecimaltoDbnull(dataRow2[TThuockho.Columns.GiaNhap], 0);
											decimal num10 = Utility.DecimaltoDbnull(dataRow2[TThuockho.Columns.GiaBan], 0);
											decimal num11 = Utility.DecimaltoDbnull(dataRow2[TThuockho.Columns.GiaBhyt], 0);
											decimal num12 = Utility.DecimaltoDbnull(dataRow2[TThuockho.Columns.Vat], 0);
											int num13 = Utility.Int32Dbnull(dataRow2["IsHetHan"], 0);
											string value3 = Utility.sDbnull(dataRow2[TThuockho.Columns.MaNhacungcap], 0);
											long num14 = (long)Utility.Int32Dbnull(dataRow2[TThuockho.Columns.IdThuockho], -1);
											DataRow[] array3 = this.m_dtDataPhieuChiTiet.Select(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho + "=" + num14.ToString());
											if (array3.Length <= 0)
											{
												DataRow dataRow3 = this.m_dtDataPhieuChiTiet.NewRow();
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.MotaThem] = string.Empty;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.IdThuoc] = num8;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap] = dateTime;
												dataRow3["ten_donvitinh"] = Utility.sDbnull(dataRow2["ten_donvitinh"]);
												dataRow3["IsHetHan"] = num13;
												DmucThuoc dmucThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(num8);
												if (dmucThuoc != null)
												{
													dataRow3[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(dmucThuoc.TenThuoc);
													dataRow3[DmucThuoc.Columns.HamLuong] = Utility.sDbnull(dmucThuoc.HamLuong);
													dataRow3[DmucThuoc.Columns.HoatChat] = Utility.sDbnull(dmucThuoc.HoatChat);
													dataRow3[DmucThuoc.Columns.NuocSanxuat] = Utility.sDbnull(dmucThuoc.NuocSanxuat);
													dataRow3[DmucThuoc.Columns.HangSanxuat] = Utility.sDbnull(dmucThuoc.HangSanxuat);
												}
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt] = num11;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.Vat] = num12;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap] = num9;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.DonGia] = num9;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap] = value3;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.SoLo] = value2;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho] = num14;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.GiaBan] = num10;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.IdChuyen] = num14;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = num7;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = num9 * num7;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau] = 0;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan] = value;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu] = -1;
												num5 = num7;
												this.m_dtDataPhieuChiTiet.Rows.Add(dataRow3);
											}
											else
											{
												array3[0]["SO_LUONG"] = Utility.Int32Dbnull(array3[0]["SO_LUONG"]) + num3;
												num5 = Utility.Int32Dbnull(array3[0]["SO_LUONG"]);
												this.m_dtDataPhieuChiTiet.AcceptChanges();
											}
										}
										dataRow2["SO_LUONG"] = Utility.Int32Dbnull(dataRow2["SO_LUONG"], 0) - num5;
										dataRow2["SO_LUONG_CHUYEN"] = 0;
									}
								}
								else if (!dictionary.ContainsKey(num))
								{
									dictionary.Add(num, str + string.Format("-->không đủ(Số lượng có:{0}-số lượng cần chuyển:{1}", num4.ToString(), num2.ToString()));
								}
								this.ModifyCommand();
							}
							else if (!dictionary.ContainsKey(num))
							{
								dictionary.Add(num, str + "-->Không có trong kho xuất");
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

		// Token: 0x06000B20 RID: 2848 RVA: 0x00166D64 File Offset: 0x00164F64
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

		// Token: 0x0400137F RID: 4991
		private DataTable m_dtKhoNhap;

		// Token: 0x04001380 RID: 4992
		private DataTable m_dtKhoXuat;

		// Token: 0x04001381 RID: 4993
		private DataTable m_KhoaLinh = new DataTable();

		// Token: 0x04001382 RID: 4994
		private int statusHethan = 1;

		// Token: 0x04001383 RID: 4995
		public DataTable p_mDataPhieuNhapKho = new DataTable();

		// Token: 0x04001384 RID: 4996
		private DataTable m_dtDataPhieuChiTiet = new DataTable();

		// Token: 0x04001385 RID: 4997
		public action m_enAction = action.Insert;

		// Token: 0x04001386 RID: 4998
		public bool b_Cancel = false;

		// Token: 0x04001387 RID: 4999
		public string PerForm;

		// Token: 0x04001388 RID: 5000
		public GridEX grdList;

		// Token: 0x04001389 RID: 5001
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x0400138A RID: 5002
		private DataTable m_PhieuDuTru = new DataTable();

		// Token: 0x0400138B RID: 5003
		private bool b_Hasloaded = false;

		// Token: 0x0400138C RID: 5004
		private DataTable m_dtDataThuocKho = new DataTable();

		// Token: 0x0400138F RID: 5007
		private Label label2;

		// Token: 0x04001392 RID: 5010
		private Label label9;
	}
}
