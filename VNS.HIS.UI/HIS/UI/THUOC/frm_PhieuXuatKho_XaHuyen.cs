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
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UCs;
using VNS.HIS.UI.Baocao;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x02000090 RID: 144
	public partial class frm_PhieuXuatKho_XaHuyen : Form
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000A00 RID: 2560 RVA: 0x0014327C File Offset: 0x0014147C
		// (set) Token: 0x06000A01 RID: 2561 RVA: 0x00143294 File Offset: 0x00141494
		private int SplitterDistance
		{
			get
			{
				return this.Distance;
			}
			set
			{
				this.Distance = value;
			}
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x001432A0 File Offset: 0x001414A0
		public frm_PhieuXuatKho_XaHuyen(string kieuThuocVt)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			string[] array = kieuThuocVt.Split(new char[]
			{
				';'
			});
			List<string> list = new List<string>();
			foreach (string item in array)
			{
				list.Add(item);
			}
			this.KieuThuocVt = list[0];
			this.kieuban = list[1];
			this.dtFromdate.Value = globalVariables.SysDate.AddMonths(-1);
			this.dtToDate.Value = globalVariables.SysDate;
			base.KeyDown += this.frm_PhieuXuatKho_XaHuyen_KeyDown;
			this.splitContainer1.SplitterMoved += this.splitContainer1_SplitterMoved;
			this.grdList.ApplyingFilter += this.grdList_ApplyingFilter;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
			this.ReadSliper();
			this.CauHinh();
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00143438 File Offset: 0x00141638
		private void frm_PhieuXuatKho_XaHuyen_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.N && e.Control)
			{
				this.cmdThemPhieuNhap.PerformClick();
			}
			if (e.KeyCode == Keys.U && e.Control)
			{
				this.cmdUpdatePhieuNhap.PerformClick();
			}
			if (e.KeyCode == Keys.D && e.Control)
			{
				this.cmdXoaPhieuNhap.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdInPhieuNhapKho.PerformClick();
			}
			if (e.KeyCode == Keys.F3)
			{
				this.cmdSearch.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x00143514 File Offset: 0x00141714
		private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
		{
			if (this.b_Hasloaded)
			{
				this.SplitterDistance = this.splitContainer1.SplitterDistance;
				if (File.Exists(this.FileName))
				{
					this.WriteSlipterContaiter();
				}
			}
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x0014355C File Offset: 0x0014175C
		private void WriteSlipterContaiter()
		{
			this.SplitterDistance = this.splitContainer1.SplitterDistance;
			File.WriteAllText(this.FileName, this.SplitterDistance.ToString());
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x00143598 File Offset: 0x00141798
		private void ReadSliper()
		{
			if (File.Exists(this.FileName))
			{
				this.SplitterDistance = Utility.Int32Dbnull(File.ReadAllLines(this.FileName)[0]);
			}
			else
			{
				this.WriteSlipterContaiter();
			}
			this.splitContainer1.SplitterDistance = this.SplitterDistance;
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x001435F0 File Offset: 0x001417F0
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.TIMKIEM_THONGTIN();
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x001435FC File Offset: 0x001417FC
		private void TIMKIEM_THONGTIN()
		{
			int trangthai = -1;
			if (this.radDaNhap.Checked)
			{
				trangthai = 1;
			}
			if (this.radChuaNhapKho.Checked)
			{
				trangthai = 0;
			}
			if (this.radTatCa.Checked)
			{
				trangthai = -1;
			}
			string maKho = "-1";
			this.m_dtDataNhapKho = new THUOC_NHAPKHO().Laydanhsachphieunhapkho(this.chkByDate.Checked ? this.dtFromdate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", Utility.Int32Dbnull(this.txtTenthuoc.MyID, -1), -1, Utility.Int32Dbnull(this.txtKhoNhap.MyID, -1), Utility.Int32Dbnull(this.txtKhoxuat.MyID, -1), new int?(Utility.Int32Dbnull(this.txtNhanvien.MyID, -1)), -1, "-1", Utility.sDbnull(this.txtSoPhieu.Text), trangthai, 14, maKho, 0, this.KieuThuocVt);
			DataRow[] source = this.m_dtDataNhapKho.Select("so_chungtu_kemtheo = '" + this.kieuban + "' OR so_chungtu_kemtheo = '' ");
			if (source.Any<DataRow>())
			{
				this.m_dtDataNhapKho = source.CopyToDataTable<DataRow>();
			}
			Utility.SetDataSourceForDataGridEx_Basic(this.grdList, this.m_dtDataNhapKho, true, true, "1=1", "");
			if (!Utility.isValidGrid(this.grdList) && this.m_dtDataPhieuChiTiet != null)
			{
				this.m_dtDataPhieuChiTiet.Clear();
			}
			Utility.SetGridEXSortKey(this.grdList, TPhieuNhapxuatthuoc.Columns.IdPhieu, Janus.Windows.GridEX.SortOrder.Ascending);
			this.ModifyCommand();
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x001437D4 File Offset: 0x001419D4
		private void ModifyCommand()
		{
			bool flag = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.TrangThai), 0) == 0;
			this.cmdUpdatePhieuNhap.Enabled = (this.cmdXoaPhieuNhap.Enabled = (flag && Utility.isValidGrid(this.grdList)));
			this.cmdNhapKho.Enabled = (flag && Utility.isValidGrid(this.grdList));
			this.cmdHuychuyenkho.Enabled = (Utility.isValidGrid(this.grdList) && !this.cmdNhapKho.Enabled);
			this.cmdInPhieuNhapKho.Enabled = Utility.isValidGrid(this.grdList);
			if (!Utility.isValidGrid(this.grdList))
			{
				if (Utility.isValidDatatable(this.m_dtDataPhieuChiTiet, false))
				{
					this.m_dtDataPhieuChiTiet.Rows.Clear();
				}
			}
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x001438C3 File Offset: 0x00141AC3
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x001438D0 File Offset: 0x00141AD0
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromdate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x00143904 File Offset: 0x00141B04
		private bool IsValid4UpdateDelete()
		{
			Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", false);
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			SqlQuery sqlQuery = new Select().From(TPhieuNhapxuatthuoc.Schema).Where(TPhieuNhapxuatthuoc.Columns.TrangThai).IsEqualTo(1).And(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(num);
			bool result;
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Phiếu chuyển kho đã xác nhận, Bạn không thể sửa hoặc xóa thông tin", false);
				result = false;
			}
			else
			{
				TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(num);
				if (Utility.sDbnull(tphieuNhapxuatthuoc.NguoiTao) != globalVariables.UserName && THU_VIEN_CHUNG.Laygiatrithamsohethong_off("THUOC_PHANQUYEN_USER", "1", false) == "1")
				{
					Utility.ShowMsg(string.Format("Phiếu số {0} được tạo bởi tài khoản {1}. \n Xin liên hệ với người dùng {1} để sửa hoặc xóa, nhập phiếu", tphieuNhapxuatthuoc.IdPhieu, tphieuNhapxuatthuoc.NguoiTao));
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x00143A34 File Offset: 0x00141C34
		private void cmdXoaPhieuNhap_Click(object sender, EventArgs e)
		{
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			string arg = Utility.sDbnull(this.grdList.CurrentRow.Cells["ten_khoxuat"].Value, "");
			string arg2 = Utility.sDbnull(this.grdList.CurrentRow.Cells["ten_khonhap"].Value, "");
			if (this.IsValid4UpdateDelete())
			{
				if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn xóa thông tin phiếu chuyển kho với mã phiếu {0} hay không?", num), "Thông báo", true))
				{
					ActionResult actionResult = new THUOC_NHAPKHO().XoaPhieuNhapKho(num);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							this.grdList.CurrentRow.Delete();
							this.grdList.UpdateData();
							this.m_dtDataNhapKho.AcceptChanges();
							THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Xóa phiếu chuyển kho tuyến huyện với số phiếu là :{0} - Từ kho {1} đến kho {2}", this.id_PhieuNhap, arg, arg2), action.Delete, "UI");
							Utility.ShowMsg("Bạn xóa thông tin phiếu chuyển kho thành công", "Thông báo", MessageBoxIcon.Asterisk);
						}
					}
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x00143B7C File Offset: 0x00141D7C
		private void frm_PhieuXuatKho_XaHuyen_Load(object sender, EventArgs e)
		{
			this.ten_kieuthuoc_vt = ((this.KieuThuocVt == "VT") ? "Vật tư" : "Thuốc");
			this.InitData();
			this.TIMKIEM_THONGTIN();
			this.ModifyCommand();
			this.cmdCauhinh.Visible = globalVariables.IsAdmin;
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x00143BD8 File Offset: 0x00141DD8
		private void InitData()
		{
			if (this.KieuThuocVt == "THUOC")
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOXUATTHUOC_XAHUYEN();
				this.m_dtKhoNhap = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_XAHUYEN();
			}
			else
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOXUATTHUOC_XAHUYEN();
				this.m_dtKhoNhap = CommonLoadDuoc.LAYTHONGTIN_KHOVT_XAHUYEN();
			}
			if (this.m_dtKhoXuat.Rows.Count > 1)
			{
				this.txtKhoxuat.Init(this.m_dtKhoXuat, new List<string>
				{
					TDmucKho.Columns.IdKho,
					TDmucKho.Columns.MaKho,
					TDmucKho.Columns.TenKho
				});
			}
			else
			{
				this.txtKhoxuat.Init(this.m_dtKhoXuat, new List<string>
				{
					TDmucKho.Columns.IdKho,
					TDmucKho.Columns.MaKho,
					TDmucKho.Columns.TenKho
				});
			}
			this.txtKhoNhap.Init(this.m_dtKhoNhap, new List<string>
			{
				TDmucKho.Columns.IdKho,
				TDmucKho.Columns.MaKho,
				TDmucKho.Columns.TenKho
			});
			this.txtNhanvien.Init(CommonLoadDuoc.LAYTHONGTIN_NHANVIEN());
			this.txtTenthuoc.Init(CommonLoadDuoc.LayThongTinThuoc(this.KieuThuocVt), new List<string>
			{
				DmucThuoc.Columns.IdThuoc,
				DmucThuoc.Columns.MaThuoc,
				DmucThuoc.Columns.TenThuoc
			});
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x00143D5C File Offset: 0x00141F5C
		private void cmdInPhieuNhapKho_Click(object sender, EventArgs e)
		{
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(num);
			if (tphieuNhapxuatthuoc != null)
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
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x00143E44 File Offset: 0x00142044
		private void cmdNhapKho_Click(object sender, EventArgs e)
		{
			Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", false);
			int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(keyValue);
			if (tphieuNhapxuatthuoc != null)
			{
				if (Utility.ByteDbnull(tphieuNhapxuatthuoc.TrangThai, 0) == 1)
				{
					return;
				}
				if (Utility.sDbnull(tphieuNhapxuatthuoc.NguoiTao) != globalVariables.UserName && THU_VIEN_CHUNG.Laygiatrithamsohethong_off("THUOC_PHANQUYEN_USER", "1", false) == "1")
				{
					Utility.ShowMsg(string.Format("Phiếu số {0} được tạo bởi tài khoản {1}. \n Xin liên hệ với người dùng {1} để sửa hoặc xóa, nhập phiếu", tphieuNhapxuatthuoc.IdPhieu, tphieuNhapxuatthuoc.NguoiTao));
					return;
				}
				string text = "";
				DateTime dateTime = globalVariables.SysDate;
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_HIENTHI_NGAYXACNHAN", "0", false) == "1")
				{
					frm_ChonngayXacnhan frm_ChonngayXacnhan = new frm_ChonngayXacnhan();
					frm_ChonngayXacnhan.pdt_InputDate = tphieuNhapxuatthuoc.NgayHoadon;
					frm_ChonngayXacnhan.ShowDialog();
					if (frm_ChonngayXacnhan.b_Cancel)
					{
						return;
					}
					dateTime = frm_ChonngayXacnhan.pdt_InputDate;
				}
				switch (new XuatThuocAo().XacNhanPhieuXuatKho(tphieuNhapxuatthuoc, dateTime, ref text))
				{
				case ActionResult.Exceed:
					Utility.ShowMsg("Không có " + this.ten_kieuthuoc_vt + " trong kho xuất nên không thể xác nhận phiếu xuất\n" + text, "Thông báo lỗi", MessageBoxIcon.Exclamation);
					break;
				case ActionResult.Success:
					Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Xác nhận phiếu chuyển kho thành công", false);
					this.grdList.CurrentRow.BeginEdit();
					this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 1;
					this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayXacnhan].Value = dateTime;
					this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NguoiXacnhan].Value = globalVariables.UserName;
					this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 1;
					this.grdList.CurrentRow.EndEdit();
					break;
				case ActionResult.NotEnoughDrugInStock:
					Utility.ShowMsg(this.ten_kieuthuoc_vt + " trong kho xuất không còn đủ số lượng nên không thể xác nhận phiếu xuất\n" + text, "Thông báo lỗi", MessageBoxIcon.Exclamation);
					break;
				}
			}
			this.ModifyCommand();
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x00144100 File Offset: 0x00142300
		private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x00144104 File Offset: 0x00142304
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			if (this.grdList.CurrentRow != null && this.grdList.CurrentRow.RowType == RowType.Record)
			{
				int value = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
				this.m_dtDataPhieuChiTiet = new THUOC_NHAPKHO().LaythongtinChitietPhieunhapKho(new int?(value));
				Utility.SetDataSourceForDataGridEx(this.grdPhieuNhapChiTiet, this.m_dtDataPhieuChiTiet, false, true, "1=1", "");
			}
			else
			{
				this.grdPhieuNhapChiTiet.DataSource = null;
			}
			this.ModifyCommand();
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x001441A8 File Offset: 0x001423A8
		private void cmdThemPhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				frm_themmoi_PhieuXuatKho_XaHuyen frm_themmoi_PhieuXuatKho_XaHuyen = new frm_themmoi_PhieuXuatKho_XaHuyen(this.kieuban);
				frm_themmoi_PhieuXuatKho_XaHuyen.m_enAction = action.Insert;
				frm_themmoi_PhieuXuatKho_XaHuyen.p_mDataPhieuNhapKho = this.m_dtDataNhapKho;
				frm_themmoi_PhieuXuatKho_XaHuyen.grdList = this.grdList;
				frm_themmoi_PhieuXuatKho_XaHuyen.KIEU_THUOC_VT = this.KieuThuocVt;
				frm_themmoi_PhieuXuatKho_XaHuyen.txtIDPhieuNhapKho.Text = "-1";
				frm_themmoi_PhieuXuatKho_XaHuyen.ShowDialog();
				if (frm_themmoi_PhieuXuatKho_XaHuyen.b_Cancel)
				{
					this.grdList_SelectionChanged(this.grdList, new EventArgs());
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x00144274 File Offset: 0x00142474
		private void cmdUpdatePhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValid4UpdateDelete())
				{
					int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
					frm_themmoi_PhieuXuatKho_XaHuyen frm_themmoi_PhieuXuatKho_XaHuyen = new frm_themmoi_PhieuXuatKho_XaHuyen(this.kieuban);
					frm_themmoi_PhieuXuatKho_XaHuyen.m_enAction = action.Update;
					frm_themmoi_PhieuXuatKho_XaHuyen.KIEU_THUOC_VT = this.KieuThuocVt;
					frm_themmoi_PhieuXuatKho_XaHuyen.grdList = this.grdList;
					frm_themmoi_PhieuXuatKho_XaHuyen.p_mDataPhieuNhapKho = this.m_dtDataNhapKho;
					frm_themmoi_PhieuXuatKho_XaHuyen.txtIDPhieuNhapKho.Text = Utility.sDbnull(num);
					frm_themmoi_PhieuXuatKho_XaHuyen.ShowDialog();
					if (frm_themmoi_PhieuXuatKho_XaHuyen.b_Cancel)
					{
						this.grdList_SelectionChanged(this.grdList, new EventArgs());
					}
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x00144374 File Offset: 0x00142574
		private void txtSoPhieu_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x00144378 File Offset: 0x00142578
		private void txtSoPhieu_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdSearch.PerformClick();
			}
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x001443A8 File Offset: 0x001425A8
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			try
			{
				frm_Properties frm_Properties = new frm_Properties(PropertyLib._ChuyenkhoProperties);
				frm_Properties.ShowDialog();
				this.CauHinh();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x001443EC File Offset: 0x001425EC
		private void CauHinh()
		{
			this.cmdThemPhieuNhap.Visible = PropertyLib._ChuyenkhoProperties.QuyenThemPhieu;
			this.cmdUpdatePhieuNhap.Visible = PropertyLib._ChuyenkhoProperties.QuyenSuaPhieu;
			this.cmdXoaPhieuNhap.Visible = PropertyLib._ChuyenkhoProperties.QuyenXoaPhieu;
			this.cmdNhapKho.Visible = PropertyLib._ChuyenkhoProperties.QuyenXacNhanPhieu;
			this.cmdHuychuyenkho.Visible = PropertyLib._ChuyenkhoProperties.QuyenHuyXacNhanPhieu;
			this.cmdInPhieuNhapKho.Visible = PropertyLib._ChuyenkhoProperties.QuyenInphieu;
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x00144480 File Offset: 0x00142680
		private void cmdHuychuyenkho_Click(object sender, EventArgs e)
		{
			Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", false);
			if (Utility.AcceptQuestion("Bạn có chắc chắn muốn hủy xác nhận phiếu chuyển kho đang chọn hay không?", "Thông báo", true))
			{
				int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
				string arg = Utility.sDbnull(this.grdList.CurrentRow.Cells["ten_khoxuat"].Value, "");
				string arg2 = Utility.sDbnull(this.grdList.CurrentRow.Cells["ten_khonhap"].Value, "");
				TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(keyValue);
				if (tphieuNhapxuatthuoc != null)
				{
					if (Utility.ByteDbnull(tphieuNhapxuatthuoc.TrangThai, 0) == 0)
					{
						return;
					}
					if (Utility.sDbnull(tphieuNhapxuatthuoc.NguoiXacnhan) != globalVariables.UserName && THU_VIEN_CHUNG.Laygiatrithamsohethong_off("THUOC_PHANQUYEN_USER", "1", false) == "1")
					{
						Utility.ShowMsg(string.Format("Phiếu số {0} được tạo bởi tài khoản {1}. \n Xin liên hệ với người dùng {1} để sửa hoặc xóa, nhập phiếu", tphieuNhapxuatthuoc.IdPhieu, tphieuNhapxuatthuoc.NguoiTao));
						return;
					}
					string str = "";
					switch (new XuatThuocAo().HuyXacNhanPhieuXuatKho(tphieuNhapxuatthuoc, ref str))
					{
					case ActionResult.Exceed:
						Utility.ShowMsg(this.ten_kieuthuoc_vt + " nhập từ phiếu này đã được sử dụng hết nên bạn không thể hủy xác nhận phiếu\n" + str, "Thông báo lỗi", MessageBoxIcon.Hand);
						break;
					case ActionResult.Success:
						Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "Bạn thực hiện hủy xác nhận phiếu chuyển kho thành công", false);
						this.grdList.CurrentRow.BeginEdit();
						this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 0;
						this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayXacnhan].Value = DBNull.Value;
						this.grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NguoiXacnhan].Value = DBNull.Value;
						this.grdList.CurrentRow.EndEdit();
						THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Hủy chuyển kho tuyến huyện với số phiếu là :{0} - Từ kho {1} đến kho {2}", this.id_PhieuNhap, arg, arg2), action.Update, "UI");
						break;
					case ActionResult.NotEnoughDrugInStock:
						Utility.ShowMsg(this.ten_kieuthuoc_vt + " nhập từ phiếu này đã gần hết nên bạn không thể hủy xác nhận phiếu\n" + str, "Thông báo lỗi", MessageBoxIcon.Hand);
						break;
					}
				}
			}
			this.ModifyCommand();
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x00144750 File Offset: 0x00142950
		private void cmdCauhinh_Click(object sender, EventArgs e)
		{
			try
			{
				frm_Properties frm_Properties = new frm_Properties(PropertyLib._ChuyenkhoProperties);
				frm_Properties.ShowDialog();
				this.CauHinh();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x04001231 RID: 4657
		private int Distance = 488;

		// Token: 0x04001232 RID: 4658
		private bool b_Hasloaded = false;

		// Token: 0x04001233 RID: 4659
		private DataTable m_dtDataNhapKho = new DataTable();

		// Token: 0x04001234 RID: 4660
		private DataTable m_dtDataPhieuChiTiet = new DataTable();

		// Token: 0x04001235 RID: 4661
		private int id_PhieuNhap;

		// Token: 0x04001236 RID: 4662
		private string FileName = string.Format("{0}/{1}", Application.StartupPath, string.Format("SplitterDistancefrm_PhieuXuatKho_XaHuyen.txt", new object[0]));

		// Token: 0x04001237 RID: 4663
		public string KieuThuocVt = "THUOC";

		// Token: 0x04001238 RID: 4664
		public string kieuban = "DV";

		// Token: 0x04001239 RID: 4665
		private string ten_kieuthuoc_vt = "Thuốc";

		// Token: 0x0400123A RID: 4666
		private DataTable m_dtKhoNhap;

		// Token: 0x0400123B RID: 4667
		private DataTable m_dtKhoXuat = new DataTable();
	}
}
