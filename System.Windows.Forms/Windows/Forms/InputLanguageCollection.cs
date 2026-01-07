using System;
using System.Collections;

namespace System.Windows.Forms
{
	/// <summary>Stores <see cref="T:System.Windows.Forms.InputLanguage" /> objects.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200029E RID: 670
	public class InputLanguageCollection : ReadOnlyCollectionBase
	{
		// Token: 0x06002A1F RID: 10783 RVA: 0x000BF879 File Offset: 0x000BDA79
		internal InputLanguageCollection(InputLanguage[] value)
		{
			base.InnerList.AddRange(value);
		}

		/// <summary>Gets the entry at the specified index of the <see cref="T:System.Windows.Forms.InputLanguageCollection" />.</summary>
		/// <returns>The <see cref="T:System.Windows.Forms.InputLanguage" /> at the specified index of the collection.</returns>
		/// <param name="index">The zero-based index of the entry to locate in the collection. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is outside the valid range of indexes for the collection. </exception>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170009DA RID: 2522
		public InputLanguage this[int index]
		{
			get
			{
				return (InputLanguage)base.InnerList[index];
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Windows.Forms.InputLanguageCollection" /> contains the specified <see cref="T:System.Windows.Forms.InputLanguage" />.</summary>
		/// <returns>true if the <see cref="T:System.Windows.Forms.InputLanguage" /> is contained in the collection; otherwise, false.</returns>
		/// <param name="value">The <see cref="T:System.Windows.Forms.InputLanguage" /> to locate. </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002A21 RID: 10785 RVA: 0x000BF8A0 File Offset: 0x000BDAA0
		public bool Contains(InputLanguage value)
		{
			return base.InnerList.Contains(value);
		}

		/// <summary>Copies the <see cref="T:System.Windows.Forms.InputLanguageCollection" /> values to a one-dimensional <see cref="T:System.Array" /> at the specified index.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the values copied from <see cref="T:System.Windows.Forms.InputLanguageCollection" />. </param>
		/// <param name="index">The index in <paramref name="array" /> where copying begins. </param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> specifies a multidimensional array.-or- The number of elements in the <see cref="T:System.Windows.Forms.InputLanguageCollection" /> is greater than the available space between the <paramref name="index" /> and the end of <paramref name="array" />. </exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is null. </exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than the lower bound of <paramref name="array" />. </exception>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002A22 RID: 10786 RVA: 0x000BF8AE File Offset: 0x000BDAAE
		public void CopyTo(InputLanguage[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		/// <summary>Returns the index of an <see cref="T:System.Windows.Forms.InputLanguage" /> in the <see cref="T:System.Windows.Forms.InputLanguageCollection" />.</summary>
		/// <returns>The index of the <see cref="T:System.Windows.Forms.InputLanguage" /> in the <see cref="T:System.Windows.Forms.InputLanguageCollection" />, if found; otherwise, -1.</returns>
		/// <param name="value">The <see cref="T:System.Windows.Forms.InputLanguage" /> to locate. </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002A23 RID: 10787 RVA: 0x000BF8BD File Offset: 0x000BDABD
		public int IndexOf(InputLanguage value)
		{
			return base.InnerList.IndexOf(value);
		}
	}
}
