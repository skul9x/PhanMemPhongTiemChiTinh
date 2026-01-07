using System;

namespace Aspose.Words.BuildingBlocks
{
	// Token: 0x0200001A RID: 26
	public class GlossaryDocument : DocumentBase
	{
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00003A38 File Offset: 0x00001C38
		public override NodeType NodeType
		{
			get
			{
				return NodeType.GlossaryDocument;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00003A3C File Offset: 0x00001C3C
		public BuildingBlockCollection BuildingBlocks
		{
			get
			{
				if (this.f001fa6 == null)
				{
					this.f001fa6 = new BuildingBlockCollection(this);
				}
				return this.f001fa6;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00003A58 File Offset: 0x00001C58
		public BuildingBlock FirstBuildingBlock
		{
			get
			{
				return (BuildingBlock)base.GetChild(NodeType.BuildingBlock, 0, false);
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00003A6C File Offset: 0x00001C6C
		public BuildingBlock LastBuildingBlock
		{
			get
			{
				return (BuildingBlock)base.GetChild(NodeType.BuildingBlock, -1, false);
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00003A80 File Offset: 0x00001C80
		public override bool Accept(DocumentVisitor visitor)
		{
			switch (visitor.VisitGlossaryDocumentStart(this))
			{
			case VisitorAction.SkipThisNode:
				return true;
			case VisitorAction.Stop:
				return false;
			}
			return base.m001371(visitor) && Node.m000c34(visitor.VisitGlossaryDocumentEnd(this));
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00003AC4 File Offset: 0x00001CC4
		protected override bool CanInsert(Node newChild, Node refChild, bool isAfter)
		{
			return newChild.NodeType == NodeType.BuildingBlock;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00003AD0 File Offset: 0x00001CD0
		public override Node Clone(bool isCloneChildren)
		{
			GlossaryDocument glossaryDocument = (GlossaryDocument)base.Clone(isCloneChildren);
			glossaryDocument.f001fa6 = null;
			return glossaryDocument;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00003AF4 File Offset: 0x00001CF4
		public BuildingBlock GetBuildingBlock(BuildingBlockGallery gallery, string category, string name)
		{
			foreach (object obj in this)
			{
				BuildingBlock buildingBlock = (BuildingBlock)obj;
				if (buildingBlock.Gallery == gallery && buildingBlock.Category == category && buildingBlock.Name == name)
				{
					return buildingBlock;
				}
			}
			return null;
		}

		// Token: 0x04000077 RID: 119
		private BuildingBlockCollection f001fa6;
	}
}
