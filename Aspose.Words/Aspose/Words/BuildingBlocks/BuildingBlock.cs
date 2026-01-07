using System;
using Aspose.Words.NS013;

namespace Aspose.Words.BuildingBlocks
{
	// Token: 0x02000015 RID: 21
	public class BuildingBlock : CompositeNode
	{
		// Token: 0x06000096 RID: 150 RVA: 0x00003828 File Offset: 0x00001A28
		public BuildingBlock(GlossaryDocument glossaryDoc) : base(glossaryDoc)
		{
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00003860 File Offset: 0x00001A60
		public override NodeType NodeType
		{
			get
			{
				return NodeType.BuildingBlock;
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00003864 File Offset: 0x00001A64
		public override bool Accept(DocumentVisitor visitor)
		{
			switch (visitor.VisitBuildingBlockStart(this))
			{
			case VisitorAction.SkipThisNode:
				return true;
			case VisitorAction.Stop:
				return false;
			}
			return base.m001371(visitor) && Node.m000c34(visitor.VisitBuildingBlockEnd(this));
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000038A8 File Offset: 0x00001AA8
		public override Node Clone(bool isCloneChildren)
		{
			BuildingBlock buildingBlock = (BuildingBlock)base.Clone(isCloneChildren);
			buildingBlock.f001fa5 = null;
			return buildingBlock;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000038CC File Offset: 0x00001ACC
		protected override bool CanInsert(Node newChild, Node refChild, bool isAfter)
		{
			return newChild.NodeType == NodeType.Section;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000038D8 File Offset: 0x00001AD8
		internal void m001401(string p0)
		{
			if (c0001c3.m00064e(p0))
			{
				this.f00055e = p0;
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000038EC File Offset: 0x00001AEC
		internal void m001402(string p0)
		{
			if (c0001c3.m00064e(p0))
			{
				this.f000f68 = p0;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00003900 File Offset: 0x00001B00
		public SectionCollection Sections
		{
			get
			{
				if (this.f001fa5 == null)
				{
					this.f001fa5 = new SectionCollection(this);
				}
				return this.f001fa5;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600009E RID: 158 RVA: 0x0000391C File Offset: 0x00001B1C
		public Section FirstSection
		{
			get
			{
				return (Section)base.GetChild(NodeType.Section, 0, false);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600009F RID: 159 RVA: 0x0000392C File Offset: 0x00001B2C
		public Section LastSection
		{
			get
			{
				return (Section)base.GetChild(NodeType.Section, -1, false);
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x0000393C File Offset: 0x00001B3C
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x00003944 File Offset: 0x00001B44
		public string Name
		{
			get
			{
				return this.f00055e;
			}
			set
			{
				c0001c3.m000651(value, "name");
				this.f00055e = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00003958 File Offset: 0x00001B58
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x00003960 File Offset: 0x00001B60
		internal bool p0006bd
		{
			get
			{
				return this.f001fa2;
			}
			set
			{
				this.f001fa2 = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x0000396C File Offset: 0x00001B6C
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x00003974 File Offset: 0x00001B74
		public Guid Guid
		{
			get
			{
				return this.f000b91;
			}
			set
			{
				this.f000b91 = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00003980 File Offset: 0x00001B80
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x00003988 File Offset: 0x00001B88
		public string Description
		{
			get
			{
				return this.f001d91;
			}
			set
			{
				c0001c3.m000650(value, "description");
				this.f001d91 = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x0000399C File Offset: 0x00001B9C
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x000039A4 File Offset: 0x00001BA4
		public BuildingBlockGallery Gallery
		{
			get
			{
				return this.f001fa3;
			}
			set
			{
				this.f001fa3 = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000AA RID: 170 RVA: 0x000039B0 File Offset: 0x00001BB0
		// (set) Token: 0x060000AB RID: 171 RVA: 0x000039B8 File Offset: 0x00001BB8
		public string Category
		{
			get
			{
				return this.f000f68;
			}
			set
			{
				c0001c3.m000651(value, "category");
				this.f000f68 = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000AC RID: 172 RVA: 0x000039CC File Offset: 0x00001BCC
		// (set) Token: 0x060000AD RID: 173 RVA: 0x000039D4 File Offset: 0x00001BD4
		public BuildingBlockBehavior Behavior
		{
			get
			{
				return this.f001fa4;
			}
			set
			{
				this.f001fa4 = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000AE RID: 174 RVA: 0x000039E0 File Offset: 0x00001BE0
		// (set) Token: 0x060000AF RID: 175 RVA: 0x000039E8 File Offset: 0x00001BE8
		internal string p0000ce
		{
			get
			{
				return this.f0006f4;
			}
			set
			{
				c0001c3.m000650(value, "style");
				this.f0006f4 = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x000039FC File Offset: 0x00001BFC
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00003A04 File Offset: 0x00001C04
		public BuildingBlockType Type
		{
			get
			{
				return this.f000041;
			}
			set
			{
				this.f000041 = value;
			}
		}

		// Token: 0x04000036 RID: 54
		private string f00055e = "(Empty Name)";

		// Token: 0x04000037 RID: 55
		private bool f001fa2;

		// Token: 0x04000038 RID: 56
		private Guid f000b91;

		// Token: 0x04000039 RID: 57
		private string f001d91 = "";

		// Token: 0x0400003A RID: 58
		private BuildingBlockGallery f001fa3;

		// Token: 0x0400003B RID: 59
		private string f000f68 = "(Empty Category)";

		// Token: 0x0400003C RID: 60
		private BuildingBlockBehavior f001fa4;

		// Token: 0x0400003D RID: 61
		private string f0006f4 = "";

		// Token: 0x0400003E RID: 62
		private BuildingBlockType f000041;

		// Token: 0x0400003F RID: 63
		private SectionCollection f001fa5;
	}
}
