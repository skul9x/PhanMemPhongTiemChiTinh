using System;
using Aspose.Words.NS038;
using Aspose.Words.NS039;
using Aspose.Words.NS040;
using Aspose.Words.NS068;

namespace Aspose.Words.NS074
{
	// Token: 0x02000609 RID: 1545
	internal class c000680 : c0005ed
	{
		// Token: 0x06003AF8 RID: 15096 RVA: 0x0013B944 File Offset: 0x00139B44
		public c000680()
		{
			this.f000542 = new c0001c8();
			this.f001d7f = new c000681(this.f000542);
		}

		// Token: 0x06003AF9 RID: 15097 RVA: 0x0013B974 File Offset: 0x00139B74
		public void m000931(c0005eb p0)
		{
			p0.Accept(this);
		}

		// Token: 0x06003AFA RID: 15098 RVA: 0x0013B980 File Offset: 0x00139B80
		public void m000707()
		{
			this.f001d7f.m001202();
		}

		// Token: 0x06003AFB RID: 15099 RVA: 0x0013B990 File Offset: 0x00139B90
		public override void VisitPageStart(c0005ee page)
		{
			this.f001d7f.m001132(page.p0000e9, page.p0000b3);
		}

		// Token: 0x06003AFC RID: 15100 RVA: 0x0013B9AC File Offset: 0x00139BAC
		public override void VisitPageEnd(c0005ee page)
		{
			this.f001d7f.m001133();
		}

		// Token: 0x06003AFD RID: 15101 RVA: 0x0013B9BC File Offset: 0x00139BBC
		public override void VisitCanvasStart(c0005f9 canvas)
		{
			this.f001d7f.p000547.m001207(canvas);
		}

		// Token: 0x06003AFE RID: 15102 RVA: 0x0013B9D0 File Offset: 0x00139BD0
		public override void VisitCanvasEnd(c0005f9 canvas)
		{
			this.f001d7f.p000547.m0011a1();
		}

		// Token: 0x06003AFF RID: 15103 RVA: 0x0013B9E4 File Offset: 0x00139BE4
		public override void VisitGlyphs(c0005ef glyphs)
		{
			this.f001d7f.p000547.m00120a(glyphs);
		}

		// Token: 0x06003B00 RID: 15104 RVA: 0x0013B9F8 File Offset: 0x00139BF8
		public override void VisitPathStart(c0005f1 path)
		{
			this.f001d7f.p000547.m001208(path);
		}

		// Token: 0x06003B01 RID: 15105 RVA: 0x0013BA0C File Offset: 0x00139C0C
		public override void VisitPathEnd(c0005f1 path)
		{
			this.f001d7f.p000547.m0011a3();
		}

		// Token: 0x06003B02 RID: 15106 RVA: 0x0013BA20 File Offset: 0x00139C20
		public override void VisitImage(c0005fa image)
		{
			switch (image.p0001b0)
			{
			case enum0002b8.f00078f:
			case enum0002b8.f000b9c:
			case enum0002b8.f000b9b:
			case enum0002b8.f000b9e:
			case enum0002b8.f000eae:
			case enum0002b8.f000eaf:
				this.f001d7f.p000547.m001209(image);
				return;
			case enum0002b8.f000b99:
			case enum0002b8.f000741:
			{
				c0005f9 c0005f = this.f001ba9.m000171(image);
				c0005f.Accept(this);
				break;
			}
			case enum0002b8.f000b9a:
				break;
			default:
				return;
			}
		}

		// Token: 0x06003B03 RID: 15107 RVA: 0x0013BA88 File Offset: 0x00139C88
		public override void VisitBookmark(c0005fb bookmark)
		{
			this.f001d7f.m001203(bookmark);
		}

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06003B04 RID: 15108 RVA: 0x0013BA98 File Offset: 0x00139C98
		public c000684 p000264
		{
			get
			{
				return this.f001d7f.p000264;
			}
		}

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x06003B05 RID: 15109 RVA: 0x0013BAA8 File Offset: 0x00139CA8
		public c0001c8 p00008a
		{
			get
			{
				return this.f000542;
			}
		}

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x06003B06 RID: 15110 RVA: 0x0013BAB0 File Offset: 0x00139CB0
		// (set) Token: 0x06003B07 RID: 15111 RVA: 0x0013BAB8 File Offset: 0x00139CB8
		public string p000546
		{
			get
			{
				return this.f001d80;
			}
			set
			{
				this.f001d80 = value;
			}
		}

		// Token: 0x04002AF9 RID: 11001
		private readonly c0001c8 f000542;

		// Token: 0x04002AFA RID: 11002
		private readonly c000681 f001d7f;

		// Token: 0x04002AFB RID: 11003
		private string f001d80;

		// Token: 0x04002AFC RID: 11004
		private readonly c0002f9 f001ba9 = new c0002f9();
	}
}
