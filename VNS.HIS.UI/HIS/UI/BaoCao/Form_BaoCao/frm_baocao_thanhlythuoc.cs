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
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;

namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x0200002D RID: 45
	public partial class frm_baocao_thanhlythuoc : Form
	{
		// Token: 0x060002ED RID: 749 RVA: 0x0005C85C File Offset: 0x0005AA5C
		public frm_baocao_thanhlythuoc(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
			this.InitEvents();
			this.dtNgayIn.Value = (this.dtFromDate.Value = (this.dtToDate.Value = globalVariables.SysDate));
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0005C8CF File Offset: 0x0005AACF
		private void InitEvents()
		{
			this.txtLydothanhly._OnShowData += this.txtLydothanhly__OnShowData;
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0005C8EC File Offset: 0x0005AAEC
		private void txtLydothanhly__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLydothanhly.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtLydothanhly.myCode;
				this.txtLydothanhly.Init();
				this.txtLydothanhly.SetCode(myCode);
				this.txtLydothanhly.Focus();
			}
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0005C94F File Offset: 0x0005AB4F
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0005C95C File Offset: 0x0005AB5C
		private void frm_baocao_thanhlythuoc_Load(object sender, EventArgs e)
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.baocaO_TIEUDE1.Init("thuoc_baocao_thanhly");
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vt_baocao_thanhly");
			}
			this.txtLydothanhly.Init();
			DataBinding.BindDataCombobox(this.cboKho, (this.KIEU_THUOC_VT == "THUOC") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA() : CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_TATCA(), TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "Chọn kho thanh lý", true);
			this.AutocompleteThuoc();
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0005C9F4 File Offset: 0x0005ABF4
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

		// Token: 0x060002F3 RID: 755 RVA: 0x0005CA80 File Offset: 0x0005AC80
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtFromDate.Enabled = (this.dtToDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0005CAB4 File Offset: 0x0005ACB4
		private void cmdBaoCao_Click(object sender, EventArgs e)
		{
			try
			{
				int value = this.Trangthai();
				int kieungaytimkiem = this.chkKieungaytimkiem.Checked ? 1 : 0;
				DataTable dataTable = BAOCAO_THUOC.ThuocBaocaoTinhhinhnhapkhothuoc(this.chkByDate.Checked ? this.dtFromDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", new int?(value), new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue)), Utility.Int32Dbnull(this.txtthuoc.MyID, -1), 10, kieungaytimkiem, Utility.DoTrim(this.txtLydothanhly.Text), "-1", this.KIEU_THUOC_VT);
				THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_baocaochitiet_nhapkho.xml");
				Utility.SetDataSourceForDataGridEx(this.grdList, dataTable, true, true, "1=1", "");
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					string fromDateToDate = Utility.FromToDateTime(this.dtFromDate.Text, this.dtToDate.Text);
					thuoc_baocao.BaocaoThanhlythuoc(dataTable, (this.KIEU_THUOC_VT == "THUOC") ? "thuoc_baocao_thanhly" : "vt_baocao_thanhly", this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0005CC5C File Offset: 0x0005AE5C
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

		// Token: 0x060002F6 RID: 758 RVA: 0x0005CCB0 File Offset: 0x0005AEB0
		private void frm_baocao_thanhlythuoc_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x060002F7 RID: 759 RVA: 0x0005CCF8 File Offset: 0x0005AEF8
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

		// Token: 0x04000514 RID: 1300
		private string KIEU_THUOC_VT = "THUOC";
	}
}
