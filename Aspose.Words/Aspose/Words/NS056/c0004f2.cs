using System;
using System.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS016;
using Aspose.Words.NS048;

namespace Aspose.Words.NS056
{
	// Token: 0x0200047B RID: 1147
	internal class c0004f2
	{
		// Token: 0x06002962 RID: 10594 RVA: 0x000E6A54 File Offset: 0x000E4C54
		internal c0004f2(c0004f0 context)
		{
			this.f000129 = context;
			this.f00179f = new c0004f2.c0004f3(29);
			this.f0017a0 = new c0004f2.c0004f3(6);
			this.f0017a1 = new c0004f2.c0004f3(5);
		}

		// Token: 0x06002963 RID: 10595 RVA: 0x000E6A88 File Offset: 0x000E4C88
		internal void m000d17(c0001fe p0)
		{
			this.m000006(p0, true, false);
		}

		// Token: 0x06002964 RID: 10596 RVA: 0x000E6A94 File Offset: 0x000E4C94
		internal void m000006(c0001fe p0, bool p1, bool p2)
		{
			this.f001457 = false;
			this.f001458 = false;
			this.f00179e = false;
			int i = 0;
			while (i < p0.p000006)
			{
				int num = p0.m00006c(i);
				object obj = p0.m00006b(i);
				int num2 = num;
				if (num2 <= 235)
				{
					if (num2 <= 110)
					{
						if (num2 <= 50)
						{
							if (num2 <= 30)
							{
								switch (num2)
								{
								case 10:
									break;
								case 11:
								case 13:
									goto IL_3B9;
								case 12:
								case 14:
									goto IL_350;
								default:
									if (num2 != 20 && num2 != 30)
									{
										goto IL_3B9;
									}
									goto IL_350;
								}
							}
							else
							{
								if (num2 == 40 || num2 == 45)
								{
									goto IL_350;
								}
								if (num2 != 50)
								{
									goto IL_3B9;
								}
								if (p1)
								{
									this.f00179f.m000063(num, obj);
								}
							}
						}
						else if (num2 <= 80)
						{
							if (num2 == 60 || num2 == 70)
							{
								goto IL_39B;
							}
							if (num2 != 80)
							{
								goto IL_3B9;
							}
							goto IL_350;
						}
						else
						{
							if (num2 != 90 && num2 != 100 && num2 != 110)
							{
								goto IL_3B9;
							}
							goto IL_350;
						}
					}
					else if (num2 <= 170)
					{
						if (num2 <= 140)
						{
							if (num2 == 120)
							{
								goto IL_350;
							}
							switch (num2)
							{
							case 130:
							case 132:
								goto IL_350;
							case 131:
								goto IL_3B9;
							default:
								if (num2 != 140)
								{
									goto IL_3B9;
								}
								goto IL_350;
							}
						}
						else
						{
							if (num2 != 150 && num2 != 160 && num2 != 170)
							{
								goto IL_3B9;
							}
							goto IL_350;
						}
					}
					else if (num2 <= 200)
					{
						if (num2 == 180)
						{
							goto IL_350;
						}
						if (num2 == 190)
						{
							goto IL_39B;
						}
						if (num2 != 200)
						{
							goto IL_3B9;
						}
						goto IL_350;
					}
					else if (num2 <= 220)
					{
						if (num2 != 210 && num2 != 220)
						{
							goto IL_3B9;
						}
						goto IL_350;
					}
					else
					{
						if (num2 == 230)
						{
							goto IL_39B;
						}
						if (num2 != 235)
						{
							goto IL_3B9;
						}
					}
				}
				else if (num2 <= 370)
				{
					if (num2 <= 290)
					{
						if (num2 <= 260)
						{
							if (num2 == 240)
							{
								goto IL_3BF;
							}
							if (num2 != 250 && num2 != 260)
							{
								goto IL_3B9;
							}
						}
						else
						{
							if (num2 == 265)
							{
								this.f001457 = c000272.m000817((enum000165)obj);
								goto IL_3BF;
							}
							switch (num2)
							{
							case 268:
								this.f001458 = c000272.m000817((enum000165)obj);
								goto IL_3BF;
							case 269:
								goto IL_3B9;
							case 270:
								break;
							default:
								if (num2 != 290)
								{
									goto IL_3B9;
								}
								goto IL_350;
							}
						}
					}
					else if (num2 <= 340)
					{
						if (num2 == 300 || num2 == 310)
						{
							goto IL_350;
						}
						if (num2 != 340)
						{
							goto IL_3B9;
						}
					}
					else if (num2 != 350)
					{
						if (num2 != 360 && num2 != 370)
						{
							goto IL_3B9;
						}
						goto IL_350;
					}
					this.f0017a1.m000063(num, obj);
				}
				else if (num2 <= 430)
				{
					if (num2 <= 400)
					{
						if (num2 == 380 || num2 == 390)
						{
							goto IL_39B;
						}
						if (num2 != 400)
						{
							goto IL_3B9;
						}
					}
					else if (num2 != 410 && num2 != 420 && num2 != 430)
					{
						goto IL_3B9;
					}
				}
				else if (num2 <= 460)
				{
					if (num2 != 440)
					{
						if (num2 == 450)
						{
							goto IL_350;
						}
						if (num2 != 460)
						{
							goto IL_3B9;
						}
					}
					else
					{
						this.f00179f.m000063(num, obj);
						this.f00179e = true;
					}
				}
				else if (num2 <= 480)
				{
					if (num2 != 470 && num2 != 480)
					{
						goto IL_3B9;
					}
				}
				else if (num2 != 490 && num2 != 10010)
				{
					goto IL_3B9;
				}
				IL_3BF:
				i++;
				continue;
				IL_350:
				this.f00179f.m000063(num, obj);
				goto IL_3BF;
				IL_39B:
				this.f0017a0.m000063(num, obj);
				goto IL_3BF;
				IL_3B9:
				bool flag = c0004f2.f00000d;
				goto IL_3BF;
			}
			this.m000d19();
		}

		// Token: 0x06002965 RID: 10597 RVA: 0x000E6E78 File Offset: 0x000E5078
		private void m000d18()
		{
			int i = 0;
			while (i < this.f00179f.f000128)
			{
				object obj = this.f00179f.f0017a3[i];
				int num = this.f00179f.f0017a2[i];
				if (num <= 140)
				{
					if (num <= 50)
					{
						if (num <= 30)
						{
							switch (num)
							{
							case 12:
								this.m000d1d((c0001f9)obj);
								break;
							case 13:
								goto IL_59D;
							case 14:
								this.m000d1d((c0001f9)obj);
								break;
							default:
								if (num != 20)
								{
									if (num != 30)
									{
										goto IL_59D;
									}
									int num2 = (int)obj;
									this.f000129.p00038e.m000063(num2);
									this.p000277.m000cc3("\\charrsid", num2);
								}
								else
								{
									Color p = c00004d.m000098(c00004d.m000097((Color)obj));
									this.p000277.m000cc3("\\highlight", this.f000129.m000b2b(p));
								}
								break;
							}
						}
						else if (num != 40)
						{
							if (num != 45)
							{
								if (num != 50)
								{
									goto IL_59D;
								}
								this.p000277.m000cc3("\\cs", (int)obj);
							}
							else
							{
								this.p000277.m000cc3("\\lbr", Convert.ToInt32(obj), 0);
							}
						}
						else
						{
							int num3 = (int)obj;
							this.f000129.p00038e.m000063(num3);
							this.p000277.m000cc3("\\insrsid", num3);
						}
					}
					else if (num <= 100)
					{
						if (num != 80)
						{
							if (num != 90)
							{
								if (num != 100)
								{
									goto IL_59D;
								}
								this.p000277.m000cc5("\\shad", c000272.m000817((enum000165)obj));
							}
							else
							{
								this.p000277.m000cc5("\\outl", c000272.m000817((enum000165)obj));
							}
						}
						else
						{
							this.p000277.m000cc5("\\strike", c000272.m000817((enum000165)obj));
						}
					}
					else if (num <= 120)
					{
						if (num != 110)
						{
							if (num != 120)
							{
								goto IL_59D;
							}
							this.p000277.m000cc5("\\caps", c000272.m000817((enum000165)obj));
						}
						else
						{
							this.p000277.m000cc5("\\scaps", c000272.m000817((enum000165)obj));
						}
					}
					else
					{
						switch (num)
						{
						case 130:
							this.p000277.m000cc5("\\v", c000272.m000817((enum000165)obj));
							break;
						case 131:
							goto IL_59D;
						case 132:
							this.p000277.m000cc4("\\webhidden", c000272.m000817((enum000165)obj));
							break;
						default:
							if (num != 140)
							{
								goto IL_59D;
							}
							this.p000277.m000cc3(c0003aa.m000ae2((Underline)obj));
							break;
						}
					}
				}
				else if (num <= 220)
				{
					if (num <= 170)
					{
						if (num != 150)
						{
							if (num != 160)
							{
								if (num != 170)
								{
									goto IL_59D;
								}
								this.p000277.m000cc5("\\embo", c000272.m000817((enum000165)obj));
							}
							else
							{
								this.p000277.m000cc3("\\cf", this.f000129.m000b2b((Color)obj));
							}
						}
						else
						{
							int num4 = (int)obj;
							this.p000277.m000cc3("\\expnd", (int)c0003a8.m000ad9(num4));
							this.p000277.m000cc3("\\expndtw", num4);
						}
					}
					else if (num <= 200)
					{
						if (num != 180)
						{
							if (num != 200)
							{
								goto IL_59D;
							}
							int num5 = (int)obj;
							if (num5 > 0)
							{
								this.p000277.m000cc3("\\up", num5);
							}
							else if (num5 < 0)
							{
								this.p000277.m000cc3("\\dn", -num5);
							}
						}
						else
						{
							this.p000277.m000cc5("\\impr", c000272.m000817((enum000165)obj));
						}
					}
					else if (num != 210)
					{
						if (num != 220)
						{
							goto IL_59D;
						}
						this.p000277.m000cc3("\\kerning", (int)obj);
					}
					else
					{
						this.m000d1c((enum000061)obj);
					}
				}
				else if (num <= 310)
				{
					if (num != 290)
					{
						if (num != 300)
						{
							if (num != 310)
							{
								goto IL_59D;
							}
							this.p000277.m000cc3("\\animtext", Convert.ToInt32(obj));
						}
						else
						{
							this.p000277.m000cc6("\\striked", c000272.m000817((enum000165)obj));
						}
					}
					else
					{
						this.p000277.m000cc3("\\charscalex", (int)obj);
					}
				}
				else if (num <= 370)
				{
					if (num != 360)
					{
						if (num != 370)
						{
							goto IL_59D;
						}
						Shading shading = (Shading)obj;
						c0004ea.m000006(this.f000129, shading, "\\chshdng", "\\chcbpat", "\\chcfpat", c0003aa.m000ae4(shading.Texture));
					}
					else
					{
						this.p000277.m000cc3("\\chbrdr");
						c0004e9.m000006(this.f000129, (Border)obj);
					}
				}
				else if (num != 440)
				{
					if (num != 450)
					{
						goto IL_59D;
					}
					this.p000277.m000cc3("\\ulc", this.f000129.m000b2b((Color)obj));
				}
				else
				{
					this.p000277.m000cc4("\\noproof", c000272.m000817((enum000165)obj));
				}
				i++;
				continue;
				IL_59D:
				throw new InvalidOperationException(string.Intern("Unexpected attribute is encountered."));
			}
		}

		// Token: 0x06002966 RID: 10598 RVA: 0x000E744C File Offset: 0x000E564C
		private void m000d19()
		{
			if (this.f0017a0.f000128 > 0 || this.f0017a1.f000128 > 0)
			{
				if (!this.f000129.p00001f.SaveOptions.RtfExportCompactSize)
				{
					if (this.f001457)
					{
						this.p000277.m000cc3("\\ltrch");
						this.m000d1a();
						this.p000277.m000cc3("\\rtlch");
						this.m000d1b();
					}
					else if (this.f001458)
					{
						this.p000277.m000cc3("\\rtlch");
						this.p000277.m000cc3("\\fcs0");
						this.m000d1a();
						this.p000277.m000cc3("\\ltrch");
						this.p000277.m000cc3("\\fcs1");
						this.m000d1b();
					}
					else
					{
						this.p000277.m000cc3("\\rtlch");
						this.m000d1b();
						this.p000277.m000cc3("\\ltrch");
						this.m000d1a();
					}
				}
				else
				{
					this.m000d1a();
				}
				this.f0017a0.f000128 = 0;
				this.f0017a1.f000128 = 0;
			}
			this.m000d18();
			this.f00179f.f000128 = 0;
		}

		// Token: 0x06002967 RID: 10599 RVA: 0x000E7580 File Offset: 0x000E5780
		private void m000d1a()
		{
			int i = 0;
			while (i < this.f0017a0.f000128)
			{
				object obj = this.f0017a0.f0017a3[i];
				int num = this.f0017a0.f0017a2[i];
				if (num <= 190)
				{
					if (num != 60)
					{
						if (num != 70)
						{
							if (num != 190)
							{
								goto IL_1C1;
							}
							this.p000277.m000cc3(this.p000394 ? "\\afs" : "\\fs", (int)obj);
						}
						else
						{
							this.p000277.m000cc5(this.p000394 ? "\\ai" : "\\i", c000272.m000817((enum000165)obj));
						}
					}
					else
					{
						this.p000277.m000cc5(this.p000394 ? "\\ab" : "\\b", c000272.m000817((enum000165)obj));
					}
				}
				else if (num != 230)
				{
					if (num != 380)
					{
						if (num != 390)
						{
							goto IL_1C1;
						}
						if (!this.p000394)
						{
							this.p000277.m000cc3("\\langfe", (int)obj);
							this.p000277.m000cc3("\\langfenp", (int)obj);
						}
					}
					else if (this.p000394)
					{
						this.p000277.m000cc3("\\alang", (int)obj);
					}
					else
					{
						this.p000277.m000cc3("\\lang", this.f00179e ? 1024 : ((int)obj));
						this.p000277.m000cc3("\\langnp", (int)obj);
					}
				}
				else
				{
					this.p000277.m000cc3(this.p000394 ? "\\af" : "\\f", this.f000129.m000d0a((string)obj));
				}
				i++;
				continue;
				IL_1C1:
				throw new InvalidOperationException(string.Intern("Unexpected attribute is encountered."));
			}
		}

		// Token: 0x06002968 RID: 10600 RVA: 0x000E7778 File Offset: 0x000E5978
		private void m000d1b()
		{
			int i = 0;
			while (i < this.f0017a1.f000128)
			{
				object obj = this.f0017a1.f0017a3[i];
				int num = this.f0017a1.f0017a2[i];
				if (num <= 260)
				{
					if (num != 250)
					{
						if (num != 260)
						{
							goto IL_180;
						}
						this.p000277.m000cc5(this.p000394 ? "\\i" : "\\ai", c000272.m000817((enum000165)obj));
					}
					else
					{
						this.p000277.m000cc5(this.p000394 ? "\\b" : "\\ab", c000272.m000817((enum000165)obj));
					}
				}
				else if (num != 270)
				{
					if (num != 340)
					{
						if (num != 350)
						{
							goto IL_180;
						}
						this.p000277.m000cc3(this.p000394 ? "\\fs" : "\\afs", (int)obj);
					}
					else if (this.p000394)
					{
						this.p000277.m000cc3("\\lang", this.f00179e ? 1024 : ((int)obj));
						this.p000277.m000cc3("\\langnp", (int)obj);
					}
					else
					{
						this.p000277.m000cc3("\\alang", (int)obj);
					}
				}
				else
				{
					this.p000277.m000cc3(this.p000394 ? "\\f" : "\\af", this.f000129.m000d0a((string)obj));
				}
				i++;
				continue;
				IL_180:
				throw new InvalidOperationException(string.Intern("Unexpected attribute is encountered."));
			}
		}

		// Token: 0x06002969 RID: 10601 RVA: 0x000E792C File Offset: 0x000E5B2C
		private void m000d1c(enum000061 p0)
		{
			switch (p0)
			{
			case enum000061.f0000e8:
				break;
			case enum000061.f0000e9:
				this.p000277.m000cc3("\\super");
				break;
			case enum000061.f0000ea:
				this.p000277.m000cc3("\\sub");
				return;
			default:
				return;
			}
		}

		// Token: 0x0600296A RID: 10602 RVA: 0x000E7970 File Offset: 0x000E5B70
		private void m000d1d(c0001f9 p0)
		{
			if (p0 == null)
			{
				return;
			}
			switch (p0.p00000a)
			{
			case enum0001fa.f000ab5:
				this.p000277.m000cc3("\\revised");
				this.p000277.m000cc3("\\revauth", this.f000129.p00038d.m000063(p0.p0000a8));
				this.p000277.m000cc3("\\revdttm", c0003a8.m000019(p0.p0003a1));
				return;
			case enum0001fa.f000ab6:
				this.p000277.m000cc3("\\deleted");
				this.p000277.m000cc3("\\revauthdel", this.f000129.p00038d.m000063(p0.p0000a8));
				this.p000277.m000cc3("\\revdttmdel", c0003a8.m000019(p0.p0003a1));
				return;
			default:
				return;
			}
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x0600296B RID: 10603 RVA: 0x000E7A3C File Offset: 0x000E5C3C
		private c0004e6 p000277
		{
			get
			{
				return this.f000129.p000277;
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x0600296C RID: 10604 RVA: 0x000E7A4C File Offset: 0x000E5C4C
		private bool p000394
		{
			get
			{
				return this.f001457 || this.f001458;
			}
		}

		// Token: 0x0400215B RID: 8539
		private const int f00179b = 29;

		// Token: 0x0400215C RID: 8540
		private const int f00179c = 6;

		// Token: 0x0400215D RID: 8541
		private const int f00179d = 5;

		// Token: 0x0400215E RID: 8542
		private readonly c0004f0 f000129;

		// Token: 0x0400215F RID: 8543
		private bool f001457;

		// Token: 0x04002160 RID: 8544
		private bool f001458;

		// Token: 0x04002161 RID: 8545
		private bool f00179e;

		// Token: 0x04002162 RID: 8546
		private c0004f2.c0004f3 f00179f;

		// Token: 0x04002163 RID: 8547
		private c0004f2.c0004f3 f0017a0;

		// Token: 0x04002164 RID: 8548
		private c0004f2.c0004f3 f0017a1;

		// Token: 0x04002165 RID: 8549
		internal static bool f00000d;

		// Token: 0x0200047C RID: 1148
		private struct c0004f3
		{
			// Token: 0x0600296D RID: 10605 RVA: 0x000E7A60 File Offset: 0x000E5C60
			internal c0004f3(int count)
			{
				this.f0017a2 = new int[count];
				this.f0017a3 = new object[count];
				this.f000128 = 0;
			}

			// Token: 0x0600296E RID: 10606 RVA: 0x000E7A84 File Offset: 0x000E5C84
			internal void m000063(int p0, object p1)
			{
				this.f0017a2[this.f000128] = p0;
				this.f0017a3[this.f000128] = p1;
				this.f000128++;
			}

			// Token: 0x04002166 RID: 8550
			internal readonly int[] f0017a2;

			// Token: 0x04002167 RID: 8551
			internal readonly object[] f0017a3;

			// Token: 0x04002168 RID: 8552
			internal int f000128;
		}
	}
}
