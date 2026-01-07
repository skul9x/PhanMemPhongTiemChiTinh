using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000054 RID: 84
	public partial class GridOptions : BaseForm
	{
		// Token: 0x06000316 RID: 790 RVA: 0x0001AC78 File Offset: 0x00018E78
		public GridOptions(ArrayList AllCols, ArrayList InvisibleCols)
		{
			this.InitializeComponent();
			this.AllCols = AllCols;
			this.InvisibleCols = InvisibleCols;
			base.KeyDown += this.GridOptions_KeyDown;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0001AD30 File Offset: 0x00018F30
		private void GridOptions_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0001AD70 File Offset: 0x00018F70
		private void LoadColumns()
		{
			this.DT.Columns.Add(new DataColumn("CHON"));
			this.DT.Columns.Add(new DataColumn("Header"));
			this.DT.Columns.Add(new DataColumn("ColName"));
			this.DT.Columns.Add(new DataColumn("Align"));
			this.DT.AcceptChanges();
			if (this.AllCols != null)
			{
				for (int i = 0; i <= this.AllCols.Count - 1; i++)
				{
					string[] array = this.AllCols[i].ToString().Split(new char[]
					{
						':'
					});
					DataRow dataRow = this.DT.NewRow();
					dataRow["Header"] = array[0];
					dataRow["ColName"] = array[1];
					dataRow["Align"] = this.TranslateAlign(Convert.ToInt16(array[3]));
					if (this.InvisibleCols.Contains(this.AllCols[i]))
					{
						dataRow["CHON"] = 0;
					}
					else
					{
						dataRow["CHON"] = 1;
					}
					this.DT.Rows.Add(dataRow);
					this.DT.AcceptChanges();
					this.DT.DefaultView.AllowNew = false;
					this.grdList.AutoGenerateColumns = false;
					this.grdList.DataSource = this.DT.DefaultView;
				}
			}
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0001AF38 File Offset: 0x00019138
		private string TranslateAlign(short Align)
		{
			return this.ArrAlign[(int)Align].ToString();
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0001AF5B File Offset: 0x0001915B
		private void Form1_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0001AF5E File Offset: 0x0001915E
		private void cmdCancel_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0001AF68 File Offset: 0x00019168
		private void chkAll_CheckedChanged(object sender, EventArgs e)
		{
			foreach (object obj in this.DT.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["CHON"] = (this.chkAll.Checked ? 1 : 0);
			}
			this.DT.AcceptChanges();
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0001AFFC File Offset: 0x000191FC
		private void chkReverse_CheckedChanged(object sender, EventArgs e)
		{
			foreach (object obj in this.DT.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["CHON"] = ((Convert.ToInt32(dataRow["CHON"]) == 1) ? 0 : 1);
			}
			this.DT.AcceptChanges();
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0001B098 File Offset: 0x00019298
		private void optNo_CheckedChanged(object sender, EventArgs e)
		{
			this.Codan = 0;
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0001B0A2 File Offset: 0x000192A2
		private void optEqual_CheckedChanged(object sender, EventArgs e)
		{
			this.Codan = 1;
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0001B0AC File Offset: 0x000192AC
		private void optLast_CheckedChanged(object sender, EventArgs e)
		{
			this.Codan = 2;
		}

		// Token: 0x06000321 RID: 801 RVA: 0x0001B0B8 File Offset: 0x000192B8
		private void cmdOK_Click(object sender, EventArgs e)
		{
			this.Alignment = this.cboAlign.SelectedIndex;
			this.InvisibleCols.Clear();
			foreach (object obj in this.DT.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (Convert.ToInt32(dataRow["CHON"]) == 0)
				{
					this.InvisibleCols.Add(dataRow["Header"].ToString() + ":" + dataRow["ColName"].ToString());
				}
			}
			this._Cancel = false;
			base.Close();
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0001B198 File Offset: 0x00019398
		private void cmdApply_Click(object sender, EventArgs e)
		{
			this.Alignment = this.cboAlign.SelectedIndex;
			foreach (object obj in this.DT.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["Align"] = this.ArrAlign[this.Alignment].ToString();
			}
			this.DT.AcceptChanges();
			this.grdList.BeginEdit(true);
			this.grdList.RowsDefaultCellStyle.Alignment = this.TranslateFromIntToAlignment(this.cboAlign.SelectedIndex);
			this.grdList.EndEdit();
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0001B278 File Offset: 0x00019478
		private DataGridViewContentAlignment TranslateFromIntToAlignment(int Alignment)
		{
			DataGridViewContentAlignment result;
			switch (Alignment)
			{
			case 0:
				result = DataGridViewContentAlignment.NotSet;
				break;
			case 1:
				result = DataGridViewContentAlignment.MiddleLeft;
				break;
			case 2:
				result = DataGridViewContentAlignment.MiddleCenter;
				break;
			case 3:
				result = DataGridViewContentAlignment.MiddleRight;
				break;
			default:
				result = DataGridViewContentAlignment.MiddleLeft;
				break;
			}
			return result;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0001B2BC File Offset: 0x000194BC
		private void GridOptions_Load(object sender, EventArgs e)
		{
			this.cboAlign.SelectedIndex = this.Alignment;
			if (this.Codan == 0)
			{
				this.optNo.Checked = true;
			}
			if (this.Codan == 1)
			{
				this.optEqual.Checked = true;
			}
			if (this.Codan == 2)
			{
				this.optLast.Checked = true;
			}
			this.LoadColumns();
			this.cmdApply.PerformClick();
		}

		// Token: 0x040001D8 RID: 472
		public ArrayList InvisibleCols = new ArrayList();

		// Token: 0x040001D9 RID: 473
		public ArrayList AllCols = new ArrayList();

		// Token: 0x040001DA RID: 474
		public bool _Cancel = true;

		// Token: 0x040001DB RID: 475
		public short Codan = 0;

		// Token: 0x040001DC RID: 476
		public int Alignment = 0;

		// Token: 0x040001DD RID: 477
		private DataTable DT = new DataTable();

		// Token: 0x040001DE RID: 478
		public ArrayList ArrAlign = new ArrayList
		{
			"Mặc định",
			"Trái",
			"Giữa",
			"Phải"
		};
	}
}
