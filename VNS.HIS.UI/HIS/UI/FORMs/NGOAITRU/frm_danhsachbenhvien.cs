using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000CE RID: 206
	public partial class frm_danhsachbenhvien : Form
	{
		// Token: 0x060012B2 RID: 4786 RVA: 0x0024D520 File Offset: 0x0024B720
		public frm_danhsachbenhvien()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.DialogResult = DialogResult.Cancel;
			base.KeyDown += this.frm_danhsachbenhvien_KeyDown;
			this.grd_List.KeyDown += this.grd_List_KeyDown;
			this.grd_List.MouseDoubleClick += this.grd_List_MouseDoubleClick;
			base.Load += this.frm_danhsachbenhvien_Load;
		}

		// Token: 0x060012B3 RID: 4787 RVA: 0x0024D5C2 File Offset: 0x0024B7C2
		private void grd_List_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.grd_List_KeyDown(this.grd_List, new KeyEventArgs(Keys.Return));
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x0024D5DC File Offset: 0x0024B7DC
		private void frm_danhsachbenhvien_Load(object sender, EventArgs e)
		{
			try
			{
				DataTable dataSource = SPs.DmucLaydanhsachbenhvien("NULL", "NULL").GetDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grd_List, dataSource, true, true, "1=1", DmucBenhvien.Columns.SttHthi);
				Utility.focusCell(this.grd_List, DmucBenhvien.Columns.TenBenhvien);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x0024D65C File Offset: 0x0024B85C
		private void grd_List_KeyDown(object sender, KeyEventArgs e)
		{
			if (Utility.isValidGrid(this.grd_List))
			{
				try
				{
					if (e.KeyCode == Keys.Return)
					{
						this.idBenhvien = Utility.Int32Dbnull(this.grd_List.GetValue(DmucBenhvien.Columns.IdBenhvien), -1);
						this.mabenhvien = Utility.sDbnull(this.grd_List.GetValue(DmucBenhvien.Columns.MaBenhvien), "-1");
						base.DialogResult = DialogResult.OK;
						this.mv_blnCancel = false;
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x0024D6F8 File Offset: 0x0024B8F8
		private void frm_danhsachbenhvien_KeyDown(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x04001F7C RID: 8060
		public string mabenhvien = "";

		// Token: 0x04001F7D RID: 8061
		public int idBenhvien = -1;

		// Token: 0x04001F7E RID: 8062
		public bool mv_blnCancel = true;
	}
}
