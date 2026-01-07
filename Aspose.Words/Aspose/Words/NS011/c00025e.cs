using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS016;
using Aspose.Words.NS038;
using Aspose.Words.NS058;

namespace Aspose.Words.NS011
{
	// Token: 0x0200011A RID: 282
	internal class c00025e
	{
		// Token: 0x06000B4A RID: 2890 RVA: 0x0002BFA8 File Offset: 0x0002A1A8
		internal c00025e(c00025d context)
		{
			this.f000129 = context;
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x0002BFD0 File Offset: 0x0002A1D0
		internal void m00001a(c000266 p0, ShapeBase p1)
		{
			this.f00012c = p1;
			this.f000bab = p0;
			this.f000bac = null;
			int i = 0;
			while (i < p0.p000006)
			{
				c000265 c = (c000265)p0.m00006b(i);
				int num = c.p0000a6 & -64;
				int num2 = num;
				if (num2 <= 704)
				{
					if (num2 <= 320)
					{
						if (num2 <= 128)
						{
							if (num2 != 0)
							{
								if (num2 != 64)
								{
									if (num2 != 128)
									{
										goto IL_291;
									}
									this.m00007b(c);
								}
								else
								{
									this.m0007b2(c);
								}
							}
							else
							{
								this.m0007b1(c);
							}
						}
						else if (num2 != 192)
						{
							if (num2 != 256)
							{
								if (num2 != 320)
								{
									goto IL_291;
								}
								this.m0007b5(c);
							}
							else
							{
								this.m0007b4(c);
							}
						}
						else
						{
							this.m0007b3(c);
						}
					}
					else if (num2 <= 512)
					{
						if (num2 != 384)
						{
							if (num2 != 448)
							{
								if (num2 != 512)
								{
									goto IL_291;
								}
								this.m000578(c);
							}
							else
							{
								this.m0007b6(c, num);
							}
						}
						else
						{
							this.m000575(c);
						}
					}
					else if (num2 != 576)
					{
						if (num2 != 640)
						{
							if (num2 != 704)
							{
								goto IL_291;
							}
							this.m0007b9(c);
						}
						else
						{
							this.m0007b8(c);
						}
					}
					else
					{
						this.m0007b7(c);
					}
				}
				else
				{
					if (num2 <= 1344)
					{
						if (num2 <= 896)
						{
							if (num2 == 768)
							{
								this.m00025c(c);
								goto IL_29C;
							}
							if (num2 == 832)
							{
								this.m00058d(c);
								goto IL_29C;
							}
							if (num2 != 896)
							{
								goto IL_291;
							}
							this.m0007ba(c);
							goto IL_29C;
						}
						else
						{
							if (num2 == 1024)
							{
								this.m0007bb(c);
								goto IL_29C;
							}
							if (num2 == 1280)
							{
								this.m00058a(c);
								goto IL_29C;
							}
							if (num2 != 1344)
							{
								goto IL_291;
							}
						}
					}
					else if (num2 <= 1536)
					{
						if (num2 != 1408 && num2 != 1472 && num2 != 1536)
						{
							goto IL_291;
						}
					}
					else if (num2 <= 1728)
					{
						if (num2 != 1600)
						{
							if (num2 != 1728)
							{
								goto IL_291;
							}
							this.m0007bc(c);
							goto IL_29C;
						}
					}
					else
					{
						if (num2 == 1792)
						{
							this.m0007bd(c);
							goto IL_29C;
						}
						if (num2 != 1984)
						{
							goto IL_291;
						}
						this.m0007be(c);
						goto IL_29C;
					}
					this.m0007b6(c, num);
				}
				IL_29C:
				i++;
				continue;
				IL_291:
				c00025e.m0007bf(c.p0000a6);
				goto IL_29C;
			}
			c00026b.m0007eb(this.f00012c.p00027b);
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x0002C29C File Offset: 0x0002A49C
		private void m0007b1(c000265 p0)
		{
			int p0001c = p0.p0001c9;
			int p0000a = p0.p0000a6;
			if (p0000a == 4)
			{
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			}
			c00025e.m0007bf(p0.p0000a6);
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0002C2E0 File Offset: 0x0002A4E0
		private void m0007b2(c000265 p0)
		{
			int p0001c = p0.p0001c9;
			int p0000a = p0.p0000a6;
			if (p0000a == 127)
			{
				c00025e.m0007c0(this.f00012c, 119, p0001c);
				c00025e.m0007c0(this.f00012c, 120, p0001c);
				c00025e.m0007c0(this.f00012c, 121, p0001c);
				c00025e.m0007c0(this.f00012c, 122, p0001c);
				c00025e.m0007c0(this.f00012c, 123, p0001c);
				c00025e.m0007c0(this.f00012c, 124, p0001c);
				c00025e.m0007c0(this.f00012c, 125, p0001c);
				c00025e.m0007c0(this.f00012c, 126, p0001c);
				c00025e.m0007c0(this.f00012c, 127, p0001c);
				return;
			}
			c00025e.m0007bf(p0.p0000a6);
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0002C38C File Offset: 0x0002A58C
		private void m00007b(c000265 p0)
		{
			int p0001c = p0.p0001c9;
			int p0000a = p0.p0000a6;
			switch (p0000a)
			{
			case 128:
			case 138:
				break;
			case 129:
			case 130:
			case 131:
			case 132:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 133:
				this.f00012c.m000558(p0.p0000a6, (TextBoxWrapMode)p0001c);
				return;
			case 134:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 135:
				this.f00012c.m000558(p0.p0000a6, (enum0001a2)p0001c);
				return;
			case 136:
				this.f00012c.m000558(p0.p0000a6, (LayoutFlow)p0001c);
				return;
			case 137:
				this.f00012c.m000558(p0.p0000a6, (enum0001a8)p0001c);
				return;
			case 139:
			case 140:
			case 141:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			default:
				if (p0000a == 191)
				{
					c00025e.m0007c0(this.f00012c, 187, p0001c);
					c00025e.m0007c0(this.f00012c, 188, p0001c);
					c00025e.m0007c0(this.f00012c, 189, p0001c);
					c00025e.m0007c0(this.f00012c, 190, p0001c);
					c00025e.m0007c0(this.f00012c, 191, p0001c);
					return;
				}
				c00025e.m0007bf(p0.p0000a6);
				break;
			}
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x0002C504 File Offset: 0x0002A704
		private void m0007b3(c000265 p0)
		{
			int p0001c = p0.p0001c9;
			int p0000a = p0.p0000a6;
			switch (p0000a)
			{
			case 192:
			case 193:
			case 197:
			{
				c000267 c = (c000267)p0;
				this.f00012c.m000558(p0.p0000a6, c.p000158);
				return;
			}
			case 194:
				this.f00012c.m000558(p0.p0000a6, (TextPathAlignment)p0001c);
				return;
			case 195:
			case 196:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			default:
				if (p0000a != 255)
				{
					c00025e.m0007bf(p0.p0000a6);
					return;
				}
				c00025e.m0007c0(this.f00012c, 240, p0001c);
				c00025e.m0007c0(this.f00012c, 241, p0001c);
				c00025e.m0007c0(this.f00012c, 242, p0001c);
				c00025e.m0007c0(this.f00012c, 243, p0001c);
				c00025e.m0007c0(this.f00012c, 244, p0001c);
				c00025e.m0007c0(this.f00012c, 245, p0001c);
				c00025e.m0007c0(this.f00012c, 246, p0001c);
				c00025e.m0007c0(this.f00012c, 247, p0001c);
				c00025e.m0007c0(this.f00012c, 248, p0001c);
				c00025e.m0007c0(this.f00012c, 249, p0001c);
				c00025e.m0007c0(this.f00012c, 250, p0001c);
				c00025e.m0007c0(this.f00012c, 251, p0001c);
				c00025e.m0007c0(this.f00012c, 252, p0001c);
				c00025e.m0007c0(this.f00012c, 253, p0001c);
				c00025e.m0007c0(this.f00012c, 254, p0001c);
				c00025e.m0007c0(this.f00012c, 255, p0001c);
				return;
			}
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x0002C6BC File Offset: 0x0002A8BC
		private void m0007b4(c000265 p0)
		{
			int p0001c = p0.p0001c9;
			int p0000a = p0.p0000a6;
			switch (p0000a)
			{
			case 256:
			case 257:
			case 258:
			case 259:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 260:
			{
				if (!this.f00012c.CanHaveImage)
				{
					this.f00012c.m001378(ShapeType.Image);
				}
				c00024d c00024d = this.m0000c8(p0001c);
				byte[] p = (c00024d != null) ? c00024d.p00003d : c0001c3.m00064a();
				Shape shape = (Shape)this.f00012c;
				shape.ImageData.m000bfb(p);
				return;
			}
			case 261:
			{
				c000267 c = (c000267)p0;
				string p2 = c.p000158;
				c000268 c2 = (c000268)this.f000bab.get_p000013(262);
				enum000044 @enum = (enum000044)((c2 != null) ? c2.p0001c9 : 0);
				if ((@enum & enum000044.f000094) != enum000044.f00008f)
				{
					this.f00012c.m000558(4104, p2);
					return;
				}
				this.f00012c.m000558(4103, p2);
				return;
			}
			case 262:
			case 267:
			case 284:
			case 286:
			case 287:
				return;
			case 263:
				this.f00012c.m000558(p0.p0000a6, c00004d.m00009d(p0001c));
				return;
			case 264:
			case 265:
			case 266:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 268:
			case 269:
			case 270:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 271:
			case 272:
			case 273:
			case 274:
			case 275:
			case 276:
			case 277:
			case 278:
			case 279:
			case 280:
			case 281:
				break;
			case 282:
			case 283:
			case 285:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			default:
				if (p0000a == 319)
				{
					c00025e.m0007c0(this.f00012c, 316, p0001c);
					c00025e.m0007c0(this.f00012c, 317, p0001c);
					c00025e.m0007c0(this.f00012c, 318, p0001c);
					c00025e.m0007c0(this.f00012c, 319, p0001c);
					c00025e.m0007c0(this.f00012c, 313, p0001c);
					return;
				}
				break;
			}
			c00025e.m0007bf(p0.p0000a6);
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0002C904 File Offset: 0x0002AB04
		private void m0007b5(c000265 p0)
		{
			int p0001c = p0.p0001c9;
			int p0000a = p0.p0000a6;
			switch (p0000a)
			{
			case 320:
				if (!this.f00012c.IsGroup)
				{
					this.f00012c.p000629 = p0001c;
					return;
				}
				break;
			case 321:
				if (!this.f00012c.IsGroup)
				{
					this.f00012c.p00062a = p0001c;
					return;
				}
				break;
			case 322:
				if (!this.f00012c.IsGroup)
				{
					this.f00012c.m001383(p0001c - this.f00012c.p000629);
					return;
				}
				break;
			case 323:
				if (!this.f00012c.IsGroup)
				{
					this.f00012c.m001384(p0001c - this.f00012c.p00062a);
					return;
				}
				break;
			case 324:
				this.f00012c.m000558(p0.p0000a6, (enum00023e)p0001c);
				return;
			case 325:
			{
				c00026a c00026a = (c00026a)p0;
				c0002a3[] p = c00026a.m0007e1();
				this.f00012c.m000558(p0.p0000a6, p);
				return;
			}
			case 326:
			{
				c00026a c00026a2 = (c00026a)p0;
				c0002a2[] p2 = c00026a2.m0007e9();
				this.f00012c.m000558(p0.p0000a6, p2);
				return;
			}
			case 327:
			case 328:
			case 329:
			case 330:
			case 331:
			case 332:
			case 333:
			case 334:
			case 335:
			case 336:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 337:
			{
				c00026a c00026a3 = (c00026a)p0;
				c0002a3[] p3 = c00026a3.m0007e1();
				this.f00012c.m000558(p0.p0000a6, p3);
				return;
			}
			case 338:
			{
				c00026a c00026a4 = (c00026a)p0;
				int[] p4 = c00026a4.m0007ea();
				this.f00012c.m000558(p0.p0000a6, p4);
				return;
			}
			case 339:
			case 340:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 341:
			{
				c00026a c00026a5 = (c00026a)p0;
				c000191[] p5 = c00026a5.m0007e2();
				this.f00012c.m000558(p0.p0000a6, p5);
				return;
			}
			case 342:
			{
				c00026a c00026a6 = (c00026a)p0;
				c000193[] p6 = c00026a6.m0007e8();
				this.f00012c.m000558(p0.p0000a6, p6);
				return;
			}
			case 343:
			{
				c00026a c00026a7 = (c00026a)p0;
				c000190 c = c00026a7.m0007e4();
				this.f00012c.m000558(p0.p0000a6, c);
				return;
			}
			case 344:
				this.f00012c.m000558(p0.p0000a6, (enum0001ac)p0001c);
				return;
			default:
				if (p0000a != 377)
				{
					if (p0000a == 383)
					{
						c00025e.m0007c0(this.f00012c, 378, p0001c);
						c00025e.m0007c0(this.f00012c, 379, p0001c);
						c00025e.m0007c0(this.f00012c, 380, p0001c);
						c00025e.m0007c0(this.f00012c, 381, p0001c);
						c00025e.m0007c0(this.f00012c, 382, p0001c);
						c00025e.m0007c0(this.f00012c, 383, p0001c);
						return;
					}
					c00025e.m0007bf(p0.p0000a6);
				}
				break;
			}
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0002CC0C File Offset: 0x0002AE0C
		private void m000575(c000265 p0)
		{
			int p0001c = p0.p0001c9;
			switch (p0.p0000a6)
			{
			case 384:
				this.f00012c.m000558(p0.p0000a6, (enum0001a9)p0001c);
				return;
			case 385:
			case 387:
				this.f00012c.m000558(p0.p0000a6, c00004d.m00009d(p0001c));
				return;
			case 386:
			case 388:
			case 389:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 390:
			{
				c00024d c00024d = this.m0000c8(p0001c);
				if (c00024d != null)
				{
					this.f00012c.m000558(4111, c00024d.p00003d);
					this.f00012c.m000558(4122, c00024d.p0001b1);
					return;
				}
				return;
			}
			case 391:
			{
				c000267 c = (c000267)p0;
				this.f00012c.m000558(391, c.p000158);
				return;
			}
			case 392:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 393:
			case 394:
			case 395:
			case 396:
			case 397:
			case 398:
			case 399:
			case 400:
			case 401:
			case 402:
			case 403:
			case 404:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 405:
				this.f00012c.m000558(p0.p0000a6, (enum0001aa)p0001c);
				return;
			case 406:
			case 417:
			case 442:
				return;
			case 407:
			{
				c00026a c00026a = (c00026a)p0;
				this.f00012c.m000558(p0.p0000a6, c00026a.m0007df());
				return;
			}
			case 408:
			case 409:
			case 410:
			case 411:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 412:
				this.f00012c.m000558(p0.p0000a6, (enum0002a5)p0001c);
				return;
			case 414:
			case 415:
			case 416:
			case 418:
			case 419:
			case 420:
			case 421:
			case 422:
			case 423:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 447:
				c00025e.m0007c0(this.f00012c, 443, p0001c);
				c00025e.m0007c0(this.f00012c, 444, p0001c);
				c00025e.m0007c0(this.f00012c, 445, p0001c);
				c00025e.m0007c0(this.f00012c, 446, p0001c);
				c00025e.m0007c0(this.f00012c, 447, p0001c);
				c00025e.m0007c0(this.f00012c, 441, p0001c);
				c00025e.m0007c0(this.f00012c, 442, p0001c);
				return;
			}
			c00025e.m0007bf(p0.p0000a6);
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x0002CF18 File Offset: 0x0002B118
		private void m0007b6(c000265 p0, int p1)
		{
			if (p1 != 448)
			{
				return;
			}
			int p0001c = p0.p0001c9;
			switch (p0.p0000a6)
			{
			case 448:
			case 450:
				this.f00012c.m000558(p0.p0000a6, c00004d.m00009d(p0001c));
				return;
			case 449:
			case 451:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 452:
				this.f00012c.m000558(p0.p0000a6, (enum000295)p0001c);
				return;
			case 453:
			{
				c00024d c00024d = this.m0000c8(p0001c);
				if (c00024d != null)
				{
					this.f00012c.m000558(4110, c00024d.p00003d);
					this.f00012c.m000558(4121, c00024d.p0001b1);
					return;
				}
				return;
			}
			case 454:
			{
				c000267 c = (c000267)p0;
				this.f00012c.m000558(p0.p0000a6, c.p000158);
				return;
			}
			case 455:
			case 456:
			case 457:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 458:
				this.f00012c.m000558(p0.p0000a6, (enum0001aa)p0001c);
				return;
			case 459:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 460:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 461:
				this.f00012c.m000558(p0.p0000a6, (ShapeLineStyle)p0001c);
				return;
			case 462:
				this.f00012c.m000558(p0.p0000a6, (DashStyle)p0001c);
				return;
			case 463:
			case 480:
			case 504:
			case 505:
				return;
			case 464:
				this.f00012c.m000558(p0.p0000a6, (ArrowType)p0001c);
				return;
			case 465:
				this.f00012c.m000558(p0.p0000a6, (ArrowType)p0001c);
				return;
			case 466:
				this.f00012c.m000558(p0.p0000a6, (ArrowWidth)p0001c);
				return;
			case 467:
				this.f00012c.m000558(p0.p0000a6, (ArrowLength)p0001c);
				return;
			case 468:
				this.f00012c.m000558(p0.p0000a6, (ArrowWidth)p0001c);
				return;
			case 469:
				this.f00012c.m000558(p0.p0000a6, (ArrowLength)p0001c);
				return;
			case 470:
				this.f00012c.m000558(p0.p0000a6, (JoinStyle)p0001c);
				return;
			case 471:
				this.f00012c.m000558(p0.p0000a6, (EndCap)p0001c);
				return;
			case 473:
			case 474:
			case 475:
			case 476:
			case 477:
			case 478:
			case 479:
			case 481:
			case 482:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 511:
				c00025e.m0007c0(this.f00012c, 505, p0001c);
				c00025e.m0007c0(this.f00012c, 506, p0001c);
				c00025e.m0007c0(this.f00012c, 507, p0001c);
				c00025e.m0007c0(this.f00012c, 508, p0001c);
				c00025e.m0007c0(this.f00012c, 509, p0001c);
				c00025e.m0007c0(this.f00012c, 510, p0001c);
				c00025e.m0007c0(this.f00012c, 511, p0001c);
				c00025e.m0007c0(this.f00012c, 503, p0001c);
				c00025e.m0007c0(this.f00012c, 504, p0001c);
				return;
			}
			c00025e.m0007bf(p0.p0000a6);
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0002D308 File Offset: 0x0002B508
		private void m000578(c000265 p0)
		{
			int p0001c = p0.p0001c9;
			int p0000a = p0.p0000a6;
			switch (p0000a)
			{
			case 512:
				this.f00012c.m000558(p0.p0000a6, (enum000296)p0001c);
				return;
			case 513:
			case 514:
				this.f00012c.m000558(p0.p0000a6, c00004d.m00009d(p0001c));
				return;
			case 515:
			case 516:
			case 517:
			case 518:
			case 519:
			case 520:
			case 521:
			case 522:
			case 523:
			case 524:
			case 525:
			case 526:
			case 527:
			case 528:
			case 529:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 530:
			case 531:
			case 532:
			case 534:
			case 535:
			case 536:
			case 538:
			case 539:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 533:
			case 537:
				break;
			default:
				if (p0000a == 575)
				{
					c00025e.m0007c0(this.f00012c, 574, p0001c);
					c00025e.m0007c0(this.f00012c, 575, p0001c);
					return;
				}
				c00025e.m0007bf(p0.p0000a6);
				break;
			}
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x0002D440 File Offset: 0x0002B640
		private void m0007b7(c000265 p0)
		{
			int p0001c = p0.p0001c9;
			int p0000a = p0.p0000a6;
			switch (p0000a)
			{
			case 576:
				this.f00012c.m000558(p0.p0000a6, (enum000297)p0001c);
				return;
			case 577:
			case 578:
			case 579:
			case 580:
			case 581:
			case 582:
			case 583:
			case 584:
			case 585:
			case 586:
			case 587:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			default:
				if (p0000a != 639)
				{
					c00025e.m0007bf(p0.p0000a6);
					return;
				}
				c00025e.m0007c0(this.f00012c, 639, p0001c);
				return;
			}
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x0002D4F0 File Offset: 0x0002B6F0
		private void m0007b8(c000265 p0)
		{
			int p0001c = p0.p0001c9;
			int p0000a = p0.p0000a6;
			switch (p0000a)
			{
			case 640:
			case 641:
			case 642:
			case 643:
			case 644:
			case 645:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 646:
				this.f00012c.m000558(p0.p0000a6, (enum000298)p0001c);
				return;
			case 647:
				this.f00012c.m000558(p0.p0000a6, c00004d.m00009d(p0001c));
				return;
			case 648:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 649:
			case 650:
			case 651:
			case 653:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 652:
				break;
			default:
				if (p0000a == 703)
				{
					c00025e.m0007c0(this.f00012c, 700, p0001c);
					c00025e.m0007c0(this.f00012c, 701, p0001c);
					c00025e.m0007c0(this.f00012c, 702, p0001c);
					c00025e.m0007c0(this.f00012c, 703, p0001c);
					return;
				}
				c00025e.m0007bf(p0.p0000a6);
				break;
			}
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x0002D62C File Offset: 0x0002B82C
		private void m0007b9(c000265 p0)
		{
			int p0001c = p0.p0001c9;
			int p0000a = p0.p0000a6;
			switch (p0000a)
			{
			case 704:
			case 705:
			case 706:
			case 707:
			case 708:
			case 709:
			case 710:
			case 711:
			case 712:
			case 714:
			case 715:
			case 716:
			case 717:
			case 718:
			case 719:
			case 720:
			case 721:
			case 722:
			case 723:
			case 724:
			case 725:
			case 726:
			case 727:
			case 728:
			case 729:
			case 730:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 713:
				this.f00012c.m000558(p0.p0000a6, (enum000299)p0001c);
				return;
			default:
				if (p0000a != 767)
				{
					c00025e.m0007bf(p0.p0000a6);
					return;
				}
				c00025e.m0007c0(this.f00012c, 763, p0001c);
				c00025e.m0007c0(this.f00012c, 764, p0001c);
				c00025e.m0007c0(this.f00012c, 765, p0001c);
				c00025e.m0007c0(this.f00012c, 766, p0001c);
				c00025e.m0007c0(this.f00012c, 767, p0001c);
				return;
			}
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x0002D760 File Offset: 0x0002B960
		private void m00025c(c000265 p0)
		{
			int p0001c = p0.p0001c9;
			int p0000a = p0.p0000a6;
			switch (p0000a)
			{
			case 769:
				return;
			case 770:
			case 775:
			case 776:
				break;
			case 771:
				this.f00012c.m000558(p0.p0000a6, (enum0001a3)p0001c);
				return;
			case 772:
			case 773:
			case 774:
				this.f00012c.m000558(p0.p0000a6, (enum0001a6)p0001c);
				return;
			case 777:
				this.f00012c.m000558(p0.p0000a6, (enum00029a)p0001c);
				return;
			case 778:
				this.f00012c.m000558(p0.p0000a6, (enum00029b)p0001c);
				return;
			case 779:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			default:
				if (p0000a == 831)
				{
					c00025e.m0007c0(this.f00012c, 826, p0001c);
					c00025e.m0007c0(this.f00012c, 827, p0001c);
					c00025e.m0007c0(this.f00012c, 828, p0001c);
					c00025e.m0007c0(this.f00012c, 830, p0001c);
					return;
				}
				break;
			}
			c00025e.m0007bf(p0.p0000a6);
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x0002D888 File Offset: 0x0002BA88
		private void m00058d(c000265 p0)
		{
			int p0001c = p0.p0001c9;
			int p0000a = p0.p0000a6;
			switch (p0000a)
			{
			case 832:
				this.f00012c.m000558(p0.p0000a6, (enum00029d)p0001c);
				return;
			case 833:
			case 836:
			case 837:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 834:
				this.f00012c.m000558(p0.p0000a6, (enum00029e)p0001c);
				return;
			case 835:
				this.f00012c.m000558(p0.p0000a6, (enum0001bf)p0001c);
				return;
			default:
				if (p0000a != 895)
				{
					c00025e.m0007bf(p0.p0000a6);
					return;
				}
				c00025e.m0007c0(this.f00012c, 889, p0001c);
				c00025e.m0007c0(this.f00012c, 890, p0001c);
				c00025e.m0007c0(this.f00012c, 891, p0001c);
				c00025e.m0007c0(this.f00012c, 892, p0001c);
				c00025e.m0007c0(this.f00012c, 893, p0001c);
				c00025e.m0007c0(this.f00012c, 894, p0001c);
				c00025e.m0007c0(this.f00012c, 895, p0001c);
				return;
			}
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0002D9B8 File Offset: 0x0002BBB8
		private void m0007ba(c000265 p0)
		{
			int p0001c = p0.p0001c9;
			int p0000a = p0.p0000a6;
			switch (p0000a)
			{
			case 896:
			case 897:
			case 909:
			case 910:
			case 919:
			case 922:
			{
				c000267 c = (c000267)p0;
				this.f00012c.m000558(p0.p0000a6, c.p000158);
				return;
			}
			case 898:
			{
				c00023c c00023c = (c00023c)p0;
				this.f00012c.HRef = c0001c4.m00066b(c00023c.p00037e, c00023c.p00037f);
				if (c0001c3.m00064e(c00023c.p000138))
				{
					this.f00012c.Target = c00023c.p000138;
					return;
				}
				return;
			}
			case 899:
			{
				c00026a c00026a = (c00026a)p0;
				c0002a3[] p = c00026a.m0007e1();
				this.f00012c.m000558(p0.p0000a6, p);
				return;
			}
			case 900:
			case 901:
			case 902:
			case 903:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 904:
			case 917:
			case 918:
			case 927:
			case 928:
			case 933:
			case 937:
			case 938:
				return;
			case 905:
			case 906:
			case 907:
			case 908:
			case 921:
			case 929:
			case 930:
			case 931:
			case 932:
			case 934:
			case 935:
			case 936:
				break;
			case 911:
				this.f00012c.HorizontalAlignment = (HorizontalAlignment)p0001c;
				return;
			case 912:
				this.f00012c.RelativeHorizontalPosition = (RelativeHorizontalPosition)p0001c;
				return;
			case 913:
				this.f00012c.VerticalAlignment = (VerticalAlignment)p0001c;
				return;
			case 914:
				this.f00012c.RelativeVerticalPosition = (RelativeVerticalPosition)p0001c;
				return;
			case 915:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 916:
				this.f00012c.m000558(p0.p0000a6, (enum000233)p0001c);
				return;
			case 920:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 923:
			case 924:
			case 925:
			case 926:
				this.f00012c.m000558(p0.p0000a6, c00004d.m00009d(p0001c));
				return;
			default:
				if (p0000a == 959)
				{
					c00025e.m0007c0(this.f00012c, 953, p0001c);
					c00025e.m0007c0(this.f00012c, 954, p0001c);
					c00025e.m0007c0(this.f00012c, 955, p0001c);
					c00025e.m0007c0(this.f00012c, 956, p0001c);
					c00025e.m0007c0(this.f00012c, 957, p0001c);
					c00025e.m0007c0(this.f00012c, 958, p0001c);
					c00025e.m0007c0(this.f00012c, 959, p0001c);
					c00025e.m0007c0(this.f00012c, 944, p0001c);
					c00025e.m0007c0(this.f00012c, 945, p0001c);
					c00025e.m0007c0(this.f00012c, 946, p0001c);
					c00025e.m0007c0(this.f00012c, 947, p0001c);
					c00025e.m0007c0(this.f00012c, 948, p0001c);
					c00025e.m0007c0(this.f00012c, 950, p0001c);
					c00025e.m0007c0(this.f00012c, 951, p0001c);
					c00025e.m0007c0(this.f00012c, 952, p0001c);
					return;
				}
				break;
			}
			c00025e.m0007bf(p0.p0000a6);
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x0002DCE0 File Offset: 0x0002BEE0
		private void m0007bb(c000265 p0)
		{
			int p0001c = p0.p0001c9;
			int p0000a = p0.p0000a6;
			if (p0000a == 1087)
			{
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			}
			c00025e.m0007bf(p0.p0000a6);
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0002DD28 File Offset: 0x0002BF28
		private void m00058a(c000265 p0)
		{
			int p0001c = p0.p0001c9;
			int p0000a = p0.p0000a6;
			switch (p0000a)
			{
			case 1280:
				this.f00012c.m000558(p0.p0000a6, (enum000294)p0001c);
				return;
			case 1281:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 1282:
			case 1283:
				break;
			case 1284:
			{
				c00026a c00026a = (c00026a)p0;
				c0001c6[] p = c00026a.m0007e0();
				this.f00012c.m000558(p0.p0000a6, p);
				return;
			}
			case 1285:
			case 1286:
			case 1287:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			case 1288:
			{
				c00026a c00026a2 = (c00026a)p0;
				int[] p2 = c00026a2.m0007ea();
				this.f00012c.m000558(p0.p0000a6, p2);
				return;
			}
			case 1289:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			default:
				if (p0000a == 1343)
				{
					c00025e.m0007c0(this.f00012c, 1340, p0001c);
					c00025e.m0007c0(this.f00012c, 1341, p0001c);
					c00025e.m0007c0(this.f00012c, 1342, p0001c);
					if ((p0001c & 1) != 0)
					{
						this.f00012c.WrapType = WrapType.Inline;
						return;
					}
					return;
				}
				break;
			}
			c00025e.m0007bf(p0.p0000a6);
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x0002DE80 File Offset: 0x0002C080
		private void m0007bc(c000265 p0)
		{
			int p0001c = p0.p0001c9;
			int p0000a = p0.p0000a6;
			if (p0000a != 1728)
			{
				if (p0000a == 1791)
				{
					this.f00012c.m000558(p0.p0000a6, p0001c);
					return;
				}
				c00025e.m0007bf(p0.p0000a6);
			}
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x0002DED0 File Offset: 0x0002C0D0
		private void m0007bd(c000265 p0)
		{
			int p0001c = p0.p0001c9;
			int p0000a = p0.p0000a6;
			if (p0000a != 1792 && p0000a != 1855)
			{
				c00025e.m0007bf(p0.p0000a6);
			}
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x0002DF08 File Offset: 0x0002C108
		private void m0007be(c000265 p0)
		{
			int p0001c = p0.p0001c9;
			switch (p0.p0000a6)
			{
			case 1984:
			case 1985:
			case 1986:
			case 1987:
			case 1988:
			case 1989:
				this.f00012c.m000558(p0.p0000a6, p0001c);
				return;
			default:
				c00025e.m0007bf(p0.p0000a6);
				return;
			}
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x0002DF6C File Offset: 0x0002C16C
		private static void m0007bf(int p0)
		{
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x0002DF70 File Offset: 0x0002C170
		private static void m0007c0(ShapeBase p0, int p1, int p2)
		{
			int num = c00003c.m000076(p1);
			int num2 = num << 16;
			bool flag = (p2 & num2) != 0;
			if (flag)
			{
				bool flag2 = (p2 & num) != 0;
				p0.m000558(p1, flag2);
			}
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x0002DFB0 File Offset: 0x0002C1B0
		internal void m000006(ShapeBase p0, c000266 p1, c000266 p2, bool p3)
		{
			this.f00012c = p0;
			this.f000bab = p1;
			this.f000bac = p2;
			this.f000bad = 0;
			this.f000bae = 0;
			this.f000baf = 0;
			this.f000bb0 = 0;
			this.f000bb1 = 0;
			this.f000bb2 = 0;
			this.f000bb3 = 0;
			this.f000bb4 = 0;
			this.f000bb5 = 0;
			this.f000bb6 = 0;
			this.f000bb7 = 0;
			this.f000bb8 = 0;
			this.f000bb9 = 0;
			this.f000bba = 0;
			this.f000bbb = 0;
			this.f000bbc = 0;
			this.f000bbd = 0;
			this.f000bbe = 0;
			this.f000bbf = 0;
			if (p3)
			{
				this.f000bbb = c00025e.m0007d6(this.f000bbb, c00003c.m000076(831), true);
			}
			c0001be p00027b = p0.p00027b;
			int i = 0;
			while (i < p00027b.p000006)
			{
				int num = p00027b.m00006c(i);
				object p4 = p00027b.m00006b(i);
				int num2 = num & -64;
				int num3 = num2;
				if (num3 <= 576)
				{
					if (num3 <= 256)
					{
						if (num3 <= 64)
						{
							if (num3 != 0)
							{
								if (num3 != 64)
								{
									goto IL_318;
								}
								this.m0007c2(num, p4);
							}
							else
							{
								this.m0007c1(num, p4);
							}
						}
						else if (num3 != 128)
						{
							if (num3 != 192)
							{
								if (num3 != 256)
								{
									goto IL_318;
								}
								this.m0007c5(num, p4);
							}
							else
							{
								this.m0007c4(num, p4);
							}
						}
						else
						{
							this.m0007c3(num, p4);
						}
					}
					else if (num3 <= 384)
					{
						if (num3 != 320)
						{
							if (num3 != 384)
							{
								goto IL_318;
							}
							this.m000163(num, p4);
						}
						else
						{
							this.m0007c6(num, p4);
						}
					}
					else if (num3 != 448)
					{
						if (num3 != 512)
						{
							if (num3 != 576)
							{
								goto IL_318;
							}
							this.m0007c9(num, p4);
						}
						else
						{
							this.m0007c8(num, p4);
						}
					}
					else
					{
						this.m0007c7(num, p4);
					}
				}
				else if (num3 <= 896)
				{
					if (num3 <= 704)
					{
						if (num3 != 640)
						{
							if (num3 != 704)
							{
								goto IL_318;
							}
							this.m0007cb(num, p4);
						}
						else
						{
							this.m0007ca(num, p4);
						}
					}
					else if (num3 != 768)
					{
						if (num3 != 832)
						{
							if (num3 != 896)
							{
								goto IL_318;
							}
							this.m0007cd(num, p4);
						}
						else
						{
							this.m0007cc(num, p4);
						}
					}
					else
					{
						this.m0001c5(num, p4);
					}
				}
				else if (num3 <= 1280)
				{
					if (num3 != 1024)
					{
						if (num3 != 1280)
						{
							goto IL_318;
						}
						this.m0007cf(num, p4);
					}
					else
					{
						this.m0007ce(num, p4);
					}
				}
				else if (num3 != 1728)
				{
					if (num3 != 1984)
					{
						if (num3 != 4096)
						{
							goto IL_318;
						}
						this.m0007d2(num, p4);
					}
					else
					{
						this.m0007d1(num, p4);
					}
				}
				else
				{
					this.m0007d0(num, p4);
				}
				IL_31E:
				i++;
				continue;
				IL_318:
				c00025e.m0007bf(num);
				goto IL_31E;
			}
			c00025e.m0007d5(p1, 127, this.f000bad);
			c00025e.m0007d5(p1, 191, this.f000bae);
			c00025e.m0007d5(p1, 255, this.f000baf);
			c00025e.m0007d5(p1, 383, this.f000bb0);
			c00025e.m0007d5(p1, 319, this.f000bb1);
			c00025e.m0007d5(p2, 319, this.f000bb2);
			c00025e.m0007d5(p1, 447, this.f000bb3);
			c00025e.m0007d5(p2, 447, this.f000bb4);
			c00025e.m0007d5(p1, 511, this.f000bb5);
			c00025e.m0007d5(p2, 511, this.f000bb6);
			c00025e.m0007d5(p1, 575, this.f000bb7);
			c00025e.m0007d5(p1, 639, this.f000bb8);
			c00025e.m0007d5(p1, 703, this.f000bb9);
			c00025e.m0007d5(p1, 767, this.f000bba);
			c00025e.m0007d5(p1, 831, this.f000bbb);
			c00025e.m0007d5(p1, 895, this.f000bbc);
			c00025e.m0007d5(p1, 959, this.f000bbd);
			c00025e.m0007d5(p2, 959, this.f000bbe);
			c00025e.m0007d5(p2, 1343, this.f000bbf);
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0002E42C File Offset: 0x0002C62C
		private void m0007c1(int p0, object p1)
		{
			if (p0 == 4)
			{
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			}
			c00025e.m0007bf(p0);
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0002E458 File Offset: 0x0002C658
		private void m0007c2(int p0, object p1)
		{
			switch (p0)
			{
			case 119:
			case 120:
			case 121:
			case 122:
			case 123:
			case 124:
			case 125:
			case 126:
			case 127:
				this.f000bad = c00025e.m0007d6(this.f000bad, c00003c.m000076(p0), (bool)p1);
				return;
			default:
				c00025e.m0007bf(p0);
				return;
			}
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x0002E4BC File Offset: 0x0002C6BC
		private void m0007c3(int p0, object p1)
		{
			switch (p0)
			{
			case 128:
			case 129:
			case 130:
			case 131:
			case 132:
			case 133:
			case 134:
			case 135:
			case 136:
			case 137:
			case 139:
			case 140:
			case 141:
				this.f000bab.m0007d9(p0, Convert.ToInt32(p1));
				return;
			case 138:
				break;
			default:
				switch (p0)
				{
				case 187:
				case 188:
				case 189:
				case 190:
				case 191:
					this.f000bae = c00025e.m0007d6(this.f000bae, c00003c.m000076(p0), (bool)p1);
					return;
				}
				break;
			}
			c00025e.m0007bf(p0);
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x0002E568 File Offset: 0x0002C768
		private void m0007c4(int p0, object p1)
		{
			switch (p0)
			{
			case 192:
			case 193:
			case 197:
				this.f000bab.m0007da(p0, (string)p1);
				return;
			case 194:
				this.f000bab.m0007d9(p0, Convert.ToInt32(p1));
				return;
			case 195:
			case 196:
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			default:
				switch (p0)
				{
				case 240:
				case 241:
				case 242:
				case 243:
				case 244:
				case 245:
				case 246:
				case 247:
				case 248:
				case 249:
				case 250:
				case 251:
				case 252:
				case 253:
				case 254:
				case 255:
					this.f000baf = c00025e.m0007d6(this.f000baf, c00003c.m000076(p0), (bool)p1);
					return;
				default:
					c00025e.m0007bf(p0);
					return;
				}
				break;
			}
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x0002E648 File Offset: 0x0002C848
		private void m0007c5(int p0, object p1)
		{
			switch (p0)
			{
			case 256:
			case 257:
			case 258:
			case 259:
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			case 260:
			case 261:
			case 262:
				break;
			case 263:
				this.f000bab.m0007d9(p0, c00004d.m00009c((Color)p1));
				return;
			case 264:
			case 265:
			case 266:
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			case 267:
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			case 268:
			case 269:
			case 270:
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			default:
				switch (p0)
				{
				case 282:
				case 283:
				case 285:
					this.f000bac.m0007d9(p0, (int)p1);
					return;
				case 284:
					break;
				default:
					switch (p0)
					{
					case 313:
						this.f000bb2 = c00025e.m0007d6(this.f000bb2, c00003c.m000076(p0), (bool)p1);
						return;
					case 316:
					case 317:
					case 318:
					case 319:
						this.f000bb1 = c00025e.m0007d6(this.f000bb1, c00003c.m000076(p0), (bool)p1);
						return;
					}
					break;
				}
				break;
			}
			c00025e.m0007bf(p0);
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x0002E7A4 File Offset: 0x0002C9A4
		private void m0007c6(int p0, object p1)
		{
			switch (p0)
			{
			case 325:
			{
				this.f000bab.m0007d9(324, 4);
				c00026a p2 = new c00026a(p0, (c0002a3[])p1);
				this.f000bab.m000063(p2);
				return;
			}
			case 326:
			{
				c00026a p3 = new c00026a(p0, (c0002a2[])p1);
				this.f000bab.m000063(p3);
				return;
			}
			case 327:
			case 328:
			case 329:
			case 330:
			case 331:
			case 332:
			case 333:
			case 334:
			case 335:
			case 336:
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			case 337:
			{
				c00026a p4 = new c00026a(p0, (c0002a3[])p1);
				this.f000bab.m000063(p4);
				return;
			}
			case 338:
			{
				c00026a p5 = new c00026a(p0, (int[])p1);
				this.f000bab.m000063(p5);
				return;
			}
			case 339:
			case 340:
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			case 341:
			{
				c00026a p6 = new c00026a(p0, (c000191[])p1);
				this.f000bab.m000063(p6);
				return;
			}
			case 342:
			{
				c00026a p7 = new c00026a(p0, (c000193[])p1);
				this.f000bab.m000063(p7);
				return;
			}
			case 343:
			{
				c00026a p8 = new c00026a(p0, (c000190)p1);
				this.f000bab.m000063(p8);
				return;
			}
			case 344:
				this.f000bab.m0007d9(p0, Convert.ToInt32(p1));
				return;
			default:
				switch (p0)
				{
				case 378:
				case 379:
				case 380:
				case 381:
				case 382:
				case 383:
					this.f000bb0 = c00025e.m0007d6(this.f000bb0, c00003c.m000076(p0), (bool)p1);
					return;
				default:
					c00025e.m0007bf(p0);
					return;
				}
				break;
			}
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0002E964 File Offset: 0x0002CB64
		private void m000163(int p0, object p1)
		{
			switch (p0)
			{
			case 384:
				this.f000bab.m0007d9(p0, Convert.ToInt32(p1));
				return;
			case 385:
			case 387:
				this.f000bab.m0007d9(p0, c00004d.m00009c((Color)p1));
				return;
			case 386:
			case 388:
			case 389:
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			case 391:
				this.f000bab.m0007da(p0, (string)p1);
				return;
			case 392:
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			case 393:
			case 394:
			case 395:
			case 396:
			case 397:
			case 398:
			case 399:
			case 400:
			case 401:
			case 402:
			case 403:
			case 404:
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			case 405:
				this.f000bab.m0007d9(p0, Convert.ToInt32(p1));
				return;
			case 407:
			{
				c00026a p2 = new c00026a(p0, (c0002a4[])p1);
				this.f000bab.m000063(p2);
				return;
			}
			case 408:
			case 409:
			case 410:
			case 411:
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			case 412:
				this.f000bab.m0007d9(p0, Convert.ToInt32(p1));
				return;
			case 414:
			case 415:
			case 416:
			case 418:
			case 419:
			case 420:
			case 421:
			case 422:
			case 423:
				this.f000bac.m0007d9(p0, (int)p1);
				return;
			case 417:
				return;
			case 441:
			case 442:
				this.f000bb4 = c00025e.m0007d6(this.f000bb4, c00003c.m000076(p0), (bool)p1);
				return;
			case 443:
			case 444:
			case 445:
			case 446:
			case 447:
				this.f000bb3 = c00025e.m0007d6(this.f000bb3, c00003c.m000076(p0), (bool)p1);
				return;
			}
			c00025e.m0007bf(p0);
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x0002EBA4 File Offset: 0x0002CDA4
		private void m0007c7(int p0, object p1)
		{
			switch (p0)
			{
			case 448:
			case 450:
				this.f000bab.m0007d9(p0, c00004d.m00009c((Color)p1));
				return;
			case 449:
			case 451:
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			case 452:
			case 455:
			case 456:
			case 457:
			case 458:
			case 459:
			case 461:
			case 462:
			case 464:
			case 465:
			case 466:
			case 467:
			case 468:
			case 469:
			case 470:
			case 471:
				this.f000bab.m0007d9(p0, Convert.ToInt32(p1));
				return;
			case 454:
				this.f000bab.m0007da(p0, (string)p1);
				return;
			case 460:
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			case 473:
			case 474:
			case 475:
			case 476:
			case 477:
			case 478:
			case 479:
			case 481:
			case 482:
				this.f000bac.m0007d9(p0, (int)p1);
				return;
			case 503:
			case 504:
				this.f000bb6 = c00025e.m0007d6(this.f000bb6, c00003c.m000076(p0), (bool)p1);
				return;
			case 505:
			case 506:
			case 507:
			case 508:
			case 509:
			case 510:
			case 511:
				this.f000bb5 = c00025e.m0007d6(this.f000bb5, c00003c.m000076(p0), (bool)p1);
				return;
			}
			c00025e.m0007bf(p0);
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x0002ED80 File Offset: 0x0002CF80
		private void m0007c8(int p0, object p1)
		{
			switch (p0)
			{
			case 512:
				this.f000bab.m0007d9(p0, Convert.ToInt32(p1));
				return;
			case 513:
			case 514:
				this.f000bab.m0007d9(p0, c00004d.m00009c((Color)p1));
				return;
			case 515:
			case 516:
			case 517:
			case 518:
			case 519:
			case 520:
			case 521:
			case 522:
			case 523:
			case 524:
			case 525:
			case 526:
			case 527:
			case 528:
			case 529:
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			case 530:
			case 531:
			case 532:
			case 534:
			case 535:
			case 536:
			case 538:
			case 539:
				this.f000bac.m0007d9(p0, (int)p1);
				return;
			case 533:
			case 537:
				break;
			default:
				switch (p0)
				{
				case 574:
				case 575:
					this.f000bb7 = c00025e.m0007d6(this.f000bb7, c00003c.m000076(p0), (bool)p1);
					return;
				}
				break;
			}
			c00025e.m0007bf(p0);
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x0002EE98 File Offset: 0x0002D098
		private void m0007c9(int p0, object p1)
		{
			switch (p0)
			{
			case 576:
				this.f000bab.m0007d9(p0, Convert.ToInt32(p1));
				return;
			case 577:
			case 578:
			case 579:
			case 580:
			case 581:
			case 582:
			case 583:
			case 584:
			case 585:
			case 586:
			case 587:
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			default:
				if (p0 != 639)
				{
					c00025e.m0007bf(p0);
					return;
				}
				this.f000bb8 = c00025e.m0007d6(this.f000bb8, c00003c.m000076(p0), (bool)p1);
				return;
			}
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x0002EF38 File Offset: 0x0002D138
		private void m0007ca(int p0, object p1)
		{
			switch (p0)
			{
			case 640:
			case 641:
			case 642:
			case 643:
			case 644:
			case 645:
			case 646:
				this.f000bab.m0007d9(p0, Convert.ToInt32(p1));
				return;
			case 647:
				this.f000bab.m0007d9(p0, c00004d.m00009c((Color)p1));
				return;
			case 648:
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			case 649:
			case 650:
			case 651:
			case 653:
				this.f000bac.m0007d9(p0, (int)p1);
				return;
			case 652:
				break;
			default:
				switch (p0)
				{
				case 700:
				case 701:
				case 702:
				case 703:
					this.f000bb9 = c00025e.m0007d6(this.f000bb9, c00003c.m000076(p0), (bool)p1);
					return;
				}
				break;
			}
			c00025e.m0007bf(p0);
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x0002F020 File Offset: 0x0002D220
		private void m0007cb(int p0, object p1)
		{
			switch (p0)
			{
			case 704:
			case 705:
			case 706:
			case 707:
			case 708:
			case 709:
			case 710:
			case 711:
			case 712:
			case 714:
			case 715:
			case 716:
			case 717:
			case 718:
			case 719:
			case 720:
			case 721:
			case 722:
			case 723:
			case 724:
			case 725:
			case 726:
			case 727:
			case 728:
			case 729:
			case 730:
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			case 713:
				this.f000bab.m0007d9(p0, Convert.ToInt32(p1));
				return;
			default:
				switch (p0)
				{
				case 763:
				case 764:
				case 765:
				case 766:
				case 767:
					this.f000bba = c00025e.m0007d6(this.f000bba, c00003c.m000076(p0), (bool)p1);
					return;
				default:
					c00025e.m0007bf(p0);
					return;
				}
				break;
			}
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x0002F114 File Offset: 0x0002D314
		private void m0001c5(int p0, object p1)
		{
			switch (p0)
			{
			case 771:
				this.f000bab.m0007d9(p0, Convert.ToInt32(p1));
				return;
			case 772:
			case 773:
			case 774:
				this.f000bab.m0007d9(p0, Convert.ToInt32(p1));
				return;
			case 775:
			case 776:
				break;
			case 777:
			case 778:
			case 779:
				this.f000bac.m0007d9(p0, Convert.ToInt32(p1));
				return;
			default:
				switch (p0)
				{
				case 826:
				case 827:
				case 828:
				case 830:
					this.f000bbb = c00025e.m0007d6(this.f000bbb, c00003c.m000076(p0), (bool)p1);
					return;
				}
				break;
			}
			c00025e.m0007bf(p0);
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x0002F1D4 File Offset: 0x0002D3D4
		private void m0007cc(int p0, object p1)
		{
			switch (p0)
			{
			case 832:
			case 834:
			case 835:
				this.f000bab.m0007d9(p0, Convert.ToInt32(p1));
				return;
			case 833:
			case 836:
			case 837:
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			default:
				switch (p0)
				{
				case 889:
				case 890:
				case 891:
				case 892:
				case 893:
				case 894:
				case 895:
					this.f000bbc = c00025e.m0007d6(this.f000bbc, c00003c.m000076(p0), (bool)p1);
					return;
				default:
					c00025e.m0007bf(p0);
					return;
				}
				break;
			}
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x0002F27C File Offset: 0x0002D47C
		private void m0007cd(int p0, object p1)
		{
			switch (p0)
			{
			case 896:
			case 897:
			case 909:
			{
				string text = (string)p1;
				if (c0001c3.m00064e(text))
				{
					this.f000bab.m0007da(p0, text);
					return;
				}
				return;
			}
			case 898:
				if (c0001c3.m00064e(this.f00012c.HRef))
				{
					c00023c p2 = new c00023c(p0, this.f00012c.p00062e, this.f00012c.p00062f, this.f00012c.Target);
					this.f000bab.m000063(p2);
					return;
				}
				return;
			case 899:
			{
				c00026a p3 = new c00026a(p0, (c0002a3[])p1);
				this.f000bab.m000063(p3);
				return;
			}
			case 900:
			case 901:
			case 902:
			case 903:
				this.f000bab.m0007d9(p0, (int)p1);
				return;
			case 910:
			case 919:
			case 922:
			{
				string text2 = (string)p1;
				if (c0001c3.m00064e(text2))
				{
					this.f000bac.m0007da(p0, text2);
					return;
				}
				return;
			}
			case 911:
			case 912:
			case 913:
			case 914:
				this.f000bac.m0007d9(p0, Convert.ToInt32(p1));
				return;
			case 915:
			case 916:
			case 920:
				this.f000bac.m0007d9(p0, Convert.ToInt32(p1));
				return;
			case 923:
			case 924:
			case 925:
			case 926:
				return;
			case 944:
			case 945:
			case 946:
			case 947:
			case 950:
			case 951:
			case 952:
				this.f000bbe = c00025e.m0007d6(this.f000bbe, c00003c.m000076(p0), (bool)p1);
				return;
			case 948:
			{
				bool flag = (bool)p1;
				this.f000bbe = c00025e.m0007d6(this.f000bbe, c00003c.m000076(p0), flag);
				if (flag)
				{
					this.f000bac.m0007d9(917, c00026e.m00040b(this.f00012c.Height));
					this.f000bac.m0007d9(918, c00026e.m00040b(this.f00012c.Width));
					return;
				}
				return;
			}
			case 953:
			case 955:
			case 956:
			case 957:
			case 958:
			case 959:
				this.f000bbd = c00025e.m0007d6(this.f000bbd, c00003c.m000076(p0), (bool)p1);
				return;
			case 954:
				if (!this.f00012c.IsInline)
				{
					this.f000bbd = c00025e.m0007d6(this.f000bbd, c00003c.m000076(p0), (bool)p1);
					return;
				}
				return;
			}
			c00025e.m0007bf(p0);
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x0002F554 File Offset: 0x0002D754
		private void m0007ce(int p0, object p1)
		{
			if (p0 == 1087)
			{
				this.f000bac.m0007d9(p0, (int)p1);
				return;
			}
			c00025e.m0007bf(p0);
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x0002F584 File Offset: 0x0002D784
		private void m0007cf(int p0, object p1)
		{
			switch (p0)
			{
			case 1280:
			{
				enum000294 @enum = (enum000294)p1;
				if (@enum != enum000294.f000352)
				{
					this.f000bac.m0007d9(p0, (int)@enum);
					return;
				}
				return;
			}
			case 1281:
				this.f000bac.m0007d9(p0, (int)p1);
				return;
			case 1282:
			case 1283:
				break;
			case 1284:
			{
				c00026a p2 = new c00026a(p0, (c0001c6[])p1);
				this.f000bac.m000063(p2);
				return;
			}
			case 1285:
			case 1286:
			case 1287:
				this.f000bac.m0007d9(p0, (int)p1);
				return;
			case 1288:
			{
				c00026a p3 = new c00026a(p0, (int[])p1);
				this.f000bac.m000063(p3);
				return;
			}
			case 1289:
				this.f000bac.m0007d9(p0, (int)p1);
				return;
			default:
				switch (p0)
				{
				case 1340:
				case 1341:
				case 1342:
					this.f000bbf = c00025e.m0007d6(this.f000bbf, c00003c.m000076(p0), (bool)p1);
					return;
				}
				break;
			}
			c00025e.m0007bf(p0);
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x0002F694 File Offset: 0x0002D894
		private void m0007d0(int p0, object p1)
		{
			if (p0 == 1791)
			{
				this.f000bac.m0007d9(p0, (int)p1);
				return;
			}
			c00025e.m0007bf(p0);
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x0002F6C4 File Offset: 0x0002D8C4
		private void m0007d1(int p0, object p1)
		{
			switch (p0)
			{
			case 1984:
			case 1985:
			case 1986:
			case 1987:
			case 1988:
			case 1989:
				this.f000bac.m0007d9(p0, (int)p1);
				return;
			default:
				c00025e.m0007bf(p0);
				return;
			}
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x0002F714 File Offset: 0x0002D914
		private void m0007d2(int p0, object p1)
		{
			switch (p0)
			{
			case 4096:
			case 4098:
			case 4099:
			case 4112:
			case 4113:
			case 4114:
			case 4115:
			case 4116:
			case 4117:
			case 4118:
			case 4119:
			case 4120:
			case 4121:
			case 4122:
			case 4124:
			case 4129:
			case 4130:
			case 4131:
			case 4132:
			case 4133:
			case 4134:
			case 4135:
			case 4140:
			case 4141:
			case 4142:
			case 4143:
			case 4144:
			case 4145:
			case 4146:
				return;
			case 4097:
				if (this.f00012c.p00027a)
				{
					this.f000bbf = c00025e.m0007d6(this.f000bbf, 1, true);
					return;
				}
				return;
			case 4102:
			{
				int p2 = this.m0007d4((byte[])p1, this.f00012c.IsInline, enum00029f.f0008fd);
				this.f000bab.m0007d9(260, p2);
				return;
			}
			case 4103:
			{
				string p3 = (string)p1;
				if (!c0001c3.m00064e(p3))
				{
					return;
				}
				Shape shape = (Shape)this.f00012c;
				if (!shape.ImageData.IsLink)
				{
					this.f000bab.m0007da(261, (string)p1);
					return;
				}
				return;
			}
			case 4104:
			{
				string text = (string)p1;
				if (c0001c3.m00064e(text))
				{
					this.f000bab.m0007da(261, text);
					int num = 2;
					Shape shape2 = (Shape)this.f00012c;
					if (shape2.ImageData.IsLink)
					{
						num |= 8;
					}
					if (shape2.ImageData.IsLinkOnly)
					{
						num |= 4;
					}
					this.f000bab.m0007d9(262, num);
					return;
				}
				return;
			}
			case 4106:
				c00025e.m0007d3(this.f000bac, 923, (Border)p1);
				return;
			case 4107:
				c00025e.m0007d3(this.f000bac, 924, (Border)p1);
				return;
			case 4108:
				c00025e.m0007d3(this.f000bac, 925, (Border)p1);
				return;
			case 4109:
				c00025e.m0007d3(this.f000bac, 926, (Border)p1);
				return;
			case 4110:
			{
				enum00029f p4 = (enum00029f)this.f00012c.p00027b.m0006a1(4121);
				int p5 = this.m0007d4((byte[])p1, false, p4);
				this.f000bab.m0007d9(453, p5);
				return;
			}
			case 4111:
			{
				enum00029f p6 = (enum00029f)this.f00012c.p00027b.m0006a1(4122);
				int p7 = this.m0007d4((byte[])p1, false, p6);
				this.f000bab.m0007d9(390, p7);
				return;
			}
			case 4125:
				if (!this.f00012c.IsGroup)
				{
					this.f000bab.m0007d9(320, (int)p1);
					return;
				}
				return;
			case 4126:
				if (!this.f00012c.IsGroup)
				{
					this.f000bab.m0007d9(321, (int)p1);
					return;
				}
				return;
			case 4127:
				if (!this.f00012c.IsGroup)
				{
					this.f000bab.m0007d9(322, this.f00012c.p000629 + (int)p1);
					return;
				}
				return;
			case 4128:
				if (!this.f00012c.IsGroup)
				{
					this.f000bab.m0007d9(323, this.f00012c.p00062a + (int)p1);
					return;
				}
				return;
			}
			c00025e.m0007bf(p0);
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x0002FA9C File Offset: 0x0002DC9C
		private static void m0007d3(c000266 p0, int p1, Border p2)
		{
			p0.m0007d9(p1, c00004d.m00009c(p2.Color));
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x0002FAB0 File Offset: 0x0002DCB0
		private c00024d m0000c8(int p0)
		{
			if (this.f000129.f000ba9 == null)
			{
				return null;
			}
			c000244 c = this.f000129.f000ba9.m0000c8(p0);
			if (c != null)
			{
				return c.p0001ac;
			}
			return null;
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x0002FAEC File Offset: 0x0002DCEC
		private int m0007d4(byte[] p0, bool p1, enum00029f p2)
		{
			Guid guid = c000522.m000d9c(p0);
			object obj = this.f000bc0[guid];
			if (p1 || obj == null)
			{
				c00024d c00024d;
				switch (c0001c1.m000607(p0))
				{
				case enum0002b8.f000b99:
				case enum0002b8.f000741:
				case enum0002b8.f000b9a:
					c00024d = new c00024e(guid, p0, this.f000b95);
					break;
				case enum0002b8.f000b9c:
				case enum0002b8.f000b9b:
				case enum0002b8.f000b9e:
					c00024d = new c000255(guid, p0, p2);
					break;
				default:
					throw new InvalidOperationException(string.Intern("Not expected other image formats here."));
				}
				c000244 c = new c000244();
				c.p000017.p00001a = (int)c00024d.p0001b0;
				c.f000b78 = (int)((c00024d.p0001b0 != ImageType.Pict) ? c00024d.p0001b0 : ImageType.Wmf);
				c.f000b79 = (int)c00024d.p0001b0;
				c.f000b7a = c00024d.p0001af.ToByteArray();
				c.f000b7b = 255;
				c.f000b7d = 1;
				c.p0001ab = p1;
				c.p0001ac = c00024d;
				int num = this.f000129.f000ba9.m00077a(c);
				this.f000bc0.Add(guid, num);
				return num;
			}
			int num2 = (int)obj;
			c000244 c2 = this.f000129.f000ba9.m0000c8(num2);
			c2.f000b7d++;
			return num2;
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x0002FC48 File Offset: 0x0002DE48
		private static void m0007d5(c000266 p0, int p1, int p2)
		{
			if (((long)p2 & (long)((ulong)-65536)) != 0L)
			{
				p0.m0007d9(p1, p2);
			}
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x0002FC60 File Offset: 0x0002DE60
		private static int m0007d6(int p0, int p1, bool p2)
		{
			int num = c0001c3.m000178(p0, p1, p2);
			int num2 = p1 << 16;
			return num | num2;
		}

		// Token: 0x040008F4 RID: 2292
		private readonly c00025d f000129;

		// Token: 0x040008F5 RID: 2293
		private ShapeBase f00012c;

		// Token: 0x040008F6 RID: 2294
		private c000266 f000bab;

		// Token: 0x040008F7 RID: 2295
		private c000266 f000bac;

		// Token: 0x040008F8 RID: 2296
		private int f000bad;

		// Token: 0x040008F9 RID: 2297
		private int f000bae;

		// Token: 0x040008FA RID: 2298
		private int f000baf;

		// Token: 0x040008FB RID: 2299
		private int f000bb0;

		// Token: 0x040008FC RID: 2300
		private int f000bb1;

		// Token: 0x040008FD RID: 2301
		private int f000bb2;

		// Token: 0x040008FE RID: 2302
		private int f000bb3;

		// Token: 0x040008FF RID: 2303
		private int f000bb4;

		// Token: 0x04000900 RID: 2304
		private int f000bb5;

		// Token: 0x04000901 RID: 2305
		private int f000bb6;

		// Token: 0x04000902 RID: 2306
		private int f000bb7;

		// Token: 0x04000903 RID: 2307
		private int f000bb8;

		// Token: 0x04000904 RID: 2308
		private int f000bb9;

		// Token: 0x04000905 RID: 2309
		private int f000bba;

		// Token: 0x04000906 RID: 2310
		private int f000bbb;

		// Token: 0x04000907 RID: 2311
		private int f000bbc;

		// Token: 0x04000908 RID: 2312
		private int f000bbd;

		// Token: 0x04000909 RID: 2313
		private int f000bbe;

		// Token: 0x0400090A RID: 2314
		private int f000bbf;

		// Token: 0x0400090B RID: 2315
		private readonly c000256 f000b95 = new c000256();

		// Token: 0x0400090C RID: 2316
		private readonly Hashtable f000bc0 = new Hashtable();
	}
}
