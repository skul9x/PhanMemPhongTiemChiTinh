using System;
using Aspose.Words.NS012;

namespace Aspose.Words
{
	// Token: 0x02000060 RID: 96
	public abstract class Inline : Node, i0001ff, i000200, i000289
	{
		// Token: 0x060005A0 RID: 1440 RVA: 0x0000D8A0 File Offset: 0x0000BAA0
		internal Inline(DocumentBase doc, c0001fe runPr) : base(doc)
		{
			if (runPr == null)
			{
				throw new ArgumentNullException("runPr");
			}
			this.f000adb = runPr;
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0000D8C0 File Offset: 0x0000BAC0
		public Paragraph ParentParagraph
		{
			get
			{
				return (Paragraph)base.GetAncestor(typeof(Paragraph));
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x0000D8D8 File Offset: 0x0000BAD8
		public Font Font
		{
			get
			{
				if (this.f000a0a == null)
				{
					this.f000a0a = new Font(this, base.Document.Styles);
				}
				return this.f000a0a;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x0000D900 File Offset: 0x0000BB00
		public bool IsInsertRevision
		{
			get
			{
				return c000292.m000879(this);
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x0000D908 File Offset: 0x0000BB08
		public bool IsDeleteRevision
		{
			get
			{
				return c000292.m00087a(this);
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x0000D910 File Offset: 0x0000BB10
		internal Style p000636
		{
			get
			{
				return c000292.m000874(this);
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0000D918 File Offset: 0x0000BB18
		// (set) Token: 0x060005A7 RID: 1447 RVA: 0x0000D920 File Offset: 0x0000BB20
		internal c0001fe p00017e
		{
			get
			{
				return this.f000adb;
			}
			set
			{
				this.f000adb = value;
			}
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0000D92C File Offset: 0x0000BB2C
		public override Node Clone(bool isCloneChildren)
		{
			Inline inline = (Inline)base.Clone(isCloneChildren);
			inline.f000adb = (c0001fe)this.f000adb.Clone();
			inline.f000a0a = null;
			return inline;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0000D964 File Offset: 0x0000BB64
		internal c0001fe m000875(bool p0)
		{
			return c000292.m000875(this, p0);
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0000D970 File Offset: 0x0000BB70
		internal void m000876(c0001fe p0, bool p1)
		{
			c000292.m000876(this, p0, p1);
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0000D97C File Offset: 0x0000BB7C
		object i0001ff.m0006cd(int p0)
		{
			return this.f000adb.m0006ed(p0);
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x0000D98C File Offset: 0x0000BB8C
		int i0001ff.p0002d9
		{
			get
			{
				return this.f000adb.p000006;
			}
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0000D99C File Offset: 0x0000BB9C
		void i0001ff.m0006ce(int p0, out int p1, out object p2)
		{
			p1 = this.f000adb.m00006c(p0);
			p2 = this.f000adb.m00006b(p0);
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0000D9BC File Offset: 0x0000BBBC
		object i0001ff.m0006cf(int p0)
		{
			return c000292.m0006ee(this, p0);
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0000D9C8 File Offset: 0x0000BBC8
		void i0001ff.m0006d0(int p0, object p1)
		{
			this.f000adb.SetAttr(p0, p1);
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0000D9D8 File Offset: 0x0000BBD8
		void i0001ff.m0006d1()
		{
			this.f000adb.ClearAttrs();
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0000D9E8 File Offset: 0x0000BBE8
		c0001fe i000200.m0006d2()
		{
			return this.f000adb;
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0000D9F0 File Offset: 0x0000BBF0
		c0001fe i000289.m000871()
		{
			return this.f000adb;
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0000D9F8 File Offset: 0x0000BBF8
		Paragraph i000289.m000872()
		{
			return this.ParentParagraph;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0000DA00 File Offset: 0x0000BC00
		DocumentBase i000289.m000873()
		{
			return base.Document;
		}

		// Token: 0x04000352 RID: 850
		private c0001fe f000adb;

		// Token: 0x04000353 RID: 851
		private Font f000a0a;
	}
}
