using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	/// <typeparam name="T"></typeparam>
	// Token: 0x020000A3 RID: 163
	public class PropertyComparer<T> : IComparer<T>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.PropertyComparer`1" /> class.
		/// </summary>
		/// <param name="property">The property.</param>
		/// <param name="direction">The direction.</param>
		// Token: 0x060008E4 RID: 2276 RVA: 0x0002A7AC File Offset: 0x000289AC
		public PropertyComparer(PropertyDescriptor property, ListSortDirection direction)
		{
			this._property = property;
			this._direction = direction;
		}

		/// <summary>
		/// Compares the specified x word.
		/// </summary>
		/// <param name="xWord">The x word.</param>
		/// <param name="yWord">The y word.</param>
		/// <returns></returns>
		// Token: 0x060008E5 RID: 2277 RVA: 0x0002A7C4 File Offset: 0x000289C4
		public int Compare(T xWord, T yWord)
		{
			object propertyValue = PropertyComparer<T>.GetPropertyValue(xWord, this._property.Name);
			object propertyValue2 = PropertyComparer<T>.GetPropertyValue(yWord, this._property.Name);
			if (this._direction != ListSortDirection.Ascending)
			{
				return PropertyComparer<T>.CompareDescending(propertyValue, propertyValue2);
			}
			return PropertyComparer<T>.CompareAscending(propertyValue, propertyValue2);
		}

		/// <summary>
		/// Equalses the specified x word.
		/// </summary>
		/// <param name="xWord">The x word.</param>
		/// <param name="yWord">The y word.</param>
		/// <returns></returns>
		// Token: 0x060008E6 RID: 2278 RVA: 0x0002A80C File Offset: 0x00028A0C
		public bool Equals(T xWord, T yWord)
		{
			return xWord.Equals(yWord);
		}

		/// <summary>
		/// Gets the hash code.
		/// </summary>
		/// <param name="obj">The obj.</param>
		/// <returns></returns>
		// Token: 0x060008E7 RID: 2279 RVA: 0x0002A821 File Offset: 0x00028A21
		public int GetHashCode(T obj)
		{
			return obj.GetHashCode();
		}

		/// <summary>
		/// Compare two property values of any type
		/// </summary>
		/// <param name="xValue">The x value.</param>
		/// <param name="yValue">The y value.</param>
		/// <returns></returns>
		// Token: 0x060008E8 RID: 2280 RVA: 0x0002A830 File Offset: 0x00028A30
		private static int CompareAscending(object xValue, object yValue)
		{
			if (xValue == null && yValue == null)
			{
				return 0;
			}
			if (xValue == null)
			{
				return -1;
			}
			if (yValue == null)
			{
				return 1;
			}
			IComparable comparable = xValue as IComparable;
			int result;
			if (comparable != null)
			{
				result = comparable.CompareTo(yValue);
			}
			else
			{
				result = (xValue.Equals(yValue) ? 0 : xValue.ToString().CompareTo(yValue.ToString()));
			}
			return result;
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x0002A882 File Offset: 0x00028A82
		private static int CompareDescending(object xValue, object yValue)
		{
			return PropertyComparer<T>.CompareAscending(xValue, yValue) * -1;
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0002A890 File Offset: 0x00028A90
		private static object GetPropertyValue(T value, string property)
		{
			PropertyInfo property2 = value.GetType().GetProperty(property);
			return property2.GetValue(value, null);
		}

		// Token: 0x040003CC RID: 972
		private readonly ListSortDirection _direction;

		// Token: 0x040003CD RID: 973
		[NonSerialized]
		private readonly PropertyDescriptor _property;
	}
}
