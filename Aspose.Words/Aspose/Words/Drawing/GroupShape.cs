using System;
using Aspose.Words.NS014;

namespace Aspose.Words.Drawing
{
	// Token: 0x0200002D RID: 45
	public class GroupShape : ShapeBase
	{
		// Token: 0x060002D7 RID: 727 RVA: 0x000082FC File Offset: 0x000064FC
		public GroupShape(DocumentBase doc) : base(doc)
		{
			base.m001378(ShapeType.Group);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000830C File Offset: 0x0000650C
		public override bool Accept(DocumentVisitor visitor)
		{
			switch (visitor.VisitGroupShapeStart(this))
			{
			case VisitorAction.Continue:
				return base.m001371(visitor) && Node.m000c34(visitor.VisitGroupShapeEnd(this));
			case VisitorAction.SkipThisNode:
				return true;
			case VisitorAction.Stop:
				return false;
			default:
				throw new InvalidOperationException(string.Intern("Unknown visitor action."));
			}
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00008364 File Offset: 0x00006564
		protected override bool CanInsert(Node newChild, Node refChild, bool isAfter)
		{
			switch (newChild.NodeType)
			{
			case NodeType.GroupShape:
			case NodeType.Shape:
				return true;
			default:
				return false;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060002DA RID: 730 RVA: 0x00008390 File Offset: 0x00006590
		public override NodeType NodeType
		{
			get
			{
				return NodeType.GroupShape;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060002DB RID: 731 RVA: 0x00008394 File Offset: 0x00006594
		// (set) Token: 0x060002DC RID: 732 RVA: 0x000083A8 File Offset: 0x000065A8
		internal enum000294 p0001e7
		{
			get
			{
				return (enum000294)base.m000557(1280);
			}
			set
			{
				base.m000558(1280, value);
			}
		}
	}
}
