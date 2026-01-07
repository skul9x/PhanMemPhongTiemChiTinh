using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using C1.C1Excel;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;
using Janus.Windows.UI.Tab;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x020000FF RID: 255
	public partial class frm_qhe_doituong_dichvuCls : Form
	{
		// Token: 0x06001A98 RID: 6808 RVA: 0x003445A8 File Offset: 0x003427A8
		public frm_qhe_doituong_dichvuCls()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
			this.printPreviewDialog1.WindowState = FormWindowState.Maximized;
			base.KeyPreview = true;
		}

		// Token: 0x06001A99 RID: 6809 RVA: 0x003446B4 File Offset: 0x003428B4
		private void InitEvents()
		{
			this.cboService.SelectedIndexChanged += this.cboService_SelectedIndexChanged;
			this.cmdAdd.Click += this.cmdAdd_Click;
			this.cmdDelete.Click += this.cmdDelete_Click;
			this.cmdSaveObjectAll.Click += this.cmdSaveObjectAll_Click;
			this.cmdDetailDeleteAll.Click += this.cmdDetailDeleteAll_Click;
			this.cmdThemMoi.Click += this.cmdThemMoi_Click;
			this.cmdCapNhap.Click += this.cmdCapNhap_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.cmdPrintRelationObject.Click += this.cmdPrintRelationObject_Click;
			this.cmdExportExcel.Click += this.cmdExportExcel_Click;
			this.cmdClose.Click += this.cmdClose_Click;
			this.contextMenuStrip1.Opening += this.contextMenuStrip1_Opening;
			this.cmdUpdate.Click += this.cmdUpdate_Click;
			this.cboKhoaTH.SelectedIndexChanged += this.cboKhoaTH_SelectedIndexChanged;
			this.chkExpand.CheckedChanged += this.chkExpand_CheckedChanged;
			this.cmDeteleServiceDetail.Click += this.cmDeteleServiceDetail_Click_1;
			this.grdObjectTypeList.SelectionChanged += this.grdObjectTypeList_SelectionChanged;
			base.Load += this.frm_qhe_doituong_dichvuCls_Load;
			base.KeyDown += this.frm_qhe_doituong_dichvuCls_KeyDown;
			this.grdList.ApplyingFilter += this.grdList_ApplyingFilter;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
			this.cmdCauhinhgia.Click += this.cmdCauhinhgia_Click;
			this.optQhe_tatca.CheckedChanged += this.optQhe_tatca_CheckedChanged;
			this.optCoQhe.CheckedChanged += this.optQhe_tatca_CheckedChanged;
			this.optKhongQhe.CheckedChanged += this.optQhe_tatca_CheckedChanged;
			this.optTatca.CheckedChanged += this.optQhe_tatca_CheckedChanged;
			this.optHieuluc.CheckedChanged += this.optQhe_tatca_CheckedChanged;
			this.optHethieuluc.CheckedChanged += this.optQhe_tatca_CheckedChanged;
		}

		// Token: 0x06001A9A RID: 6810 RVA: 0x00344958 File Offset: 0x00342B58
		private void optQhe_tatca_CheckedChanged(object sender, EventArgs e)
		{
			this.cboService_SelectedIndexChanged(this.cboService, e);
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x0034496C File Offset: 0x00342B6C
		private void cmdCauhinhgia_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._QheGiaCLSProperties);
			frm_Properties.ShowDialog();
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x0034498C File Offset: 0x00342B8C
		private void cboService_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.m_blnLoaded)
				{
					SqlQuery sqlQuery = new Select().From(VDmucDichvuclsChitiet.Schema);
					if (Utility.Int32Dbnull(this.cboService.SelectedValue, -1) > -1)
					{
						sqlQuery.Where(VDmucDichvuclsChitiet.Columns.IdDichvu).IsEqualTo(Utility.Int32Dbnull(this.cboService.SelectedValue, -1));
					}
					if (sqlQuery.HasWhere)
					{
						if (!this.optTatca.Checked)
						{
							sqlQuery.And(VDmucDichvuclsChitiet.Columns.TrangThai).IsEqualTo(this.optHieuluc.Checked ? 1 : 0);
						}
						if (!this.optQhe_tatca.Checked)
						{
							sqlQuery.And(VDmucDichvuclsChitiet.Columns.CoQhe).IsEqualTo(this.optCoQhe.Checked ? 1 : 0);
						}
					}
					else
					{
						if (!this.optTatca.Checked)
						{
							sqlQuery.Where(VDmucDichvuclsChitiet.Columns.TrangThai).IsEqualTo(this.optHieuluc.Checked ? 1 : 0);
						}
						if (!this.optQhe_tatca.Checked)
						{
							sqlQuery.And(VDmucDichvuclsChitiet.Columns.CoQhe).IsEqualTo(this.optCoQhe.Checked ? 1 : 0);
						}
					}
					this.m_dtDataDetailService = sqlQuery.OrderAsc(new string[]
					{
						VDmucDichvuclsChitiet.Columns.SttHthiLoaidvu,
						VDmucDichvuclsChitiet.Columns.SttHthiDichvu,
						VDmucDichvuclsChitiet.Columns.SttHthi
					}).ExecuteDataSet().Tables[0];
					Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtDataDetailService, true, true, "1=1", "stt_hthi_dichvu,stt_hthi_chitiet," + DmucDichvuclsChitiet.Columns.TenChitietdichvu);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x00344B98 File Offset: 0x00342D98
		private void cmdClose_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001A9E RID: 6814 RVA: 0x00344BA4 File Offset: 0x00342DA4
		private void ModifyCommand1()
		{
			this.cmdDetailDeleteAll.Enabled = (this.grdQhe.RowCount > 0);
			this.cmdDelete.Enabled = (this.grdQhe.RowCount > 0);
			this.cmdSaveObjectAll.Enabled = (this.grdQhe.RowCount > 0);
		}

		// Token: 0x06001A9F RID: 6815 RVA: 0x00344C00 File Offset: 0x00342E00
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.m_blnLoaded)
				{
					if (this.grdList.CurrentRow != null && this.grdList.CurrentRow.RowType == RowType.Record)
					{
						this.Service_ID = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[DmucDichvuclsChitiet.Columns.IdDichvu].Value, -1);
						this.ServiceDetail_ID = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value, -1);
						this._rowFilter = DmucDichvuclsChitiet.Columns.IdChitietdichvu + "=" + this.ServiceDetail_ID;
						this.m_dtObjectTypeDetailService = new Select().From(VQheDoituongDichvucl.Schema).Where(VQheDoituongDichvucl.Columns.IdChitietdichvu).IsEqualTo(this.ServiceDetail_ID).OrderAsc(new string[]
						{
							VQheDoituongDichvucl.Columns.SttHthi
						}).ExecuteDataSet().Tables[0];
						if (!this.m_dtObjectTypeDetailService.Columns.Contains("IsNew"))
						{
							this.m_dtObjectTypeDetailService.Columns.Add("IsNew", typeof(int));
						}
						if (!this.m_dtObjectTypeDetailService.Columns.Contains("CHON"))
						{
							this.m_dtObjectTypeDetailService.Columns.Add("CHON", typeof(int));
						}
						this.rowFilters = QheDoituongDichvucl.Columns.MaKhoaThuchien + " ='" + Utility.sDbnull(this.cboKhoaTH.SelectedValue, "") + "'";
						Utility.SetDataSourceForDataGridEx(this.grdQhe, this.m_dtObjectTypeDetailService, true, true, this.rowFilters, "");
					}
					this.ModifyCommand();
					this.ModifyCommand1();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001AA0 RID: 6816 RVA: 0x00344E2C File Offset: 0x0034302C
		private void cmdDetailDeleteAll_Click(object sender, EventArgs e)
		{
			GridEXRow[] checkedRows = this.grdQhe.GetCheckedRows();
			if (checkedRows.Length <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn một bản ghi thực hiện xóa", "Thông báo");
				this.grdQhe.Focus();
			}
			else
			{
				string msg = string.Format("Bạn có muốn xoá {0} bản ghi không", checkedRows.Length);
				if (Utility.AcceptQuestion(msg, "Thông báo", true))
				{
					foreach (GridEXRow gridEXRow in checkedRows)
					{
						new Delete().From(QheDoituongDichvucl.Schema).Where(QheDoituongDichvucl.Columns.MaDoituongKcb).IsEqualTo(Utility.sDbnull(gridEXRow.Cells[DmucDoituongkcb.Columns.MaDoituongKcb].Value, "-1")).And(QheDoituongDichvucl.Columns.IdChitietdichvu).IsEqualTo(this.ServiceDetail_ID).And(QheDoituongDichvucl.Columns.MaKhoaThuchien).IsEqualTo(Utility.sDbnull(this.cboKhoaTH.SelectedValue, "ALL")).Execute();
						gridEXRow.Delete();
						this.grdQhe.UpdateData();
						this.grdQhe.Refresh();
					}
					this.m_dtObjectTypeDetailService.AcceptChanges();
					this.ModifyCommand1();
				}
				this.ModifyCommand();
			}
		}

		// Token: 0x06001AA1 RID: 6817 RVA: 0x00344F80 File Offset: 0x00343180
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.grdQhe.CurrentRow != null)
				{
					if (Utility.AcceptQuestion("Bạn có muốn xoá thông tin bản ghi đang chọn không", "Thông báo", true))
					{
						if (this.grdQhe.CurrentRow.Cells["IsNew"].Value.ToString() == "1")
						{
							this.grdQhe.CurrentRow.Delete();
							this.grdQhe.UpdateData();
							this.grdQhe.Refresh();
						}
						else
						{
							new Delete().From(QheDoituongDichvucl.Schema).Where(QheDoituongDichvucl.Columns.IdQuanhe).IsEqualTo(this.grdQhe.CurrentRow.Cells[QheDoituongDichvucl.Columns.IdQuanhe].Value).Execute();
							this.grdQhe.CurrentRow.Delete();
							this.grdQhe.UpdateData();
							this.grdQhe.Refresh();
						}
						this.m_dtObjectTypeDetailService.AcceptChanges();
					}
				}
			}
			catch
			{
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x003450E8 File Offset: 0x003432E8
		private void cmdAdd_Click(object sender, EventArgs e)
		{
			if (this.grdList.RowCount > 0)
			{
				frm_ChonDoituongKCB frm_ChonDoituongKCB = new frm_ChonDoituongKCB();
				frm_ChonDoituongKCB._enObjectType = enObjectType.DichvuCLS;
				frm_ChonDoituongKCB.m_dtObjectDataSource = this.m_dtObjectTypeDetailService;
				frm_ChonDoituongKCB.Original_Price = Utility.DecimaltoDbnull(this.grdList.CurrentRow.Cells[DmucDichvuclsChitiet.Columns.DonGia].Value, 0);
				frm_ChonDoituongKCB.MaKhoaTHIEN = Utility.sDbnull(this.cboKhoaTH.SelectedValue, "");
				frm_ChonDoituongKCB.DetailService = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value, 0);
				frm_ChonDoituongKCB.ShowDialog();
				if (!frm_ChonDoituongKCB.m_blnCancel)
				{
					this.cmdSaveObjectAll_Click(this.cmdSaveObjectAll, e);
				}
				this.ModifyCommand1();
				this.ModifyCommand();
			}
		}

		// Token: 0x06001AA3 RID: 6819 RVA: 0x003451D0 File Offset: 0x003433D0
		private QheDoituongDichvucl CreateDmucDoituongkcbDetailService()
		{
			return new QheDoituongDichvucl();
		}

		// Token: 0x06001AA4 RID: 6820 RVA: 0x003451EC File Offset: 0x003433EC
		private void ModifyCommand()
		{
			try
			{
				this.cmdDelete.Enabled = (this.grdQhe.RowCount > 0);
				this.cmdDetailDeleteAll.Enabled = (this.grdQhe.RowCount > 0);
				this.cmdUpdate.Enabled = (this.cmdCapNhap.Enabled = (this.grdList.RowCount > 0 && this.grdList.CurrentRow.RowType == RowType.Record));
				this.cmdThemMoi.Enabled = (this.grdList.CurrentRow.RowType == RowType.Record);
				this.cmdSaveObjectAll.Enabled = (this.grdQhe.RowCount > 0 && this.grdQhe.CurrentRow.RowType == RowType.Record);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001AA5 RID: 6821 RVA: 0x003452D8 File Offset: 0x003434D8
		private void SetStatusMessage()
		{
			ActionResult actionResult = this.actionResult;
			if (actionResult != ActionResult.Error)
			{
				if (actionResult == ActionResult.Success)
				{
					Utility.ShowMsg("Bạn thực hiện thành công", "Thông báo");
				}
			}
			else
			{
				Utility.ShowMsg("Lỗi trong quá trình cập nhập", "Thông báo");
			}
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x0034531C File Offset: 0x0034351C
		private void InitData()
		{
			try
			{
				DataTable dataTable = new Select().From(DmucDichvucl.Schema).ExecuteDataSet().Tables[0];
				DataTable dataTable2 = dataTable.Clone();
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (Utility.CoquyenTruycapDanhmuc(Utility.sDbnull(dataRow[DmucDichvucl.Columns.IdLoaidichvu]), "0"))
					{
						dataTable2.ImportRow(dataRow);
					}
				}
				DataBinding.BindDataCombobox(this.cboService, dataTable2, DmucDichvucl.Columns.IdDichvu, DmucDichvucl.Columns.TenDichvu, "---Chọn---", true);
				Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtDataDetailService, true, true, "1=1", "stt_hthi_dichvu,stt_hthi_chitiet," + DmucDichvuclsChitiet.Columns.TenChitietdichvu);
				this.dt_KhoaThucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				this.cboKhoaTH.DataSource = this.dt_KhoaThucHien;
				this.cboKhoaTH.ValueMember = DmucKhoaphong.Columns.MaKhoaphong;
				this.cboKhoaTH.DisplayMember = DmucKhoaphong.Columns.TenKhoaphong;
				this.cboKhoaTH.SelectedIndex = 0;
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin khoa");
			}
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x003454A8 File Offset: 0x003436A8
		private void frm_qhe_doituong_dichvuCls_Load(object sender, EventArgs e)
		{
			this.cmdThemMoi.Visible = Utility.Coquyen("danhmuc_quyen_themmoidichvu");
			this.cmdCapNhap.Visible = Utility.Coquyen("danhmuc_quyen_themmoidichvu");
			this.LoadData();
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x003454E0 File Offset: 0x003436E0
		private void LoadData()
		{
			try
			{
				this.CLS_GIATHEO_KHOAKCB = (THU_VIEN_CHUNG.Laygiatrithamsohethong("CLS_GIATHEO_KHOAKCB", "0", true) == "1");
				this.cboKhoaTH.Enabled = this.CLS_GIATHEO_KHOAKCB;
				if (!this.CLS_GIATHEO_KHOAKCB)
				{
					this.cboKhoaTH.Text = "Tất cả";
				}
				this.InitData();
				this.ModifyCommand1();
				this.ModifyCommand();
				this.m_blnLoaded = true;
				this.cboService_SelectedIndexChanged(this.cboService, new EventArgs());
				if (this.grdList.GetDataRows().Length > 0)
				{
					this.grdList.MoveFirst();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x003455B0 File Offset: 0x003437B0
		private void cmdSearchOnGrid_Click(object sender, EventArgs e)
		{
			this.grdList.FilterMode = FilterMode.Automatic;
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x003455C0 File Offset: 0x003437C0
		private void SaveAll()
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				decimal d = this.LayGiaDV();
				int num = -1;
				decimal num2 = 0m;
				decimal num3 = this.LayGiaBHYT();
				string text = "ALL";
				foreach (GridEXRow gridEXRow in this.grdQhe.GetRows())
				{
					num = Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.IdChitietdichvu].Value, -1);
					SqlQuery sqlQuery = new Select().From(QheDoituongDichvucl.Schema).Where(QheDoituongDichvucl.Columns.IdChitietdichvu).IsEqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.IdChitietdichvu].Value, -1)).And(QheDoituongDichvucl.Columns.MaDoituongKcb).IsEqualTo(Utility.sDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.MaDoituongKcb].Value, "-1")).And(QheDoituongDichvucl.Columns.MaKhoaThuchien).IsEqualTo(Utility.sDbnull(this.cboKhoaTH.SelectedValue, ""));
					num2 = Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.PhuthuTraituyen].Value, 0);
					decimal num4 = Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.TyleTt].Value, 0);
					int num5 = Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.IdLoaidoituongKcb].Value, 0);
					text = Utility.sDbnull(this.cboKhoaTH.SelectedValue, "ALL");
					if (gridEXRow.Cells[QheDoituongDichvucl.Columns.IdLoaidoituongKcb].Value.ToString() == "0" && d > 0m)
					{
						num3 = Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.DonGia].Value, 0);
						if (PropertyLib._QheGiaCLSProperties.TudongDieuChinhGiaPTTT)
						{
							num2 = ((d - num3 > 0m) ? (d - num3) : 0m);
						}
					}
					if (sqlQuery.GetRecordCount() > 0)
					{
						new Update(QheDoituongDichvucl.Schema).Set(QheDoituongDichvucl.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(QheDoituongDichvucl.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(QheDoituongDichvucl.Columns.IdDichvu).EqualTo(this.GetService_ID(Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.IdChitietdichvu].Value, -1))).Set(QheDoituongDichvucl.Columns.DonGia).EqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.DonGia].Value, 0)).Set(QheDoituongDichvucl.Columns.TyleTt).EqualTo(num4).Set(QheDoituongDichvucl.Columns.PhuthuDungtuyen).EqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.PhuthuDungtuyen].Value, 0)).Set(QheDoituongDichvucl.Columns.PhuthuTraituyen).EqualTo(num2).Set(QheDoituongDichvucl.Columns.MotaThem).EqualTo(Utility.sDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.MotaThem].Value, "")).Where(QheDoituongDichvucl.Columns.IdChitietdichvu).IsEqualTo(this.ServiceDetail_ID).And(QheDoituongDichvucl.Columns.IdLoaidoituongKcb).IsEqualTo(Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.IdLoaidoituongKcb].Value, -1)).And(QheDoituongDichvucl.Columns.MaKhoaThuchien).IsEqualTo(text).Execute();
					}
					else
					{
						DmucDoituongkcbCollection dmucDoituongkcbCollection = new DmucDoituongkcbController().FetchByQuery(DmucDoituongkcb.CreateQuery().AddWhere(DmucDoituongkcb.Columns.MaDoituongKcb, Comparison.Equals, Utility.sDbnull(gridEXRow.Cells[DmucDoituongkcb.Columns.MaDoituongKcb].Value, "-1")));
						foreach (DmucDoituongkcb dmucDoituongkcb in dmucDoituongkcbCollection)
						{
							QheDoituongDichvucl qheDoituongDichvucl = new QheDoituongDichvucl();
							qheDoituongDichvucl.IdDoituongKcb = dmucDoituongkcb.IdDoituongKcb;
							qheDoituongDichvucl.IdDichvu = Utility.Int16Dbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.IdDichvu].Value, -1);
							qheDoituongDichvucl.IdChitietdichvu = new int?(Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.IdChitietdichvu].Value, -1));
							qheDoituongDichvucl.TyleGiam = new decimal?(0m);
							qheDoituongDichvucl.KieuGiamgia = 0;
							qheDoituongDichvucl.DonGia = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.DonGia].Value, 0));
							qheDoituongDichvucl.TyleTt = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.TyleTt].Value, 0));
							qheDoituongDichvucl.PhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.PhuthuDungtuyen].Value, 0));
							qheDoituongDichvucl.PhuthuTraituyen = new decimal?(num2);
							qheDoituongDichvucl.IdLoaidoituongKcb = new int?(Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.IdLoaidoituongKcb].Value, -1));
							qheDoituongDichvucl.MaDoituongKcb = dmucDoituongkcb.MaDoituongKcb;
							qheDoituongDichvucl.NguoiTao = globalVariables.UserName;
							qheDoituongDichvucl.NgayTao = new DateTime?(globalVariables.SysDate);
							qheDoituongDichvucl.MaKhoaThuchien = text;
							qheDoituongDichvucl.IsNew = true;
							qheDoituongDichvucl.Save();
							gridEXRow.BeginEdit();
							gridEXRow.Cells[QheDoituongDichvucl.Columns.IdQuanhe].Value = qheDoituongDichvucl.IdQuanhe;
							gridEXRow.EndEdit();
						}
					}
					gridEXRow.BeginEdit();
					gridEXRow.Cells[QheDoituongDichvucl.Columns.PhuthuTraituyen].Value = num2;
					gridEXRow.EndEdit();
					this.grdQhe.UpdateData();
					if (PropertyLib._QheGiaCLSProperties.TudongDieuChinhGiaDichVu)
					{
						SqlQuery sqlQuery2 = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.Columns.IdLoaidoituongKcb).IsEqualTo(1).And(DmucDoituongkcb.Columns.MaDoituongKcb).IsEqualTo(Utility.sDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.MaDoituongKcb].Value, "-1"));
						DmucDoituongkcb dmucDoituongkcb2 = sqlQuery2.ExecuteSingle<DmucDoituongkcb>();
						if (dmucDoituongkcb2 != null)
						{
							new Update(DmucDichvuclsChitiet.Schema).Set(DmucDichvuclsChitiet.Columns.DonGia).EqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.DonGia].Value, 0)).Where(DmucDichvuclsChitiet.Columns.IdChitietdichvu).IsEqualTo(Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.IdChitietdichvu].Value, -1)).Execute();
						}
					}
				}
				if (PropertyLib._QheGiaCLSProperties.TudongDieuChinhGiaBHYT)
				{
					if (num3 >= 0m)
					{
						QheDoituongDichvuclCollection qheDoituongDichvuclCollection = new Select().From(QheDoituongDichvucl.Schema).Where(QheDoituongDichvucl.Columns.IdChitietdichvu).IsEqualTo(num).And(QheDoituongDichvucl.MaKhoaThuchienColumn).IsNotEqualTo(text).ExecuteAsCollection<QheDoituongDichvuclCollection>();
						foreach (QheDoituongDichvucl qheDoituongDichvucl2 in qheDoituongDichvuclCollection)
						{
							int num5 = qheDoituongDichvucl2.IdLoaidoituongKcb.Value;
							if (num5 == 1)
							{
								d = qheDoituongDichvucl2.DonGia.Value;
							}
						}
						num2 = 0m;
						foreach (QheDoituongDichvucl qheDoituongDichvucl2 in qheDoituongDichvuclCollection)
						{
							if (qheDoituongDichvucl2.IdLoaidoituongKcb.Value.ToString() == "0" && d > 0m)
							{
								num2 = ((d - num3 > 0m) ? (d - num3) : 0m);
								Update update = new Update(QheDoituongDichvucl.Schema).Set(QheDoituongDichvucl.DonGiaColumn).EqualTo(num3);
								if (PropertyLib._QheGiaCLSProperties.TudongDieuChinhGiaPTTT)
								{
									update.Set(QheDoituongDichvucl.PhuthuTraituyenColumn).EqualTo(num2);
								}
								update.Where(QheDoituongDichvucl.IdLoaidoituongKcbColumn).IsEqualTo(0).And(QheDoituongDichvucl.IdChitietdichvuColumn).IsEqualTo(num).And(QheDoituongDichvucl.MaKhoaThuchienColumn).IsNotEqualTo(text).Execute();
							}
						}
					}
				}
				Utility.SetMsg(this.lblMsg, "Bạn thực hiện cập nhập giá thành công", false);
			}
			catch (Exception ex)
			{
				Utility.SetMsg(this.lblMsg, "Lỗi trong quá trình cập nhập thông tin", false);
			}
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x00345FF8 File Offset: 0x003441F8
		private int GetService_ID(int v_ServiceDetail_ID)
		{
			int result = -1;
			DataRow[] array = globalVariables.gv_dtDmucDichvuClsChitiet.Select(DmucDichvuclsChitiet.Columns.IdChitietdichvu + "=" + v_ServiceDetail_ID);
			if (array.GetLength(0) > 0)
			{
				result = Utility.Int32Dbnull(array[0][DmucDichvucl.Columns.IdDichvu], -1);
			}
			return result;
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x0034605C File Offset: 0x0034425C
		private short GetService_ID2(int v_ServiceDetail_ID)
		{
			short result = -1;
			DataRow[] array = globalVariables.gv_dtDmucDichvuClsChitiet.Select(DmucDichvuclsChitiet.Columns.IdChitietdichvu + "=" + v_ServiceDetail_ID);
			if (array.GetLength(0) > 0)
			{
				result = Utility.Int16Dbnull(array[0][DmucDichvucl.Columns.IdDichvu], -1);
			}
			return result;
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x003460C0 File Offset: 0x003442C0
		private decimal GetLastPrice(decimal Price, int v_DiscountType, decimal v_DiscountRate)
		{
			decimal result = 0m;
			if (v_DiscountType == 1)
			{
				result = Price - v_DiscountRate;
			}
			if (v_DiscountType == 0)
			{
				result = Price * (100m - v_DiscountRate) / 100m;
			}
			return result;
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x0034611C File Offset: 0x0034431C
		private void frm_qhe_doituong_dichvuCls_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdClose.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.LoadData();
			}
			if (e.KeyCode == Keys.N && e.Control)
			{
				this.cmdThemMoi.PerformClick();
			}
			if (e.KeyCode == Keys.U && e.Control)
			{
				this.cmdUpdate.PerformClick();
			}
			if (e.KeyCode == Keys.S && e.Control)
			{
				this.cmdSaveObjectAll_Click(this.cmdSaveObjectAll, new EventArgs());
			}
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x003461DA File Offset: 0x003443DA
		private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand1();
			this.ModifyCommand();
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x003461EB File Offset: 0x003443EB
		private void txtDetailLastPrice_LostFocus(object sender, EventArgs e)
		{
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x003461EE File Offset: 0x003443EE
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			this.printPreviewDialog1.ShowDialog();
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x00346200 File Offset: 0x00344400
		private void cmdExportExcel_Click(object sender, EventArgs e)
		{
			this.v_DataPrint = SPs.DmucLaydulieuQhedichvuclsIn(new int?(Utility.Int32Dbnull(this.cboKieuIn.SelectedValue, 0))).GetDataSet().Tables[0];
			if (this.v_DataPrint.Rows.Count > 0)
			{
				string text = "qhe_PhieuinGiaCLStheodoituong";
				string pathExcel = Utility.GetPathExcel(text);
				C1XLBook c1XLBook = new C1XLBook();
				c1XLBook.Load(pathExcel);
				c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
				XLSheet xlsheet = c1XLBook.Sheets[0];
				DataTable dataTable = this.v_DataPrint;
				int num = 6;
				int num2 = 0;
				int num3 = 1;
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					if (i == 0)
					{
						xlsheet[num, num2].SetValue(string.Format("{0}.{1}", num3, Convert.ToString(dataTable.Rows[i]["Ten_dichvu"])), HamDungChung.styleStringLeft_Bold(c1XLBook));
						num3++;
						num++;
					}
					else if (dataTable.Rows[i]["Ten_dichvu"].ToString() != dataTable.Rows[i - 1]["Ten_dichvu"].ToString())
					{
						xlsheet[num, num2].SetValue(string.Format("{0}.{1}", num3, Convert.ToString(dataTable.Rows[i]["Ten_dichvu"])), HamDungChung.styleStringLeft_Bold(c1XLBook));
						num3++;
						num++;
					}
					xlsheet[num, num2].SetValue(Convert.ToString(i.ToString()), HamDungChung.styleStringCenter(c1XLBook));
					xlsheet[num, num2 + 1].SetValue(Convert.ToString(dataTable.Rows[i]["ma_chitietdichvu"]), HamDungChung.styleStringCenter(c1XLBook));
					xlsheet[num, num2 + 2].SetValue(Convert.ToString(dataTable.Rows[i]["ma_chitietdichvu_bhyt"]), HamDungChung.styleStringLeft(c1XLBook));
					xlsheet[num, num2 + 3].SetValue(Convert.ToString(dataTable.Rows[i]["ten_chitietdichvu"]), HamDungChung.styleStringLeft(c1XLBook));
					xlsheet[num, num2 + 4].SetValue(Convert.ToDecimal(dataTable.Rows[i]["gia_bhyt"]), HamDungChung.styleNumber(c1XLBook));
					xlsheet[num, num2 + 5].SetValue(Convert.ToDecimal(dataTable.Rows[i]["gia_dv"]), HamDungChung.styleNumber(c1XLBook));
					num++;
				}
				string text2 = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
				string path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
				if (!Directory.Exists(path))
				{
					Directory.CreateDirectory(path);
				}
				c1XLBook.Save(string.Concat(new string[]
				{
					AppDomain.CurrentDomain.BaseDirectory,
					"\\TemplateExcel\\ExportExcel\\",
					text,
					text2,
					".xls"
				}));
				Process.Start(new ProcessStartInfo(string.Concat(new string[]
				{
					AppDomain.CurrentDomain.BaseDirectory,
					"\\TemplateExcel\\ExportExcel\\",
					text,
					text2,
					".xls"
				})));
			}
		}

		// Token: 0x06001AB3 RID: 6835 RVA: 0x003465E8 File Offset: 0x003447E8
		private void grdObjectTypeList_SelectionChanged(object sender, EventArgs e)
		{
			this._rowFilter = "1=1";
			if (this.grdObjectTypeList.CurrentRow != null)
			{
				this.v_ObjectType_Id = Utility.Int32Dbnull(this.grdObjectTypeList.CurrentRow.Cells[QheDoituongDichvucl.Columns.IdDoituongKcb].Value, -1);
				this._rowFilter = DmucDoituongkcb.Columns.IdDoituongKcb + "=" + this.v_ObjectType_Id;
			}
			this.m_dtObjectRelationService.DefaultView.RowFilter = this._rowFilter;
			this.m_dtObjectRelationService.AcceptChanges();
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x00346688 File Offset: 0x00344888
		private QheDoituongDichvucl CreateObjectTypeService(GridEXRow gridExRow)
		{
			return new QheDoituongDichvucl
			{
				DonGia = new decimal?(Utility.DecimaltoDbnull(gridExRow.Cells[QheDoituongDichvucl.Columns.DonGia].Value, 0)),
				PhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(gridExRow.Cells[QheDoituongDichvucl.Columns.PhuthuDungtuyen].Value, 0)),
				IdChitietdichvu = new int?((int)Utility.Int16Dbnull(gridExRow.Cells[QheDoituongDichvucl.Columns.IdChitietdichvu].Value)),
				MotaThem = gridExRow.Cells[QheDoituongDichvucl.Columns.MotaThem].Value.ToString(),
				IdDoituongKcb = Utility.Int16Dbnull(gridExRow.Cells[QheDoituongDichvucl.Columns.IdDoituongKcb].Value, -1),
				TyleGiam = new decimal?(Utility.Int16Dbnull(gridExRow.Cells[QheDoituongDichvucl.Columns.TyleGiam].Value, -1)),
				KieuGiamgia = Utility.ByteDbnull(gridExRow.Cells[QheDoituongDichvucl.Columns.KieuGiamgia].Value)
			};
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x003467BC File Offset: 0x003449BC
		private decimal GetLastPrice(GridEXRow gridExRow)
		{
			decimal result;
			if (gridExRow.Cells[QheDoituongDichvucl.Columns.KieuGiamgia].Value.ToString() == "0")
			{
				result = Utility.DecimaltoDbnull(gridExRow.Cells[QheDoituongDichvucl.Columns.DonGia].Value, 0) * (100m - Utility.DecimaltoDbnull(gridExRow.Cells[QheDoituongDichvucl.Columns.TyleGiam].Value)) / 100m;
			}
			else
			{
				result = Utility.DecimaltoDbnull(gridExRow.Cells[QheDoituongDichvucl.Columns.DonGia].Value, 0) - Utility.DecimaltoDbnull(gridExRow.Cells[QheDoituongDichvucl.Columns.TyleGiam].Value, 0);
			}
			return result;
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x00346899 File Offset: 0x00344A99
		private void cmDeteleServiceDetail_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x0034689C File Offset: 0x00344A9C
		private void txtDetailLastPrice_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x003468A6 File Offset: 0x00344AA6
		private void cmdSaveObjectAll_Click(object sender, EventArgs e)
		{
			this.SaveAll();
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x003468B0 File Offset: 0x00344AB0
		private decimal LayGiaDV()
		{
			foreach (GridEXRow gridEXRow in this.grdQhe.GetRows())
			{
				if (gridEXRow.Cells[DmucDoituongkcb.Columns.IdLoaidoituongKcb].Value.ToString() == "1")
				{
					return Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.DonGia].Value, 0);
				}
			}
			return -1m;
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x00346940 File Offset: 0x00344B40
		private decimal LayGiaBHYT()
		{
			foreach (GridEXRow gridEXRow in this.grdQhe.GetRows())
			{
				if (gridEXRow.Cells[DmucDoituongkcb.Columns.IdLoaidoituongKcb].Value.ToString() == "0")
				{
					return Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.DonGia].Value, 0);
				}
			}
			return -1m;
		}

		// Token: 0x06001ABB RID: 6843 RVA: 0x003469D0 File Offset: 0x00344BD0
		private void SaveQheDoituongDichvuCSL()
		{
			try
			{
				foreach (GridEXRow gridEXRow in this.grdList.GetRows())
				{
					SqlQuery sqlQuery = new Select().From(QheDoituongDichvucl.Schema).Where(QheDoituongDichvucl.Columns.IdChitietdichvu).IsEqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.IdChitietdichvu].Value, -1)).And(QheDoituongDichvucl.Columns.IdLoaidoituongKcb).IsEqualTo(Utility.Int32Dbnull(gridEXRow.Cells[DmucDoituongkcb.Columns.IdLoaidoituongKcb].Value, -1));
					if (sqlQuery.GetRecordCount() > 0)
					{
						new Update(QheDoituongDichvucl.Schema).Set(QheDoituongDichvucl.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(QheDoituongDichvucl.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(QheDoituongDichvucl.Columns.IdDichvu).EqualTo(this.GetService_ID(Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.IdChitietdichvu].Value, -1))).Set(QheDoituongDichvucl.Columns.DonGia).EqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.DonGia].Value, 0)).Set(QheDoituongDichvucl.Columns.PhuthuDungtuyen).EqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.PhuthuDungtuyen].Value, 0)).Set(QheDoituongDichvucl.Columns.PhuthuTraituyen).EqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.PhuthuTraituyen].Value, 0)).Set(QheDoituongDichvucl.Columns.MotaThem).EqualTo(Utility.sDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.MotaThem].Value, "")).Set(QheDoituongDichvucl.Columns.MaKhoaThuchien).EqualTo(Utility.sDbnull(this.cboKhoaTH.SelectedValue, "")).Set(QheDoituongDichvucl.Columns.TyleTt).EqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.TyleTt].Value, 0)).Where(QheDoituongDichvucl.Columns.IdChitietdichvu).IsEqualTo(this.ServiceDetail_ID).And(QheDoituongDichvucl.Columns.IdLoaidoituongKcb).IsEqualTo(Utility.Int32Dbnull(gridEXRow.Cells[DmucDoituongkcb.Columns.IdLoaidoituongKcb].Value, -1)).Execute();
					}
					else
					{
						new QheDoituongDichvuclController().Insert(-1, this.GetService_ID2(Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.IdChitietdichvu].Value, -1)), new int?(Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.IdChitietdichvu].Value, -1)), new decimal?(0m), Utility.ByteDbnull(1), Utility.sDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.MotaThem].Value, ""), new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.DonGia].Value, 0)), new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.PhuthuDungtuyen].Value, 0)), new int?(Utility.Int32Dbnull(gridEXRow.Cells[DmucDoituongkcb.Columns.IdLoaidoituongKcb].Value, -1)), new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.PhuthuTraituyen].Value, 0)), "", new DateTime?(globalVariables.SysDate), globalVariables.UserName, null, null, Utility.sDbnull(this.cboKhoaTH.SelectedValue, ""), new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.TyleTt].Value, 0)));
					}
					SqlQuery sqlQuery2 = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.Columns.IdLoaidoituongKcb).IsEqualTo(1);
					DmucDoituongkcb dmucDoituongkcb = sqlQuery2.ExecuteSingle<DmucDoituongkcb>();
					if (dmucDoituongkcb != null && dmucDoituongkcb.MaDoituongKcb == "DV")
					{
						new Update(DmucDichvuclsChitiet.Schema).Set(DmucDichvuclsChitiet.Columns.DonGia).EqualTo(Utility.DecimaltoDbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.DonGia].Value, 0)).Where(DmucDichvuclsChitiet.Columns.IdChitietdichvu).IsEqualTo(Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.IdChitietdichvu].Value, -1)).Execute();
					}
				}
				Utility.ShowMsg("Bạn thực hiện cập nhập giá thành công", "Thông báo");
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi trong quá trình cập nhập thông tin", "Thông báo lỗi", MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06001ABC RID: 6844 RVA: 0x00346F18 File Offset: 0x00345118
		private void cmdUpdate_Click(object sender, EventArgs e)
		{
			this.ActionUpdate();
		}

		// Token: 0x06001ABD RID: 6845 RVA: 0x00346F24 File Offset: 0x00345124
		private void ActionUpdate()
		{
			if (this.grdList.CurrentRow != null && this.grdList.CurrentRow.RowType == RowType.Record)
			{
				if (this.grdList.CurrentRow == null)
				{
					return;
				}
				this.v_ServiceDetail_ID = Utility.Int32Dbnull(this.grdList.GetValue(DmucDichvuclsChitiet.Columns.IdChitietdichvu), -1);
				frm_themmoi_dichvucls_chitiet frm_themmoi_dichvucls_chitiet = new frm_themmoi_dichvucls_chitiet();
				frm_themmoi_dichvucls_chitiet.txtID.Text = Utility.sDbnull(this.v_ServiceDetail_ID);
				frm_themmoi_dichvucls_chitiet.m_enAction = action.Update;
				frm_themmoi_dichvucls_chitiet.dtDataServiceDetail = this.m_dtDataDetailService;
				if (this.grdList.CurrentRow != null)
				{
					frm_themmoi_dichvucls_chitiet.drServiceDetail = Utility.FetchOnebyCondition(this.m_dtDataDetailService, DmucDichvuclsChitiet.Columns.IdChitietdichvu + "=" + this.v_ServiceDetail_ID);
				}
				frm_themmoi_dichvucls_chitiet.ShowDialog();
			}
			this.ModifyCommand();
			this.ModifyCommand1();
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x00347024 File Offset: 0x00345224
		private void chkExpand_CheckedChanged(object sender, EventArgs e)
		{
			this.grdList.GroupMode = (this.chkExpand.Checked ? GroupMode.Default : GroupMode.Expanded);
			this.chkExpand.Text = (this.chkExpand.Checked ? "Mở rộng" : "Thu lại");
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x00347078 File Offset: 0x00345278
		private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
		{
			this.cmdUpdate.Enabled = false;
			if (this.grdList.RowCount > 0)
			{
				this.cmdUpdate.Enabled = (this.grdList.RowCount > 0 && this.grdList.CurrentRow.RowType == RowType.Record);
			}
		}

		// Token: 0x06001AC0 RID: 6848 RVA: 0x003470DB File Offset: 0x003452DB
		private void groupBox5_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x06001AC1 RID: 6849 RVA: 0x003470E0 File Offset: 0x003452E0
		private void cmdPrintRelationObject_Click(object sender, EventArgs e)
		{
			this.v_DataPrint = SPs.DmucLaydulieuQhedichvuclsIn(new int?(Utility.Int32Dbnull(this.cboKieuIn.SelectedValue, 0))).GetDataSet().Tables[0];
			THU_VIEN_CHUNG.CreateXML(this.v_DataPrint, "qhe_PhieuinGiaCLStheodoituong.XML");
			this.PrintReport(PropertyLib._QheGiaCLSProperties.TieudeBaocaoGiaCls);
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x00347148 File Offset: 0x00345348
		private void ProcessDataReport(ref DataTable dataTable)
		{
			if (!dataTable.Columns.Contains("Price_DV"))
			{
				dataTable.Columns.Add("Price_DV", typeof(decimal));
			}
			if (!dataTable.Columns.Contains("Price_BHYT"))
			{
				dataTable.Columns.Add("Price_BHYT", typeof(decimal));
			}
			if (!dataTable.Columns.Contains("Price_KYC"))
			{
				dataTable.Columns.Add("Price_KYC", typeof(decimal));
			}
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow[] array = this.m_dtReportObjectType.Select(string.Concat(new object[]
				{
					DmucDoituongkcb.Columns.IdLoaidoituongKcb,
					" =1 and ",
					DmucDichvuclsChitiet.Columns.IdChitietdichvu,
					"=",
					Utility.Int32Dbnull(dataRow[QheDoituongDichvucl.Columns.IdChitietdichvu], -1)
				}));
				if (array.GetLength(0) > 0)
				{
					dataRow["Price_DV"] = Utility.DecimaltoDbnull(array[0][QheDoituongDichvucl.Columns.DonGia], 0);
				}
				DataRow[] array2 = this.m_dtReportObjectType.Select(string.Concat(new object[]
				{
					DmucDoituongkcb.Columns.IdLoaidoituongKcb,
					" =0 and ",
					DmucDichvuclsChitiet.Columns.IdChitietdichvu,
					"=",
					Utility.Int32Dbnull(dataRow[QheDoituongDichvucl.Columns.IdChitietdichvu], -1)
				}));
				if (array2.GetLength(0) > 0)
				{
					dataRow["Price_BHYT"] = Utility.DecimaltoDbnull(array2[0][QheDoituongDichvucl.Columns.DonGia], 0);
				}
				DataRow[] array3 = this.m_dtReportObjectType.Select(string.Concat(new object[]
				{
					DmucDoituongkcb.Columns.IdLoaidoituongKcb,
					"= 2  and and ",
					DmucDichvuclsChitiet.Columns.IdChitietdichvu,
					"=",
					Utility.Int32Dbnull(dataRow[QheDoituongDichvucl.Columns.IdChitietdichvu], -1)
				}));
				if (array3.GetLength(0) > 0)
				{
					dataRow["Price_KYC"] = Utility.DecimaltoDbnull(array3[0][QheDoituongDichvucl.Columns.DonGia], 0);
				}
			}
			dataTable.AcceptChanges();
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x0034743C File Offset: 0x0034563C
		private void PrintReport(string sTitleReport)
		{
			string formTitle = "";
			string text = "";
			ReportDocument report = Utility.GetReport("qhe_PhieuinGiaCLStheodoituong", ref formTitle, ref text);
			if (report != null)
			{
				frmPrintPreview frmPrintPreview = new frmPrintPreview(formTitle, report, true, this.v_DataPrint.Rows.Count > 0);
				Utility.WaitNow(this);
				report.SetDataSource(this.v_DataPrint);
				Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
				Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
				Utility.SetParameterValue(report, "sTitleReport", sTitleReport);
				Utility.SetParameterValue(report, "sDateTime", Utility.FormatDateTime(globalVariables.SysDate));
				Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
				frmPrintPreview.crptViewer.ReportSource = report;
				frmPrintPreview.ShowDialog();
				Utility.DefaultNow(this);
			}
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x00347524 File Offset: 0x00345724
		private DataTable GetDataCheck()
		{
			DataTable dataTable = this.m_dtDataDetailService.Copy();
			foreach (GridEXRow gridEXRow in this.grdList.GetCheckedRows())
			{
				DataRow[] array = dataTable.Select(DmucDichvuclsChitiet.Columns.IdChitietdichvu + "=" + Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongDichvucl.Columns.IdChitietdichvu].Value, -1));
				if (array.GetLength(0) <= 0)
				{
					array[0].Delete();
				}
			}
			dataTable.AcceptChanges();
			return dataTable;
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x003475D0 File Offset: 0x003457D0
		private void cmdThemMoi_Click(object sender, EventArgs e)
		{
			if (this.grdList.CurrentRow != null && this.grdList.CurrentRow.RowType == RowType.Record)
			{
				if (this.grdList.CurrentRow == null)
				{
					return;
				}
				frm_themmoi_dichvucls_chitiet frm_themmoi_dichvucls_chitiet = new frm_themmoi_dichvucls_chitiet();
				frm_themmoi_dichvucls_chitiet.grdlist = this.grdList;
				frm_themmoi_dichvucls_chitiet.txtID.Text = "-1";
				frm_themmoi_dichvucls_chitiet.m_enAction = action.Insert;
				frm_themmoi_dichvucls_chitiet.dtDataServiceDetail = this.m_dtDataDetailService;
				if (this.grdList.CurrentRow != null)
				{
					frm_themmoi_dichvucls_chitiet.drServiceDetail = Utility.FetchOnebyCondition(this.m_dtDataDetailService, DmucDichvuclsChitiet.Columns.IdChitietdichvu + "=" + this.v_ServiceDetail_ID);
				}
				frm_themmoi_dichvucls_chitiet.ShowDialog();
			}
			this.ModifyCommand();
			this.ModifyCommand1();
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x003476B0 File Offset: 0x003458B0
		private void cmdCapNhap_Click(object sender, EventArgs e)
		{
			this.ActionUpdate();
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x003476BC File Offset: 0x003458BC
		private void cboKhoaTH_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnLoaded && this.CLS_GIATHEO_KHOAKCB)
			{
				this.grdList_SelectionChanged(this.grdList, e);
			}
		}

		// Token: 0x04002B53 RID: 11091
		private readonly DataTable m_dtObjectRelationService = new DataTable();

		// Token: 0x04002B54 RID: 11092
		private readonly DataTable m_dtReportObjectType = new DataTable();

		// Token: 0x04002B55 RID: 11093
		private bool CLS_GIATHEO_KHOAKCB;

		// Token: 0x04002B56 RID: 11094
		private int ObjectType_ID = -1;

		// Token: 0x04002B57 RID: 11095
		private int ServiceDetail_ID = -1;

		// Token: 0x04002B58 RID: 11096
		private int ServiceObject_Type_ID = -1;

		// Token: 0x04002B59 RID: 11097
		private int Service_ID = -1;

		// Token: 0x04002B5A RID: 11098
		private string _rowFilter = "1=1";

		// Token: 0x04002B5B RID: 11099
		private ActionResult actionResult = ActionResult.Error;

		// Token: 0x04002B5C RID: 11100
		private DataSet ds = new DataSet();

		// Token: 0x04002B5D RID: 11101
		private DataTable dt_KhoaThucHien;

		// Token: 0x04002B5E RID: 11102
		private Query m_Query = QheDoituongDichvucl.CreateQuery();

		// Token: 0x04002B5F RID: 11103
		private bool m_blnLoaded;

		// Token: 0x04002B60 RID: 11104
		private DataTable m_dtDataDetailService = new DataTable();

		// Token: 0x04002B61 RID: 11105
		private DataTable m_dtObjectType = new DataTable();

		// Token: 0x04002B62 RID: 11106
		private DataTable m_dtObjectTypeDetailService = new DataTable();

		// Token: 0x04002B63 RID: 11107
		private DataTable m_dtServiceList = new DataTable();

		// Token: 0x04002B64 RID: 11108
		private DataTable m_dtServiceTypeList = new DataTable();

		// Token: 0x04002B65 RID: 11109
		private string rowFilters = "1=1";

		// Token: 0x04002B66 RID: 11110
		private DataTable v_DataPrint = new DataTable();

		// Token: 0x04002B67 RID: 11111
		private int v_ObjectType_ID = -1;

		// Token: 0x04002B68 RID: 11112
		private int v_ObjectType_Id = -1;

		// Token: 0x04002B69 RID: 11113
		private int v_ObjectType_Service_ID = -1;

		// Token: 0x04002B6A RID: 11114
		private int v_ServiceDetail_ID = -1;
	}
}
