using System;
using System.Data;

namespace SubSonic
{
	/// <summary>
	/// Summary for the ReadOnlyList&lt;ItemType, ListType&gt; class
	/// </summary>
	/// <typeparam name="ItemType">The type of the tem type.</typeparam>
	/// <typeparam name="ListType">The type of the ist type.</typeparam>
	// Token: 0x020000A2 RID: 162
	[Serializable]
	public class ReadOnlyList<ItemType, ListType> : AbstractList<ItemType, ListType> where ItemType : ReadOnlyRecord<ItemType>, new() where ListType : AbstractList<ItemType, ListType>, new()
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.ReadOnlyList`2" /> class.
		/// </summary>
		// Token: 0x060008E1 RID: 2273 RVA: 0x0002A74B File Offset: 0x0002894B
		public ReadOnlyList()
		{
		}

		/// <summary>
		/// Creates and loads the collection, leaving the IDataReader open.
		/// </summary>
		/// <param name="dataReader">The data reader.</param>
		// Token: 0x060008E2 RID: 2274 RVA: 0x0002A753 File Offset: 0x00028953
		public ReadOnlyList(IDataReader dataReader)
		{
			base.Load(dataReader);
		}

		/// <summary>
		/// Creates and loads the collection, with option to set IDataReader close behavior.
		/// </summary>
		/// <param name="dataReader">The data reader.</param>
		/// <param name="closeReader">if set to <c>true</c> [close reader].</param>
		// Token: 0x060008E3 RID: 2275 RVA: 0x0002A764 File Offset: 0x00028964
		public ReadOnlyList(IDataReader dataReader, bool closeReader)
		{
			if (closeReader)
			{
				try
				{
					base.Load(dataReader);
					dataReader.Close();
					return;
				}
				finally
				{
					if (dataReader != null)
					{
						dataReader.Dispose();
					}
				}
			}
			base.Load(dataReader);
		}
	}
}
