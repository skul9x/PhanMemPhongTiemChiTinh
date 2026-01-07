using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	/// <typeparam name="T"></typeparam>
	// Token: 0x0200004B RID: 75
	[Serializable]
	public class BindingListEx<T> : BindingList<T>
	{
		// Token: 0x060003CA RID: 970 RVA: 0x0001061C File Offset: 0x0000E81C
		[OnDeserialized]
		private void OnDeserialized(StreamingContext context)
		{
			List<T> list = new List<T>(base.Items);
			int num = 0;
			foreach (T item in list)
			{
				this.SetItem(num++, item);
			}
		}

		/// <summary>
		/// Adds the range.
		/// </summary>
		/// <param name="collection">The collection.</param>
		// Token: 0x060003CB RID: 971 RVA: 0x00010680 File Offset: 0x0000E880
		public void AddRange(IEnumerable<T> collection)
		{
			((List<T>)base.Items).AddRange(collection);
		}

		/// <summary>
		/// Gets the list.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060003CC RID: 972 RVA: 0x00010693 File Offset: 0x0000E893
		public List<T> GetList()
		{
			return (List<T>)base.Items;
		}

		/// <summary>
		/// Gets a value indicating whether the list supports sorting.
		/// </summary>
		/// <value></value>
		/// <returns>true if the list supports sorting; otherwise, false. The default is false.</returns>
		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060003CD RID: 973 RVA: 0x000106A0 File Offset: 0x0000E8A0
		protected override bool SupportsSortingCore
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the list is sorted.
		/// </summary>
		/// <value></value>
		/// <returns>true if the list is sorted; otherwise, false. The default is false.</returns>
		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060003CE RID: 974 RVA: 0x000106A3 File Offset: 0x0000E8A3
		protected override bool IsSortedCore
		{
			get
			{
				return this._isSorted;
			}
		}

		/// <summary>
		/// Gets the direction the list is sorted.
		/// </summary>
		/// <value></value>
		/// <returns>One of the <see cref="T:System.ComponentModel.ListSortDirection" /> values. The default is <see cref="F:System.ComponentModel.ListSortDirection.Ascending" />. </returns>
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060003CF RID: 975 RVA: 0x000106AB File Offset: 0x0000E8AB
		protected override ListSortDirection SortDirectionCore
		{
			get
			{
				return this._sortDirection;
			}
		}

		/// <summary>
		/// Gets the property descriptor that is used for sorting the list if sorting is implemented in a derived class; otherwise, returns null.
		/// </summary>
		/// <value></value>
		/// <returns>The <see cref="T:System.ComponentModel.PropertyDescriptor" /> used for sorting the list.</returns>
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x000106B3 File Offset: 0x0000E8B3
		protected override PropertyDescriptor SortPropertyCore
		{
			get
			{
				return this._sortProperty;
			}
		}

		/// <summary>
		/// Applies the sort core.
		/// </summary>
		/// <param name="property">The property.</param>
		/// <param name="direction">The direction.</param>
		// Token: 0x060003D1 RID: 977 RVA: 0x000106BC File Offset: 0x0000E8BC
		protected override void ApplySortCore(PropertyDescriptor property, ListSortDirection direction)
		{
			this._sortDirection = direction;
			this._sortProperty = property;
			List<T> list = base.Items as List<T>;
			if (list != null)
			{
				PropertyComparer<T> comparer = new PropertyComparer<T>(property, direction);
				list.Sort(comparer);
				this._isSorted = true;
			}
			else
			{
				this._isSorted = false;
			}
			this.OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1));
		}

		/// <summary>
		/// Removes any sort applied with <see cref="M:System.ComponentModel.BindingList`1.ApplySortCore(System.ComponentModel.PropertyDescriptor,System.ComponentModel.ListSortDirection)" /> if sorting is implemented in a derived class; otherwise, raises <see cref="T:System.NotSupportedException" />.
		/// </summary>
		/// <exception cref="T:System.NotSupportedException">Method is not overridden in a derived class. </exception>
		// Token: 0x060003D2 RID: 978 RVA: 0x00010712 File Offset: 0x0000E912
		protected override void RemoveSortCore()
		{
			this._isSorted = false;
		}

		/// <summary>
		/// Gets a value indicating whether the list supports searching.
		/// </summary>
		/// <value></value>
		/// <returns>true if the list supports searching; otherwise, false. The default is false.</returns>
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x0001071B File Offset: 0x0000E91B
		protected override bool SupportsSearchingCore
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Finds the core.
		/// </summary>
		/// <param name="property">The property.</param>
		/// <param name="key">The key.</param>
		/// <returns></returns>
		// Token: 0x060003D4 RID: 980 RVA: 0x00010720 File Offset: 0x0000E920
		protected override int FindCore(PropertyDescriptor property, object key)
		{
			if (property == null)
			{
				return -1;
			}
			List<T> list = base.Items as List<T>;
			if (list != null)
			{
				foreach (T t in list)
				{
					object value = property.GetValue(t);
					if (key.Equals(value))
					{
						return base.IndexOf(t);
					}
				}
				return -1;
			}
			return -1;
		}

		// Token: 0x0400023C RID: 572
		private bool _isSorted;

		// Token: 0x0400023D RID: 573
		private ListSortDirection _sortDirection;

		// Token: 0x0400023E RID: 574
		[NonSerialized]
		private PropertyDescriptor _sortProperty;
	}
}
