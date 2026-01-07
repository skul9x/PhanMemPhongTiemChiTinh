using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GridViewUtils
{
	// Token: 0x02000008 RID: 8
	public partial class GridviewOption : Form
	{
		// Token: 0x0600005B RID: 91 RVA: 0x0000844C File Offset: 0x0000664C
		public GridviewOption(ArrayList AllCols, ArrayList InvisibleCols)
		{
			this.InitializeComponent();
			this.AllCols = AllCols;
			this.InvisibleCols = InvisibleCols;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000849C File Offset: 0x0000669C
		private void LoadColumns()
		{
			if (this.AllCols != null)
			{
				for (int i = 0; i <= this.AllCols.Count - 1; i++)
				{
					if (this.InvisibleCols.Contains(this.AllCols[i]))
					{
						this.chkColList.Items.Add(this.AllCols[i], true);
					}
					else
					{
						this.chkColList.Items.Add(this.AllCols[i], false);
					}
				}
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00008539 File Offset: 0x00006739
		private void Form1_Load(object sender, EventArgs e)
		{
			this.LoadColumns();
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00008544 File Offset: 0x00006744
		private void cmdOK_Click(object sender, EventArgs e)
		{
			this.InvisibleCols.Clear();
			foreach (object obj in this.chkColList.CheckedItems)
			{
				this.InvisibleCols.Add(obj.ToString());
			}
			this._Cancel = false;
			base.Close();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000085D0 File Offset: 0x000067D0
		private void cmdCancel_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000085DA File Offset: 0x000067DA
		private void groupBox1_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000085DD File Offset: 0x000067DD
		private void label1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000085E0 File Offset: 0x000067E0
		private void chkCheckAll_CheckedChanged(object sender, EventArgs e)
		{
			for (int i = 0; i <= this.chkColList.Items.Count - 1; i++)
			{
				this.chkColList.SetItemChecked(i, this.chkCheckAll.Checked);
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000862C File Offset: 0x0000682C
		private void chkReverse_CheckedChanged(object sender, EventArgs e)
		{
			for (int i = 0; i <= this.chkColList.Items.Count - 1; i++)
			{
				if (this.chkColList.GetItemChecked(i))
				{
					this.chkColList.SetItemChecked(i, false);
				}
				else
				{
					this.chkColList.SetItemChecked(i, true);
				}
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00008691 File Offset: 0x00006891
		private void groupBox2_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x04000069 RID: 105
		public ArrayList InvisibleCols = new ArrayList();

		// Token: 0x0400006A RID: 106
		public ArrayList AllCols = new ArrayList();

		// Token: 0x0400006B RID: 107
		public bool _Cancel = true;
	}
}
