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
	// Token: 0x0200002C RID: 44
	public partial class frm_baocao_tranhacungcap : Form
	{
		// Token: 0x060002E1 RID: 737 RVA: 0x0005A990 File Offset: 0x00058B90
		public frm_baocao_tranhacungcap(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
			this.InitEvents();
			this.dtNgayIn.Value = (this.dtFromDate.Value = (this.dtToDate.Value = globalVariables.SysDate));
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0005AA03 File Offset: 0x00058C03
		private void InitEvents()
		{
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0005AA06 File Offset: 0x00058C06
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0005AA10 File Offset: 0x00058C10
		private void frm_baocao_tranhacungcap_Load(object sender, EventArgs e)
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.baocaO_TIEUDE1.Init("thuoc_baocaotrathuocnhacungcap");
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vt_baocaotravtnhacungcap");
			}
			this.txtLydohuy.Init();
			this.txtNhacungcap.Init();
			DataBinding.BindData(this.cboKho, (this.KIEU_THUOC_VT == "THUOC") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA() : CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_TATCA(), TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho);
			this.AutocompleteThuoc();
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0005AAB4 File Offset: 0x00058CB4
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

		// Token: 0x060002E6 RID: 742 RVA: 0x0005AB40 File Offset: 0x00058D40
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtFromDate.Enabled = (this.dtToDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0005AB74 File Offset: 0x00058D74
		private void cmdBaoCao_Click(object sender, EventArgs e)
		{
			try
			{
				int value = this.Trangthai();
				int kieungaytimkiem = this.chkKieungaytimkiem.Checked ? 1 : 0;
				DataTable dataTable = BAOCAO_THUOC.ThuocBaocaoTinhhinhnhapkhothuoc(this.chkByDate.Checked ? this.dtFromDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", new int?(value), new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue)), Utility.Int32Dbnull(this.txtthuoc.MyID, -1), 8, kieungaytimkiem, Utility.DoTrim(this.txtLydohuy.Text), this.txtNhacungcap.myCode, this.KIEU_THUOC_VT);
				THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_baocaotrathuocnhacungcap.xml");
				Utility.SetDataSourceForDataGridEx(this.grdList, dataTable, true, true, "1=1", "");
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					string fromDateToDate = Utility.FromToDateTime(this.dtFromDate.Text, this.dtToDate.Text);
					thuoc_baocao.Baocaotrathuocnhacungcap(dataTable, (this.KIEU_THUOC_VT == "THUOC") ? "thuoc_baocaotrathuocnhacungcap" : "vt_baocaotravtnhacungcap", this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0005AD20 File Offset: 0x00058F20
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

		// Token: 0x060002E9 RID: 745 RVA: 0x0005AD74 File Offset: 0x00058F74
		private void frm_baocao_tranhacungcap_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x060002EA RID: 746 RVA: 0x0005ADBC File Offset: 0x00058FBC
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

		// Token: 0x040004F4 RID: 1268
		private string KIEU_THUOC_VT = "THUOC";
	}
}
