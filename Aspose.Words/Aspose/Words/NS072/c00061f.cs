using System;
using System.IO;
using Aspose.Words.NS038;
using Aspose.Words.NS039;
using Aspose.Words.NS068;

namespace Aspose.Words.NS072
{
	// Token: 0x020005A5 RID: 1445
	internal class c00061f : c0005ed
	{
		// Token: 0x060037CF RID: 14287 RVA: 0x0012F31C File Offset: 0x0012D51C
		public c00061f(Stream stream) : this(stream, new c00061b())
		{
		}

		// Token: 0x060037D0 RID: 14288 RVA: 0x0012F32C File Offset: 0x0012D52C
		public c00061f(Stream stream, c00061b options) : this(new c000620(stream, options))
		{
		}

		// Token: 0x060037D1 RID: 14289 RVA: 0x0012F33C File Offset: 0x0012D53C
		public c00061f(c000620 pdfDoc)
		{
			this.f001ba8 = pdfDoc;
		}

		// Token: 0x060037D2 RID: 14290 RVA: 0x0012F358 File Offset: 0x0012D558
		public void m000931(c0005eb p0)
		{
			p0.Accept(this);
		}

		// Token: 0x060037D3 RID: 14291 RVA: 0x0012F364 File Offset: 0x0012D564
		public void m000707()
		{
			this.f001ba8.m000707();
		}

		// Token: 0x060037D4 RID: 14292 RVA: 0x0012F374 File Offset: 0x0012D574
		public override void VisitPageStart(c0005ee page)
		{
			this.f001ba8.m001132(page.p00013c);
		}

		// Token: 0x060037D5 RID: 14293 RVA: 0x0012F388 File Offset: 0x0012D588
		public override void VisitPageEnd(c0005ee page)
		{
			this.f001ba8.m001133();
		}

		// Token: 0x060037D6 RID: 14294 RVA: 0x0012F398 File Offset: 0x0012D598
		public override void VisitCanvasStart(c0005f9 canvas)
		{
			this.f001ba8.p000231.m0011a0(canvas);
		}

		// Token: 0x060037D7 RID: 14295 RVA: 0x0012F3AC File Offset: 0x0012D5AC
		public override void VisitCanvasEnd(c0005f9 canvas)
		{
			this.f001ba8.p000231.m0011a1(canvas);
		}

		// Token: 0x060037D8 RID: 14296 RVA: 0x0012F3C0 File Offset: 0x0012D5C0
		public override void VisitGlyphs(c0005ef glyphs)
		{
			this.f001ba8.p000231.m0010d4(glyphs);
		}

		// Token: 0x060037D9 RID: 14297 RVA: 0x0012F3D4 File Offset: 0x0012D5D4
		public override void VisitPathStart(c0005f1 path)
		{
			this.f001ba8.p000231.m0011a2(path);
		}

		// Token: 0x060037DA RID: 14298 RVA: 0x0012F3E8 File Offset: 0x0012D5E8
		public override void VisitPathEnd(c0005f1 path)
		{
			this.f001ba8.p000231.m0011a3(path);
		}

		// Token: 0x060037DB RID: 14299 RVA: 0x0012F3FC File Offset: 0x0012D5FC
		public override void VisitPathFigureStart(c0005f2 pathFigure)
		{
			this.f001ba8.p000231.m0011a5(pathFigure);
		}

		// Token: 0x060037DC RID: 14300 RVA: 0x0012F410 File Offset: 0x0012D610
		public override void VisitPathFigureEnd(c0005f2 pathFigure)
		{
			this.f001ba8.p000231.m0011a6(pathFigure);
		}

		// Token: 0x060037DD RID: 14301 RVA: 0x0012F424 File Offset: 0x0012D624
		public override void VisitPolyLineSegment(c0005f3 segment)
		{
			this.f001ba8.p000231.m0011a7(segment);
		}

		// Token: 0x060037DE RID: 14302 RVA: 0x0012F438 File Offset: 0x0012D638
		public override void VisitBezierSegment(c0005f6 segment)
		{
			this.f001ba8.p000231.m0011a8(segment);
		}

		// Token: 0x060037DF RID: 14303 RVA: 0x0012F44C File Offset: 0x0012D64C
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
				this.f001ba8.p000231.m0011a9(image);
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

		// Token: 0x060037E0 RID: 14304 RVA: 0x0012F4B4 File Offset: 0x0012D6B4
		public override void VisitBookmark(c0005fb bookmark)
		{
			this.f001ba8.p000231.m0011ae(bookmark);
		}

		// Token: 0x060037E1 RID: 14305 RVA: 0x0012F4C8 File Offset: 0x0012D6C8
		public override void VisitOutlineItem(c0005fc outlineItem)
		{
			this.f001ba8.p000231.m001197(outlineItem);
		}

		// Token: 0x060037E2 RID: 14306 RVA: 0x0012F4DC File Offset: 0x0012D6DC
		public override void VisitFormFieldText(c0005fe field)
		{
			this.f001ba8.p0004de.m000063(field, this.f001ba8.p000231);
		}

		// Token: 0x060037E3 RID: 14307 RVA: 0x0012F4FC File Offset: 0x0012D6FC
		public override void VisitFormComboBox(c000600 field)
		{
			this.f001ba8.p0004de.m000063(field, this.f001ba8.p000231);
		}

		// Token: 0x060037E4 RID: 14308 RVA: 0x0012F51C File Offset: 0x0012D71C
		public override void VisitFormFieldCheckbox(c0005ff field)
		{
			this.f001ba8.p0004de.m000063(field, this.f001ba8.p000231);
		}

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x060037E5 RID: 14309 RVA: 0x0012F53C File Offset: 0x0012D73C
		public c000620 p0004db
		{
			get
			{
				return this.f001ba8;
			}
		}

		// Token: 0x0400286C RID: 10348
		private readonly c000620 f001ba8;

		// Token: 0x0400286D RID: 10349
		private readonly c0002f9 f001ba9 = new c0002f9();
	}
}
