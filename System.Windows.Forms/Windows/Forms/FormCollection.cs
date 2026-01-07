using System;
using System.Collections;

namespace System.Windows.Forms
{
	/// <summary>Represents a collection of <see cref="T:System.Windows.Forms.Form" /> objects.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000262 RID: 610
	public class FormCollection : ReadOnlyCollectionBase
	{
		/// <summary>Gets or sets an element in the collection by the name of the associated <see cref="T:System.Windows.Forms.Form" /> object.</summary>
		/// <returns>The form with the specified name.</returns>
		/// <param name="name">The name of the <see cref="T:System.Windows.Forms.Form" />.</param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000922 RID: 2338
		public virtual Form this[string name]
		{
			get
			{
				if (name != null)
				{
					object collectionSyncRoot = FormCollection.CollectionSyncRoot;
					lock (collectionSyncRoot)
					{
						foreach (object obj in base.InnerList)
						{
							Form form = (Form)obj;
							if (string.Equals(form.Name, name, StringComparison.OrdinalIgnoreCase))
							{
								return form;
							}
						}
					}
				}
				return null;
			}
		}

		/// <summary>Gets or sets an element in the collection by its numeric index.</summary>
		/// <returns>The form at the specified index.</returns>
		/// <param name="index">The location of the <see cref="T:System.Windows.Forms.Form" /> within the collection.</param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000923 RID: 2339
		public virtual Form this[int index]
		{
			get
			{
				Form result = null;
				object collectionSyncRoot = FormCollection.CollectionSyncRoot;
				lock (collectionSyncRoot)
				{
					result = (Form)base.InnerList[index];
				}
				return result;
			}
		}

		// Token: 0x06002787 RID: 10119 RVA: 0x000B8BF8 File Offset: 0x000B6DF8
		internal void Add(Form form)
		{
			object collectionSyncRoot = FormCollection.CollectionSyncRoot;
			lock (collectionSyncRoot)
			{
				base.InnerList.Add(form);
			}
		}

		// Token: 0x06002788 RID: 10120 RVA: 0x000B8C40 File Offset: 0x000B6E40
		internal bool Contains(Form form)
		{
			bool result = false;
			object collectionSyncRoot = FormCollection.CollectionSyncRoot;
			lock (collectionSyncRoot)
			{
				result = base.InnerList.Contains(form);
			}
			return result;
		}

		// Token: 0x06002789 RID: 10121 RVA: 0x000B8C8C File Offset: 0x000B6E8C
		internal void Remove(Form form)
		{
			object collectionSyncRoot = FormCollection.CollectionSyncRoot;
			lock (collectionSyncRoot)
			{
				base.InnerList.Remove(form);
			}
		}

		// Token: 0x0400103A RID: 4154
		internal static object CollectionSyncRoot = new object();
	}
}
