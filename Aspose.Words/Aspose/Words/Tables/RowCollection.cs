using System;

namespace Aspose.Words.Tables
{
	// Token: 0x0200066C RID: 1644
	public class RowCollection : NodeCollection
	{
		// Token: 0x06003F98 RID: 16280 RVA: 0x0014740C File Offset: 0x0014560C
		internal RowCollection(CompositeNode parent, bool isLive) : base(parent, NodeType.Row, false, isLive)
		{
		}

		// Token: 0x17000F24 RID: 3876
		public Row this[int index]
		{
			get
			{
				return (Row)base[index];
			}
		}
	}
}
