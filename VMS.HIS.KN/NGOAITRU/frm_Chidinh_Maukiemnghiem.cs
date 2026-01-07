using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.Common;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using MaskedTextBox;
using NLog;
using SubSonic;
using SubSonic.Sugar;
using VMS.HIS.KN.Classess;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.Properties;

namespace VMS.HIS.KN.NGOAITRU
{
	// Token: 0x02000008 RID: 8
	public partial class frm_Chidinh_Maukiemnghiem : Form
	{
		// Token: 0x06000065 RID: 101 RVA: 0x0000B5C8 File Offset: 0x000097C8
		public frm_Chidinh_Maukiemnghiem(string nhomchidinh, byte kieuChidinh)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
			this.nhomchidinh = nhomchidinh;
			this.kieu_chidinh = kieuChidinh;
			this.log = LogManager.GetCurrentClassLogger();
			this.dtRegDate.Value = (this.dtpNgaytraKQ.Value = globalVariables.SysDate);
			if (globalVariables.gv_UserAcceptDeleted)
			{
				this.FormatUserNhapChiDinh();
			}
			this.CauHinh();
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000B73C File Offset: 0x0000993C
		private void InitEvents()
		{
			base.Load += this.frm_Chidinh_Maukiemnghiem_Load;
			base.KeyDown += this.frm_Chidinh_Maukiemnghiem_KeyDown;
			base.FormClosing += this.frm_Chidinh_Maukiemnghiem_FormClosing;
			this.grdServiceDetail.CellValueChanged += this.grdServiceDetail_CellValueChanged;
			this.grdServiceDetail.KeyDown += this.grdServiceDetail_KeyDown;
			this.grdServiceDetail.KeyPress += this.grdServiceDetail_KeyPress;
			this.grdServiceDetail.SelectionChanged += this.grdServiceDetail_SelectionChanged;
			this.grdServiceDetail.UpdatingCell += this.grdServiceDetail_UpdatingCell;
			this.grdAssignDetail.CellUpdated += this.grdAssignDetail_CellUpdated;
			this.grdAssignDetail.CellValueChanged += this.grdAssignDetail_CellValueChanged;
			this.grdAssignDetail.ColumnHeaderClick += this.grdAssignDetail_ColumnHeaderClick;
			this.grdAssignDetail.FormattingRow += this.grdAssignDetail_FormattingRow;
			this.grdAssignDetail.UpdatingCell += this.grdAssignDetail_UpdatingCell;
			this.grdAssignDetail.KeyDown += this.grdAssignDetail_KeyDown;
			this.cmdCauHinh.Click += this.cmdCauHinh_Click;
			this.chkSaveAndPrint.CheckedChanged += this.chkSaveAndPrint_CheckedChanged;
			this.cmdExit.Click += this.cmdExit_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			this.cmdInPhieuCLS.Click += this.cmdInPhieuCLS_Click;
			this.cmdDelete.Click += this.cmdDelete_Click;
			this.mnuDelete.Click += this.mnuDelete_Click;
			this.txtMaukiemnghiem._OnEnterMe += this.txtMaukiemnghiem__OnEnterMe;
			this.txtTinhtrangmau._OnShowData += this.txtTinhtrangmau__OnShowData;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000B964 File Offset: 0x00009B64
		private void txtTinhtrangmau__OnShowData()
		{
			DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(this.txtTinhtrangmau.LOAI_DANHMUC);
			_DMUC_DCHUNG.ShowDialog();
			if (!_DMUC_DCHUNG.m_blnCancel)
			{
				string oldCode = this.txtTinhtrangmau.myCode;
				this.txtTinhtrangmau.Init();
				this.txtTinhtrangmau.SetCode(oldCode);
				this.txtTinhtrangmau.Focus();
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x0000B9C8 File Offset: 0x00009BC8
		private void txtMaukiemnghiem__OnEnterMe()
		{
			this.objMau = ReadOnlyRecord<DmucDichvuclsChitiet>.FetchByID(Utility.Int32Dbnull(this.txtMaukiemnghiem.MyID, -1));
			if (this.objMau != null)
			{
				this.objDichvu = ReadOnlyRecord<DmucDichvucl>.FetchByID(this.objMau.IdDichvu.ToString());
			}
			else
			{
				this.objDichvu = null;
			}
			if (this.objDichvu != null)
			{
				int songay = Utility.Int32Dbnull(this.objDichvu.SongayTraketqua, 7);
				if (songay <= 0)
				{
					songay = 7;
				}
				this.dtpNgaytraKQ.Value = globalVariables.SysDate.AddDays((double)songay);
			}
			if (Utility.Int16Dbnull(this.txtMaukiemnghiem.MyID, -1) > 0)
			{
				this.m_dtDanhsachDichvuCLS = this.CHIDINH_CANLAMSANG.MaukiemnghiemLaydanhsachdvukiemnghiem((int)Utility.Int16Dbnull(this.txtMaukiemnghiem.MyID, -1));
				if (!this.m_dtDanhsachDichvuCLS.Columns.Contains(KnChidinhChitiet.Columns.SoLuong))
				{
					this.m_dtDanhsachDichvuCLS.Columns.Add(KnChidinhChitiet.Columns.SoLuong, typeof(int));
				}
				if (!this.m_dtDanhsachDichvuCLS.Columns.Contains("ten_donvitinh"))
				{
					this.m_dtDanhsachDichvuCLS.Columns.Add("ten_donvitinh", typeof(string));
				}
				this.m_dtDanhsachDichvuCLS.AcceptChanges();
				Utility.SetDataSourceForDataGridEx(this.grdChitietDichvu, this.m_dtDanhsachDichvuCLS, false, true, "", "");
				GridEXColumn gridExColumnGroupIntOrder = this.grdChitietDichvu.RootTable.Columns["stt_hthi_dichvu"];
				GridEXColumn gridExColumnIntOrder = this.grdChitietDichvu.RootTable.Columns["stt_hthi_chitiet"];
				Utility.SetGridEXSortKey(this.grdChitietDichvu, gridExColumnGroupIntOrder, Janus.Windows.GridEX.SortOrder.Ascending);
				Utility.SetGridEXSortKey(this.grdChitietDichvu, gridExColumnIntOrder, Janus.Windows.GridEX.SortOrder.Ascending);
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000BBB4 File Offset: 0x00009DB4
		private void grdAssignDetail_KeyDown(object sender, KeyEventArgs e)
		{
			if ((e.Control && e.KeyCode == Keys.Delete) || e.KeyCode == Keys.Delete)
			{
				this.mnuDelete_Click(this.mnuDelete, new EventArgs());
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600006A RID: 106 RVA: 0x0000BBFC File Offset: 0x00009DFC
		// (set) Token: 0x0600006B RID: 107 RVA: 0x0000BC13 File Offset: 0x00009E13
		public int HosStatus { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600006C RID: 108 RVA: 0x0000BC1C File Offset: 0x00009E1C
		// (set) Token: 0x0600006D RID: 109 RVA: 0x0000BC33 File Offset: 0x00009E33
		public KcbDangkyKcb ObjRegExam { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600006E RID: 110 RVA: 0x0000BC3C File Offset: 0x00009E3C
		// (set) Token: 0x0600006F RID: 111 RVA: 0x0000BC53 File Offset: 0x00009E53
		public NoitruPhieudieutri objPhieudieutriNoitru { get; set; }

		// Token: 0x06000070 RID: 112 RVA: 0x0000BC5C File Offset: 0x00009E5C
		private void CauHinh()
		{
			if (PropertyLib._ThamKhamProperties != null)
			{
				this.chkSaveAndPrint.Checked = PropertyLib._MayInProperties.InCLSsaukhiluu;
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000BC90 File Offset: 0x00009E90
		private void frm_Chidinh_Maukiemnghiem_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (this.grdAssignDetail.RowCount > 0)
			{
				if (!this.isSaved)
				{
					if (this.m_dtChitietPhieuCLS.Select("NoSave=1").Length > 0)
					{
						if (Utility.AcceptQuestion("Bạn đã thêm mới một số chỉ định chi tiết mà chưa nhấn Ghi.\nBạn nhấn yes để hệ thống tự động lưu thông tin.\nNhấn No để hủy bỏ các chỉ định vừa thêm mới.", "Thông báo", true))
						{
							this.cmdSave.PerformClick();
						}
					}
				}
			}
			this.SaveCauHinh();
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000BD0C File Offset: 0x00009F0C
		private void SaveCauHinh()
		{
			if (PropertyLib._ThamKhamProperties != null)
			{
				PropertyLib._MayInProperties.InCLSsaukhiluu = this.chkSaveAndPrint.Checked;
				PropertyLib.SaveProperty(PropertyLib._ThamKhamProperties);
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000BD54 File Offset: 0x00009F54
		private void FormatUserNhapChiDinh()
		{
			try
			{
				GridEXColumn gridExColumn = this.grdAssignDetail.RootTable.Columns[KnChidinhChitiet.Columns.NguoiTao];
				GridEXColumn gridExColumnTarget = this.grdAssignDetail.RootTable.Columns[DmucDichvuclsChitiet.Columns.TenChitietdichvu];
				GridEXFormatCondition gridExFormatCondition = new GridEXFormatCondition(gridExColumn, ConditionOperator.NotEqual, globalVariables.UserName);
				gridExFormatCondition.FormatStyle.BackColor = Color.Red;
				gridExFormatCondition.TargetColumn = gridExColumnTarget;
				this.grdAssignDetail.RootTable.FormatConditions.Add(gridExFormatCondition);
			}
			catch (Exception exception)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(exception.ToString());
				}
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000BE0C File Offset: 0x0000A00C
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000BE18 File Offset: 0x0000A018
		private void frm_Chidinh_Maukiemnghiem_Load(object sender, EventArgs e)
		{
			try
			{
				this.LaydanhsachbacsiChidinh();
				this.BHYT_PTRAM_TRAITUYENNOITRU = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
				this.InitData();
				this.GetData();
				if (this.m_eAction == action.Update)
				{
					this.LoadNhomin();
				}
			}
			catch (Exception ex)
			{
				this.log.Trace(new LogMessageGenerator(ex.ToString));
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.v_AssignId = Utility.Int32Dbnull(this.txtAssign_ID.Text, -1);
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000BEF4 File Offset: 0x0000A0F4
		private void LaydanhsachbacsiChidinh()
		{
			try
			{
				DataTable data = THU_VIEN_CHUNG.LaydanhsachBacsi(-1, this.HosStatus);
				this.txtBacsi.Init(data, new List<string>
				{
					DmucNhanvien.Columns.IdNhanvien,
					DmucNhanvien.Columns.MaNhanvien,
					DmucNhanvien.Columns.TenNhanvien
				});
				if (globalVariables.gv_intIDNhanvien <= 0)
				{
					this.txtBacsi.SetId(-1);
				}
				else
				{
					this.txtBacsi.SetCode(globalVariables.UserName);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000BFAC File Offset: 0x0000A1AC
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValidDataXoaCLS())
				{
					long idchidinh = -1L;
					foreach (GridEXRow gridExRow in this.grdAssignDetail.GetCheckedRows())
					{
						long assignDetail = Utility.Int64Dbnull(gridExRow.Cells[KnChidinhChitiet.Columns.IdChidinhChitiet].Value, -1);
						idchidinh = Utility.Int64Dbnull(gridExRow.Cells[KnChidinhChitiet.Columns.IdChidinh].Value, -1);
						new Delete().From(KnChidinhChitiet.Schema).Where(KnChidinhChitiet.Columns.IdChidinhChitiet).IsEqualTo(assignDetail).Execute();
						gridExRow.Delete();
						this.grdAssignDetail.UpdateData();
						this.grdAssignDetail.Refresh();
						this.m_dtChitietPhieuCLS.AcceptChanges();
					}
					if (this.grdAssignDetail.GetDataRows().Length <= 0)
					{
						this.m_eAction = action.Insert;
						this.txtAssign_ID.Text = "(Tự sinh)";
						this.txtAssignCode.Text = THU_VIEN_CHUNG.SinhMaChidinhCLS();
						new Delete().From(KnChidinhXn.Schema).Where(KnChidinhXn.Columns.IdChidinh).IsEqualTo(idchidinh).Execute();
					}
					this.m_blnCancel = false;
					this.ModifyCommand();
					this.ModifyButtonCommand();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000C158 File Offset: 0x0000A358
		private bool IsValidDataXoaCLS()
		{
			bool result;
			if (this.grdAssignDetail.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải thực hiện chọn một bản ghi thực hiện xóa thông tin dịch vụ kiểm nghiệm", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdAssignDetail.Focus();
				result = false;
			}
			else
			{
				foreach (GridEXRow gridExRow in this.grdAssignDetail.GetCheckedRows())
				{
					int assignDetailId = Utility.Int32Dbnull(gridExRow.Cells[KnChidinhChitiet.Columns.IdChidinhChitiet].Value, -1);
					KnChidinhChitiet objchitiet = ReadOnlyRecord<KnChidinhChitiet>.FetchByID(assignDetailId);
					if (!globalVariables.IsAdmin)
					{
						if (objchitiet != null && objchitiet.NguoiTao != globalVariables.UserName)
						{
							Utility.ShowMsg("Trong các chỉ định bạn chọn xóa, có một số chỉ định được kê bởi nhân viên khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các chỉ định do chính bạn kê để thực hiện xóa");
							return false;
						}
					}
					if (objchitiet != null && Utility.ByteDbnull(objchitiet.TrangthaiThanhtoan, 0) > 0)
					{
						Utility.ShowMsg("Chỉ định bạn chọn đã được thanh toán nên bạn không thể xóa. Đề nghị kiểm tra lại");
						return false;
					}
					if (objchitiet != null && Utility.ByteDbnull(objchitiet.TrangThai, 0) >= 1)
					{
						Utility.ShowMsg("Chỉ định bạn chọn đã được chuyển làm kiểm nghiệm hoặc đã có kết quả nên không thể xóa. Đề nghị kiểm tra lại");
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000C2B4 File Offset: 0x0000A4B4
		private bool IsValidDataXoaCLS_Selected()
		{
			bool result;
			if (this.grdAssignDetail.RowCount <= 0 || this.grdAssignDetail.CurrentRow.RowType != RowType.Record)
			{
				Utility.ShowMsg("Bạn phải thực hiện chọn một bản ghi thực hiện xóa thông tin dịch vụ kiểm nghiệm", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdAssignDetail.Focus();
				result = false;
			}
			else
			{
				int AssignDetail_ID = Utility.Int32Dbnull(this.grdAssignDetail.CurrentRow.Cells[KnChidinhChitiet.Columns.IdChidinhChitiet].Value, -1);
				KnChidinhChitiet objchitiet = ReadOnlyRecord<KnChidinhChitiet>.FetchByID(AssignDetail_ID);
				if (!globalVariables.IsAdmin)
				{
					if (objchitiet != null && objchitiet.NguoiTao != globalVariables.UserName)
					{
						Utility.ShowMsg("Trong các chỉ định bạn chọn xóa, có một số chỉ định được kê bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các chỉ định do chính bạn kê để thực hiện xóa");
						return false;
					}
				}
				if (objchitiet != null && Utility.ByteDbnull(objchitiet.TrangthaiThanhtoan, 0) > 0)
				{
					Utility.ShowMsg("Chỉ định bạn chọn đã được thanh toán nên bạn không thể xóa. Đề nghị kiểm tra lại");
					result = false;
				}
				else if (objchitiet != null && Utility.ByteDbnull(objchitiet.TrangThai, 0) >= 1)
				{
					Utility.ShowMsg("Chỉ định bạn chọn đã được chuyển làm kiểm nghiệm hoặc đã có kết quả nên không thể xóa. Đề nghị kiểm tra lại");
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000C3EC File Offset: 0x0000A5EC
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.IsValidData())
			{
				this.isSaved = true;
				this.SetSaveStatus();
				this.PerformAction();
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000C41C File Offset: 0x0000A61C
		private bool IsValidData()
		{
			bool result;
			if (Utility.Int32Dbnull(this.txtBacsi.MyID, -1) <= 0)
			{
				Utility.SetMsg(this.uiStatusBar1.Panels["lblStatus"], "Bạn cần chọn người chỉ định trước khi thực hiện lưu mẫu kiểm nghiệm", true);
				this.txtBacsi.Focus();
				result = false;
			}
			else
			{
				if (this.objPhieudieutriNoitru != null)
				{
					if (this.dtRegDate.Value.Date > this.objPhieudieutriNoitru.NgayDieutri.Value.Date)
					{
						Utility.ShowMsg("Ngày kê đơn phải <= " + this.objPhieudieutriNoitru.NgayDieutri.Value.ToString("dd/MM/yyyy"));
						this.dtRegDate.Focus();
						return false;
					}
				}
				if (this.grdAssignDetail.RowCount <= 0)
				{
					Utility.ShowMsg("Hiện không có bản ghi nào thực hiện việc lưu lại thông tin", "Thông báo", MessageBoxIcon.Exclamation);
					this.cmdSave.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000C540 File Offset: 0x0000A740
		private void ModifyCommand()
		{
			try
			{
				this.cmdSave.Enabled = (this.grdAssignDetail.RowCount > 0);
				this.cmdDelete.Enabled = (this.grdAssignDetail.RowCount > 0);
				this.cmdInPhieuCLS.Enabled = (this.grdAssignDetail.RowCount > 0);
				this.ModifyButtonCommand();
			}
			catch (Exception ex)
			{
				this.log.Error<Exception>("Loi trong qua trinh trang thai cua nut {0}", ex);
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000C5D0 File Offset: 0x0000A7D0
		private void PerformAction()
		{
			try
			{
				Utility.EnableButton(this.cmdSave, false);
				switch (this.m_eAction)
				{
				case action.Insert:
					this.InsertDataCls();
					break;
				case action.Update:
					this.UpdateDataCLS();
					break;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.m_blnCancel = false;
				this.ModifyCommand();
				Utility.EnableButton(this.cmdSave, true);
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000C674 File Offset: 0x0000A874
		private void InsertDataCls()
		{
			KnChidinhXn objKnChidinhXns = this.TaoPhieuchidinh();
			this.actionResult = this.CHIDINH_CANLAMSANG.InsertDataChiDinhKn(objKnChidinhXns, this.objLuotkham, this.TaoChitietchidinh());
			ActionResult actionResult = this.actionResult;
			if (actionResult != ActionResult.Error)
			{
				if (actionResult == ActionResult.Success)
				{
					if (objKnChidinhXns != null)
					{
						this.txtAssign_ID.Text = Utility.sDbnull(objKnChidinhXns.IdChidinh);
						this.txtAssignCode.Text = Utility.sDbnull(objKnChidinhXns.MaChidinh);
					}
					this.m_eAction = action.Update;
					this.m_blnCancel = false;
					if (this.chkSaveAndPrint.Checked)
					{
						Utility.EnableButton(this.cmdSave, false);
						this.GetData();
						this.LoadNhomin();
						this.modifyRegions();
						Utility.EnableButton(this.cmdSave, true);
					}
					else
					{
						base.Close();
					}
				}
			}
			else
			{
				Utility.ShowMsg("Lỗi trong quá trình thêm mới thông tin", "Thông báo", MessageBoxIcon.Hand);
			}
			Utility.EnableButton(this.cmdSave, true);
			this.ModifyCommand();
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000C780 File Offset: 0x0000A980
		private void LoadNhomin()
		{
			if (!this.hasLoadPrintType)
			{
				this.hasLoadPrintType = true;
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000C7A4 File Offset: 0x0000A9A4
		private void modifyRegions()
		{
			this.pnlQuickSearch.Height = 0;
			this.pnlLeft.Width = 0;
			this.cmdSave.Visible = false;
			this.cmdDelete.Visible = false;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000C7DC File Offset: 0x0000A9DC
		private void UpdateDataCLS()
		{
			KnChidinhXn objKnChidinhXns = this.TaoPhieuchidinh();
			this.actionResult = this.CHIDINH_CANLAMSANG.UpdateDataChiDinhKiemNghiem(objKnChidinhXns, this.objLuotkham, this.TaoChitietchidinh());
			ActionResult actionResult = this.actionResult;
			if (actionResult != ActionResult.Error)
			{
				if (actionResult == ActionResult.Success)
				{
					this.m_blnCancel = false;
					if (this.chkSaveAndPrint.Checked)
					{
					}
					base.Close();
				}
			}
			else
			{
				Utility.ShowMsg("Lỗi trong quá trình sửa mới thông tin", "Thông báo", MessageBoxIcon.Hand);
			}
			Utility.EnableButton(this.cmdSave, true);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000C868 File Offset: 0x0000AA68
		private KnChidinhXn TaoPhieuchidinh()
		{
			KnChidinhXn objKnChidinhXns = ReadOnlyRecord<KnChidinhXn>.FetchByID(Utility.Int32Dbnull(this.txtAssign_ID.Text, -1));
			if (objKnChidinhXns != null)
			{
				objKnChidinhXns.IsNew = false;
				objKnChidinhXns.MarkOld();
			}
			else
			{
				objKnChidinhXns = new KnChidinhXn();
				objKnChidinhXns.IsNew = true;
			}
			objKnChidinhXns.TrangThai = new short?(0);
			objKnChidinhXns.TrangthaiThanhtoan = new short?(0);
			objKnChidinhXns.TinhtrangMau = Utility.sDbnull(this.txtTinhtrangmau.myCode);
			objKnChidinhXns.Barcode = Utility.sDbnull(this.txtAssignCode.Text);
			objKnChidinhXns.UuTien = new byte?(Utility.Bool2byte(this.chkUutien.Checked));
			objKnChidinhXns.LuongmauThetich = new decimal?(Utility.DecimaltoDbnull(this.txtThetichKhoiluong.Text, 0));
			objKnChidinhXns.MaBenhpham = "";
			objKnChidinhXns.MaChidinh = Utility.sDbnull(this.txtAssignCode.Text);
			objKnChidinhXns.MaDangky = this.objLuotkham.MaDangky;
			objKnChidinhXns.IdKhachhang = Utility.Int64Dbnull(this.objLuotkham.IdKhachhang, -1);
			objKnChidinhXns.NguoiTao = Utility.sDbnull(this.txtBacsi.MyCode, "ADMIN");
			objKnChidinhXns.NgayChidinh = this.dtRegDate.Value;
			objKnChidinhXns.NgayhenTrakq = new DateTime?(this.dtpNgaytraKQ.Value);
			if (this.m_eAction == action.Update)
			{
				objKnChidinhXns.NgaySua = new DateTime?(globalVariables.SysDate);
				objKnChidinhXns.NguoiSua = globalVariables.UserName;
				objKnChidinhXns.IpMaysua = globalVariables.gv_strIPAddress;
			}
			else
			{
				objKnChidinhXns.NgayTao = new DateTime?(globalVariables.SysDate);
				objKnChidinhXns.IpMaytao = globalVariables.gv_strIPAddress;
			}
			return objKnChidinhXns;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000CA44 File Offset: 0x0000AC44
		private KnChidinhChitiet[] TaoChitietchidinh()
		{
			int i = 0;
			foreach (GridEXRow gridExRow in this.grdAssignDetail.GetDataRows())
			{
				if (gridExRow.RowType == RowType.Record)
				{
					i++;
				}
			}
			int idx = 0;
			KnChidinhChitiet[] arrAssignDetail = new KnChidinhChitiet[i];
			foreach (GridEXRow gridExRow in this.grdAssignDetail.GetDataRows())
			{
				if (gridExRow.RowType == RowType.Record)
				{
					arrAssignDetail[idx] = new KnChidinhChitiet();
					if (Utility.Int64Dbnull(gridExRow.Cells[KnChidinhChitiet.Columns.IdChidinhChitiet].Value, -1) > 0L)
					{
						arrAssignDetail[idx].IsLoaded = true;
						arrAssignDetail[idx].IsNew = false;
						arrAssignDetail[idx].MarkOld();
						arrAssignDetail[idx].IdChidinhChitiet = Utility.Int64Dbnull(gridExRow.Cells[KnChidinhChitiet.Columns.IdChidinhChitiet].Value, -1);
					}
					else
					{
						arrAssignDetail[idx].IsNew = true;
					}
					arrAssignDetail[idx].IdChidinh = (long)Utility.Int32Dbnull(this.txtAssign_ID.Text, -1);
					arrAssignDetail[idx].IdDichvu = Utility.Int16Dbnull(gridExRow.Cells[KnChidinhChitiet.Columns.IdDichvu].Value, -1);
					arrAssignDetail[idx].IdChitietdichvu = (int)Utility.Int16Dbnull(gridExRow.Cells[KnChidinhChitiet.Columns.IdChitietdichvu].Value, -1);
					arrAssignDetail[idx].SoLuong = new decimal?(Utility.Int16Dbnull(gridExRow.Cells[KnChidinhChitiet.Columns.SoLuong].Value, 1));
					arrAssignDetail[idx].DonGia = new decimal?(Utility.DecimaltoDbnull(gridExRow.Cells[KnChidinhChitiet.Columns.DonGia].Value, 0));
					arrAssignDetail[idx].PhuThu = new decimal?(Utility.DecimaltoDbnull(gridExRow.Cells[KnChidinhChitiet.Columns.PhuThu].Value, 0));
					if (this.m_eAction == action.Insert)
					{
						arrAssignDetail[idx].TrangThai = new short?(0);
						arrAssignDetail[idx].IpMaytao = globalVariables.gv_strIPAddress;
						arrAssignDetail[idx].NguoiTao = globalVariables.UserName;
						arrAssignDetail[idx].NgayTao = new DateTime?(globalVariables.SysDate);
					}
					else
					{
						arrAssignDetail[idx].IpMaysua = globalVariables.gv_strIPAddress;
						arrAssignDetail[idx].NguoiSua = globalVariables.UserName;
						arrAssignDetail[idx].NgaySua = new DateTime?(globalVariables.SysDate);
					}
					arrAssignDetail[idx].TrangthaiThanhtoan = new byte?(Utility.ByteDbnull(gridExRow.Cells[KnChidinhChitiet.Columns.TrangthaiThanhtoan].Value, 0));
					arrAssignDetail[idx].MahoaMau = Utility.sDbnull(gridExRow.Cells["Mahoa_mau"].Value, "");
					arrAssignDetail[idx].ChitieuPhantich = Utility.sDbnull(gridExRow.Cells["chitieu_phantich"].Value, 0);
					idx++;
				}
			}
			return arrAssignDetail;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000CD89 File Offset: 0x0000AF89
		private void grdAssignDetail_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
			this.ModifyButtonCommand();
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000CD94 File Offset: 0x0000AF94
		private void frm_Chidinh_Maukiemnghiem_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
			else
			{
				if (e.KeyCode == Keys.F1)
				{
					Utility.ShowMsg(this.Help);
				}
				if (e.KeyCode == Keys.F4 || (e.Control && e.KeyCode == Keys.P))
				{
					this.cmdInPhieuCLS_Click(this.cmdInPhieuCLS, new EventArgs());
				}
				if (e.KeyCode == Keys.F11)
				{
					Utility.ShowMsg(base.ActiveControl.Name);
				}
				if (e.KeyCode == Keys.A && e.Control)
				{
					this.cmdAddDetail.PerformClick();
				}
				if (e.KeyCode == Keys.Escape)
				{
					this.cmdExit.PerformClick();
				}
				if (e.Control && e.KeyCode == Keys.S)
				{
					this.cmdSave.PerformClick();
				}
				if (e.KeyCode == Keys.F2)
				{
					this.txtMaukiemnghiem.Focus();
					this.txtMaukiemnghiem.SelectAll();
				}
				if ((e.Control && e.KeyCode == Keys.F3) || e.KeyCode == Keys.F3)
				{
				}
				if (e.KeyCode == Keys.D && e.Control)
				{
					this.cmdDelete.PerformClick();
				}
				if (e.Alt && e.KeyCode == Keys.M)
				{
					this.grdServiceDetail.Select();
				}
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000CF4E File Offset: 0x0000B14E
		private void cmdAddDetail_Click(object sender, EventArgs e)
		{
			this.ResetNewItem();
			this.AddDetail();
			this.UncheckItems();
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000CF68 File Offset: 0x0000B168
		private void ResetNewItem()
		{
			if (this.m_dtChitietPhieuCLS != null && this.m_dtChitietPhieuCLS.Columns.Contains("isnew"))
			{
				foreach (object obj in this.m_dtChitietPhieuCLS.Rows)
				{
					DataRow dr = (DataRow)obj;
					dr["isnew"] = 0;
				}
				this.m_dtChitietPhieuCLS.AcceptChanges();
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000D010 File Offset: 0x0000B210
		private void SetSaveStatus()
		{
			if (this.m_dtChitietPhieuCLS != null && this.m_dtChitietPhieuCLS.Columns.Contains("isnew"))
			{
				foreach (object obj in this.m_dtChitietPhieuCLS.Rows)
				{
					DataRow dr = (DataRow)obj;
					dr["NoSave"] = 0;
				}
				this.m_dtChitietPhieuCLS.AcceptChanges();
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000D0B8 File Offset: 0x0000B2B8
		private bool IsValidDetailData()
		{
			bool result;
			if (Utility.Int32Dbnull(this.txtMaukiemnghiem.MyID, -1) <= 0)
			{
				Utility.SetMsg(this.uiStatusBar1.Panels["lblStatus"], "Bạn cần chọn mẫu kiểm nghiệm", true);
				this.txtMaukiemnghiem.Focus();
				result = false;
			}
			else if (this.txtTinhtrangmau.myCode == "-1")
			{
				Utility.SetMsg(this.uiStatusBar1.Panels["lblStatus"], "Bạn cần chọn tình trạng mẫu", true);
				this.txtTinhtrangmau.Focus();
				result = false;
			}
			else if (Utility.DoTrim(this.txtThetichKhoiluong.Text) == "")
			{
				Utility.SetMsg(this.uiStatusBar1.Panels["lblStatus"], "Bạn cần nhập thể tích/khối lượng mẫu", true);
				this.txtThetichKhoiluong.Focus();
				result = false;
			}
			else
			{
				if (this.objDichvu != null)
				{
					if (Utility.Byte2Bool(this.objDichvu.TinhthetichTheochitieu))
					{
						if (Utility.Int32Dbnull(this.txtChitieuphantich.Text, 0) < Utility.Int32Dbnull(this.objMau.SoluongChitieu, 0))
						{
							Utility.SetMsg(this.uiStatusBar1.Panels["lblStatus"], "Số lượng chỉ tiêu phải >=" + Utility.sDbnull(this.objMau.SoluongChitieu, "0"), true);
							this.txtChitieuphantich.Focus();
							return false;
						}
					}
					else if (Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtThetichKhoiluong.Text, 0)) < Utility.Int32Dbnull(this.objDichvu.ThetichToithieu, 0))
					{
						Utility.SetMsg(this.uiStatusBar1.Panels["lblStatus"], "Thể tích/khối lượng mẫu cần >=" + Utility.sDbnull(this.objDichvu.ThetichToithieu, "0"), true);
						this.txtThetichKhoiluong.Focus();
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000D354 File Offset: 0x0000B554
		private void AddDetail()
		{
			try
			{
				if (this.IsValidDetailData())
				{
					foreach (GridEXRow row in this.grdChitietDichvu.GetDataRows())
					{
						if (Utility.Int32Dbnull(row.Cells["id_chitietdichvu"].Value, 0) == Utility.Int32Dbnull(this.txtChitieuphantich.MyID))
						{
							row.IsChecked = true;
						}
					}
					string errMsg = string.Empty;
					string errMsgTemp = string.Empty;
					this.isSaved = false;
					bool selectnew = false;
					GridEXRow[] arrCheckList = this.grdChitietDichvu.GetCheckedRows();
					GridEXRow[] array = arrCheckList;
					for (int i = 0; i < array.Length; i++)
					{
						GridEXRow gridExRow = array[i];
						int serviceDetailId = Utility.Int32Dbnull(gridExRow.Cells[KnChidinhChitiet.Columns.IdChitietdichvu].Value, -1);
						EnumerableRowCollection<DataRow> query = from DataRow loz in this.m_dtChitietPhieuCLS.AsEnumerable()
						where Utility.Int32Dbnull(loz[KnChidinhChitiet.Columns.IdChitietdichvu], -1) == serviceDetailId
						select loz;
						if (!query.Any<DataRow>())
						{
							DataRow newDr = this.m_dtChitietPhieuCLS.NewRow();
							newDr[KnChidinhChitiet.Columns.IdChidinhChitiet] = -1;
							newDr["stt_hthi_dichvu"] = Utility.Int32Dbnull(gridExRow.Cells["stt_hthi_dichvu"].Value, -1);
							newDr["stt_hthi_chitiet"] = Utility.Int32Dbnull(gridExRow.Cells["stt_hthi_chitiet"].Value, -1);
							newDr[KnChidinhChitiet.Columns.IdChidinh] = this.v_AssignId;
							newDr[KnChidinhChitiet.Columns.IdDichvu] = Utility.Int16Dbnull(gridExRow.Cells[DmucDichvuclsChitiet.Columns.IdDichvu].Value, -1);
							newDr[KnChidinhChitiet.Columns.IdChitietdichvu] = Utility.Int32Dbnull(gridExRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value, -1);
							newDr[KnChidinhChitiet.Columns.DonGia] = Utility.DecimaltoDbnull(gridExRow.Cells[KnChidinhChitiet.Columns.DonGia].Value, 0);
							newDr[DmucDichvuclsChitiet.Columns.TenChitietdichvu] = Utility.sDbnull(gridExRow.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value, "");
							newDr[KnChidinhChitiet.Columns.Donvi] = Utility.sDbnull(gridExRow.Cells["ten_donvitinh"].Value, "");
							newDr["IsNew"] = 1;
							newDr["NoSave"] = 1;
							newDr["IsLocked"] = 0;
							newDr["trang_thai"] = 0;
							newDr["trangthai_thanhtoan"] = 0;
							newDr[KnChidinhChitiet.Columns.SoLuong] = 1;
							newDr[KnChidinhChitiet.Columns.MaChidinh] = this.txtAssignCode.Text;
							newDr[KnChidinhChitiet.Columns.SoLuong] = Utility.Int32Dbnull(gridExRow.Cells[KnChidinhChitiet.Columns.SoLuong].Value, 1);
							newDr[DmucDichvucl.Columns.TenDichvu] = Utility.sDbnull(gridExRow.Cells[DmucDichvucl.Columns.TenDichvu].Value, "");
							newDr[KnChidinhChitiet.Columns.PhuThu] = Utility.DecimaltoDbnull(gridExRow.Cells[DmucDichvuclsChitiet.Columns.PhuthuDungtuyen].Value, 0);
							newDr["Mahoa_mau"] = this.txtMahoamau.Text;
							newDr[KnChidinhChitiet.Columns.NguoiTao] = globalVariables.UserName;
							newDr[KnChidinhChitiet.Columns.NgayTao] = globalVariables.SysDate;
							newDr[KnChidinhChitiet.Columns.ChitieuPhantich] = Utility.sDbnull(gridExRow.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value, "");
							this.m_dtChitietPhieuCLS.Rows.Add(newDr);
							if (!selectnew)
							{
								Utility.GonewRowJanus(this.grdAssignDetail, KnChidinhChitiet.Columns.IdChitietdichvu, Utility.sDbnull(newDr[KnChidinhChitiet.Columns.IdChitietdichvu], "0"));
								selectnew = true;
							}
						}
						else
						{
							Utility.GotoNewRowJanus(this.grdAssignDetail, "id_chitietdichvu", Utility.sDbnull(this.txtMaukiemnghiem.MyID, ""));
						}
					}
					this.m_dtChitietPhieuCLS.AcceptChanges();
					this.m_dtDanhsachDichvuCLS.AcceptChanges();
					this.ModifyButtonCommand();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000D884 File Offset: 0x0000BA84
		private void ModifyButtonCommand()
		{
			this.cmdDelete.Enabled = (this.grdAssignDetail.GetCheckedRows().Length > 0);
			this.cmdSave.Enabled = (this.grdAssignDetail.RowCount > 0);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000D8C0 File Offset: 0x0000BAC0
		private void UncheckItems()
		{
			if (this.grdChitietDichvu.RowCount > 0)
			{
				try
				{
					foreach (GridEXRow item in this.grdChitietDichvu.GetCheckedRows())
					{
						item.IsChecked = false;
					}
				}
				catch (Exception ex)
				{
					Utility.ShowMsg("Lỗi:" + ex.Message);
				}
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000D944 File Offset: 0x0000BB44
		private void grdServiceDetail_KeyDown(object sender, KeyEventArgs e)
		{
			if (this.grdServiceDetail.Focused)
			{
				if (e.KeyCode == Keys.Return)
				{
					this.cmdAddDetail.PerformClick();
					this.txtMaukiemnghiem.SelectAll();
					this.txtMaukiemnghiem.Focus();
				}
				else if (e.KeyCode == Keys.Space && Utility.sDbnull(this.grdServiceDetail.CurrentColumn.Key, "") != "colCHON")
				{
					this.grdServiceDetail.CurrentRow.IsChecked = !this.grdServiceDetail.CurrentRow.IsChecked;
					if (this.grdServiceDetail.CurrentRow.IsChecked)
					{
						this.AddOneRow_ServiceDetail();
					}
				}
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000DA20 File Offset: 0x0000BC20
		private void grdAssignDetail_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (e.Column.Key == KnChidinhChitiet.Columns.SoLuong)
				{
					if (!Numbers.IsNumber(e.Value.ToString()))
					{
						Utility.ShowMsg("Bạn phải số lượng phải là số", "Thông báo", MessageBoxIcon.Exclamation);
						e.Cancel = true;
					}
					int quanlity = Utility.Int32Dbnull(e.InitialValue, 1);
					int quanlitynew = Utility.Int32Dbnull(e.Value);
					if (quanlitynew <= 0)
					{
						Utility.ShowMsg("Bạn phải số lượng phải >=1", "Thông báo", MessageBoxIcon.Exclamation);
						e.Value = quanlity;
						e.Cancel = true;
					}
					GridEXRow _row = this.grdAssignDetail.CurrentRow;
					this.grdAssignDetail.UpdateData();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			this.ModifyButtonCommand();
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000DB24 File Offset: 0x0000BD24
		private void grdServiceDetail_SelectionChanged(object sender, EventArgs e)
		{
			if (this.m_blnAllowSelectionChanged)
			{
				if (Utility.isValidGrid(this.grdServiceDetail))
				{
					if (!this.grdServiceDetail.Focused && this.grdServiceDetail.CurrentColumn == null)
					{
						Utility.focusCell(this.grdServiceDetail, DmucDichvucl.Columns.TenDichvu);
					}
				}
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000DB88 File Offset: 0x0000BD88
		private void clearGrid(int i)
		{
			this.grdServiceDetail.MoveFirst();
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000DB98 File Offset: 0x0000BD98
		private void grdServiceDetail_KeyPress(object sender, KeyPressEventArgs e)
		{
			try
			{
				if (char.IsLetter(e.KeyChar))
				{
					this.neverFound = false;
					if (this.grdServiceDetail.CurrentRow == null)
					{
						this.grdServiceDetail.MoveFirst();
					}
					int oldIdex = this.grdServiceDetail.CurrentRow.Position;
					this.CurrentRowIndex = this.grdServiceDetail.CurrentRow.Position;
					bool hasFound = false;
					string _Keyvalue = e.KeyChar.ToString().ToUpper();
					if (this.CurrentRowIndex + 1 > this.grdServiceDetail.RowCount - 1)
					{
						this.grdServiceDetail.MoveFirst();
						this.grdServiceDetail.Focus();
						for (int i = 0; i <= oldIdex; i++)
						{
							object value = this.grdServiceDetail.CurrentRow.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value;
							if (value != null && value.ToString().TrimStart(new char[0]).TrimEnd(new char[0]).Substring(0, 1).ToUpper().TrimStart(new char[0]).TrimEnd(new char[0]) == _Keyvalue)
							{
								hasFound = true;
							}
							if (hasFound)
							{
								break;
							}
							if (!hasFound && i <= this.grdServiceDetail.RowCount - 1)
							{
								this.grdServiceDetail.MoveNext();
								this.grdServiceDetail.Focus();
							}
						}
					}
					else
					{
						for (int j = this.CurrentRowIndex + 1; j <= this.grdServiceDetail.RowCount - 1; j++)
						{
							this.grdServiceDetail.MoveNext();
							this.grdServiceDetail.Focus();
							object value = this.grdServiceDetail.CurrentRow.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value;
							if (value != null && value.ToString().TrimStart(new char[0]).TrimEnd(new char[0]).Substring(0, 1).ToUpper().TrimStart(new char[0]).TrimEnd(new char[0]) == _Keyvalue)
							{
								hasFound = true;
							}
							if (hasFound)
							{
								break;
							}
						}
						if (!hasFound && oldIdex > 0)
						{
							this.grdServiceDetail.MoveFirst();
							this.grdServiceDetail.Focus();
							for (int i = 0; i <= oldIdex; i++)
							{
								object value = this.grdServiceDetail.CurrentRow.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value;
								if (value != null && value.ToString().TrimStart(new char[0]).TrimEnd(new char[0]).Substring(0, 1).ToUpper().TrimStart(new char[0]).TrimEnd(new char[0]) == _Keyvalue)
								{
									hasFound = true;
								}
								if (hasFound)
								{
									break;
								}
								if (!hasFound && i <= this.grdServiceDetail.RowCount - 1)
								{
									this.grdServiceDetail.MoveNext();
									this.grdServiceDetail.Focus();
								}
							}
						}
					}
					if (!hasFound)
					{
						this.grdServiceDetail.MoveToRowIndex(oldIdex - 1);
					}
					this.CurrentRowIndex = this.grdServiceDetail.CurrentRow.Position;
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000DF80 File Offset: 0x0000C180
		private void grdAssignDetail_FormattingRow(object sender, RowLoadEventArgs e)
		{
			if (e.Row.RowType == RowType.TotalRow)
			{
				e.Row.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value = "Tổng cộng :";
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000DFC8 File Offset: 0x0000C1C8
		private void grdServiceDetail_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
			if (this.grdServiceDetail.CurrentRow.IsChecked)
			{
				this.AddOneRow_ServiceDetail();
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000E030 File Offset: 0x0000C230
		private void AddOneRow_ServiceDetail()
		{
			try
			{
				string errMsg = string.Empty;
				string errMsg_temp = string.Empty;
				GridEXRow gridExRow = this.grdServiceDetail.CurrentRow;
				this.ResetNewItem();
				int IdChitietdichvu = Utility.Int32Dbnull(gridExRow.Cells[KnChidinhChitiet.Columns.IdChitietdichvu].Value, -1);
				EnumerableRowCollection<DataRow> query = from DataRow loz in this.m_dtChitietPhieuCLS.AsEnumerable()
				where Utility.Int32Dbnull(loz[KnChidinhChitiet.Columns.IdChitietdichvu], -1) == IdChitietdichvu
				select loz;
				if (query.Count<DataRow>() <= 0)
				{
					DataRow newDr = this.m_dtChitietPhieuCLS.NewRow();
					newDr[KnChidinhChitiet.Columns.IdChidinhChitiet] = -1;
					newDr["stt_hthi_dichvu"] = Utility.Int32Dbnull(gridExRow.Cells["stt_hthi_dichvu"].Value, -1);
					newDr["stt_hthi_chitiet"] = Utility.Int32Dbnull(gridExRow.Cells["stt_hthi_chitiet"].Value, -1);
					newDr[KnChidinhChitiet.Columns.IdChidinh] = this.v_AssignId;
					newDr[KnChidinhChitiet.Columns.IdDichvu] = Utility.Int32Dbnull(gridExRow.Cells[DmucDichvuclsChitiet.Columns.IdDichvu].Value, -1);
					newDr[KnChidinhChitiet.Columns.IdChitietdichvu] = Utility.Int32Dbnull(gridExRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value, -1);
					newDr[KnChidinhChitiet.Columns.DonGia] = Utility.DecimaltoDbnull(gridExRow.Cells[KnChidinhChitiet.Columns.DonGia].Value, 0);
					newDr[DmucDichvuclsChitiet.Columns.TenChitietdichvu] = Utility.sDbnull(gridExRow.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value, "");
					newDr["IsNew"] = 1;
					newDr["IsLocked"] = 0;
					newDr["NoSave"] = 1;
					newDr[KnChidinhChitiet.Columns.SoLuong] = Utility.Int32Dbnull(gridExRow.Cells[KnChidinhChitiet.Columns.SoLuong].Value, 1);
					newDr[DmucDichvucl.Columns.TenDichvu] = Utility.sDbnull(gridExRow.Cells[DmucDichvucl.Columns.TenDichvu].Value, "");
					newDr[KnChidinhChitiet.Columns.PhuThu] = Utility.DecimaltoDbnull(gridExRow.Cells[KnChidinhChitiet.Columns.PhuThu].Value, 0);
					this.m_dtChitietPhieuCLS.Rows.Add(newDr);
					Utility.GonewRowJanus(this.grdAssignDetail, KnChidinhChitiet.Columns.IdChitietdichvu, Utility.sDbnull(newDr[KnChidinhChitiet.Columns.IdChitietdichvu], "0"));
					this.m_dtDanhsachDichvuCLS.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.ModifyButtonCommand();
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000E394 File Offset: 0x0000C594
		private void grdAssignDetail_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
			this.ModifyButtonCommand();
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000E39E File Offset: 0x0000C59E
		private void grdAssignDetail_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			this.ModifyButtonCommand();
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000E3A8 File Offset: 0x0000C5A8
		private void mnuDelete_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValidDataXoaCLS_Selected())
				{
					long AssignDetail = Utility.Int64Dbnull(this.grdAssignDetail.CurrentRow.Cells[KnChidinhChitiet.Columns.IdChidinhChitiet].Value, -1);
					this.CHIDINH_CANLAMSANG.XoaChiDinhCLSChitiet(AssignDetail);
					this.grdAssignDetail.CurrentRow.Delete();
					this.grdAssignDetail.UpdateData();
					this.grdAssignDetail.Refresh();
					this.m_dtChitietPhieuCLS.AcceptChanges();
					if (this.grdAssignDetail.GetDataRows().Length <= 0)
					{
						this.m_eAction = action.Insert;
						this.txtAssign_ID.Text = "(Tự sinh)";
						this.txtAssignCode.Text = THU_VIEN_CHUNG.SinhMaChidinhCLS();
					}
					this.m_blnCancel = false;
					this.ModifyCommand();
					this.ModifyButtonCommand();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000E4A4 File Offset: 0x0000C6A4
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
			frm_Properties frm = new frm_Properties(PropertyLib._HISCLSProperties);
			frm.ShowDialog();
			this.CauHinh();
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000E4CC File Offset: 0x0000C6CC
		private void chkSaveAndPrint_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				PropertyLib._MayInProperties.InCLSsaukhiluu = this.chkSaveAndPrint.Checked;
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lưu trạng thái-->" + ex.Message);
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000E52C File Offset: 0x0000C72C
		private void cmdInPhieuCLS_Click(object sender, EventArgs e)
		{
			try
			{
				int vAssignId = Utility.Int32Dbnull(this.grdAssignDetail.GetValue(KnChidinhChitiet.Columns.IdChidinh), -1);
				string vAssignCode = Utility.sDbnull(this.grdAssignDetail.GetValue(KnChidinhXn.Columns.MaChidinh), -1);
				KcbInphieu.InphieuDangkyKiemnghiem(vAssignId);
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000E59C File Offset: 0x0000C79C
		private void grdServiceDetail_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (e.Column.Key == KnChidinhChitiet.Columns.SoLuong)
				{
					if (!Numbers.IsNumber(e.Value.ToString()))
					{
						Utility.ShowMsg("Bạn phải số lượng phải là số", "Thông báo", MessageBoxIcon.Exclamation);
						e.Cancel = true;
					}
					int quanlity = Utility.Int32Dbnull(e.InitialValue, 1);
					int quanlitynew = Utility.Int32Dbnull(e.Value);
					if (quanlitynew <= 0)
					{
						Utility.ShowMsg("Bạn phải số lượng phải >=1", "Thông báo", MessageBoxIcon.Exclamation);
						e.Value = quanlity;
						e.Cancel = true;
					}
				}
			}
			catch (Exception exception)
			{
				Utility.ShowMsg("Lỗi:" + exception.Message);
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000E67C File Offset: 0x0000C87C
		private void GetData()
		{
			KnChidinhXn objKnChidinhXns = ReadOnlyRecord<KnChidinhXn>.FetchByID(Utility.Int32Dbnull(this.txtAssign_ID.Text, -1));
			if (objKnChidinhXns != null)
			{
				this.txtBacsi.Enabled = (this.dtRegDate.Enabled = (this.dtpNgaytraKQ.Enabled = globalVariables.IsAdmin));
				this.txtAssignCode.Text = objKnChidinhXns.MaChidinh;
				this.dtRegDate.Value = objKnChidinhXns.NgayChidinh;
				if (objKnChidinhXns.NgayhenTrakq != null)
				{
					this.dtpNgaytraKQ.Value = objKnChidinhXns.NgayhenTrakq.Value;
				}
				this.txtBacsi.SetCode(Utility.sDbnull(objKnChidinhXns.NguoiTao, ""));
			}
			else
			{
				this.txtAssignCode.Text = THU_VIEN_CHUNG.SinhMaChidinhKiemNghiem();
			}
			if (this.objLuotkham != null)
			{
				if (this.objBenhnhan != null)
				{
					this.Text = "Chỉ định dịch vụ kiểm nghiệm cho:" + this.objBenhnhan.TenKhachhang + ".";
				}
			}
			this.LayThongtinKiemnghiemChitietTheophieu();
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000E7AC File Offset: 0x0000C9AC
		private void LayThongtinKiemnghiemChitietTheophieu()
		{
			try
			{
				this.m_dtChitietPhieuCLS = SPs.KnLaythongtinChidinhclsTheoid(new int?(Utility.Int32Dbnull(this.txtAssign_ID.Text, -1))).GetDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grdAssignDetail, this.m_dtChitietPhieuCLS, false, true, "1=1", "stt_hthi_dichvu,stt_hthi_chitiet," + DmucDichvuclsChitiet.Columns.TenChitietdichvu);
				if (this.m_dtChitietPhieuCLS.Rows.Count > 0)
				{
					int idDichvu = (int)Utility.Int16Dbnull(this.m_dtChitietPhieuCLS.Rows[0]["id_dichvu"].ToString());
					decimal khoiluongmau = Utility.DecimaltoDbnull(this.m_dtChitietPhieuCLS.Rows[0]["thetichkhoiluong_mau"].ToString());
					string tinhtrangmau = Utility.sDbnull(this.m_dtChitietPhieuCLS.Rows[0]["Tinhtrang_mau"].ToString());
					this.txtThetichKhoiluong.Text = khoiluongmau.ToString("##.###");
					this.txtTinhtrangmau.SetCode(tinhtrangmau);
					if (idDichvu > 0)
					{
						this.txtMaukiemnghiem.SetId(idDichvu);
						this.txtMaukiemnghiem.Enabled = false;
					}
				}
				this.grdAssignDetail.MoveFirst();
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy dữ liệu CLS chi tiết\n" + ex.Message);
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000E950 File Offset: 0x0000CB50
		private void InitData()
		{
			try
			{
				this.txtTinhtrangmau.Init();
				this._mDanhsachmauchidinh = new Select().From(DmucDichvucl.Schema).Where(DmucDichvucl.Columns.LaDvuKiemnghiem).IsEqualTo(1).ExecuteDataSet().Tables[0];
				this.txtMaukiemnghiem.Init(this._mDanhsachmauchidinh, new List<string>
				{
					DmucDichvucl.Columns.IdDichvu,
					DmucDichvucl.Columns.MaDichvu,
					DmucDichvucl.Columns.TenDichvu
				});
			}
			catch (Exception exception)
			{
				Utility.ShowMsg("Lỗi trong quá trình load thông tin :" + exception);
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000EA0C File Offset: 0x0000CC0C
		private void txtMaukiemnghiem_TextChanged(object sender, EventArgs e)
		{
			if (Utility.Int16Dbnull(this.txtMaukiemnghiem.MyID, -1) > 0)
			{
				this.m_dtDanhsachDichvuCLS = this.CHIDINH_CANLAMSANG.MaukiemnghiemLaydanhsachdvukiemnghiem((int)Utility.Int16Dbnull(this.txtMaukiemnghiem.MyID, -1));
				if (!this.m_dtDanhsachDichvuCLS.Columns.Contains(KnChidinhChitiet.Columns.SoLuong))
				{
					this.m_dtDanhsachDichvuCLS.Columns.Add(KnChidinhChitiet.Columns.SoLuong, typeof(int));
				}
				if (!this.m_dtDanhsachDichvuCLS.Columns.Contains("ten_donvitinh"))
				{
					this.m_dtDanhsachDichvuCLS.Columns.Add("ten_donvitinh", typeof(string));
				}
				this.m_dtDanhsachDichvuCLS.AcceptChanges();
				Utility.SetDataSourceForDataGridEx(this.grdChitietDichvu, this.m_dtDanhsachDichvuCLS, false, true, "", "");
				GridEXColumn gridExColumnGroupIntOrder = this.grdChitietDichvu.RootTable.Columns["stt_hthi_dichvu"];
				GridEXColumn gridExColumnIntOrder = this.grdChitietDichvu.RootTable.Columns["stt_hthi_chitiet"];
				Utility.SetGridEXSortKey(this.grdChitietDichvu, gridExColumnGroupIntOrder, Janus.Windows.GridEX.SortOrder.Ascending);
				Utility.SetGridEXSortKey(this.grdChitietDichvu, gridExColumnIntOrder, Janus.Windows.GridEX.SortOrder.Ascending);
			}
		}

		// Token: 0x04000059 RID: 89
		private readonly Logger log;

		// Token: 0x0400005A RID: 90
		private int CurrentRowIndex = -1;

		// Token: 0x0400005B RID: 91
		public int Exam_ID = -1;

		// Token: 0x0400005C RID: 92
		private decimal BHYT_PTRAM_TRAITUYENNOITRU = 0m;

		// Token: 0x0400005D RID: 93
		private string Help = "";

		// Token: 0x0400005E RID: 94
		private KCB_CHIDINH_CANLAMSANG CHIDINH_CANLAMSANG = new KCB_CHIDINH_CANLAMSANG();

		// Token: 0x0400005F RID: 95
		private KCB_THAMKHAM __THAMKHAM = new KCB_THAMKHAM();

		// Token: 0x04000060 RID: 96
		private int ServiceDetail_Id;

		// Token: 0x04000061 RID: 97
		private bool m_blnAllowSelectionChanged = false;

		// Token: 0x04000062 RID: 98
		private ActionResult actionResult = ActionResult.Error;

		// Token: 0x04000063 RID: 99
		public bool m_blnCancel = true;

		// Token: 0x04000064 RID: 100
		private bool isSaved;

		// Token: 0x04000065 RID: 101
		private int lastIndex;

		// Token: 0x04000066 RID: 102
		private char lastKey;

		// Token: 0x04000067 RID: 103
		private DataTable m_dtChitietPhieuCLS = new DataTable();

		// Token: 0x04000068 RID: 104
		private DataTable m_dtReport = new DataTable();

		// Token: 0x04000069 RID: 105
		public DataTable m_dtDanhsachDichvuCLS = new DataTable();

		// Token: 0x0400006A RID: 106
		public action m_eAction = action.Insert;

		// Token: 0x0400006B RID: 107
		private bool neverFound = true;

		// Token: 0x0400006C RID: 108
		public KnDangkyXn objLuotkham;

		// Token: 0x0400006D RID: 109
		public KnDanhsachKhachhang objBenhnhan;

		// Token: 0x0400006E RID: 110
		public DataTable p_AssignInfo;

		// Token: 0x0400006F RID: 111
		private string rowFilter = "1=1";

		// Token: 0x04000070 RID: 112
		private string strQuestion = "";

		// Token: 0x04000071 RID: 113
		private string strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\SaveAndPrintConfigKedonthuoc.txt";

		// Token: 0x04000072 RID: 114
		private int v_AssignId = -1;

		// Token: 0x04000073 RID: 115
		private string nhomchidinh = "";

		// Token: 0x04000074 RID: 116
		private byte kieu_chidinh = 3;

		// Token: 0x04000075 RID: 117
		private DmucDichvuclsChitiet objMau = null;

		// Token: 0x04000076 RID: 118
		private DmucDichvucl objDichvu = null;

		// Token: 0x04000077 RID: 119
		private bool hasLoadPrintType = false;

		// Token: 0x04000078 RID: 120
		private DataTable _mDtqheCamchidinhClsChungphieu = new DataTable();

		// Token: 0x04000079 RID: 121
		private DataTable _mDanhsachmauchidinh = new DataTable();
	}
}
