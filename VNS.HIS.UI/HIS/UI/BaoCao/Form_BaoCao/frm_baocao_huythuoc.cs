using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.Baocao;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x0200002E RID: 46
	public partial class frm_baocao_huythuoc : Form
	{
		// Token: 0x060002FA RID: 762 RVA: 0x0005E528 File Offset: 0x0005C728
		public frm_baocao_huythuoc(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
			this.InitEvents();
			this.dtNgayIn.Value = (this.dtFromDate.Value = (this.dtToDate.Value = globalVariables.SysDate));
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0005E59B File Offset: 0x0005C79B
		private void InitEvents()
		{
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0005E59E File Offset: 0x0005C79E
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0005E5A8 File Offset: 0x0005C7A8
		private void frm_baocao_huythuoc_Load(object sender, EventArgs e)
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.baocaO_TIEUDE1.Init("thuoc_baocao_huythuoc");
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vt_baocao_huyvt");
			}
			this.txtLydohuy.Init();
			DataBinding.BindData(this.cboKho, (this.KIEU_THUOC_VT == "THUOC") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA() : CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_TATCA(), TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho);
			this.AutocompleteThuoc();
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0005E63C File Offset: 0x0005C83C
		private void AutocompleteThuoc()
		{
			try
			{
				DataTable dataTable = SPs.ThuocLayDanhmucThuocTheokho(new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue, -1))).GetDataSet().Tables[0];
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

		// Token: 0x060002FF RID: 767 RVA: 0x0005E6C8 File Offset: 0x0005C8C8
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtFromDate.Enabled = (this.dtToDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0005E6FC File Offset: 0x0005C8FC
		private void cmdBaoCao_Click(object sender, EventArgs e)
		{
			try
			{
				int value = this.Trangthai();
				int kieungaytimkiem = this.chkKieungaytimkiem.Checked ? 1 : 0;
				DataTable dataTable = BAOCAO_THUOC.ThuocBaocaoTinhhinhnhapkhothuoc(this.chkByDate.Checked ? this.dtFromDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", new int?(value), new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue)), Utility.Int32Dbnull(this.txtthuoc.MyID, -1), 7, kieungaytimkiem, Utility.DoTrim(this.txtLydohuy.Text), "-1", this.KIEU_THUOC_VT);
				THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_baocaochitiet_nhapkho.xml");
				Utility.SetDataSourceForDataGridEx(this.grdList, dataTable, true, true, "1=1", "");
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					string fromDateToDate = Utility.FromToDateTime(this.dtFromDate.Text, this.dtToDate.Text);
					thuoc_baocao.BaocaohuythuocChitiet(dataTable, (this.KIEU_THUOC_VT == "THUOC") ? "thuoc_baocao_huythuoc" : "vt_baocao_huyvt", this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0005E8A4 File Offset: 0x0005CAA4
		private int Trangthai()
		{
			int result = -1;
			if (this.optTatCa.Checked)
			{
				result = -1;
			}
			if (this.optDaXacnhan.Checked)
			{
				result = 1;
			}
			if (this.optChuaXacnhan.Checked)
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0005E8F8 File Offset: 0x0005CAF8
		private void frm_baocao_huythuoc_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdBaoCao.PerformClick();
			}
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0005E940 File Offset: 0x0005CB40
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
					this.saveFileDialog1.FileName = string.Format("{0}.xls", this.baocaO_TIEUDE1.TIEUDE);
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

		// Token: 0x04000532 RID: 1330
		private string KIEU_THUOC_VT = "THUOC";
	}
}
