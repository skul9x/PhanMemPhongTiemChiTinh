using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	/// <summary>Supports a simple iteration over a nongeneric collection.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000472 RID: 1138
	[Guid("496B0ABF-CDEE-11d3-88E8-00902754C43A")]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public interface IEnumerator
	{
		/// <summary>Advances the enumerator to the next element of the collection.</summary>
		/// <returns>true if the enumerator was successfully advanced to the next element; false if the enumerator has passed the end of the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created. </exception>
		/// <filterpriority>2</filterpriority>
		// Token: 0x06003793 RID: 14227
		[__DynamicallyInvokable]
		bool MoveNext();

		/// <summary>Gets the current element in the collection.</summary>
		/// <returns>The current element in the collection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06003794 RID: 14228
		[__DynamicallyInvokable]
		object Current { [__DynamicallyInvokable] get; }

		/// <summary>Sets the enumerator to its initial position, which is before the first element in the collection.</summary>
		/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created. </exception>
		/// <filterpriority>2</filterpriority>
		// Token: 0x06003795 RID: 14229
		[__DynamicallyInvokable]
		void Reset();
	}
}
