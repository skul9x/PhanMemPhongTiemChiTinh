using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using VNS.HIS.DAL;
using VNS.HIS.UI.Forms.NGOAITRU;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Baocao.ThongKe
{
	// Token: 0x02000050 RID: 80
	public partial class frm_baocao_soketquacls : Form
	{
		// Token: 0x0600052D RID: 1325 RVA: 0x000B06F5 File Offset: 0x000AE8F5
		public frm_baocao_soketquacls()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x000B0718 File Offset: 0x000AE918
		private void frm_baocao_soketquacls_Load(object sender, EventArgs e)
		{
			this.dtpFromDate.Value = DateTime.Now;
			this.dtpToDate.Value = DateTime.Now;
			this.cboLoaiSo.SelectedValue = -1;
			DataBinding.BindDataCombobox(this.cboDoiTuong, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng", true);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x000B077C File Offset: 0x000AE97C
		private void SetPropertiesCol(string colName, string colCaption)
		{
			if (this.dtResult.Columns.Contains(colName))
			{
				this.grdResult.RootTable.Columns[colName].Caption = colCaption;
				this.grdResult.RootTable.Columns[colName].AutoSizeMode = ColumnAutoSizeMode.AllCellsAndHeader;
				this.grdResult.RootTable.Columns[colName].FilterRowComparison = ConditionOperator.Contains;
				this.grdResult.RootTable.Columns[colName].AggregateFunction = AggregateFunction.None;
			}
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x000B0818 File Offset: 0x000AEA18
		private void grdResult_FormattingRow(object sender, RowLoadEventArgs e)
		{
			if (e.Row.RowType == RowType.TotalRow)
			{
				e.Row.Cells["dia_chi"].Value = "Tổng Số Xét Nghiệm:";
				e.Row.Cells["ten_benhnhan"].Value = "Tổng Sô BN:  " + this.dtResult.Rows.Count.ToString();
			}
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x000B089C File Offset: 0x000AEA9C
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			try
			{
				this.grdResult.RootTable.Columns.Clear();
				this.dtResult = SPs.BaocaoThongkeSoketqua(new DateTime?(this.dtpFromDate.Value.Date), new DateTime?(this.dtpToDate.Value), Utility.sDbnull(this.cboLoaiSo.SelectedValue, -1), new int?((int)Utility.Int16Dbnull(this.cboDoiTuong.SelectedValue)), new int?((int)Utility.Int16Dbnull(this.chkTinhTrang.Checked))).GetDataSet().Tables[0];
				if (this.dtResult.Rows.Count <= 0 | this.dtResult.Columns.Count <= 1)
				{
					Utility.ShowMsg("Không tìm thấy kết quả !");
					this.cmdExportToExcel.Enabled = false;
				}
				else
				{
					this.cmdExportToExcel.Enabled = true;
					for (int i = 0; i < this.dtResult.Columns.Count; i++)
					{
						GridEXColumn gridEXColumn = new GridEXColumn(this.dtResult.Columns[i].ColumnName);
						this.grdResult.RootTable.Columns.Add(gridEXColumn);
						this.grdResult.RootTable.Columns[gridEXColumn.Key].AggregateFunction = AggregateFunction.ValueCount;
					}
					this.grdResult.RootTable.Columns["id_benhnhan"].Visible = false;
					this.grdResult.RootTable.Columns["ma_luotkham"].Visible = false;
					this.grdResult.RootTable.Columns["ten_doituong_kcb"].Visible = false;
					this.grdResult.RootTable.Columns["ngay_ketqua"].Visible = false;
					this.SetPropertiesCol("ten_benhnhan", "Tên BN");
					this.SetPropertiesCol("nam_sinh", "Năm sinh");
					this.SetPropertiesCol("gioi_tinh", "Giới tính");
					this.SetPropertiesCol("dia_chi", "Địa chỉ");
					this.SetPropertiesCol("mathe_bhyt", "Mã BHYT");
					this.SetPropertiesCol("ma_kcbbd", "Nơi ĐKKCB");
					this.SetPropertiesCol("so_benh_an", "Số bệnh án");
					this.SetPropertiesCol("ten_doituong_kcb", "Đối tượng");
					this.SetPropertiesCol("chan_doan", "Chẩn đoán");
					this.SetPropertiesCol("ngay_ketqua", "Ngày kết quả");
					this.SetPropertiesCol("ten_khoaphong", "Phòng chỉ định");
					this.SetPropertiesCol("ten_nhanvien", "Bác sỹ chỉ định");
					this.grdResult.DataSource = this.dtResult;
					this.grdResult.RootTable.Groups.Add("ngay_ketqua");
					this.grdResult.RootTable.Groups.Add("ten_doituong_kcb");
					this.grdResult.AutoSizeColumns();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x000B0C04 File Offset: 0x000AEE04
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			ExcelUtlity.ExportGridEx(this.grdResult);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x000B0C13 File Offset: 0x000AEE13
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Dispose();
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x000B0C20 File Offset: 0x000AEE20
		private void dtpFromDate_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpFromDate.Value > this.dtpToDate.Value)
			{
				this.dtpToDate.Value = this.dtpFromDate.Value;
			}
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x000B0C6C File Offset: 0x000AEE6C
		private void frm_baocao_soketquacls_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F3)
			{
				this.cmdSearch.PerformClick();
			}
			if (e.KeyCode == Keys.F4 && this.cmdExportToExcel.Enabled)
			{
				this.cmdExportToExcel.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x000B0CE0 File Offset: 0x000AEEE0
		private void cmdNhapketqua_Click(object sender, EventArgs e)
		{
			frm_NhapKetQua frm_NhapKetQua = new frm_NhapKetQua();
			frm_NhapKetQua.ShowDialog();
		}

		// Token: 0x0400090E RID: 2318
		private DataTable dtResult;
	}
}
