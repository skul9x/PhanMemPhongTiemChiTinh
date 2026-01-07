using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace CommonLibrary
{
	// Token: 0x02000005 RID: 5
	public partial class SearchOnGridView : Form
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00004D8C File Offset: 0x00002F8C
		public SearchOnGridView(string SubSystem)
		{
			base.KeyPress += this.SearchOnGridView_KeyPress;
			base.KeyDown += this.SearchOnGridView_KeyDown;
			this.SubSystem = SubSystem;
			this.InitializeComponent();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00004E0C File Offset: 0x0000300C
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

		// Token: 0x06000036 RID: 54 RVA: 0x00004E7F File Offset: 0x0000307F
		private void SearchOnGridView_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00004E84 File Offset: 0x00003084
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00004E9C File Offset: 0x0000309C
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

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00004EA8 File Offset: 0x000030A8
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00004EC0 File Offset: 0x000030C0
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

		// Token: 0x0600003B RID: 59 RVA: 0x00004ECC File Offset: 0x000030CC
		private void LoadKeySearch()
		{
			try
			{
				this.cboValue.Items.Clear();
				for (int i = globalModule.gv_arrKeySearch.Count - 1; i >= 0; i += -1)
				{
					this.cboValue.Items.Add(globalModule.gv_arrKeySearch[i]);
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

		// Token: 0x0600003C RID: 60 RVA: 0x00004F68 File Offset: 0x00003168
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

		// Token: 0x0600003D RID: 61 RVA: 0x00004FC8 File Offset: 0x000031C8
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

		// Token: 0x0600003E RID: 62 RVA: 0x00005BB4 File Offset: 0x00003DB4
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

		// Token: 0x0600003F RID: 63 RVA: 0x00005C38 File Offset: 0x00003E38
		private void SearchOnGridView_Load(object sender, EventArgs e)
		{
			try
			{
				MultiLanguage.SetLanguage(globalModule.DisplayLanguage, this, this.SubSystem, globalModule.SqlConn);
				this.CreateTable();
				this.LoadColumnsOfDataGridView(globalModule.DisplayLanguage, this.mv_FormofGrid, this.SubSystem);
				this.LoadKeySearch();
				this.cboValue.Focus();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00005CAC File Offset: 0x00003EAC
		public void LoadColumnsOfDataGridView(string pv_sLang, Control ctrMain, string sDLLName)
		{
			this.cboColName.DataSource = null;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(new string[]
			{
				"SELECT * FROM TBL_MULTILANGUAGE WHERE sFormName=N'",
				ctrMain.Name,
				"' AND (upper(sDLLName)=N'",
				sDLLName.ToUpper(),
				"' OR upper(sDLLName)=N'",
				(sDLLName + ".DLL").ToUpper(),
				"')"
			}), globalModule.SqlConn);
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

		// Token: 0x06000041 RID: 65 RVA: 0x000060C4 File Offset: 0x000042C4
		private void cmdClose_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000060D0 File Offset: 0x000042D0
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			if (this.cboValue.Text.Trim() == string.Empty)
			{
				this.StatusStrip1.Items[0].Text = "Bạn hãy nhập giá trị tìm kiếm";
				this.cboValue.Focus();
			}
			else
			{
				if (!globalModule.gv_arrKeySearch.Contains(this.cboValue.Text.Trim()))
				{
					globalModule.gv_arrKeySearch.Add(this.cboValue.Text.Trim());
				}
				this.SearchNow();
			}
		}

		// Token: 0x0400003E RID: 62
		public DataGridView mv_grd;

		// Token: 0x0400003F RID: 63
		public ContainerControl mv_FormofGrid;

		// Token: 0x04000040 RID: 64
		private DataTable DT = new DataTable();

		// Token: 0x04000041 RID: 65
		private int intStart = 0;

		// Token: 0x04000042 RID: 66
		private int _Row;

		// Token: 0x04000043 RID: 67
		private int _Col;

		// Token: 0x04000044 RID: 68
		private string SubSystem = "";

		// Token: 0x04000045 RID: 69
		private int CurrentCol = 0;

		// Token: 0x04000046 RID: 70
		private string OldValue = "";
	}
}
