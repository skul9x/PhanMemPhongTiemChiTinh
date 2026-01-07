using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GridViewUtils
{
	// Token: 0x02000055 RID: 85
	public partial class GridviewOption : Form
	{
		// Token: 0x06000327 RID: 807 RVA: 0x0001C480 File Offset: 0x0001A680
		public GridviewOption(ArrayList AllCols, ArrayList InvisibleCols)
		{
			this.InitializeComponent();
			this.AllCols = AllCols;
			this.InvisibleCols = InvisibleCols;
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0001C4D0 File Offset: 0x0001A6D0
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

		// Token: 0x06000329 RID: 809 RVA: 0x0001C56D File Offset: 0x0001A76D
		private void Form1_Load(object sender, EventArgs e)
		{
			this.LoadColumns();
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0001C578 File Offset: 0x0001A778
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

		// Token: 0x0600032B RID: 811 RVA: 0x0001C604 File Offset: 0x0001A804
		private void cmdCancel_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0001C60E File Offset: 0x0001A80E
		private void groupBox1_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0001C611 File Offset: 0x0001A811
		private void label1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0001C614 File Offset: 0x0001A814
		private void chkCheckAll_CheckedChanged(object sender, EventArgs e)
		{
			for (int i = 0; i <= this.chkColList.Items.Count - 1; i++)
			{
				this.chkColList.SetItemChecked(i, this.chkCheckAll.Checked);
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0001C660 File Offset: 0x0001A860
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

		// Token: 0x06000330 RID: 816 RVA: 0x0001C6C5 File Offset: 0x0001A8C5
		private void groupBox2_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x040001F9 RID: 505
		public ArrayList InvisibleCols = new ArrayList();

		// Token: 0x040001FA RID: 506
		public ArrayList AllCols = new ArrayList();

		// Token: 0x040001FB RID: 507
		public bool _Cancel = true;
	}
}
