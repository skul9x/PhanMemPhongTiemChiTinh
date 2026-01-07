using System;
using Aspose.Words.NS012;
using Aspose.Words.NS019;

namespace Aspose.Words
{
	// Token: 0x02000079 RID: 121
	public class NodeImporter
	{
		// Token: 0x060006A8 RID: 1704 RVA: 0x0000FBCC File Offset: 0x0000DDCC
		public NodeImporter(DocumentBase srcDoc, DocumentBase dstDoc, ImportFormatMode importFormatMode)
		{
			if (srcDoc == null)
			{
				throw new ArgumentNullException("srcDoc");
			}
			if (dstDoc == null)
			{
				throw new ArgumentNullException("dstDoc");
			}
			this.f000129 = new c000293(srcDoc, dstDoc, importFormatMode);
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0000FC00 File Offset: 0x0000DE00
		public Node ImportNode(Node srcNode, bool isImportChildren)
		{
			if (srcNode == null)
			{
				throw new ArgumentNullException("srcNode");
			}
			if (srcNode.Document == this.f000129.p0001d7)
			{
				return srcNode.Clone(isImportChildren);
			}
			Node node = srcNode.Clone(false);
			node.m000c36(this.f000129.p0001d7);
			if (isImportChildren && srcNode.IsComposite)
			{
				this.m000c42((CompositeNode)srcNode, (CompositeNode)node, isImportChildren);
			}
			if (srcNode is i0001f8)
			{
				c00028a c00028a = ((i0001f8)srcNode).m0006c6();
				c00028a c00028a2 = ((i0001f8)node).m0006c6();
				this.m000c43(c00028a, c00028a2, 1000, 0);
				int p0002f = c00028a.p0002f2;
				if (p0002f != 0)
				{
					c00028a2.p0002f2 = this.f000129.p0001db.m000c1f(this.f000129, p0002f);
				}
			}
			if (srcNode is i000200)
			{
				c0001fe p = ((i000200)srcNode).m0006d2();
				c0001fe p2 = ((i000200)node).m0006d2();
				this.m000c43(p, p2, 50, 10);
			}
			if (srcNode is i0001a1)
			{
				c000066 p3 = ((i0001a1)srcNode).m0005ac();
				c000066 p4 = ((i0001a1)srcNode).m0005ac();
				this.m000c43(p3, p4, 4005, 11);
			}
			if (srcNode is i0001f6)
			{
				i0001f6 i0001f = (i0001f6)node;
				i0001f.m0006c5(this.f000129.p0001d7.m001376());
			}
			return node;
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x0000FD50 File Offset: 0x0000DF50
		internal void m000c42(CompositeNode p0, CompositeNode p1, bool p2)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("srcContainer");
			}
			if (p0.Document != this.f000129.p0001d6)
			{
				throw new ArgumentNullException(string.Intern("srcContainer should belong to the source document."));
			}
			if (p1 == null)
			{
				throw new ArgumentNullException("dstContainer");
			}
			if (p1.Document != this.f000129.p0001d7)
			{
				throw new ArgumentException(string.Intern("dstContainer should belong to the destination document."));
			}
			for (Node node = p0.FirstChild; node != null; node = node.NextSibling)
			{
				p1.AppendChild(this.ImportNode(node, p2));
			}
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x0000FDE8 File Offset: 0x0000DFE8
		private void m000c43(c000212 p0, c000212 p1, int p2, int p3)
		{
			int p4 = (int)p0.m0006a1(p2);
			Style p5 = this.f000129.p0001d8.m000c6f(p4, p3);
			Style style = this.f000129.p0001d9.m000c43(this.f000129, p5);
			p1.SetAttr(p2, style.p0002ee);
		}

		// Token: 0x040003E3 RID: 995
		private readonly c000293 f000129;
	}
}
