using System;

namespace Aspose.Words
{
	// Token: 0x02000636 RID: 1590
	public class ParagraphCollection : NodeCollection
	{
		// Token: 0x06003CB5 RID: 15541 RVA: 0x001418D0 File Offset: 0x0013FAD0
		internal ParagraphCollection(CompositeNode parent) : base(parent, NodeType.Paragraph, false, true)
		{
		}

		// Token: 0x17000E04 RID: 3588
		public Paragraph this[int index]
		{
			get
			{
				return (Paragraph)base[index];
			}
		}
	}
}
