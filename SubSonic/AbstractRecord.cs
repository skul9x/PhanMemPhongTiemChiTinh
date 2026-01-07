using System;

namespace SubSonic
{
	/// <summary>
	/// Base class for persisting objects. Follows the "Active Record Design Pattern".
	/// You can read more on this pattern at http://en.wikipedia.org/wiki/Active_Record
	/// </summary>
	/// <typeparam name="T"></typeparam>
	// Token: 0x02000075 RID: 117
	[Serializable]
	public abstract class AbstractRecord<T> : RecordBase<T>, IEquatable<T> where T : AbstractRecord<T>, new()
	{
		/// <summary>
		/// Indicates whether the current object is equal to another object of the same type.
		/// </summary>
		/// <param name="other">An object to compare with this object.</param>
		/// <returns>
		/// true if the current object is equal to the <paramref name="other" /> parameter; otherwise, false.
		/// </returns>
		// Token: 0x06000683 RID: 1667 RVA: 0x0001EEB8 File Offset: 0x0001D0B8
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
		// Token: 0x06000684 RID: 1668 RVA: 0x0001EED4 File Offset: 0x0001D0D4
		public override bool Equals(object obj)
		{
			AbstractRecord<T> abstractRecord = obj as AbstractRecord<T>;
			if (abstractRecord != null)
			{
				return base.GetPrimaryKeyValue().Equals(abstractRecord.GetPrimaryKeyValue());
			}
			return base.Equals(obj);
		}

		/// <summary>
		/// Serves as a hash function for a particular type.
		/// </summary>
		/// <returns>
		/// A hash code for the current <see cref="T:System.Object" />.
		/// </returns>
		// Token: 0x06000685 RID: 1669 RVA: 0x0001EF04 File Offset: 0x0001D104
		public override int GetHashCode()
		{
			return base.GetPrimaryKeyValue().GetHashCode();
		}
	}
}
