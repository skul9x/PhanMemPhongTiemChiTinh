using System;

namespace Aspose.Words.Tables
{
	// Token: 0x02000666 RID: 1638
	public class CellCollection : NodeCollection
	{
		// Token: 0x06003F5A RID: 16218 RVA: 0x00146D78 File Offset: 0x00144F78
		internal CellCollection(CompositeNode parent, bool isLive) : base(parent, NodeType.Cell, false, isLive)
		{
		}

		// Token: 0x17000F0B RID: 3851
		public Cell this[int index]
		{
			get
			{
				return (Cell)base[index];
			}
		}
	}
}
