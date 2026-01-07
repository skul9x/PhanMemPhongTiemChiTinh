using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;

namespace CheckHoSoThongTuyen
{
	// Token: 0x02000004 RID: 4
	public partial class FrmListError : Form
	{
		// Token: 0x0600000A RID: 10 RVA: 0x00002EBE File Offset: 0x000010BE
		public FrmListError()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002ED8 File Offset: 0x000010D8
		private void FrmListError_Load(object sender, EventArgs e)
		{
			this.grdList.DataSource = this.dtError;
			if (!this.grdList.GetRows().Any<GridEXRow>())
			{
				this.lblMessga.Text = "Không có lỗi trong danh sách!";
			}
			else
			{
				this.lblMessga.Text = string.Format("Có {0} lỗi trong danh sách!", this.grdList.GetDataRows().Count<GridEXRow>());
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002F50 File Offset: 0x00001150
		private void cmdTimKiem_Click(object sender, EventArgs e)
		{
			string name_excel = "DanhSachLoi";
			if (this.grdList.RowCount <= 0)
			{
				MessageBox.Show("Không có lỗi!", "Thông Báo");
				this.grdList.Focus();
			}
			else
			{
				this.saveFileDialog1.Filter = "Excel File(*.xls)|*.xls";
				this.saveFileDialog1.FileName = string.Format("{0}.xls", name_excel);
				if (this.saveFileDialog1.ShowDialog() == DialogResult.OK)
				{
					string sPath = this.saveFileDialog1.FileName;
					FileStream fs = new FileStream(sPath, FileMode.Create);
					fs.CanWrite.CompareTo(true);
					fs.CanRead.CompareTo(true);
					this.gridEXExporter1.Export(fs);
					fs.Dispose();
				}
				this.saveFileDialog1.Dispose();
				this.saveFileDialog1.Reset();
			}
		}

		// Token: 0x04000004 RID: 4
		public DataTable dtError;
	}
}
