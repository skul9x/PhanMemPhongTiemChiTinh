using System;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	/// <typeparam name="T"></typeparam>
	// Token: 0x0200006B RID: 107
	[Serializable]
	public class RepositoryRecord<T> : RecordBase<T>, IEquatable<T> where T : RepositoryRecord<T>, new()
	{
		/// <summary>
		/// Gets the column value.
		/// </summary>
		/// <typeparam name="CT">The type of the T.</typeparam>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000591 RID: 1425 RVA: 0x0001AF84 File Offset: 0x00019184
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		/// <summary>
		/// Gets the column value.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns></returns>
		// Token: 0x06000592 RID: 1426 RVA: 0x0001AF8D File Offset: 0x0001918D
		public object GetColumnValue(string columnName)
		{
			return this.GetColumnValue<object>(columnName);
		}

		/// <summary>
		/// Indicates whether the current object is equal to another object of the same type.
		/// </summary>
		/// <param name="other">An object to compare with this object.</param>
		/// <returns>
		/// true if the current object is equal to the <paramref name="other" /> parameter; otherwise, false.
		/// </returns>
		// Token: 0x06000593 RID: 1427 RVA: 0x0001AF96 File Offset: 0x00019196
		public bool Equals(T other)
		{
			return base.GetPrimaryKeyValue().Equals(other.GetPrimaryKeyValue());
		}

		/// <summary>
		/// Determines whether the specified <see cref="T:System.Object" /> is equal to the current <see cref="T:System.Object" />.
		/// </summary>
		/// <param name="obj">The <see cref="T:System.Object" /> to compare with the current <see cref="T:System.Object" />.</param>
		/// <returns>
		/// true if the specified <see cref="T:System.Object" /> is equal to the current <see cref="T:System.Object" />; otherwise, false.
		/// </returns>
		/// <exception cref="T:System.NullReferenceException">The <paramref name="obj" /> parameter is null.</exception>
		// Token: 0x06000594 RID: 1428 RVA: 0x0001AFB0 File Offset: 0x000191B0
		public override bool Equals(object obj)
		{
			RepositoryRecord<T> repositoryRecord = obj as RepositoryRecord<T>;
			if (repositoryRecord != null)
			{
				return base.GetPrimaryKeyValue().Equals(repositoryRecord.GetPrimaryKeyValue());
			}
			return base.Equals(obj);
		}

		/// <summary>
		/// Serves as a hash function for a particular type.
		/// </summary>
		/// <returns>
		/// A hash code for the current <see cref="T:System.Object" />.
		/// </returns>
		// Token: 0x06000595 RID: 1429 RVA: 0x0001AFE0 File Offset: 0x000191E0
		public override int GetHashCode()
		{
			return base.GetPrimaryKeyValue().GetHashCode();
		}
	}
}
