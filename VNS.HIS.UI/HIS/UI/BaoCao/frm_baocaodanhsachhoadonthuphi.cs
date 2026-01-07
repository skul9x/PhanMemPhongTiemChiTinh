using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;
using MaskedTextBox;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.Baocao
{
	// Token: 0x0200001B RID: 27
	public partial class frm_baocaodanhsachhoadonthuphi : Form
	{
		// Token: 0x0600017D RID: 381 RVA: 0x0002C244 File Offset: 0x0002A444
		public frm_baocaodanhsachhoadonthuphi()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.Initevents();
			this.cmdExit.Click += this.cmdExit_Click;
			this.dtNgayInPhieu.Value = globalVariables.SysDate;
			this.dtToDate.Value = (this.dtNgayInPhieu.Value = (this.dtFromDate.Value = globalVariables.SysDate));
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0002C318 File Offset: 0x0002A518
		private void Initevents()
		{
			this.cmdExportToExcel.Click += this.cmdExportToExcel_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_baocaodanhsachhoadonthuphi_Load;
			base.KeyDown += this.frm_baocaodanhsachhoadonthuphi_KeyDown;
			this.cboHoadon.SelectedIndexChanged += this.cboHoadon_SelectedIndexChanged;
			this.chkMaQuyen.CheckedChanged += this.chkMaQuyen_CheckedChanged;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0002C3C4 File Offset: 0x0002A5C4
		private void chkMaQuyen_CheckedChanged(object sender, EventArgs e)
		{
			this.pnlQuyen.Enabled = this.chkMaQuyen.Checked;
			if (this.chkMaQuyen.Checked)
			{
				this.cboQuyen.Focus();
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0002C408 File Offset: 0x0002A608
		private void cboHoadon_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (Utility.Int32Dbnull(this.cboHoadon.SelectedValue, -1) == 0)
			{
				this.grdList.RootTable.Groups.Clear();
				this.chkMaQuyen.Enabled = false;
				this.pnlQuyen.Enabled = false;
			}
			else
			{
				this.chkMaQuyen.Enabled = true;
				this.chkMaQuyen_CheckedChanged(this.chkMaQuyen, e);
				this.grdList.RootTable.Groups.Clear();
				GridEXColumn column = this.grdList.RootTable.Columns["mau_hoadon"];
				GridEXGroup gridEXGroup = new GridEXGroup(column);
				gridEXGroup.GroupPrefix = "Mẫu hóa đơn: ";
				this.grdList.RootTable.Groups.Add(gridEXGroup);
				column = this.grdList.RootTable.Columns["ma_quyen"];
				gridEXGroup = new GridEXGroup(column);
				gridEXGroup.GroupPrefix = "Mã quyển: ";
				this.grdList.RootTable.Groups.Add(gridEXGroup);
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0002C52A File Offset: 0x0002A72A
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0002C560 File Offset: 0x0002A760
		private void frm_baocaodanhsachhoadonthuphi_Load(object sender, EventArgs e)
		{
			try
			{
				DataBinding.BindDataCombobox(this.cboQuyen, SPs.HoadonLaydanhsachquyenhoadon().GetDataSet().Tables[0], HoadonMau.Columns.MaQuyen, "ten_quyen", "Tất cả", true);
				DataBinding.BindDataCombobox(this.cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.MaDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Tất cả", true);
				DataBinding.BindDataCombobox(this.cbonhanvien, THU_VIEN_CHUNG.LaydanhsachThunganvien(), DmucNhanvien.Columns.UserName, DmucNhanvien.Columns.TenNhanvien, "Tất cả", true);
				this.m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
				DataBinding.BindDataCombobox(this.cbokhoa, this.m_dtKhoathucHien, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Tất cả", true);
				EnumerableRowCollection<DataRow> source = from khoa in this.m_dtKhoathucHien.AsEnumerable()
				where Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) == globalVariables.MA_KHOA_THIEN
				select khoa;
				if (source.Count<DataRow>() > 0)
				{
					this.cbokhoa.SelectedValue = globalVariables.MA_KHOA_THIEN;
				}
				this.m_blnhasLoaded = true;
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi load chức năng!", ex);
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0002C6A0 File Offset: 0x0002A8A0
		private bool isValidData()
		{
			Utility.SetMsg(this.lblMsg, "", false);
			bool result;
			if (this.chkByDate.Checked && !Utility.isValidDate(this.dtFromDate.Value, this.dtToDate.Value))
			{
				Utility.SetMsg(this.lblMsg, "Từ ngày phải <= đến ngày", true);
				this.dtToDate.Focus();
				result = false;
			}
			else
			{
				if (this.chkMaQuyen.Checked)
				{
					if (this.cboQuyen.SelectedValue.ToString() == "-1")
					{
						Utility.SetMsg(this.lblMsg, "Bạn phải nhập quyển hóa đơn", true);
						this.cboQuyen.Focus();
						return false;
					}
					if (Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtfromSerie.Text, -1)) < 0)
					{
						Utility.SetMsg(this.lblMsg, "Bạn phải nhập số serie từ", true);
						this.txtfromSerie.Focus();
						return false;
					}
					if (Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtToserie.Text, -1)) < 0)
					{
						Utility.SetMsg(this.lblMsg, "Bạn phải nhập số serie đến", true);
						this.txtToserie.Focus();
						return false;
					}
					if (!Utility.isValidNumber(Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtfromSerie.Text)), Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtToserie.Text))))
					{
						Utility.SetMsg(this.lblMsg, "Số serie từ phải <= Số serie đến", true);
						this.txtToserie.Focus();
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0002C878 File Offset: 0x0002AA78
		private bool isValidOneOf()
		{
			return this.cboQuyen.SelectedValue.ToString() != "-1" || Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtfromSerie.Text, -1)) > 0 || Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtToserie.Text, -1)) > 0;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0002C8F0 File Offset: 0x0002AAF0
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.isValidData())
				{
					this._reportTable = BAOCAO_NGOAITRU.BaocaoDanhsachhoadonThuphi(new DateTime?(this.chkByDate.Checked ? this.dtFromDate.Value : Convert.ToDateTime("01/01/1900")), new DateTime?(this.chkByDate.Checked ? this.dtToDate.Value : globalVariables.SysDate), new int?(this.chkLoaitimkiem.Checked ? 1 : 0), Utility.sDbnull(this.cboDoituongKCB.SelectedValue, -1), Utility.sDbnull(this.cbonhanvien.SelectedValue, -1), new int?(Utility.Int32Dbnull(this.cboNTNT.SelectedValue, -1)), new int?(Utility.Int32Dbnull(this.cboHoadon.SelectedValue, -1)), this.chkMaQuyen.Checked ? Utility.sDbnull(this.cboQuyen.SelectedValue, "-1") : "-1", new int?(Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtfromSerie.Text))), new int?(Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtToserie.Text))), Utility.sDbnull(this.cbokhoa.SelectedValue, -1));
					Utility.SetDataSourceForDataGridEx(this.grdList, this._reportTable, false, true, "1=1", "");
					GridEXColumn column = this.grdList.RootTable.Columns["tong_Tien"];
					this.tong_tien = Utility.Int32Dbnull(this.grdList.GetTotal(column, AggregateFunction.Sum));
					if (this._reportTable.Rows.Count <= 0)
					{
						Utility.ShowMsg("Không tìm thấy dữ liệu cho báo cáo", "Thông báo", MessageBoxIcon.Exclamation);
					}
					else
					{
						string pVal = globalVariables.gv_strTenNhanvien;
						if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
						{
							pVal = globalVariables.UserName;
						}
						string pVal2 = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} -TNV :{3} - Loại điều trị :{4} ", new object[]
						{
							this.dtFromDate.Text,
							this.dtToDate.Text,
							(this.cboDoituongKCB.SelectedIndex > 0) ? Utility.sDbnull(this.cboDoituongKCB.Text) : "Tất cả",
							(this.cbonhanvien.SelectedIndex > 0) ? Utility.sDbnull(this.cbonhanvien.Text) : "Tất cả",
							(this.cboNTNT.SelectedIndex > 0) ? Utility.sDbnull(this.cboNTNT.Text) : "Tất cả"
						});
						Utility.UpdateLogotoDatatable(ref this._reportTable);
						ReportDocument report = Utility.GetReport("baocao_danhsachhoadonthuphi", ref this.tieude, ref this.reportname);
						if (report != null)
						{
							frmPrintPreview frmPrintPreview = new frmPrintPreview(this.tieude, report, true, this._reportTable.Rows.Count > 0);
							report.SetDataSource(this._reportTable);
							frmPrintPreview.mv_sReportFileName = Path.GetFileName(this.reportname);
							frmPrintPreview.mv_sReportCode = "baocao_danhsachhoadonthuphi";
							Utility.SetParameterValue(report, "StaffName", pVal);
							Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
							Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
							Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
							Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
							Utility.SetParameterValue(report, "FromDateToDate", pVal2);
							Utility.SetParameterValue(report, "Hienthinhom", (Utility.Int32Dbnull(this.cboHoadon.SelectedValue, -1) == 0) ? 0 : 1);
							Utility.SetParameterValue(report, "sTitleReport", this.tieude);
							Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtNgayInPhieu.Value));
							Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
							frmPrintPreview.crptViewer.ReportSource = report;
							frmPrintPreview.ShowDialog();
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi in báo cáo", ex);
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0002CD58 File Offset: 0x0002AF58
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.grdList.RowCount <= 0)
				{
					Utility.ShowMsg("Không có dữ liệu", "Thông báo");
					this.grdList.Focus();
				}
				else
				{
					this.saveFileDialog1.Filter = "Excel File(*.xls)|*.xls";
					this.saveFileDialog1.FileName = string.Format("{0}.xls", this.tieude);
					if (this.saveFileDialog1.ShowDialog() == DialogResult.OK)
					{
						string fileName = this.saveFileDialog1.FileName;
						FileStream fileStream = new FileStream(fileName, FileMode.Create);
						fileStream.CanWrite.CompareTo(true);
						fileStream.CanRead.CompareTo(true);
						this.gridEXExporter1.Export(fileStream);
						fileStream.Dispose();
					}
					this.saveFileDialog1.Dispose();
					this.saveFileDialog1.Reset();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0002CE5C File Offset: 0x0002B05C
		private void frm_baocaodanhsachhoadonthuphi_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdPrint.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.cmdExportToExcel.PerformClick();
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0002CEC1 File Offset: 0x0002B0C1
		private void grdList_FormattingRow(object sender, RowLoadEventArgs e)
		{
		}

		// Token: 0x04000249 RID: 585
		public DataTable _reportTable = new DataTable();

		// Token: 0x0400024A RID: 586
		private bool m_blnhasLoaded = false;

		// Token: 0x0400024B RID: 587
		private string tieude = "";

		// Token: 0x0400024C RID: 588
		private string reportname = "";

		// Token: 0x0400024D RID: 589
		private decimal tong_tien = 0m;

		// Token: 0x0400024E RID: 590
		private DataTable m_dtKhoathucHien = new DataTable();

		// Token: 0x0400024F RID: 591
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();
	}
}
