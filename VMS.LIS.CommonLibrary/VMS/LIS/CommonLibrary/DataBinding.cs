using System;
using System.Data;
using System.Windows.Forms;
using Janus.Windows.EditControls;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200003F RID: 63
	public static class DataBinding
	{
		// Token: 0x060001F8 RID: 504 RVA: 0x00012C70 File Offset: 0x00010E70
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

		// Token: 0x060001F9 RID: 505 RVA: 0x00012CFC File Offset: 0x00010EFC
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

		// Token: 0x060001FA RID: 506 RVA: 0x00012E38 File Offset: 0x00011038
		public static void BindData(UIComboBox objCombobox, object data, string dataValueField, string dataTextField)
		{
			DataTable dataSource = new DataTable();
			dataSource = (DataTable)data;
			objCombobox.DataSource = dataSource;
			objCombobox.ValueMember = dataValueField;
			objCombobox.DisplayMember = dataTextField;
			objCombobox.SelectedIndex = 0;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00012E74 File Offset: 0x00011074
		public static void BindDataCombox(Control control, object data, string dataValueField, string dataTextField)
		{
			if (typeof(ListControl).IsInstanceOfType(control))
			{
				ComboBox comboBox = control as ComboBox;
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)data;
				DataRow dataRow = dataTable.NewRow();
				dataRow[dataTextField] = "--- Chọn ---";
				dataRow[dataValueField] = "-1";
				dataTable.Rows.InsertAt(dataRow, 0);
				if (comboBox != null)
				{
					comboBox.DataSource = dataTable;
					comboBox.ValueMember = dataValueField;
					comboBox.DisplayMember = dataTextField;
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

		// Token: 0x060001FC RID: 508 RVA: 0x00012F44 File Offset: 0x00011144
		public static void BindDataCombox(Control control, object data, string dataValueField, string dataTextField, string SelectItem)
		{
			if (typeof(ListControl).IsInstanceOfType(control))
			{
				ComboBox comboBox = control as ComboBox;
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)data;
				DataRow dataRow = dataTable.NewRow();
				dataRow[dataTextField] = SelectItem;
				dataRow[dataValueField] = -1;
				dataTable.Rows.InsertAt(dataRow, 0);
				if (comboBox != null)
				{
					comboBox.DataSource = dataTable;
					comboBox.ValueMember = dataValueField;
					comboBox.DisplayMember = dataTextField;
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

		// Token: 0x060001FD RID: 509 RVA: 0x00013010 File Offset: 0x00011210
		public static void BindDataCombox(UIComboBox objCombobox, object data, string dataValueField, string dataTextField)
		{
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)data;
			DataRow dataRow = dataTable.NewRow();
			dataRow[dataTextField] = "---Chọn";
			dataRow[dataValueField] = -1;
			dataTable.Rows.InsertAt(dataRow, 0);
			objCombobox.DataSource = dataTable;
			objCombobox.ValueMember = dataValueField;
			objCombobox.DisplayMember = dataTextField;
			objCombobox.SelectedIndex = 0;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0001307C File Offset: 0x0001127C
		public static void BindDataCombox(UIComboBox objCombobox, object data, string dataValueField, string dataTextField, string SelectItem)
		{
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)data;
			DataRow dataRow = dataTable.NewRow();
			dataRow[dataTextField] = SelectItem;
			dataRow[dataValueField] = -1;
			dataTable.Rows.InsertAt(dataRow, 0);
			objCombobox.DataSource = data;
			objCombobox.ValueMember = dataValueField;
			objCombobox.DisplayMember = dataTextField;
			objCombobox.SelectedIndex = 0;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x000130E4 File Offset: 0x000112E4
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

		// Token: 0x06000200 RID: 512 RVA: 0x00013201 File Offset: 0x00011401
		public static void BindData(Control control, object data)
		{
			DataBinding.BindData(control, data, null, null);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00013210 File Offset: 0x00011410
		public static int GetValueFromCheckListBoxControl(object rowView, string displayValue)
		{
			int result = 0;
			if ((DataRowView)rowView != null)
			{
				result = (int)Convert.ToInt16(((DataRowView)rowView).Row[displayValue].ToString());
			}
			return result;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00013250 File Offset: 0x00011450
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
