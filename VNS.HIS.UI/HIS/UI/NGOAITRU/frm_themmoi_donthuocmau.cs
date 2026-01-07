using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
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
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x0200006E RID: 110
	public partial class frm_themmoi_donthuocmau : Form
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000758 RID: 1880 RVA: 0x001019FC File Offset: 0x000FFBFC
		// (remove) Token: 0x06000759 RID: 1881 RVA: 0x00101A38 File Offset: 0x000FFC38
		public event frm_themmoi_donthuocmau.OnActionSuccess _OnActionSuccess;

		// Token: 0x0600075A RID: 1882 RVA: 0x00101A74 File Offset: 0x000FFC74
		public frm_themmoi_donthuocmau(string nhomchidinh)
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

		// Token: 0x0600075B RID: 1883 RVA: 0x00101BC4 File Offset: 0x000FFDC4
		private void InitEvents()
		{
			base.Load += this.frm_themmoi_donthuocmau_Load;
			base.KeyDown += this.frm_themmoi_donthuocmau_KeyDown;
			base.FormClosing += this.frm_themmoi_donthuocmau_FormClosing;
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
			this.txtDrugName.KeyDown += this.txtFilterName_KeyDown;
			this.txtDrugName.TextChanged += this.txtFilterName_TextChanged;
			this.cmdCauHinh.Click += this.cmdCauHinh_Click;
			this.txtDrugName._OnEnterMe += this.txtDrugName__OnEnterMe;
			this.chkChiDinhNhanh.CheckedChanged += this.chkChiDinhNhanh_CheckedChanged;
			this.txtLoainhom._OnShowData += this.txtLoainhom__OnShowData;
			this.cmdExit.Click += this.cmdExit_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			this.cmdDelete.Click += this.cmdDelete_Click;
			this.mnuDelete.Click += this.mnuDelete_Click;
			this.txtCachDung._OnShowData += this.txtCachDung__OnShowData;
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00101E4C File Offset: 0x0010004C
		private void txtCachDung__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtCachDung.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtCachDung.myCode;
				this.txtCachDung.Init();
				this.txtCachDung.SetCode(myCode);
				this.txtCachDung.Focus();
			}
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00101EAF File Offset: 0x001000AF
		private void txtdrug__OnGridSelectionChanged(string ID, int id_thuockho, string _name, string Dongia, string phuthu, int tutuc)
		{
			this.id_thuockho = id_thuockho;
			this._allowDrugChanged = false;
			this.txtDrug_ID.Text = ID;
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00101ECD File Offset: 0x001000CD
		private void txtdrug__OnChangedView(bool gridview)
		{
			PropertyLib._AppProperties.GridView = gridview;
			PropertyLib.SaveProperty(PropertyLib._AppProperties);
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00101EE8 File Offset: 0x001000E8
		private void txtDrugName__OnEnterMe()
		{
			int num = Utility.Int32Dbnull(this.txtDrugName.MyID, -1);
			this.txtDrug_ID.Text = num.ToString();
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00101F20 File Offset: 0x00100120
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

		// Token: 0x06000761 RID: 1889 RVA: 0x00101F84 File Offset: 0x00100184
		private void grdAssignDetail_KeyDown(object sender, KeyEventArgs e)
		{
			if ((e.Control && e.KeyCode == Keys.Delete) || e.KeyCode == Keys.Delete)
			{
				this.mnuDelete_Click(this.mnuDelete, new EventArgs());
			}
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00101FCC File Offset: 0x001001CC
		private void CauHinh()
		{
			if (PropertyLib._ThamKhamProperties != null)
			{
				this.chkChiDinhNhanh.Checked = PropertyLib._ThamKhamProperties.Chidinhnhanh;
			}
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00102000 File Offset: 0x00100200
		private void frm_themmoi_donthuocmau_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (this.grdAssignDetail.RowCount > 0)
			{
				if (!this.isSaved)
				{
					if (this.m_dtChitietNhom.Select("NoSave=1").Length > 0)
					{
						if (Utility.AcceptQuestion("Bạn đã thêm mới một số thuốc vào nhóm mà chưa nhấn Ghi.\nBạn nhấn yes để hệ thống tự động lưu thông tin.\nNhấn No để hủy bỏ các chỉ định vừa thêm mới.", "Thông báo", true))
						{
							this.cmdSave.PerformClick();
						}
					}
				}
			}
			this.SaveCauHinh();
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x0010207C File Offset: 0x0010027C
		private void SaveCauHinh()
		{
			if (PropertyLib._ThamKhamProperties != null)
			{
				PropertyLib._ThamKhamProperties.Chidinhnhanh = this.chkChiDinhNhanh.Checked;
				PropertyLib.SaveProperty(PropertyLib._ThamKhamProperties);
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x001020C4 File Offset: 0x001002C4
		private void FormatUserNhapChiDinh()
		{
			try
			{
				GridEXColumn column = this.grdAssignDetail.RootTable.Columns[DmucDonthuocmauChitiet.Columns.NguoiTao];
				GridEXColumn targetColumn = this.grdAssignDetail.RootTable.Columns[DmucThuoc.Columns.TenThuoc];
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

		// Token: 0x06000766 RID: 1894 RVA: 0x0010217C File Offset: 0x0010037C
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00102188 File Offset: 0x00100388
		private void frm_themmoi_donthuocmau_Load(object sender, EventArgs e)
		{
			try
			{
				this.txtDrugName._OnGridSelectionChanged += this.txtdrug__OnGridSelectionChanged;
				this.txtDrugName._OnChangedView += this.txtdrug__OnChangedView;
				this.txtLoainhom.Init();
				this.txtCachDung.Init();
				DataBinding.BindDataCombobox(this.cboDichVu, THU_VIEN_CHUNG.LayThongTinDichVuCLS(this.nhomchidinh), DmucDichvucl.Columns.IdDichvu, DmucDichvucl.Columns.TenDichvu, "Lọc thông tin theo loại dịch vụ", false);
				this.InitData();
				this.GetData();
				if (this.m_eAction == action.Insert)
				{
					this.txtManhom.Focus();
				}
				else
				{
					this.txtDrugName.Focus();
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

		// Token: 0x06000768 RID: 1896 RVA: 0x00102288 File Offset: 0x00100488
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValidDataXoaCLS())
				{
					foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
					{
						long num = Utility.Int64Dbnull(gridEXRow.Cells[DmucDonthuocmauChitiet.Columns.IdChitiet].Value, -1);
						new Delete().From(DmucDonthuocmauChitiet.Schema).Where(DmucDonthuocmauChitiet.Columns.IdChitiet).IsEqualTo(num).Execute();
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

		// Token: 0x06000769 RID: 1897 RVA: 0x00102380 File Offset: 0x00100580
		private bool IsValidDataXoaCLS()
		{
			bool result;
			if (this.grdAssignDetail.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải thực hiện chọn một thuốc cần xóa khỏi nhóm", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdAssignDetail.Focus();
				result = false;
			}
			else
			{
				if (!globalVariables.IsAdmin)
				{
					foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetCheckedRows())
					{
						int num = Utility.Int32Dbnull(gridEXRow.Cells[DmucDonthuocmauChitiet.Columns.IdChitiet].Value, -1);
						SqlQuery sqlQuery = new Select().From(DmucDonthuocmauChitiet.Schema).Where(DmucDonthuocmauChitiet.Columns.IdChitiet).IsEqualTo(num).And(DmucDonthuocmauChitiet.Columns.NguoiTao).IsNotEqualTo(globalVariables.UserName);
						if (sqlQuery.GetRecordCount() > 0)
						{
							Utility.ShowMsg("Trong các thuốc bạn chọn xóa, có một số dịch vụ được thêm bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại thuốc do chính bạn thêm vào nhóm để thực hiện xóa");
							return false;
						}
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00102494 File Offset: 0x00100694
		private bool IsValidDataXoaCLS_Selected()
		{
			bool result;
			if (this.grdAssignDetail.RowCount <= 0 || this.grdAssignDetail.CurrentRow.RowType != RowType.Record)
			{
				Utility.ShowMsg("Bạn phải thực hiện chọn một thuốc cần xóa khỏi nhóm", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdAssignDetail.Focus();
				result = false;
			}
			else
			{
				if (!globalVariables.IsAdmin)
				{
					int num = Utility.Int32Dbnull(this.grdAssignDetail.CurrentRow.Cells[DmucDonthuocmauChitiet.Columns.IdChitiet].Value, -1);
					SqlQuery sqlQuery = new Select().From(DmucDonthuocmauChitiet.Schema).Where(DmucDonthuocmauChitiet.Columns.IdChitiet).IsEqualTo(num).And(DmucDonthuocmauChitiet.Columns.NguoiTao).IsNotEqualTo(globalVariables.UserName);
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Trong các thuốc bạn chọn xóa, có một số dịch vụ được thêm bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại thuốc do chính bạn thêm vào nhóm để thực hiện xóa");
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0010258C File Offset: 0x0010078C
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.IsValidData())
			{
				this.isSaved = true;
				this.SetSaveStatus();
				this.PerformAction();
			}
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x001025BC File Offset: 0x001007BC
		private bool IsValidData()
		{
			bool result;
			if (Utility.DoTrim(this.txtManhom.Text) == "")
			{
				Utility.SetMsg(this.uiStatusBar1.Panels["lblStatus"], "Bạn cần nhập mã nhóm thuốc", true);
				this.txtManhom.Focus();
				result = false;
			}
			else if (Utility.DoTrim(this.txtTennhom.Text) == "")
			{
				Utility.SetMsg(this.uiStatusBar1.Panels["lblStatus"], "Bạn cần nhập tên thuốc", true);
				this.txtTennhom.Focus();
				result = false;
			}
			else if (Utility.DoTrim(this.txtLoainhom.myCode) == "-1")
			{
				Utility.SetMsg(this.uiStatusBar1.Panels["lblStatus"], "Bạn cần chọn loại nhóm thuốc", true);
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

		// Token: 0x0600076D RID: 1901 RVA: 0x00102704 File Offset: 0x00100904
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
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00102790 File Offset: 0x00100990
		private void PerformAction()
		{
			try
			{
				Utility.EnableButton(this.cmdSave, false);
				switch (this.m_eAction)
				{
				case action.Insert:
					this.InsertDataDonthuocmau();
					break;
				case action.Update:
					this.UpdateDataDonThuocMau();
					break;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
			finally
			{
				this.m_blnCancel = false;
				this.ModifyCommand();
				Utility.EnableButton(this.cmdSave, true);
			}
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00102828 File Offset: 0x00100A28
		private void InsertDataDonthuocmau()
		{
			DmucDonthuocmau dmucDonthuocmau = this.TaoDmucDonThuocMau();
			this.actionResult = this.kedonthuoc.ThemnhomDonThuocMau(dmucDonthuocmau, this.TaoDmucDonThuocMauChitiet());
			ActionResult actionResult = this.actionResult;
			if (actionResult != ActionResult.Error)
			{
				if (actionResult == ActionResult.Success)
				{
					if (dmucDonthuocmau != null)
					{
						this.txtId.Text = Utility.sDbnull(dmucDonthuocmau.Id);
						this.txtManhom.Text = Utility.sDbnull(dmucDonthuocmau.MaDonthuoc);
						this.txtTennhom.Text = Utility.sDbnull(dmucDonthuocmau.TenDonthuoc);
						this.txtMotathem.Text = Utility.sDbnull(dmucDonthuocmau.MotaThem);
						this.Themmoinhom(dmucDonthuocmau);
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

		// Token: 0x06000770 RID: 1904 RVA: 0x0010293C File Offset: 0x00100B3C
		private void Themmoinhom(DmucDonthuocmau objDmucNhomcanlamsangs)
		{
			DataRow dataRow = this.m_dtNhom.NewRow();
			dataRow[DmucDonthuocmau.Columns.Id] = objDmucNhomcanlamsangs.Id;
			dataRow[DmucDonthuocmau.Columns.MaDonthuoc] = objDmucNhomcanlamsangs.MaDonthuoc;
			dataRow[DmucDonthuocmau.Columns.TenDonthuoc] = objDmucNhomcanlamsangs.TenDonthuoc;
			dataRow[DmucDonthuocmau.Columns.Loainhom] = objDmucNhomcanlamsangs.Loainhom;
			dataRow[DmucDonthuocmau.Columns.MotaThem] = objDmucNhomcanlamsangs.MotaThem;
			dataRow["ten_loainhom"] = this.txtLoainhom.Text;
			dataRow[DmucDonthuocmau.Columns.NguoiTao] = objDmucNhomcanlamsangs.NguoiTao;
			dataRow[DmucDonthuocmau.Columns.NgayTao] = objDmucNhomcanlamsangs.NgayTao;
			this.m_dtNhom.Rows.Add(dataRow);
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00102A08 File Offset: 0x00100C08
		private void CapnhatNhom(DmucDonthuocmau objDmucNhomcanlamsangs)
		{
			DataRow[] array = this.m_dtNhom.Select(DmucDonthuocmau.Columns.Id + "=" + objDmucNhomcanlamsangs.Id);
			if (array.Length > 0)
			{
				array[0][DmucDonthuocmau.Columns.MaDonthuoc] = objDmucNhomcanlamsangs.MaDonthuoc;
				array[0][DmucDonthuocmau.Columns.TenDonthuoc] = objDmucNhomcanlamsangs.TenDonthuoc;
				array[0][DmucDonthuocmau.Columns.Loainhom] = objDmucNhomcanlamsangs.Loainhom;
				array[0][DmucDonthuocmau.Columns.MotaThem] = objDmucNhomcanlamsangs.MotaThem;
				array[0]["ten_loainhom"] = this.txtLoainhom.Text;
				array[0][DmucDonthuocmau.Columns.NguoiSua] = objDmucNhomcanlamsangs.NguoiSua;
				array[0][DmucDonthuocmau.Columns.NgaySua] = objDmucNhomcanlamsangs.NgaySua;
				this.m_dtNhom.AcceptChanges();
			}
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00102AF0 File Offset: 0x00100CF0
		private void modifyRegions()
		{
			this.pnlQuickSearch.Height = 0;
			this.pnlLeft.Width = 0;
			this.cmdSave.Visible = false;
			this.cmdDelete.Visible = false;
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00102B28 File Offset: 0x00100D28
		private void UpdateDataDonThuocMau()
		{
			DmucDonthuocmau dmucDonthuocmau = this.TaoDmucDonThuocMau();
			this.actionResult = this.kedonthuoc.CapnhatnhomDonThuocMau(dmucDonthuocmau, this.TaoDmucDonThuocMauChitiet());
			ActionResult actionResult = this.actionResult;
			if (actionResult != ActionResult.Error)
			{
				if (actionResult == ActionResult.Success)
				{
					this.CapnhatNhom(dmucDonthuocmau);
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

		// Token: 0x06000774 RID: 1908 RVA: 0x00102BB8 File Offset: 0x00100DB8
		private DmucDonthuocmau TaoDmucDonThuocMau()
		{
			DmucDonthuocmau dmucDonthuocmau = new DmucDonthuocmau();
			if (this.m_eAction == action.Insert)
			{
				dmucDonthuocmau = new DmucDonthuocmau();
				dmucDonthuocmau.IsNew = true;
				dmucDonthuocmau.NguoiTao = globalVariables.UserName;
				dmucDonthuocmau.NgayTao = new DateTime?(globalVariables.SysDate);
			}
			else
			{
				dmucDonthuocmau = ReadOnlyRecord<DmucDonthuocmau>.FetchByID((int)Utility.Int16Dbnull(this.txtId.Text, -1));
				dmucDonthuocmau.IsNew = false;
				dmucDonthuocmau.MarkOld();
				dmucDonthuocmau.IsLoaded = true;
				dmucDonthuocmau.NguoiSua = globalVariables.UserName;
				dmucDonthuocmau.NgaySua = new DateTime?(globalVariables.SysDate);
			}
			dmucDonthuocmau.MaDonthuoc = Utility.DoTrim(this.txtManhom.Text);
			dmucDonthuocmau.TenDonthuoc = Utility.DoTrim(this.txtTennhom.Text);
			dmucDonthuocmau.Loainhom = Utility.DoTrim(this.txtLoainhom.myCode);
			dmucDonthuocmau.MotaThem = Utility.DoTrim(this.txtMotathem.Text);
			return dmucDonthuocmau;
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00102CC0 File Offset: 0x00100EC0
		private List<DmucDonthuocmauChitiet> TaoDmucDonThuocMauChitiet()
		{
			List<DmucDonthuocmauChitiet> list = new List<DmucDonthuocmauChitiet>();
			foreach (GridEXRow gridEXRow in this.grdAssignDetail.GetDataRows())
			{
				if (gridEXRow.RowType == RowType.Record)
				{
					DmucDonthuocmauChitiet dmucDonthuocmauChitiet = new DmucDonthuocmauChitiet();
					int num = Utility.Int32Dbnull(gridEXRow.Cells[DmucDonthuocmauChitiet.Columns.IdChitiet].Value, -1);
					if (num > 0)
					{
						dmucDonthuocmauChitiet = ReadOnlyRecord<DmucDonthuocmauChitiet>.FetchByID(num);
						dmucDonthuocmauChitiet.IsLoaded = true;
						dmucDonthuocmauChitiet.IsNew = false;
						dmucDonthuocmauChitiet.MarkOld();
					}
					else
					{
						dmucDonthuocmauChitiet = new DmucDonthuocmauChitiet();
						dmucDonthuocmauChitiet.IsNew = true;
					}
					dmucDonthuocmauChitiet.IdNhom = (int)Utility.Int16Dbnull(this.txtId.Text, -1);
					dmucDonthuocmauChitiet.IdLoaithuoc = (int)Utility.Int16Dbnull(gridEXRow.Cells[DmucDonthuocmauChitiet.Columns.IdLoaithuoc].Value, -1);
					dmucDonthuocmauChitiet.IdThuoc = (int)Utility.Int16Dbnull(gridEXRow.Cells[DmucDonthuocmauChitiet.Columns.IdThuoc].Value, -1);
					dmucDonthuocmauChitiet.SoLuong = new decimal?(Utility.Int16Dbnull(gridEXRow.Cells[DmucDonthuocmauChitiet.Columns.SoLuong].Value, 1));
					dmucDonthuocmauChitiet.SttHienthi = new short?(Utility.Int16Dbnull(gridEXRow.Cells[DmucDonthuocmauChitiet.Columns.SttHienthi].Value, 1));
					dmucDonthuocmauChitiet.DonviTinh = Utility.sDbnull(gridEXRow.Cells[DmucDonthuocmauChitiet.Columns.DonviTinh].Value, "");
					dmucDonthuocmauChitiet.SolanDung = Utility.sDbnull(gridEXRow.Cells[DmucDonthuocmauChitiet.Columns.SolanDung].Value, "");
					dmucDonthuocmauChitiet.SoluongDung = Utility.sDbnull(gridEXRow.Cells[DmucDonthuocmauChitiet.Columns.SoluongDung].Value, "");
					dmucDonthuocmauChitiet.CachDung = Utility.sDbnull(gridEXRow.Cells[DmucDonthuocmauChitiet.Columns.CachDung].Value, "");
					dmucDonthuocmauChitiet.ChidanThem = Utility.sDbnull(gridEXRow.Cells[DmucDonthuocmauChitiet.Columns.ChidanThem].Value, "");
					if (num <= 0)
					{
						dmucDonthuocmauChitiet.NguoiTao = globalVariables.UserName;
						dmucDonthuocmauChitiet.NgayTao = new DateTime?(globalVariables.SysDate);
					}
					list.Add(dmucDonthuocmauChitiet);
				}
			}
			return list;
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00102F44 File Offset: 0x00101144
		private void grdAssignDetail_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
			this.ModifyButtonCommand();
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00102F50 File Offset: 0x00101150
		private void frm_themmoi_donthuocmau_KeyDown(object sender, KeyEventArgs e)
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
					this.txtDrugName.Focus();
					this.txtDrugName.SelectAll();
				}
				if ((e.Control && e.KeyCode == Keys.F3) || e.KeyCode == Keys.F3)
				{
					this.txtDrugName.Focus();
					this.txtDrugName.SelectAll();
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

		// Token: 0x06000778 RID: 1912 RVA: 0x001030E0 File Offset: 0x001012E0
		private void txtFilterName_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x001030E3 File Offset: 0x001012E3
		private void txtFilterName_KeyDown(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x001030E8 File Offset: 0x001012E8
		private void FilterCLS()
		{
			try
			{
				this.m_blnAllowSelectionChanged = false;
				this.rowFilter = "1=1";
				if (!string.IsNullOrEmpty(this.txtDrugName.Text))
				{
					string text = Utility.DoTrim(this.txtDrugName.Text.ToUpper());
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

		// Token: 0x0600077B RID: 1915 RVA: 0x00103294 File Offset: 0x00101494
		private void ThemchitietChidinhvaonhom()
		{
			this.ResetNewItem();
			this.ThemMoiChiTiet();
			this.uncheckItems();
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x001032AC File Offset: 0x001014AC
		private void ResetNewItem()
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

		// Token: 0x0600077D RID: 1917 RVA: 0x00103354 File Offset: 0x00101554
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

		// Token: 0x0600077E RID: 1918 RVA: 0x001033FC File Offset: 0x001015FC
		private void AddDetail()
		{
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x001033FF File Offset: 0x001015FF
		private void ModifyButtonCommand()
		{
			this.cmdDelete.Enabled = (this.grdAssignDetail.GetCheckedRows().Length > 0);
			this.cmdSave.Enabled = (this.grdAssignDetail.RowCount > 0);
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00103438 File Offset: 0x00101638
		private void cmdSearchKhoa_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x0010343C File Offset: 0x0010163C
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

		// Token: 0x06000782 RID: 1922 RVA: 0x001034A8 File Offset: 0x001016A8
		private void grdServiceDetail_KeyDown(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x001034AC File Offset: 0x001016AC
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

		// Token: 0x06000784 RID: 1924 RVA: 0x0010359C File Offset: 0x0010179C
		private void radTheoDoiTuong_CheckedChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x001035A6 File Offset: 0x001017A6
		private void radTrongGoi_CheckedChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x001035B0 File Offset: 0x001017B0
		private void rad_TuTuc_CheckedChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x001035BC File Offset: 0x001017BC
		private void cmdNhom_CLS_Click(object sender, EventArgs e)
		{
			try
			{
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x001035E4 File Offset: 0x001017E4
		private void AddNhomCLS(GridEXRow gridExRow)
		{
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x001035E8 File Offset: 0x001017E8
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

		// Token: 0x0600078A RID: 1930 RVA: 0x0010364C File Offset: 0x0010184C
		private void clearGrid(int i)
		{
			this.grdServiceDetail.MoveFirst();
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x0010365C File Offset: 0x0010185C
		private void grdServiceDetail_KeyPress(object sender, KeyPressEventArgs e)
		{
			try
			{
				if (char.IsLetter(e.KeyChar))
				{
					this._neverFound = false;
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

		// Token: 0x0600078C RID: 1932 RVA: 0x00103A44 File Offset: 0x00101C44
		private void grdAssignDetail_FormattingRow(object sender, RowLoadEventArgs e)
		{
			if (e.Row.RowType == RowType.TotalRow)
			{
				e.Row.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value = "Tổng cộng :";
			}
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00103A89 File Offset: 0x00101C89
		private void cmdNhom_CLS_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00103A8C File Offset: 0x00101C8C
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

		// Token: 0x0600078F RID: 1935 RVA: 0x00103B7C File Offset: 0x00101D7C
		private void grdServiceDetail_CellValueChanged(object sender, ColumnActionEventArgs e)
		{
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00103B7F File Offset: 0x00101D7F
		private void AddOneRow_ServiceDetail()
		{
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00103B82 File Offset: 0x00101D82
		private void chkChiDinhNhanh_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00103B85 File Offset: 0x00101D85
		private void grdAssignDetail_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
			this.ModifyButtonCommand();
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00103B8F File Offset: 0x00101D8F
		private void grdAssignDetail_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			this.ModifyButtonCommand();
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00103B99 File Offset: 0x00101D99
		private void grdServiceDetail_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00103B9C File Offset: 0x00101D9C
		private void mnuDelete_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.IsValidDataXoaCLS_Selected())
				{
					long num = Utility.Int64Dbnull(this.grdAssignDetail.CurrentRow.Cells[DmucDonthuocmauChitiet.Columns.IdChitiet].Value, -1);
					new Delete().From(DmucDonthuocmauChitiet.Schema).Where(DmucDonthuocmauChitiet.Columns.IdChitiet).IsEqualTo(num).Execute();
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
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00103CA4 File Offset: 0x00101EA4
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._HISCLSProperties);
			frm_Properties.ShowDialog();
			this.CauHinh();
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00103CCC File Offset: 0x00101ECC
		private void grdServiceDetail_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (e.Column.Key == DmucDonthuocmauChitiet.Columns.SoLuong)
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
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00103DAC File Offset: 0x00101FAC
		private void GetData()
		{
			DmucDonthuocmau dmucDonthuocmau = ReadOnlyRecord<DmucDonthuocmau>.FetchByID(Utility.Int32Dbnull(this.txtId.Text, -1));
			if (dmucDonthuocmau != null)
			{
				this.txtId.Text = dmucDonthuocmau.Id.ToString();
				this.txtManhom.Text = dmucDonthuocmau.MaDonthuoc;
				this.txtTennhom.Text = dmucDonthuocmau.TenDonthuoc;
				this.txtMotathem.Text = dmucDonthuocmau.MotaThem;
				this.txtLoainhom.SetCode(dmucDonthuocmau.Loainhom);
			}
			else
			{
				this.txtId.Text = "Tự sinh";
				this.txtManhom.Text = "";
				this.txtTennhom.Text = "";
				this.txtMotathem.Text = "";
				this.txtManhom.Focus();
			}
			this.LayThongTin_Chitiet_donthuocmau();
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x00103EA0 File Offset: 0x001020A0
		private void LayThongTin_Chitiet_donthuocmau()
		{
			try
			{
				this.m_dtChitietNhom = this.kedonthuoc.DmucLaychitietDonThuocMau(Utility.Int32Dbnull(this.txtId.Text, -1));
				Utility.SetDataSourceForDataGridEx(this.grdAssignDetail, this.m_dtChitietNhom, false, true, "1=1", DmucThuoc.Columns.TenThuoc ?? "");
				this.grdAssignDetail.MoveFirst();
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy dữ liệu CLS chi tiết\n" + ex.Message);
			}
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00103F40 File Offset: 0x00102140
		private void InitData()
		{
			try
			{
				bool flag = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KEDONTHUOC_SUDUNGLUOI", "0", true), 0) == 1;
				if (!flag)
				{
					flag = PropertyLib._AppProperties.GridView;
				}
				this.txtDrugName.GridView = flag;
				this.LoadAuCompleteThuoc();
				this.txtDrugName.Focus();
				this.txtDrugName.SelectAll();
			}
			catch (Exception arg)
			{
				Utility.ShowMsg("Lỗi trong quá trình load thông tin :" + arg);
			}
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x00103FD8 File Offset: 0x001021D8
		private void LoadAuCompleteThuoc()
		{
			this.txtDrugName.dtData = CommonLoadDuoc.LayThongTinThuoc(this.KIEU_THUOC_VT);
			this.txtDrugName.ChangeDataSource();
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00104000 File Offset: 0x00102200
		private bool IsvalidChitiet()
		{
			SqlQuery sqlQuery = new Select().From(DmucThuoc.Schema).Where(DmucThuoc.Columns.IdThuoc).IsEqualTo(Utility.Int32Dbnull(this.txtDrug_ID.Text));
			bool result;
			if (sqlQuery.GetRecordCount() <= 0)
			{
				Utility.ShowMsg("Bạn cần chọn thuốc để nhập");
				this.txtDrugName.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00104070 File Offset: 0x00102270
		private void cmdAddDetail_Click(object sender, EventArgs e)
		{
			if (this.IsvalidChitiet())
			{
				this.ThemMoiChiTiet();
				this.ClearControl();
				this.ModifyCommand();
			}
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x001040A0 File Offset: 0x001022A0
		private void ClearControl()
		{
			this.txtDrug_ID.Clear();
			this.txtDrugName.Clear();
			this.txtDrugName.Focus();
			this.txtSoluong.Clear();
			this.txtsolandung.Clear();
			this.txtDonViTinh.Clear();
			this.txtsoluongdung.Clear();
			this.txtCachDung.Clear();
			this.txtChiDanDungThuoc.Clear();
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x0010411C File Offset: 0x0010231C
		private void ChiDanThuoc()
		{
			string containGuide = this.GetContainGuide();
			this.txtChiDanDungThuoc.Text = containGuide;
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x00104140 File Offset: 0x00102340
		private void ThemMoiChiTiet()
		{
			try
			{
				DataRow[] array = this.m_dtChitietNhom.Select(DmucDonthuocmauChitiet.Columns.IdThuoc + "=" + this.txtDrug_ID.Text);
				if (array.Length > 0)
				{
					int num = (int)(Utility.DecimaltoDbnull(array[0][DmucDonthuocmauChitiet.Columns.SoLuong], 0) + Utility.DecimaltoDbnull(this.txtSoluong.Text));
					array[0][DmucDonthuocmauChitiet.Columns.SoLuong] = num;
					this.m_dtChitietNhom.AcceptChanges();
				}
				else
				{
					DataRow dataRow = this.m_dtChitietNhom.NewRow();
					dataRow[DmucDonthuocmauChitiet.Columns.IdThuoc] = this.txtDrug_ID.Text;
					dataRow[DmucThuoc.Columns.TenThuoc] = this.objThuoc.TenThuoc;
					dataRow[DmucDonthuocmauChitiet.Columns.IdLoaithuoc] = this.txtidloaithuoc.Text;
					dataRow[DmucDonthuocmauChitiet.Columns.IdNhom] = -1;
					dataRow[DmucDonthuocmauChitiet.Columns.SoLuong] = Utility.DecimaltoDbnull(this.txtSoluong.Text);
					dataRow[DmucDonthuocmauChitiet.Columns.SttHienthi] = Utility.sDbnull(this.m_dtChitietNhom.Rows.Count + 1);
					dataRow[DmucDonthuocmauChitiet.Columns.DonviTinh] = this.txtDonViTinh.Text;
					dataRow[DmucDonthuocmauChitiet.Columns.SolanDung] = Utility.DecimaltoDbnull(this.txtsolandung.Text);
					dataRow[DmucDonthuocmauChitiet.Columns.SoluongDung] = Utility.DecimaltoDbnull(this.txtsoluongdung.Text);
					dataRow[DmucDonthuocmauChitiet.Columns.CachDung] = this.txtCachDung.Text;
					dataRow[DmucDonthuocmauChitiet.Columns.ChidanThem] = this.txtChiDanDungThuoc.Text;
					dataRow[DmucDonthuocmauChitiet.Columns.NguoiTao] = globalVariables.UserName;
					dataRow[DmucDonthuocmauChitiet.Columns.NgayTao] = globalVariables.SysDate;
					this.m_dtChitietNhom.Rows.Add(dataRow);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00104388 File Offset: 0x00102588
		private void txtChiDanDungThuoc_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0010438C File Offset: 0x0010258C
		private void txtDrug_ID_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (Utility.Int32Dbnull(this.txtDrug_ID.Text) > 0)
				{
					this.objThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(Utility.Int32Dbnull(this.txtDrug_ID.Text));
					if (this.objThuoc != null)
					{
						DmucChung dmucChung = THU_VIEN_CHUNG.LaydoituongDmucChung("DONVITINH", Utility.sDbnull(this.objThuoc.MaDonvitinh));
						if (dmucChung != null)
						{
							this.txtDonViTinh.Text = Utility.sDbnull(dmucChung.Ten);
						}
						this.txtidloaithuoc.Text = Utility.sDbnull(this.objThuoc.IdLoaithuoc);
						this.txtSoluong.Clear();
						this.txtsolandung.Clear();
						this.txtsoluongdung.Clear();
						this.txtCachDung.Clear();
						this.txtChiDanDungThuoc.Clear();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x001044B0 File Offset: 0x001026B0
		private string GetContainGuide()
		{
			string result;
			try
			{
				string text = "";
				if (!string.IsNullOrEmpty(this.txtsoluongdung.Text))
				{
					text = "Mỗi ngày dùng " + this.txtsoluongdung.Text.Trim() + " " + this.txtDonViTinh.Text;
				}
				if (!string.IsNullOrEmpty(this.txtsolandung.Text))
				{
					text = text + " chia làm  " + this.txtsolandung.Text + " lần";
				}
				text = text + " " + this.txtCachDung.Text;
				result = Utility.ReplaceString(text);
			}
			catch (Exception ex)
			{
				result = ex.ToString();
			}
			return result;
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x0010457C File Offset: 0x0010277C
		private void txtCachDung_TextChanged(object sender, EventArgs e)
		{
			this.ChiDanThuoc();
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00104586 File Offset: 0x00102786
		private void txtsolandung_TextChanged(object sender, EventArgs e)
		{
			this.ChiDanThuoc();
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x00104590 File Offset: 0x00102790
		private void txtsoluongdung_TextChanged(object sender, EventArgs e)
		{
			this.ChiDanThuoc();
		}

		// Token: 0x04000E1A RID: 3610
		private readonly Logger log;

		// Token: 0x04000E1B RID: 3611
		private int CurrentRowIndex = -1;

		// Token: 0x04000E1C RID: 3612
		public int Exam_ID = -1;

		// Token: 0x04000E1D RID: 3613
		public GridEX grdList;

		// Token: 0x04000E1E RID: 3614
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x04000E1F RID: 3615
		private string Help = "Tạo nhóm chỉ định cận lâm sàng";

		// Token: 0x04000E20 RID: 3616
		private KCB_KEDONTHUOC kedonthuoc = new KCB_KEDONTHUOC();

		// Token: 0x04000E21 RID: 3617
		private KCB_THAMKHAM __THAMKHAM = new KCB_THAMKHAM();

		// Token: 0x04000E22 RID: 3618
		private int IdChitietdichvu;

		// Token: 0x04000E23 RID: 3619
		private bool m_blnAllowSelectionChanged = false;

		// Token: 0x04000E24 RID: 3620
		private ActionResult actionResult = ActionResult.Error;

		// Token: 0x04000E25 RID: 3621
		public bool m_blnCancel = true;

		// Token: 0x04000E26 RID: 3622
		private bool isSaved;

		// Token: 0x04000E27 RID: 3623
		private int lastIndex;

		// Token: 0x04000E28 RID: 3624
		private char lastKey;

		// Token: 0x04000E29 RID: 3625
		public DataTable m_dtNhom = new DataTable();

		// Token: 0x04000E2A RID: 3626
		private DataTable m_dtChitietNhom = new DataTable();

		// Token: 0x04000E2B RID: 3627
		public DataTable m_dtDmucDichvuCLS = new DataTable();

		// Token: 0x04000E2C RID: 3628
		public action m_eAction = action.Insert;

		// Token: 0x04000E2D RID: 3629
		private bool _neverFound = true;

		// Token: 0x04000E2E RID: 3630
		public DataTable p_AssignInfo;

		// Token: 0x04000E2F RID: 3631
		private string rowFilter = "1=1";

		// Token: 0x04000E30 RID: 3632
		private string strQuestion = "";

		// Token: 0x04000E31 RID: 3633
		private string strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\SaveAndPrintConfigKedonthuoc.txt";

		// Token: 0x04000E32 RID: 3634
		private int v_AssignId = -1;

		// Token: 0x04000E33 RID: 3635
		private string nhomchidinh = "";

		// Token: 0x04000E34 RID: 3636
		private byte chidinhgoi = 0;

		// Token: 0x04000E35 RID: 3637
		private byte chidinhchiphithem = 0;

		// Token: 0x04000E36 RID: 3638
		private int id_thuockho = -1;

		// Token: 0x04000E37 RID: 3639
		private bool _allowDrugChanged;

		// Token: 0x04000E38 RID: 3640
		private int ID_Goi_Dvu = -1;

		// Token: 0x04000E39 RID: 3641
		private DmucThuoc objThuoc = null;

		// Token: 0x0200006F RID: 111
		// (Invoke) Token: 0x060007AA RID: 1962
		public delegate void OnActionSuccess();
	}
}
