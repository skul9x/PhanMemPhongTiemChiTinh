using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200008C RID: 140
	public partial class SearchOnGridView : Form
	{
		// Token: 0x06000722 RID: 1826 RVA: 0x000251B0 File Offset: 0x000233B0
		public SearchOnGridView(string SubSystem)
		{
			base.KeyPress += this.SearchOnGridView_KeyPress;
			base.KeyDown += this.SearchOnGridView_KeyDown;
			this.SubSystem = SubSystem;
			this.InitializeComponent();
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00025230 File Offset: 0x00023430
		private void SearchOnGridView_KeyDown(object sender, KeyEventArgs e)
		{
			Keys keyCode = e.KeyCode;
			if (keyCode != Keys.Return)
			{
				if (keyCode != Keys.Escape)
				{
					switch (keyCode)
					{
					case Keys.F2:
						this.chkLike.Checked = !this.chkLike.Checked;
						break;
					case Keys.F3:
						this.cmdSearch.PerformClick();
						break;
					}
				}
				else
				{
					base.Close();
				}
			}
			else
			{
				this.cmdSearch.PerformClick();
			}
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x000252A3 File Offset: 0x000234A3
		private void SearchOnGridView_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x000252A8 File Offset: 0x000234A8
		// (set) Token: 0x06000726 RID: 1830 RVA: 0x000252C0 File Offset: 0x000234C0
		public ContainerControl _Parent
		{
			get
			{
				return this.mv_FormofGrid;
			}
			set
			{
				this.mv_FormofGrid = value;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x000252CC File Offset: 0x000234CC
		// (set) Token: 0x06000728 RID: 1832 RVA: 0x000252E4 File Offset: 0x000234E4
		public DataGridView GridView
		{
			get
			{
				return this.mv_grd;
			}
			set
			{
				this.mv_grd = value;
			}
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x000252F0 File Offset: 0x000234F0
		private void LoadKeySearch()
		{
			try
			{
				this.cboValue.Items.Clear();
				for (int i = GlobalVariables.GvArrKeySearch.Count - 1; i >= 0; i += -1)
				{
					this.cboValue.Items.Add(GlobalVariables.GvArrKeySearch[i]);
				}
				if (this.cboValue.Items.Count > 0)
				{
					this.cboValue.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x0002538C File Offset: 0x0002358C
		private void CreateTable()
		{
			try
			{
				this.DT.Columns.Add(new DataColumn("ColName"));
				this.DT.Columns.Add(new DataColumn("sText"));
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x000253EC File Offset: 0x000235EC
		private void SearchNow()
		{
			try
			{
				string text = this.cboValue.Text;
				bool flag = false;
				if (this.chkFirstRowFirstCol.Checked)
				{
					this.intStart = 0;
					if (this.mv_grd.RowCount > 0)
					{
						this.CurrentCol = 0;
						this.mv_grd.CurrentCell = this.mv_grd[0, 0];
					}
				}
				if (this.chkCol.Checked)
				{
					if (!this.chkLike.Checked)
					{
						if (this.mv_grd.CurrentRow.Index == this.mv_grd.RowCount - 1 | this.intStart > this.mv_grd.RowCount - 1)
						{
							this.intStart = 0;
							this.mv_grd.CurrentCell = this.mv_grd[(string)this.cboColName.SelectedValue, 0];
						}
						for (int i = this.intStart; i <= this.mv_grd.RowCount - 1; i++)
						{
							if (this.chkCaption.Checked)
							{
								if (this.mv_grd[(string)this.cboColName.SelectedValue, i].Visible & Strings.InStr(Utility.sDbnull(this.mv_grd[(string)this.cboColName.SelectedValue, i].Value.ToString().ToUpper(), ""), text, CompareMethod.Text) > 0)
								{
									this.mv_grd.CurrentCell = this.mv_grd[(string)this.cboColName.SelectedValue, i];
									this._Row = i;
									this.intStart++;
									flag = true;
									break;
								}
							}
							else if (this.mv_grd[(string)this.cboColName.SelectedValue, i].Visible & Strings.InStr(Utility.sDbnull(this.mv_grd[(string)this.cboColName.SelectedValue, i].Value.ToString().ToUpper(), ""), text.ToUpper(), CompareMethod.Text) > 0)
							{
								this.mv_grd.CurrentCell = this.mv_grd[(string)this.cboColName.SelectedValue, i];
								this._Row = i;
								this.intStart++;
								flag = true;
								break;
							}
							this.intStart++;
						}
						if (flag)
						{
							this.StatusStrip1.Items[0].Text = "Có giá trị ở: Hàng " + (this._Row + 1).ToString() + " Cột " + this.cboColName.Text;
						}
						else
						{
							this.StatusStrip1.Items[0].Text = "Không tìm thấy giá trị bạn nhập từ vị trí sau ô hiện thời";
						}
					}
					else
					{
						if (this.mv_grd.CurrentRow.Index == this.mv_grd.RowCount - 1 | this.intStart > this.mv_grd.RowCount - 1)
						{
							this.intStart = 0;
							this.mv_grd.CurrentCell = this.mv_grd[(string)this.cboColName.SelectedValue, 0];
						}
						for (int i = this.intStart; i <= this.mv_grd.RowCount - 1; i++)
						{
							if (this.chkCaption.Checked)
							{
								if (this.mv_grd[(string)this.cboColName.SelectedValue, i].Visible & Utility.sDbnull(this.mv_grd[(string)this.cboColName.SelectedValue, i].Value, "") == text)
								{
									this.mv_grd.CurrentCell = this.mv_grd[(string)this.cboColName.SelectedValue, i];
									this.OldValue = this.mv_grd[(string)this.cboColName.SelectedValue, i].Value.ToString();
									this._Row = i;
									this.intStart++;
									flag = true;
									break;
								}
							}
							else if (this.mv_grd[(string)this.cboColName.SelectedValue, i].Visible & Utility.sDbnull(this.mv_grd[(string)this.cboColName.SelectedValue, i].Value, "").ToString().ToUpper() == text.ToUpper())
							{
								this.mv_grd.CurrentCell = this.mv_grd[(string)this.cboColName.SelectedValue, i];
								this.OldValue = this.mv_grd[(string)this.cboColName.SelectedValue, i].Value.ToString();
								this._Row = i;
								this.intStart++;
								flag = true;
								break;
							}
							this.intStart++;
						}
						if (flag)
						{
							this.mv_grd.Refresh();
							this.StatusStrip1.Items[0].Text = "Có giá trị ở: Hàng " + (this._Row + 1).ToString() + " Cột " + this.cboColName.Text;
						}
						else
						{
							this.StatusStrip1.Items[0].Text = "Không tìm thấy giá trị bạn nhập từ vị trí sau ô hiện thời";
						}
					}
				}
				else if (!this.chkLike.Checked)
				{
					if (this.mv_grd.CurrentRow.Index == this.mv_grd.RowCount - 1 | this.intStart > this.mv_grd.RowCount - 1)
					{
						this.intStart = 0;
						if (this.mv_grd.RowCount > 1)
						{
							this.CurrentCol = 0;
						}
						this.mv_grd.CurrentCell = this.mv_grd[(string)this.cboColName.SelectedValue, 0];
					}
					else
					{
						this.intStart = this.mv_grd.CurrentRow.Index;
					}
					for (int i = this.intStart; i <= this.mv_grd.RowCount - 1; i++)
					{
						for (int j = this.CurrentCol; j <= this.mv_grd.Columns.Count - 1; j++)
						{
							this.CurrentCol++;
							if (this.chkCaption.Checked)
							{
								if (this.mv_grd[j, i].Visible & Strings.InStr(Utility.sDbnull(this.mv_grd[j, i].Value, "").ToString(), text, CompareMethod.Text) > 0)
								{
									this.mv_grd.CurrentCell = this.mv_grd[j, i];
									flag = true;
									this._Col = j;
									break;
								}
							}
							else if (this.mv_grd[j, i].Visible & Strings.InStr(Utility.sDbnull(this.mv_grd[j, i].Value, "").ToString().ToUpper(), text.ToUpper(), CompareMethod.Text) > 0)
							{
								this.mv_grd.CurrentCell = this.mv_grd[j, i];
								flag = true;
								this._Col = j;
								break;
							}
						}
						this._Row = i;
						if (flag)
						{
							this.CurrentCol = this.mv_grd.CurrentCell.ColumnIndex + 1;
							break;
						}
						this.CurrentCol = 0;
						this.intStart++;
					}
					if (flag)
					{
						this.mv_grd.Refresh();
						this.StatusStrip1.Items[0].Text = "Có giá trị ở: Hàng " + (this._Row + 1).ToString() + " Cột " + (this._Col + 1).ToString();
					}
					else
					{
						this.StatusStrip1.Items[0].Text = "Không tìm thấy giá trị bạn nhập từ vị trí sau ô hiện thời";
					}
				}
				else
				{
					if (this.mv_grd.CurrentRow.Index == this.mv_grd.RowCount - 1 | this.intStart > this.mv_grd.RowCount - 1)
					{
						this.intStart = 0;
						if (this.mv_grd.RowCount > 1)
						{
							this.CurrentCol = 0;
						}
						this.mv_grd.CurrentCell = this.mv_grd[(string)this.cboColName.SelectedValue, 0];
					}
					else
					{
						this.intStart = this.mv_grd.CurrentRow.Index;
					}
					for (int i = this.intStart; i <= this.mv_grd.RowCount - 1; i++)
					{
						for (int j = this.CurrentCol; j <= this.mv_grd.Columns.Count - 1; j++)
						{
							if (this.chkCaption.Checked)
							{
								if (this.mv_grd[j, i].Visible & Utility.sDbnull(this.mv_grd[j, i].Value, "").ToString() == text)
								{
									this.mv_grd.CurrentCell = this.mv_grd[j, i];
									flag = true;
									this._Col = j;
									break;
								}
							}
							else if (this.mv_grd[j, i].Visible & Utility.sDbnull(this.mv_grd[j, i].Value, "").ToString().ToUpper() == text.ToUpper())
							{
								this.mv_grd.CurrentCell = this.mv_grd[j, i];
								flag = true;
								this._Col = j;
								break;
							}
						}
						this._Row = i;
						if (flag)
						{
							this.CurrentCol = this.mv_grd.CurrentCell.ColumnIndex + 1;
							break;
						}
						this.CurrentCol = 0;
						this.intStart++;
					}
					if (flag)
					{
						this.mv_grd.Refresh();
						this.StatusStrip1.Items[0].Text = "Có giá trị ở: Hàng " + (this._Row + 1).ToString() + " Cột " + (this._Col + 1).ToString();
					}
					else
					{
						this.StatusStrip1.Items[0].Text = "Không tìm thấy giá trị bạn nhập từ vị trí sau ô hiện thời";
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x00025FFC File Offset: 0x000241FC
		private void cboValue_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.Size = new Size(0, 0);
			}
			if (e.KeyCode == Keys.F3 | e.KeyCode == Keys.Return)
			{
				this.cmdSearch.PerformClick();
			}
			if (e.KeyCode == Keys.F2)
			{
				this.chkLike.Checked = !this.chkLike.Checked;
			}
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00026080 File Offset: 0x00024280
		private void SearchOnGridView_Load(object sender, EventArgs e)
		{
			try
			{
				MultiLanguage.SetLanguage(GlobalVariables.DisplayLanguage, this, this.SubSystem, GlobalVariables.SqlConn);
				this.CreateTable();
				this.LoadColumnsOfDataGridView(GlobalVariables.DisplayLanguage, this.mv_FormofGrid, this.SubSystem);
				this.LoadKeySearch();
				this.cboValue.Focus();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x000260F4 File Offset: 0x000242F4
		public void LoadColumnsOfDataGridView(string pv_sLang, Control ctrMain, string sDLLName)
		{
			this.cboColName.DataSource = null;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(new string[]
			{
				"SELECT * FROM Sys_MULTILANGUAGE WHERE sFormName=N'",
				ctrMain.Name,
				"' AND (upper(sDLLName)=N'",
				sDLLName.ToUpper(),
				"' OR upper(sDLLName)=N'",
				(sDLLName + ".DLL").ToUpper(),
				"')"
			}), GlobalVariables.SqlConn);
			DataTable dataTable = new DataTable();
			try
			{
				if (this.mv_grd.ColumnCount > 0)
				{
					sqlDataAdapter.Fill(dataTable);
					this.DT.Rows.Clear();
					if (dataTable.Rows.Count > 0)
					{
						foreach (object obj in this.mv_grd.Columns)
						{
							DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)obj;
							if (dataGridViewColumn.Visible)
							{
								DataRow[] array = dataTable.Select("sControlName='" + dataGridViewColumn.Name + "'");
								if (array.GetLength(0) > 0)
								{
									DataRow dataRow = this.DT.NewRow();
									if (pv_sLang.ToUpper() == "VN")
									{
										dataRow["ColName"] = dataGridViewColumn.Name;
										dataRow["sText"] = Utility.sDbnull(array[0]["sVn"]);
									}
									else
									{
										dataRow["ColName"] = dataGridViewColumn.Name;
										dataRow["sText"] = Utility.sDbnull(array[0]["sEn"]);
									}
									this.DT.Rows.Add(dataRow);
								}
								else
								{
									DataRow dataRow = this.DT.NewRow();
									dataRow["ColName"] = dataGridViewColumn.Name;
									dataRow["sText"] = dataGridViewColumn.HeaderText;
									this.DT.Rows.Add(dataRow);
								}
							}
						}
						this.DT.AcceptChanges();
						this.cboColName.DataSource = this.DT;
						this.cboColName.DisplayMember = "sText";
						this.cboColName.ValueMember = "ColName";
					}
					else
					{
						foreach (object obj2 in this.mv_grd.Columns)
						{
							DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)obj2;
							if (dataGridViewColumn.Visible)
							{
								DataRow dataRow = this.DT.NewRow();
								dataRow["ColName"] = dataGridViewColumn.Name;
								dataRow["sText"] = dataGridViewColumn.HeaderText;
								this.DT.Rows.Add(dataRow);
							}
						}
						this.DT.AcceptChanges();
						this.cboColName.DataSource = this.DT;
						this.cboColName.DisplayMember = "sText";
						this.cboColName.ValueMember = "ColName";
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x0002650C File Offset: 0x0002470C
		private void cmdClose_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x00026518 File Offset: 0x00024718
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			if (this.cboValue.Text.Trim() == string.Empty)
			{
				this.StatusStrip1.Items[0].Text = "Bạn hãy nhập giá trị tìm kiếm";
				this.cboValue.Focus();
			}
			else
			{
				if (!GlobalVariables.GvArrKeySearch.Contains(this.cboValue.Text.Trim()))
				{
					GlobalVariables.GvArrKeySearch.Add(this.cboValue.Text.Trim());
				}
				this.SearchNow();
			}
		}

		// Token: 0x040003FC RID: 1020
		public DataGridView mv_grd;

		// Token: 0x040003FD RID: 1021
		public ContainerControl mv_FormofGrid;

		// Token: 0x040003FE RID: 1022
		private DataTable DT = new DataTable();

		// Token: 0x040003FF RID: 1023
		private int intStart = 0;

		// Token: 0x04000400 RID: 1024
		private int _Row;

		// Token: 0x04000401 RID: 1025
		private int _Col;

		// Token: 0x04000402 RID: 1026
		private string SubSystem = "";

		// Token: 0x04000403 RID: 1027
		private int CurrentCol = 0;

		// Token: 0x04000404 RID: 1028
		private string OldValue = "";
	}
}
