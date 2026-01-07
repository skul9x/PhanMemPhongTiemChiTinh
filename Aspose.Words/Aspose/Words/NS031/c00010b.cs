using System;
using System.Collections;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS023;
using Aspose.Words.NS040;
using Aspose.Words.NS041;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x02000330 RID: 816
	internal abstract class c00010b : c0004c1
	{
		// Token: 0x06001C8B RID: 7307 RVA: 0x00093E04 File Offset: 0x00092004
		protected c00010b(c0001c8 package, c0001f2 documentPart, DocumentBase doc) : base(doc)
		{
			this.f000542 = package;
			this.f001e29 = documentPart;
			this.f00093a = new c000109(this.f001e29);
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x00093E44 File Offset: 0x00092044
		internal void m00001a()
		{
			c0000eb.m00001a(this);
			c00010d.m00001a(this);
			c0000cc.m00001a(this);
			c0000cd.m00001a(this);
			c0000cb.m00001a(this);
			c0000ca.m00001a(this);
			this.f001f9f = new c00010a(this);
			this.DoRead();
			base.m0013a3();
		}

		// Token: 0x06001C8D RID: 7309
		protected abstract void DoRead();

		// Token: 0x06001C8E RID: 7310 RVA: 0x00093E84 File Offset: 0x00092084
		protected void m00007a(DocumentBase p0)
		{
			base.m000abb(new Section(p0));
			base.m000abb(new Body(p0));
			string p0001e = this.p0000a5.p0001e3;
			while (this.p0000a5.m000238(p0001e))
			{
				if (this.p0000a5.p0001e3 == "sectPr")
				{
					Body body = (Body)base.p000653;
					c000104.m00001a(this, body.ParentSection.p0000ae);
				}
				else
				{
					bool flag = c000119.m000238(this);
					if (flag)
					{
						base.m000abd(NodeType.Body);
						base.m000abd(NodeType.Section);
						base.m000abb(new Section(p0));
						base.m000abb(new Body(p0));
					}
				}
			}
			base.m000abd(NodeType.Body);
			base.m000abd(NodeType.Section);
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06001C8F RID: 7311 RVA: 0x00093F3C File Offset: 0x0009213C
		public override c0004c6 p0000a5
		{
			get
			{
				return this.f00093a;
			}
		}

		// Token: 0x06001C90 RID: 7312 RVA: 0x00093F44 File Offset: 0x00092144
		public override c0001b9 m0004a4(string p0)
		{
			string p = this.m0004a6(p0);
			c0001f2 c0001f = this.f000542.m00068a(p);
			if (c0001f == null)
			{
				return null;
			}
			if (!c0001f5.m0006bd(c0001f.p0000a4))
			{
				return null;
			}
			c0001f5 c0001f2 = new c0001f5(c0001f.p0000a4);
			return c0001f2.p00016e;
		}

		// Token: 0x06001C91 RID: 7313 RVA: 0x00093F8C File Offset: 0x0009218C
		public override byte[] m0004a5(string p0)
		{
			string p = this.m0004a6(p0);
			byte[] p2;
			if (!c0001c3.m00064e(p))
			{
				p2 = c0001c3.m00064a();
			}
			else
			{
				c0001f2 c0001f = this.f000542.m00068a(p);
				p2 = c0001f.p0000a4.ToArray();
				if (c0001f.p00016a == "image/x-pcz")
				{
					p2 = c0002a1.m000898(p2);
				}
			}
			return base.m0013a4(p2);
		}

		// Token: 0x06001C92 RID: 7314 RVA: 0x00093FEC File Offset: 0x000921EC
		public override string m0004a6(string p0)
		{
			return this.f00093a.m0004a6(p0);
		}

		// Token: 0x06001C93 RID: 7315 RVA: 0x00093FFC File Offset: 0x000921FC
		public override bool m0004a7(string p0)
		{
			c0001c9 c0001c = this.f00093a.m0012b6(p0);
			return c0001c.p000139;
		}

		// Token: 0x06001C94 RID: 7316 RVA: 0x0009401C File Offset: 0x0009221C
		public override void m0004ab()
		{
		}

		// Token: 0x06001C95 RID: 7317 RVA: 0x00094020 File Offset: 0x00092220
		public override void m0004ac(ShapeBase p0)
		{
			c000119.m00001a(this, p0);
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x0009402C File Offset: 0x0009222C
		internal override Footnote m000364(FootnoteType p0, int p1)
		{
			return this.f001f9f.m000364(p0, p1);
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x0009403C File Offset: 0x0009223C
		internal override void m0013a9(int p0, Comment p1)
		{
			this.f001f9e.Add(p0, p1);
		}

		// Token: 0x06001C98 RID: 7320 RVA: 0x00094050 File Offset: 0x00092250
		internal override Comment m0013aa(int p0)
		{
			return (Comment)this.f001f9e[p0];
		}

		// Token: 0x06001C99 RID: 7321 RVA: 0x00094068 File Offset: 0x00092268
		internal override bool m0013a8(string p0, string p1)
		{
			throw new InvalidOperationException("Not expected to call this.");
		}

		// Token: 0x06001C9A RID: 7322 RVA: 0x00094074 File Offset: 0x00092274
		internal override void m0013ab(string p0)
		{
			string p = this.m0004a6(p0);
			c0001f2 part = this.f000542.m00068a(p);
			this.f001f9d.Push(this.f00093a);
			this.f00093a = new c000109(part);
		}

		// Token: 0x06001C9B RID: 7323 RVA: 0x000940B4 File Offset: 0x000922B4
		internal c0004c6 m001400(string p0)
		{
			c0001f2 c0001f = this.f000542.m00068b(this.f001e29, p0);
			if (c0001f == null)
			{
				return null;
			}
			this.f001f9d.Push(this.f00093a);
			this.f00093a = new c000109(c0001f);
			return this.f00093a;
		}

		// Token: 0x06001C9C RID: 7324 RVA: 0x000940FC File Offset: 0x000922FC
		internal override void m0013ac()
		{
			this.f00093a = (c000109)this.f001f9d.Pop();
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06001C9D RID: 7325 RVA: 0x00094114 File Offset: 0x00092314
		internal c0001c8 p00008a
		{
			get
			{
				return this.f000542;
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06001C9E RID: 7326 RVA: 0x0009411C File Offset: 0x0009231C
		internal c0001f2 p0006ba
		{
			get
			{
				return this.f001e29;
			}
		}

		// Token: 0x04001918 RID: 6424
		private readonly c0001c8 f000542;

		// Token: 0x04001919 RID: 6425
		private readonly c0001f2 f001e29;

		// Token: 0x0400191A RID: 6426
		private c000109 f00093a;

		// Token: 0x0400191B RID: 6427
		private readonly Stack f001f9d = new Stack();

		// Token: 0x0400191C RID: 6428
		private readonly Hashtable f001f9e = new Hashtable();

		// Token: 0x0400191D RID: 6429
		private c00010a f001f9f;
	}
}
