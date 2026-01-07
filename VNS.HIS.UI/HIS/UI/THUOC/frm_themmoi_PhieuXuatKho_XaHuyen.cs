using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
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
	// Token: 0x02000094 RID: 148
	public partial class frm_themmoi_PhieuXuatKho_XaHuyen : Form
	{
		// Token: 0x06000AB9 RID: 2745 RVA: 0x0015BADC File Offset: 0x00159CDC
		public frm_themmoi_PhieuXuatKho_XaHuyen(string kieuXuat)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this._xuatTcmRorXuatBan = kieuXuat;
			this.dtNgayNhap.Value = globalVariables.SysDate;
			this.Initevents();
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x0015BB94 File Offset: 0x00159D94
		private void Initevents()
		{
			this.cmdExit.Click += this.cmdExit_Click;
			this.grdKhoXuat.KeyDown += this.grdKhoXuat_KeyDown;
			base.KeyDown += this.frm_themmoi_PhieuXuatKho_XaHuyen_KeyDown;
			this.txtLyDoXuat._OnShowData += this.txtLyDoXuat__OnShowData;
			this.txtNguoinhan._OnShowData += this.txtNguoinhan__OnShowData;
			this.txtNguoigiao._OnShowData += this.txtNguoigiao__OnShowData;
			this.txtthuoc._OnEnterMe += this.txtthuoc__OnEnterMe;
			this.txtthuoc._OnSelectionChanged += this.txtthuoc__OnSelectionChanged;
			this.cmdAddDetail.Click += this.cmdAddDetail_Click;
			this.txtKhoXuat._OnEnterMe += this.txtKhoXuat__OnEnterMe;
			this.txtthuoc._OnGridSelectionChanged += this.txtdrug__OnGridSelectionChanged;
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x0015BCA5 File Offset: 0x00159EA5
		private void txtdrug__OnGridSelectionChanged(string ID, int id_thuockho, string _name, string Dongia, string phuthu, int tutuc)
		{
			this.txtthuoc.MyID = ID;
			this.txtDongia.Text = Dongia;
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x0015BCC3 File Offset: 0x00159EC3
		private void txtKhoXuat__OnEnterMe()
		{
			this.Laythuoctrongkhoxuat();
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0015BCD0 File Offset: 0x00159ED0
		private void Laythuoctrongkhoxuat()
		{
			string rowFilter = "1=1";
			try
			{
				if (Utility.Int32Dbnull(this.txtKhoXuat.MyID, -1) > 0)
				{
					rowFilter = string.Format("{0}<>{1}", TDmucKho.Columns.IdKho, Utility.Int32Dbnull(this.txtKhoXuat.MyID));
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

		// Token: 0x06000ABE RID: 2750 RVA: 0x0015BD88 File Offset: 0x00159F88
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

		// Token: 0x06000ABF RID: 2751 RVA: 0x0015BDEC File Offset: 0x00159FEC
		private void cmdAddDetail_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.isValidDetailData())
				{
					if (Utility.isValidGrid(this.grdKhoXuat))
					{
						decimal d = Utility.DecimaltoDbnull(this.grdKhoXuat.CurrentRow.Cells["SO_LUONG"].Value, 0);
						if (Utility.DecimaltoDbnull(this.txtSoluongdutru.Text, -1) > d)
						{
							Utility.SetMsg(this.lblMsg, string.Format("Số lượng chuyển {0} phải <= Số lượng có {1}", this.txtSoluongdutru.Text, d.ToString()), true);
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

		// Token: 0x06000AC0 RID: 2752 RVA: 0x0015BF9C File Offset: 0x0015A19C
		private bool isValidDetailData()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			bool result;
			if (this.txtthuoc.MyID == this.txtthuoc.DefaultID)
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn " + this.ten_kieuthuoc_vt + " chuyển", true);
				this.txtthuoc.Focus();
				result = false;
			}
			else if (Utility.DecimaltoDbnull(this.txtSoluongdutru.Text, -1) <= 0m)
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập số lượng chuyển", true);
				this.txtSoluongdutru.Focus();
				result = false;
			}
			else if (Utility.DecimaltoDbnull(this.txtVAT.Text, -1) < 0m)
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập % chiết khấu", true);
				this.txtVAT.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x0015C12C File Offset: 0x0015A32C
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
				Utility.SetMsg(this.lblMsg, this.cmdAddDetail.Enabled ? "" : string.Concat(new string[]
				{
					"Chú ý: ",
					this.ten_kieuthuoc_vt,
					" bạn chọn không có trong ",
					this.txtKhoXuat.Text,
					" Đề nghị chọn lại ",
					this.ten_kieuthuoc_vt,
					"!"
				}), false);
			}
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x0015C388 File Offset: 0x0015A588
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
				Utility.SetMsg(this.lblMsg, this.cmdAddDetail.Enabled ? "" : string.Concat(new string[]
				{
					"Chú ý: ",
					this.ten_kieuthuoc_vt,
					" bạn chọn không có trong ",
					this.txtKhoXuat.Text,
					" Đề nghị chọn lại ",
					this.ten_kieuthuoc_vt,
					"!"
				}), false);
			}
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x0015C564 File Offset: 0x0015A764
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

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0015C5C8 File Offset: 0x0015A7C8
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

		// Token: 0x06000AC5 RID: 2757 RVA: 0x0015C62C File Offset: 0x0015A82C
		private void frm_themmoi_PhieuXuatKho_XaHuyen_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06000AC6 RID: 2758 RVA: 0x0015C734 File Offset: 0x0015A934
		private void Test()
		{
			if (globalVariables.IsAdmin && this.m_enAction == action.Insert && Utility.isValidGrid(this.grdKhoXuat))
			{
				foreach (object obj in this.m_dtDataThuocKho.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["SO_LUONG_CHUYEN"] = (int)(Utility.DecimaltoDbnull(dataRow["SO_LUONG"], 0) / 2m);
				}
			}
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x0015C7F4 File Offset: 0x0015A9F4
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

		// Token: 0x06000AC8 RID: 2760 RVA: 0x0015C880 File Offset: 0x0015AA80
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

		// Token: 0x06000AC9 RID: 2761 RVA: 0x0015C904 File Offset: 0x0015AB04
		private void ModifyCommand()
		{
			try
			{
				this.cmdSave.Enabled = (this.grdPhieuXuatChiTiet.RowCount > 0);
				this.cmdInPhieuNhap.Enabled = (this.grdPhieuXuatChiTiet.RowCount > 0);
				this.txtKhoXuat.Enabled = (this.grdPhieuXuatChiTiet.RowCount <= 0);
				this.label17.Visible = (this.txtVAT.Visible = (this.grdKhoXuat.RootTable.Columns["SO_LUONG_CHUYEN"].Visible = (this._xuatTcmRorXuatBan == "TCMR")));
				this.lblGiaBan.Visible = (this.txtDongia.Visible = (this._xuatTcmRorXuatBan == "DV"));
				this.cmdTaoNhanh.Visible = true;
				if (Utility.Int32Dbnull(this.txtKhonhan.MyID) > 0 && this.m_enAction == action.Insert)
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

		// Token: 0x06000ACA RID: 2762 RVA: 0x0015CA54 File Offset: 0x0015AC54
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x0015CA60 File Offset: 0x0015AC60
		private void cmdInPhieuNhap_Click(object sender, EventArgs e)
		{
			int num = Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text, -1);
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(num);
			if (tphieuNhapxuatthuoc != null)
			{
				if (this._xuatTcmRorXuatBan == "TCMR")
				{
					if (Utility.Byte2Bool(tphieuNhapxuatthuoc.DuTru.Value))
					{
						thuoc_phieuin_nhapxuat.InphieuDutru(num, "PHIẾU DỰ TRÙ", globalVariables.SysDate);
					}
					else
					{
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_INPHIEUXUATKHO _2LIEN", "0", false) == "1")
						{
							thuoc_phieuin_nhapxuat.InphieuXuatkho_2lien(num, "PHIẾU XUẤT KHO", globalVariables.SysDate);
						}
						else
						{
							thuoc_phieuin_nhapxuat.InphieuXuatkho(num, "PHIẾU XUẤT KHO", globalVariables.SysDate);
						}
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_INBIENBAN_GIAONHANHANG", "0", false) == "1")
						{
							thuoc_phieuin_nhapxuat.InBienBanGiaoHang(num, "BIÊN BẢN GIAO NHẬN HÀNG HÓA", globalVariables.SysDate);
						}
					}
				}
				else
				{
					thuoc_phieuin_nhapxuat.InBienBanGiaoHang(num, "BIÊN BẢN GIAO NHẬN HÀNG HÓA", globalVariables.SysDate);
				}
			}
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x0015CB74 File Offset: 0x0015AD74
		private void InitData()
		{
			DataBinding.BindDataCombobox(this.cboNhanVien, CommonLoadDuoc.LAYTHONGTIN_NHANVIEN(), DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.TenNhanvien, "---Nhân viên---", false);
			this.cboNhanVien.Enabled = false;
			this.LoadKho();
			if (File.Exists(Application.StartupPath + "\\CAUHINH\\TyLeGiaXuatTuyenHuyen.txt"))
			{
				this.txtVAT.Text = File.ReadAllText(Application.StartupPath + "\\CAUHINH\\TyLeGiaXuatTuyenHuyen.txt");
			}
			else
			{
				this.txtVAT.Text = "0";
			}
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x0015CC0C File Offset: 0x0015AE0C
		private void LoadKho()
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOXUATTHUOC_XAHUYEN();
				this.m_dtKhoNhap = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_XAHUYEN();
			}
			else
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOXUATVT_XAHUYEN();
				this.m_dtKhoNhap = CommonLoadDuoc.LAYTHONGTIN_KHOVT_XAHUYEN();
			}
			this.cboNhanVien.SelectedValue = globalVariables.gv_intIDNhanvien;
			this.txtKhoXuat.Init(this.m_dtKhoXuat, new List<string>
			{
				TDmucKho.Columns.IdKho,
				TDmucKho.Columns.MaKho,
				TDmucKho.Columns.TenKho
			});
			this.txtKhonhan.Init(this.m_dtKhoNhap, new List<string>
			{
				TDmucKho.Columns.IdKho,
				TDmucKho.Columns.MaKho,
				TDmucKho.Columns.TenKho
			});
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x0015CCF4 File Offset: 0x0015AEF4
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
					this.txtKhonhan.SetId(tphieuNhapxuatthuoc.IdKhonhap);
					this.txtKhoXuat.SetId(tphieuNhapxuatthuoc.IdKhoxuat);
					this.Laythuoctrongkhoxuat();
					if (Utility.Int32Dbnull(tphieuNhapxuatthuoc.IdNhanvien) > 0)
					{
						this.cboNhanVien.SelectedValue = Utility.sDbnull(tphieuNhapxuatthuoc.IdNhanvien);
					}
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

		// Token: 0x06000ACF RID: 2767 RVA: 0x0015CEE2 File Offset: 0x0015B0E2
		private void SetStatusControl()
		{
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x0015CEE8 File Offset: 0x0015B0E8
		private void frm_themmoi_PhieuXuatKho_XaHuyen_Load(object sender, EventArgs e)
		{
			this.ten_kieuthuoc_vt = ((this.KIEU_THUOC_VT == "VT") ? "Vật tư" : "Thuốc");
			this.txtLyDoXuat.Init();
			this.txtNguoinhan.Init();
			this.txtNguoigiao.Init();
			this.AutocompleteThuoc();
			this.InitData();
			this.getData();
			this.ModifyCommand();
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x0015CF5C File Offset: 0x0015B15C
		private void AutocompleteThuoc()
		{
			try
			{
				DataTable dataTable = SPs.ThuocLaythuoctrongkhoxuatAutocomplete(new int?(Utility.Int32Dbnull(this.txtKhoXuat.MyID, -1)), this.KIEU_THUOC_VT).GetDataSet().Tables[0];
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

		// Token: 0x06000AD2 RID: 2770 RVA: 0x0015CFF0 File Offset: 0x0015B1F0
		private void getThuocTrongKho()
		{
			try
			{
				this.m_dtDataThuocKho = SPs.ThuocLaythuoctrongkhoxuat(new int?(Utility.Int32Dbnull(this.txtKhoXuat.MyID)), new int?(this.statusHethan), this.KIEU_THUOC_VT).GetDataSet().Tables[0];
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

		// Token: 0x06000AD3 RID: 2771 RVA: 0x0015D114 File Offset: 0x0015B314
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.InValiNhapKho())
			{
				this.PerformAction();
			}
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x0015D138 File Offset: 0x0015B338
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
				File.WriteAllText(Application.StartupPath + "\\CAUHINH\\TyLeGiaXuatTuyenHuyen.txt", this.txtVAT.Text);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x0015D1B8 File Offset: 0x0015B3B8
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
			tphieuNhapxuatthuoc.SoHoadon = Utility.sDbnull(this.txtSoHd.Text, "");
			tphieuNhapxuatthuoc.IdKhonhap = new short?(Utility.Int16Dbnull(this.txtKhonhan.MyID, -1));
			tphieuNhapxuatthuoc.IdKhoxuat = new short?(Utility.Int16Dbnull(this.txtKhoXuat.MyID, -1));
			tphieuNhapxuatthuoc.MaNhacungcap = "";
			tphieuNhapxuatthuoc.MotaThem = this.txtLyDoXuat.Text;
			tphieuNhapxuatthuoc.TrangThai = new byte?(0);
			tphieuNhapxuatthuoc.KieuThuocvattu = this.KIEU_THUOC_VT;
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
			tphieuNhapxuatthuoc.SoChungtuKemtheo = this._xuatTcmRorXuatBan;
			tphieuNhapxuatthuoc.NguoiNhan = Utility.DoTrim(this.txtNguoinhan.Text);
			tphieuNhapxuatthuoc.LoaiPhieu = new byte?(14);
			tphieuNhapxuatthuoc.TenLoaiphieu = Utility.TenLoaiPhieu((LoaiPhieu)14);
			tphieuNhapxuatthuoc.DuTru = new byte?(Utility.Bool2byte(this.chkPhieudutru.Checked));
			return tphieuNhapxuatthuoc;
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x0015D3F4 File Offset: 0x0015B5F4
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
					DonGia = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.DonGia])),
					GiaBan = Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBan]),
					GiaNhap = Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap]),
					SoLo = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLo], ""),
					SoDky = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoDky], ""),
					SoQdinhthau = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau], ""),
					SoLuong = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong], 0)),
					ThanhTien = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.DonGia]) * Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong])),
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

		// Token: 0x06000AD7 RID: 2775 RVA: 0x0015D72C File Offset: 0x0015B92C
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
					TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.txtKhonhan.MyID, -1));
					if (tdmucKho != null)
					{
						dataRow["ten_khonhap"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.txtKhoXuat.MyID, -1));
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

		// Token: 0x06000AD8 RID: 2776 RVA: 0x0015D8A4 File Offset: 0x0015BAA4
		private void UpdatePhieuXuatKho()
		{
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = this.CreatePhieuNhapKho();
			ActionResult actionResult = new XuatThuoc().UpdatePhieuXuatKho(tphieuNhapxuatthuoc, this.CreateArrPhieuChiTiet());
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
					TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.txtKhonhan.MyID, -1));
					if (tdmucKho != null)
					{
						dataRow["ten_khonhap"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.txtKhoXuat.MyID, -1));
					if (tdmucKho != null)
					{
						dataRow["ten_khoxuat"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					this.p_mDataPhieuNhapKho.Rows.Add(dataRow);
					Utility.GonewRowJanus(this.grdList, TPhieuNhapxuatthuoc.Columns.IdPhieu, Utility.sDbnull(this.txtIDPhieuNhapKho.Text));
					THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Sửa phiếu chuyển kho tuyến huyện với số phiếu là :{0} - Từ kho {1} đến kho {2}", tphieuNhapxuatthuoc.IdPhieu, tphieuNhapxuatthuoc.IdKhoxuat, tphieuNhapxuatthuoc.IdKhonhap), action.Update, "UI");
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

		// Token: 0x06000AD9 RID: 2777 RVA: 0x0015DA80 File Offset: 0x0015BC80
		private bool InValiNhapKho()
		{
			Utility.SetMsg(this.lblMsg, "", false);
			bool result;
			if (Utility.DoTrim(this.txtLyDoXuat.Text) == "")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn lý do " + (this.chkPhieudutru.Checked ? " dự trù" : (" xuất " + this.ten_kieuthuoc_vt)), true);
				this.txtLyDoXuat.Focus();
				result = false;
			}
			else if (this.txtKhoXuat.MyID.ToString() == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn kho xuất", true);
				this.txtKhoXuat.Focus();
				result = false;
			}
			else if (this.txtKhonhan.MyID.ToString() == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn kho để chuyển" + this.ten_kieuthuoc_vt, true);
				this.txtKhonhan.Focus();
				result = false;
			}
			else if (this.txtKhonhan.MyID.ToString() == this.txtKhoXuat.MyID.ToString())
			{
				Utility.SetMsg(this.lblMsg, "Kho nhập và kho xuất phải khác nhau", true);
				this.txtKhoXuat.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x0015DBFC File Offset: 0x0015BDFC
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

		// Token: 0x06000ADB RID: 2779 RVA: 0x0015DC50 File Offset: 0x0015BE50
		private void cmdGetData_Click(object sender, EventArgs e)
		{
			this.getThuocTrongKho();
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0015DC5C File Offset: 0x0015BE5C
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

		// Token: 0x06000ADD RID: 2781 RVA: 0x0015DC9C File Offset: 0x0015BE9C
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

		// Token: 0x06000ADE RID: 2782 RVA: 0x0015DD30 File Offset: 0x0015BF30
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

		// Token: 0x06000ADF RID: 2783 RVA: 0x0015DDA4 File Offset: 0x0015BFA4
		private void grdKhoXuat_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			if (e.Column.Key == "SO_LUONG_CHUYEN")
			{
				decimal d = Utility.DecimaltoDbnull(e.Value);
				decimal num = Utility.DecimaltoDbnull(e.InitialValue);
				decimal d2 = Utility.DecimaltoDbnull(this.grdKhoXuat.GetValue("So_luong"));
				if (d < 0m)
				{
					Utility.ShowMsg("Số lượng " + this.ten_kieuthuoc_vt + " cần chuyển phải >=0", "Thông báo", MessageBoxIcon.Exclamation);
					e.Cancel = true;
				}
				else if (d > d2)
				{
					Utility.ShowMsg(string.Concat(new string[]
					{
						"Số lượng ",
						this.ten_kieuthuoc_vt,
						" cần chuyển phải <= số lượng ",
						this.ten_kieuthuoc_vt,
						" có trong kho"
					}), "Thông báo", MessageBoxIcon.Exclamation);
					e.Value = num;
					e.Cancel = true;
				}
				else
				{
					this.grdKhoXuat.CurrentRow.IsChecked = (d > 0m);
				}
			}
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0015DED8 File Offset: 0x0015C0D8
		private void cmdNext_Click(object sender, EventArgs e)
		{
			this.AddDetails();
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x0015DEE4 File Offset: 0x0015C0E4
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
				Utility.ShowMsg("Lỗi khi chuyển " + this.ten_kieuthuoc_vt + ":\n" + ex.Message);
			}
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x0015DF74 File Offset: 0x0015C174
		private void AddDetail(GridEXRow gridExRow)
		{
			try
			{
				DateTime dateTime = DateTime.Now;
				DateTime dateTime2 = DateTime.Now;
				decimal d = Utility.DecimaltoDbnull(gridExRow.Cells["sLuongAo"].Value, 0);
				decimal d2 = Utility.DecimaltoDbnull(gridExRow.Cells["SO_LUONG_THAT"].Value);
				decimal num = Utility.DecimaltoDbnull(gridExRow.Cells["SO_LUONG_CHUYEN"].Value, 0);
				if (num > 0m)
				{
					string value = Utility.sDbnull(gridExRow.Cells["NGAY_HET_HAN"].Value);
					dateTime = Convert.ToDateTime(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan].Value).Date;
					dateTime2 = Convert.ToDateTime(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap].Value).Date;
					string value2 = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoLo].Value);
					int num2 = Utility.Int32Dbnull(gridExRow.Cells[TThuockho.Columns.IdThuoc].Value, -1);
					decimal num3;
					if (this._xuatTcmRorXuatBan == "TCMR")
					{
						num3 = Utility.DecimaltoDbnull(Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaNhap].Value, 0) * ++(Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.Vat].Value, 0) / 100m), 0);
						num3 = Utility.DecimaltoDbnull(num3 * ++(Utility.DecimaltoDbnull(this.txtVAT.Text) / 100m));
					}
					else
					{
						num3 = Utility.DecimaltoDbnull(this.txtDongia.Text, 0);
					}
					decimal num4 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBan].Value, 0);
					decimal num5 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaNhap].Value, 0);
					decimal num6 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBhyt].Value, 0);
					decimal num7 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.Vat].Value, 0);
					int num8 = Utility.Int32Dbnull(gridExRow.Cells["IsHetHan"].Value, 0);
					string value3 = Utility.sDbnull(gridExRow.Cells[TThuockho.Columns.MaNhacungcap].Value, 0);
					long num9 = Utility.Int64Dbnull(gridExRow.Cells[TThuockho.Columns.IdThuockho].Value, -1);
					DataRow[] array = this.m_dtDataPhieuChiTiet.Select(TPhieuNhapxuatthuocChitiet.Columns.IdChuyen + "=" + num9.ToString());
					decimal d3;
					if (array.Length <= 0)
					{
						DataRow dataRow = this.m_dtDataPhieuChiTiet.NewRow();
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.MotaThem] = string.Empty;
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
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuDungtuyen] = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.PhuthuDungtuyen].Value, 0);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuTraituyen] = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.PhuthuTraituyen].Value, 0);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.Vat] = num7;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt] = num6;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap] = dateTime2;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap] = num5;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.DonGia] = num3;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap] = value3;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLo] = value2;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoDky] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoDky].Value);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau].Value);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho] = -1;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBan] = num4;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdChuyen] = num9;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = num;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = num3 * num;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau] = 0;
						dataRow["NGAY_HET_HAN"] = value;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan] = dateTime;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu] = -1;
						d3 = num;
						this.m_dtDataPhieuChiTiet.Rows.Add(dataRow);
					}
					else
					{
						array[0]["SO_LUONG"] = Utility.DecimaltoDbnull(array[0]["SO_LUONG"]) + num;
						d3 = Utility.DecimaltoDbnull(array[0]["SO_LUONG"]);
						this.m_dtDataPhieuChiTiet.AcceptChanges();
					}
					gridExRow.BeginEdit();
					gridExRow.Cells["SO_LUONG"].Value = d2 - d3 - d;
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
				Utility.ShowMsg("Lỗi khi chuyển " + this.ten_kieuthuoc_vt + ":\n" + ex.Message);
			}
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x0015E714 File Offset: 0x0015C914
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
				Utility.ShowMsg("Lỗi khi hủy chuyển " + this.ten_kieuthuoc_vt + ":\n" + ex.Message);
			}
			finally
			{
				this.UpdateWhenChanged();
				this.ResetValueInGridEx();
				this.ModifyCommand();
			}
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x0015E7B4 File Offset: 0x0015C9B4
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
				long num2 = Utility.Int64Dbnull(gridExRow.Cells[TThuockho.Columns.IdChuyen].Value, -1);
				decimal d = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaNhap].Value, 0);
				decimal num3 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaNhap].Value, 0);
				decimal num4 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBhyt].Value, 0);
				decimal num5 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBan].Value, 0);
				decimal num6 = Utility.DecimaltoDbnull(gridExRow.Cells["SO_LUONG"].Value, 0);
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
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBan] = num3;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = num6;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = d * num6;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau] = 0;
					dataRow["NGAY_HET_HAN"] = value;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan] = dateTime;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu] = -1;
					this.m_dtDataThuocKho.Rows.Add(dataRow);
				}
				else
				{
					array[0]["SO_LUONG"] = Utility.DecimaltoDbnull(array[0]["SO_LUONG"]) + num6;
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
				Utility.ShowMsg("Lỗi khi hủy chuyển " + this.ten_kieuthuoc_vt + ":\n" + ex.Message);
			}
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0015ED58 File Offset: 0x0015CF58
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

		// Token: 0x06000AE6 RID: 2790 RVA: 0x0015EFE8 File Offset: 0x0015D1E8
		private void UpdateWhenChanged()
		{
			GridEXRow[] dataRows = this.grdKhoXuat.GetDataRows();
			for (int i = 0; i < dataRows.Length; i++)
			{
				GridEXRow gridExRow = dataRows[i];
				if (gridExRow.RowType == RowType.Record)
				{
					IEnumerable<decimal> source = from thuoc in this.grdPhieuXuatChiTiet.GetDataRows()
					let sl = Utility.DecimaltoDbnull(thuoc.Cells["SO_LUONG"].Value)
					let idchuyen = Utility.Int64Dbnull(thuoc.Cells[TPhieuNhapxuatthuocChitiet.Columns.IdChuyen].Value)
					where idchuyen == Utility.Int64Dbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho].Value)
					select sl;
					if (source.Any<decimal>())
					{
						decimal d = Utility.DecimaltoDbnull(source.FirstOrDefault<decimal>());
						decimal d2 = Utility.DecimaltoDbnull(gridExRow.Cells["SO_LUONG_THAT"].Value);
						decimal d3 = Utility.DecimaltoDbnull(gridExRow.Cells["SLuongAo"].Value);
						gridExRow.BeginEdit();
						gridExRow.Cells["SO_LUONG"].Value = d2 - d - d3;
						gridExRow.Cells["SO_LUONG_CHUYEN"].Value = 0;
						gridExRow.EndEdit();
						this.grdKhoXuat.UpdateData();
						this.m_dtDataThuocKho.AcceptChanges();
					}
				}
			}
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x0015F1D5 File Offset: 0x0015D3D5
		private void cmdPrevius_Click(object sender, EventArgs e)
		{
			this.RemoveDetails();
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x0015F1DF File Offset: 0x0015D3DF
		private void cboKhoNhap_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x0015F1EC File Offset: 0x0015D3EC
		private void cmdTaoNhanh_Click(object sender, EventArgs e)
		{
			if (Utility.Int32Dbnull(this.txtKhonhan.MyID, -1) <= 0)
			{
				Utility.ShowMsg("Bạn cần chọn kho nhận trước khi thực hiện tính năng tạo phiếu dự trù(bổ sung) cho kho nhận");
				this.txtKhonhan.Focus();
			}
			else if (this.m_dtDataPhieuChiTiet.Rows.Count <= 0 || Utility.AcceptQuestion(string.Concat(new string[]
			{
				"Bạn có chắc chắn muốn tạo nhanh phiếu dự trù cho kho ",
				this.txtKhonhan.Text,
				"\nChú ý: Nếu đồng ý tạo nhanh thì toàn bộ chi tiết đang chuyển sang kho ",
				this.txtKhonhan.Text,
				" sẽ được xóa đi."
			}), "Xác nhận", true))
			{
				this.m_dtDataPhieuChiTiet.Clear();
				this.m_PhieuDuTru = SPs.ThuocLapphieudutru(new int?(Utility.Int32Dbnull(this.txtKhonhan.MyID, -1)), this.KIEU_THUOC_VT).GetDataSet().Tables[0];
				Dictionary<int, string> dictionary = new Dictionary<int, string>();
				if (this.m_PhieuDuTru.Rows.Count <= 0)
				{
					Utility.ShowMsg("Chưa có dữ liệu dự trù. Bạn chỉ có thể sử dụng tính năng này sau khi đã lập dự trù cho " + this.ten_kieuthuoc_vt + "-Vật tư tiêu hao");
				}
				else
				{
					foreach (object obj in this.m_PhieuDuTru.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						int num = Utility.Int32Dbnull(dataRow[DmucThuoc.Columns.IdThuoc]);
						string str = Utility.sDbnull(dataRow[DmucThuoc.Columns.TenThuoc], "Unknown");
						decimal num2 = Utility.DecimaltoDbnull(dataRow["SO_LUONG_CHUYEN"]);
						if (num2 > 0m)
						{
							DataRow[] array = this.m_dtDataThuocKho.Select(DmucThuoc.Columns.IdThuoc + "=" + num, "NGAY_HETHAN ASC");
							if (array.Length > 0)
							{
								decimal d = 0m;
								DateTime dateTime = DateTime.Now;
								decimal num3 = Utility.DecimaltoDbnull(array.CopyToDataTable<DataRow>().Compute("SUM(SO_LUONG)", "1=1"), 0);
								if (num3 >= num2)
								{
									foreach (DataRow dataRow2 in array)
									{
										decimal d2 = 0m;
										if (num2 > 0m)
										{
											decimal num4 = Utility.DecimaltoDbnull(dataRow2["SO_LUONG"], 0);
											decimal num5;
											if (num4 > num2)
											{
												num5 = num2;
												num2 = 0m;
											}
											else
											{
												num5 = num4;
												num2 -= num5;
											}
											string value = Utility.sDbnull(dataRow2["NGAY_HET_HAN"]);
											string value2 = Utility.sDbnull(dataRow2[TPhieuNhapxuatthuocChitiet.Columns.SoLo]);
											int num6 = Utility.Int32Dbnull(dataRow2[TThuockho.Columns.IdThuoc], -1);
											dateTime = Convert.ToDateTime(dataRow2[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap]).Date;
											decimal num7 = Utility.DecimaltoDbnull(dataRow2[TThuockho.Columns.GiaNhap], 0);
											decimal num8 = Utility.DecimaltoDbnull(dataRow2[TThuockho.Columns.GiaBan], 0);
											decimal num9 = Utility.DecimaltoDbnull(dataRow2[TThuockho.Columns.GiaBhyt], 0);
											decimal num10 = Utility.DecimaltoDbnull(dataRow2[TThuockho.Columns.Vat], 0);
											int num11 = Utility.Int32Dbnull(dataRow2["IsHetHan"], 0);
											string value3 = Utility.sDbnull(dataRow2[TThuockho.Columns.MaNhacungcap], 0);
											long num12 = Utility.Int64Dbnull(dataRow2[TThuockho.Columns.IdThuockho], -1);
											DataRow[] array3 = this.m_dtDataPhieuChiTiet.Select(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho + "=" + num12.ToString());
											if (array3.Length <= 0)
											{
												DataRow dataRow3 = this.m_dtDataPhieuChiTiet.NewRow();
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.MotaThem] = string.Empty;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.IdThuoc] = num6;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap] = dateTime;
												dataRow3["ten_donvitinh"] = Utility.sDbnull(dataRow2["ten_donvitinh"]);
												dataRow3["IsHetHan"] = num11;
												DmucThuoc dmucThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(num6);
												if (dmucThuoc != null)
												{
													dataRow3[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(dmucThuoc.TenThuoc);
													dataRow3[DmucThuoc.Columns.HamLuong] = Utility.sDbnull(dmucThuoc.HamLuong);
													dataRow3[DmucThuoc.Columns.HoatChat] = Utility.sDbnull(dmucThuoc.HoatChat);
													dataRow3[DmucThuoc.Columns.NuocSanxuat] = Utility.sDbnull(dmucThuoc.NuocSanxuat);
													dataRow3[DmucThuoc.Columns.HangSanxuat] = Utility.sDbnull(dmucThuoc.HangSanxuat);
												}
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt] = num9;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.Vat] = num10;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap] = num7;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.DonGia] = num7;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap] = value3;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.SoLo] = value2;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho] = -1;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.GiaBan] = num8;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.IdChuyen] = num12;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = num5;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = num7 * num5;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau] = 0;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan] = value;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu] = -1;
												d2 = num5;
												this.m_dtDataPhieuChiTiet.Rows.Add(dataRow3);
											}
											else
											{
												array3[0]["SO_LUONG"] = Utility.DecimaltoDbnull(array3[0]["SO_LUONG"]) + d;
												d2 = Utility.DecimaltoDbnull(array3[0]["SO_LUONG"]);
												this.m_dtDataPhieuChiTiet.AcceptChanges();
											}
										}
										dataRow2["SO_LUONG"] = Utility.DecimaltoDbnull(dataRow2["SO_LUONG"], 0) - d2;
										dataRow2["SO_LUONG_CHUYEN"] = 0;
									}
								}
								else if (!dictionary.ContainsKey(num))
								{
									dictionary.Add(num, str + string.Format("-->không đủ(Số lượng có:{0}-số lượng cần chuyển:{1}", num3, num2));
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
						Utility.ShowMsg("Hệ thống không tự động chuyển một số " + this.ten_kieuthuoc_vt + "(Vật tư) vì lý do sau đây:\n" + str2);
					}
					this.grdKhoXuat.UpdateData();
					this.grdPhieuXuatChiTiet.UpdateData();
					this.ModifyCommand();
				}
			}
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x0015FA40 File Offset: 0x0015DC40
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

		// Token: 0x04001334 RID: 4916
		private DataTable m_dtKhoNhap;

		// Token: 0x04001335 RID: 4917
		private DataTable m_dtKhoXuat = new DataTable();

		// Token: 0x04001336 RID: 4918
		private int statusHethan = 1;

		// Token: 0x04001337 RID: 4919
		public DataTable p_mDataPhieuNhapKho = new DataTable();

		// Token: 0x04001338 RID: 4920
		private DataTable m_dtDataPhieuChiTiet = new DataTable();

		// Token: 0x04001339 RID: 4921
		public action m_enAction = action.Insert;

		// Token: 0x0400133A RID: 4922
		public bool b_Cancel = false;

		// Token: 0x0400133B RID: 4923
		public string PerForm;

		// Token: 0x0400133C RID: 4924
		public GridEX grdList;

		// Token: 0x0400133D RID: 4925
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x0400133E RID: 4926
		private DataTable m_PhieuDuTru = new DataTable();

		// Token: 0x0400133F RID: 4927
		private string _xuatTcmRorXuatBan = "DV";

		// Token: 0x04001340 RID: 4928
		private string ten_kieuthuoc_vt = "Thuốc";

		// Token: 0x04001341 RID: 4929
		private DataTable m_dtDataThuocKho = new DataTable();

		// Token: 0x04001344 RID: 4932
		private Label label2;

		// Token: 0x04001346 RID: 4934
		private Label label9;
	}
}
