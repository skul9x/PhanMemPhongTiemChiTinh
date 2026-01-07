using System;
using System.Runtime.InteropServices;

namespace System
{
	/// <summary>Defines a generalized type-specific comparison method that a value type or class implements to order or sort its instances.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000058 RID: 88
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public interface IComparable
	{
		/// <summary>Compares the current instance with another object of the same type and returns an integer that indicates whether the current instance precedes, follows, or occurs in the same position in the sort order as the other object.</summary>
		/// <returns>A value that indicates the relative order of the objects being compared. The return value has these meanings: Value Meaning Less than zero This instance is less than <paramref name="obj" />. Zero This instance is equal to <paramref name="obj" />. Greater than zero This instance is greater than <paramref name="obj" />. </returns>
		/// <param name="obj">An object to compare with this instance. </param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="obj" /> is not the same type as this instance. </exception>
		/// <filterpriority>2</filterpriority>
		// Token: 0x06000332 RID: 818
		[__DynamicallyInvokable]
		int CompareTo(object obj);
	}
}
