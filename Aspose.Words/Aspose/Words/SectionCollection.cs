using System;

namespace Aspose.Words
{
	// Token: 0x02000659 RID: 1625
	public class SectionCollection : NodeCollection
	{
		// Token: 0x06003E97 RID: 16023 RVA: 0x001450D4 File Offset: 0x001432D4
		internal SectionCollection(CompositeNode parent) : base(parent, NodeType.Section, false, true)
		{
		}

		// Token: 0x17000EC1 RID: 3777
		public Section this[int index]
		{
			get
			{
				return (Section)base[index];
			}
		}
	}
}
