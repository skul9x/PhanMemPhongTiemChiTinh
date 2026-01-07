using System;
using System.Collections.Generic;
using System.Data;

namespace SubSonic
{
	/// <summary>
	/// Internal class supporting the sorting of AbstractList objects.
	/// </summary>
	/// <typeparam name="ItemType">The ActiveRecord type of the collection members</typeparam>
	// Token: 0x0200004A RID: 74
	[Serializable]
	internal class ListComparer<ItemType> : Comparer<ItemType> where ItemType : RecordBase<ItemType>, new()
	{
		/// <summary>
		/// Gets or sets the name of the column used to sort the collection.
		/// </summary>
		/// <value>The name of the column.</value>
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x000104EE File Offset: 0x0000E6EE
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x000104F6 File Offset: 0x0000E6F6
		public string ColumnName
		{
			get
			{
				return this.columnName;
			}
			set
			{
				this.columnName = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether the sort to be performed is ascending.
		/// </summary>
		/// <value><c>true</c> if ascending; otherwise, <c>false</c>.</value>
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x000104FF File Offset: 0x0000E6FF
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x00010507 File Offset: 0x0000E707
		public bool Ascending
		{
			get
			{
				return this.ascending;
			}
			set
			{
				this.ascending = value;
			}
		}

		/// <summary>
		/// Gets or sets the data type of the sort column, determining the sorting logic employed.
		/// </summary>
		/// <value>System.Data.DBType</value>
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x00010510 File Offset: 0x0000E710
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x00010518 File Offset: 0x0000E718
		public DbType DBType
		{
			get
			{
				return this.dbType;
			}
			set
			{
				this.dbType = value;
			}
		}

		/// <summary>
		/// Compares values of individual items in the collection for list sorting. Sorting behavior is dependent on item data type.
		/// </summary>
		/// <param name="x">The first object to compare.</param>
		/// <param name="y">The second object to compare.</param>
		/// <returns>
		/// Value Condition Less than zero <paramref name="x" /> is less than <paramref name="y" />.Zero <paramref name="x" /> equals <paramref name="y" />.Greater than zero <paramref name="x" /> is greater than <paramref name="y" />.
		/// </returns>
		/// <exception cref="T:System.ArgumentException">Type <paramref name="T" /> does not implement either the <see cref="T:System.IComparable`1" /> generic interface or the <see cref="T:System.IComparable" /> interface.</exception>
		// Token: 0x060003C8 RID: 968 RVA: 0x00010524 File Offset: 0x0000E724
		public override int Compare(ItemType x, ItemType y)
		{
			object columnValue = x.GetColumnValue<object>(this.columnName);
			object columnValue2 = y.GetColumnValue<object>(this.columnName);
			int num;
			if (this.dbType == DbType.String || this.dbType == DbType.Guid)
			{
				string text = (columnValue == null) ? string.Empty : columnValue.ToString();
				string strB = (columnValue2 == null) ? string.Empty : columnValue2.ToString();
				num = text.CompareTo(strB);
			}
			else if (this.dbType == DbType.DateTime)
			{
				DateTime dateTime = Convert.ToDateTime(columnValue);
				DateTime value = Convert.ToDateTime(columnValue2);
				num = dateTime.CompareTo(value);
			}
			else if (this.dbType == DbType.Boolean)
			{
				bool flag = Convert.ToBoolean(columnValue);
				bool value2 = Convert.ToBoolean(columnValue2);
				num = flag.CompareTo(value2);
			}
			else
			{
				double num2 = Convert.ToDouble(columnValue);
				double value3 = Convert.ToDouble(columnValue2);
				num = num2.CompareTo(value3);
			}
			if (!this.ascending)
			{
				num *= -1;
			}
			return num;
		}

		// Token: 0x04000239 RID: 569
		private bool ascending;

		// Token: 0x0400023A RID: 570
		private string columnName;

		// Token: 0x0400023B RID: 571
		private DbType dbType = DbType.String;
	}
}
