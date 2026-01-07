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
	// Token: 0x020000A9 RID: 169
	public partial class frm_PhieuChuyenKho : Form
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000D91 RID: 3473 RVA: 0x001AE290 File Offset: 0x001AC490
		// (set) Token: 0x06000D92 RID: 3474 RVA: 0x001AE2A8 File Offset: 0x001AC4A8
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

		// Token: 0x06000D93 RID: 3475 RVA: 0x001AE2B4 File Offset: 0x001AC4B4
		public frm_PhieuChuyenKho(string kieuThuocVt)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			string[] array = kieuThuocVt.Split(new char[]
			{
				';'
			});
			this.KIEU_THUOC_VT = array[0];
			this.kieudangnhap = array[1];
			this.dtFromdate.Value = globalVariables.SysDate.AddMonths(-1);
			this.dtToDate.Value = globalVariables.SysDate;
			base.KeyDown += this.frm_PhieuChuyenKho_KeyDown;
			this.splitContainer1.SplitterMoved += this.splitContainer1_SplitterMoved;
			this.grdList.ApplyingFilter += this.grdList_ApplyingFilter;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
			this.ReadSliper();
			this.cmdCauhinh.Visible = globalVariables.IsAdmin;
			this.CauHinh();
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x001AE438 File Offset: 0x001AC638
		private void frm_PhieuChuyenKho_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06000D95 RID: 3477 RVA: 0x001AE514 File Offset: 0x001AC714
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

		// Token: 0x06000D96 RID: 3478 RVA: 0x001AE55C File Offset: 0x001AC75C
		private void WriteSlipterContaiter()
		{
			this.SplitterDistance = this.splitContainer1.SplitterDistance;
			File.WriteAllText(this.FileName, this.SplitterDistance.ToString());
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x001AE598 File Offset: 0x001AC798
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

		// Token: 0x06000D98 RID: 3480 RVA: 0x001AE5F0 File Offset: 0x001AC7F0
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.TIMKIEM_THONGTIN();
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x001AE5FC File Offset: 0x001AC7FC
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
			this.m_dtDataNhapKho = new THUOC_NHAPKHO().Laydanhsachphieunhapkho(this.chkByDate.Checked ? this.dtFromdate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", Utility.Int32Dbnull(this.txtTenthuoc.MyID, -1), -1, Utility.Int32Dbnull(this.txtKhoNhap.MyID, -1), Utility.Int32Dbnull(this.txtKhoXuat.MyID, -1), new int?(Utility.Int32Dbnull(this.txtNhanvien.MyID, -1)), -1, "-1", Utility.sDbnull(this.txtSoPhieu.Text), trangthai, 2, maKho, 2, this.KIEU_THUOC_VT);
			if (this.m_dtDataNhapKho.Rows.Count > 0)
			{
				DataRow[] source = this.m_dtDataNhapKho.Select("id_khonhap IN " + this._lstKhoNhap + " AND id_khoxuat IN " + this._lstKhoXuat);
				if (source.Any<DataRow>())
				{
					this.m_dtDataNhapKho = source.CopyToDataTable<DataRow>();
				}
			}
			Utility.SetDataSourceForDataGridEx_Basic(this.grdList, this.m_dtDataNhapKho, true, true, "1=1", "");
			if (!Utility.isValidGrid(this.grdList) && this.m_dtDataPhieuChiTiet != null)
			{
				this.m_dtDataPhieuChiTiet.Clear();
			}
			Utility.SetGridEXSortKey(this.grdList, TPhieuNhapxuatthuoc.Columns.IdPhieu, Janus.Windows.GridEX.SortOrder.Ascending);
			this.ModifyCommand();
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x001AE7F8 File Offset: 0x001AC9F8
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

		// Token: 0x06000D9B RID: 3483 RVA: 0x001AE8E7 File Offset: 0x001ACAE7
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x001AE8F4 File Offset: 0x001ACAF4
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromdate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x001AE928 File Offset: 0x001ACB28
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

		// Token: 0x06000D9E RID: 3486 RVA: 0x001AEA58 File Offset: 0x001ACC58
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
							Utility.ShowMsg("Bạn xóa thông tin phiếu chuyển kho thành công", "Thông báo", MessageBoxIcon.Asterisk);
							THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Xóa phiếu chuyển kho với số phiếu là :{0} - Từ kho {1} đến kho {2}", this.id_PhieuNhap, arg, arg2), action.Delete, "UI");
						}
					}
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x001AEBA0 File Offset: 0x001ACDA0
		private void frm_PhieuChuyenKho_Load(object sender, EventArgs e)
		{
			this.ten_kieuthuoc_vt = ((this.KIEU_THUOC_VT == "VT") ? "Vật tư" : "Thuốc");
			this.InitData();
			this.TIMKIEM_THONGTIN();
			this.ModifyCommand();
			this.cmdCauhinh.Visible = globalVariables.IsAdmin;
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x001AEBFC File Offset: 0x001ACDFC
		private void InitData()
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN();
				this.m_dtKhoNhap = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE_ALL();
			}
			else
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
				this.m_dtKhoNhap = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
				{
					"TATCA",
					"NGOAITRU",
					"NOITRU"
				});
			}
			foreach (object obj in this.m_dtKhoNhap.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this._lstKhoNhap = string.Concat(new object[]
				{
					this._lstKhoNhap,
					"'",
					dataRow["id_kho"],
					"',"
				});
			}
			this._lstKhoNhap = "(" + this._lstKhoNhap.Remove(this._lstKhoNhap.Length - 1) + ")";
			foreach (object obj2 in this.m_dtKhoXuat.Rows)
			{
				DataRow dataRow = (DataRow)obj2;
				this._lstKhoXuat = string.Concat(new object[]
				{
					this._lstKhoXuat,
					"'",
					dataRow["id_kho"],
					"',"
				});
			}
			this._lstKhoXuat = "(" + this._lstKhoXuat.Remove(this._lstKhoXuat.Length - 1) + ")";
			if (this.m_dtKhoXuat.Rows.Count > 1)
			{
				this.txtKhoXuat.Init(this.m_dtKhoXuat, new List<string>
				{
					TDmucKho.Columns.IdKho,
					TDmucKho.Columns.MaKho,
					TDmucKho.Columns.TenKho
				});
			}
			else
			{
				this.txtKhoXuat.Init(this.m_dtKhoXuat, new List<string>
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
			this.txtTenthuoc.Init(CommonLoadDuoc.LayThongTinThuoc(this.KIEU_THUOC_VT), new List<string>
			{
				DmucThuoc.Columns.IdThuoc,
				DmucThuoc.Columns.MaThuoc,
				DmucThuoc.Columns.TenThuoc
			});
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x001AEF4C File Offset: 0x001AD14C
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
						thuoc_phieuin_nhapxuat.InphieuXuatkho_2lien(num, "PHIẾU XUẤT", globalVariables.SysDate);
					}
					else
					{
						thuoc_phieuin_nhapxuat.InphieuXuatkho(num, "PHIẾU XUẤT", globalVariables.SysDate);
					}
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_INBIENBAN_GIAONHANHANG", "0", false) == "1")
					{
						thuoc_phieuin_nhapxuat.InBienBanGiaoHang(num, "BIÊN BẢN GIAO NHẬN HÀNG HÓA", globalVariables.SysDate);
					}
				}
			}
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x001AF038 File Offset: 0x001AD238
		private void cmdNhapKho_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdNhapKho.Enabled = false;
				Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", false);
				int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
				TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(keyValue);
				if (tphieuNhapxuatthuoc != null)
				{
					if (Utility.ByteDbnull(tphieuNhapxuatthuoc.TrangThai, 0) != 1)
					{
						if (Utility.sDbnull(tphieuNhapxuatthuoc.NguoiTao) != globalVariables.UserName && THU_VIEN_CHUNG.Laygiatrithamsohethong_off("THUOC_PHANQUYEN_USER", "1", false) == "1")
						{
							Utility.ShowMsg(string.Format("Phiếu số {0} được tạo bởi tài khoản {1}. \n Xin liên hệ với người dùng {1} để sửa hoặc xóa, nhập phiếu", tphieuNhapxuatthuoc.IdPhieu, tphieuNhapxuatthuoc.NguoiTao));
						}
						else
						{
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
							switch (new XuatThuoc().XacNhanPhieuXuatKho(tphieuNhapxuatthuoc, dateTime, ref text))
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

		// Token: 0x06000DA3 RID: 3491 RVA: 0x001AF350 File Offset: 0x001AD550
		private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x001AF354 File Offset: 0x001AD554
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

		// Token: 0x06000DA5 RID: 3493 RVA: 0x001AF3F8 File Offset: 0x001AD5F8
		private void cmdThemPhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				frm_themmoi_phieuchuyenkho frm_themmoi_phieuchuyenkho = new frm_themmoi_phieuchuyenkho();
				frm_themmoi_phieuchuyenkho.m_enAction = action.Insert;
				frm_themmoi_phieuchuyenkho.p_mDataPhieuNhapKho = this.m_dtDataNhapKho;
				frm_themmoi_phieuchuyenkho.grdList = this.grdList;
				frm_themmoi_phieuchuyenkho.KIEU_THUOC_VT = this.KIEU_THUOC_VT;
				frm_themmoi_phieuchuyenkho.txtIDPhieuNhapKho.Text = "-1";
				frm_themmoi_phieuchuyenkho.ShowDialog();
				if (frm_themmoi_phieuchuyenkho.b_Cancel)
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

		// Token: 0x06000DA6 RID: 3494 RVA: 0x001AF4C0 File Offset: 0x001AD6C0
		private void cmdUpdatePhieuNhap_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValid4UpdateDelete())
				{
					int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
					frm_themmoi_phieuchuyenkho frm_themmoi_phieuchuyenkho = new frm_themmoi_phieuchuyenkho();
					frm_themmoi_phieuchuyenkho.m_enAction = action.Update;
					frm_themmoi_phieuchuyenkho.KIEU_THUOC_VT = this.KIEU_THUOC_VT;
					frm_themmoi_phieuchuyenkho.grdList = this.grdList;
					frm_themmoi_phieuchuyenkho.p_mDataPhieuNhapKho = this.m_dtDataNhapKho;
					frm_themmoi_phieuchuyenkho.txtIDPhieuNhapKho.Text = Utility.sDbnull(num);
					frm_themmoi_phieuchuyenkho.ShowDialog();
					if (frm_themmoi_phieuchuyenkho.b_Cancel)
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

		// Token: 0x06000DA7 RID: 3495 RVA: 0x001AF5B8 File Offset: 0x001AD7B8
		private void txtSoPhieu_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x001AF5BC File Offset: 0x001AD7BC
		private void txtSoPhieu_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdSearch.PerformClick();
			}
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x001AF5EC File Offset: 0x001AD7EC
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

		// Token: 0x06000DAA RID: 3498 RVA: 0x001AF630 File Offset: 0x001AD830
		private void CauHinh()
		{
			this.cmdThemPhieuNhap.Visible = (this.cmdUpdatePhieuNhap.Visible = (this.cmdXoaPhieuNhap.Visible = Utility.Coquyen("thuoc_quyen_themsuaxoa_phieuvanchuyen")));
			this.cmdNhapKho.Visible = Utility.Coquyen("thuoc_quyen_capphat_phieuvanchuyen");
			this.cmdHuychuyenkho.Visible = Utility.Coquyen("thuoc_quyen_huy_phieuvanchuyen");
			if (this.kieudangnhap == "TATCA")
			{
				this.cmdinphieulinh.Visible = true;
				this.cmdInPhieuNhapKho.Visible = true;
			}
			if (this.kieudangnhap == "KHOA")
			{
				this.cmdinphieulinh.Visible = true;
				this.cmdInPhieuNhapKho.Visible = false;
			}
			if (this.kieudangnhap == "KHO")
			{
				this.cmdinphieulinh.Visible = false;
				this.cmdInPhieuNhapKho.Visible = true;
			}
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x001AF738 File Offset: 0x001AD938
		private void cmdHuychuyenkho_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdHuychuyenkho.Enabled = false;
				Utility.SetMsg(this.uiStatusBar2.Panels["MSG"], "", false);
				if (Utility.AcceptQuestion("Bạn có chắc chắn muốn hủy xác nhận phiếu chuyển kho đang chọn hay không?", "Thông báo", true))
				{
					int keyValue = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
					string arg = Utility.sDbnull(this.grdList.CurrentRow.Cells["ten_khoxuat"].Value, "");
					string arg2 = Utility.sDbnull(this.grdList.CurrentRow.Cells["ten_khonhap"].Value, "");
					TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(keyValue);
					if (tphieuNhapxuatthuoc != null)
					{
						if (Utility.ByteDbnull(tphieuNhapxuatthuoc.TrangThai, 0) != 0)
						{
							if (Utility.sDbnull(tphieuNhapxuatthuoc.NguoiXacnhan) != globalVariables.UserName && THU_VIEN_CHUNG.Laygiatrithamsohethong_off("THUOC_PHANQUYEN_USER", "1", false) == "1")
							{
								Utility.ShowMsg(string.Format("Phiếu số {0} được tạo bởi tài khoản {1}. \n Xin liên hệ với người dùng {1} để sửa hoặc xóa, nhập phiếu", tphieuNhapxuatthuoc.IdPhieu, tphieuNhapxuatthuoc.NguoiTao));
							}
							else
							{
								string str = "";
								switch (new XuatThuoc().HuyXacNhanPhieuXuatKho(tphieuNhapxuatthuoc, ref str))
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
									THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Xóa phiếu chuyển kho với số phiếu là :{0} - Từ kho {1} đến kho {2}", this.id_PhieuNhap, arg, arg2), action.Update, "UI");
									break;
								case ActionResult.NotEnoughDrugInStock:
									Utility.ShowMsg(this.ten_kieuthuoc_vt + " nhập từ phiếu này đã gần hết nên bạn không thể hủy xác nhận phiếu\n" + str, "Thông báo lỗi", MessageBoxIcon.Hand);
									break;
								}
							}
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

		// Token: 0x06000DAC RID: 3500 RVA: 0x001AFA64 File Offset: 0x001ADC64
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

		// Token: 0x06000DAD RID: 3501 RVA: 0x001AFAA8 File Offset: 0x001ADCA8
		private void cmdinphieulinh_Click(object sender, EventArgs e)
		{
			int num = Utility.Int32Dbnull(this.grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(num);
			if (tphieuNhapxuatthuoc != null)
			{
				byte? duTru = tphieuNhapxuatthuoc.DuTru;
				int? num2 = (duTru != null) ? new int?((int)duTru.GetValueOrDefault()) : null;
				if (num2 != null && Utility.Byte2Bool(tphieuNhapxuatthuoc.DuTru.Value))
				{
					thuoc_phieuin_nhapxuat.InphieuDutru(num, "PHIẾU DỰ TRÙ", globalVariables.SysDate);
				}
				else if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_INPHIEUXUATKHO_2LIEN", "0", false) == "1")
				{
					thuoc_phieuin_nhapxuat.Inphieulinhtaikhoa_2lien(num, "PHIẾU LĨNH TẠI KHOA", globalVariables.SysDate);
				}
				else
				{
					thuoc_phieuin_nhapxuat.Inphieulinhtaikhoa(num, "PHIẾU LĨNH TẠI KHOA", globalVariables.SysDate);
				}
			}
		}

		// Token: 0x0400174B RID: 5963
		private int Distance = 488;

		// Token: 0x0400174C RID: 5964
		private bool b_Hasloaded = false;

		// Token: 0x0400174D RID: 5965
		private DataTable m_dtDataNhapKho = new DataTable();

		// Token: 0x0400174E RID: 5966
		private DataTable m_dtDataPhieuChiTiet = new DataTable();

		// Token: 0x0400174F RID: 5967
		private int id_PhieuNhap;

		// Token: 0x04001750 RID: 5968
		private string FileName = string.Format("{0}/{1}", Application.StartupPath, string.Format("SplitterDistancefrm_PhieuChuyenKho.txt", new object[0]));

		// Token: 0x04001751 RID: 5969
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x04001752 RID: 5970
		public string kieudangnhap = "TATCA";

		// Token: 0x04001753 RID: 5971
		private string ten_kieuthuoc_vt = "Thuốc";

		// Token: 0x04001754 RID: 5972
		private DataTable m_dtKhoNhap;

		// Token: 0x04001755 RID: 5973
		private DataTable m_dtKhoXuat = new DataTable();

		// Token: 0x04001756 RID: 5974
		private string _lstKhoNhap = "";

		// Token: 0x04001757 RID: 5975
		private string _lstKhoXuat = "";
	}
}
