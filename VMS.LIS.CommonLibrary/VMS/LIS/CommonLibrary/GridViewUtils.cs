using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000056 RID: 86
	public class GridViewUtils
	{
		// Token: 0x06000333 RID: 819 RVA: 0x0001CCF0 File Offset: 0x0001AEF0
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

		// Token: 0x06000334 RID: 820 RVA: 0x0001CDEC File Offset: 0x0001AFEC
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
			if (dataGridView.GetContainerControl().GetType().FullName.Equals(new Form().GetType().FullName) || dataGridView.GetContainerControl().GetType().BaseType.BaseType.FullName.Equals(new Form().GetType().FullName))
			{
				Form form = dataGridView.GetContainerControl() as Form;
				form.Opacity = 0.2;
			}
			gridOptions.Codan = this.Codan;
			gridOptions.Alignment = this.Alignment;
			gridOptions.ShowDialog();
			if (dataGridView.GetContainerControl().GetType().FullName.Equals(new Form().GetType().FullName) || dataGridView.GetContainerControl().GetType().BaseType.BaseType.FullName.Equals(new Form().GetType().FullName))
			{
				Form form = dataGridView.GetContainerControl() as Form;
				form.Opacity = 1.0;
			}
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

		// Token: 0x06000335 RID: 821 RVA: 0x0001D10C File Offset: 0x0001B30C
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

		// Token: 0x06000336 RID: 822 RVA: 0x0001D170 File Offset: 0x0001B370
		private void SaveOptions(string RootControl, string DataGridName, string ColName, int Alignment, short Codan, string OriginalWidth)
		{
			SqlCommand sqlCommand = new SqlCommand();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlCommand.Connection = GlobalVariables.SqlConn;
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

		// Token: 0x06000337 RID: 823 RVA: 0x0001D2C0 File Offset: 0x0001B4C0
		private void ORASaveOptions(string RootControl, string DataGridName, string ColName)
		{
			try
			{
			}
			catch
			{
			}
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0001D2E8 File Offset: 0x0001B4E8
		private ArrayList GetAllColumnsOfGridView(DataGridView _grd)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in _grd.Columns)
			{
				DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)obj;
				if (dataGridViewColumn.ToolTipText != "H")
				{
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
				}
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

		// Token: 0x06000339 RID: 825 RVA: 0x0001D474 File Offset: 0x0001B674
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

		// Token: 0x0600033A RID: 826 RVA: 0x0001D4CC File Offset: 0x0001B6CC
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

		// Token: 0x0600033B RID: 827 RVA: 0x0001D524 File Offset: 0x0001B724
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

		// Token: 0x0600033C RID: 828 RVA: 0x0001D574 File Offset: 0x0001B774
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

		// Token: 0x0600033D RID: 829 RVA: 0x0001D630 File Offset: 0x0001B830
		private void LoopControl(Control _Root)
		{
			try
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
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0001D6FC File Offset: 0x0001B8FC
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
					if (dataGridViewColumn2.ToolTipText != "H")
					{
						dataGridViewColumn2.Visible = true;
					}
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
					dataGridViewColumn2.Width = Convert.ToInt32(this.OriginalWidthOfGridColumns.Split(new char[]
					{
						':'
					})[dataGridViewColumn2.Index]);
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

		// Token: 0x0600033F RID: 831 RVA: 0x0001DAF0 File Offset: 0x0001BCF0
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

		// Token: 0x06000340 RID: 832 RVA: 0x0001DB5C File Offset: 0x0001BD5C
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

		// Token: 0x06000341 RID: 833 RVA: 0x0001DBA0 File Offset: 0x0001BDA0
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

		// Token: 0x06000342 RID: 834 RVA: 0x0001DBEC File Offset: 0x0001BDEC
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

		// Token: 0x06000343 RID: 835 RVA: 0x0001DC4C File Offset: 0x0001BE4C
		private void GetInvisibleCol(string RootControl, string DataGridName, string UserName, string BranchID)
		{
			DataTable colsFromDB = this.GetColsFromDB(RootControl, DataGridName);
			this.SetArrayListFromDataTable(colsFromDB);
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0001DC70 File Offset: 0x0001BE70
		private DataTable GetColsFromDB(string RootControl, string DataGridName)
		{
			SqlCommand sqlCommand = new SqlCommand();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlCommand.Connection = GlobalVariables.SqlConn;
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = string.Concat(new string[]
			{
				"SELECT * FROM Sys_GridViewOptions WHERE BranchID=N'",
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

		// Token: 0x06000345 RID: 837 RVA: 0x0001DD48 File Offset: 0x0001BF48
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

		// Token: 0x06000346 RID: 838 RVA: 0x0001DD7C File Offset: 0x0001BF7C
		private void SetArrayListFromDataTable(DataTable _dt)
		{
			if (_dt == null || _dt.Rows.Count <= 0)
			{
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
			}
			else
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

		// Token: 0x04000206 RID: 518
		private DataGridView _DataGridView = new DataGridView();

		// Token: 0x04000207 RID: 519
		private DataGridView _Temp = new DataGridView();

		// Token: 0x04000208 RID: 520
		private ContainerControl _Container;

		// Token: 0x04000209 RID: 521
		private int Alignment = 0;

		// Token: 0x0400020A RID: 522
		private short Codan = 0;

		// Token: 0x0400020B RID: 523
		private string CurrentDataGridViewName = "";

		// Token: 0x0400020C RID: 524
		private Hashtable ArrGridColWidth = new Hashtable();

		// Token: 0x0400020D RID: 525
		private Hashtable ArrCodan = new Hashtable();

		// Token: 0x0400020E RID: 526
		private Hashtable ArrAlignment = new Hashtable();

		// Token: 0x0400020F RID: 527
		private string OriginalWidthOfGridColumns = "";

		// Token: 0x04000210 RID: 528
		private string SubSystem;

		// Token: 0x04000211 RID: 529
		private string BranchID = "";

		// Token: 0x04000212 RID: 530
		private string UID = "";

		// Token: 0x04000213 RID: 531
		private bool AllowSearchOnGrid = false;

		// Token: 0x04000214 RID: 532
		private ArrayList _arrCol = new ArrayList();

		// Token: 0x04000215 RID: 533
		private bool ControlHasCreadted = false;

		// Token: 0x04000216 RID: 534
		private SqlConnection gCon;

		// Token: 0x04000217 RID: 535
		private ContextMenuStrip _CtxMnu = new ContextMenuStrip();

		// Token: 0x04000218 RID: 536
		private IAsyncResult _IAr;

		// Token: 0x02000057 RID: 87
		// (Invoke) Token: 0x06000348 RID: 840
		private delegate void StartUpCallBack();
	}
}
