using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CommonLibrary
{
	// Token: 0x02000006 RID: 6
	public partial class GridOptions : Form
	{
		// Token: 0x06000045 RID: 69 RVA: 0x000072A8 File Offset: 0x000054A8
		public GridOptions(ArrayList AllCols, ArrayList InvisibleCols)
		{
			this.InitializeComponent();
			this.AllCols = AllCols;
			this.InvisibleCols = InvisibleCols;
			base.KeyDown += this.GridOptions_KeyDown;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00007360 File Offset: 0x00005560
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

		// Token: 0x06000047 RID: 71 RVA: 0x000073A0 File Offset: 0x000055A0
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

		// Token: 0x06000048 RID: 72 RVA: 0x00007568 File Offset: 0x00005768
		private string TranslateAlign(short Align)
		{
			return this.ArrAlign[(int)Align].ToString();
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000758B File Offset: 0x0000578B
		private void Form1_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x0600004A RID: 74 RVA: 0x0000758E File Offset: 0x0000578E
		private void cmdOK_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00007591 File Offset: 0x00005791
		private void cmdCancel_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600004C RID: 76 RVA: 0x0000759C File Offset: 0x0000579C
		private void chkAll_CheckedChanged(object sender, EventArgs e)
		{
			foreach (object obj in this.DT.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["CHON"] = (this.chkAll.Checked ? 1 : 0);
			}
			this.DT.AcceptChanges();
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00007630 File Offset: 0x00005830
		private void chkReverse_CheckedChanged(object sender, EventArgs e)
		{
			foreach (object obj in this.DT.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["CHON"] = ((Convert.ToInt32(dataRow["CHON"]) == 1) ? 0 : 1);
			}
			this.DT.AcceptChanges();
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000076C8 File Offset: 0x000058C8
		private void optNo_CheckedChanged(object sender, EventArgs e)
		{
			this.Codan = 0;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000076D2 File Offset: 0x000058D2
		private void optEqual_CheckedChanged(object sender, EventArgs e)
		{
			this.Codan = 1;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000076DC File Offset: 0x000058DC
		private void optLast_CheckedChanged(object sender, EventArgs e)
		{
			this.Codan = 2;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000076E8 File Offset: 0x000058E8
		private void cmdOK_Click_1(object sender, EventArgs e)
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

		// Token: 0x06000052 RID: 82 RVA: 0x000077C8 File Offset: 0x000059C8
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

		// Token: 0x06000053 RID: 83 RVA: 0x000078A8 File Offset: 0x00005AA8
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

		// Token: 0x06000054 RID: 84 RVA: 0x000078EC File Offset: 0x00005AEC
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

		// Token: 0x06000055 RID: 85 RVA: 0x00007976 File Offset: 0x00005B76
		private void cmdCancel_Click_1(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x04000061 RID: 97
		public ArrayList InvisibleCols = new ArrayList();

		// Token: 0x04000062 RID: 98
		public ArrayList AllCols = new ArrayList();

		// Token: 0x04000063 RID: 99
		public bool _Cancel = true;

		// Token: 0x04000064 RID: 100
		public short Codan = 0;

		// Token: 0x04000065 RID: 101
		public int Alignment = 0;

		// Token: 0x04000066 RID: 102
		private DataTable DT = new DataTable();

		// Token: 0x04000067 RID: 103
		public ArrayList ArrAlign = new ArrayList
		{
			"Mặc định",
			"Trái",
			"Giữa",
			"Phải"
		};
	}
}
