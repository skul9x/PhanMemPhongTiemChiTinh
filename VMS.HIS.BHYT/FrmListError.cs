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

namespace VMS.HIS.BHYT
{
	// Token: 0x02000002 RID: 2
	public partial class FrmListError : Form
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public FrmListError()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000206C File Offset: 0x0000026C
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

		// Token: 0x06000003 RID: 3 RVA: 0x000020E4 File Offset: 0x000002E4
		private void cmdTimKiem_Click(object sender, EventArgs e)
		{
			string arg = "DanhSachLoi";
			if (this.grdList.RowCount <= 0)
			{
				MessageBox.Show("Không có lỗi!", "Thông Báo");
				this.grdList.Focus();
			}
			else
			{
				this.saveFileDialog1.Filter = "Excel File(*.xls)|*.xls";
				this.saveFileDialog1.FileName = string.Format("{0}.xls", arg);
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

		// Token: 0x04000001 RID: 1
		public DataTable dtError;
	}
}
