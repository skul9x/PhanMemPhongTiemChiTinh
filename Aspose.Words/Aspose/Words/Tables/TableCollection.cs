using System;

namespace Aspose.Words.Tables
{
	// Token: 0x0200066F RID: 1647
	public class TableCollection : NodeCollection
	{
		// Token: 0x06003FD0 RID: 16336 RVA: 0x00147B9C File Offset: 0x00145D9C
		internal TableCollection(CompositeNode parent) : base(parent, NodeType.Table, false, true)
		{
		}

		// Token: 0x17000F3A RID: 3898
		public Table this[int index]
		{
			get
			{
				return (Table)base[index];
			}
		}
	}
}
