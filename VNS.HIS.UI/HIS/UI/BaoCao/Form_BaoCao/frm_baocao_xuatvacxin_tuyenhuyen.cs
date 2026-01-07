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
	// Token: 0x02000024 RID: 36
	public partial class frm_baocao_xuatvacxin_tuyenhuyen : Form
	{
		// Token: 0x0600021D RID: 541 RVA: 0x000424B4 File Offset: 0x000406B4
		public frm_baocao_xuatvacxin_tuyenhuyen(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
			this.txtKho.TextChanged += this.txtKho_TextChanged;
			this.dtNgayIn.Value = (this.dtFromDate.Value = (this.dtToDate.Value = globalVariables.SysDate));
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00042538 File Offset: 0x00040738
		private void txtKho_TextChanged(object sender, EventArgs e)
		{
			this.AutocompleteThuoc();
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00042542 File Offset: 0x00040742
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0004254C File Offset: 0x0004074C
		private void frm_baocao_xuatvacxin_tuyenhuyen_Load(object sender, EventArgs e)
		{
			this.baocaO_TIEUDE1.Init("thuoc_baocao_xuatvacxin_tuyenhuyen");
			this.txtKho.Init((this.KIEU_THUOC_VT == "THUOC") ? CommonLoadDuoc.LAYTHONGTIN_KHOAO_THUOC() : CommonLoadDuoc.LAYTHONGTIN_KHOAO_VT(), new List<string>
			{
				TDmucKho.Columns.IdKho,
				TDmucKho.Columns.MaKho,
				TDmucKho.Columns.TenKho
			});
			this.AutocompleteThuoc();
		}

		// Token: 0x06000221 RID: 545 RVA: 0x000425C8 File Offset: 0x000407C8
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

		// Token: 0x06000222 RID: 546 RVA: 0x00042654 File Offset: 0x00040854
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtFromDate.Enabled = (this.dtToDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00042688 File Offset: 0x00040888
		private void cmdBaoCao_Click(object sender, EventArgs e)
		{
			try
			{
				int value = this.Trangthai();
				int kieungaytimkiem = this.chkKieungaytimkiem.Checked ? 1 : 0;
				DataTable dataTable = BAOCAO_THUOC.ThuocBaocaoTinhhinhxuatvacxintuyenhuyen(this.chkByDate.Checked ? this.dtFromDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", new int?(value), new int?(Utility.Int32Dbnull(this.txtKho.MyID)), Utility.Int32Dbnull(this.txtthuoc.MyID, -1), 14, kieungaytimkiem, this.KIEU_THUOC_VT);
				THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_baocao_xuatvacxin_tuyenhuyen.xml");
				Utility.SetDataSourceForDataGridEx(this.grdList, dataTable, true, true, "1=1", "");
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					string fromDateToDate = Utility.FromToDateTime(this.dtFromDate.Text, this.dtToDate.Text);
					thuoc_baocao.Baocaoxuatvacxintuyehuyen(dataTable, "thuoc_baocao_xuatvacxin_tuyenhuyen", this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00042818 File Offset: 0x00040A18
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

		// Token: 0x06000225 RID: 549 RVA: 0x0004286C File Offset: 0x00040A6C
		private void frm_baocao_xuatvacxin_tuyenhuyen_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06000226 RID: 550 RVA: 0x000428B4 File Offset: 0x00040AB4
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

		// Token: 0x040003B0 RID: 944
		private string KIEU_THUOC_VT = "THUOC";
	}
}
