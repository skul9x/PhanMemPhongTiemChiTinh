using System;

namespace Aspose.Words.BuildingBlocks
{
	// Token: 0x02000017 RID: 23
	public class BuildingBlockCollection : NodeCollection
	{
		// Token: 0x060000B2 RID: 178 RVA: 0x00003A10 File Offset: 0x00001C10
		internal BuildingBlockCollection(GlossaryDocument parent) : base(parent, NodeType.BuildingBlock, false, true)
		{
		}

		// Token: 0x17000047 RID: 71
		public BuildingBlock this[int index]
		{
			get
			{
				return (BuildingBlock)base[index];
			}
		}
	}
}
