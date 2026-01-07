using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using MaskedTextBox;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000A8 RID: 168
	public partial class frm_PhieuDuTru : Form
	{
		// Token: 0x06000D76 RID: 3446 RVA: 0x001AB66C File Offset: 0x001A986C
		public frm_PhieuDuTru(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
			this.txtthuoc._OnEnterMe += this.txtthuoc__OnEnterMe;
			this.txtSoluongdutru.KeyDown += this.txtSoluongdutru_KeyDown;
			this.txtthuoc._OnSelectionChanged += this.txtthuoc__OnSelectionChanged;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
			base.KeyDown += this.frm_PhieuDuTru_KeyDown;
			this.mnuHuy.Click += this.mnuHuy_Click;
			this.mnuHuyAll.Click += this.mnuHuyAll_Click;
			this.chkUpdate.CheckedChanged += this.chkUpdate_CheckedChanged;
			this.chkHienthithuoccoDutru.CheckedChanged += this.chkHienthithuoccoDutru_CheckedChanged;
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x001AB799 File Offset: 0x001A9999
		private void chkHienthithuoccoDutru_CheckedChanged(object sender, EventArgs e)
		{
			this.m_Thuoc.DefaultView.Sort = (this.chkHienthithuoccoDutru.Checked ? "COQUANHE desc,ten_thuoc,ten_donvitinh" : "ten_thuoc,ten_donvitinh");
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x001AB7C7 File Offset: 0x001A99C7
		private void chkUpdate_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x001AB7CC File Offset: 0x001A99CC
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			if (!Utility.isValidGrid(this.grdList))
			{
				this.mnuHuy.Enabled = false;
			}
			else
			{
				int num = Utility.Int32Dbnull(this.grdList.GetValue("SO_LUONG"), 0);
				this.mnuHuy.Enabled = (num > 0);
			}
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x001AB828 File Offset: 0x001A9A28
		private void mnuHuyAll_Click(object sender, EventArgs e)
		{
			this.Huydutru();
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x001AB832 File Offset: 0x001A9A32
		private void mnuHuy_Click(object sender, EventArgs e)
		{
			this.Huydutru();
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x001AB83C File Offset: 0x001A9A3C
		private void frm_PhieuDuTru_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.cboKho_SelectedIndexChanged(this.cboKhoxuat, new EventArgs());
			}
			if (e.KeyCode == Keys.S && e.Control)
			{
				this.cmdSave_Click(this.cmdSave, new EventArgs());
			}
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x001AB914 File Offset: 0x001A9B14
		private void txtthuoc__OnSelectionChanged()
		{
			try
			{
				int _idthuoc = Utility.Int32Dbnull(this.txtthuoc.MyID, -1);
				if (_idthuoc > 0)
				{
					IEnumerable<GridEXRow> source = from p in this.grdList.GetDataRows()
					where Utility.Int32Dbnull(p.Cells[DmucThuoc.Columns.IdThuoc].Value, 0) == _idthuoc
					select p;
					if (source.Count<GridEXRow>() > 0)
					{
						this.grdList.MoveTo(source.First<GridEXRow>());
					}
				}
				else
				{
					this.grdList.MoveFirst();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x001ABA10 File Offset: 0x001A9C10
		private void txtSoluongdutru_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyCode == Keys.Return && Utility.Int32Dbnull(this.txtthuoc.MyID, -1) > 0)
				{
					int IDTHUOC = Utility.Int32Dbnull(this.txtthuoc.MyID, -1);
					short num = Utility.Int16Dbnull(this.cboKhoxuat.SelectedValue);
					int num2 = Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtSoluongdutru.Text, 0));
					IEnumerable<GridEXRow> source = from p in this.grdList.GetDataRows()
					where Utility.Int32Dbnull(p.Cells[DmucThuoc.Columns.IdThuoc].Value, 0) == IDTHUOC
					select p;
					int num3 = (source.Count<GridEXRow>() > 0) ? Utility.Int32Dbnull(source.FirstOrDefault<GridEXRow>().Cells["SLUONG_TRONGKHO"].Value, 0) : 0;
					int num4 = num2 - num3;
					num4 = ((num4 <= 0) ? 0 : num4);
					DataRow[] array = this.m_Thuoc.Select(DmucThuoc.Columns.IdThuoc + "=" + IDTHUOC.ToString());
					if (array.Length > 0)
					{
						array[0]["SO_LUONG"] = ((num2 <= 0) ? 0 : num2);
						array[0]["COQUANHE"] = ((num2 <= 0) ? 0 : 1);
						this.grdList.SetValue("SLUONG_CANCHUYEN", num4);
						this.m_Thuoc.AcceptChanges();
					}
					TDutruThuocCollection tdutruThuocCollection = new Select().From(TDutruThuoc.Schema).Where(TDutruThuoc.Columns.IdThuoc).IsEqualTo(IDTHUOC).And(TDutruThuoc.Columns.IdKho).IsEqualTo(num).And(TDutruThuoc.Columns.KieuThuocVt).IsEqualTo(this.KIEU_THUOC_VT).ExecuteAsCollection<TDutruThuocCollection>();
					if (tdutruThuocCollection.Count > 0)
					{
						if (num2 <= 0)
						{
							new Delete().From(TDutruThuoc.Schema).Where(TDutruThuoc.Columns.IdThuoc).IsEqualTo(IDTHUOC).And(TDutruThuoc.Columns.IdKho).IsEqualTo(num).And(TDutruThuoc.Columns.KieuThuocVt).IsEqualTo(this.KIEU_THUOC_VT).Execute();
						}
						else
						{
							new Update(TDutruThuoc.Schema).Set("SO_LUONG").EqualTo(num2).Where(TDutruThuoc.Columns.IdThuoc).IsEqualTo(IDTHUOC).And(TDutruThuoc.Columns.IdKho).IsEqualTo(num).And(TDutruThuoc.Columns.KieuThuocVt).IsEqualTo(this.KIEU_THUOC_VT).Execute();
						}
					}
					else
					{
						new TDutruThuoc
						{
							IdThuoc = IDTHUOC,
							KieuThuocVt = this.KIEU_THUOC_VT,
							IdKho = num,
							SoluongDutru = new int?(num2),
							IsNew = true
						}.Save();
					}
					this.txtthuoc.ResetText();
					this.txtthuoc.Focus();
				}
			}
			catch
			{
			}
			finally
			{
			}
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x001ABD98 File Offset: 0x001A9F98
		private void txtthuoc__OnEnterMe()
		{
			int num = Utility.Int32Dbnull(this.txtthuoc.MyID, -1);
			if (num > 0)
			{
				if (this.m_Thuoc != null && this.m_Thuoc.Columns.Count > 0)
				{
					DataRow[] array = this.m_Thuoc.Select(DmucThuoc.Columns.IdThuoc + "=" + num.ToString());
					if (array.Length > 0)
					{
						this.txtSoluongdutru.Text = Utility.sDbnull(array[0]["SO_LUONG"], "0");
					}
				}
				this.txtSoluongdutru.Focus();
				this.txtSoluongdutru.SelectAll();
			}
			else
			{
				this.txtSoluongdutru.Clear();
			}
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x001ABE74 File Offset: 0x001AA074
		private void LoadKho()
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE_NOITRU();
				this.m_dtKhoLinh = CommonLoadDuoc.LAYTHONGTIN_TUTHUOC();
			}
			else
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
				this.m_dtKhoLinh = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
				{
					"TATCA",
					"NOITRU"
				});
			}
			DataBinding.BindDataCombobox(this.cboKhonhan, this.m_dtKhoLinh, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Kho nhận---", true);
			DataBinding.BindDataCombobox(this.cboKhoxuat, this.m_dtKhoXuat, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Kho xuất---", true);
			this.m_KhoaLinh = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
			DataBinding.BindDataCombobox(this.cboKhoalinh, this.m_KhoaLinh, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "--Khoa lĩnh--", true);
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x001ABF64 File Offset: 0x001AA164
		private void Modifyconmand()
		{
			if (Utility.Int32Dbnull(this.grdList.GetValue("SO_LUONG"), 0) > 0)
			{
				this.cboKhoxuat.Enabled = false;
				this.cboKhoalinh.Enabled = false;
				this.cboKhonhan.Enabled = false;
			}
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x001ABFC0 File Offset: 0x001AA1C0
		private void frm_PhieuDuTru_Load(object sender, EventArgs e)
		{
			this.AutocompleteThuoc();
			this.LoadKho();
			this.hasLoaded = true;
			this.LoadThongTinThuoc();
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x001ABFE0 File Offset: 0x001AA1E0
		private void AutocompleteThuoc()
		{
			try
			{
				DataTable dataTable = new Select().From(DmucThuoc.Schema).Where(DmucThuoc.KieuThuocvattuColumn).IsEqualTo(this.KIEU_THUOC_VT).And(DmucThuoc.TrangThaiColumn).IsEqualTo(1).ExecuteDataSet().Tables[0];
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

		// Token: 0x06000D84 RID: 3460 RVA: 0x001AC088 File Offset: 0x001AA288
		private void LoadThongTinThuoc()
		{
			if (!this.hasLoaded || Utility.Int16Dbnull(this.cboKhoxuat.SelectedValue) <= 0)
			{
				this.m_Thuoc.Rows.Clear();
			}
			else
			{
				this.m_Thuoc = SPs.ThuocLaythongtinDutruthuoc(new short?(Utility.Int16Dbnull(this.cboKhoxuat.SelectedValue)), this.KIEU_THUOC_VT, new short?(Utility.Int16Dbnull(this.cboKhonhan.SelectedValue))).GetDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx_Basic(this.grdList, this.m_Thuoc, true, true, "1=1", "COQUANHE desc,ten_thuoc,ten_donvitinh");
			}
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x001AC138 File Offset: 0x001AA338
		private void cmdGetData_Click(object sender, EventArgs e)
		{
			if (Utility.Int32Dbnull(this.cboKhoxuat.SelectedValue) > 0)
			{
				this.LoadThongTinThuoc();
			}
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x001AC16C File Offset: 0x001AA36C
		private void grdList_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			try
			{
				if (this.grdList.CurrentRow != null && this.grdList.CurrentRow.RowType == RowType.Record)
				{
					int num = Utility.Int32Dbnull(this.grdList.GetValue(DmucThuoc.Columns.IdThuoc), 0);
					short num2 = Utility.Int16Dbnull(this.cboKhoxuat.SelectedValue);
					short num3 = Utility.Int16Dbnull(this.cboKhonhan.SelectedValue);
					int num4 = Utility.Int32Dbnull(this.grdList.GetValue("SO_LUONG"), 0);
					int num5 = Utility.Int32Dbnull(this.grdList.GetValue("id_thuockho"));
					int num6 = Utility.Int32Dbnull(this.grdList.GetValue("SLUONG_TRONGKHO"), 0);
					this.grdList.CurrentRow.BeginEdit();
					if (num4 <= 0)
					{
						this.grdList.CurrentRow.Cells["COQUANHE"].Value = 0;
						this.grdList.CurrentRow.Cells["SO_LUONG"].Value = 0;
						this.grdList.CurrentRow.Cells["SLUONG_CANCHUYEN"].Value = 0;
					}
					else
					{
						this.grdList.CurrentRow.Cells["COQUANHE"].Value = 1;
						this.grdList.CurrentRow.Cells["SO_LUONG"].Value = num4;
						this.grdList.CurrentRow.Cells["SLUONG_CANCHUYEN"].Value = num4 - num6;
					}
					this.grdList.CurrentRow.EndEdit();
					TDutruThuocCollection tdutruThuocCollection = new Select().From(TDutruThuoc.Schema).Where(TDutruThuoc.Columns.IdThuoc).IsEqualTo(num).And(TDutruThuoc.Columns.IdKho).IsEqualTo(num2).And(TDutruThuoc.Columns.IdKhonhan).IsEqualTo(num3).And(TDutruThuoc.Columns.IdThuockho).IsEqualTo(num5).And(TDutruThuoc.Columns.KieuThuocVt).IsEqualTo(this.KIEU_THUOC_VT).ExecuteAsCollection<TDutruThuocCollection>();
					if (tdutruThuocCollection.Count > 0)
					{
						if (num4 <= 0)
						{
							new Delete().From(TDutruThuoc.Schema).Where(TDutruThuoc.Columns.IdThuoc).IsEqualTo(num).And(TDutruThuoc.Columns.IdKho).IsEqualTo(num2).And(TDutruThuoc.Columns.KieuThuocVt).IsEqualTo(this.KIEU_THUOC_VT).Execute();
						}
						else
						{
							new Update(TDutruThuoc.Schema).Set(TDutruThuoc.Columns.SoluongDutru).EqualTo(num4).Where(TDutruThuoc.Columns.IdThuoc).IsEqualTo(num).And(TDutruThuoc.Columns.IdKho).IsEqualTo(num2).And(TDutruThuoc.Columns.KieuThuocVt).IsEqualTo(this.KIEU_THUOC_VT).Execute();
						}
					}
					else
					{
						new TDutruThuoc
						{
							IdThuoc = num,
							KieuThuocVt = this.KIEU_THUOC_VT,
							IdKho = num2,
							SoluongDutru = new int?(num4),
							IdKhonhan = num3,
							IdThuockho = num5,
							IsNew = true
						}.Save();
					}
					this.grdList.UpdateData();
					this.grdList.Refetch();
					this.m_Thuoc.AcceptChanges();
					this.Modifyconmand();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:", ex.Message);
			}
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x001AC570 File Offset: 0x001AA770
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x001AC57C File Offset: 0x001AA77C
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.AcceptQuestion("Bạn có chắc chắn muốn lưu lại toàn bộ thông tin dự trù thuốc/vật tư trong kho?", "Thông báo", true))
				{
					foreach (GridEXRow gridEXRow in this.grdList.GetDataRows())
					{
						int num = Utility.Int32Dbnull(this.grdList.GetValue(DmucThuoc.Columns.IdThuoc), 0);
						short num2 = Utility.Int16Dbnull(this.cboKhoxuat.SelectedValue);
						int num3 = Utility.Int32Dbnull(this.grdList.GetValue("SO_LUONG"), 0);
						if (num3 <= 0)
						{
							new Delete().From(TDutruThuoc.Schema).Where(TDutruThuoc.Columns.IdThuoc).IsEqualTo(num).And(TDutruThuoc.Columns.IdKho).IsEqualTo(num2).And(TDutruThuoc.Columns.KieuThuocVt).IsEqualTo(this.KIEU_THUOC_VT).Execute();
						}
						else
						{
							new Update(TDutruThuoc.Schema).Set(TDutruThuoc.Columns.SoluongDutru).EqualTo(num3).Where(TDutruThuoc.Columns.IdThuoc).IsEqualTo(num).And(TDutruThuoc.Columns.IdKho).IsEqualTo(num2).And(TDutruThuoc.Columns.KieuThuocVt).IsEqualTo(this.KIEU_THUOC_VT).Execute();
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:", ex.Message);
			}
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x001AC724 File Offset: 0x001AA924
		private void cboKho_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.LoadThongTinThuoc();
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x001AC72E File Offset: 0x001AA92E
		private void cmdHuydutru_all_Click(object sender, EventArgs e)
		{
			this.Huydutru();
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x001AC738 File Offset: 0x001AA938
		private void Huydutru()
		{
			try
			{
				int num = this.grdList.GetCheckedRows().Count<GridEXRow>();
				short num2 = Utility.Int16Dbnull(this.cboKhoxuat.SelectedValue);
				if (num <= 0)
				{
					if (Utility.isValidGrid(this.grdList))
					{
						GridEXRow currentRow = this.grdList.CurrentRow;
						if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn hủy dự trù thuốc/vật tư {0} trong kho {1} hay không?", Utility.sDbnull(currentRow.Cells[DmucThuoc.Columns.TenThuoc].Value, "không xác định"), this.cboKhoxuat.Text), "Cảnh báo", true))
						{
							int num3 = Utility.Int32Dbnull(currentRow.Cells[DmucThuoc.Columns.IdThuoc].Value, 0);
							new Delete().From(TDutruThuoc.Schema).Where(TDutruThuoc.Columns.IdThuoc).IsEqualTo(num3).And(TDutruThuoc.Columns.IdKho).IsEqualTo(num2).And(TDutruThuoc.Columns.KieuThuocVt).IsEqualTo(this.KIEU_THUOC_VT).Execute();
							currentRow.BeginEdit();
							currentRow.Cells["COQUANHE"].Value = 0;
							currentRow.Cells["SO_LUONG"].Value = 0;
							currentRow.Cells["SLUONG_CANCHUYEN"].Value = 0;
							currentRow.EndEdit();
							this.grdList.UpdateData();
							this.m_Thuoc.AcceptChanges();
							Utility.ShowMsg(string.Format("Đã hủy dự trù thuốc/vật tư {0} trong kho {1} thành công!", Utility.sDbnull(currentRow.Cells[DmucThuoc.Columns.TenThuoc].Value, "không xác định"), this.cboKhoxuat.Text));
						}
					}
					else
					{
						Utility.ShowMsg("Bạn cần chọn ít nhất một thuốc có dự trù để có thể thực hiện thao tác hủy dự trù thuốc!");
					}
				}
				else if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn hủy toàn bộ dự trù thuốc/vật tư trong kho {0} hay không?", this.cboKhoxuat.Text), "Cảnh báo", true))
				{
					foreach (GridEXRow gridEXRow in this.grdList.GetCheckedRows())
					{
						int num3 = Utility.Int32Dbnull(gridEXRow.Cells[DmucThuoc.Columns.IdThuoc].Value, 0);
						new Delete().From(TDutruThuoc.Schema).Where(TDutruThuoc.Columns.IdThuoc).IsEqualTo(num3).And(TDutruThuoc.Columns.IdKho).IsEqualTo(num2).And(TDutruThuoc.Columns.KieuThuocVt).IsEqualTo(this.KIEU_THUOC_VT).Execute();
						gridEXRow.BeginEdit();
						gridEXRow.Cells["COQUANHE"].Value = 0;
						gridEXRow.Cells["SO_LUONG"].Value = 0;
						gridEXRow.Cells["SLUONG_CANCHUYEN"].Value = 0;
						gridEXRow.EndEdit();
					}
					this.grdList.UpdateData();
					this.m_Thuoc.AcceptChanges();
					Utility.ShowMsg(string.Format("Đã hủy toàn bộ dự trù thuốc/vật tư trong kho {0} thành công!", this.cboKhoxuat.Text));
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:", ex.Message);
			}
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x001ACADC File Offset: 0x001AACDC
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			try
			{
				DataTable dataTable = BAOCAO_THUOC.ThuocLaythongtinInphieuDutruthuoc(new short?(Utility.Int16Dbnull(this.cboKhoxuat.SelectedValue, -1)), this.KIEU_THUOC_VT);
				THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_PhieuDutru.xml");
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu cho báo cáo", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					Utility.UpdateLogotoDatatable(ref dataTable);
					string text = "";
					string path = "";
					string text2 = "thuoc_PhieuDutru";
					ReportDocument report = Utility.GetReport(text2, ref text, ref path);
					if (report != null)
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview(text, report, true, dataTable.Rows.Count > 0);
						report.SetDataSource(dataTable);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = text2;
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "sTitleReport", text);
						Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(globalVariables.SysDate));
						Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						Utility.SetParameterValue(report, "txtTrinhky", "");
						Utility.SetParameterValue(report, "tenkho", this.cboKhoxuat.Text);
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x001ACC9C File Offset: 0x001AAE9C
		private void cboKhoalinh_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.hasLoaded)
				{
					string str = this.cboKhoalinh.SelectedValue.ToString();
					DataRow[] array = this.m_dtKhoLinh.Select("ID_KHOAPHONG=" + str);
					DataTable dataTable = this.m_dtKhoLinh.Clone();
					if (array.Length > 0)
					{
						dataTable = array.CopyToDataTable<DataRow>();
					}
					DataBinding.BindDataCombobox(this.cboKhonhan, dataTable, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "--Chọn tủ thuốc--", false);
					if (dataTable.Rows.Count == 2)
					{
						this.cboKhonhan.SelectedIndex = 1;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x001ACD7C File Offset: 0x001AAF7C
		private void cboKhonhan_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (Utility.Int16Dbnull(this.cboKhonhan.SelectedIndex) > 0)
			{
				this.LoadThongTinThuoc();
				this.Modifyconmand();
			}
		}

		// Token: 0x0400172B RID: 5931
		private DataTable m_Thuoc = new DataTable();

		// Token: 0x0400172C RID: 5932
		private string KIEU_THUOC_VT = "THUOC";

		// Token: 0x0400172D RID: 5933
		private bool hasLoaded = false;

		// Token: 0x0400172E RID: 5934
		private DataTable m_dtKhoXuat;

		// Token: 0x0400172F RID: 5935
		private DataTable m_dtKhoLinh;

		// Token: 0x04001730 RID: 5936
		private DataTable m_KhoaLinh = new DataTable();
	}
}
