using System;

namespace Aspose.Words
{
	// Token: 0x02000654 RID: 1620
	public class RunCollection : NodeCollection
	{
		// Token: 0x06003E25 RID: 15909 RVA: 0x00144828 File Offset: 0x00142A28
		internal RunCollection(CompositeNode parent) : base(parent, NodeType.Run, false, true)
		{
		}

		// Token: 0x17000E95 RID: 3733
		public Run this[int index]
		{
			get
			{
				return (Run)base[index];
			}
		}
	}
}
