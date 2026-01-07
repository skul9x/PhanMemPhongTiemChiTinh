using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;

namespace SubSonic
{
	/// <summary>
	/// Abstract class for handling collections of AbstractRecord objects
	/// </summary>
	/// <typeparam name="ItemType">The ActiveRecord or ReadOnlyRecord derived type</typeparam>
	/// <typeparam name="ListType">The ActiveList or ReadOnlyList derived type</typeparam>
	// Token: 0x0200004D RID: 77
	[Serializable]
	public abstract class AbstractList<ItemType, ListType> : BindingListEx<ItemType>, ITypedList, IAbstractList where ItemType : RecordBase<ItemType>, new() where ListType : AbstractList<ItemType, ListType>, new()
	{
		/// <summary>
		/// Gets or sets the name of the provider.
		/// </summary>
		/// <value>The name of the provider.</value>
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060003DD RID: 989 RVA: 0x000107A8 File Offset: 0x0000E9A8
		// (set) Token: 0x060003DE RID: 990 RVA: 0x000107B0 File Offset: 0x0000E9B0
		public string ProviderName
		{
			get
			{
				return this._providerName;
			}
			set
			{
				this._providerName = value;
			}
		}

		/// <summary>
		/// Standard sort via ApplySortCore
		/// </summary>
		/// <param name="columnName">Name of the column to sort by</param>
		/// <param name="ascending">If set to <c>true</c> and ascending sort is performed. If set to <c>false</c>, the sort is descending</param>
		// Token: 0x060003DF RID: 991 RVA: 0x000107BC File Offset: 0x0000E9BC
		public void Sort(string columnName, bool ascending)
		{
			if (!string.IsNullOrEmpty(columnName))
			{
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(Activator.CreateInstance<ItemType>());
				PropertyDescriptor prop = properties.Find(columnName, false);
				ListSortDirection direction = ListSortDirection.Descending;
				if (ascending)
				{
					direction = ListSortDirection.Ascending;
				}
				this.ApplySortCore(prop, direction);
			}
		}

		/// <summary>
		/// Loads the collection and leaves the IDataReader open.
		/// </summary>
		/// <param name="dataReader">The data reader.</param>
		// Token: 0x060003E0 RID: 992 RVA: 0x000107FC File Offset: 0x0000E9FC
		public void Load(IDataReader dataReader)
		{
			while (dataReader.Read())
			{
				ItemType item = Activator.CreateInstance<ItemType>();
				item.Load(dataReader);
				base.Add(item);
			}
		}

		/// <summary>
		/// Loads the collection by iterating through the rows in the supplied DataTable.
		/// </summary>
		/// <param name="dataTable">The data table.</param>
		// Token: 0x060003E1 RID: 993 RVA: 0x00010830 File Offset: 0x0000EA30
		public void Load(DataTable dataTable)
		{
			foreach (object obj in dataTable.Rows)
			{
				DataRow dr = (DataRow)obj;
				ItemType item = Activator.CreateInstance<ItemType>();
				item.Load(dr);
				base.Add(item);
			}
		}

		/// <summary>
		/// Loads the collection and closes the IDataReader.
		/// </summary>
		/// <param name="dataReader">The data reader.</param>
		// Token: 0x060003E2 RID: 994 RVA: 0x000108A0 File Offset: 0x0000EAA0
		public void LoadAndCloseReader(IDataReader dataReader)
		{
			try
			{
				this.Load(dataReader);
				dataReader.Close();
			}
			finally
			{
				if (dataReader != null)
				{
					dataReader.Dispose();
				}
			}
		}

		/// <summary>
		/// Returns the name of the list.
		/// </summary>
		/// <param name="listAccessors">An array of <see cref="T:System.ComponentModel.PropertyDescriptor" /> objects, for which the list name is returned. This can be null.</param>
		/// <returns>The name of the list.</returns>
		// Token: 0x060003E3 RID: 995 RVA: 0x000108D8 File Offset: 0x0000EAD8
		public string GetListName(PropertyDescriptor[] listAccessors)
		{
			return string.Empty;
		}

		/// <summary>
		/// Returns the <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> that represents the properties on each item used to bind data.
		/// </summary>
		/// <param name="listAccessors">An array of <see cref="T:System.ComponentModel.PropertyDescriptor" /> objects to find in the collection as bindable. This can be null.</param>
		/// <returns>
		/// The <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> that represents the properties on each item used to bind data.
		/// </returns>
		// Token: 0x060003E4 RID: 996 RVA: 0x000108DF File Offset: 0x0000EADF
		public PropertyDescriptorCollection GetItemProperties(PropertyDescriptor[] listAccessors)
		{
			return AbstractList<ItemType, ListType>.GetPropertyDescriptors(typeof(ItemType));
		}

		/// <summary>
		/// Finds the first record matching the key
		/// </summary>
		/// <param name="columnName">Name of the column to find in</param>
		/// <param name="key">Key to search for</param>
		/// <returns></returns>
		// Token: 0x060003E5 RID: 997 RVA: 0x000108F0 File Offset: 0x0000EAF0
		public int Find(string columnName, object key)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(Activator.CreateInstance<ItemType>());
			PropertyDescriptor prop = properties.Find(columnName, false);
			return this.FindCore(prop, key);
		}

		/// <summary>
		/// Gets the property descriptors. Used to evaluate the suitability 
		/// of properties on the passed type for data binding
		/// </summary>
		/// <param name="typeOfObject">The type of object to return property descriptors for</param>
		/// <returns></returns>
		// Token: 0x060003E6 RID: 998 RVA: 0x00010920 File Offset: 0x0000EB20
		private static PropertyDescriptorCollection GetPropertyDescriptors(Type typeOfObject)
		{
			Attribute[] attributes = new Attribute[]
			{
				new BindableAttribute(true)
			};
			return TypeDescriptor.GetProperties(typeOfObject, attributes);
		}

		/// <summary>
		/// Returns the collection's items in a DataTable.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060003E7 RID: 999 RVA: 0x00010948 File Offset: 0x0000EB48
		public DataTable ToDataTable()
		{
			DataTable dataTable = new DataTable();
			ItemType itemType = Activator.CreateInstance<ItemType>();
			dataTable.TableName = itemType.TableName;
			TableSchema.TableColumnSettingCollection columnSettings = itemType.GetColumnSettings();
			foreach (TableSchema.TableColumnSetting tableColumnSetting in columnSettings)
			{
				DataColumn dataColumn = new DataColumn(tableColumnSetting.ColumnName);
				TableSchema.TableColumn column = itemType.GetSchema().GetColumn(tableColumnSetting.ColumnName);
				if (column != null)
				{
					dataColumn.DataType = column.GetPropertyType();
					dataColumn.Caption = column.DisplayName;
					dataColumn.AllowDBNull = column.IsNullable;
				}
				dataTable.Columns.Add(dataColumn);
			}
			foreach (ItemType itemType2 in this)
			{
				itemType2.CopyTo(dataTable);
			}
			return dataTable;
		}

		/// <summary>
		/// Checks the logical delete, suppressing results flagged as deleted as determined by
		/// the existence of columns named "deleted" or "isdeleted".
		/// </summary>
		/// <param name="q">The query to be to perform the logical delete on.</param>
		// Token: 0x060003E8 RID: 1000 RVA: 0x00010A64 File Offset: 0x0000EC64
		protected static void CheckLogicalDelete(Query q)
		{
			q.CheckLogicalDelete();
		}

		/// <summary>
		/// Populates the existing collection by cloning each item from the passed list.
		/// </summary>
		/// <param name="copyInstance">The copy instance.</param>
		// Token: 0x060003E9 RID: 1001 RVA: 0x00010A6C File Offset: 0x0000EC6C
		public void CopyFrom(AbstractList<ItemType, ListType> copyInstance)
		{
			foreach (ItemType itemType in copyInstance)
			{
				ItemType item = itemType.Clone();
				base.Add(item);
			}
		}

		/// <summary>
		/// Populates the passed collection by cloning each item from the existing list.
		/// </summary>
		/// <param name="copyInstance">The copy instance.</param>
		// Token: 0x060003EA RID: 1002 RVA: 0x00010AC4 File Offset: 0x0000ECC4
		public void CopyTo(AbstractList<ItemType, ListType> copyInstance)
		{
			foreach (ItemType itemType in this)
			{
				ItemType item = itemType.Clone();
				copyInstance.Add(item);
			}
		}

		/// <summary>
		/// Clones this instance.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060003EB RID: 1003 RVA: 0x00010B1C File Offset: 0x0000ED1C
		public ListType Clone()
		{
			ListType result = Activator.CreateInstance<ListType>();
			foreach (ItemType itemType in this)
			{
				ItemType item = itemType.Clone();
				result.Add(item);
			}
			return result;
		}

		/// <summary>
		/// Marks the collection for an ascending sort by the passed column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x060003EC RID: 1004 RVA: 0x00010B80 File Offset: 0x0000ED80
		public ListType OrderByAsc(string columnName)
		{
			this.orderByCollection.Add(OrderBy.Asc(columnName));
			return this as ListType;
		}

		/// <summary>
		/// Marks the collection for an descending sort by the passed column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x060003ED RID: 1005 RVA: 0x00010B9E File Offset: 0x0000ED9E
		public ListType OrderByDesc(string columnName)
		{
			this.orderByCollection.Add(OrderBy.Desc(columnName));
			return this as ListType;
		}

		/// <summary>
		/// Adds the passed Where clause as a collection load condition.
		/// </summary>
		/// <param name="where">The where.</param>
		/// <returns></returns>
		// Token: 0x060003EE RID: 1006 RVA: 0x00010BBC File Offset: 0x0000EDBC
		public ListType Where(Where where)
		{
			this.wheres.Add(where);
			return this as ListType;
		}

		/// <summary>
		/// Adds the passed column and value as a Where clause for collection loading.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="value">The value.</param>
		/// <returns></returns>
		// Token: 0x060003EF RID: 1007 RVA: 0x00010BD5 File Offset: 0x0000EDD5
		public ListType Where(string columnName, object value)
		{
			if (value != DBNull.Value && value != null)
			{
				return this.Where(columnName, Comparison.Equals, value);
			}
			return this.Where(columnName, Comparison.Is, DBNull.Value);
		}

		/// <summary>
		/// Adds the passed column, comparision type, and value as a Where clause for collection loading.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="comp">The comp.</param>
		/// <param name="value">The value.</param>
		/// <returns></returns>
		// Token: 0x060003F0 RID: 1008 RVA: 0x00010BFC File Offset: 0x0000EDFC
		public ListType Where(string columnName, Comparison comp, object value)
		{
			this.Where(new Where
			{
				ColumnName = columnName,
				Comparison = comp,
				ParameterValue = value
			});
			return this as ListType;
		}

		/// <summary>
		/// Adds a date specific Where condition, limiting results to date values between the passed dates
		/// on the specfied column
		/// </summary>
		/// <param name="columnName">Name of the date column to evaluate for date matches</param>
		/// <param name="dateStart">Lower date boundary for inclusion in the collection</param>
		/// <param name="dateEnd">Upper date boundary for inclusion in the collection</param>
		/// <returns></returns>
		// Token: 0x060003F1 RID: 1009 RVA: 0x00010C38 File Offset: 0x0000EE38
		public ListType BetweenAnd(string columnName, DateTime dateStart, DateTime dateEnd)
		{
			BetweenAnd betweenAnd = new BetweenAnd();
			betweenAnd.ColumnName = columnName;
			betweenAnd.StartDate = dateStart;
			betweenAnd.EndDate = dateEnd;
			betweenAnd.StartParameterName = "start" + columnName;
			betweenAnd.EndParameterName = "end" + columnName;
			this.betweens.Add(betweenAnd);
			return this as ListType;
		}

		/// <summary>
		/// Loads the collection using any specified conditional operators.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060003F2 RID: 1010 RVA: 0x00010C9C File Offset: 0x0000EE9C
		public ListType Load()
		{
			ItemType itemType = Activator.CreateInstance<ItemType>();
			Query query = new Query(itemType.GetSchema());
			AbstractList<ItemType, ListType>.CheckLogicalDelete(query);
			foreach (Where where in this.wheres)
			{
				query.AddWhere(where);
			}
			foreach (BetweenAnd between in this.betweens)
			{
				query.AddBetweenAnd(between);
			}
			query.OrderByCollection = this.orderByCollection;
			ListType result;
			using (IDataReader dataReader = query.ExecuteReader())
			{
				this.LoadAndCloseReader(dataReader);
				result = (this as ListType);
			}
			return result;
		}

		// Token: 0x0400023F RID: 575
		private string _providerName;

		// Token: 0x04000240 RID: 576
		protected List<BetweenAnd> betweens = new List<BetweenAnd>();

		// Token: 0x04000241 RID: 577
		protected OrderByCollection orderByCollection = new OrderByCollection();

		/// <summary>
		///
		/// </summary>
		// Token: 0x04000242 RID: 578
		protected List<Where> wheres = new List<Where>();
	}
}
