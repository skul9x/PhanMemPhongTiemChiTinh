using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using NLog;
using SubSonic;
using SubSonic.Sugar;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000BF RID: 191
	public partial class frm_themmoi_nhomcls : Form
	{
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000FCE RID: 4046 RVA: 0x001ECF34 File Offset: 0x001EB134
		// (remove) Token: 0x06000FCF RID: 4047 RVA: 0x001ECF70 File Offset: 0x001EB170
		public event frm_themmoi_nhomcls.OnActionSuccess _OnActionSuccess;

		// Token: 0x06000FD0 RID: 4048 RVA: 0x001ECFAC File Offset: 0x001EB1AC
		public frm_themmoi_nhomcls(string nhomchidinh)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
			this.nhomchidinh = nhomchidinh;
			this.log = LogManager.GetCurrentClassLogger();
			this.chkChiDinhNhanh.Visible = globalVariables.IsAdmin;
			if (globalVariables.gv_UserAcceptDeleted)
			{
				this.FormatUserNhapChiDinh();
			}
			this.CauHinh();
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x001ED0E0 File Offset: 0x001EB2E0
		private void InitEvents()
		{
			base.Load += this.frm_themmoi_nhomcls_Load;
			base.KeyDown += this.frm_themmoi_nhomcls_KeyDown;
			base.FormClosing += this.frm_themmoi_nhomcls_FormClosing;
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
			this.cmdCauHinh.Click += this.cmdCauHinh_Click;
			this.chkChiDinhNhanh.CheckedChanged += this.chkChiDinhNhanh_CheckedChanged;
			this.txtLoainhom._OnShowData += this.txtLoainhom__OnShowData;
			this.cmdExit.Click += this.cmdExit_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			this.cmdDelete.Click += this.cmdDelete_Click;
			this.mnuDelete.Click += this.mnuDelete_Click;
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x001ED338 File Offset: 0x001EB538
		private void txtLoainhom__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLoainhom.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtLoainhom.myCode;
				this.txtLoainhom.Init();
				this.txtLoainhom.SetCode(myCode);
				this.txtLoainhom.Focus();
			}
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x001ED39C File Offset: 0x001EB59C
		private void grdAssignDetail_KeyDown(object sender, KeyEventArgs e)
		{
			if ((e.Control && e.KeyCode == Keys.Delete) || e.KeyCode == Keys.Delete)
			{
				this.mnuDelete_Click(this.mnuDelete, new EventArgs());
			}
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x001ED3E4 File Offset: 0x001EB5E4
		private void CauHinh()
		{
			if (PropertyLib._ThamKhamProperties != null)
			{
				this.chkChiDinhNhanh.Checked = PropertyLib._ThamKhamProperties.Chidinhnhanh;
			}
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x001ED418 File Offset: 0x001EB618
		private void frm_themmoi_nhomcls_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (this.grdAssignDetail.RowCount > 0)
			{
				if (!this.isSaved)
				{
					if (this.m_dtChitietNhom.Select("NoSave=1").Length > 0)
					{
						if (Utility.AcceptQuestion("Bạn đã thêm mới một số chỉ định chi tiết vào nhóm mà chưa nhấn Ghi.\nBạn nhấn yes để hệ thống tự động lưu thông tin.\nNhấn No để hủy bỏ các chỉ định vừa thêm mới.", "Thông báo", true))
						{
							this.cmdSave.PerformClick();
						}
					}
				}
			}
			this.SaveCauHinh();
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x001ED494 File Offset: 0x001EB694
		private void SaveCauHinh()
		{
			if (PropertyLib._ThamKhamProperties != null)
			{
				PropertyLib._ThamKhamProperties.Chidinhnhanh = this.chkChiDinhNhanh.Checked;
				PropertyLib.SaveProperty(PropertyLib._ThamKhamProperties);
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x001ED4DC File Offset: 0x001EB6DC
		private void FormatUserNhapChiDinh()
		{
			try
			{
				GridEXColumn column = this.grdAssignDetail.RootTable.Columns[DmucNhomcanlamsangChitiet.Columns.NguoiTao];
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

		// Token: 0x06000FD8 RID: 4056 RVA: 0x001ED594 File Offset: 0x001EB794
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x001ED5A0 File Offset: 0x001EB7A0
		private void frm_themmoi_nhomcls_Load(object sender, EventArgs e)
		{
			try
			{
				this.txtLoainhom.Init();
				DataBinding.BindDataCombobox(this.cboDichVu, THU_VIEN_CHUNG.LayThongTinDichVuCLS(this.nhomchidinh), DmucDichvucl.Columns.IdDichvu, DmucDichvucl.Columns.TenDichvu, "Lọc thông tin theo loại dịch vụ", false);
				this.InitData();
				this.GetData();
				if (this.m_eAction == action.Insert)
				{
					this.txtManhom.Focus();
				}
				else
				{
					this.txtFilterName.Focus();
				}
			}
			catch
			{
			}
			finally
			{
				this.v_AssignId = Utility.Int32Dbnull(this.txtId.Text, -1);
			}
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x001ED664 File Offset: 0x001EB864
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValidDataXoaCLS())
				{
					foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
					{
						long idChitiet = Utility.Int64Dbnull(gridEXRow.Cells[DmucNhomcanlamsangChitiet.Columns.IdChitiet].Value, -1);
						this.CHIDINH_CANLAMSANG.XoaCLSChitietKhoinhom(idChitiet);
						gridEXRow.Delete();
						this.grdAssignDetail.UpdateData();
						this.grdAssignDetail.Refresh();
						this.m_dtChitietNhom.AcceptChanges();
					}
					this.m_blnCancel = false;
					this.ModifyCommand();
					this.ModifyButtonCommand();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x001ED738 File Offset: 0x001EB938
		private bool IsValidDataXoaCLS()
		{
			bool result;
			if (this.grdAssignDetail.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải thực hiện chọn một chi tiết cận lâm sàng cần xóa khỏi nhóm", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdAssignDetail.Focus();
				result = false;
			}
			else
			{
				if (!globalVariables.IsAdmin)
				{
					foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
					{
						int num = Utility.Int32Dbnull(gridEXRow.Cells[DmucNhomcanlamsangChitiet.Columns.IdChitiet].Value, -1);
						SqlQuery sqlQuery = new Select().From(DmucNhomcanlamsangChitiet.Schema).Where(DmucNhomcanlamsangChitiet.Columns.IdChitiet).IsEqualTo(num).And(DmucNhomcanlamsangChitiet.Columns.NguoiTao).IsNotEqualTo(globalVariables.UserName);
						if (sqlQuery.GetRecordCount() > 0)
						{
							Utility.ShowMsg("Trong các dịch vụ cận lâm sàng bạn chọn xóa, có một số dịch vụ được thêm bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các dịch vụ do chính bạn thêm vào nhóm để thực hiện xóa");
							return false;
						}
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x001ED84C File Offset: 0x001EBA4C
		private bool IsValidDataXoaCLS_Selected()
		{
			bool result;
			if (this.grdAssignDetail.RowCount <= 0 || this.grdAssignDetail.CurrentRow.RowType != RowType.Record)
			{
				Utility.ShowMsg("Bạn phải thực hiện chọn một chi tiết cận lâm sàng cần xóa khỏi nhóm", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdAssignDetail.Focus();
				result = false;
			}
			else
			{
				if (!globalVariables.IsAdmin)
				{
					int num = Utility.Int32Dbnull(this.grdAssignDetail.CurrentRow.Cells[DmucNhomcanlamsangChitiet.Columns.IdChitiet].Value, -1);
					SqlQuery sqlQuery = new Select().From(DmucNhomcanlamsangChitiet.Schema).Where(DmucNhomcanlamsangChitiet.Columns.IdChitiet).IsEqualTo(num).And(DmucNhomcanlamsangChitiet.Columns.NguoiTao).IsNotEqualTo(globalVariables.UserName);
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Trong các dịch vụ cận lâm sàng bạn chọn xóa, có một số dịch vụ được thêm bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các dịch vụ do chính bạn thêm vào nhóm để thực hiện xóa");
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x001ED944 File Offset: 0x001EBB44
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.IsValidData())
			{
				this.isSaved = true;
				this.SetSaveStatus();
				this.PerformAction();
			}
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x001ED974 File Offset: 0x001EBB74
		private bool IsValidData()
		{
			bool result;
			if (Utility.DoTrim(this.txtManhom.Text) == "")
			{
				Utility.SetMsg(this.uiStatusBar1.Panels["lblStatus"], "Bạn cần nhập mã nhóm chỉ định", true);
				this.txtManhom.Focus();
				result = false;
			}
			else if (Utility.DoTrim(this.txtTennhom.Text) == "")
			{
				Utility.SetMsg(this.uiStatusBar1.Panels["lblStatus"], "Bạn cần nhập tên nhóm chỉ định", true);
				this.txtTennhom.Focus();
				result = false;
			}
			else if (Utility.DoTrim(this.txtLoainhom.myCode) == "-1")
			{
				Utility.SetMsg(this.uiStatusBar1.Panels["lblStatus"], "Bạn cần chọn loại nhóm chỉ định", true);
				this.txtLoainhom.Focus();
				result = false;
			}
			else if (this.grdAssignDetail.RowCount <= 0)
			{
				Utility.ShowMsg("Bạn cần chọn ít nhất một dịch vụ cận lâm sàng vào nhóm", "Thông báo", MessageBoxIcon.Exclamation);
				this.cmdSave.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000FDF RID: 4063 RVA: 0x001EDABC File Offset: 0x001EBCBC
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
			}
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x001EDB3C File Offset: 0x001EBD3C
		private void PerformAction()
		{
			try
			{
				Utility.EnableButton(this.cmdSave, false);
				switch (this.m_eAction)
				{
				case action.Insert:
					this.InsertDataCLS();
					break;
				case action.Update:
					this.UpdateDataCLS();
					break;
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.m_blnCancel = false;
				this.ModifyCommand();
				Utility.EnableButton(this.cmdSave, true);
			}
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x001EDBC8 File Offset: 0x001EBDC8
		private void InsertDataCLS()
		{
			DmucNhomcanlamsang dmucNhomcanlamsang = this.TaoDmucNhomcanlamsang();
			this.actionResult = this.CHIDINH_CANLAMSANG.ThemnhomChidinhCLS(dmucNhomcanlamsang, this.TaoDmucNhomcanlamsangChitiet());
			ActionResult actionResult = this.actionResult;
			if (actionResult != ActionResult.Error)
			{
				if (actionResult == ActionResult.Success)
				{
					if (dmucNhomcanlamsang != null)
					{
						this.txtId.Text = Utility.sDbnull(dmucNhomcanlamsang.Id);
						this.txtManhom.Text = Utility.sDbnull(dmucNhomcanlamsang.MaNhom);
						this.txtTennhom.Text = Utility.sDbnull(dmucNhomcanlamsang.TenNhom);
						this.txtMotathem.Text = Utility.sDbnull(dmucNhomcanlamsang.MotaThem);
						this.Themmoinhom(dmucNhomcanlamsang);
						if (this._OnActionSuccess != null)
						{
							this._OnActionSuccess();
						}
					}
					this.m_eAction = action.Update;
					this.m_blnCancel = false;
					base.Close();
				}
			}
			else
			{
				Utility.ShowMsg("Lỗi trong quá trình thêm mới thông tin", "Thông báo", MessageBoxIcon.Hand);
			}
			Utility.EnableButton(this.cmdSave, true);
			this.ModifyCommand();
		}

		// Token: 0x06000FE2 RID: 4066 RVA: 0x001EDCDC File Offset: 0x001EBEDC
		private void Themmoinhom(DmucNhomcanlamsang objDmucNhomcanlamsangs)
		{
			DataRow dataRow = this.m_dtNhom.NewRow();
			dataRow[DmucNhomcanlamsang.Columns.Id] = objDmucNhomcanlamsangs.Id;
			dataRow[DmucNhomcanlamsang.Columns.MaNhom] = objDmucNhomcanlamsangs.MaNhom;
			dataRow[DmucNhomcanlamsang.Columns.TenNhom] = objDmucNhomcanlamsangs.TenNhom;
			dataRow[DmucNhomcanlamsang.Columns.MaLoainhom] = objDmucNhomcanlamsangs.MaLoainhom;
			dataRow[DmucNhomcanlamsang.Columns.MotaThem] = objDmucNhomcanlamsangs.MotaThem;
			dataRow["ten_loainhom"] = this.txtLoainhom.Text;
			dataRow[DmucNhomcanlamsang.Columns.NguoiTao] = objDmucNhomcanlamsangs.NguoiTao;
			dataRow[DmucNhomcanlamsang.Columns.NgayTao] = objDmucNhomcanlamsangs.NgayTao;
			this.m_dtNhom.Rows.Add(dataRow);
		}

		// Token: 0x06000FE3 RID: 4067 RVA: 0x001EDDA8 File Offset: 0x001EBFA8
		private void CapnhatNhom(DmucNhomcanlamsang objDmucNhomcanlamsangs)
		{
			DataRow[] array = this.m_dtNhom.Select(DmucNhomcanlamsang.Columns.Id + "=" + objDmucNhomcanlamsangs.Id);
			if (array.Length > 0)
			{
				array[0][DmucNhomcanlamsang.Columns.MaNhom] = objDmucNhomcanlamsangs.MaNhom;
				array[0][DmucNhomcanlamsang.Columns.TenNhom] = objDmucNhomcanlamsangs.TenNhom;
				array[0][DmucNhomcanlamsang.Columns.MaLoainhom] = objDmucNhomcanlamsangs.MaLoainhom;
				array[0][DmucNhomcanlamsang.Columns.MotaThem] = objDmucNhomcanlamsangs.MotaThem;
				array[0]["ten_loainhom"] = this.txtLoainhom.Text;
				array[0][DmucNhomcanlamsang.Columns.NguoiSua] = objDmucNhomcanlamsangs.NguoiSua;
				array[0][DmucNhomcanlamsang.Columns.NgaySua] = objDmucNhomcanlamsangs.NgaySua;
				this.m_dtNhom.AcceptChanges();
			}
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x001EDE90 File Offset: 0x001EC090
		private void modifyRegions()
		{
			this.pnlQuickSearch.Height = 0;
			this.pnlLeft.Width = 0;
			this.cmdSave.Visible = false;
			this.cmdDelete.Visible = false;
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x001EDEC8 File Offset: 0x001EC0C8
		private void UpdateDataCLS()
		{
			DmucNhomcanlamsang dmucNhomcanlamsang = this.TaoDmucNhomcanlamsang();
			this.actionResult = this.CHIDINH_CANLAMSANG.CapnhatnhomchidinhCLS(dmucNhomcanlamsang, this.TaoDmucNhomcanlamsangChitiet());
			ActionResult actionResult = this.actionResult;
			if (actionResult != ActionResult.Error)
			{
				if (actionResult == ActionResult.Success)
				{
					this.CapnhatNhom(dmucNhomcanlamsang);
					if (this._OnActionSuccess != null)
					{
						this._OnActionSuccess();
					}
					this.m_blnCancel = false;
					base.Close();
				}
			}
			else
			{
				Utility.ShowMsg("Lỗi trong quá trình sửa mới thông tin", "Thông báo", MessageBoxIcon.Hand);
			}
			Utility.EnableButton(this.cmdSave, true);
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x001EDF58 File Offset: 0x001EC158
		private DmucNhomcanlamsang TaoDmucNhomcanlamsang()
		{
			DmucNhomcanlamsang dmucNhomcanlamsang = new DmucNhomcanlamsang();
			if (this.m_eAction == action.Insert)
			{
				dmucNhomcanlamsang = new DmucNhomcanlamsang();
				dmucNhomcanlamsang.IsNew = true;
				dmucNhomcanlamsang.NguoiTao = globalVariables.UserName;
				dmucNhomcanlamsang.NgayTao = globalVariables.SysDate;
			}
			else
			{
				dmucNhomcanlamsang = ReadOnlyRecord<DmucNhomcanlamsang>.FetchByID((int)Utility.Int16Dbnull(this.txtId.Text, -1));
				dmucNhomcanlamsang.IsNew = false;
				dmucNhomcanlamsang.MarkOld();
				dmucNhomcanlamsang.IsLoaded = true;
				dmucNhomcanlamsang.NguoiSua = globalVariables.UserName;
				dmucNhomcanlamsang.NgaySua = new DateTime?(globalVariables.SysDate);
			}
			dmucNhomcanlamsang.MaNhom = Utility.DoTrim(this.txtManhom.Text);
			dmucNhomcanlamsang.TenNhom = Utility.DoTrim(this.txtTennhom.Text);
			dmucNhomcanlamsang.MaLoainhom = Utility.DoTrim(this.txtLoainhom.myCode);
			dmucNhomcanlamsang.MotaThem = Utility.DoTrim(this.txtMotathem.Text);
			return dmucNhomcanlamsang;
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x001EE05C File Offset: 0x001EC25C
		private List<DmucNhomcanlamsangChitiet> TaoDmucNhomcanlamsangChitiet()
		{
			List<DmucNhomcanlamsangChitiet> list = new List<DmucNhomcanlamsangChitiet>();
			foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetDataRows())
			{
				if (gridEXRow.RowType == RowType.Record)
				{
					DmucNhomcanlamsangChitiet dmucNhomcanlamsangChitiet = new DmucNhomcanlamsangChitiet();
					int num = Utility.Int32Dbnull(gridEXRow.Cells[DmucNhomcanlamsangChitiet.Columns.IdChitiet].Value, -1);
					if (num > 0)
					{
						dmucNhomcanlamsangChitiet = ReadOnlyRecord<DmucNhomcanlamsangChitiet>.FetchByID(num);
						dmucNhomcanlamsangChitiet.IsLoaded = true;
						dmucNhomcanlamsangChitiet.IsNew = false;
						dmucNhomcanlamsangChitiet.MarkOld();
					}
					else
					{
						dmucNhomcanlamsangChitiet = new DmucNhomcanlamsangChitiet();
						dmucNhomcanlamsangChitiet.IsNew = true;
					}
					dmucNhomcanlamsangChitiet.IdNhom = Utility.Int16Dbnull(this.txtId.Text, -1);
					dmucNhomcanlamsangChitiet.IdDichvu = (int)Utility.Int16Dbnull(gridEXRow.Cells[DmucNhomcanlamsangChitiet.Columns.IdDichvu].Value, -1);
					dmucNhomcanlamsangChitiet.IdChitietdichvu = (int)Utility.Int16Dbnull(gridEXRow.Cells[DmucNhomcanlamsangChitiet.Columns.IdChitietdichvu].Value, -1);
					dmucNhomcanlamsangChitiet.SoLuong = (int)Utility.Int16Dbnull(gridEXRow.Cells[DmucNhomcanlamsangChitiet.Columns.SoLuong].Value, 1);
					if (num <= 0)
					{
						dmucNhomcanlamsangChitiet.NguoiTao = globalVariables.UserName;
						dmucNhomcanlamsangChitiet.NgayTao = globalVariables.SysDate;
					}
					list.Add(dmucNhomcanlamsangChitiet);
				}
			}
			return list;
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x001EE1E7 File Offset: 0x001EC3E7
		private void grdAssignDetail_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
			this.ModifyButtonCommand();
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x001EE1F4 File Offset: 0x001EC3F4
		private void frm_themmoi_nhomcls_KeyDown(object sender, KeyEventArgs e)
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
				if (e.KeyCode == Keys.F11)
				{
					Utility.ShowMsg(base.ActiveControl.Name);
				}
				if (e.KeyCode == Keys.A && e.Control)
				{
					this.ThemchitietChidinhvaonhom();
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
					this.txtFilterName.Focus();
					this.txtFilterName.SelectAll();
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

		// Token: 0x06000FEA RID: 4074 RVA: 0x001EE384 File Offset: 0x001EC584
		private void txtFilterName_TextChanged(object sender, EventArgs e)
		{
			this.FilterCLS();
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x001EE390 File Offset: 0x001EC590
		private void txtFilterName_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return || e.KeyCode == Keys.Down)
			{
				Utility.focusCell(this.grdServiceDetail, DmucDichvucl.Columns.TenDichvu);
			}
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x001EE3D0 File Offset: 0x001EC5D0
		private void FilterCLS()
		{
			try
			{
				this.m_blnAllowSelectionChanged = false;
				this.rowFilter = "1=1";
				if (!string.IsNullOrEmpty(this.txtFilterName.Text))
				{
					string text = Utility.DoTrim(this.txtFilterName.Text.ToUpper());
					int length = this.m_dtDmucDichvuCLS.Select(DmucDichvucl.Columns.MaDichvu + " ='" + text + "'").GetLength(0);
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
				this.m_dtDmucDichvuCLS.DefaultView.RowFilter = "1=1";
				this.m_dtDmucDichvuCLS.DefaultView.RowFilter = this.rowFilter;
				this.m_dtDmucDichvuCLS.AcceptChanges();
				this.grdServiceDetail.Refresh();
				Application.DoEvents();
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("loi trong qua trinh loc thong tin ", argument);
				this.rowFilter = "1=2";
			}
			finally
			{
				this.m_blnAllowSelectionChanged = true;
			}
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x001EE57C File Offset: 0x001EC77C
		private void ThemchitietChidinhvaonhom()
		{
			this.resetNewItem();
			this.AddDetail();
			this.uncheckItems();
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x001EE594 File Offset: 0x001EC794
		private void resetNewItem()
		{
			if (this.m_dtChitietNhom != null && this.m_dtChitietNhom.Columns.Contains("isnew"))
			{
				foreach (object obj in this.m_dtChitietNhom.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["isnew"] = 0;
				}
				this.m_dtChitietNhom.AcceptChanges();
			}
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x001EE63C File Offset: 0x001EC83C
		private void SetSaveStatus()
		{
			if (this.m_dtChitietNhom != null && this.m_dtChitietNhom.Columns.Contains("isnew"))
			{
				foreach (object obj in this.m_dtChitietNhom.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["NoSave"] = 0;
				}
				this.m_dtChitietNhom.AcceptChanges();
			}
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x001EE71C File Offset: 0x001EC91C
		private void AddDetail()
		{
			try
			{
				this.isSaved = false;
				bool flag = false;
				GridEXRow[] checkedRows = this.grdServiceDetail.GetCheckedRows();
				GridEXRow[] array = checkedRows;
				for (int i = 0; i < array.Length; i++)
				{
					GridEXRow gridEXRow = array[i];
					int IdChitietdichvu = Utility.Int32Dbnull(gridEXRow.Cells[DmucNhomcanlamsangChitiet.Columns.IdChitietdichvu].Value, -1);
					EnumerableRowCollection<DataRow> source = from DataRow loz in this.m_dtChitietNhom.AsEnumerable()
					where Utility.Int32Dbnull(loz[DmucNhomcanlamsangChitiet.Columns.IdChitietdichvu], -1) == IdChitietdichvu
					select loz;
					if (source.Count<DataRow>() <= 0)
					{
						DataRow dataRow = this.m_dtChitietNhom.NewRow();
						dataRow[DmucNhomcanlamsangChitiet.Columns.IdChitiet] = -1;
						dataRow["stt_hthi_dichvu"] = Utility.Int32Dbnull(gridEXRow.Cells["stt_hthi_dichvu"].Value, -1);
						dataRow["stt_hthi_chitiet"] = Utility.Int32Dbnull(gridEXRow.Cells["stt_hthi_chitiet"].Value, -1);
						dataRow[DmucNhomcanlamsangChitiet.Columns.IdNhom] = this.v_AssignId;
						dataRow[DmucNhomcanlamsangChitiet.Columns.IdDichvu] = Utility.Int32Dbnull(gridEXRow.Cells[DmucDichvuclsChitiet.Columns.IdDichvu].Value, -1);
						dataRow[DmucNhomcanlamsangChitiet.Columns.IdChitietdichvu] = Utility.Int32Dbnull(gridEXRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value, -1);
						dataRow["IsNew"] = 1;
						dataRow["NoSave"] = 1;
						dataRow["IsLocked"] = 0;
						dataRow[DmucNhomcanlamsangChitiet.Columns.SoLuong] = Utility.Int32Dbnull(gridEXRow.Cells[DmucNhomcanlamsangChitiet.Columns.SoLuong].Value, 1);
						dataRow[DmucDichvucl.Columns.TenDichvu] = Utility.sDbnull(gridEXRow.Cells[DmucDichvucl.Columns.TenDichvu].Value, "");
						dataRow[DmucDichvuclsChitiet.Columns.TenChitietdichvu] = Utility.sDbnull(gridEXRow.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value, "");
						dataRow[DmucNhomcanlamsangChitiet.Columns.NguoiTao] = globalVariables.UserName;
						dataRow[DmucNhomcanlamsangChitiet.Columns.NgayTao] = globalVariables.SysDate;
						this.m_dtChitietNhom.Rows.Add(dataRow);
						if (!flag)
						{
							Utility.GonewRowJanus(this.grdAssignDetail, DmucNhomcanlamsangChitiet.Columns.IdChitietdichvu, Utility.sDbnull(dataRow[DmucNhomcanlamsangChitiet.Columns.IdChitietdichvu], "0"));
							flag = true;
						}
					}
				}
				this.m_dtChitietNhom.AcceptChanges();
				this.m_dtDmucDichvuCLS.AcceptChanges();
				this.ModifyButtonCommand();
			}
			catch (Exception ex)
			{
			}
			finally
			{
			}
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x001EEA64 File Offset: 0x001ECC64
		private void ModifyButtonCommand()
		{
			this.cmdDelete.Enabled = (this.grdAssignDetail.GetCheckedRows().Length > 0);
			this.cmdSave.Enabled = (this.grdAssignDetail.RowCount > 0);
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x001EEA9D File Offset: 0x001ECC9D
		private void cmdSearchKhoa_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x001EEAA0 File Offset: 0x001ECCA0
		private void uncheckItems()
		{
			if (this.grdServiceDetail.RowCount > 0)
			{
				try
				{
					foreach (GridEXRow gridEXRow in this.grdServiceDetail.GetCheckedRows())
					{
						gridEXRow.IsChecked = false;
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x001EEB0C File Offset: 0x001ECD0C
		private void grdServiceDetail_KeyDown(object sender, KeyEventArgs e)
		{
			if (this.grdServiceDetail.Focused)
			{
				if (e.KeyCode == Keys.Return)
				{
					this.ThemchitietChidinhvaonhom();
					this.txtFilterName.SelectAll();
					this.txtFilterName.Focus();
				}
				else if (e.KeyCode == Keys.Space && Utility.sDbnull(this.grdServiceDetail.CurrentColumn.Key, "") != "colCHON")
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

		// Token: 0x06000FF5 RID: 4085 RVA: 0x001EEBFC File Offset: 0x001ECDFC
		private void grdAssignDetail_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (e.Column.Key == DmucNhomcanlamsangChitiet.Columns.SoLuong)
				{
					if (!Numbers.IsNumber(e.Value.ToString()))
					{
						Utility.ShowMsg("Bạn phải số lượng phải là số", "Thông báo", MessageBoxIcon.Exclamation);
						e.Cancel = true;
					}
					int num = Utility.Int32Dbnull(e.InitialValue, 1);
					int num2 = Utility.Int32Dbnull(e.Value);
					if (num2 <= 0)
					{
						Utility.ShowMsg("Bạn phải số lượng phải >=1", "Thông báo", MessageBoxIcon.Exclamation);
						e.Value = num;
						e.Cancel = true;
					}
					GridEXRow currentRow = this.grdAssignDetail.CurrentRow;
					this.grdAssignDetail.UpdateData();
				}
			}
			catch (Exception ex)
			{
			}
			this.ModifyButtonCommand();
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x001EECEC File Offset: 0x001ECEEC
		private void radTheoDoiTuong_CheckedChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x001EECF6 File Offset: 0x001ECEF6
		private void radTrongGoi_CheckedChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x001EED00 File Offset: 0x001ECF00
		private void rad_TuTuc_CheckedChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x001EED0C File Offset: 0x001ECF0C
		private void cmdNhom_CLS_Click(object sender, EventArgs e)
		{
			try
			{
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x001EED34 File Offset: 0x001ECF34
		private void AddNhomCLS(GridEXRow gridExRow)
		{
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x001EED38 File Offset: 0x001ECF38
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

		// Token: 0x06000FFC RID: 4092 RVA: 0x001EED9C File Offset: 0x001ECF9C
		private void clearGrid(int i)
		{
			this.grdServiceDetail.MoveFirst();
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x001EEDAC File Offset: 0x001ECFAC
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

		// Token: 0x06000FFE RID: 4094 RVA: 0x001EF194 File Offset: 0x001ED394
		private void grdAssignDetail_FormattingRow(object sender, RowLoadEventArgs e)
		{
			if (e.Row.RowType == RowType.TotalRow)
			{
				e.Row.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value = "Tổng cộng :";
			}
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x001EF1D9 File Offset: 0x001ED3D9
		private void cmdNhom_CLS_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x001EF1DC File Offset: 0x001ED3DC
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
			this.m_dtDmucDichvuCLS.DefaultView.RowFilter = text;
			this.m_dtDmucDichvuCLS.AcceptChanges();
			if (this.grdServiceDetail.RowCount > 0)
			{
				this.grdServiceDetail.Focus();
				this.grdServiceDetail.MoveFirst();
				GridEXColumn gridEXColumn = this.grdServiceDetail.RootTable.Columns[DmucDichvucl.Columns.TenDichvu];
				this.grdServiceDetail.Col = gridEXColumn.Position;
			}
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x001EF2CC File Offset: 0x001ED4CC
		private void grdServiceDetail_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
			if (this.chkChiDinhNhanh.Checked)
			{
				if (this.grdServiceDetail.CurrentRow.IsChecked)
				{
					this.AddOneRow_ServiceDetail();
				}
			}
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x001EF348 File Offset: 0x001ED548
		private void AddOneRow_ServiceDetail()
		{
			try
			{
				GridEXRow currentRow = this.grdServiceDetail.CurrentRow;
				this.resetNewItem();
				int IdChitietdichvu = Utility.Int32Dbnull(currentRow.Cells[DmucNhomcanlamsangChitiet.Columns.IdChitietdichvu].Value, -1);
				EnumerableRowCollection<DataRow> source = from DataRow loz in this.m_dtChitietNhom.AsEnumerable()
				where Utility.Int32Dbnull(loz[DmucNhomcanlamsangChitiet.Columns.IdChitietdichvu], -1) == IdChitietdichvu
				select loz;
				if (source.Count<DataRow>() <= 0)
				{
					DataRow dataRow = this.m_dtChitietNhom.NewRow();
					dataRow[DmucNhomcanlamsangChitiet.Columns.IdChitiet] = -1;
					dataRow["stt_hthi_dichvu"] = Utility.Int32Dbnull(currentRow.Cells["stt_hthi_dichvu"].Value, -1);
					dataRow["stt_hthi_chitiet"] = Utility.Int32Dbnull(currentRow.Cells["stt_hthi_chitiet"].Value, -1);
					dataRow[DmucNhomcanlamsangChitiet.Columns.IdNhom] = this.v_AssignId;
					dataRow[DmucNhomcanlamsangChitiet.Columns.IdDichvu] = Utility.Int32Dbnull(currentRow.Cells[DmucDichvuclsChitiet.Columns.IdDichvu].Value, -1);
					dataRow[DmucNhomcanlamsangChitiet.Columns.IdChitietdichvu] = Utility.Int32Dbnull(currentRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value, -1);
					dataRow["IsNew"] = 1;
					dataRow["NoSave"] = 1;
					dataRow["IsLocked"] = 0;
					dataRow[DmucNhomcanlamsangChitiet.Columns.SoLuong] = Utility.Int32Dbnull(currentRow.Cells[DmucNhomcanlamsangChitiet.Columns.SoLuong].Value, 1);
					dataRow[DmucDichvucl.Columns.TenDichvu] = Utility.sDbnull(currentRow.Cells[DmucDichvucl.Columns.TenDichvu].Value, "");
					dataRow[DmucDichvuclsChitiet.Columns.TenChitietdichvu] = Utility.sDbnull(currentRow.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value, "");
					dataRow[DmucNhomcanlamsangChitiet.Columns.NguoiTao] = globalVariables.UserName;
					dataRow[DmucNhomcanlamsangChitiet.Columns.NgayTao] = globalVariables.SysDate;
					this.m_dtChitietNhom.Rows.Add(dataRow);
					Utility.GonewRowJanus(this.grdAssignDetail, DmucNhomcanlamsangChitiet.Columns.IdChitietdichvu, Utility.sDbnull(dataRow[DmucNhomcanlamsangChitiet.Columns.IdChitietdichvu], "0"));
					this.m_dtDmucDichvuCLS.AcceptChanges();
				}
			}
			catch
			{
			}
			finally
			{
				this.ModifyButtonCommand();
			}
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x001EF638 File Offset: 0x001ED838
		private void chkChiDinhNhanh_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x001EF63B File Offset: 0x001ED83B
		private void grdAssignDetail_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
			this.ModifyButtonCommand();
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x001EF645 File Offset: 0x001ED845
		private void grdAssignDetail_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			this.ModifyButtonCommand();
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x001EF64F File Offset: 0x001ED84F
		private void grdServiceDetail_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x001EF654 File Offset: 0x001ED854
		private void mnuDelete_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValidDataXoaCLS_Selected())
				{
					long idChitiet = Utility.Int64Dbnull(this.grdAssignDetail.CurrentRow.Cells[DmucNhomcanlamsangChitiet.Columns.IdChitiet].Value, -1);
					this.CHIDINH_CANLAMSANG.XoaCLSChitietKhoinhom(idChitiet);
					if (this._OnActionSuccess != null)
					{
						this._OnActionSuccess();
					}
					this.grdAssignDetail.CurrentRow.Delete();
					this.grdAssignDetail.UpdateData();
					this.grdAssignDetail.Refresh();
					this.m_dtChitietNhom.AcceptChanges();
					this.m_blnCancel = false;
					this.ModifyCommand();
					this.ModifyButtonCommand();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x001EF728 File Offset: 0x001ED928
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._HISCLSProperties);
			frm_Properties.ShowDialog();
			this.CauHinh();
		}

		// Token: 0x06001009 RID: 4105 RVA: 0x001EF750 File Offset: 0x001ED950
		private void chkSaveAndPrint_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lưu trạng thái-->" + ex.Message);
			}
		}

		// Token: 0x0600100A RID: 4106 RVA: 0x001EF79C File Offset: 0x001ED99C
		private void grdServiceDetail_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (e.Column.Key == DmucNhomcanlamsangChitiet.Columns.SoLuong)
				{
					if (!Numbers.IsNumber(e.Value.ToString()))
					{
						Utility.ShowMsg("Bạn phải số lượng phải là số", "Thông báo", MessageBoxIcon.Exclamation);
						e.Cancel = true;
					}
					int num = Utility.Int32Dbnull(e.InitialValue, 1);
					int num2 = Utility.Int32Dbnull(e.Value);
					if (num2 <= 0)
					{
						Utility.ShowMsg("Bạn phải số lượng phải >=1", "Thông báo", MessageBoxIcon.Exclamation);
						e.Value = num;
						e.Cancel = true;
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x001EF864 File Offset: 0x001EDA64
		private void GetData()
		{
			DmucNhomcanlamsang dmucNhomcanlamsang = ReadOnlyRecord<DmucNhomcanlamsang>.FetchByID(Utility.Int32Dbnull(this.txtId.Text, -1));
			if (dmucNhomcanlamsang != null)
			{
				this.txtId.Text = dmucNhomcanlamsang.Id.ToString();
				this.txtManhom.Text = dmucNhomcanlamsang.MaNhom;
				this.txtTennhom.Text = dmucNhomcanlamsang.TenNhom;
				this.txtMotathem.Text = dmucNhomcanlamsang.MotaThem;
				this.txtLoainhom.SetCode(dmucNhomcanlamsang.MaLoainhom);
			}
			else
			{
				this.txtId.Text = "Tự sinh";
				this.txtManhom.Text = "";
				this.txtTennhom.Text = "";
				this.txtMotathem.Text = "";
				this.txtManhom.Focus();
			}
			this.LayThongTin_Chitiet_CLS();
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x001EF958 File Offset: 0x001EDB58
		private void LayThongTin_Chitiet_CLS()
		{
			try
			{
				this.m_dtChitietNhom = this.CHIDINH_CANLAMSANG.DmucLaychitietNhomchidinhCls(Utility.Int32Dbnull(this.txtId.Text, -1));
				Utility.SetDataSourceForDataGridEx(this.grdAssignDetail, this.m_dtChitietNhom, false, true, "1=1", "stt_hthi_dichvu,stt_hthi_chitiet," + DmucDichvuclsChitiet.Columns.TenChitietdichvu);
				this.grdAssignDetail.MoveFirst();
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy dữ liệu CLS chi tiết\n" + ex.Message);
			}
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x001EF9F8 File Offset: 0x001EDBF8
		private void InitData()
		{
			try
			{
				string ma_KHOA_THIEN = globalVariables.MA_KHOA_THIEN;
				this.m_dtDmucDichvuCLS = this.CHIDINH_CANLAMSANG.DmucLaydanhmucclsTaonhomchidinh(this.nhomchidinh);
				if (!this.m_dtDmucDichvuCLS.Columns.Contains(DmucNhomcanlamsangChitiet.Columns.SoLuong))
				{
					this.m_dtDmucDichvuCLS.Columns.Add(DmucNhomcanlamsangChitiet.Columns.SoLuong, typeof(int));
				}
				if (!this.m_dtDmucDichvuCLS.Columns.Contains("ten_donvitinh"))
				{
					this.m_dtDmucDichvuCLS.Columns.Add("ten_donvitinh", typeof(string));
				}
				this.m_dtDmucDichvuCLS.AcceptChanges();
				Utility.SetDataSourceForDataGridEx(this.grdServiceDetail, this.m_dtDmucDichvuCLS, false, true, "", "");
				GridEXColumn gridExColumn = this.grdServiceDetail.RootTable.Columns["stt_hthi_dichvu"];
				GridEXColumn gridExColumn2 = this.grdServiceDetail.RootTable.Columns["stt_hthi_chitiet"];
				Utility.SetGridEXSortKey(this.grdServiceDetail, gridExColumn, Janus.Windows.GridEX.SortOrder.Ascending);
				Utility.SetGridEXSortKey(this.grdServiceDetail, gridExColumn2, Janus.Windows.GridEX.SortOrder.Ascending);
				this.txtFilterName.Focus();
				this.txtFilterName.SelectAll();
			}
			catch (Exception arg)
			{
				Utility.ShowMsg("Lỗi trong quá trình load thông tin :" + arg);
			}
		}

		// Token: 0x04001AD8 RID: 6872
		private readonly Logger log;

		// Token: 0x04001AD9 RID: 6873
		private int CurrentRowIndex = -1;

		// Token: 0x04001ADA RID: 6874
		public int Exam_ID = -1;

		// Token: 0x04001ADB RID: 6875
		public GridEX grdList;

		// Token: 0x04001ADC RID: 6876
		private string Help = "Tạo nhóm chỉ định cận lâm sàng";

		// Token: 0x04001ADD RID: 6877
		private KCB_CHIDINH_CANLAMSANG CHIDINH_CANLAMSANG = new KCB_CHIDINH_CANLAMSANG();

		// Token: 0x04001ADE RID: 6878
		private KCB_THAMKHAM __THAMKHAM = new KCB_THAMKHAM();

		// Token: 0x04001ADF RID: 6879
		private int IdChitietdichvu;

		// Token: 0x04001AE0 RID: 6880
		private bool m_blnAllowSelectionChanged = false;

		// Token: 0x04001AE1 RID: 6881
		private ActionResult actionResult = ActionResult.Error;

		// Token: 0x04001AE2 RID: 6882
		public bool m_blnCancel = true;

		// Token: 0x04001AE3 RID: 6883
		private bool isSaved;

		// Token: 0x04001AE4 RID: 6884
		private int lastIndex;

		// Token: 0x04001AE5 RID: 6885
		private char lastKey;

		// Token: 0x04001AE6 RID: 6886
		public DataTable m_dtNhom = new DataTable();

		// Token: 0x04001AE7 RID: 6887
		private DataTable m_dtChitietNhom = new DataTable();

		// Token: 0x04001AE8 RID: 6888
		public DataTable m_dtDmucDichvuCLS = new DataTable();

		// Token: 0x04001AE9 RID: 6889
		public action m_eAction = action.Insert;

		// Token: 0x04001AEA RID: 6890
		private bool neverFound = true;

		// Token: 0x04001AEB RID: 6891
		public DataTable p_AssignInfo;

		// Token: 0x04001AEC RID: 6892
		private string rowFilter = "1=1";

		// Token: 0x04001AED RID: 6893
		private string strQuestion = "";

		// Token: 0x04001AEE RID: 6894
		private string strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\SaveAndPrintConfigKedonthuoc.txt";

		// Token: 0x04001AEF RID: 6895
		private int v_AssignId = -1;

		// Token: 0x04001AF0 RID: 6896
		private string nhomchidinh = "";

		// Token: 0x04001AF1 RID: 6897
		private byte chidinhgoi = 0;

		// Token: 0x04001AF2 RID: 6898
		private byte chidinhchiphithem = 0;

		// Token: 0x04001AF3 RID: 6899
		private int ID_Goi_Dvu = -1;

		// Token: 0x020000C0 RID: 192
		// (Invoke) Token: 0x06001011 RID: 4113
		public delegate void OnActionSuccess();
	}
}
