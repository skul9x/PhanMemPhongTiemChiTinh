using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace CommonLibrary
{
	// Token: 0x02000002 RID: 2
	public class GridViewUtils
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public GridViewUtils(ContainerControl _Container, string BranchID, string UID, string SubSystem, bool AllowSearchOnGrid)
		{
			this._Container = _Container;
			this.BranchID = BranchID;
			this.UID = UID;
			this.SubSystem = SubSystem;
			this.AllowSearchOnGrid = AllowSearchOnGrid;
			this._CtxMnu.Items.Add("Ẩn hiện cột trên lưới dữ liệu", null, new EventHandler(this._Onclick));
			this.StartUp();
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000214C File Offset: 0x0000034C
		private void _Onclick(object sender, EventArgs e)
		{
			ToolStripItem toolStripItem = (ToolStripItem)sender;
			ContextMenuStrip contextMenuStrip = (ContextMenuStrip)toolStripItem.Owner;
			DataGridView dataGridView = (DataGridView)contextMenuStrip.SourceControl;
			this.CurrentDataGridViewName = dataGridView.Name;
			GridOptions gridOptions = new GridOptions(this.GetAllColumnsOfGridView(dataGridView), this._arrCol);
			if (this.ArrCodan.Contains(this.CurrentDataGridViewName))
			{
				this.Codan = Convert.ToInt16(this.ArrCodan[this.CurrentDataGridViewName]);
			}
			if (this.ArrAlignment.Contains(this.CurrentDataGridViewName))
			{
				this.Alignment = Convert.ToInt32(this.ArrAlignment[this.CurrentDataGridViewName]);
			}
			if (this.ArrGridColWidth.Contains(this.CurrentDataGridViewName))
			{
				this.OriginalWidthOfGridColumns = this.ArrGridColWidth[this.CurrentDataGridViewName].ToString();
			}
			gridOptions.Codan = this.Codan;
			gridOptions.Alignment = this.Alignment;
			gridOptions.ShowDialog();
			if (!gridOptions._Cancel)
			{
				this.Alignment = gridOptions.Alignment;
				this.Codan = gridOptions.Codan;
				if (!this.ArrCodan.Contains(this.CurrentDataGridViewName))
				{
					this.ArrCodan.Add(this.CurrentDataGridViewName, this.Codan);
				}
				else
				{
					this.ArrCodan[this.CurrentDataGridViewName] = this.Codan;
				}
				if (!this.ArrAlignment.Contains(this.CurrentDataGridViewName))
				{
					this.ArrAlignment.Add(this.CurrentDataGridViewName, this.Alignment);
				}
				else
				{
					this.ArrAlignment[this.CurrentDataGridViewName] = this.Alignment;
				}
				string colName = this.FromArrayListToStringValue(gridOptions.InvisibleCols);
				this.SaveOptions(this._Container.Name, dataGridView.Name, colName, gridOptions.Alignment, gridOptions.Codan, this.OriginalWidthOfGridColumns);
				this.StartUpGrid(dataGridView);
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x0000236C File Offset: 0x0000056C
		private string FromArrayListToStringValue(ArrayList _parrCol)
		{
			string text = "";
			for (int i = 0; i <= _parrCol.Count - 1; i++)
			{
				text = text + _parrCol[i].ToString().Split(new char[]
				{
					':'
				})[1] + ":";
			}
			return text;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000023D0 File Offset: 0x000005D0
		private void SaveOptions(string RootControl, string DataGridName, string ColName, int Alignment, short Codan, string OriginalWidth)
		{
			SqlCommand sqlCommand = new SqlCommand();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlCommand.Connection = globalModule.SqlConn;
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = "InsertOptions";
			sqlCommand.Parameters.AddWithValue("@BranchID", this.BranchID).Direction = ParameterDirection.Input;
			sqlCommand.Parameters.AddWithValue("@UID", this.UID).Direction = ParameterDirection.Input;
			sqlCommand.Parameters.AddWithValue("@SubSystem", this.SubSystem).Direction = ParameterDirection.Input;
			sqlCommand.Parameters.AddWithValue("@Container", RootControl).Direction = ParameterDirection.Input;
			sqlCommand.Parameters.AddWithValue("@DataGridView", DataGridName).Direction = ParameterDirection.Input;
			sqlCommand.Parameters.AddWithValue("@ArrColName", ColName).Direction = ParameterDirection.Input;
			sqlCommand.Parameters.AddWithValue("@Alignment", Alignment).Direction = ParameterDirection.Input;
			sqlCommand.Parameters.AddWithValue("@Codan", Codan).Direction = ParameterDirection.Input;
			sqlCommand.Parameters.AddWithValue("@OriginalWidth", OriginalWidth).Direction = ParameterDirection.Input;
			try
			{
				sqlCommand.ExecuteNonQuery();
			}
			catch
			{
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002520 File Offset: 0x00000720
		private void ORASaveOptions(string RootControl, string DataGridName, string ColName)
		{
			try
			{
			}
			catch
			{
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002548 File Offset: 0x00000748
		private ArrayList GetAllColumnsOfGridView(DataGridView _grd)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in _grd.Columns)
			{
				DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)obj;
				arrayList.Add(string.Concat(new string[]
				{
					dataGridViewColumn.HeaderText,
					":",
					dataGridViewColumn.Name,
					":",
					this.TranslateFromAlignmentToString(dataGridViewColumn.DefaultCellStyle.Alignment),
					":",
					this.TranslateFromAlignmentToInt16(dataGridViewColumn.DefaultCellStyle.Alignment)
				}));
				if (!dataGridViewColumn.Visible)
				{
					this._arrCol.Add(string.Concat(new string[]
					{
						dataGridViewColumn.HeaderText,
						":",
						dataGridViewColumn.Name,
						":",
						this.TranslateFromAlignmentToString(dataGridViewColumn.DefaultCellStyle.Alignment),
						":",
						this.TranslateFromAlignmentToInt16(dataGridViewColumn.DefaultCellStyle.Alignment)
					}));
				}
			}
			return arrayList;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000026BC File Offset: 0x000008BC
		private string TranslateFromAlignmentToInt16(DataGridViewContentAlignment Align)
		{
			if (Align <= DataGridViewContentAlignment.MiddleLeft)
			{
				if (Align == DataGridViewContentAlignment.NotSet)
				{
					return "0";
				}
				if (Align == DataGridViewContentAlignment.MiddleLeft)
				{
					return "1";
				}
			}
			else
			{
				if (Align == DataGridViewContentAlignment.MiddleCenter)
				{
					return "2";
				}
				if (Align == DataGridViewContentAlignment.MiddleRight)
				{
					return "3";
				}
			}
			return "4";
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002714 File Offset: 0x00000914
		private string TranslateFromAlignmentToString(DataGridViewContentAlignment Align)
		{
			if (Align <= DataGridViewContentAlignment.MiddleLeft)
			{
				if (Align == DataGridViewContentAlignment.NotSet)
				{
					return "Mặc định";
				}
				if (Align == DataGridViewContentAlignment.MiddleLeft)
				{
					return "Trái";
				}
			}
			else
			{
				if (Align == DataGridViewContentAlignment.MiddleCenter)
				{
					return "Giữa";
				}
				if (Align == DataGridViewContentAlignment.MiddleRight)
				{
					return "Phải";
				}
			}
			return "Unknown";
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000276C File Offset: 0x0000096C
		public void StartUp()
		{
			do
			{
				IntPtr handle = this._Container.Handle;
				this._IAr = this._Container.BeginInvoke(new GridViewUtils.StartUpCallBack(this.SetContextMenu));
				this.ControlHasCreadted = true;
			}
			while (!this.ControlHasCreadted);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000027BC File Offset: 0x000009BC
		public void SetContextMenu()
		{
			this._Container.EndInvoke(this._IAr);
			foreach (object obj in this._Container.Controls)
			{
				Control control = (Control)obj;
				if (control.GetType().Equals(this._DataGridView.GetType()))
				{
					this.AddContextMenu((DataGridView)control);
					this.StartUpGrid((DataGridView)control);
				}
				else
				{
					this.LoopControl(control);
				}
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002878 File Offset: 0x00000A78
		private void LoopControl(Control _Root)
		{
			foreach (object obj in _Root.Controls)
			{
				Control control = (Control)obj;
				if (control.GetType().Equals(this._DataGridView.GetType()))
				{
					this.AddContextMenu((DataGridView)control);
					this.StartUpGrid((DataGridView)control);
				}
				else
				{
					this.LoopControl(control);
				}
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000291C File Offset: 0x00000B1C
		private void StartUpGrid(DataGridView grd)
		{
			if (grd.Columns.Count > 0)
			{
				this._Temp = grd;
				this.CurrentDataGridViewName = grd.Name;
				grd.KeyDown -= this.grd_KeyDown;
				if (this.AllowSearchOnGrid)
				{
					grd.KeyDown += this.grd_KeyDown;
				}
				this.GetInvisibleCol(this._Container.Name, grd.Name, this.UID, this.BranchID);
				int width = 0;
				int num = 0;
				if (this.ArrGridColWidth.Contains(this.CurrentDataGridViewName))
				{
					this.OriginalWidthOfGridColumns = this.ArrGridColWidth[this.CurrentDataGridViewName].ToString();
				}
				else
				{
					this.OriginalWidthOfGridColumns = "";
				}
				DataGridViewColumn dataGridViewColumn = grd.Columns[0];
				foreach (object obj in grd.Columns)
				{
					DataGridViewColumn dataGridViewColumn2 = (DataGridViewColumn)obj;
					if (this.OriginalWidthOfGridColumns.Trim() == string.Empty || !this.ArrGridColWidth.Contains(this.CurrentDataGridViewName))
					{
						this.OriginalWidthOfGridColumns = this.OriginalWidthOfGridColumns + dataGridViewColumn2.Width + ":";
					}
					dataGridViewColumn2.Visible = true;
				}
				this.GetMaxWidth(ref width, this.OriginalWidthOfGridColumns);
				if (!this.ArrGridColWidth.Contains(grd.Name))
				{
					this.ArrGridColWidth.Add(grd.Name, this.OriginalWidthOfGridColumns);
				}
				else
				{
					this.ArrGridColWidth[grd.Name] = this.OriginalWidthOfGridColumns;
				}
				foreach (object obj2 in grd.Columns)
				{
					DataGridViewColumn dataGridViewColumn2 = (DataGridViewColumn)obj2;
					if (this._arrCol.Contains(dataGridViewColumn2.Name))
					{
						dataGridViewColumn2.Visible = false;
						num += dataGridViewColumn2.Width;
					}
					else
					{
						dataGridViewColumn = dataGridViewColumn2;
					}
					dataGridViewColumn2.Width = Convert.ToInt32(this.OriginalWidthOfGridColumns.Split(new char[]
					{
						':'
					})[dataGridViewColumn2.Index]);
					this.OriginalWidthOfGridColumns = this.ArrGridColWidth[grd.Name].ToString();
					if (this.Codan == 0)
					{
						dataGridViewColumn2.Width = Convert.ToInt32(this.OriginalWidthOfGridColumns.Split(new char[]
						{
							':'
						})[dataGridViewColumn2.Index]);
					}
					if (this.Codan == 1)
					{
						dataGridViewColumn2.Width = width;
					}
					dataGridViewColumn2.DefaultCellStyle.Alignment = this.TranslateFromIntToAlignment(this.Alignment);
				}
				if (this.Codan == 2)
				{
					grd.Columns[dataGridViewColumn.Name].Width = num + dataGridViewColumn.Width;
				}
				grd.RowsDefaultCellStyle.Alignment = this.TranslateFromIntToAlignment(this.Alignment);
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002CC4 File Offset: 0x00000EC4
		private void GetMaxWidth(ref int MaxWidth, string ArrWidth)
		{
			MaxWidth = 0;
			string[] array = ArrWidth.Split(new char[]
			{
				':'
			});
			for (int i = 0; i <= array.Length - 1; i++)
			{
				if (Information.IsNumeric(array[i]))
				{
					if (MaxWidth < Convert.ToInt32(array[i]))
					{
						MaxWidth = Convert.ToInt32(array[i]);
					}
				}
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002D30 File Offset: 0x00000F30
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

		// Token: 0x0600000F RID: 15 RVA: 0x00002D74 File Offset: 0x00000F74
		private void grd_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.F3)
			{
				new SearchOnGridView(this.SubSystem)
				{
					mv_FormofGrid = this._Container,
					mv_grd = this._Temp
				}.ShowDialog();
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002DC0 File Offset: 0x00000FC0
		private void AddContextMenu(DataGridView grd)
		{
			ContextMenuStrip contextMenuStrip = grd.ContextMenuStrip;
			if (contextMenuStrip == null)
			{
				grd.ContextMenuStrip = this._CtxMnu;
			}
			else
			{
				contextMenuStrip.Items.Add(new ToolStripSeparator());
				contextMenuStrip.Items.Add("Ẩn hiện cột trên lưới dữ liệu", null, new EventHandler(this._Onclick));
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002E20 File Offset: 0x00001020
		private void GetInvisibleCol(string RootControl, string DataGridName, string UserName, string BranchID)
		{
			DataTable colsFromDB = this.GetColsFromDB(RootControl, DataGridName);
			this.SetArrayListFromDataTable(colsFromDB);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002E44 File Offset: 0x00001044
		private DataTable GetColsFromDB(string RootControl, string DataGridName)
		{
			SqlCommand sqlCommand = new SqlCommand();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlCommand.Connection = globalModule.SqlConn;
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = string.Concat(new string[]
			{
				"SELECT * FROM GridViewOptions WHERE BranchID=N'",
				this.BranchID,
				"' AND UID=N'",
				this.UID,
				"' AND SubSystem=N'",
				this.SubSystem,
				"' AND Container=N'",
				RootControl,
				"' AND DataGridView=N'",
				DataGridName,
				"'"
			});
			sqlCommand.ExecuteNonQuery();
			DataTable dataTable = new DataTable();
			DataTable result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				result = dataTable;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002F1C File Offset: 0x0000111C
		private DataTable ORAGetColsFromDB(string RootControl, string DataGridName)
		{
			DataTable dataTable = new DataTable();
			DataTable result;
			try
			{
				result = dataTable;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002F50 File Offset: 0x00001150
		private void SetArrayListFromDataTable(DataTable _dt)
		{
			if (_dt != null && _dt.Rows.Count > 0)
			{
				this.OriginalWidthOfGridColumns = ((_dt.Rows[0]["OriginalWidth"] == null) ? "" : _dt.Rows[0]["OriginalWidth"].ToString());
				this.Codan = ((_dt.Rows[0]["Codan"] == null) ? Convert.ToInt16("0") : Convert.ToInt16(_dt.Rows[0]["codan"]));
				this.Alignment = ((_dt.Rows[0]["Alignment"] == null) ? 0 : Convert.ToInt32(_dt.Rows[0]["Alignment"]));
				if (!this.ArrGridColWidth.Contains(this.CurrentDataGridViewName))
				{
					this.ArrGridColWidth.Add(this.CurrentDataGridViewName, this.OriginalWidthOfGridColumns);
				}
				if (!this.ArrCodan.Contains(this.CurrentDataGridViewName))
				{
					this.ArrCodan.Add(this.CurrentDataGridViewName, this.Codan);
				}
				if (!this.ArrAlignment.Contains(this.CurrentDataGridViewName))
				{
					this.ArrAlignment.Add(this.CurrentDataGridViewName, this.Alignment);
				}
				this._arrCol.Clear();
				string[] array = _dt.Rows[0]["ColName"].ToString().Split(new char[]
				{
					':'
				});
				for (int i = 0; i <= array.GetLength(0) - 1; i++)
				{
					if (!this._arrCol.Contains(array[i]) && array[i].Trim() != "")
					{
						this._arrCol.Add(array[i]);
					}
				}
			}
		}

		// Token: 0x04000001 RID: 1
		private DataGridView _DataGridView = new DataGridView();

		// Token: 0x04000002 RID: 2
		private DataGridView _Temp = new DataGridView();

		// Token: 0x04000003 RID: 3
		private ContainerControl _Container;

		// Token: 0x04000004 RID: 4
		private int Alignment = 0;

		// Token: 0x04000005 RID: 5
		private short Codan = 0;

		// Token: 0x04000006 RID: 6
		private string CurrentDataGridViewName = "";

		// Token: 0x04000007 RID: 7
		private Hashtable ArrGridColWidth = new Hashtable();

		// Token: 0x04000008 RID: 8
		private Hashtable ArrCodan = new Hashtable();

		// Token: 0x04000009 RID: 9
		private Hashtable ArrAlignment = new Hashtable();

		// Token: 0x0400000A RID: 10
		private string OriginalWidthOfGridColumns = "";

		// Token: 0x0400000B RID: 11
		private string SubSystem;

		// Token: 0x0400000C RID: 12
		private string BranchID = "";

		// Token: 0x0400000D RID: 13
		private string UID = "";

		// Token: 0x0400000E RID: 14
		private bool AllowSearchOnGrid = false;

		// Token: 0x0400000F RID: 15
		private ArrayList _arrCol = new ArrayList();

		// Token: 0x04000010 RID: 16
		private bool ControlHasCreadted = false;

		// Token: 0x04000011 RID: 17
		private SqlConnection gCon;

		// Token: 0x04000012 RID: 18
		private ContextMenuStrip _CtxMnu = new ContextMenuStrip();

		// Token: 0x04000013 RID: 19
		private IAsyncResult _IAr;

		// Token: 0x02000003 RID: 3
		// (Invoke) Token: 0x06000016 RID: 22
		private delegate void StartUpCallBack();
	}
}
