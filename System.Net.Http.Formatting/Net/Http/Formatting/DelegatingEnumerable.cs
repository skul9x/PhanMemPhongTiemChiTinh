using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	/// <summary> Helper class to serialize &lt;see cref="T:System.Collections.Generic.IEnumerable`1" /&gt; types by delegating them through a concrete implementation."/&amp;gt;. </summary>
	/// <typeparam name="T">The interface implementing  to proxy.</typeparam>
	// Token: 0x02000035 RID: 53
	public sealed class DelegatingEnumerable<T> : IEnumerable<T>, IEnumerable
	{
		/// <summary> Initialize a DelegatingEnumerable. This constructor is necessary for <see cref="T:System.Runtime.Serialization.DataContractSerializer" /> to work. </summary>
		// Token: 0x060001BA RID: 442 RVA: 0x00007AE4 File Offset: 0x00005CE4
		public DelegatingEnumerable()
		{
			this._source = Enumerable.Empty<T>();
		}

		/// <summary> Initialize a DelegatingEnumerable with an &lt;see cref="T:System.Collections.Generic.IEnumerable`1" /&gt;. This is a helper class to proxy &lt;see cref="T:System.Collections.Generic.IEnumerable`1" /&gt; interfaces for <see cref="T:System.Xml.Serialization.XmlSerializer" />. </summary>
		/// <param name="source">The &lt;see cref="T:System.Collections.Generic.IEnumerable`1" /&gt; instance to get the enumerator from.</param>
		// Token: 0x060001BB RID: 443 RVA: 0x00007AF7 File Offset: 0x00005CF7
		public DelegatingEnumerable(IEnumerable<T> source)
		{
			if (source == null)
			{
				throw Error.ArgumentNull("source");
			}
			this._source = source;
		}

		/// <summary> Get the enumerator of the associated &lt;see cref="T:System.Collections.Generic.IEnumerable`1" /&gt;. </summary>
		/// <returns>The enumerator of the &lt;see cref="T:System.Collections.Generic.IEnumerable`1" /&gt; source.</returns>
		// Token: 0x060001BC RID: 444 RVA: 0x00007B14 File Offset: 0x00005D14
		public IEnumerator<T> GetEnumerator()
		{
			return this._source.GetEnumerator();
		}

		/// <summary> This method is not implemented but is required method for serialization to work. Do not use. </summary>
		/// <param name="item">The item to add. Unused.</param>
		// Token: 0x060001BD RID: 445 RVA: 0x00007B21 File Offset: 0x00005D21
		public void Add(object item)
		{
			throw new NotImplementedException();
		}

		/// <summary> Get the enumerator of the associated &lt;see cref="T:System.Collections.Generic.IEnumerable`1" /&gt;. </summary>
		/// <returns>The enumerator of the &lt;see cref="T:System.Collections.Generic.IEnumerable`1" /&gt; source.</returns>
		// Token: 0x060001BE RID: 446 RVA: 0x00007B28 File Offset: 0x00005D28
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._source.GetEnumerator();
		}

		// Token: 0x0400007E RID: 126
		private IEnumerable<T> _source;
	}
}
