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
	// Token: 0x0200002F RID: 47
	public partial class frm_baocao_nhapkho_chitiet : Form
	{
		// Token: 0x06000306 RID: 774 RVA: 0x00060144 File Offset: 0x0005E344
		public frm_baocao_nhapkho_chitiet(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
			this.txtKho.TextChanged += this.txtKho_TextChanged;
			this.dtNgayIn.Value = (this.dtFromDate.Value = (this.dtToDate.Value = globalVariables.SysDate));
		}

		// Token: 0x06000307 RID: 775 RVA: 0x000601C8 File Offset: 0x0005E3C8
		private void txtKho_TextChanged(object sender, EventArgs e)
		{
			this.AutocompleteThuoc();
		}

		// Token: 0x06000308 RID: 776 RVA: 0x000601D2 File Offset: 0x0005E3D2
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000309 RID: 777 RVA: 0x000601DC File Offset: 0x0005E3DC
		private void frm_baocao_nhapkho_chitiet_Load(object sender, EventArgs e)
		{
			this.baocaO_TIEUDE1.Init("thuoc_baocaochitiet_nhapkho");
			this.txtKho.Init((this.KIEU_THUOC_VT == "THUOC") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN(), new List<string>
			{
				TDmucKho.Columns.IdKho,
				TDmucKho.Columns.MaKho,
				TDmucKho.Columns.TenKho
			});
			this.AutocompleteThuoc();
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00060258 File Offset: 0x0005E458
		private void AutocompleteThuoc()
		{
			try
			{
				DataTable dataTable = SPs.ThuocLayDanhmucThuocTheokho(new int?(Utility.Int32Dbnull(this.txtKho.MyID, -1))).GetDataSet().Tables[0];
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

		// Token: 0x0600030B RID: 779 RVA: 0x000602E4 File Offset: 0x0005E4E4
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtFromDate.Enabled = (this.dtToDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00060318 File Offset: 0x0005E518
		private void cmdBaoCao_Click(object sender, EventArgs e)
		{
			try
			{
				int value = this.Trangthai();
				int kieungaytimkiem = this.chkKieungaytimkiem.Checked ? 1 : 0;
				DataTable dataTable = BAOCAO_THUOC.ThuocBaocaoTinhhinhnhapkhothuoc(this.chkByDate.Checked ? this.dtFromDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", new int?(value), new int?(Utility.Int32Dbnull(this.txtKho.MyID)), Utility.Int32Dbnull(this.txtthuoc.MyID, -1), 1, kieungaytimkiem, "", this.txtNhacungcap.myCode, this.KIEU_THUOC_VT);
				THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_baocaochitiet_nhapkho.xml");
				Utility.SetDataSourceForDataGridEx(this.grdList, dataTable, true, true, "1=1", "");
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					string fromDateToDate = Utility.FromToDateTime(this.dtFromDate.Text, this.dtToDate.Text);
					thuoc_baocao.BaocaoNhapkhoChitiet(dataTable, (this.KIEU_THUOC_VT == "THUOC") ? "thuoc_baocaochitiet_nhapkho" : "vt_baocaochitiet_nhapkho", this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600030D RID: 781 RVA: 0x000604BC File Offset: 0x0005E6BC
		private int Trangthai()
		{
			int result = -1;
			if (this.rdoTatCa.Checked)
			{
				result = -1;
			}
			if (this.rdoDaXacNhan.Checked)
			{
				result = 1;
			}
			if (this.rdoChuaXacNhan.Checked)
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00060510 File Offset: 0x0005E710
		private void frm_baocao_nhapkho_chitiet_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x0600030F RID: 783 RVA: 0x00060558 File Offset: 0x0005E758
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

		// Token: 0x04000550 RID: 1360
		private string KIEU_THUOC_VT = "THUOC";
	}
}
