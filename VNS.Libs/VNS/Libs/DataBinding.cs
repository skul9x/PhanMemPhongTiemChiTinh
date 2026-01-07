using System;
using System.Data;
using System.Windows.Forms;
using Janus.Windows.EditControls;

namespace VNS.Libs
{
	// Token: 0x02000038 RID: 56
	public static class DataBinding
	{
		// Token: 0x060001D3 RID: 467 RVA: 0x00013220 File Offset: 0x00011420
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

		// Token: 0x060001D4 RID: 468 RVA: 0x000132AC File Offset: 0x000114AC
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

		// Token: 0x060001D5 RID: 469 RVA: 0x00013318 File Offset: 0x00011518
		public static void BindDataNotSelectIndex(UIComboBox objCombobox, object data, string dataValueField, string dataTextField)
		{
			DataTable dataSource = new DataTable();
			dataSource = (DataTable)data;
			objCombobox.DataSource = dataSource;
			objCombobox.ValueMember = dataValueField;
			objCombobox.DisplayMember = dataTextField;
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0001334C File Offset: 0x0001154C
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

		// Token: 0x060001D7 RID: 471 RVA: 0x000133D0 File Offset: 0x000115D0
		public static void BindDataCombox(ComboBox combox, object data, string dataValueField, string dataTextField, string SelectItem)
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
				dataRow[dataTextField] = SelectItem;
				dataRow[dataValueField] = -1;
				dataTable.Rows.InsertAt(dataRow, 0);
				if (combox != null)
				{
					combox.DataSource = dataTable;
					combox.ValueMember = dataValueField;
					combox.DisplayMember = dataTextField;
				}
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00013450 File Offset: 0x00011650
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

		// Token: 0x060001D9 RID: 473 RVA: 0x0001358C File Offset: 0x0001178C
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

		// Token: 0x060001DA RID: 474 RVA: 0x000136C8 File Offset: 0x000118C8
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

		// Token: 0x060001DB RID: 475 RVA: 0x00013724 File Offset: 0x00011924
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

		// Token: 0x060001DC RID: 476 RVA: 0x00013780 File Offset: 0x00011980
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

		// Token: 0x060001DD RID: 477 RVA: 0x00013814 File Offset: 0x00011A14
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

		// Token: 0x060001DE RID: 478 RVA: 0x00013931 File Offset: 0x00011B31
		public static void BindData(Control control, object data)
		{
			DataBinding.BindData(control, data, null, null);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00013940 File Offset: 0x00011B40
		public static int GetValueFromCheckListBoxControl(object rowView, string displayValue)
		{
			int result = 0;
			if ((DataRowView)rowView != null)
			{
				result = (int)Convert.ToInt16(((DataRowView)rowView).Row[displayValue].ToString());
			}
			return result;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00013980 File Offset: 0x00011B80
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
