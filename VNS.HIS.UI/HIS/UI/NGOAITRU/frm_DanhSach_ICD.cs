using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000F0 RID: 240
	public partial class frm_DanhSach_ICD : Form
	{
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600173A RID: 5946 RVA: 0x002DB69C File Offset: 0x002D989C
		// (set) Token: 0x0600173B RID: 5947 RVA: 0x002DB6B3 File Offset: 0x002D98B3
		public string mabenh { get; set; }

		// Token: 0x0600173C RID: 5948 RVA: 0x002DB6BC File Offset: 0x002D98BC
		public frm_DanhSach_ICD(int CP)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.CP = CP;
			this.grd_List.RootTable.Columns["colCHON"].Visible = (this.CP == 1);
			this.grd_List.KeyDown += this.grd_List_KeyDown;
			this.grd_List.KeyPress += this.grd_List_KeyPress;
			base.Load += this.frm_DanhSach_ICD_Load;
			base.KeyDown += this.frm_DanhSach_ICD_KeyDown;
		}

		// Token: 0x0600173D RID: 5949 RVA: 0x002DB790 File Offset: 0x002D9990
		private void grd_List_KeyDown(object sender, KeyEventArgs e)
		{
			if (this.CP == 1 && e.KeyCode == Keys.Space && this.grd_List.CurrentColumn != null && Utility.sDbnull(this.grd_List.CurrentColumn.Key, "") != "colCHON")
			{
				this.grd_List.CurrentRow.IsChecked = !this.grd_List.CurrentRow.IsChecked;
			}
		}

		// Token: 0x0600173E RID: 5950 RVA: 0x002DB8C8 File Offset: 0x002D9AC8
		private void frm_DanhSach_ICD_Load(object sender, EventArgs e)
		{
			this.grd_List.DataSource = this.dt_ICD;
			if (!string.IsNullOrEmpty(this.mabenh))
			{
				IEnumerable<string> source = from benh in this.grd_List.GetDataRows()
				where Utility.sDbnull(benh.Cells["FirstChar"].Value).Contains(this.mabenh) || Utility.sDbnull(benh.Cells["FirstChar"].Value).EndsWith(this.mabenh) || Utility.sDbnull(benh.Cells["FirstChar"].Value).StartsWith(this.mabenh)
				select Utility.sDbnull(benh.Cells[DmucBenh.Columns.MaBenh].Value);
				if (source.Any<string>())
				{
					Utility.GotoNewRowJanus(this.grd_List, DmucBenh.Columns.MaBenh, source.FirstOrDefault<string>());
				}
			}
		}

		// Token: 0x0600173F RID: 5951 RVA: 0x002DB96C File Offset: 0x002D9B6C
		private void frm_DanhSach_ICD_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this.grd_List.RowCount > 0)
			{
				this.lstSelectedRows = this.grd_List.GetCheckedRows().ToList<GridEXRow>();
				if (this.lstSelectedRows.Count <= 0)
				{
					this.lstSelectedRows.Add(this.grd_List.CurrentRow);
				}
				this.has_Cancel = false;
				base.Close();
			}
			else if (e.KeyCode == Keys.Escape)
			{
				this.has_Cancel = true;
				base.Close();
			}
		}

		// Token: 0x06001740 RID: 5952 RVA: 0x002DBA0F File Offset: 0x002D9C0F
		private void grd_List_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		// Token: 0x04002715 RID: 10005
		public int IcdCHINHorPHU = -1;

		// Token: 0x04002716 RID: 10006
		public DataTable dt_ICD;

		// Token: 0x04002717 RID: 10007
		public int CP = 0;

		// Token: 0x04002718 RID: 10008
		public List<GridEXRow> lstSelectedRows = new List<GridEXRow>();

		// Token: 0x04002719 RID: 10009
		public bool has_Cancel = true;
	}
}
