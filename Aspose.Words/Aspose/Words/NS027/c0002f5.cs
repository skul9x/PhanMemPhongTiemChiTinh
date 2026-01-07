using System;
using Aspose.Words.Tables;

namespace Aspose.Words.NS027
{
	// Token: 0x020002E7 RID: 743
	internal struct c0002f5
	{
		// Token: 0x06001A38 RID: 6712 RVA: 0x00079F7C File Offset: 0x0007817C
		internal c0002f5(Node node, int offset)
		{
			this.f000f46 = node;
			this.f000fa7 = offset;
			this.f000087 = 0;
		}

		// Token: 0x06001A39 RID: 6713 RVA: 0x00079F94 File Offset: 0x00078194
		internal c0002f5(Node node)
		{
			this = new c0002f5(node, 0);
		}

		// Token: 0x06001A3A RID: 6714 RVA: 0x00079FA0 File Offset: 0x000781A0
		internal bool m00097d(bool p0)
		{
			if (this.f000f46 == null)
			{
				return false;
			}
			if (this.p000201)
			{
				this.f000fa7 = 0;
			}
			else if (this.p000255)
			{
				CompositeNode compositeNode = (CompositeNode)this.f000f46;
				if (compositeNode.HasChildNodes)
				{
					this.f000f46 = compositeNode.FirstChild;
					this.f000fa7 = 0;
				}
				else
				{
					this.f000fa7 = 1;
				}
			}
			else
			{
				if (this.f000f46.IsComposite)
				{
					p0 = true;
				}
				if (!p0)
				{
					if (this.f000fa7 == 0)
					{
						this.f000087 = this.f000f46.m00075f();
					}
					this.f000fa7++;
					if (this.f000fa7 >= this.f000087)
					{
						p0 = true;
					}
				}
				if (p0)
				{
					if (this.f000f46.NextSibling != null)
					{
						this.f000f46 = this.f000f46.NextSibling;
						this.f000fa7 = 0;
					}
					else
					{
						this.f000f46 = this.f000f46.ParentNode;
						this.f000fa7 = 1;
					}
				}
			}
			return this.f000f46 != null;
		}

		// Token: 0x06001A3B RID: 6715 RVA: 0x0007A0A4 File Offset: 0x000782A4
		internal void m00097e(NodeType p0)
		{
			this.f000fa7 = 0;
			this.f000f46 = this.f000f46.m000c38(p0);
		}

		// Token: 0x06001A3C RID: 6716 RVA: 0x0007A0C0 File Offset: 0x000782C0
		internal void m00097f()
		{
			this.f000fa7 = 1;
		}

		// Token: 0x06001A3D RID: 6717 RVA: 0x0007A0CC File Offset: 0x000782CC
		internal void m000980()
		{
			this.f000fa7 = 0;
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06001A3E RID: 6718 RVA: 0x0007A0D8 File Offset: 0x000782D8
		internal bool p000255
		{
			get
			{
				return this.f000f46 != null && this.f000f46.IsComposite && this.f000fa7 == 0;
			}
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06001A3F RID: 6719 RVA: 0x0007A0FC File Offset: 0x000782FC
		internal bool p000256
		{
			get
			{
				return this.f000f46 != null && this.f000f46.IsComposite && this.f000fa7 == 1;
			}
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06001A40 RID: 6720 RVA: 0x0007A120 File Offset: 0x00078320
		internal bool p000201
		{
			get
			{
				return this.f000f46 == null || 0 > this.f000fa7;
			}
		}

		// Token: 0x06001A41 RID: 6721 RVA: 0x0007A138 File Offset: 0x00078338
		internal bool m000981(CompositeNode p0)
		{
			return this.f000f46 == p0 && this.p000256;
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06001A42 RID: 6722 RVA: 0x0007A14C File Offset: 0x0007834C
		internal Paragraph p000257
		{
			get
			{
				if (this.f000f46 is Paragraph)
				{
					return (Paragraph)this.f000f46;
				}
				return (Paragraph)this.f000f46.ParentNode;
			}
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06001A43 RID: 6723 RVA: 0x0007A178 File Offset: 0x00078378
		internal bool p000258
		{
			get
			{
				return (this.f000f46 is Paragraph && this.p000255) || (this.f000f46.ParentNode is Paragraph && this.f000f46 == this.f000f46.ParentNode.FirstChild && this.f000fa7 == 0);
			}
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06001A44 RID: 6724 RVA: 0x0007A1D4 File Offset: 0x000783D4
		internal bool p000259
		{
			get
			{
				return this.f000f46 is Table && this.p000255;
			}
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06001A45 RID: 6725 RVA: 0x0007A1EC File Offset: 0x000783EC
		// (set) Token: 0x06001A46 RID: 6726 RVA: 0x0007A1F4 File Offset: 0x000783F4
		internal Node p00020a
		{
			get
			{
				return this.f000f46;
			}
			set
			{
				this.f000f46 = value;
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06001A47 RID: 6727 RVA: 0x0007A200 File Offset: 0x00078400
		// (set) Token: 0x06001A48 RID: 6728 RVA: 0x0007A208 File Offset: 0x00078408
		internal int p000193
		{
			get
			{
				return this.f000fa7;
			}
			set
			{
				this.f000fa7 = value;
			}
		}

		// Token: 0x040017FD RID: 6141
		private int f000087;

		// Token: 0x040017FE RID: 6142
		private Node f000f46;

		// Token: 0x040017FF RID: 6143
		private int f000fa7;
	}
}
