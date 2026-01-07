using System;
using System.Collections;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.NS012;
using Aspose.Words.NS032;
using Aspose.Words.NS034;
using Aspose.Words.Tables;

namespace Aspose.Words.NS062
{
	// Token: 0x020004C2 RID: 1218
	internal class c000539 : DocumentVisitor, i000218
	{
		// Token: 0x06002C0A RID: 11274 RVA: 0x000FCECC File Offset: 0x000FB0CC
		internal c00053c m000de7(string p0)
		{
			c0000de c0000de = new c0000de(p0);
			this.f00012d = new c00053c(c0000de, this.p0003be);
			this.f000542.p000089.m000063(c0000de);
			return this.f00012d;
		}

		// Token: 0x06002C0B RID: 11275 RVA: 0x000FCF0C File Offset: 0x000FB10C
		void i000218.m0006fa(c000216 p0)
		{
			this.f001788 = p0;
			this.f001955 = false;
			this.f001956 = false;
			this.f001957 = false;
			this.f001947 = new c00053a();
			this.m000de8();
		}

		// Token: 0x06002C0C RID: 11276 RVA: 0x000FCF3C File Offset: 0x000FB13C
		private void m000de8()
		{
			this.f001959 = new c0000da();
			this.f001958 = new c0000da();
			this.f001953 = new ArrayList();
			this.f001954 = new ArrayList();
			this.f00178a = new c000550(this);
			this.f001794 = new c000552(this);
			this.f00195a = new c000554(this);
			this.f00195b = new c000555(this);
			this.f00195c = new c000543(this);
			this.f00195d = new c000556(this);
			this.f00195e = new c000557(this);
			this.f00195f = new c000558(this);
			this.f001961 = new c000551(this);
			this.f001962 = new c000559(this);
			this.f001960 = new c00055c(this);
			this.f000542 = new c0000d4();
			c00007f.m000146(this.f001788.f000ade);
			this.f001963 = new c00055d(this);
			this.f001963.m000006();
			c00053b c00053b = new c00053b(this);
			c00053b.m000006();
			c00053e c00053e = new c00053e(this);
			c00053e.m000006();
			c00053f c00053f = new c00053f(this);
			c00053f.m000006();
			c00054f c00054f = new c00054f(this);
			c00054f.m000006();
			if (this.f001788.f000ade.IsTemplate)
			{
				this.f000542.m00024e(this.f001788.f000a71, "application/vnd.oasis.opendocument.text-template", 697438692L);
				return;
			}
			this.f000542.m00024e(this.f001788.f000a71, "application/vnd.oasis.opendocument.text", 204654174L);
		}

		// Token: 0x06002C0D RID: 11277 RVA: 0x000FD0B4 File Offset: 0x000FB2B4
		internal void m000de9()
		{
			this.f00194c = 0;
			this.f001950 = 0;
			this.f00194e = 0;
			this.f00013a = 0;
			this.f00194f = 0;
			this.f001951 = 0;
			this.f000162 = 0;
			this.f0001c6 = 0;
			this.f0001cc = 0;
			this.f001952 = 0;
			this.f00194d = 0;
		}

		// Token: 0x06002C0E RID: 11278 RVA: 0x000FD110 File Offset: 0x000FB310
		public override VisitorAction VisitDocumentStart(Document doc)
		{
			this.f001947.Clear();
			return this.f001963.m000915();
		}

		// Token: 0x06002C0F RID: 11279 RVA: 0x000FD128 File Offset: 0x000FB328
		public override VisitorAction VisitDocumentEnd(Document doc)
		{
			return this.f00195a.m000916();
		}

		// Token: 0x06002C10 RID: 11280 RVA: 0x000FD138 File Offset: 0x000FB338
		public override VisitorAction VisitBodyStart(Body body)
		{
			this.f001956 = (body.ParentSection.PageSetup.SectionStart == SectionStart.NewPage);
			this.f001948 = null;
			return VisitorAction.Continue;
		}

		// Token: 0x06002C11 RID: 11281 RVA: 0x000FD15C File Offset: 0x000FB35C
		public override VisitorAction VisitBodyEnd(Body body)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x06002C12 RID: 11282 RVA: 0x000FD160 File Offset: 0x000FB360
		public override VisitorAction VisitSectionStart(Section section)
		{
			return this.f00195b.m000e70(section);
		}

		// Token: 0x06002C13 RID: 11283 RVA: 0x000FD170 File Offset: 0x000FB370
		public override VisitorAction VisitSectionEnd(Section section)
		{
			return this.f00195b.m000e71(section);
		}

		// Token: 0x06002C14 RID: 11284 RVA: 0x000FD180 File Offset: 0x000FB380
		public override VisitorAction VisitParagraphStart(Paragraph paragraph)
		{
			return this.f00195c.m000af1(paragraph);
		}

		// Token: 0x06002C15 RID: 11285 RVA: 0x000FD190 File Offset: 0x000FB390
		public override VisitorAction VisitParagraphEnd(Paragraph paragraph)
		{
			return this.f00195c.m000e1a(paragraph);
		}

		// Token: 0x06002C16 RID: 11286 RVA: 0x000FD1A0 File Offset: 0x000FB3A0
		public override VisitorAction VisitBookmarkStart(BookmarkStart bookmarkStart)
		{
			return this.f00195d.m00094e(bookmarkStart);
		}

		// Token: 0x06002C17 RID: 11287 RVA: 0x000FD1B0 File Offset: 0x000FB3B0
		public override VisitorAction VisitBookmarkEnd(BookmarkEnd bookmarkEnd)
		{
			return this.f00195d.m00094f(bookmarkEnd);
		}

		// Token: 0x06002C18 RID: 11288 RVA: 0x000FD1C0 File Offset: 0x000FB3C0
		public override VisitorAction VisitFootnoteStart(Footnote footnote)
		{
			return this.f00195e.m000e73(footnote);
		}

		// Token: 0x06002C19 RID: 11289 RVA: 0x000FD1D0 File Offset: 0x000FB3D0
		public override VisitorAction VisitFootnoteEnd(Footnote footnote)
		{
			return this.f00195e.m000e74(footnote);
		}

		// Token: 0x06002C1A RID: 11290 RVA: 0x000FD1E0 File Offset: 0x000FB3E0
		public override VisitorAction VisitHeaderFooterStart(HeaderFooter headerFooter)
		{
			return this.f00195f.m000e75(headerFooter);
		}

		// Token: 0x06002C1B RID: 11291 RVA: 0x000FD1F0 File Offset: 0x000FB3F0
		public override VisitorAction VisitHeaderFooterEnd(HeaderFooter headerFooter)
		{
			return this.f00195f.m000e76(headerFooter);
		}

		// Token: 0x06002C1C RID: 11292 RVA: 0x000FD200 File Offset: 0x000FB400
		public override VisitorAction VisitCommentStart(Comment comment)
		{
			return this.f001960.m000e88(comment);
		}

		// Token: 0x06002C1D RID: 11293 RVA: 0x000FD210 File Offset: 0x000FB410
		public override VisitorAction VisitCommentEnd(Comment comment)
		{
			return this.f001960.m000e89(comment);
		}

		// Token: 0x06002C1E RID: 11294 RVA: 0x000FD220 File Offset: 0x000FB420
		public override VisitorAction VisitRun(Run run)
		{
			return this.f001961.m000e5e(run);
		}

		// Token: 0x06002C1F RID: 11295 RVA: 0x000FD230 File Offset: 0x000FB430
		public override VisitorAction VisitSpecialChar(SpecialChar specialChar)
		{
			return this.f001961.m000e5e(specialChar);
		}

		// Token: 0x06002C20 RID: 11296 RVA: 0x000FD240 File Offset: 0x000FB440
		public override VisitorAction VisitTableStart(Table table)
		{
			return this.f001962.m000e77(table);
		}

		// Token: 0x06002C21 RID: 11297 RVA: 0x000FD250 File Offset: 0x000FB450
		public override VisitorAction VisitTableEnd(Table table)
		{
			return this.f001962.m000e79(table);
		}

		// Token: 0x06002C22 RID: 11298 RVA: 0x000FD260 File Offset: 0x000FB460
		public override VisitorAction VisitRowStart(Row row)
		{
			return this.f001962.m000e7a(row);
		}

		// Token: 0x06002C23 RID: 11299 RVA: 0x000FD270 File Offset: 0x000FB470
		public override VisitorAction VisitRowEnd(Row row)
		{
			return this.f001962.m000e7b(row);
		}

		// Token: 0x06002C24 RID: 11300 RVA: 0x000FD280 File Offset: 0x000FB480
		public override VisitorAction VisitCellStart(Cell cell)
		{
			return this.f001962.m000e7c(cell);
		}

		// Token: 0x06002C25 RID: 11301 RVA: 0x000FD290 File Offset: 0x000FB490
		public override VisitorAction VisitCellEnd(Cell cell)
		{
			return this.f001962.m000e7d(cell);
		}

		// Token: 0x06002C26 RID: 11302 RVA: 0x000FD2A0 File Offset: 0x000FB4A0
		public override VisitorAction VisitShapeStart(Shape shape)
		{
			return this.f001794.m0001c1(shape);
		}

		// Token: 0x06002C27 RID: 11303 RVA: 0x000FD2B0 File Offset: 0x000FB4B0
		public override VisitorAction VisitShapeEnd(Shape shape)
		{
			return this.f001794.m0001c2(shape);
		}

		// Token: 0x06002C28 RID: 11304 RVA: 0x000FD2C0 File Offset: 0x000FB4C0
		public override VisitorAction VisitFieldStart(FieldStart fieldStart)
		{
			return this.f00178a.m000e4c(fieldStart);
		}

		// Token: 0x06002C29 RID: 11305 RVA: 0x000FD2D0 File Offset: 0x000FB4D0
		public override VisitorAction VisitFieldSeparator(FieldSeparator fieldSeparator)
		{
			return this.f00178a.m000e4e(fieldSeparator);
		}

		// Token: 0x06002C2A RID: 11306 RVA: 0x000FD2E0 File Offset: 0x000FB4E0
		public override VisitorAction VisitFieldEnd(FieldEnd fieldEnd)
		{
			return this.f00178a.m000e4d(fieldEnd);
		}

		// Token: 0x06002C2B RID: 11307 RVA: 0x000FD2F0 File Offset: 0x000FB4F0
		internal string m000dea()
		{
			return string.Format("CT{0}", ++this.p0003c8);
		}

		// Token: 0x06002C2C RID: 11308 RVA: 0x000FD320 File Offset: 0x000FB520
		internal void m000deb(Node p0, Section p1)
		{
			if (!p0.p0002fd)
			{
				this.f001948 = p0;
				return;
			}
			if (p0.ParentNode is Body && p1.ParentNode != null && !p1.p0002fd)
			{
				this.f001948 = null;
				return;
			}
			this.f001948 = p0.ParentNode;
		}

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06002C2D RID: 11309 RVA: 0x000FD370 File Offset: 0x000FB570
		internal c0000d4 p00008a
		{
			get
			{
				return this.f000542;
			}
		}

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x06002C2E RID: 11310 RVA: 0x000FD378 File Offset: 0x000FB578
		internal bool p0003be
		{
			get
			{
				return this.f001788.f000ade.SaveOptions.ExportPrettyFormat;
			}
		}

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06002C2F RID: 11311 RVA: 0x000FD390 File Offset: 0x000FB590
		internal Document p00001f
		{
			get
			{
				return this.f001788.f000ade;
			}
		}

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06002C30 RID: 11312 RVA: 0x000FD3A0 File Offset: 0x000FB5A0
		// (set) Token: 0x06002C31 RID: 11313 RVA: 0x000FD3A8 File Offset: 0x000FB5A8
		internal Section p0000e5
		{
			get
			{
				return this.f000729;
			}
			set
			{
				this.f000729 = value;
			}
		}

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06002C32 RID: 11314 RVA: 0x000FD3B4 File Offset: 0x000FB5B4
		// (set) Token: 0x06002C33 RID: 11315 RVA: 0x000FD3BC File Offset: 0x000FB5BC
		internal c00053c p000277
		{
			get
			{
				return this.f00012d;
			}
			set
			{
				this.f00012d = value;
			}
		}

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x06002C34 RID: 11316 RVA: 0x000FD3C8 File Offset: 0x000FB5C8
		internal bool p0003bf
		{
			get
			{
				return this.f00194a == enum00054d.f0019d4 || this.f00194a == enum00054d.f0019d5;
			}
		}

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x06002C35 RID: 11317 RVA: 0x000FD3E0 File Offset: 0x000FB5E0
		internal bool p0003c0
		{
			get
			{
				return this.f00194a == enum00054d.f0019d4 || this.f00194a == enum00054d.f0019d8;
			}
		}

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x06002C36 RID: 11318 RVA: 0x000FD3F8 File Offset: 0x000FB5F8
		internal bool p0003c1
		{
			get
			{
				return this.f00194a == enum00054d.f0019d9 || this.f00194a == enum00054d.f0019d5;
			}
		}

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x06002C37 RID: 11319 RVA: 0x000FD410 File Offset: 0x000FB610
		// (set) Token: 0x06002C38 RID: 11320 RVA: 0x000FD418 File Offset: 0x000FB618
		internal enum00054d p0003c2
		{
			get
			{
				return this.f00194a;
			}
			set
			{
				this.f00194a = value;
			}
		}

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x06002C39 RID: 11321 RVA: 0x000FD424 File Offset: 0x000FB624
		// (set) Token: 0x06002C3A RID: 11322 RVA: 0x000FD42C File Offset: 0x000FB62C
		internal int p0003c3
		{
			get
			{
				return this.f00194b;
			}
			set
			{
				this.f00194b = value;
			}
		}

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06002C3B RID: 11323 RVA: 0x000FD438 File Offset: 0x000FB638
		// (set) Token: 0x06002C3C RID: 11324 RVA: 0x000FD440 File Offset: 0x000FB640
		internal int p0003c4
		{
			get
			{
				return this.f00194c;
			}
			set
			{
				this.f00194c = value;
			}
		}

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06002C3D RID: 11325 RVA: 0x000FD44C File Offset: 0x000FB64C
		// (set) Token: 0x06002C3E RID: 11326 RVA: 0x000FD454 File Offset: 0x000FB654
		internal int p0003c5
		{
			get
			{
				return this.f00194d;
			}
			set
			{
				this.f00194d = value;
			}
		}

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x06002C3F RID: 11327 RVA: 0x000FD460 File Offset: 0x000FB660
		// (set) Token: 0x06002C40 RID: 11328 RVA: 0x000FD468 File Offset: 0x000FB668
		internal int p0003c6
		{
			get
			{
				return this.f001950;
			}
			set
			{
				this.f001950 = value;
			}
		}

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x06002C41 RID: 11329 RVA: 0x000FD474 File Offset: 0x000FB674
		// (set) Token: 0x06002C42 RID: 11330 RVA: 0x000FD47C File Offset: 0x000FB67C
		internal int p0003c7
		{
			get
			{
				return this.f00194e;
			}
			set
			{
				this.f00194e = value;
			}
		}

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06002C43 RID: 11331 RVA: 0x000FD488 File Offset: 0x000FB688
		// (set) Token: 0x06002C44 RID: 11332 RVA: 0x000FD490 File Offset: 0x000FB690
		internal int p000025
		{
			get
			{
				return this.f00013a;
			}
			set
			{
				this.f00013a = value;
			}
		}

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06002C45 RID: 11333 RVA: 0x000FD49C File Offset: 0x000FB69C
		// (set) Token: 0x06002C46 RID: 11334 RVA: 0x000FD4A4 File Offset: 0x000FB6A4
		internal int p0003c8
		{
			get
			{
				return this.f00194f;
			}
			set
			{
				this.f00194f = value;
			}
		}

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06002C47 RID: 11335 RVA: 0x000FD4B0 File Offset: 0x000FB6B0
		// (set) Token: 0x06002C48 RID: 11336 RVA: 0x000FD4B8 File Offset: 0x000FB6B8
		internal int p0003c9
		{
			get
			{
				return this.f001951;
			}
			set
			{
				this.f001951 = value;
			}
		}

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06002C49 RID: 11337 RVA: 0x000FD4C4 File Offset: 0x000FB6C4
		// (set) Token: 0x06002C4A RID: 11338 RVA: 0x000FD4CC File Offset: 0x000FB6CC
		internal int p000037
		{
			get
			{
				return this.f000162;
			}
			set
			{
				this.f000162 = value;
			}
		}

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06002C4B RID: 11339 RVA: 0x000FD4D8 File Offset: 0x000FB6D8
		// (set) Token: 0x06002C4C RID: 11340 RVA: 0x000FD4E0 File Offset: 0x000FB6E0
		internal int p0003ca
		{
			get
			{
				return this.f0001c6;
			}
			set
			{
				this.f0001c6 = value;
			}
		}

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06002C4D RID: 11341 RVA: 0x000FD4EC File Offset: 0x000FB6EC
		// (set) Token: 0x06002C4E RID: 11342 RVA: 0x000FD4F4 File Offset: 0x000FB6F4
		internal int p0003cb
		{
			get
			{
				return this.f0001cc;
			}
			set
			{
				this.f0001cc = value;
			}
		}

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06002C4F RID: 11343 RVA: 0x000FD500 File Offset: 0x000FB700
		// (set) Token: 0x06002C50 RID: 11344 RVA: 0x000FD508 File Offset: 0x000FB708
		internal int p0003cc
		{
			get
			{
				return this.f001952;
			}
			set
			{
				this.f001952 = value;
			}
		}

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x06002C51 RID: 11345 RVA: 0x000FD514 File Offset: 0x000FB714
		// (set) Token: 0x06002C52 RID: 11346 RVA: 0x000FD51C File Offset: 0x000FB71C
		internal ArrayList p0003cd
		{
			get
			{
				return this.f001953;
			}
			set
			{
				this.f001953 = value;
			}
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x06002C53 RID: 11347 RVA: 0x000FD528 File Offset: 0x000FB728
		// (set) Token: 0x06002C54 RID: 11348 RVA: 0x000FD530 File Offset: 0x000FB730
		internal ArrayList p0003ce
		{
			get
			{
				return this.f001954;
			}
			set
			{
				this.f001954 = value;
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06002C55 RID: 11349 RVA: 0x000FD53C File Offset: 0x000FB73C
		// (set) Token: 0x06002C56 RID: 11350 RVA: 0x000FD544 File Offset: 0x000FB744
		internal bool p0003cf
		{
			get
			{
				return this.f001955;
			}
			set
			{
				this.f001955 = value;
			}
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06002C57 RID: 11351 RVA: 0x000FD550 File Offset: 0x000FB750
		// (set) Token: 0x06002C58 RID: 11352 RVA: 0x000FD558 File Offset: 0x000FB758
		internal bool p0003d0
		{
			get
			{
				return this.f001956;
			}
			set
			{
				this.f001956 = value;
			}
		}

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06002C59 RID: 11353 RVA: 0x000FD564 File Offset: 0x000FB764
		// (set) Token: 0x06002C5A RID: 11354 RVA: 0x000FD56C File Offset: 0x000FB76C
		internal bool p0003d1
		{
			get
			{
				return this.f001957;
			}
			set
			{
				this.f001957 = value;
			}
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06002C5B RID: 11355 RVA: 0x000FD578 File Offset: 0x000FB778
		// (set) Token: 0x06002C5C RID: 11356 RVA: 0x000FD580 File Offset: 0x000FB780
		internal c0000da p0003d2
		{
			get
			{
				return this.f001958;
			}
			set
			{
				this.f001958 = value;
			}
		}

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06002C5D RID: 11357 RVA: 0x000FD58C File Offset: 0x000FB78C
		// (set) Token: 0x06002C5E RID: 11358 RVA: 0x000FD594 File Offset: 0x000FB794
		internal c0000da p0003d3
		{
			get
			{
				return this.f001959;
			}
			set
			{
				this.f001959 = value;
			}
		}

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06002C5F RID: 11359 RVA: 0x000FD5A0 File Offset: 0x000FB7A0
		// (set) Token: 0x06002C60 RID: 11360 RVA: 0x000FD5A8 File Offset: 0x000FB7A8
		internal Node p0002a8
		{
			get
			{
				return this.f001948;
			}
			set
			{
				this.f001948 = value;
			}
		}

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06002C61 RID: 11361 RVA: 0x000FD5B4 File Offset: 0x000FB7B4
		// (set) Token: 0x06002C62 RID: 11362 RVA: 0x000FD5BC File Offset: 0x000FB7BC
		internal Paragraph p0003d4
		{
			get
			{
				return this.f001949;
			}
			set
			{
				this.f001949 = value;
			}
		}

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x06002C63 RID: 11363 RVA: 0x000FD5C8 File Offset: 0x000FB7C8
		// (set) Token: 0x06002C64 RID: 11364 RVA: 0x000FD5D0 File Offset: 0x000FB7D0
		internal c00053a p0003d5
		{
			get
			{
				return this.f001947;
			}
			set
			{
				this.f001947 = value;
			}
		}

		// Token: 0x040023CE RID: 9166
		private c00053a f001947;

		// Token: 0x040023CF RID: 9167
		private Node f001948;

		// Token: 0x040023D0 RID: 9168
		private Paragraph f001949;

		// Token: 0x040023D1 RID: 9169
		private c0000d4 f000542;

		// Token: 0x040023D2 RID: 9170
		private c000216 f001788;

		// Token: 0x040023D3 RID: 9171
		private Section f000729;

		// Token: 0x040023D4 RID: 9172
		private c00053c f00012d;

		// Token: 0x040023D5 RID: 9173
		private enum00054d f00194a;

		// Token: 0x040023D6 RID: 9174
		private int f00194b;

		// Token: 0x040023D7 RID: 9175
		private int f00194c;

		// Token: 0x040023D8 RID: 9176
		private int f00194d;

		// Token: 0x040023D9 RID: 9177
		private int f00194e;

		// Token: 0x040023DA RID: 9178
		private int f00013a;

		// Token: 0x040023DB RID: 9179
		private int f00194f;

		// Token: 0x040023DC RID: 9180
		private int f001950;

		// Token: 0x040023DD RID: 9181
		private int f001951;

		// Token: 0x040023DE RID: 9182
		private int f000162;

		// Token: 0x040023DF RID: 9183
		private int f0001c6;

		// Token: 0x040023E0 RID: 9184
		private int f0001cc;

		// Token: 0x040023E1 RID: 9185
		private int f001952;

		// Token: 0x040023E2 RID: 9186
		private ArrayList f001953;

		// Token: 0x040023E3 RID: 9187
		private ArrayList f001954;

		// Token: 0x040023E4 RID: 9188
		private bool f001955;

		// Token: 0x040023E5 RID: 9189
		private bool f001956;

		// Token: 0x040023E6 RID: 9190
		private bool f001957;

		// Token: 0x040023E7 RID: 9191
		private c0000da f001958;

		// Token: 0x040023E8 RID: 9192
		private c0000da f001959;

		// Token: 0x040023E9 RID: 9193
		private c000550 f00178a;

		// Token: 0x040023EA RID: 9194
		private c000552 f001794;

		// Token: 0x040023EB RID: 9195
		private c000554 f00195a;

		// Token: 0x040023EC RID: 9196
		private c000555 f00195b;

		// Token: 0x040023ED RID: 9197
		private c000543 f00195c;

		// Token: 0x040023EE RID: 9198
		private c000556 f00195d;

		// Token: 0x040023EF RID: 9199
		private c000557 f00195e;

		// Token: 0x040023F0 RID: 9200
		private c000558 f00195f;

		// Token: 0x040023F1 RID: 9201
		private c00055c f001960;

		// Token: 0x040023F2 RID: 9202
		private c000551 f001961;

		// Token: 0x040023F3 RID: 9203
		private c000559 f001962;

		// Token: 0x040023F4 RID: 9204
		private c00055d f001963;
	}
}
