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
	// Token: 0x02000091 RID: 145
	public partial class frm_themmoi_NhaptraKhoaveKholeNoitru : Form
	{
		// Token: 0x06000A1E RID: 2590 RVA: 0x00146FEC File Offset: 0x001451EC
		public frm_themmoi_NhaptraKhoaveKholeNoitru(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
			this.dtNgayNhap.Value = globalVariables.SysDate;
			this.Initevents();
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x001470A0 File Offset: 0x001452A0
		private void Initevents()
		{
			this.cmdExit.Click += this.cmdExit_Click;
			this.grdKhoXuat.KeyDown += this.grdKhoXuat_KeyDown;
			base.KeyDown += this.frm_themmoi_NhaptraKhoaveKholeNoitru_KeyDown;
			this.txtLyDoXuat._OnShowData += this.txtLyDoXuat__OnShowData;
			this.txtNguoinhan._OnShowData += this.txtNguoinhan__OnShowData;
			this.txtNguoigiao._OnShowData += this.txtNguoigiao__OnShowData;
			this.txtthuoc._OnEnterMe += this.txtthuoc__OnEnterMe;
			this.txtthuoc._OnSelectionChanged += this.txtthuoc__OnSelectionChanged;
			this.cmdAddDetail.Click += this.cmdAddDetail_Click;
			this.cboKhoaTra.SelectedIndexChanged += this.cboKhoaTra_SelectedIndexChanged;
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x0014719C File Offset: 0x0014539C
		private void cboKhoaTra_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.b_Hasloaded)
				{
					string str = this.cboKhoaTra.SelectedValue.ToString();
					DataRow[] array = this.m_dtKhoTra.Select("ID_KHOAPHONG=" + str);
					DataTable dataTable = this.m_dtKhoTra.Clone();
					if (array.Length > 0)
					{
						dataTable = array.CopyToDataTable<DataRow>();
					}
					DataBinding.BindDataCombobox(this.cboKhoXuat, dataTable, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Chọn tủ thuốc---", true);
					if (dataTable.Rows.Count == 2)
					{
						this.cboKhoXuat.SelectedIndex = 1;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x00147260 File Offset: 0x00145460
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

		// Token: 0x06000A22 RID: 2594 RVA: 0x001472C4 File Offset: 0x001454C4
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

		// Token: 0x06000A23 RID: 2595 RVA: 0x00147478 File Offset: 0x00145678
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

		// Token: 0x06000A24 RID: 2596 RVA: 0x001475AC File Offset: 0x001457AC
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

		// Token: 0x06000A25 RID: 2597 RVA: 0x001477CC File Offset: 0x001459CC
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
			finally
			{
			}
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x00147930 File Offset: 0x00145B30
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

		// Token: 0x06000A27 RID: 2599 RVA: 0x00147994 File Offset: 0x00145B94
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

		// Token: 0x06000A28 RID: 2600 RVA: 0x001479F8 File Offset: 0x00145BF8
		private void frm_themmoi_NhaptraKhoaveKholeNoitru_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06000A29 RID: 2601 RVA: 0x00147B00 File Offset: 0x00145D00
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

		// Token: 0x06000A2A RID: 2602 RVA: 0x00147BB4 File Offset: 0x00145DB4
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

		// Token: 0x06000A2B RID: 2603 RVA: 0x00147C40 File Offset: 0x00145E40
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

		// Token: 0x06000A2C RID: 2604 RVA: 0x00147CC4 File Offset: 0x00145EC4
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

		// Token: 0x06000A2D RID: 2605 RVA: 0x00147D40 File Offset: 0x00145F40
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00147D4C File Offset: 0x00145F4C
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

		// Token: 0x06000A2F RID: 2607 RVA: 0x00147DF8 File Offset: 0x00145FF8
		private void InitData()
		{
			this.m_KhoaLinh = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
			DataBinding.BindDataCombobox(this.cboNhanVien, CommonLoadDuoc.LAYTHONGTIN_NHANVIEN(), DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.TenNhanvien, "---Nhân viên---", false);
			this.cboNhanVien.Enabled = false;
			this.LoadKho();
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00147E4C File Offset: 0x0014604C
		private void LoadKho()
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.m_dtKhoNhan = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE_NOITRU();
				this.m_dtKhoTra = CommonLoadDuoc.LAYTHONGTIN_TUTHUOC();
			}
			else
			{
				this.m_dtKhoNhan = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
				this.m_dtKhoTra = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
				{
					"TATCA",
					"NOITRU"
				});
			}
			DataBinding.BindDataCombobox(this.cboKhoNhan, this.m_dtKhoNhan, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Chọn kho nhận---", true);
			this.cboNhanVien.SelectedValue = globalVariables.gv_intIDNhanvien;
			DataBinding.BindDataCombobox(this.cboKhoXuat, this.m_dtKhoTra, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Chọn tủ thuốc---", true);
			DataBinding.BindDataCombobox(this.cboKhoaTra, this.m_KhoaLinh, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "--Chọn khoa lĩnh--", true);
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x00147F40 File Offset: 0x00146140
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
					this.cboKhoaTra.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoaTra, Utility.sDbnull(tphieuNhapxuatthuoc.IdKhoalinh));
					this.cboKhoXuat.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoXuat, Utility.sDbnull(tphieuNhapxuatthuoc.IdKhoxuat));
					this.cboKhoNhan.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoNhan, Utility.sDbnull(tphieuNhapxuatthuoc.IdKhonhap));
					this.cboNhanVien.SelectedIndex = Utility.GetSelectedIndex(this.cboNhanVien, Utility.sDbnull(tphieuNhapxuatthuoc.IdNhanvien));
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

		// Token: 0x06000A32 RID: 2610 RVA: 0x0014815F File Offset: 0x0014635F
		private void SetStatusControl()
		{
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x00148164 File Offset: 0x00146364
		private void frm_themmoi_NhaptraKhoaveKholeNoitru_Load(object sender, EventArgs e)
		{
			this.ten_kieuthuoc_vt = ((this.KIEU_THUOC_VT == "VT") ? "Vật tư" : "Thuốc");
			this.txtLyDoXuat.Init();
			this.txtNguoinhan.Init();
			this.txtNguoigiao.Init();
			this.AutocompleteThuoc();
			this.InitData();
			this.getData();
			this.b_Hasloaded = true;
			this.ModifyCommand();
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x001481E0 File Offset: 0x001463E0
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

		// Token: 0x06000A35 RID: 2613 RVA: 0x00148274 File Offset: 0x00146474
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
			this.m_dtKhoTra.DefaultView.RowFilter = rowFilter;
			this.m_dtKhoTra.AcceptChanges();
			this.SetStatusControl();
			this.getThuocTrongKho();
			this.AutocompleteThuoc();
			this.ModifyCommand();
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x00148320 File Offset: 0x00146520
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
						int num = Utility.Int32Dbnull(dataRow["sluong_chia"], 1);
						if (num <= 0)
						{
							num = 1;
						}
						int num2 = Utility.Int32Dbnull(dataRow["SO_LUONG"], 1);
						int num3 = num2 / num;
						dataRow["SO_LUONG"] = num3;
						num2 = Utility.Int32Dbnull(dataRow["SO_LUONG_THAT"], 1);
						num3 = num2 / num;
						dataRow["SO_LUONG_THAT"] = num3;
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

		// Token: 0x06000A37 RID: 2615 RVA: 0x00148518 File Offset: 0x00146718
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.IsValidData())
			{
				this.PerformAction();
			}
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x0014853C File Offset: 0x0014673C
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

		// Token: 0x06000A39 RID: 2617 RVA: 0x0014859C File Offset: 0x0014679C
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
			tphieuNhapxuatthuoc.IdKhonhap = new short?(Utility.Int16Dbnull(this.cboKhoNhan.SelectedValue, -1));
			tphieuNhapxuatthuoc.IdKhoxuat = new short?(Utility.Int16Dbnull(this.cboKhoXuat.SelectedValue, -1));
			tphieuNhapxuatthuoc.MaNhacungcap = "";
			tphieuNhapxuatthuoc.MotaThem = this.txtLyDoXuat.Text;
			tphieuNhapxuatthuoc.TrangThai = new byte?(0);
			tphieuNhapxuatthuoc.KieuThuocvattu = this.KIEU_THUOC_VT;
			tphieuNhapxuatthuoc.IdKhoalinh = new short?(Utility.Int16Dbnull(this.cboKhoaTra.SelectedValue, 0));
			tphieuNhapxuatthuoc.MotaThem = "Xuất thuốc tủ trực khoa nội trú trả về kho lẻ";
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
			tphieuNhapxuatthuoc.LoaiPhieu = new byte?(5);
			tphieuNhapxuatthuoc.TenLoaiphieu = Utility.TenLoaiPhieu(LoaiPhieu.PhieuNhapTraKhoLe);
			tphieuNhapxuatthuoc.DuTru = new byte?(0);
			return tphieuNhapxuatthuoc;
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x001487D8 File Offset: 0x001469D8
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

		// Token: 0x06000A3B RID: 2619 RVA: 0x00148B30 File Offset: 0x00146D30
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
					TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.cboKhoNhan.SelectedValue, -1));
					if (tdmucKho != null)
					{
						dataRow["ten_khonhap"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.cboKhoXuat.SelectedValue, -1));
					if (tdmucKho != null)
					{
						dataRow["ten_khoxuat"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					dataRow["ten_khoa"] = Utility.sDbnull(this.cboKhoaTra.Text);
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

		// Token: 0x06000A3C RID: 2620 RVA: 0x00148CC4 File Offset: 0x00146EC4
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
					TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.cboKhoNhan.SelectedValue, -1));
					if (tdmucKho != null)
					{
						dataRow["ten_khonhap"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.cboKhoXuat.SelectedValue, -1));
					if (tdmucKho != null)
					{
						dataRow["ten_khoxuat"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					dataRow["ten_khoa"] = Utility.sDbnull(this.cboKhoaTra.Text);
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

		// Token: 0x06000A3D RID: 2621 RVA: 0x00148E78 File Offset: 0x00147078
		private bool IsValidData()
		{
			Utility.SetMsg(this.lblMsg, "", false);
			bool result;
			if (this.cboKhoXuat.SelectedValue.ToString() == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn kho nhận", true);
				this.cboKhoXuat.Focus();
				result = false;
			}
			else if (this.cboKhoaTra.SelectedValue.ToString() == "-1")
			{
				Utility.ShowMsg("Bạn phải chọn khoa trả", "Thông báo", MessageBoxIcon.Exclamation);
				this.cboKhoaTra.Focus();
				result = false;
			}
			else if (this.cboKhoNhan.SelectedValue.ToString() == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn tủ thuốc để trả thuốc", true);
				this.cboKhoNhan.Focus();
				result = false;
			}
			else
			{
				if (this.m_enAction == action.Insert)
				{
					if (this.grdPhieuXuatChiTiet.GetDataRows().Length <= 0)
					{
						Utility.SetMsg(this.lblMsg, "Bạn phải chọn thuốc cần trả từ tủ trực khoa nội trú về kho lẻ nội trú", true);
						this.cmdNext.Focus();
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00148FB8 File Offset: 0x001471B8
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

		// Token: 0x06000A3F RID: 2623 RVA: 0x0014900C File Offset: 0x0014720C
		private void cmdGetData_Click(object sender, EventArgs e)
		{
			this.getThuocTrongKho();
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x00149018 File Offset: 0x00147218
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

		// Token: 0x06000A41 RID: 2625 RVA: 0x00149058 File Offset: 0x00147258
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

		// Token: 0x06000A42 RID: 2626 RVA: 0x001490EC File Offset: 0x001472EC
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

		// Token: 0x06000A43 RID: 2627 RVA: 0x00149160 File Offset: 0x00147360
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

		// Token: 0x06000A44 RID: 2628 RVA: 0x00149235 File Offset: 0x00147435
		private void cmdNext_Click(object sender, EventArgs e)
		{
			this.AddDetails();
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x00149240 File Offset: 0x00147440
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

		// Token: 0x06000A46 RID: 2630 RVA: 0x001492C4 File Offset: 0x001474C4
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

		// Token: 0x06000A47 RID: 2631 RVA: 0x00149994 File Offset: 0x00147B94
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

		// Token: 0x06000A48 RID: 2632 RVA: 0x00149A28 File Offset: 0x00147C28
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

		// Token: 0x06000A49 RID: 2633 RVA: 0x00149FC4 File Offset: 0x001481C4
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

		// Token: 0x06000A4A RID: 2634 RVA: 0x0014A39C File Offset: 0x0014859C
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

		// Token: 0x06000A4B RID: 2635 RVA: 0x0014A581 File Offset: 0x00148781
		private void cmdPrevius_Click(object sender, EventArgs e)
		{
			this.RemoveDetails();
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0014A58B File Offset: 0x0014878B
		private void cboKhoNhan_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x0014A598 File Offset: 0x00148798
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

		// Token: 0x04001264 RID: 4708
		private DataTable m_dtKhoTra;

		// Token: 0x04001265 RID: 4709
		private DataTable m_dtKhoNhan;

		// Token: 0x04001266 RID: 4710
		private DataTable m_KhoaLinh = new DataTable();

		// Token: 0x04001267 RID: 4711
		private int statusHethan = 1;

		// Token: 0x04001268 RID: 4712
		public DataTable p_mDataPhieuNhapKho = new DataTable();

		// Token: 0x04001269 RID: 4713
		private DataTable m_dtDataPhieuChiTiet = new DataTable();

		// Token: 0x0400126A RID: 4714
		public action m_enAction = action.Insert;

		// Token: 0x0400126B RID: 4715
		public bool b_Cancel = false;

		// Token: 0x0400126C RID: 4716
		public string PerForm;

		// Token: 0x0400126D RID: 4717
		public GridEX grdList;

		// Token: 0x0400126E RID: 4718
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x0400126F RID: 4719
		private DataTable m_PhieuDuTru = new DataTable();

		// Token: 0x04001270 RID: 4720
		private bool b_Hasloaded = false;

		// Token: 0x04001271 RID: 4721
		private string ten_kieuthuoc_vt = "Thuốc";

		// Token: 0x04001272 RID: 4722
		private DataTable m_dtDataThuocKho = new DataTable();

		// Token: 0x04001275 RID: 4725
		private Label label2;

		// Token: 0x04001278 RID: 4728
		private Label label9;
	}
}
