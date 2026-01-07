using System;
using System.ComponentModel;
using System.Data;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000068 RID: 104
	public class Setting
	{
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x0001AC4A File Offset: 0x00018E4A
		// (set) Token: 0x06000575 RID: 1397 RVA: 0x0001AC52 File Offset: 0x00018E52
		public string ColumnName
		{
			get
			{
				return this._columnName;
			}
			internal set
			{
				this._columnName = value;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x0001AC5B File Offset: 0x00018E5B
		// (set) Token: 0x06000577 RID: 1399 RVA: 0x0001AC63 File Offset: 0x00018E63
		public string ParameterName
		{
			get
			{
				return this._parameterName;
			}
			internal set
			{
				this._parameterName = value;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x0001AC6C File Offset: 0x00018E6C
		// (set) Token: 0x06000579 RID: 1401 RVA: 0x0001AC74 File Offset: 0x00018E74
		public object Value
		{
			get
			{
				return this._value;
			}
			internal set
			{
				this._value = value;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x0001AC7D File Offset: 0x00018E7D
		// (set) Token: 0x0600057B RID: 1403 RVA: 0x0001AC85 File Offset: 0x00018E85
		public bool IsExpression
		{
			get
			{
				return this._isExpression;
			}
			internal set
			{
				this._isExpression = value;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x0001AC8E File Offset: 0x00018E8E
		// (set) Token: 0x0600057D RID: 1405 RVA: 0x0001AC96 File Offset: 0x00018E96
		public Update query
		{
			get
			{
				return this._query;
			}
			internal set
			{
				this._query = value;
			}
		}

		/// <summary>
		/// Equals to.
		/// </summary>
		/// <param name="value">The value.</param>
		/// <returns></returns>
		// Token: 0x0600057E RID: 1406 RVA: 0x0001AC9F File Offset: 0x00018E9F
		public Update EqualTo(object value)
		{
			this.Value = value;
			this.query.SetStatements.Add(this);
			return this.query;
		}

		/// <summary>
		/// Determines whether the specified <see cref="T:System.Object" /> is equal to the current <see cref="T:System.Object" />.
		/// </summary>
		/// <param name="obj">The <see cref="T:System.Object" /> to compare with the current <see cref="T:System.Object" />.</param>
		/// <returns>
		/// true if the specified <see cref="T:System.Object" /> is equal to the current <see cref="T:System.Object" />; otherwise, false.
		/// </returns>
		/// <exception cref="T:System.NullReferenceException">The <paramref name="obj" /> parameter is null.</exception>
		// Token: 0x0600057F RID: 1407 RVA: 0x0001ACBF File Offset: 0x00018EBF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <summary>
		/// Serves as a hash function for a particular type.
		/// </summary>
		/// <returns>
		/// A hash code for the current <see cref="T:System.Object" />.
		/// </returns>
		// Token: 0x06000580 RID: 1408 RVA: 0x0001ACC8 File Offset: 0x00018EC8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>
		/// Returns a <see cref="T:System.String" /> that represents the current <see cref="T:System.Object" />.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that represents the current <see cref="T:System.Object" />.
		/// </returns>
		// Token: 0x06000581 RID: 1409 RVA: 0x0001ACD0 File Offset: 0x00018ED0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		// Token: 0x040002D3 RID: 723
		private string _columnName = string.Empty;

		// Token: 0x040002D4 RID: 724
		private bool _isExpression;

		// Token: 0x040002D5 RID: 725
		private string _parameterName = string.Empty;

		// Token: 0x040002D6 RID: 726
		private Update _query;

		// Token: 0x040002D7 RID: 727
		private object _value;

		// Token: 0x040002D8 RID: 728
		internal DbType DataType;
	}
}
