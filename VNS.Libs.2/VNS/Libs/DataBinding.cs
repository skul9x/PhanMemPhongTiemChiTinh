using System;
using System.Data;
using System.Windows.Forms;
using Janus.Windows.EditControls;

namespace VNS.Libs
{
	// Token: 0x0200006D RID: 109
	public static class DataBinding
	{
		// Token: 0x060005DF RID: 1503 RVA: 0x0001EC4C File Offset: 0x0001CE4C
		public static void BindData(Control control, object data, string dataValueField, string dataTextField)
		{
			if (typeof(ListControl).IsInstanceOfType(control))
			{
				ListControl listControl = control as ListControl;
				if (listControl != null)
				{
					listControl.DataSource = data;
					listControl.ValueMember = dataValueField;
					listControl.DisplayMember = dataTextField;
				}
			}
			if (typeof(IDataBoundable).IsInstanceOfType(control))
			{
				IDataBoundable dataBoundable = control as IDataBoundable;
				if (dataBoundable != null)
				{
					dataBoundable.DataSource = data;
					dataBoundable.DataBind();
				}
			}
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0001ECD8 File Offset: 0x0001CED8
		public static void BindData(UIComboBox objCombobox, object data, string dataValueField, string dataTextField)
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)data;
				objCombobox.DataSource = dataTable;
				objCombobox.ValueMember = dataValueField;
				objCombobox.DisplayMember = dataTextField;
				if (dataTable.Rows.Count > 0)
				{
					objCombobox.SelectedIndex = 0;
				}
			}
			catch
			{
			}
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0001ED44 File Offset: 0x0001CF44
		public static void BindDataNotSelectIndex(UIComboBox objCombobox, object data, string dataValueField, string dataTextField)
		{
			DataTable dataSource = new DataTable();
			dataSource = (DataTable)data;
			objCombobox.DataSource = dataSource;
			objCombobox.ValueMember = dataValueField;
			objCombobox.DisplayMember = dataTextField;
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0001ED78 File Offset: 0x0001CF78
		public static void BindDataCombox(ComboBox combox, object data, string dataValueField, string dataTextField)
		{
			if (data == null)
			{
				combox.DataSource = null;
			}
			else
			{
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)data;
				DataRow dataRow = dataTable.NewRow();
				dataRow[dataTextField] = "--- Chọn ---";
				dataRow[dataValueField] = "-1";
				dataTable.Rows.InsertAt(dataRow, 0);
				if (combox != null)
				{
					combox.DataSource = dataTable;
					combox.ValueMember = dataValueField;
					combox.DisplayMember = dataTextField;
				}
			}
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0001EDFC File Offset: 0x0001CFFC
		public static void BindDataCombox(ComboBox combox, object data, string dataValueField, string dataTextField, string SelectItem, bool AddDefaultIfNoData)
		{
			if (data == null)
			{
				combox.DataSource = null;
			}
			else
			{
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)data;
				if (AddDefaultIfNoData)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow[dataTextField] = SelectItem;
					dataRow[dataValueField] = -1;
					dataTable.Rows.InsertAt(dataRow, 0);
				}
				else if (dataTable.Rows.Count > 1)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow[dataTextField] = SelectItem;
					dataRow[dataValueField] = -1;
					dataTable.Rows.InsertAt(dataRow, 0);
				}
				if (combox != null)
				{
					combox.DataSource = dataTable;
					combox.ValueMember = dataValueField;
					combox.DisplayMember = dataTextField;
				}
			}
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0001EED0 File Offset: 0x0001D0D0
		public static void BindDataCombox(ComboBox combox, object data, string dataValueField, string dataTextField, string SelectItem, bool AddDefaultIfNoData, bool NoAddIfMorethan2Items)
		{
			if (data == null)
			{
				combox.DataSource = null;
			}
			else
			{
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)data;
				if (AddDefaultIfNoData)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow[dataTextField] = SelectItem;
					dataRow[dataValueField] = -1;
					dataTable.Rows.InsertAt(dataRow, 0);
				}
				else if (dataTable.Rows.Count > 1)
				{
					if (!NoAddIfMorethan2Items)
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow[dataTextField] = SelectItem;
						dataRow[dataValueField] = -1;
						dataTable.Rows.InsertAt(dataRow, 0);
					}
				}
				if (combox != null)
				{
					combox.DataSource = dataTable;
					combox.ValueMember = dataValueField;
					combox.DisplayMember = dataTextField;
				}
			}
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0001EFAC File Offset: 0x0001D1AC
		public static void BindDataCombobox(UIComboBox objCombobox, object data, string dataValueField, string dataTextField)
		{
			try
			{
				if (data != null)
				{
					DataTable dataTable = new DataTable();
					dataTable = (DataTable)data;
					if (dataTable.Columns.Count > 0 && dataTable.Columns.Contains(dataTextField) && dataTable.Columns.Contains(dataValueField))
					{
						objCombobox.DataSource = dataTable;
						objCombobox.ValueMember = dataValueField;
						objCombobox.DisplayMember = dataTextField;
						if (objCombobox.Items.Count > 0)
						{
							objCombobox.SelectedIndex = 0;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0001F058 File Offset: 0x0001D258
		public static void BindDataCombobox(UIComboBox objCombobox, object data, string dataValueField, string dataTextField, string defaultItem, bool AddDefaultIfNoData, bool NoAddIfMorethan2Items)
		{
			try
			{
				if (data != null)
				{
					DataTable dataTable = new DataTable();
					dataTable = (DataTable)data;
					if (dataTable.Columns.Count > 0 && dataTable.Columns.Contains(dataTextField) && dataTable.Columns.Contains(dataValueField))
					{
						if (AddDefaultIfNoData)
						{
							DataRow dataRow = dataTable.NewRow();
							dataRow[dataTextField] = defaultItem;
							dataRow[dataValueField] = -1;
							dataTable.Rows.InsertAt(dataRow, 0);
						}
						else if (dataTable.Rows.Count > 1)
						{
							if (!NoAddIfMorethan2Items)
							{
								DataRow dataRow = dataTable.NewRow();
								dataRow[dataTextField] = defaultItem;
								dataRow[dataValueField] = -1;
								dataTable.Rows.InsertAt(dataRow, 0);
							}
						}
						objCombobox.DataSource = dataTable;
						objCombobox.ValueMember = dataValueField;
						objCombobox.DisplayMember = dataTextField;
						if (objCombobox.Items.Count > 0)
						{
							objCombobox.SelectedIndex = 0;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0001F19C File Offset: 0x0001D39C
		public static void BindDataCombobox(UIComboBox objCombobox, object data, string dataValueField, string dataTextField, string defaultItem, bool AddDefaultIfNoData)
		{
			try
			{
				if (data != null)
				{
					DataTable dataTable = new DataTable();
					dataTable = (DataTable)data;
					if (dataTable.Columns.Count > 0 && dataTable.Columns.Contains(dataTextField) && dataTable.Columns.Contains(dataValueField))
					{
						if (AddDefaultIfNoData)
						{
							DataRow dataRow = dataTable.NewRow();
							dataRow[dataTextField] = defaultItem;
							dataRow[dataValueField] = -1;
							dataTable.Rows.InsertAt(dataRow, 0);
						}
						else if (dataTable.Rows.Count > 1)
						{
							DataRow dataRow = dataTable.NewRow();
							dataRow[dataTextField] = defaultItem;
							dataRow[dataValueField] = -1;
							dataTable.Rows.InsertAt(dataRow, 0);
						}
						objCombobox.DataSource = dataTable;
						objCombobox.ValueMember = dataValueField;
						objCombobox.DisplayMember = dataTextField;
						if (objCombobox.Items.Count > 0)
						{
							objCombobox.SelectedIndex = 0;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0001F2D8 File Offset: 0x0001D4D8
		public static void BindDataCombobox(UIComboBox objCombobox, DataTable data, string dataValueField, string dataTextField, string defaultItem, bool AddDefaultIfNoData)
		{
			try
			{
				if (data != null)
				{
					DataTable dataTable = new DataTable();
					dataTable = data.Copy();
					if (dataTable.Columns.Count > 0 && dataTable.Columns.Contains(dataTextField) && dataTable.Columns.Contains(dataValueField))
					{
						if (AddDefaultIfNoData)
						{
							DataRow dataRow = dataTable.NewRow();
							dataRow[dataTextField] = defaultItem;
							dataRow[dataValueField] = -1;
							dataTable.Rows.InsertAt(dataRow, 0);
						}
						else if (dataTable.Rows.Count > 1)
						{
							DataRow dataRow = dataTable.NewRow();
							dataRow[dataTextField] = defaultItem;
							dataRow[dataValueField] = -1;
							dataTable.Rows.InsertAt(dataRow, 0);
						}
						objCombobox.DataSource = dataTable;
						objCombobox.ValueMember = dataValueField;
						objCombobox.DisplayMember = dataTextField;
						if (objCombobox.Items.Count > 0)
						{
							objCombobox.SelectedIndex = 0;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0001F414 File Offset: 0x0001D614
		public static void BindDataCombobox(ComboBox objCombobox, object data, string dataValueField, string dataTextField, string defaultItem, bool AddDefaultIfNoData)
		{
			try
			{
				if (data != null)
				{
					DataTable dataTable = new DataTable();
					dataTable = (DataTable)data;
					if (dataTable.Columns.Count > 0 && dataTable.Columns.Contains(dataTextField) && dataTable.Columns.Contains(dataValueField))
					{
						if (AddDefaultIfNoData)
						{
							DataRow dataRow = dataTable.NewRow();
							dataRow[dataTextField] = defaultItem;
							dataRow[dataValueField] = -1;
							dataTable.Rows.InsertAt(dataRow, 0);
						}
						else if (dataTable.Rows.Count > 1)
						{
							DataRow dataRow = dataTable.NewRow();
							dataRow[dataTextField] = defaultItem;
							dataRow[dataValueField] = -1;
							dataTable.Rows.InsertAt(dataRow, 0);
						}
						objCombobox.DataSource = dataTable;
						objCombobox.ValueMember = dataValueField;
						objCombobox.DisplayMember = dataTextField;
						if (objCombobox.Items.Count > 0)
						{
							objCombobox.SelectedIndex = 0;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0001F550 File Offset: 0x0001D750
		public static void BindDataCombobox_Basic(UIComboBox objCombobox, object data, string dataValueField, string dataTextField)
		{
			DataTable dataSource = new DataTable();
			dataSource = (DataTable)data;
			objCombobox.DataSource = dataSource;
			objCombobox.ValueMember = dataValueField;
			objCombobox.DisplayMember = dataTextField;
			if (objCombobox.Items.Count > 0)
			{
				objCombobox.SelectedIndex = 0;
			}
			else
			{
				objCombobox.SelectedIndex = -1;
			}
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0001F5AC File Offset: 0x0001D7AC
		public static void BindDataCombobox(ComboBox objCombobox, object data, string dataValueField, string dataTextField)
		{
			DataTable dataSource = new DataTable();
			dataSource = (DataTable)data;
			objCombobox.DataSource = dataSource;
			objCombobox.ValueMember = dataValueField;
			objCombobox.DisplayMember = dataTextField;
			if (objCombobox.Items.Count > 0)
			{
				objCombobox.SelectedIndex = 0;
			}
			else
			{
				objCombobox.SelectedIndex = -1;
			}
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0001F608 File Offset: 0x0001D808
		public static void BindDataCombox_CheckItem(UIComboBox objCombobox, object data, string dataValueField, string dataTextField, string SelectItem)
		{
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)data;
			if (dataTable.Rows.Count > 0)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow[dataTextField] = SelectItem;
				dataRow[dataValueField] = -1;
				dataTable.Rows.InsertAt(dataRow, 0);
			}
			objCombobox.DataSource = data;
			objCombobox.ValueMember = dataValueField;
			objCombobox.DisplayMember = dataTextField;
			if (objCombobox.Items.Count > 0)
			{
				objCombobox.SelectedIndex = 0;
			}
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0001F69C File Offset: 0x0001D89C
		public static void BindDataComboxDefaultView(Control control, DataTable data, bool TrueDefaultView, string dataValueField, string dataTextField, string SelectItem)
		{
			if (TrueDefaultView)
			{
				if (typeof(ListControl).IsInstanceOfType(control))
				{
					ComboBox comboBox = control as ComboBox;
					DataTable dataTable = new DataTable();
					DataRow dataRow = dataTable.NewRow();
					dataRow[dataTextField] = SelectItem;
					dataRow[dataValueField] = "-1";
					dataTable.Rows.InsertAt(dataRow, 0);
					if (comboBox != null)
					{
						comboBox.DataSource = data.DefaultView;
						comboBox.ValueMember = dataValueField;
						comboBox.DisplayMember = dataTextField;
					}
				}
			}
			else if (typeof(ListControl).IsInstanceOfType(control))
			{
				ComboBox comboBox = control as ComboBox;
				DataTable dataTable = new DataTable();
				DataRow dataRow = data.NewRow();
				dataRow[dataTextField] = "--- Chọn ---";
				dataRow[dataValueField] = "0";
				data.Rows.InsertAt(dataRow, 0);
				if (comboBox != null)
				{
					comboBox.DataSource = data.DefaultView;
					comboBox.ValueMember = dataValueField;
					comboBox.DisplayMember = dataTextField;
				}
			}
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0001F7B9 File Offset: 0x0001D9B9
		public static void BindData(Control control, object data)
		{
			DataBinding.BindData(control, data, null, null);
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0001F7C8 File Offset: 0x0001D9C8
		public static int GetValueFromCheckListBoxControl(object rowView, string displayValue)
		{
			int result = 0;
			if ((DataRowView)rowView != null)
			{
				result = (int)Convert.ToInt16(((DataRowView)rowView).Row[displayValue].ToString());
			}
			return result;
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0001F808 File Offset: 0x0001DA08
		public static int GetValueFromCheckListBoxControl(object rowView, string displayValue, int index)
		{
			int result = 0;
			if ((DataRowView)rowView != null)
			{
				result = (int)Convert.ToInt16(((DataRowView)rowView).Row[displayValue].ToString());
			}
			return result;
		}
	}
}
