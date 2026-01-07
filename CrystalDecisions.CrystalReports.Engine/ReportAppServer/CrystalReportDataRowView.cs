using System;
using System.ComponentModel;
using System.Data;
using System.Text;

namespace CrystalDecisions.ReportAppServer
{
	// Token: 0x0200008B RID: 139
	public class CrystalReportDataRowView : ICustomTypeDescriptor, IEditableObject, IDataErrorInfo
	{
		// Token: 0x06000640 RID: 1600 RVA: 0x0001E9BF File Offset: 0x0001D9BF
		internal CrystalReportDataRowView(CrystalReportDataView reportDataView, object objDataRowView)
		{
			this.m_dataRowView = (DataRowView)objDataRowView;
			this.m_reportDataView = reportDataView;
		}

		// Token: 0x1700021D RID: 541
		public object this[int index]
		{
			get
			{
				return this.DataRowView[index];
			}
			set
			{
				this.DataRowView[index] = value;
			}
		}

		// Token: 0x1700021E RID: 542
		public object this[string index]
		{
			get
			{
				return this.DataRowView[index];
			}
			set
			{
				this.DataRowView[index] = value;
			}
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0001EA5C File Offset: 0x0001DA5C
		public override string ToString()
		{
			int count = this.m_dataRowView.DataView.Table.Columns.Count;
			object[] array = new object[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = this.m_dataRowView[i];
			}
			return this.m_reportDataView.FormatCellData(array);
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0001EAC4 File Offset: 0x0001DAC4
		public static explicit operator DataRowView(CrystalReportDataRowView rptDataRowView)
		{
			return rptDataRowView.DataRowView;
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x0001EADC File Offset: 0x0001DADC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public DataRowView DataRowView
		{
			get
			{
				return this.m_dataRowView;
			}
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0001EAF4 File Offset: 0x0001DAF4
		public virtual AttributeCollection GetAttributes()
		{
			return ((ICustomTypeDescriptor)this.m_dataRowView).GetAttributes();
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0001EB14 File Offset: 0x0001DB14
		public virtual string GetClassName()
		{
			return ((ICustomTypeDescriptor)this.m_dataRowView).GetClassName();
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0001EB34 File Offset: 0x0001DB34
		public virtual string GetComponentName()
		{
			return ((ICustomTypeDescriptor)this.m_dataRowView).GetComponentName();
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0001EB54 File Offset: 0x0001DB54
		public virtual TypeConverter GetConverter()
		{
			return ((ICustomTypeDescriptor)this.m_dataRowView).GetConverter();
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0001EB74 File Offset: 0x0001DB74
		public virtual EventDescriptor GetDefaultEvent()
		{
			return ((ICustomTypeDescriptor)this.m_dataRowView).GetDefaultEvent();
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0001EB94 File Offset: 0x0001DB94
		public virtual PropertyDescriptor GetDefaultProperty()
		{
			return ((ICustomTypeDescriptor)this.m_dataRowView).GetDefaultProperty();
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0001EBB4 File Offset: 0x0001DBB4
		public virtual object GetEditor(Type editorBaseType)
		{
			return ((ICustomTypeDescriptor)this.m_dataRowView).GetEditor(editorBaseType);
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0001EBD4 File Offset: 0x0001DBD4
		public virtual EventDescriptorCollection GetEvents()
		{
			return ((ICustomTypeDescriptor)this.m_dataRowView).GetEvents();
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0001EBF4 File Offset: 0x0001DBF4
		public virtual EventDescriptorCollection GetEvents(Attribute[] attributes)
		{
			return ((ICustomTypeDescriptor)this.m_dataRowView).GetEvents(attributes);
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0001EC14 File Offset: 0x0001DC14
		public virtual PropertyDescriptorCollection GetProperties()
		{
			return this.GetPropertyDescriptorCollection();
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0001EC2C File Offset: 0x0001DC2C
		public virtual PropertyDescriptorCollection GetProperties(Attribute[] attributes)
		{
			return this.GetPropertyDescriptorCollection();
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0001EC44 File Offset: 0x0001DC44
		protected PropertyDescriptorCollection GetPropertyDescriptorCollection()
		{
			PropertyDescriptorCollection propertyDescriptorCollection;
			if (this.m_propertyDescriptorCollection != null)
			{
				propertyDescriptorCollection = this.m_propertyDescriptorCollection;
			}
			else
			{
				int count = this.m_dataRowView.DataView.Table.Columns.Count;
				int count2 = this.m_dataRowView.DataView.Table.ChildRelations.Count;
				PropertyDescriptor[] array = new PropertyDescriptor[count + count2];
				for (int i = 0; i < count; i++)
				{
					array[i] = new ReportDataColumnPropertyDescriptor(this.m_dataRowView.DataView.Table.Columns[i]);
				}
				for (int i = 0; i < count2; i++)
				{
					array[count + i] = new ReportDataRelationPropertyDescriptor(this.m_dataRowView.DataView.Table.ChildRelations[i]);
				}
				this.m_propertyDescriptorCollection = new PropertyDescriptorCollection(array);
				propertyDescriptorCollection = this.m_propertyDescriptorCollection;
			}
			return propertyDescriptorCollection;
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x0001ED38 File Offset: 0x0001DD38
		public virtual object GetPropertyOwner(PropertyDescriptor pd)
		{
			return ((ICustomTypeDescriptor)this.m_dataRowView).GetPropertyOwner(pd);
		}

		// Token: 0x17000220 RID: 544
		string IDataErrorInfo.this[string colName]
		{
			get
			{
				return ((IDataErrorInfo)this.m_dataRowView)[colName];
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x0001ED78 File Offset: 0x0001DD78
		public virtual string Error
		{
			get
			{
				return ((IDataErrorInfo)this.m_dataRowView).Error;
			}
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x0001ED95 File Offset: 0x0001DD95
		public virtual void BeginEdit()
		{
			this.m_dataRowView.BeginEdit();
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x0001EDA4 File Offset: 0x0001DDA4
		public virtual void CancelEdit()
		{
			this.m_dataRowView.CancelEdit();
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x0001EDB3 File Offset: 0x0001DDB3
		public virtual void EndEdit()
		{
			this.m_dataRowView.EndEdit();
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x0001EDC4 File Offset: 0x0001DDC4
		internal object GetColumnValue(DataColumn column)
		{
			return this.m_dataRowView.Row[column, DataRowVersion.Default];
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0001EDEC File Offset: 0x0001DDEC
		internal void SetColumnValue(DataColumn column, object value)
		{
			this.m_dataRowView.Row[column] = value;
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x0001EE04 File Offset: 0x0001DE04
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual CrystalReportDataView Rows
		{
			get
			{
				if (this.m_childReportDataView == null)
				{
					this.m_childReportDataView = CrystalReportDataView.CreateChild(this.m_reportDataView);
					((ISupportInitialize)this.m_childReportDataView).BeginInit();
					string groupPath = this.BuildNodePath();
					this.m_childReportDataView.GroupPath = groupPath;
					((ISupportInitialize)this.m_childReportDataView).EndInit();
				}
				return this.m_childReportDataView;
			}
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x0001EE6C File Offset: 0x0001DE6C
		private string BuildNodePath()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string groupNameFromRow = CrystalReportDataRowView.GetGroupNameFromRow(this.m_dataRowView);
			string groupPath = this.m_reportDataView.GroupPath;
			if (groupPath == null || groupPath.Length <= 0)
			{
				stringBuilder.Append('/');
			}
			else
			{
				stringBuilder.Append(groupPath);
				stringBuilder.Append('/');
			}
			stringBuilder.Append(groupNameFromRow);
			return stringBuilder.ToString();
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x0001EEE8 File Offset: 0x0001DEE8
		internal static string GetGroupNameFromRow(DataRowView dataRowView)
		{
			string result = "";
			if (dataRowView != null)
			{
				PropertyDescriptorCollection properties = ((ICustomTypeDescriptor)dataRowView).GetProperties();
				if (properties.Count > 0)
				{
					object obj = dataRowView[0];
					if (obj != null)
					{
						result = obj.ToString();
					}
				}
			}
			return result;
		}

		// Token: 0x04000454 RID: 1108
		private CrystalReportDataView m_reportDataView = null;

		// Token: 0x04000455 RID: 1109
		private DataRowView m_dataRowView = null;

		// Token: 0x04000456 RID: 1110
		private PropertyDescriptorCollection m_propertyDescriptorCollection = null;

		// Token: 0x04000457 RID: 1111
		private CrystalReportDataView m_childReportDataView = null;
	}
}
