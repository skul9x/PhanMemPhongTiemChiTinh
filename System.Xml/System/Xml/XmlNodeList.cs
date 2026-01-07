using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Xml
{
	/// <summary>Represents an ordered collection of nodes.</summary>
	// Token: 0x02000118 RID: 280
	public abstract class XmlNodeList : IEnumerable, IDisposable
	{
		/// <summary>Retrieves a node at the given index.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> in the collection. If <paramref name="index" /> is greater than or equal to the number of nodes in the list, this returns null.</returns>
		/// <param name="index">Zero-based index into the list of nodes. </param>
		// Token: 0x06001398 RID: 5016
		public abstract XmlNode Item(int index);

		/// <summary>Gets the number of nodes in the XmlNodeList.</summary>
		/// <returns>The number of nodes.</returns>
		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06001399 RID: 5017
		public abstract int Count { get; }

		/// <summary>Provides a simple "foreach" style iteration over the collection of nodes in the XmlNodeList.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" />.</returns>
		// Token: 0x0600139A RID: 5018
		public abstract IEnumerator GetEnumerator();

		/// <summary>Retrieves a node at the given index.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> in the collection. If index is greater than or equal to the number of nodes in the list, this returns null.</returns>
		/// <param name="i">Zero-based index into the list of nodes. </param>
		// Token: 0x17000416 RID: 1046
		[IndexerName("ItemOf")]
		public virtual XmlNode this[int i]
		{
			get
			{
				return this.Item(i);
			}
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x0005186C File Offset: 0x0004FA6C
		void IDisposable.Dispose()
		{
			this.PrivateDisposeNodeList();
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x00051874 File Offset: 0x0004FA74
		protected virtual void PrivateDisposeNodeList()
		{
		}
	}
}
