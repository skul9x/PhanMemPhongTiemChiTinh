using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.Common;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using NLog;
using SubSonic;
using SubSonic.Sugar;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.Classess;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000F2 RID: 242
	public partial class frm_KCB_CHIDINH_CLS : Form
	{
		// Token: 0x06001751 RID: 5969 RVA: 0x002DDA9C File Offset: 0x002DBC9C
		public frm_KCB_CHIDINH_CLS(string nhomchidinh, byte kieu_chidinh)
		{
			this.log = LogManager.GetLogger("CHIDINH_CLS_LOGS");
			this.log.Trace("Begin......................................................................................");
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.log.Trace("Initialized.");
			this.InitEvents();
			this.nhomchidinh = nhomchidinh;
			this.kieu_chidinh = kieu_chidinh;
			this.txtFilterName.Focus();
			this.dtRegDate.Value = (this.dtpNgayhentraKQ.Value = globalVariables.SysDate);
			this.dtRegDate.ReadOnly = (THU_VIEN_CHUNG.Laygiatrithamsohethong("THAMKHAM_CHOPHEPCHINHSUA_NGAYCHIDINH", "TRUE", false) != "TRUE");
			this.txtidchandoan.Visible = globalVariables.IsAdmin;
			this.txtidkham.Visible = globalVariables.IsAdmin;
			if (globalVariables.gv_UserAcceptDeleted)
			{
				this.FormatUserNhapChiDinh();
			}
			this.CauHinh();
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x002DDC80 File Offset: 0x002DBE80
		private void InitEvents()
		{
			base.Load += this.frm_KCB_CHIDINH_CLS_Load;
			base.KeyDown += this.frm_KCB_CHIDINH_CLS_KeyDown;
			base.FormClosing += this.frm_KCB_CHIDINH_CLS_FormClosing;
			this.grdServiceDetail.CellValueChanged += this.grdServiceDetail_CellValueChanged;
			this.grdServiceDetail.Enter += this.grdServiceDetail_Enter;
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
			this.cboDichVu.SelectedIndexChanged += this.cboDichVu_SelectedIndexChanged;
			this.txtFilterName.KeyDown += this.txtFilterName_KeyDown;
			this.txtFilterName.TextChanged += this.txtFilterName_TextChanged;
			this.cmdAddDetail.Click += this.cmdAddDetail_Click;
			this.cmdCauHinh.Click += this.cmdCauHinh_Click;
			this.chkChiDinhNhanh.CheckedChanged += this.chkChiDinhNhanh_CheckedChanged;
			this.chkSaveAndPrint.CheckedChanged += this.chkSaveAndPrint_CheckedChanged;
			this.cmdExit.Click += this.cmdExit_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			this.cmdInPhieuCLS.Click += this.cmdInPhieuCLS_Click;
			this.cmdDelete.Click += this.cmdDelete_Click;
			this.mnuDelete.Click += this.mnuDelete_Click;
			this.cmdTaonhom.Click += this.cmdTaonhom_Click;
			this.cmdAccept.Click += this.cmdAccept_Click;
			this.txtNhomDichvuCLS._OnEnterMe += this.txtNhomDichvuCLS__OnEnterMe;
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x002DDF50 File Offset: 0x002DC150
		private void txtNhomDichvuCLS__OnEnterMe()
		{
			this.txtFilterName.Clear();
			if (PropertyLib._HISCLSProperties.InsertAfterSelectGroup)
			{
				this.AddDetailbySelectedGroup();
			}
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x002DDF84 File Offset: 0x002DC184
		private void AddDetailbySelectedGroup()
		{
			if (Utility.Int32Dbnull(this.txtNhomDichvuCLS.MyID, -1) > 0)
			{
				DataTable dataTable = this.CHIDINH_CANLAMSANG.DmucLaychitietCLSTheonhomchidinhCls(Utility.Int32Dbnull(this.txtNhomDichvuCLS.MyID, -1));
				this.uncheckItems();
				foreach (GridEXRow gridEXRow in this.grdServiceDetail.GetDataRows())
				{
					if (dataTable.Select(DmucNhomcanlamsangChitiet.Columns.IdChitietdichvu + "=" + Utility.sDbnull(gridEXRow.Cells[DmucNhomcanlamsangChitiet.Columns.IdChitietdichvu].Value, "-1")).Length > 0)
					{
						gridEXRow.IsChecked = true;
					}
				}
				this.cmdAddDetail_Click(this.cmdAddDetail, new EventArgs());
			}
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x002DE064 File Offset: 0x002DC264
		private void cmdAccept_Click(object sender, EventArgs e)
		{
			this.AddDetailbySelectedGroup();
			this.txtNhomDichvuCLS.SelectAll();
			this.txtNhomDichvuCLS.Focus();
		}

		// Token: 0x06001756 RID: 5974 RVA: 0x002DE088 File Offset: 0x002DC288
		private void cmdTaonhom_Click(object sender, EventArgs e)
		{
			frm_quanlynhomchidinh_cls frm_quanlynhomchidinh_cls = new frm_quanlynhomchidinh_cls(this.nhomchidinh);
			frm_quanlynhomchidinh_cls.ShowDialog();
			this.txtNhomDichvuCLS.Init(new Select().From(DmucNhomcanlamsang.Schema).Where(DmucNhomcanlamsang.Columns.NguoiTao).IsEqualTo(globalVariables.UserName).Or(DmucNhomcanlamsang.Columns.NguoiTao).IsEqualTo("ADMIN").ExecuteDataSet().Tables[0], new List<string>
			{
				DmucNhomcanlamsang.Columns.Id,
				DmucNhomcanlamsang.Columns.MaNhom,
				DmucNhomcanlamsang.Columns.TenNhom
			});
		}

		// Token: 0x06001757 RID: 5975 RVA: 0x002DE128 File Offset: 0x002DC328
		private void grdAssignDetail_KeyDown(object sender, KeyEventArgs e)
		{
			if ((e.Control && e.KeyCode == Keys.Delete) || e.KeyCode == Keys.Delete)
			{
				this.mnuDelete_Click(this.mnuDelete, new EventArgs());
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06001758 RID: 5976 RVA: 0x002DE170 File Offset: 0x002DC370
		// (set) Token: 0x06001759 RID: 5977 RVA: 0x002DE187 File Offset: 0x002DC387
		public int HosStatus { get; set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600175A RID: 5978 RVA: 0x002DE190 File Offset: 0x002DC390
		// (set) Token: 0x0600175B RID: 5979 RVA: 0x002DE1A7 File Offset: 0x002DC3A7
		public KcbDangkyKcb ObjRegExam { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600175C RID: 5980 RVA: 0x002DE1B0 File Offset: 0x002DC3B0
		// (set) Token: 0x0600175D RID: 5981 RVA: 0x002DE1C7 File Offset: 0x002DC3C7
		public NoitruPhieudieutri objPhieudieutriNoitru { get; set; }

		// Token: 0x0600175E RID: 5982 RVA: 0x002DE1D0 File Offset: 0x002DC3D0
		private void CauHinh()
		{
			if (PropertyLib._ThamKhamProperties != null)
			{
				this.chkChiDinhNhanh.Checked = PropertyLib._ThamKhamProperties.Chidinhnhanh;
				this.chkSaveAndPrint.Checked = PropertyLib._MayInProperties.InCLSsaukhiluu;
			}
		}

		// Token: 0x0600175F RID: 5983 RVA: 0x002DE218 File Offset: 0x002DC418
		private void frm_KCB_CHIDINH_CLS_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (this.grdAssignDetail.RowCount > 0)
			{
				if (!this.isSaved)
				{
					if (this.m_dtChitietPhieuCLS.Select("NoSave=1").Length > 0)
					{
						if (Utility.AcceptQuestion("Bạn đã thêm mới một số chỉ định chi tiết mà chưa nhấn Ghi.\nBạn nhấn yes để hệ thống tự động lưu thông tin.\nNhấn No để hủy bỏ các chỉ định vừa thêm mới.", "Thông báo", true))
						{
							if (!this.SaveData())
							{
								e.Cancel = true;
							}
						}
					}
				}
			}
			this.log.Trace("End......................................................................................");
			this.SaveCauHinh();
		}

		// Token: 0x06001760 RID: 5984 RVA: 0x002DE2AC File Offset: 0x002DC4AC
		private void SaveCauHinh()
		{
			if (PropertyLib._ThamKhamProperties != null)
			{
				PropertyLib._MayInProperties.InCLSsaukhiluu = this.chkSaveAndPrint.Checked;
				PropertyLib._ThamKhamProperties.Chidinhnhanh = this.chkChiDinhNhanh.Checked;
				PropertyLib.SaveProperty(PropertyLib._ThamKhamProperties);
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
		}

		// Token: 0x06001761 RID: 5985 RVA: 0x002DE30C File Offset: 0x002DC50C
		private void FormatUserNhapChiDinh()
		{
			try
			{
				GridEXColumn column = this.grdAssignDetail.RootTable.Columns[KcbChidinhclsChitiet.Columns.NguoiTao];
				GridEXColumn targetColumn = this.grdAssignDetail.RootTable.Columns[DmucDichvuclsChitiet.Columns.TenChitietdichvu];
				GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition(column, ConditionOperator.NotEqual, globalVariables.UserName);
				gridEXFormatCondition.FormatStyle.BackColor = Color.Red;
				gridEXFormatCondition.TargetColumn = targetColumn;
				this.grdAssignDetail.RootTable.FormatConditions.Add(gridEXFormatCondition);
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x06001762 RID: 5986 RVA: 0x002DE3C4 File Offset: 0x002DC5C4
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x002DE3D0 File Offset: 0x002DC5D0
		private void frm_KCB_CHIDINH_CLS_Load(object sender, EventArgs e)
		{
			try
			{
				this.log.Trace("StartLoading...");
				this.txtChanDoan.Init();
				this.LaydanhsachbacsiChidinh();
				this.BHYT_PTRAM_TRAITUYENNOITRU = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
				DataTable dataTable = new Select().From(DmucDichvucl.Schema).ExecuteDataSet().Tables[0];
				DataBinding.BindDataCombobox(this.cboDichVu, dataTable, DmucDichvucl.Columns.IdDichvu, DmucDichvucl.Columns.TenDichvu, "Lọc thông tin theo loại dịch vụ", false);
				string filterExpression = string.Concat(new string[]
				{
					" ",
					DmucNhomcanlamsang.Columns.NguoiTao,
					" IN ('ADMIN', '",
					globalVariables.UserName,
					"')"
				});
				if (globalVariables.gv_dtNhomDichVuCLS.Rows.Count > 0)
				{
					this.txtNhomDichvuCLS.Init(globalVariables.gv_dtNhomDichVuCLS.Select(filterExpression).CopyToDataTable<DataRow>(), new List<string>
					{
						DmucNhomcanlamsang.Columns.Id,
						DmucNhomcanlamsang.Columns.MaNhom,
						DmucNhomcanlamsang.Columns.TenNhom
					});
				}
				this.log.Trace("StartLoading1...");
				this.InitData();
				this.log.Trace("StartLoading2...");
				this.GetData();
				this.log.Trace("StartLoading3...");
				if (this.m_eAction == action.Update)
				{
					this.LoadNhomin();
				}
				this.log.Trace("StartLoading4...");
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.log.Trace("Loaded");
				this.v_AssignId = Utility.Int32Dbnull(this.txtAssign_ID.Text, -1);
				this.txtFilterName.Focus();
				if (this.objLuotkham.KieuKham != "MAU")
				{
					this.lblngayhentraKQ.Visible = (this.dtpNgayhentraKQ.Visible = false);
				}
				else
				{
					this.lblngayhentraKQ.Visible = (this.dtpNgayhentraKQ.Visible = true);
				}
			}
		}

		// Token: 0x06001764 RID: 5988 RVA: 0x002DE66C File Offset: 0x002DC86C
		private void LaydanhsachbacsiChidinh()
		{
			try
			{
				this.txtBacsi.Init(globalVariables.gv_dtDmucNhanvien, new List<string>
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
					this.txtBacsi.SetId(globalVariables.gv_intIDNhanvien);
				}
				this.txtBacsi.Enabled = globalVariables.IsAdmin;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001765 RID: 5989 RVA: 0x002DE734 File Offset: 0x002DC934
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValidDataXoaCls())
				{
					string text = "";
					foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
					{
						long num = (long)Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
						string arg = Utility.sDbnull(gridEXRow.Cells[KcbChidinhcl.Columns.MaChidinh].Value);
						if (num > 0L)
						{
							this.CHIDINH_CANLAMSANG.XoaChiDinhCLSChitiet(num);
							text = text + num + ",";
						}
						THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Xóa phiếu chỉ định  {0} của bệnh nhân có mã lần khám: {1} và mã bệnh nhân là: {2}", arg, this.objLuotkham.MaLuotkham, this.objLuotkham.IdBenhnhan), action.Delete, "UI");
					}
					DataRow[] array = null;
					if (text.Length > 0)
					{
						text = text.Substring(0, text.Length - 1);
						array = this.m_dtChitietPhieuCLS.Select(KcbChidinhclsChitiet.Columns.IdChitietchidinh + " IN (" + text + ")");
					}
					if (array != null && array.Length > 0)
					{
						foreach (DataRow dataRow in array)
						{
							dataRow.Delete();
						}
						this.m_dtChitietPhieuCLS.AcceptChanges();
					}
					else
					{
						foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
						{
							gridEXRow.Delete();
						}
						this.m_dtChitietPhieuCLS.AcceptChanges();
					}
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
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001766 RID: 5990 RVA: 0x002DE9B0 File Offset: 0x002DCBB0
		private bool IsValidDataXoaCls()
		{
			bool result;
			if (this.grdAssignDetail.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải thực hiện chọn một bản ghi thực hiện xóa thông tin dịch vụ cận lâm sàng", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdAssignDetail.Focus();
				result = false;
			}
			else
			{
				if (!globalVariables.IsAdmin)
				{
					foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
					{
						int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
						int num2 = this.m_dtChitietPhieuCLS.Select(string.Concat(new object[]
						{
							KcbChidinhclsChitiet.Columns.IdChitietchidinh,
							" = ",
							num,
							" And ",
							KcbChidinhclsChitiet.Columns.NguoiTao,
							" <> '",
							globalVariables.UserName,
							"'"
						})).Count<DataRow>();
						if (num2 > 0)
						{
							Utility.ShowMsg("Trong các chỉ định bạn chọn xóa, có một số chỉ định được kê bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các chỉ định do chính bạn kê để thực hiện xóa");
							return false;
						}
					}
				}
				foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
				{
					int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
					int num2 = this.m_dtChitietPhieuCLS.Select(string.Concat(new object[]
					{
						KcbChidinhclsChitiet.Columns.IdChitietchidinh,
						" = ",
						num,
						" And ",
						KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan,
						" = 1"
					})).Count<DataRow>();
					if (num2 > 0)
					{
						Utility.ShowMsg("Chỉ định bạn chọn đã được thanh toán nên bạn không thể xóa. Đề nghị kiểm tra lại");
						return false;
					}
				}
				foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
				{
					int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
					int num2 = this.m_dtChitietPhieuCLS.Select(string.Concat(new object[]
					{
						KcbChidinhclsChitiet.Columns.IdChitietchidinh,
						" = ",
						num,
						" And ",
						KcbChidinhclsChitiet.Columns.TrangThai,
						" >= 1"
					})).Count<DataRow>();
					if (num2 > 0)
					{
						Utility.ShowMsg("Chỉ định bạn chọn đã được chuyển làm cận lâm sàng hoặc đã có kết quả nên không thể xóa. Đề nghị kiểm tra lại");
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06001767 RID: 5991 RVA: 0x002DEC88 File Offset: 0x002DCE88
		private bool IsValidDataXoaCLS_Selected()
		{
			bool result;
			if (this.grdAssignDetail.RowCount <= 0 || this.grdAssignDetail.CurrentRow.RowType != RowType.Record)
			{
				Utility.ShowMsg("Bạn phải thực hiện chọn một bản ghi thực hiện xóa thông tin dịch vụ cận lâm sàng", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdAssignDetail.Focus();
				result = false;
			}
			else
			{
				int num;
				if (!globalVariables.IsAdmin)
				{
					num = Utility.Int32Dbnull(this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
					int num2 = this.m_dtChitietPhieuCLS.Select(string.Concat(new object[]
					{
						KcbChidinhclsChitiet.Columns.IdChitietchidinh,
						" = ",
						num,
						" And ",
						KcbChidinhclsChitiet.Columns.NguoiTao,
						" <> '",
						globalVariables.UserName,
						"'"
					})).Count<DataRow>();
					if (num2 > 0)
					{
						Utility.ShowMsg("Trong các chỉ định bạn chọn xóa, có một số chỉ định được kê bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các chỉ định do chính bạn kê để thực hiện xóa");
						return false;
					}
				}
				num = Utility.Int32Dbnull(this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
				int num3 = this.m_dtChitietPhieuCLS.Select(string.Concat(new object[]
				{
					KcbChidinhclsChitiet.Columns.IdChitietchidinh,
					" = ",
					num,
					" And ",
					KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan,
					" = 1"
				})).Count<DataRow>();
				if (num3 > 0)
				{
					Utility.ShowMsg("Chỉ định bạn chọn đã được thanh toán nên bạn không thể xóa. Đề nghị kiểm tra lại");
					result = false;
				}
				else
				{
					num = Utility.Int32Dbnull(this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
					int num4 = this.m_dtChitietPhieuCLS.Select(string.Concat(new object[]
					{
						KcbChidinhclsChitiet.Columns.IdChitietchidinh,
						" = ",
						num,
						" And ",
						KcbChidinhclsChitiet.Columns.TrangThai,
						" >= 1"
					})).Count<DataRow>();
					if (num4 > 0)
					{
						Utility.ShowMsg("Chỉ định bạn chọn đã được chuyển làm cận lâm sàng hoặc đã có kết quả nên không thể xóa. Đề nghị kiểm tra lại");
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x002DEF00 File Offset: 0x002DD100
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdSave.Enabled = false;
				this.SaveData();
				if (PropertyLib._HISCLSProperties.ThoatSauKhiLuu || !this.m_blnCancel)
				{
					base.Dispose();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.cmdSave.Enabled = true;
				GC.Collect();
			}
		}

		// Token: 0x06001769 RID: 5993 RVA: 0x002DEF9C File Offset: 0x002DD19C
		private bool KiemTraTamUng()
		{
			bool result;
			if (this.objLuotkham.MaDoituongKcb == "BHYT")
			{
				result = true;
			}
			else if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THAMKHAM_SUDUNG_CANHBAOTAMUNG", "1", true) == "0")
			{
				result = true;
			}
			else
			{
				decimal num = noitru_TamungHoanung.LaySoTienTamUng(this.objLuotkham.MaLuotkham, Utility.Int64Dbnull(this.objLuotkham.IdBenhnhan), 0);
				decimal d = 0m;
				foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetDataRows())
				{
					if (Utility.Int64Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1) < 0L)
					{
						d += Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.BnhanChitra].Value, 0);
					}
				}
				decimal d2 = this.CHIDINH_CANLAMSANG.LayTongSoTienChuaThanhToan(this.objLuotkham.MaLuotkham, this.objLuotkham.IdBenhnhan, Utility.Int32Dbnull(this.objLuotkham.Noitru));
				if (num < d + d2)
				{
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THAMKHAM_CANHBAO_TAMUNG", "1", true) == "1")
					{
						result = Utility.AcceptQuestion(string.Format("Giới hạn kê chỉ định. Số tiền tạm ứng đã vượt quá. Số tiền tạm ứng - Tổng chi phí:  {0} - {1} < 0. Nhấn 'YES' nếu bạn muốn tiếp tục lưu.", num, d + d2), "Cảnh báo", true);
					}
					else if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THAMKHAM_CAMCHIDINH_TAMUNG", "1", true) == "1")
					{
						Utility.ShowMsg(string.Format("Giới hạn kê chỉ định. Số tiền tạm ứng đã vượt quá. Số tiền tạm ứng - Tổng chi phí:  {0} - {1} < 0 ", num, d + d2));
						result = false;
					}
					else
					{
						result = true;
					}
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x0600176A RID: 5994 RVA: 0x002DF1B8 File Offset: 0x002DD3B8
		private bool SaveData()
		{
			bool result;
			if (!this.IsValidData())
			{
				result = false;
			}
			else if (!this.KiemTraTamUng())
			{
				result = false;
			}
			else
			{
				this.isSaved = true;
				this.SetSaveStatus();
				this.PerformAction();
				result = true;
			}
			return result;
		}

		// Token: 0x0600176B RID: 5995 RVA: 0x002DF1FC File Offset: 0x002DD3FC
		private bool IsValidData()
		{
			bool result;
			if (Utility.Int32Dbnull(this.txtBacsi.MyID, -1) <= 0)
			{
				Utility.SetMsg(this.uiStatusBar1.Panels["lblStatus"], "Bạn cần chọn bác sĩ chỉ định trước khi thực hiện lưu chỉ định", true);
				this.txtBacsi.Focus();
				result = false;
			}
			else
			{
				if (this.objPhieudieutriNoitru != null)
				{
					if (this.objPhieudieutriNoitru.NgayDieutri != null && this.dtRegDate.Value.Date > this.objPhieudieutriNoitru.NgayDieutri.Value.Date)
					{
						Utility.ShowMsg("Ngày chỉ định phải <= " + this.objPhieudieutriNoitru.NgayDieutri.Value.ToString("dd/MM/yyyy"));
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

		// Token: 0x0600176C RID: 5996 RVA: 0x002DF33C File Offset: 0x002DD53C
		private void ModifyCommand()
		{
			try
			{
				this.cmdSave.Enabled = (this.grdAssignDetail.RowCount > 0);
				this.cmdDelete.Enabled = (this.grdAssignDetail.RowCount > 0);
				this.cmdInPhieuCLS.Enabled = (this.grdAssignDetail.RowCount > 0);
				this.ModifyButtonCommand();
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh trang thai cua nut {0}", argument);
			}
		}

		// Token: 0x0600176D RID: 5997 RVA: 0x002DF3CC File Offset: 0x002DD5CC
		private void PerformAction()
		{
			try
			{
				this.cmdSave.Enabled = false;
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
				this.ModifyCommand();
				this.cmdSave.Enabled = true;
			}
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x002DF468 File Offset: 0x002DD668
		private void InsertDataCls()
		{
			KcbChidinhcl kcbChidinhcl = this.TaoPhieuchidinh();
			this.actionResult = this.CHIDINH_CANLAMSANG.InsertDataChiDinhCls(kcbChidinhcl, this.objLuotkham, this.TaoChitietchidinh());
			ActionResult actionResult = this.actionResult;
			if (actionResult != ActionResult.Error)
			{
				if (actionResult == ActionResult.Success)
				{
					if (kcbChidinhcl != null)
					{
						this.txtAssign_ID.Text = Utility.sDbnull(kcbChidinhcl.IdChidinh);
						this.txtAssignCode.Text = Utility.sDbnull(kcbChidinhcl.MaChidinh);
					}
					this.m_eAction = action.Update;
					this.m_blnCancel = false;
					if (this.chkSaveAndPrint.Checked)
					{
						this.GetData();
						this.LoadNhomin();
						this.ModifyRegions();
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
			this.ModifyCommand();
		}

		// Token: 0x0600176F RID: 5999 RVA: 0x002DF54C File Offset: 0x002DD74C
		private void LoadNhomin()
		{
			if (!this._hasLoadPrintType)
			{
				this._hasLoadPrintType = true;
				DataBinding.BindDataCombox(this.cboServicePrint, globalVariables.gv_dtNhomInCLS, DmucChung.Columns.Ma, DmucChung.Columns.Ten, "Tất cả", true);
			}
		}

		// Token: 0x06001770 RID: 6000 RVA: 0x002DF591 File Offset: 0x002DD791
		private void ModifyRegions()
		{
			this.pnlQuickSearch.Height = 0;
		}

		// Token: 0x06001771 RID: 6001 RVA: 0x002DF5A4 File Offset: 0x002DD7A4
		private void UpdateDataCLS()
		{
			KcbChidinhcl objChidinh = this.TaoPhieuchidinh();
			this.actionResult = this.CHIDINH_CANLAMSANG.UpdateDataChiDinhCLS(objChidinh, this.objLuotkham, this.TaoChitietchidinh());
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

		// Token: 0x06001772 RID: 6002 RVA: 0x002DF630 File Offset: 0x002DD830
		private KcbChidinhcl TaoPhieuchidinh()
		{
			KcbChidinhcl kcbChidinhcl = ReadOnlyRecord<KcbChidinhcl>.FetchByID(Utility.Int32Dbnull(this.txtAssign_ID.Text, -1));
			if (kcbChidinhcl != null)
			{
				kcbChidinhcl.IsNew = false;
				kcbChidinhcl.MarkOld();
			}
			else
			{
				kcbChidinhcl = new KcbChidinhcl();
				kcbChidinhcl.IsNew = true;
			}
			kcbChidinhcl.IdLichsuDoituongKcb = this.objLuotkham.IdLichsuDoituongKcb;
			kcbChidinhcl.MatheBhyt = this.objLuotkham.MatheBhyt;
			kcbChidinhcl.MaChidinh = this.txtAssignCode.Text;
			kcbChidinhcl.MaLuotkham = this.objLuotkham.MaLuotkham;
			kcbChidinhcl.IdBenhnhan = Utility.Int64Dbnull(this.objLuotkham.IdBenhnhan, -1);
			kcbChidinhcl.IdBacsiChidinh = new short?(Utility.Int16Dbnull(this.txtBacsi.MyID, globalVariables.gv_intIDNhanvien));
			kcbChidinhcl.IdKhoaChidinh = new short?(globalVariables.idKhoatheoMay);
			kcbChidinhcl.NguoiTao = globalVariables.UserName;
			kcbChidinhcl.NgayTao = new DateTime?(globalVariables.SysDate);
			kcbChidinhcl.NgayChidinh = this.dtRegDate.Value;
			if (this.objLuotkham.KieuKham == "MAU")
			{
				kcbChidinhcl.NgayThanhly = new DateTime?(this.dtpNgayhentraKQ.Value);
			}
			kcbChidinhcl.KieuChidinh = new byte?(this.kieu_chidinh);
			kcbChidinhcl.IdKham = new long?((long)this.Exam_ID);
			if (this.HosStatus == 0)
			{
				if (this.ObjRegExam != null)
				{
					kcbChidinhcl.IdPhongChidinh = new short?(Utility.Int16Dbnull(this.ObjRegExam.IdPhongkham));
				}
				else
				{
					kcbChidinhcl.IdPhongChidinh = new short?(globalVariables.idKhoatheoMay);
				}
			}
			if (this.objPhieudieutriNoitru != null)
			{
				kcbChidinhcl.IdDieutri = new long?(this.objPhieudieutriNoitru.IdPhieudieutri);
				KcbChidinhcl kcbChidinhcl2 = kcbChidinhcl;
				short? idKhoanoitru = this.objPhieudieutriNoitru.IdKhoanoitru;
				kcbChidinhcl2.IdKhoadieutri = ((idKhoanoitru != null) ? new int?((int)idKhoanoitru.GetValueOrDefault()) : null);
				kcbChidinhcl.IdBuongGiuong = this.objPhieudieutriNoitru.IdBuongGiuong;
				kcbChidinhcl.IdPhongChidinh = this.objPhieudieutriNoitru.IdKhoanoitru;
			}
			kcbChidinhcl.Noitru = new byte?((byte)this.HosStatus);
			if (this.m_eAction == action.Update)
			{
				kcbChidinhcl.NgaySua = new DateTime?(globalVariables.SysDate);
				kcbChidinhcl.NguoiSua = globalVariables.UserName;
				kcbChidinhcl.IpMaysua = globalVariables.gv_strIPAddress;
				kcbChidinhcl.TenMaysua = globalVariables.gv_strComputerName;
			}
			else
			{
				kcbChidinhcl.IpMaytao = globalVariables.gv_strIPAddress;
				kcbChidinhcl.TenMaytao = globalVariables.gv_strComputerName;
			}
			return kcbChidinhcl;
		}

		// Token: 0x06001773 RID: 6003 RVA: 0x002DF904 File Offset: 0x002DDB04
		private KcbChidinhclsChitiet[] TaoChitietchidinh()
		{
			int num = 0;
			foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetDataRows())
			{
				if (gridEXRow.RowType == RowType.Record)
				{
					num++;
				}
			}
			int num2 = 0;
			KcbChidinhclsChitiet[] array = new KcbChidinhclsChitiet[num];
			foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetDataRows())
			{
				if (gridEXRow.RowType == RowType.Record)
				{
					array[num2] = new KcbChidinhclsChitiet();
					if (Utility.Int64Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1) > 0L)
					{
						array[num2].IsLoaded = true;
						array[num2].IsNew = false;
						array[num2].MarkOld();
						array[num2].IdChitietchidinh = Utility.Int64Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
					}
					else
					{
						array[num2].IsNew = true;
					}
					array[num2].IdChidinh = (long)Utility.Int32Dbnull(this.txtAssign_ID.Text, -1);
					array[num2].NguoiTao = globalVariables.UserName;
					array[num2].IdDichvu = new short?(Utility.Int16Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdDichvu].Value, -1));
					array[num2].IdChitietdichvu = (int)Utility.Int16Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietdichvu].Value, -1);
					array[num2].SoLuong = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.SoLuong].Value, 1));
					array[num2].TyleTt = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.TyleTt].Value, 1));
					array[num2].DonGia = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0));
					array[num2].PhuThu = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.PhuThu].Value, 0));
					array[num2].HienthiBaocao = 0;
					if (this.m_eAction == action.Insert)
					{
						array[num2].TrangthaiBhyt = new byte?(0);
						array[num2].TrangthaiHuy = new byte?(0);
						array[num2].TrangThai = new byte?(0);
					}
					array[num2].TrangthaiThanhtoan = new byte?(Utility.ByteDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan].Value, 0));
					array[num2].NgayTao = new DateTime?(globalVariables.SysDate);
					array[num2].TuTuc = new byte?(Utility.ByteDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.TuTuc].Value, 0));
					array[num2].MadoituongGia = Utility.sDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.MadoituongGia].Value, this.objLuotkham.MaDoituongKcb);
					array[num2].IdThanhtoan = new long?((long)Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdThanhtoan].Value, -1));
					if (Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.TuTuc].Value, 0) == 0)
					{
						decimal num3;
						if (this.objLuotkham.DungTuyen == 1)
						{
							num3 = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
						}
						else if (this.objLuotkham.TrangthaiNoitru <= 0)
						{
							num3 = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
						}
						else
						{
							num3 = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhytGoc, 0) / 100m) * (this.BHYT_PTRAM_TRAITUYENNOITRU / 100m);
						}
						decimal value = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0) - num3;
						array[num2].BhytChitra = new decimal?(num3);
						array[num2].BnhanChitra = new decimal?(value);
						array[num2].PtramBhyt = new decimal?(Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0));
						array[num2].PtramBhytGoc = new decimal?(Utility.DecimaltoDbnull(this.objLuotkham.PtramBhytGoc, 0));
					}
					else
					{
						array[num2].PtramBhyt = new decimal?(0m);
						array[num2].PtramBhytGoc = new decimal?(0m);
						array[num2].BhytChitra = new decimal?(0m);
						array[num2].BnhanChitra = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0));
					}
					array[num2].IpMaysua = globalVariables.gv_strIPAddress;
					array[num2].TenMaysua = globalVariables.gv_strComputerName;
					array[num2].IpMaytao = globalVariables.gv_strIPAddress;
					array[num2].TenMaytao = globalVariables.gv_strComputerName;
					num2++;
				}
			}
			return array;
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x002DFF5D File Offset: 0x002DE15D
		private void grdAssignDetail_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
			this.ModifyButtonCommand();
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x002DFF68 File Offset: 0x002DE168
		private void frm_KCB_CHIDINH_CLS_KeyDown(object sender, KeyEventArgs e)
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
				this.txtFilterName.Focus();
				this.txtFilterName.SelectAll();
			}
			if ((e.Control && e.KeyCode == Keys.F3) || e.KeyCode == Keys.F3)
			{
				this.txtNhomDichvuCLS.Focus();
				this.txtNhomDichvuCLS.SelectAll();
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

		// Token: 0x06001776 RID: 6006 RVA: 0x002E011B File Offset: 0x002DE31B
		private void txtFilterName_TextChanged(object sender, EventArgs e)
		{
			this.FilterCLS();
		}

		// Token: 0x06001777 RID: 6007 RVA: 0x002E0128 File Offset: 0x002DE328
		private void txtFilterName_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return || e.KeyCode == Keys.Down)
			{
				if (this.grdServiceDetail.GetDataRows().Length == 1)
				{
					foreach (GridEXRow gridEXRow in this.grdServiceDetail.GetDataRows())
					{
						if (gridEXRow.RowType == RowType.Record)
						{
							gridEXRow.IsChecked = true;
							if (gridEXRow.IsChecked)
							{
								Utility.focusCell(this.grdServiceDetail, DmucDichvucl.Columns.TenDichvu);
								this.AddOneRow_ServiceDetail();
								this.txtFilterName.SelectAll();
								this.txtFilterName.Focus();
							}
						}
					}
				}
				else
				{
					Utility.focusCell(this.grdServiceDetail, DmucDichvucl.Columns.TenDichvu);
				}
			}
		}

		// Token: 0x06001778 RID: 6008 RVA: 0x002E0208 File Offset: 0x002DE408
		private void FilterCLS()
		{
			try
			{
				this.log.Trace("Filtering...");
				this.m_blnAllowSelectionChanged = false;
				this.rowFilter = "1=1";
				if (!string.IsNullOrEmpty(this.txtFilterName.Text))
				{
					string text = Utility.DoTrim(this.txtFilterName.Text.ToUpper());
					int length = this.m_dtDanhsachDichvuCLS.Select(DmucDichvucl.Columns.MaDichvu + " ='" + text + "'").GetLength(0);
					if (length > 0)
					{
						this.rowFilter = DmucDichvucl.Columns.MaDichvu + " ='" + text + "'";
					}
					else
					{
						this.rowFilter = string.Concat(new string[]
						{
							DmucDichvuclsChitiet.Columns.TenChitietdichvu,
							" like '%",
							text,
							"%'  OR  ",
							DmucDichvuclsChitiet.Columns.MaChitietdichvu,
							" like '",
							text,
							"%'"
						});
					}
				}
				this.m_dtDanhsachDichvuCLS.DefaultView.RowFilter = this.rowFilter;
				this.grdServiceDetail.Refresh();
				Application.DoEvents();
			}
			catch (Exception ex)
			{
				this.log.ErrorException("Filter.exception-->", ex);
				this.log.Error<Exception>("loi trong qua trinh loc thong tin ", ex);
				this.rowFilter = "1=2";
			}
			finally
			{
				this.log.Trace("Filtered");
				this.m_blnAllowSelectionChanged = true;
			}
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x002E03C8 File Offset: 0x002DE5C8
		private void cmdAddDetail_Click(object sender, EventArgs e)
		{
			this.resetNewItem();
			this.AddDetail();
			this.uncheckItems();
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x002E03E0 File Offset: 0x002DE5E0
		private void resetNewItem()
		{
			if (this.m_dtChitietPhieuCLS != null && this.m_dtChitietPhieuCLS.Columns.Contains("isnew"))
			{
				foreach (object obj in this.m_dtChitietPhieuCLS.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["isnew"] = 0;
				}
				this.m_dtChitietPhieuCLS.AcceptChanges();
			}
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x002E0488 File Offset: 0x002DE688
		private void SetSaveStatus()
		{
			if (this.m_dtChitietPhieuCLS != null && this.m_dtChitietPhieuCLS.Columns.Contains("isnew"))
			{
				foreach (object obj in this.m_dtChitietPhieuCLS.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["NoSave"] = 0;
				}
				this.m_dtChitietPhieuCLS.AcceptChanges();
			}
		}

		// Token: 0x0600177C RID: 6012 RVA: 0x002E05B0 File Offset: 0x002DE7B0
		private string KiemtraCamchidinhchungphieu(int idDichvuchitiet, string tenChitiet)
		{
			string text = "";
			List<string> list = new List<string>();
			DataRow[] array = this.m_dtDanhsachDichvuCLS.Select(string.Concat(new object[]
			{
				DmucDichvuclsChitiet.Columns.SingleService,
				"=1 AND ",
				DmucDichvuclsChitiet.Columns.IdChitietdichvu,
				"=",
				idDichvuchitiet
			}));
			string result;
			if (array.Length > 0 && this.m_dtChitietPhieuCLS.Select(KcbChidinhclsChitiet.Columns.IdChitietdichvu + "<>" + idDichvuchitiet).Length > 0)
			{
				result = string.Format("Single-Service: {0}", tenChitiet);
			}
			else
			{
				List<int> lstID = (from c in this.m_dtChitietPhieuCLS.AsEnumerable()
				select Utility.Int32Dbnull(c[KcbChidinhclsChitiet.Columns.IdChitietdichvu], 0)).Distinct<int>().ToList<int>();
				EnumerableRowCollection<DataRow> source = from p in this.m_dtDanhsachDichvuCLS.AsEnumerable()
				where Utility.ByteDbnull(p[DmucDichvuclsChitiet.Columns.SingleService], 0) == 1 && lstID.Contains(Utility.Int32Dbnull(p[DmucDichvuclsChitiet.Columns.IdChitietdichvu], 0))
				select p;
				if (source.Any<DataRow>())
				{
					result = string.Format("Single-Service: {0}", Utility.sDbnull(source.FirstOrDefault<DataRow>()[DmucDichvuclsChitiet.Columns.TenChitietdichvu], ""));
				}
				else
				{
					DataRow[] array2 = this._mDtqheCamchidinhClsChungphieu.Select(QheCamchidinhChungphieu.Columns.IdDichvu + "=" + idDichvuchitiet);
					DataRow[] array3 = this._mDtqheCamchidinhClsChungphieu.Select(QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung + "=" + idDichvuchitiet);
					foreach (DataRow dataRow in array2)
					{
						DataRow[] array5 = this.m_dtChitietPhieuCLS.Select(KcbChidinhclsChitiet.Columns.IdChitietdichvu + "=" + Utility.sDbnull(dataRow[QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung]));
						if (array5.Length > 0)
						{
							foreach (DataRow dataRow2 in array5)
							{
								string text2 = string.Empty;
								string item = idDichvuchitiet.ToString() + "-" + Utility.sDbnull(dataRow2[KcbChidinhclsChitiet.Columns.IdChitietdichvu], "");
								if (!list.Contains(item))
								{
									list.Add(item);
									text2 = string.Format("{0} - {1}", tenChitiet, Utility.sDbnull(dataRow2[DmucDichvuclsChitiet.Columns.TenChitietdichvu], ""));
								}
								if (text2 != string.Empty)
								{
									text = text + text2 + "\n";
								}
							}
						}
					}
					foreach (DataRow dataRow in array3)
					{
						DataRow[] array5 = this.m_dtChitietPhieuCLS.Select(KcbChidinhclsChitiet.Columns.IdChitietdichvu + "=" + Utility.sDbnull(dataRow[QheCamchidinhChungphieu.Columns.IdDichvu]));
						if (array5.Length > 0)
						{
							foreach (DataRow dataRow2 in array5)
							{
								string text2 = string.Empty;
								string item = idDichvuchitiet.ToString() + "-" + Utility.sDbnull(dataRow2[KcbChidinhclsChitiet.Columns.IdChitietdichvu], "");
								if (!list.Contains(item))
								{
									list.Add(item);
									text2 = string.Format("{0} - {1}", tenChitiet, Utility.sDbnull(dataRow2[DmucDichvuclsChitiet.Columns.TenChitietdichvu], ""));
								}
								if (text2 != string.Empty)
								{
									text = text + text2 + "\n";
								}
							}
						}
					}
					result = text;
				}
			}
			return result;
		}

		// Token: 0x0600177D RID: 6013 RVA: 0x002E09DC File Offset: 0x002DEBDC
		private void AddDetail()
		{
			try
			{
				string text = string.Empty;
				string text2 = string.Empty;
				this.isSaved = false;
				bool flag = false;
				GridEXRow[] checkedRows = this.grdServiceDetail.GetCheckedRows();
				GridEXRow[] array = checkedRows;
				for (int i = 0; i < array.Length; i++)
				{
					GridEXRow gridEXRow = array[i];
					int ServiceDetail_Id = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietdichvu].Value, -1);
					EnumerableRowCollection<DataRow> source = from DataRow loz in this.m_dtChitietPhieuCLS.AsEnumerable()
					where Utility.Int32Dbnull(loz[KcbChidinhclsChitiet.Columns.IdChitietdichvu], -1) == ServiceDetail_Id
					select loz;
					if (!source.Any<DataRow>())
					{
						DataRow dataRow = this.m_dtChitietPhieuCLS.NewRow();
						dataRow[KcbChidinhclsChitiet.Columns.IdChitietchidinh] = -1;
						dataRow["stt_hthi_dichvu"] = Utility.Int32Dbnull(gridEXRow.Cells["stt_hthi_dichvu"].Value, -1);
						dataRow["stt_hthi_chitiet"] = Utility.Int32Dbnull(gridEXRow.Cells["stt_hthi_chitiet"].Value, -1);
						dataRow[KcbChidinhclsChitiet.Columns.IdChidinh] = this.v_AssignId;
						dataRow[KcbChidinhclsChitiet.Columns.IdDichvu] = Utility.Int32Dbnull(gridEXRow.Cells[DmucDichvuclsChitiet.Columns.IdDichvu].Value, -1);
						dataRow[KcbChidinhclsChitiet.Columns.IdChitietdichvu] = Utility.Int32Dbnull(gridEXRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value, -1);
						dataRow[KcbChidinhclsChitiet.Columns.PtramBhyt] = Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0);
						dataRow[KcbChidinhclsChitiet.Columns.DonGia] = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0);
						dataRow[KcbChidinhclsChitiet.Columns.TyleTt] = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.TyleTt].Value, 0);
						dataRow[KcbChidinhclsChitiet.Columns.GiaDanhmuc] = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0);
						dataRow[KcbChidinhclsChitiet.Columns.LoaiChietkhau] = Utility.ByteDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.LoaiChietkhau].Value);
						dataRow[DmucDichvuclsChitiet.Columns.TenChitietdichvu] = Utility.sDbnull(gridEXRow.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value, "");
						dataRow["IsNew"] = 1;
						dataRow["NoSave"] = 1;
						dataRow["IsLocked"] = 0;
						dataRow[DmucDoituongkcb.Columns.IdDoituongKcb] = this.objLuotkham.IdDoituongKcb;
						dataRow[KcbChidinhclsChitiet.Columns.HienthiBaocao] = 1;
						dataRow[KcbChidinhclsChitiet.Columns.SoLuong] = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.SoLuong].Value, 1);
						dataRow[KcbChidinhclsChitiet.Columns.TuTuc] = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.TuTuc].Value);
						dataRow[DmucDichvucl.Columns.TenDichvu] = Utility.sDbnull(gridEXRow.Cells[DmucDichvucl.Columns.TenDichvu].Value, "");
						dataRow[KcbChidinhclsChitiet.Columns.MadoituongGia] = Utility.sDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.MadoituongGia].Value, "");
						dataRow[KcbChidinhclsChitiet.Columns.PhuThu] = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.PhuThu].Value, 0);
						if (Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.TuTuc].Value, 0) == 1 || this.chkTutuc.Checked)
						{
							dataRow[KcbChidinhclsChitiet.Columns.BhytChitra] = 0;
							QheDoituongDichvucl qheDoituongDichvucl = TinhCLS.LayGiaTheoDoiTuong("DV", Utility.Int32Dbnull(gridEXRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value, -1), this.objLuotkham.MaKhoaThuchien);
							dataRow[KcbChidinhclsChitiet.Columns.BnhanChitra] = Utility.DecimaltoDbnull(qheDoituongDichvucl.DonGia, 0);
							dataRow[KcbChidinhclsChitiet.Columns.MadoituongGia] = "DV";
							dataRow[KcbChidinhclsChitiet.Columns.GiaDanhmuc] = Utility.DecimaltoDbnull(qheDoituongDichvucl.DonGia, 0);
							dataRow[KcbChidinhclsChitiet.Columns.DonGia] = Utility.DecimaltoDbnull(qheDoituongDichvucl.DonGia, 0);
							dataRow[KcbChidinhclsChitiet.Columns.TuTuc] = Utility.Int32Dbnull(this.chkTutuc.Checked);
						}
						else
						{
							decimal num;
							if (this.objLuotkham.DungTuyen == 1)
							{
								num = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0) * (Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.TyleTt].Value, 0) / 100m) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
							}
							else if (this.objLuotkham.TrangthaiNoitru <= 0)
							{
								num = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0) * (Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.TyleTt].Value, 0) / 100m) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
							}
							else
							{
								num = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0) * (Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.TyleTt].Value, 0) / 100m) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhytGoc, 0) / 100m) * (this.BHYT_PTRAM_TRAITUYENNOITRU / 100m);
							}
							decimal num2 = Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0) * (Utility.DecimaltoDbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.TyleTt].Value, 0) / 100m) - num;
							dataRow[KcbChidinhclsChitiet.Columns.BhytChitra] = num;
							dataRow[KcbChidinhclsChitiet.Columns.BnhanChitra] = num2;
							dataRow[KcbChidinhclsChitiet.Columns.TuTuc] = Utility.Int32Dbnull(false);
						}
						dataRow["TT_BHYT"] = Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.BhytChitra], 0) * (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
						dataRow["TT_BN"] = (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.BnhanChitra], 0) * (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m) + Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.PhuThu], 0)) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
						dataRow["TT"] = (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m) + Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.PhuThu], 0)) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
						dataRow["TT_PHUTHU"] = Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.PhuThu], 0) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
						dataRow["TT_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
						dataRow["TT_BN_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.BnhanChitra], 0) * (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
						dataRow[KcbChidinhclsChitiet.Columns.NguoiTao] = globalVariables.UserName;
						dataRow[KcbChidinhclsChitiet.Columns.NgayTao] = globalVariables.SysDate;
						text2 = this.KiemtraCamchidinhchungphieu(Utility.Int32Dbnull(dataRow[KcbChidinhclsChitiet.Columns.IdChitietdichvu], 0), Utility.sDbnull(dataRow[DmucDichvuclsChitiet.Columns.TenChitietdichvu], ""));
						if (text2 != string.Empty)
						{
							text += text2;
						}
						else
						{
							this.m_dtChitietPhieuCLS.Rows.Add(dataRow);
							if (!flag)
							{
								Utility.GonewRowJanus(this.grdAssignDetail, KcbChidinhclsChitiet.Columns.IdChitietdichvu, Utility.sDbnull(dataRow[KcbChidinhclsChitiet.Columns.IdChitietdichvu], "0"));
								flag = true;
							}
						}
					}
				}
				if (text != string.Empty)
				{
					if (text.Contains("Single-Service:"))
					{
						Utility.ShowMsg("Dịch vụ sau được đánh dấu không được phép kê chung với bất kỳ dịch vụ nào. Đề nghị bạn kiểm tra lại:\n" + Utility.DoTrim(text.Replace("Single-Service:", "")));
					}
					else
					{
						Utility.ShowMsg("Các cặp dịch vụ sau đã được thiết lập chống chỉ định chung phiếu. Đề nghị bạn kiểm tra lại:\n" + text);
					}
				}
				this.m_dtChitietPhieuCLS.AcceptChanges();
				this.m_dtDanhsachDichvuCLS.AcceptChanges();
				this.ModifyButtonCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x0600177E RID: 6014 RVA: 0x002E1618 File Offset: 0x002DF818
		private void AutoWarning()
		{
			try
			{
				string message = THU_VIEN_CHUNG.Canhbaotamung(this.objLuotkham);
				Utility.SetMsg(this.uiStatusBar1.Panels["lblStatus"], message, true);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x0600177F RID: 6015 RVA: 0x002E1680 File Offset: 0x002DF880
		private void ModifyButtonCommand()
		{
			this.cmdDelete.Enabled = (this.grdAssignDetail.GetCheckedRows().Length > 0);
			this.cmdSave.Enabled = (this.grdAssignDetail.RowCount > 0);
		}

		// Token: 0x06001780 RID: 6016 RVA: 0x002E16B9 File Offset: 0x002DF8B9
		private void cmdSearchKhoa_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001781 RID: 6017 RVA: 0x002E16BC File Offset: 0x002DF8BC
		private void uncheckItems()
		{
			if (this.grdServiceDetail.RowCount > 0)
			{
				this.grdServiceDetail.UnCheckAllRecords();
			}
		}

		// Token: 0x06001782 RID: 6018 RVA: 0x002E16EC File Offset: 0x002DF8EC
		private void grdServiceDetail_KeyDown(object sender, KeyEventArgs e)
		{
			if (this.grdServiceDetail.Focused)
			{
				if (e.KeyCode == Keys.Return)
				{
					this.cmdAddDetail.PerformClick();
					this.txtFilterName.SelectAll();
					this.txtFilterName.Focus();
				}
				else if (e.KeyCode == Keys.Space && this.grdServiceDetail.CurrentColumn != null && Utility.sDbnull(this.grdServiceDetail.CurrentColumn.Key, "") != "colCHON")
				{
					this.grdServiceDetail.CurrentRow.IsChecked = !this.grdServiceDetail.CurrentRow.IsChecked;
					if (this.chkChiDinhNhanh.Checked)
					{
						if (this.grdServiceDetail.CurrentRow.IsChecked)
						{
							this.AddOneRow_ServiceDetail();
						}
					}
				}
			}
		}

		// Token: 0x06001783 RID: 6019 RVA: 0x002E17EC File Offset: 0x002DF9EC
		private void grdAssignDetail_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (e.Column.Key == KcbChidinhclsChitiet.Columns.SoLuong)
				{
					if (!Numbers.IsNumber(e.Value.ToString()))
					{
						Utility.ShowMsg("Bạn phải số lượng phải là số", "Thông báo", MessageBoxIcon.Exclamation);
						e.Cancel = true;
					}
					decimal num = Utility.DecimaltoDbnull(e.InitialValue, 1);
					decimal num2 = Utility.DecimaltoDbnull(e.Value);
					if (num2 <= 0m)
					{
						Utility.ShowMsg("Bạn phải số lượng phải >0", "Thông báo", MessageBoxIcon.Exclamation);
						e.Value = num;
						e.Cancel = true;
					}
					GridEXRow currentRow = this.grdAssignDetail.CurrentRow;
					currentRow.Cells["TT_BHYT"].Value = Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.BhytChitra].Value, 0) * num2;
					currentRow.Cells["TT_BN"].Value = (Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.BnhanChitra].Value, 0) + Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.PhuThu].Value, 0)) * num2;
					currentRow.Cells["TT_PHUTHU"].Value = Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.PhuThu].Value, 0) * num2;
					currentRow.Cells["TT_KHONG_PHUTHU"].Value = Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0) * Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.TyleTt].Value, 0) / 100m * num2;
					currentRow.Cells["TT_BN_KHONG_PHUTHU"].Value = Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.BnhanChitra].Value, 0) * num2;
					currentRow.Cells["TT"].Value = (Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0) * (Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.TyleTt].Value, 0) / 100m) + Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.PhuThu].Value, 0)) * num2;
					this.grdAssignDetail.UpdateData();
				}
			}
			catch (Exception ex)
			{
				this.log.Trace("Loi: " + ex.Message);
			}
			this.ModifyButtonCommand();
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x002E1B40 File Offset: 0x002DFD40
		private void radTheoDoiTuong_CheckedChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x002E1B4A File Offset: 0x002DFD4A
		private void radTrongGoi_CheckedChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x002E1B54 File Offset: 0x002DFD54
		private void rad_TuTuc_CheckedChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06001787 RID: 6023 RVA: 0x002E1B60 File Offset: 0x002DFD60
		private void cmdNhom_CLS_Click(object sender, EventArgs e)
		{
			try
			{
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001788 RID: 6024 RVA: 0x002E1B88 File Offset: 0x002DFD88
		private void AddNhomCLS(GridEXRow gridExRow)
		{
		}

		// Token: 0x06001789 RID: 6025 RVA: 0x002E1B8C File Offset: 0x002DFD8C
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

		// Token: 0x0600178A RID: 6026 RVA: 0x002E1BF0 File Offset: 0x002DFDF0
		private void clearGrid(int i)
		{
			this.grdServiceDetail.MoveFirst();
		}

		// Token: 0x0600178B RID: 6027 RVA: 0x002E1C00 File Offset: 0x002DFE00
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
					int position = this.grdServiceDetail.CurrentRow.Position;
					this.CurrentRowIndex = this.grdServiceDetail.CurrentRow.Position;
					bool flag = false;
					string b = e.KeyChar.ToString().ToUpper();
					if (this.CurrentRowIndex + 1 > this.grdServiceDetail.RowCount - 1)
					{
						this.grdServiceDetail.MoveFirst();
						this.grdServiceDetail.Focus();
						for (int i = 0; i <= position; i++)
						{
							object value = this.grdServiceDetail.CurrentRow.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value;
							if (value != null && value.ToString().TrimStart(new char[0]).TrimEnd(new char[0]).Substring(0, 1).ToUpper().TrimStart(new char[0]).TrimEnd(new char[0]) == b)
							{
								flag = true;
							}
							if (flag)
							{
								break;
							}
							if (!flag && i <= this.grdServiceDetail.RowCount - 1)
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
							if (value != null && value.ToString().TrimStart(new char[0]).TrimEnd(new char[0]).Substring(0, 1).ToUpper().TrimStart(new char[0]).TrimEnd(new char[0]) == b)
							{
								flag = true;
							}
							if (flag)
							{
								break;
							}
						}
						if (!flag && position > 0)
						{
							this.grdServiceDetail.MoveFirst();
							this.grdServiceDetail.Focus();
							for (int i = 0; i <= position; i++)
							{
								object value = this.grdServiceDetail.CurrentRow.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value;
								if (value != null && value.ToString().TrimStart(new char[0]).TrimEnd(new char[0]).Substring(0, 1).ToUpper().TrimStart(new char[0]).TrimEnd(new char[0]) == b)
								{
									flag = true;
								}
								if (flag)
								{
									break;
								}
								if (!flag && i <= this.grdServiceDetail.RowCount - 1)
								{
									this.grdServiceDetail.MoveNext();
									this.grdServiceDetail.Focus();
								}
							}
						}
					}
					if (!flag)
					{
						this.grdServiceDetail.MoveToRowIndex(position - 1);
					}
					this.CurrentRowIndex = this.grdServiceDetail.CurrentRow.Position;
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600178C RID: 6028 RVA: 0x002E1FE8 File Offset: 0x002E01E8
		private void grdAssignDetail_FormattingRow(object sender, RowLoadEventArgs e)
		{
			if (e.Row.RowType == RowType.TotalRow)
			{
				e.Row.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value = "Tổng cộng :";
			}
		}

		// Token: 0x0600178D RID: 6029 RVA: 0x002E202D File Offset: 0x002E022D
		private void cmdNhom_CLS_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x0600178E RID: 6030 RVA: 0x002E2030 File Offset: 0x002E0230
		private void cboDichVu_SelectedIndexChanged(object sender, EventArgs e)
		{
			string text = "1=1";
			try
			{
				if (this.cboDichVu.SelectedIndex > 0)
				{
					text = string.Format("{0}={1}", DmucDichvuclsChitiet.Columns.IdDichvu, Utility.Int32Dbnull(this.cboDichVu.SelectedValue, -1));
				}
			}
			catch (Exception)
			{
				text = "1=1";
			}
			this.m_dtDanhsachDichvuCLS.DefaultView.RowFilter = text;
			this.m_dtDanhsachDichvuCLS.AcceptChanges();
			if (this.grdServiceDetail.RowCount > 0)
			{
				this.grdServiceDetail.Focus();
				this.grdServiceDetail.MoveFirst();
				GridEXColumn gridEXColumn = this.grdServiceDetail.RootTable.Columns[DmucDichvucl.Columns.TenDichvu];
				this.grdServiceDetail.Col = gridEXColumn.Position;
			}
		}

		// Token: 0x0600178F RID: 6031 RVA: 0x002E2120 File Offset: 0x002E0320
		private void grdServiceDetail_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
			if (this.chkChiDinhNhanh.Checked || this.AutoAddAfterCheck)
			{
				if (this.grdServiceDetail.CurrentRow.IsChecked)
				{
					this.AddOneRow_ServiceDetail();
				}
			}
		}

		// Token: 0x06001790 RID: 6032 RVA: 0x002E21A8 File Offset: 0x002E03A8
		private void AddOneRow_ServiceDetail()
		{
			try
			{
				string text = string.Empty;
				string text2 = string.Empty;
				GridEXRow currentRow = this.grdServiceDetail.CurrentRow;
				this.resetNewItem();
				int IdChitietdichvu = Utility.Int32Dbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietdichvu].Value, -1);
				EnumerableRowCollection<DataRow> source = from DataRow loz in this.m_dtChitietPhieuCLS.AsEnumerable()
				where Utility.Int32Dbnull(loz[KcbChidinhclsChitiet.Columns.IdChitietdichvu], -1) == IdChitietdichvu
				select loz;
				if (source.Count<DataRow>() <= 0)
				{
					DataRow dataRow = this.m_dtChitietPhieuCLS.NewRow();
					dataRow[KcbChidinhclsChitiet.Columns.IdChitietchidinh] = -1;
					dataRow["stt_hthi_dichvu"] = Utility.Int32Dbnull(currentRow.Cells["stt_hthi_dichvu"].Value, -1);
					dataRow["stt_hthi_chitiet"] = Utility.Int32Dbnull(currentRow.Cells["stt_hthi_chitiet"].Value, -1);
					dataRow[KcbChidinhclsChitiet.Columns.IdChidinh] = this.v_AssignId;
					dataRow[KcbChidinhclsChitiet.Columns.IdDichvu] = Utility.Int32Dbnull(currentRow.Cells[DmucDichvuclsChitiet.Columns.IdDichvu].Value, -1);
					dataRow[KcbChidinhclsChitiet.Columns.IdChitietdichvu] = Utility.Int32Dbnull(currentRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value, -1);
					dataRow[KcbChidinhclsChitiet.Columns.PtramBhyt] = Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0);
					dataRow[KcbChidinhclsChitiet.Columns.DonGia] = Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0);
					dataRow[KcbChidinhclsChitiet.Columns.TyleTt] = Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.TyleTt].Value, 0);
					dataRow[KcbChidinhclsChitiet.Columns.GiaDanhmuc] = Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.GiaDanhmuc].Value, 0);
					dataRow[KcbChidinhclsChitiet.Columns.LoaiChietkhau] = Utility.ByteDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.LoaiChietkhau].Value);
					dataRow[DmucDichvuclsChitiet.Columns.TenChitietdichvu] = Utility.sDbnull(currentRow.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value, "");
					dataRow["IsNew"] = 1;
					dataRow["IsLocked"] = 0;
					dataRow["NoSave"] = 1;
					dataRow[DmucDoituongkcb.Columns.IdDoituongKcb] = this.objLuotkham.IdDoituongKcb;
					dataRow[KcbChidinhclsChitiet.Columns.HienthiBaocao] = 1;
					dataRow[KcbChidinhclsChitiet.Columns.SoLuong] = Utility.Int32Dbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.SoLuong].Value, 1);
					dataRow[KcbChidinhclsChitiet.Columns.TuTuc] = Utility.Int32Dbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.TuTuc].Value);
					dataRow[DmucDichvucl.Columns.TenDichvu] = Utility.sDbnull(currentRow.Cells[DmucDichvucl.Columns.TenDichvu].Value, "");
					dataRow[KcbChidinhclsChitiet.Columns.MadoituongGia] = Utility.sDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.MadoituongGia].Value, "");
					dataRow[KcbChidinhclsChitiet.Columns.PhuThu] = Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.PhuThu].Value, 0);
					if (Utility.Int32Dbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.TuTuc].Value, 0) == 1 || this.chkTutuc.Checked)
					{
						dataRow[KcbChidinhclsChitiet.Columns.BhytChitra] = 0;
						QheDoituongDichvucl qheDoituongDichvucl = TinhCLS.LayGiaTheoDoiTuong("DV", Utility.Int32Dbnull(currentRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value, -1), this.objLuotkham.MaKhoaThuchien);
						dataRow[KcbChidinhclsChitiet.Columns.BnhanChitra] = Utility.DecimaltoDbnull(qheDoituongDichvucl.DonGia, 0);
						dataRow[KcbChidinhclsChitiet.Columns.MadoituongGia] = Utility.sDbnull(qheDoituongDichvucl.MaDoituongKcb);
						dataRow[KcbChidinhclsChitiet.Columns.GiaDanhmuc] = Utility.DecimaltoDbnull(qheDoituongDichvucl.DonGia, 0);
						dataRow[KcbChidinhclsChitiet.Columns.DonGia] = Utility.DecimaltoDbnull(qheDoituongDichvucl.DonGia, 0);
						dataRow[KcbChidinhclsChitiet.Columns.TuTuc] = true;
						dataRow[KcbChidinhclsChitiet.Columns.TyleTt] = Utility.DecimaltoDbnull(qheDoituongDichvucl.TyleTt, 0);
					}
					else
					{
						decimal num;
						if (this.objLuotkham.DungTuyen == 1)
						{
							num = Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0) * (Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.TyleTt].Value, 0) / 100m) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
						}
						else if (this.objLuotkham.TrangthaiNoitru <= 0)
						{
							num = Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0) * (Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.TyleTt].Value, 0) / 100m) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
						}
						else
						{
							num = Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0) * (Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.TyleTt].Value, 0) / 100m) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhytGoc, 0) / 100m) * (this.BHYT_PTRAM_TRAITUYENNOITRU / 100m);
						}
						decimal num2 = Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0) * (Utility.DecimaltoDbnull(currentRow.Cells[KcbChidinhclsChitiet.Columns.TyleTt].Value, 0) / 100m) - num;
						dataRow[KcbChidinhclsChitiet.Columns.BhytChitra] = num;
						dataRow[KcbChidinhclsChitiet.Columns.BnhanChitra] = num2;
						dataRow[KcbChidinhclsChitiet.Columns.TuTuc] = false;
					}
					dataRow["TT_BHYT"] = Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.BhytChitra], 0) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
					dataRow["TT_BN"] = (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.PhuThu], 0)) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
					dataRow["TT"] = (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m) + Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.PhuThu], 0)) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
					dataRow["TT_PHUTHU"] = Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.PhuThu], 0) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
					dataRow["TT_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.TyleTt], 0) / 100m) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
					dataRow["TT_BN_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.BnhanChitra], 0) * Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.SoLuong], 0);
					if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THAMKHAM_KIEMTRACAMCHIDINHCHUNG", "1", false) == "1")
					{
						text2 = this.KiemtraCamchidinhchungphieu(Utility.Int32Dbnull(dataRow[KcbChidinhclsChitiet.Columns.IdChitietdichvu], 0), Utility.sDbnull(dataRow[DmucDichvuclsChitiet.Columns.TenChitietdichvu], ""));
					}
					else
					{
						text2 = string.Empty;
					}
					if (text2 != string.Empty)
					{
						text += text2;
					}
					else
					{
						this.m_dtChitietPhieuCLS.Rows.Add(dataRow);
						Utility.GonewRowJanus(this.grdAssignDetail, KcbChidinhclsChitiet.Columns.IdChitietdichvu, Utility.sDbnull(dataRow[KcbChidinhclsChitiet.Columns.IdChitietdichvu], "0"));
						this.m_dtDanhsachDichvuCLS.AcceptChanges();
					}
				}
				if (text != string.Empty)
				{
					if (text.Contains("Single-Service:"))
					{
						Utility.ShowMsg("Dịch vụ sau được đánh dấu không được phép kê chung với bất kỳ dịch vụ nào. Đề nghị bạn kiểm tra lại:\n" + Utility.DoTrim(text.Replace("Single-Service:", "")));
					}
					else
					{
						Utility.ShowMsg("Các cặp dịch vụ sau đã được thiết lập chống chỉ định chung phiếu. Đề nghị bạn kiểm tra lại:\n" + text);
					}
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

		// Token: 0x06001791 RID: 6033 RVA: 0x002E2D44 File Offset: 0x002E0F44
		private void chkChiDinhNhanh_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x002E2D47 File Offset: 0x002E0F47
		private void grdAssignDetail_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
			this.ModifyButtonCommand();
		}

		// Token: 0x06001793 RID: 6035 RVA: 0x002E2D51 File Offset: 0x002E0F51
		private void grdAssignDetail_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			this.ModifyButtonCommand();
		}

		// Token: 0x06001794 RID: 6036 RVA: 0x002E2D5B File Offset: 0x002E0F5B
		private void grdServiceDetail_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x06001795 RID: 6037 RVA: 0x002E2D60 File Offset: 0x002E0F60
		private void mnuDelete_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValidDataXoaCLS_Selected())
				{
					long idChitietchidinh = Utility.Int64Dbnull(this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
					this.CHIDINH_CANLAMSANG.XoaChiDinhCLSChitiet(idChitietchidinh);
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

		// Token: 0x06001796 RID: 6038 RVA: 0x002E2E5C File Offset: 0x002E105C
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._HISCLSProperties);
			frm_Properties.ShowDialog();
			this.CauHinh();
		}

		// Token: 0x06001797 RID: 6039 RVA: 0x002E2E84 File Offset: 0x002E1084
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

		// Token: 0x06001798 RID: 6040 RVA: 0x002E2EE4 File Offset: 0x002E10E4
		private void cmdInPhieuCLS_Click(object sender, EventArgs e)
		{
			try
			{
				string text = "";
				int vAssignId = Utility.Int32Dbnull(this.grdAssignDetail.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), -1);
				string vAssignCode = Utility.sDbnull(this.grdAssignDetail.GetValue(KcbChidinhcl.Columns.MaChidinh), -1);
				List<string> list = new List<string>();
				foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetDataRows())
				{
					if (!list.Contains(Utility.sDbnull(gridEXRow.Cells["nhom_in_cls"].Value)))
					{
						list.Add(Utility.sDbnull(gridEXRow.Cells["nhom_in_cls"].Value));
					}
				}
				string nhomincls = "ALL";
				if (this.cboServicePrint.SelectedIndex > 0)
				{
					nhomincls = Utility.sDbnull(this.cboServicePrint.SelectedValue, "ALL");
				}
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THAMKHAM_INTACHTOANBO_CLS", "0", false) == "1" && this.chkIntach.Checked && this.cboServicePrint.SelectedIndex <= 0)
				{
					KcbInphieu.InTachToanBoPhieuCls((int)this.objLuotkham.IdBenhnhan, this.objLuotkham.MaLuotkham, vAssignId, vAssignCode, list, this.cboServicePrint.SelectedIndex, this.chkIntach.Checked, ref text);
				}
				else
				{
					KcbInphieu.InphieuChidinhCls((int)this.objLuotkham.IdBenhnhan, this.objLuotkham.MaLuotkham, vAssignId, vAssignCode, nhomincls, this.cboServicePrint.SelectedIndex, this.chkIntach.Checked, ref text);
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x002E30D0 File Offset: 0x002E12D0
		private void grdServiceDetail_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (e.Column.Key == KcbChidinhclsChitiet.Columns.SoLuong)
				{
					if (!Numbers.IsNumber(e.Value.ToString()))
					{
						Utility.ShowMsg("Bạn phải số lượng phải là số", "Thông báo", MessageBoxIcon.Exclamation);
						e.Cancel = true;
					}
					decimal num = Utility.DecimaltoDbnull(e.InitialValue, 1);
					decimal d = Utility.DecimaltoDbnull(e.Value);
					if (d <= 0m)
					{
						Utility.ShowMsg("Bạn phải số lượng phải >=1", "Thông báo", MessageBoxIcon.Exclamation);
						e.Value = num;
						e.Cancel = true;
					}
				}
			}
			catch (Exception ex)
			{
				this.log.Trace("Loi : " + ex.Message);
			}
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x002E31C0 File Offset: 0x002E13C0
		private void GetData()
		{
			this.log.Trace("StartLoading2.1...");
			KcbChidinhcl kcbChidinhcl = null;
			if (Utility.Int64Dbnull(this.txtAssign_ID.Text) > 0L)
			{
				this.log.Trace("StartLoading2.2...");
				kcbChidinhcl = ReadOnlyRecord<KcbChidinhcl>.FetchByID(Utility.Int32Dbnull(this.txtAssign_ID.Text, -1));
			}
			if (kcbChidinhcl != null)
			{
				this.log.Trace("StartLoading2.3...");
				this.txtAssignCode.Text = kcbChidinhcl.MaChidinh;
				this.dtRegDate.Value = kcbChidinhcl.NgayChidinh;
				if (kcbChidinhcl.NgayThanhly != null)
				{
					this.dtpNgayhentraKQ.Value = Convert.ToDateTime(kcbChidinhcl.NgayThanhly);
				}
				else
				{
					this.dtpNgayhentraKQ.Value = globalVariables.SysDate;
				}
				this.txtBacsi.SetId(Utility.sDbnull(kcbChidinhcl.IdBacsiChidinh, ""));
			}
			else
			{
				this.log.Trace("StartLoading2.4...");
				if (this.objPhieudieutriNoitru != null)
				{
					if (this.objPhieudieutriNoitru.NgayDieutri != null)
					{
						this.dtRegDate.Value = new DateTime(this.objPhieudieutriNoitru.NgayDieutri.Value.Year, this.objPhieudieutriNoitru.NgayDieutri.Value.Month, this.objPhieudieutriNoitru.NgayDieutri.Value.Day, Utility.Int32Dbnull(this.objPhieudieutriNoitru.GioDieutri.Substring(0, 2), 12), Utility.Int32Dbnull(this.objPhieudieutriNoitru.GioDieutri.Substring(3, 2), 0), Utility.Int32Dbnull(this.objPhieudieutriNoitru.GioDieutri.Substring(6, 2), 0));
					}
				}
				else
				{
					this.dtRegDate.Value = globalVariables.SysDate;
					this.txtAssignCode.Text = THU_VIEN_CHUNG.SinhMaChidinhCLS();
				}
			}
			if (this.objLuotkham != null)
			{
				if (this.objBenhnhan != null)
				{
					this._KcbChandoanKetluan = new Select().From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.Columns.IdKham).IsEqualTo(Utility.Int32Dbnull(this.txtidkham.Text, -1)).ExecuteSingle<KcbChandoanKetluan>();
					if (this._KcbChandoanKetluan != null)
					{
						this.txtidchandoan.Text = Utility.sDbnull(this._KcbChandoanKetluan.IdChandoan, "-1");
						this.txtChanDoan._Text = Utility.sDbnull(this._KcbChandoanKetluan.Chandoan);
					}
					else
					{
						this.txtChanDoan._Text = "";
						this.txtidchandoan.Text = "-1";
					}
					this.log.Trace("StartLoading2.5...");
					short? namSinh = this.objBenhnhan.NamSinh;
					int? num = (namSinh != null) ? new int?((int)namSinh.GetValueOrDefault()) : null;
					if (num != null)
					{
						this.Text = string.Concat(new object[]
						{
							"Chỉ định dịch vụ Cận lâm sàng cho Bệnh nhân:",
							this.objBenhnhan.TenBenhnhan,
							", ",
							(Utility.Int32Dbnull(this.objBenhnhan.GioiTinh) == 0) ? "Nam" : "Nữ",
							", ",
							globalVariables.SysDate.Year + 1 - (int)this.objBenhnhan.NamSinh.Value,
							" tuổi"
						});
					}
					this.LayThongTin_Chitiet_CLS();
					this.log.Trace("StartLoading2.6...");
				}
			}
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x002E35E0 File Offset: 0x002E17E0
		private void LayThongTin_Chitiet_CLS()
		{
			try
			{
				this.m_dtChitietPhieuCLS = this.CHIDINH_CANLAMSANG.LaythongtinCLS_Thuoc(Utility.Int32Dbnull(this.txtAssign_ID.Text, -1), "DICHVU");
				Utility.SetDataSourceForDataGridEx(this.grdAssignDetail, this.m_dtChitietPhieuCLS, false, true, "1=1", "stt_hthi_dichvu,stt_hthi_chitiet," + DmucDichvuclsChitiet.Columns.TenChitietdichvu);
				this.grdAssignDetail.MoveFirst();
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy dữ liệu CLS chi tiết\n" + ex.Message);
			}
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x002E3688 File Offset: 0x002E1888
		private void ProcessData()
		{
		}

		// Token: 0x0600179D RID: 6045 RVA: 0x002E368C File Offset: 0x002E188C
		private void InitData()
		{
			try
			{
				string text = globalVariables.MA_KHOA_THIEN;
				if (Utility.Int32Dbnull(this.objLuotkham.Noitru, 0) <= 0)
				{
					if (this.ObjRegExam != null)
					{
						if (this.ObjRegExam.KhamNgoaigio == 1)
						{
							text = "KYC";
						}
					}
					else if (THU_VIEN_CHUNG.IsNgoaiGio())
					{
						text = "KYC";
					}
				}
				else
				{
					text = (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_GIACLS", false) ?? text);
				}
				this._mDtqheCamchidinhClsChungphieu = globalVariables.gv_dtDmucQheCamCLSChungPhieu;
				this.m_dtDanhsachDichvuCLS = this.CHIDINH_CANLAMSANG.LaydanhsachCLS_chidinh(this.objLuotkham.MaDoituongKcb, this.objLuotkham.TrangthaiNoitru, Utility.ByteDbnull(this.objLuotkham.GiayBhyt, 0), -1, Utility.Int32Dbnull(this.objLuotkham.DungTuyen.Value, 0), text, this.nhomchidinh);
				if (!this.m_dtDanhsachDichvuCLS.Columns.Contains(KcbChidinhclsChitiet.Columns.SoLuong))
				{
					this.m_dtDanhsachDichvuCLS.Columns.Add(KcbChidinhclsChitiet.Columns.SoLuong, typeof(int));
				}
				if (!this.m_dtDanhsachDichvuCLS.Columns.Contains("ten_donvitinh"))
				{
					this.m_dtDanhsachDichvuCLS.Columns.Add("ten_donvitinh", typeof(string));
				}
				this.m_dtDanhsachDichvuCLS.AcceptChanges();
				Utility.SetDataSourceForDataGridEx(this.grdServiceDetail, this.m_dtDanhsachDichvuCLS, false, true, "", "");
				GridEXColumn gridExColumn = this.grdServiceDetail.RootTable.Columns["stt_hthi_dichvu"];
				GridEXColumn gridExColumn2 = this.grdServiceDetail.RootTable.Columns["stt_hthi_chitiet"];
				Utility.SetGridEXSortKey(this.grdServiceDetail, gridExColumn, Janus.Windows.GridEX.SortOrder.Ascending);
				Utility.SetGridEXSortKey(this.grdServiceDetail, gridExColumn2, Janus.Windows.GridEX.SortOrder.Ascending);
				this.m_dtDanhsachDichvuCLS_org = this.m_dtDanhsachDichvuCLS.Copy();
				this.txtFilterName.Focus();
				this.txtFilterName.SelectAll();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi trong quá trình load thông tin :" + ex.Message);
			}
		}

		// Token: 0x0600179E RID: 6046 RVA: 0x002E3908 File Offset: 0x002E1B08
		private void mnuTuTuc_Click(object sender, EventArgs e)
		{
			try
			{
				byte b = (byte)this.grdAssignDetail.CurrentRow.Cells["tu_tuc"].Value;
				if (b == 1)
				{
					this.grdAssignDetail.CurrentRow.BeginEdit();
					this.grdAssignDetail.CurrentRow.Cells["tu_tuc"].Value = 0;
					this.grdAssignDetail.CurrentRow.EndEdit();
				}
				else
				{
					this.grdAssignDetail.CurrentRow.BeginEdit();
					this.grdAssignDetail.CurrentRow.Cells["tu_tuc"].Value = 1;
					this.grdAssignDetail.CurrentRow.EndEdit();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x002E3A0C File Offset: 0x002E1C0C
		private void ChangeMenu(GridEXRow row)
		{
			this.mnuTuTuc.Text = ((Utility.GetValueFromGridColumn(row, KcbThanhtoanChitiet.Columns.TuTuc) == "1") ? "Giá đối tượng" : "Tự túc");
			this.mnuTuTuc.Tag = Utility.GetValueFromGridColumn(row, KcbThanhtoanChitiet.Columns.TuTuc);
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x002E3A61 File Offset: 0x002E1C61
		private void grdAssignDetail_SelectionChanged(object sender, EventArgs e)
		{
			this.ChangeMenu(this.grdAssignDetail.CurrentRow);
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x002E3A78 File Offset: 0x002E1C78
		private void cmdluuchandoan_Click(object sender, EventArgs e)
		{
			if (!Utility.Coquyen("quyen_khamtatcacacphong_ngoaitru") && Utility.Int16Dbnull(this.ObjRegExam.IdPhongkham) != Utility.Int16Dbnull(globalVariables.IdPhongNhanvien))
			{
				Utility.ShowMsg("Bệnh nhân không thuộc phòng khám này. \n Người dùng không được phân quyền khám tất cả các phòng!", "Thông báo");
			}
			else
			{
				this.cmdluuchandoan.Enabled = false;
				ActionResult actionResult = this._KCB_THAMKHAM.LuuHoibenhvaChandoan(this.TaoDulieuChandoanKetluan(), null, false);
				if (actionResult == ActionResult.Success)
				{
					this._KcbChandoanKetluan.IsNew = false;
					this._KcbChandoanKetluan.MarkOld();
				}
				Thread.Sleep(2000);
				this.cmdluuchandoan.Enabled = true;
			}
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x002E3B38 File Offset: 0x002E1D38
		private KcbChandoanKetluan TaoDulieuChandoanKetluan()
		{
			KcbChandoanKetluan result;
			try
			{
				SqlQuery sqlQuery = new Select().From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.Columns.IdKham).IsEqualTo(Utility.Int32Dbnull(this.txtidkham.Text, -1));
				this._KcbChandoanKetluan = new KcbChandoanKetluan();
				if (this._KcbChandoanKetluan == null || sqlQuery.GetRecordCount() <= 0)
				{
					this._KcbChandoanKetluan.IsNew = true;
					this._KcbChandoanKetluan.IdChandoan = -1L;
					this._KcbChandoanKetluan.NgayTao = globalVariables.SysDate;
					this._KcbChandoanKetluan.NguoiTao = globalVariables.UserName;
				}
				else
				{
					KcbChandoanKetluan kcbChandoanKetluan = sqlQuery.ExecuteSingle<KcbChandoanKetluan>();
					this._KcbChandoanKetluan.IsNew = false;
					this._KcbChandoanKetluan.MarkOld();
					this._KcbChandoanKetluan.IdChandoan = Utility.Int64Dbnull(kcbChandoanKetluan.IdChandoan, -1);
					this._KcbChandoanKetluan.NguoiSua = globalVariables.UserName;
					this._KcbChandoanKetluan.NgaySua = new DateTime?(globalVariables.SysDate);
					this._KcbChandoanKetluan.IpMaysua = globalVariables.gv_strIPAddress;
				}
				this._KcbChandoanKetluan.IdKham = Utility.Int64Dbnull(this.ObjRegExam.IdKham, -1);
				this._KcbChandoanKetluan.MaLuotkham = Utility.sDbnull(this.objLuotkham.MaLuotkham, "");
				this._KcbChandoanKetluan.IdBenhnhan = Utility.Int64Dbnull(this.objLuotkham.IdBenhnhan, "-1");
				this._KcbChandoanKetluan.MabenhChinh = "";
				this._KcbChandoanKetluan.MotaBenhchinh = "";
				this._KcbChandoanKetluan.Nhommau = "";
				this._KcbChandoanKetluan.Nhietdo = "";
				this._KcbChandoanKetluan.Huyetap = "";
				this._KcbChandoanKetluan.Mach = "";
				this._KcbChandoanKetluan.Nhiptim = "";
				this._KcbChandoanKetluan.Nhiptho = "";
				this._KcbChandoanKetluan.Chieucao = "";
				this._KcbChandoanKetluan.Cannang = "";
				this._KcbChandoanKetluan.HuongDieutri = "";
				this._KcbChandoanKetluan.SongayDieutri = new short?(0);
				this._KcbChandoanKetluan.SoNgayhen = new short?(0);
				this._KcbChandoanKetluan.Ketluan = "";
				this._KcbChandoanKetluan.NhanXet = "";
				this._KcbChandoanKetluan.ChedoDinhduong = "";
				this._KcbChandoanKetluan.ChisoIbm = new decimal?(0m);
				this._KcbChandoanKetluan.ThilucMp = "";
				this._KcbChandoanKetluan.ThilucMt = "";
				this._KcbChandoanKetluan.NhanapMp = "";
				this._KcbChandoanKetluan.NhanapMt = "";
				if (Utility.Int16Dbnull(this.txtBacsi.MyID, -1) > 0)
				{
					this._KcbChandoanKetluan.IdBacsikham = Utility.Int16Dbnull(this.txtBacsi.MyID);
				}
				else
				{
					this._KcbChandoanKetluan.IdBacsikham = globalVariables.gv_intIDNhanvien;
				}
				if (this.ObjRegExam != null)
				{
					this._KcbChandoanKetluan.IdKhoanoitru = new int?(Utility.Int32Dbnull(this.ObjRegExam.IdKhoakcb, -1));
					this._KcbChandoanKetluan.IdPhongkham = new int?(Utility.Int32Dbnull(this.ObjRegExam.IdPhongkham, -1));
					DmucKhoaphong dmucKhoaphong = ReadOnlyRecord<DmucKhoaphong>.FetchByID(Utility.Int32Dbnull(this.ObjRegExam.IdPhongkham, -1));
					if (dmucKhoaphong != null)
					{
						this._KcbChandoanKetluan.TenPhongkham = Utility.sDbnull(dmucKhoaphong.TenKhoaphong, "");
					}
				}
				else
				{
					this._KcbChandoanKetluan.IdKhoanoitru = new int?((int)globalVariables.idKhoatheoMay);
					this._KcbChandoanKetluan.IdPhongkham = new int?((int)globalVariables.idKhoatheoMay);
				}
				this._KcbChandoanKetluan.NgayChandoan = this.dtRegDate.Value;
				this._KcbChandoanKetluan.Ketluan = "";
				this._KcbChandoanKetluan.Chandoan = this.txtChanDoan.Text;
				this._KcbChandoanKetluan.ChandoanKemtheo = "";
				this._KcbChandoanKetluan.IdPhieudieutri = new long?(-1L);
				this._KcbChandoanKetluan.Noitru = 0;
				result = this._KcbChandoanKetluan;
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x04002740 RID: 10048
		private readonly Logger log;

		// Token: 0x04002741 RID: 10049
		private int CurrentRowIndex = -1;

		// Token: 0x04002742 RID: 10050
		public int Exam_ID = -1;

		// Token: 0x04002743 RID: 10051
		private decimal BHYT_PTRAM_TRAITUYENNOITRU = 0m;

		// Token: 0x04002744 RID: 10052
		private string Help = "";

		// Token: 0x04002745 RID: 10053
		private KCB_CHIDINH_CANLAMSANG CHIDINH_CANLAMSANG = new KCB_CHIDINH_CANLAMSANG();

		// Token: 0x04002746 RID: 10054
		private KCB_THAMKHAM __THAMKHAM = new KCB_THAMKHAM();

		// Token: 0x04002747 RID: 10055
		private int ServiceDetail_Id;

		// Token: 0x04002748 RID: 10056
		private bool m_blnAllowSelectionChanged = false;

		// Token: 0x04002749 RID: 10057
		private ActionResult actionResult = ActionResult.Error;

		// Token: 0x0400274A RID: 10058
		public bool m_blnCancel = true;

		// Token: 0x0400274B RID: 10059
		public bool AutoAddAfterCheck = false;

		// Token: 0x0400274C RID: 10060
		private bool isSaved;

		// Token: 0x0400274D RID: 10061
		private int lastIndex;

		// Token: 0x0400274E RID: 10062
		private char lastKey;

		// Token: 0x0400274F RID: 10063
		private DataTable m_dtChitietPhieuCLS = new DataTable();

		// Token: 0x04002750 RID: 10064
		private DataTable m_dtReport = new DataTable();

		// Token: 0x04002751 RID: 10065
		public DataTable m_dtDanhsachDichvuCLS = new DataTable();

		// Token: 0x04002752 RID: 10066
		public DataTable m_dtDanhsachDichvuCLS_org = new DataTable();

		// Token: 0x04002753 RID: 10067
		public action m_eAction = action.Insert;

		// Token: 0x04002754 RID: 10068
		private bool neverFound = true;

		// Token: 0x04002755 RID: 10069
		public KcbLuotkham objLuotkham;

		// Token: 0x04002756 RID: 10070
		public KcbDanhsachBenhnhan objBenhnhan;

		// Token: 0x04002757 RID: 10071
		public DataTable p_AssignInfo;

		// Token: 0x04002758 RID: 10072
		private string rowFilter = "1=1";

		// Token: 0x04002759 RID: 10073
		private string strQuestion = "";

		// Token: 0x0400275A RID: 10074
		private int v_AssignId = -1;

		// Token: 0x0400275B RID: 10075
		private string nhomchidinh = "";

		// Token: 0x0400275C RID: 10076
		private byte kieu_chidinh = 0;

		// Token: 0x0400275D RID: 10077
		private bool _hasLoadPrintType = false;

		// Token: 0x0400275E RID: 10078
		private int ID_Goi_Dvu = -1;

		// Token: 0x0400275F RID: 10079
		private DataTable _mDtqheCamchidinhClsChungphieu = new DataTable();

		// Token: 0x04002760 RID: 10080
		private readonly KCB_THAMKHAM _KCB_THAMKHAM = new KCB_THAMKHAM();

		// Token: 0x04002761 RID: 10081
		private KcbChandoanKetluan _KcbChandoanKetluan;
	}
}
