using System;
using System.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x02000050 RID: 80
	public class Font : i0001d9, i000274
	{
		// Token: 0x060004F0 RID: 1264 RVA: 0x0000C7F4 File Offset: 0x0000A9F4
		internal Font(i0001ff parent, StyleCollection styles)
		{
			this.f000a4c = parent;
			this.f000545 = styles;
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0000C80C File Offset: 0x0000AA0C
		internal Font() : this(new c0001fe(), null)
		{
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0000C81C File Offset: 0x0000AA1C
		public void ClearFormatting()
		{
			this.f000a4c.m0006d1();
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x0000C82C File Offset: 0x0000AA2C
		// (set) Token: 0x060004F4 RID: 1268 RVA: 0x0000C834 File Offset: 0x0000AA34
		public string Name
		{
			get
			{
				return this.NameAscii;
			}
			set
			{
				c0001c3.m000651(value, "value");
				this.NameOther = value;
				this.NameFarEast = value;
				this.NameBi = value;
				this.NameAscii = value;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0000C870 File Offset: 0x0000AA70
		// (set) Token: 0x060004F6 RID: 1270 RVA: 0x0000C884 File Offset: 0x0000AA84
		public string NameAscii
		{
			get
			{
				return (string)this.m0006a1(230);
			}
			set
			{
				c0001c3.m000651(value, "value");
				this.f000a4c.m0006d0(230, value);
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x0000C8A4 File Offset: 0x0000AAA4
		// (set) Token: 0x060004F8 RID: 1272 RVA: 0x0000C8B8 File Offset: 0x0000AAB8
		public string NameBi
		{
			get
			{
				return (string)this.m0006a1(270);
			}
			set
			{
				c0001c3.m000651(value, "value");
				this.f000a4c.m0006d0(270, value);
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x0000C8D8 File Offset: 0x0000AAD8
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x0000C8EC File Offset: 0x0000AAEC
		public string NameFarEast
		{
			get
			{
				return (string)this.m0006a1(235);
			}
			set
			{
				c0001c3.m000651(value, "value");
				this.f000a4c.m0006d0(235, value);
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x0000C90C File Offset: 0x0000AB0C
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x0000C920 File Offset: 0x0000AB20
		public string NameOther
		{
			get
			{
				return (string)this.m0006a1(240);
			}
			set
			{
				c0001c3.m000651(value, "value");
				this.f000a4c.m0006d0(240, value);
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x0000C940 File Offset: 0x0000AB40
		internal enum0001bd p0002ed
		{
			get
			{
				return (enum0001bd)this.m0006a1(400);
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x0000C954 File Offset: 0x0000AB54
		// (set) Token: 0x060004FF RID: 1279 RVA: 0x0000C96C File Offset: 0x0000AB6C
		public double Size
		{
			get
			{
				return c00026e.m000803((int)this.m0006a1(190));
			}
			set
			{
				this.f000a4c.m0006d0(190, c00026e.m000802(value));
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x0000C98C File Offset: 0x0000AB8C
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x0000C9A4 File Offset: 0x0000ABA4
		public double SizeBi
		{
			get
			{
				return c00026e.m000803((int)this.m0006a1(350));
			}
			set
			{
				this.f000a4c.m0006d0(350, c00026e.m000802(value));
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x0000C9C4 File Offset: 0x0000ABC4
		// (set) Token: 0x06000503 RID: 1283 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public bool Bold
		{
			get
			{
				return this.m000c0b(60);
			}
			set
			{
				this.m000c0c(60, value);
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x0000C9DC File Offset: 0x0000ABDC
		// (set) Token: 0x06000505 RID: 1285 RVA: 0x0000C9EC File Offset: 0x0000ABEC
		public bool BoldBi
		{
			get
			{
				return this.m000c0b(250);
			}
			set
			{
				this.m000c0c(250, value);
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x0000C9FC File Offset: 0x0000ABFC
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x0000CA08 File Offset: 0x0000AC08
		public bool Italic
		{
			get
			{
				return this.m000c0b(70);
			}
			set
			{
				this.m000c0c(70, value);
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x0000CA14 File Offset: 0x0000AC14
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x0000CA24 File Offset: 0x0000AC24
		public bool ItalicBi
		{
			get
			{
				return this.m000c0b(260);
			}
			set
			{
				this.m000c0c(260, value);
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x0000CA34 File Offset: 0x0000AC34
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x0000CA48 File Offset: 0x0000AC48
		public Color Color
		{
			get
			{
				return (Color)this.m0006a1(160);
			}
			set
			{
				this.f000a4c.m0006d0(160, value);
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x0000CA60 File Offset: 0x0000AC60
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x0000CA6C File Offset: 0x0000AC6C
		public bool StrikeThrough
		{
			get
			{
				return this.m000c0b(80);
			}
			set
			{
				this.m000c0c(80, value);
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x0000CA78 File Offset: 0x0000AC78
		// (set) Token: 0x0600050F RID: 1295 RVA: 0x0000CA88 File Offset: 0x0000AC88
		public bool DoubleStrikeThrough
		{
			get
			{
				return this.m000c0b(300);
			}
			set
			{
				this.m000c0c(300, value);
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x0000CA98 File Offset: 0x0000AC98
		// (set) Token: 0x06000511 RID: 1297 RVA: 0x0000CAA4 File Offset: 0x0000ACA4
		public bool Shadow
		{
			get
			{
				return this.m000c0b(100);
			}
			set
			{
				this.m000c0c(100, value);
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x0000CAB0 File Offset: 0x0000ACB0
		// (set) Token: 0x06000513 RID: 1299 RVA: 0x0000CABC File Offset: 0x0000ACBC
		public bool Outline
		{
			get
			{
				return this.m000c0b(90);
			}
			set
			{
				this.m000c0c(90, value);
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x0000CAC8 File Offset: 0x0000ACC8
		// (set) Token: 0x06000515 RID: 1301 RVA: 0x0000CAD8 File Offset: 0x0000ACD8
		public bool Emboss
		{
			get
			{
				return this.m000c0b(170);
			}
			set
			{
				this.m000c0c(170, value);
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x0000CAE8 File Offset: 0x0000ACE8
		// (set) Token: 0x06000517 RID: 1303 RVA: 0x0000CAF8 File Offset: 0x0000ACF8
		public bool Engrave
		{
			get
			{
				return this.m000c0b(180);
			}
			set
			{
				this.m000c0c(180, value);
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x0000CB08 File Offset: 0x0000AD08
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x0000CB14 File Offset: 0x0000AD14
		public bool Superscript
		{
			get
			{
				return this.p0002ef == enum000061.f0000e9;
			}
			set
			{
				if (value == this.Superscript)
				{
					return;
				}
				this.p0002ef = (value ? enum000061.f0000e9 : enum000061.f0000e8);
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x0000CB30 File Offset: 0x0000AD30
		// (set) Token: 0x0600051B RID: 1307 RVA: 0x0000CB3C File Offset: 0x0000AD3C
		public bool Subscript
		{
			get
			{
				return this.p0002ef == enum000061.f0000ea;
			}
			set
			{
				if (value == this.Subscript)
				{
					return;
				}
				this.p0002ef = (value ? enum000061.f0000ea : enum000061.f0000e8);
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x0000CB58 File Offset: 0x0000AD58
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x0000CB64 File Offset: 0x0000AD64
		public bool SmallCaps
		{
			get
			{
				return this.m000c0b(110);
			}
			set
			{
				this.m000c0c(110, value);
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x0000CB70 File Offset: 0x0000AD70
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x0000CB7C File Offset: 0x0000AD7C
		public bool AllCaps
		{
			get
			{
				return this.m000c0b(120);
			}
			set
			{
				this.m000c0c(120, value);
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x0000CB88 File Offset: 0x0000AD88
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x0000CB98 File Offset: 0x0000AD98
		public bool Hidden
		{
			get
			{
				return this.m000c0b(130);
			}
			set
			{
				this.m000c0c(130, value);
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x0000CBA8 File Offset: 0x0000ADA8
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x0000CBBC File Offset: 0x0000ADBC
		public Underline Underline
		{
			get
			{
				return (Underline)this.m0006a1(140);
			}
			set
			{
				this.f000a4c.m0006d0(140, value);
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x0000CBD4 File Offset: 0x0000ADD4
		// (set) Token: 0x06000525 RID: 1317 RVA: 0x0000CBE8 File Offset: 0x0000ADE8
		public Color UnderlineColor
		{
			get
			{
				return (Color)this.m0006a1(450);
			}
			set
			{
				this.f000a4c.m0006d0(450, value);
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x0000CC00 File Offset: 0x0000AE00
		// (set) Token: 0x06000527 RID: 1319 RVA: 0x0000CC14 File Offset: 0x0000AE14
		public int Scaling
		{
			get
			{
				return (int)this.m0006a1(290);
			}
			set
			{
				this.f000a4c.m0006d0(290, value);
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x0000CC2C File Offset: 0x0000AE2C
		// (set) Token: 0x06000529 RID: 1321 RVA: 0x0000CC44 File Offset: 0x0000AE44
		public double Spacing
		{
			get
			{
				return c00026e.m000806((int)this.m0006a1(150));
			}
			set
			{
				this.f000a4c.m0006d0(150, c00026e.m00040b(value));
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x0000CC64 File Offset: 0x0000AE64
		// (set) Token: 0x0600052B RID: 1323 RVA: 0x0000CC7C File Offset: 0x0000AE7C
		public double Position
		{
			get
			{
				return c00026e.m000803((int)this.m0006a1(200));
			}
			set
			{
				this.f000a4c.m0006d0(200, c00026e.m000802(value));
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x0000CC9C File Offset: 0x0000AE9C
		// (set) Token: 0x0600052D RID: 1325 RVA: 0x0000CCB4 File Offset: 0x0000AEB4
		public double Kerning
		{
			get
			{
				return c00026e.m000803((int)this.m0006a1(220));
			}
			set
			{
				this.f000a4c.m0006d0(220, c00026e.m000802(value));
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x0000CCD4 File Offset: 0x0000AED4
		// (set) Token: 0x0600052F RID: 1327 RVA: 0x0000CCE4 File Offset: 0x0000AEE4
		public Color HighlightColor
		{
			get
			{
				return (Color)this.m0006a1(20);
			}
			set
			{
				this.f000a4c.m0006d0(20, value);
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x0000CCFC File Offset: 0x0000AEFC
		// (set) Token: 0x06000531 RID: 1329 RVA: 0x0000CD10 File Offset: 0x0000AF10
		public TextEffect TextEffect
		{
			get
			{
				return (TextEffect)this.m0006a1(310);
			}
			set
			{
				this.f000a4c.m0006d0(310, value);
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x0000CD28 File Offset: 0x0000AF28
		// (set) Token: 0x06000533 RID: 1331 RVA: 0x0000CD38 File Offset: 0x0000AF38
		public bool Bidi
		{
			get
			{
				return this.m000c0b(265);
			}
			set
			{
				this.m000c0c(265, value);
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x0000CD48 File Offset: 0x0000AF48
		// (set) Token: 0x06000535 RID: 1333 RVA: 0x0000CD58 File Offset: 0x0000AF58
		public bool ComplexScript
		{
			get
			{
				return this.m000c0b(268);
			}
			set
			{
				this.m000c0c(268, value);
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x0000CD68 File Offset: 0x0000AF68
		// (set) Token: 0x06000537 RID: 1335 RVA: 0x0000CD78 File Offset: 0x0000AF78
		public bool NoProofing
		{
			get
			{
				return this.m000c0b(440);
			}
			set
			{
				this.m000c0c(440, value);
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x0000CD88 File Offset: 0x0000AF88
		// (set) Token: 0x06000539 RID: 1337 RVA: 0x0000CD9C File Offset: 0x0000AF9C
		public int LocaleId
		{
			get
			{
				return (int)this.m0006a1(380);
			}
			set
			{
				this.f000a4c.m0006d0(380, value);
				this.f000a4c.m0006d0(410, value);
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x0000CDCC File Offset: 0x0000AFCC
		// (set) Token: 0x0600053B RID: 1339 RVA: 0x0000CDE0 File Offset: 0x0000AFE0
		public int LocaleIdBi
		{
			get
			{
				return (int)this.m0006a1(340);
			}
			set
			{
				this.f000a4c.m0006d0(340, value);
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x0000CDF8 File Offset: 0x0000AFF8
		// (set) Token: 0x0600053D RID: 1341 RVA: 0x0000CE0C File Offset: 0x0000B00C
		public int LocaleIdFarEast
		{
			get
			{
				return (int)this.m0006a1(390);
			}
			set
			{
				this.f000a4c.m0006d0(390, value);
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x0000CE24 File Offset: 0x0000B024
		public Border Border
		{
			get
			{
				Border border = (Border)this.f000a4c.m0006cd(360);
				if (border == null)
				{
					border = new Border(this, 360);
					this.f000a4c.m0006d0(360, border);
				}
				return border;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x0000CE68 File Offset: 0x0000B068
		public Shading Shading
		{
			get
			{
				Shading shading = (Shading)this.f000a4c.m0006cd(370);
				if (shading == null)
				{
					shading = new Shading(this, 370);
					this.f000a4c.m0006d0(370, shading);
				}
				return shading;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x0000CEAC File Offset: 0x0000B0AC
		// (set) Token: 0x06000541 RID: 1345 RVA: 0x0000CEC4 File Offset: 0x0000B0C4
		public Style Style
		{
			get
			{
				return this.f000545.m000c6f(this.p0002ee, 10);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Document != this.f000545.Document)
				{
					throw new ArgumentException(string.Intern("This style belongs to a different document."));
				}
				if (value.Type != StyleType.Character)
				{
					throw new ArgumentException(string.Intern("This style is not a character style."));
				}
				this.p0002ee = value.p0002ee;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x0000CF2C File Offset: 0x0000B12C
		// (set) Token: 0x06000543 RID: 1347 RVA: 0x0000CF3C File Offset: 0x0000B13C
		public string StyleName
		{
			get
			{
				return this.Style.Name;
			}
			set
			{
				this.Style = this.f000545.m000c70(value);
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x0000CF50 File Offset: 0x0000B150
		// (set) Token: 0x06000545 RID: 1349 RVA: 0x0000CF60 File Offset: 0x0000B160
		public StyleIdentifier StyleIdentifier
		{
			get
			{
				return this.Style.StyleIdentifier;
			}
			set
			{
				this.Style = this.f000545.m000c71(value);
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x0000CF74 File Offset: 0x0000B174
		// (set) Token: 0x06000547 RID: 1351 RVA: 0x0000CFA8 File Offset: 0x0000B1A8
		internal int p0002ee
		{
			get
			{
				object obj = this.f000a4c.m0006cd(50);
				if (obj == null)
				{
					return (int)c0001fe.m0012dd(50);
				}
				return (int)obj;
			}
			set
			{
				this.f000a4c.m0006d0(50, value);
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x0000CFC0 File Offset: 0x0000B1C0
		// (set) Token: 0x06000549 RID: 1353 RVA: 0x0000CFD4 File Offset: 0x0000B1D4
		internal enum000061 p0002ef
		{
			get
			{
				return (enum000061)this.m0006a1(210);
			}
			set
			{
				this.f000a4c.m0006d0(210, value);
			}
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0000CFEC File Offset: 0x0000B1EC
		internal string m0006bc(enum0001bd p0)
		{
			switch (p0)
			{
			case enum0001bd.f00092e:
				return this.NameFarEast;
			case enum0001bd.f00092f:
				return this.NameBi;
			case enum0001bd.f000930:
				return this.Name;
			default:
				return this.NameOther;
			}
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0000D02C File Offset: 0x0000B22C
		internal float m000c09(bool p0)
		{
			double num = this.Size;
			if (!p0 && this.SmallCaps)
			{
				num *= 0.800000011920929;
			}
			if (this.Subscript || this.Superscript)
			{
				num *= 0.6200000047683716;
			}
			return (float)num;
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0000D078 File Offset: 0x0000B278
		internal object m0006a1(int p0)
		{
			return c000292.m0006a1(this.f000a4c, p0);
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0000D088 File Offset: 0x0000B288
		internal bool m000c0a(int p0)
		{
			object obj = this.f000a4c.m0006cd(p0);
			return obj != null;
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0000D0AC File Offset: 0x0000B2AC
		private bool m000c0b(int p0)
		{
			return c000272.m000817((enum000165)this.m0006a1(p0));
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0000D0C0 File Offset: 0x0000B2C0
		private void m000c0c(int p0, bool p1)
		{
			this.f000a4c.m0006d0(p0, c000272.m000816(p1));
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x0000D0DC File Offset: 0x0000B2DC
		internal i0001ff p000212
		{
			get
			{
				return this.f000a4c;
			}
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0000D0E4 File Offset: 0x0000B2E4
		object i000274.m000818(int p0)
		{
			return this.f000a4c.m0006cd(p0);
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0000D0F4 File Offset: 0x0000B2F4
		object i000274.m000819(int p0)
		{
			return this.f000a4c.m0006cf(p0);
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0000D104 File Offset: 0x0000B304
		void i000274.m00081a(int p0, object p1)
		{
			this.f000a4c.m0006d0(p0, p1);
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0000D114 File Offset: 0x0000B314
		object i0001d9.m00069c(int p0)
		{
			return this.f000a4c.m0006cf(p0);
		}

		// Token: 0x04000314 RID: 788
		internal const float f0015c3 = 0.8f;

		// Token: 0x04000315 RID: 789
		internal const float f0015c4 = 0.62f;

		// Token: 0x04000316 RID: 790
		internal const float f0015c5 = 0.1f;

		// Token: 0x04000317 RID: 791
		internal const float f0015c6 = 0.35f;

		// Token: 0x04000318 RID: 792
		private readonly i0001ff f000a4c;

		// Token: 0x04000319 RID: 793
		private readonly StyleCollection f000545;
	}
}
