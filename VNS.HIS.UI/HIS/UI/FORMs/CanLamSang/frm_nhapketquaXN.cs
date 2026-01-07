using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI.Dock;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.CanLamSang
{
	// Token: 0x02000069 RID: 105
	public partial class frm_nhapketquaXN : Form
	{
		// Token: 0x060006FE RID: 1790 RVA: 0x000F85EC File Offset: 0x000F67EC
		public frm_nhapketquaXN()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x000F866C File Offset: 0x000F686C
		private void InitEvents()
		{
			base.Load += this.frm_nhapketquaXN_Load;
			base.KeyDown += this.frm_nhapketquaXN_KeyDown;
			this.cmdSearch.Click += this.cmdSearch_Click;
			this.txtMaluotkham.KeyDown += this.txtMaluotkham_KeyDown;
			this.txtMabenhpham.KeyDown += this.txtMabenhpham_KeyDown;
			this.grdChidinh.CurrentCellChanged += this.grdChidinh_CurrentCellChanged;
			this.grdKetqua.UpdatingCell += this.grdKetqua_UpdatingCell;
			this.mnuCancelResult.Click += this.mnuCancelResult_Click;
			this.cmdConfirm.Click += this.cmdConfirm_Click;
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x000F8748 File Offset: 0x000F6948
		private void cmdConfirm_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x000F874C File Offset: 0x000F694C
		private void mnuCancelResult_Click(object sender, EventArgs e)
		{
			if (this.grdKetqua.SelectedItems.Count <= 1 || Utility.AcceptQuestion("Bạn có chắc chắn muốn hủy kết quả các xét nghiệm đang chọn", "Hủy kết quả", true))
			{
				List<KcbKetquaCl> list = new List<KcbKetquaCl>();
				List<KcbChidinhclsChitiet> list2 = new List<KcbChidinhclsChitiet>();
				foreach (object obj in ((IEnumerable)this.grdKetqua.SelectedItems))
				{
					GridEXRow gridEXRow = (GridEXRow)obj;
					try
					{
						int num = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(gridEXRow, KcbKetquaCl.Columns.IdKq), -1);
						int keyValue = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(gridEXRow, KcbChidinhclsChitiet.Columns.IdChitietchidinh), -1);
						int keyValue2 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(gridEXRow, DmucDichvuclsChitiet.Columns.IdChitietdichvu), -1);
						KcbChidinhclsChitiet kcbChidinhclsChitiet = ReadOnlyRecord<KcbChidinhclsChitiet>.FetchByID(keyValue);
						kcbChidinhclsChitiet.IsNew = false;
						kcbChidinhclsChitiet.MarkOld();
						KcbKetquaCl kcbKetquaCl;
						if (num > 0)
						{
							kcbKetquaCl = ReadOnlyRecord<KcbKetquaCl>.FetchByID(num);
							kcbKetquaCl.IsNew = false;
							kcbKetquaCl.NguoiSua = globalVariables.UserName;
							kcbKetquaCl.NgaySua = new DateTime?(globalVariables.SysDate);
							kcbKetquaCl.IpMaysua = globalVariables.gv_strIPAddress;
							kcbKetquaCl.TenMaysua = globalVariables.gv_strComputerName;
							kcbKetquaCl.MarkOld();
						}
						else
						{
							kcbKetquaCl = new KcbKetquaCl();
							kcbKetquaCl.IsNew = true;
							kcbKetquaCl.NguoiTao = globalVariables.UserName;
							kcbKetquaCl.NgayTao = new DateTime?(globalVariables.SysDate);
							kcbKetquaCl.IpMaytao = globalVariables.gv_strIPAddress;
							kcbKetquaCl.TenMaytao = globalVariables.gv_strComputerName;
						}
						DmucDichvuclsChitiet dmucDichvuclsChitiet = ReadOnlyRecord<DmucDichvuclsChitiet>.FetchByID(keyValue2);
						if (dmucDichvuclsChitiet != null)
						{
							kcbKetquaCl.MaChidinh = Utility.GetValueFromGridColumn(this.grdChidinh, KcbChidinhcl.Columns.MaChidinh);
							kcbKetquaCl.MaBenhpham = Utility.GetValueFromGridColumn(this.grdChidinh, KcbChidinhcl.Columns.MaBenhpham);
							kcbKetquaCl.Barcode = Utility.GetValueFromGridColumn(this.grdChidinh, KcbChidinhcl.Columns.Barcode);
							kcbKetquaCl.IdBenhnhan = this.id_benhnhan;
							kcbKetquaCl.MaLuotkham = this.ma_luotkham;
							kcbKetquaCl.IdChidinh = (long)Utility.Int32Dbnull(Utility.GetValueFromGridColumn(gridEXRow, KcbChidinhclsChitiet.Columns.IdChidinh), -1);
							kcbKetquaCl.IdChitietchidinh = (long)Utility.Int32Dbnull(Utility.GetValueFromGridColumn(gridEXRow, KcbChidinhclsChitiet.Columns.IdChitietchidinh), -1);
							kcbKetquaCl.IdDichvu = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(gridEXRow, KcbChidinhclsChitiet.Columns.IdDichvu), -1);
							kcbKetquaCl.IdDichvuchitiet = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(gridEXRow, KcbChidinhclsChitiet.Columns.IdChitietdichvu), -1);
							kcbKetquaCl.Barcode = Utility.GetValueFromGridColumn(this.grdChidinh, KcbChidinhcl.Columns.Barcode);
							kcbKetquaCl.SttIn = dmucDichvuclsChitiet.SttHthi;
							kcbKetquaCl.BtNam = dmucDichvuclsChitiet.BinhthuongNam;
							kcbKetquaCl.BtNu = dmucDichvuclsChitiet.BinhthuongNu;
							kcbKetquaCl.KetQua = Utility.sDbnull(Utility.GetValueFromGridColumn(gridEXRow, KcbChidinhclsChitiet.Columns.KetQua), -1);
							if (kcbKetquaCl.TrangThai < 3)
							{
								kcbKetquaCl.TrangThai = new byte?(3);
							}
							if (this.chkSaveAndConfirm.Checked)
							{
								kcbKetquaCl.TrangThai = new byte?(4);
							}
							if (Utility.DoTrim(kcbKetquaCl.KetQua) == "")
							{
								kcbKetquaCl.TrangThai = new byte?(2);
							}
							kcbChidinhclsChitiet.KetQua = Utility.sDbnull(Utility.GetValueFromGridColumn(gridEXRow, KcbChidinhclsChitiet.Columns.KetQua), -1);
							if (kcbChidinhclsChitiet.TrangThai < 3)
							{
								kcbChidinhclsChitiet.TrangThai = new byte?(3);
							}
							if (this.chkSaveAndConfirm.Checked)
							{
								kcbChidinhclsChitiet.TrangThai = new byte?(4);
							}
							if (Utility.DoTrim(kcbChidinhclsChitiet.KetQua) == "")
							{
								kcbChidinhclsChitiet.TrangThai = new byte?(1);
							}
							kcbKetquaCl.TenThongso = "";
							kcbKetquaCl.TenKq = "";
							kcbKetquaCl.LoaiKq = new int?(0);
							kcbKetquaCl.ChophepHienthi = new int?(1);
							kcbKetquaCl.ChophepIn = new int?(1);
							kcbKetquaCl.MotaThem = dmucDichvuclsChitiet.MotaThem;
						}
						list.Add(kcbKetquaCl);
						list2.Add(kcbChidinhclsChitiet);
					}
					catch (Exception)
					{
					}
				}
				if (clsXN.UpdateResult(list, list2) == ActionResult.Success)
				{
					Utility.ShowMsg("Đã hủy kết quả các xét nghiệm đang chọn thành công");
				}
				else
				{
					Utility.ShowMsg("Lỗi khi thực hiện hủy kết quả xét nghiệm");
				}
			}
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x000F8C34 File Offset: 0x000F6E34
		private void grdKetqua_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				List<KcbKetquaCl> list = new List<KcbKetquaCl>();
				List<KcbChidinhclsChitiet> list2 = new List<KcbChidinhclsChitiet>();
				int num = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdKetqua, KcbKetquaCl.Columns.IdKq), -1);
				int keyValue = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdKetqua, KcbChidinhclsChitiet.Columns.IdChitietchidinh), -1);
				int keyValue2 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdChidinh, KcbChidinhclsChitiet.Columns.IdChitietchidinh), -1);
				int num2 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdChidinh, DmucDichvuclsChitiet.Columns.CoChitiet), -1);
				int keyValue3 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdKetqua, DmucDichvuclsChitiet.Columns.IdChitietdichvu), -1);
				KcbChidinhclsChitiet kcbChidinhclsChitiet = ReadOnlyRecord<KcbChidinhclsChitiet>.FetchByID(keyValue);
				KcbChidinhclsChitiet kcbChidinhclsChitiet2 = null;
				if (num2 == 1)
				{
					kcbChidinhclsChitiet2 = ReadOnlyRecord<KcbChidinhclsChitiet>.FetchByID(keyValue2);
					if (kcbChidinhclsChitiet2 != null)
					{
						kcbChidinhclsChitiet2.IsNew = false;
						kcbChidinhclsChitiet2.MarkOld();
					}
				}
				kcbChidinhclsChitiet.IsNew = false;
				kcbChidinhclsChitiet.MarkOld();
				KcbKetquaCl kcbKetquaCl;
				if (num > 0)
				{
					kcbKetquaCl = ReadOnlyRecord<KcbKetquaCl>.FetchByID(num);
					kcbKetquaCl.IsNew = false;
					kcbKetquaCl.NguoiSua = globalVariables.UserName;
					kcbKetquaCl.NgaySua = new DateTime?(globalVariables.SysDate);
					kcbKetquaCl.IpMaysua = globalVariables.gv_strIPAddress;
					kcbKetquaCl.TenMaysua = globalVariables.gv_strComputerName;
					kcbKetquaCl.MarkOld();
				}
				else
				{
					kcbKetquaCl = new KcbKetquaCl();
					kcbKetquaCl.IsNew = true;
					kcbKetquaCl.NguoiTao = globalVariables.UserName;
					kcbKetquaCl.NgayTao = new DateTime?(globalVariables.SysDate);
					kcbKetquaCl.IpMaytao = globalVariables.gv_strIPAddress;
					kcbKetquaCl.TenMaytao = globalVariables.gv_strComputerName;
				}
				DmucDichvuclsChitiet dmucDichvuclsChitiet = ReadOnlyRecord<DmucDichvuclsChitiet>.FetchByID(keyValue3);
				if (dmucDichvuclsChitiet != null)
				{
					kcbKetquaCl.MaChidinh = Utility.GetValueFromGridColumn(this.grdChidinh, KcbChidinhcl.Columns.MaChidinh);
					kcbKetquaCl.MaBenhpham = Utility.GetValueFromGridColumn(this.grdChidinh, KcbChidinhcl.Columns.MaBenhpham);
					kcbKetquaCl.Barcode = Utility.GetValueFromGridColumn(this.grdChidinh, KcbChidinhcl.Columns.Barcode);
					kcbKetquaCl.IdBenhnhan = this.id_benhnhan;
					kcbKetquaCl.MaLuotkham = this.ma_luotkham;
					kcbKetquaCl.IdChidinh = (long)Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdKetqua, KcbChidinhclsChitiet.Columns.IdChidinh), -1);
					kcbKetquaCl.IdChitietchidinh = (long)Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdKetqua, KcbChidinhclsChitiet.Columns.IdChitietchidinh), -1);
					kcbKetquaCl.IdDichvu = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdKetqua, KcbChidinhclsChitiet.Columns.IdDichvu), -1);
					kcbKetquaCl.IdDichvuchitiet = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdKetqua, KcbChidinhclsChitiet.Columns.IdChitietdichvu), -1);
					kcbKetquaCl.Barcode = Utility.GetValueFromGridColumn(this.grdChidinh, KcbChidinhcl.Columns.Barcode);
					kcbKetquaCl.SttIn = dmucDichvuclsChitiet.SttHthi;
					kcbKetquaCl.BtNam = dmucDichvuclsChitiet.BinhthuongNam;
					kcbKetquaCl.BtNu = dmucDichvuclsChitiet.BinhthuongNu;
					kcbKetquaCl.KetQua = Utility.sDbnull(e.Value, "");
					if (kcbKetquaCl.TrangThai < 3)
					{
						kcbKetquaCl.TrangThai = new byte?(3);
					}
					if (this.chkSaveAndConfirm.Checked)
					{
						kcbKetquaCl.TrangThai = new byte?(4);
					}
					if (Utility.DoTrim(kcbKetquaCl.KetQua) == "")
					{
						kcbKetquaCl.TrangThai = new byte?(2);
					}
					kcbChidinhclsChitiet.KetQua = Utility.sDbnull(e.Value, "");
					if (kcbChidinhclsChitiet.TrangThai < 3)
					{
						kcbChidinhclsChitiet.TrangThai = new byte?(3);
					}
					if (this.chkSaveAndConfirm.Checked)
					{
						kcbChidinhclsChitiet.TrangThai = new byte?(4);
					}
					if (Utility.DoTrim(kcbChidinhclsChitiet.KetQua) == "")
					{
						kcbChidinhclsChitiet.TrangThai = new byte?(1);
					}
					if (kcbChidinhclsChitiet2 != null && kcbChidinhclsChitiet2.TrangThai < 3)
					{
						kcbChidinhclsChitiet2.TrangThai = new byte?(3);
					}
					if (kcbChidinhclsChitiet2 != null && this.chkSaveAndConfirm.Checked)
					{
						kcbChidinhclsChitiet2.TrangThai = new byte?(4);
					}
					if (kcbChidinhclsChitiet2 != null && Utility.DoTrim(Utility.sDbnull(e.Value, "")) == "")
					{
						kcbChidinhclsChitiet2.TrangThai = new byte?(1);
					}
					kcbKetquaCl.TenThongso = "";
					kcbKetquaCl.TenKq = "";
					kcbKetquaCl.LoaiKq = new int?(0);
					kcbKetquaCl.ChophepHienthi = new int?(1);
					kcbKetquaCl.ChophepIn = new int?(1);
					kcbKetquaCl.MotaThem = dmucDichvuclsChitiet.MotaThem;
					list.Add(kcbKetquaCl);
					list2.Add(kcbChidinhclsChitiet);
					if (kcbChidinhclsChitiet2 != null)
					{
						list2.Add(kcbChidinhclsChitiet2);
					}
					if (clsXN.UpdateResult(list, list2) != ActionResult.Success)
					{
						e.Cancel = true;
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x000F91C8 File Offset: 0x000F73C8
		private void grdChidinh_CurrentCellChanged(object sender, EventArgs e)
		{
			int rowIndex = this.grdChidinh.CurrentRow.RowIndex;
			if (this.currRowIdx == -1 || this.currRowIdx != rowIndex)
			{
				this.currRowIdx = rowIndex;
				this.id_dichvu = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdChidinh, VKcbChidinhcl.Columns.IdDichvu), 0);
				this.IdChitietdichvu = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdChidinh, VKcbChidinhcl.Columns.IdChitietdichvu), 0);
				this.co_chitiet = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdChidinh, VKcbChidinhcl.Columns.CoChitiet), 0);
				this.id_chidinh = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdChidinh, VKcbChidinhcl.Columns.IdChidinh), 0);
				this.ma_luotkham = Utility.GetValueFromGridColumn(this.grdChidinh, VKcbChidinhcl.Columns.MaLuotkham);
				this.MaChidinh = Utility.GetValueFromGridColumn(this.grdChidinh, VKcbChidinhcl.Columns.MaChidinh);
				this.MaBenhpham = Utility.GetValueFromGridColumn(this.grdChidinh, VKcbChidinhcl.Columns.MaBenhpham);
				this.HienthiNhapketqua(this.id_dichvu, this.co_chitiet);
			}
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x000F92E8 File Offset: 0x000F74E8
		private void HienthiNhapketqua(int id_dichvu, int co_chitiet)
		{
			try
			{
				DataTable dataSource = SPs.ClsTimkiemthongsoXNNhapketqua(this.ma_luotkham, this.MaChidinh, this.MaBenhpham, new int?(this.id_chidinh), new int?(co_chitiet), new int?(id_dichvu), new int?(this.IdChitietdichvu)).GetDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx_Basic(this.grdKetqua, dataSource, true, true, "1=1", DmucDichvuclsChitiet.Columns.SttHthi);
				Utility.focusCell(this.grdKetqua, KcbKetquaCl.Columns.KetQua);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x000F9384 File Offset: 0x000F7584
		private void txtMabenhpham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SearchData();
			}
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x000F93AC File Offset: 0x000F75AC
		private void txtMaluotkham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SearchData();
			}
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x000F93D4 File Offset: 0x000F75D4
		private void frm_nhapketquaXN_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F2 && this.grdKetqua.GetDataRows().Length > 0)
			{
				Utility.focusCell(this.grdKetqua, KcbKetquaCl.Columns.KetQua);
			}
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x000F9418 File Offset: 0x000F7618
		private void frm_nhapketquaXN_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x000F941B File Offset: 0x000F761B
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.SearchData();
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x000F9428 File Offset: 0x000F7628
		private void FillPatientData(DataRow dr)
		{
			if (dr == null)
			{
				this.txtKhoaDieuTri.Clear();
				this.txtBuong.Clear();
				this.txtGiuong.Clear();
				this.txtTrangthaiNgoaitru.Clear();
				this.txtTrangthaiNoitru.Clear();
				this.txtGioitinh.Clear();
				this.txtPatient_Name.Clear();
				this.txtDiaChi.Clear();
				this.txtSoBHYT.Clear();
				this.txtTuoi.Clear();
			}
			else
			{
				this.txtKhoaDieuTri.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenKhoanoitru]);
				this.txtBuong.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenBuong]);
				this.txtGiuong.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenGiuong]);
				this.txtTrangthaiNgoaitru.Text = ((Utility.sDbnull(dr[VKcbLuotkham.Columns.TrangthaiNgoaitru]) == "0") ? "Đang khám" : "Đã khám xong");
				this.txtTrangthaiNoitru.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenTrangthaiNoitru]);
				this.txtGioitinh.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.GioiTinh], "");
				this.txtPatient_Name.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenBenhnhan], "");
				this.txtDiaChi.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.DiaChi], "");
				this.txtNamSinh.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.NamSinh], "");
				this.txtSoBHYT.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.MatheBhyt], "");
				this.txtTuoi.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.Tuoi]);
			}
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x000F9628 File Offset: 0x000F7828
		private void SearchData()
		{
			try
			{
				this.ma_luotkham = "ALL";
				if (Utility.DoTrim(this.txtMaluotkham.Text) != "")
				{
					this.ma_luotkham = Utility.AutoFullPatientCode(this.txtMaluotkham.Text);
				}
				string text = "ALL";
				if (Utility.DoTrim(this.txtMabenhpham.Text) != "")
				{
					text = Utility.DoTrim(this.txtMabenhpham.Text);
				}
				if (this.ma_luotkham == "ALL" && text == "ALL")
				{
					Utility.ShowMsg("Bạn cần nhập ít nhất 1 trong 2 thông tin: Mã lượt khám hoặc mã bệnh phẩm");
				}
				else
				{
					if (this.ma_luotkham != "ALL")
					{
						this.txtMaluotkham.Text = this.ma_luotkham;
					}
					if (text != "ALL")
					{
						this.txtMabenhpham.Text = text;
					}
					DataTable dataTable = SPs.ClsTimkiemClsthuocXetnghiem(this.ma_luotkham, text).GetDataSet().Tables[0];
					Utility.SetDataSourceForDataGridEx_Basic(this.grdChidinh, dataTable, true, true, "1=1", VKcbChidinhcl.Columns.SttHthiDichvu + " desc");
					this.grdChidinh.MoveFirst();
					if (dataTable.Rows.Count > 0)
					{
						this.id_benhnhan = Utility.Int64Dbnull(dataTable.Rows[0][KcbLuotkham.Columns.IdBenhnhan], -1);
						this.ma_luotkham = Utility.sDbnull(dataTable.Rows[0][KcbLuotkham.Columns.MaLuotkham], "");
						DataTable dataTable2 = SPs.CommonLaythongtinbenhnhantheoIdMaluotkham(new long?(this.id_benhnhan), this.ma_luotkham).GetDataSet().Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							this.FillPatientData(dataTable2.Rows[0]);
						}
						else
						{
							this.FillPatientData(null);
						}
					}
				}
			}
			catch (Exception)
			{
				this.ma_luotkham = "";
			}
		}

		// Token: 0x04000D7D RID: 3453
		private string ma_luotkham = "";

		// Token: 0x04000D7E RID: 3454
		private long id_benhnhan = -1L;

		// Token: 0x04000D7F RID: 3455
		private string MaBenhpham = "";

		// Token: 0x04000D80 RID: 3456
		private string MaChidinh = "";

		// Token: 0x04000D81 RID: 3457
		private int IdChitietdichvu = -1;

		// Token: 0x04000D82 RID: 3458
		private int currRowIdx = -1;

		// Token: 0x04000D83 RID: 3459
		private int id_chidinh = -1;

		// Token: 0x04000D84 RID: 3460
		private int id_dichvu = -1;

		// Token: 0x04000D85 RID: 3461
		private int co_chitiet = -1;
	}
}
