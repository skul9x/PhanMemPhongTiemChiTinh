using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS019;
using Aspose.Words.NS048;
using Aspose.Words.Tables;

namespace Aspose.Words.NS056
{
	// Token: 0x0200047F RID: 1151
	internal class c0004f6
	{
		// Token: 0x0600297C RID: 10620 RVA: 0x000E7DC8 File Offset: 0x000E5FC8
		internal c0004f6(c0004f0 context)
		{
			this.f000129 = context;
		}

		// Token: 0x0600297D RID: 10621 RVA: 0x000E7DD8 File Offset: 0x000E5FD8
		internal void m000006(c000066 p0)
		{
			if (!this.f000129.p00001f.SaveOptions.RtfExportCompactSize)
			{
				this.p000277.m000cc3(p0.p000590 ? "\\rtlrow" : "\\ltrrow");
			}
			int i = 0;
			while (i < p0.p000006)
			{
				int num = p0.m00006c(i);
				object obj = p0.m00006b(i);
				int num2 = num;
				if (num2 <= 4200)
				{
					if (num2 <= 4090)
					{
						if (num2 <= 4040)
						{
							if (num2 <= 4010)
							{
								if (num2 != 4005)
								{
									if (num2 != 4010)
									{
										goto IL_70B;
									}
									RowAlignment p = (RowAlignment)obj;
									if (p0.p000590)
									{
										p = c000066.m0012ff(p);
									}
									this.p000277.m000cc3(c0003ba.m000b22(p));
								}
							}
							else if (num2 != 4020)
							{
								if (num2 != 4040)
								{
									goto IL_70B;
								}
								this.p000277.m000cc4("\\trhdr", (bool)obj);
							}
							else
							{
								this.p000277.m000cc3("\\trgaph", (int)obj);
								this.p000277.m000cc3("\\trpaddl", (int)obj);
								this.p000277.m000cc3("\\trpaddfl3");
							}
						}
						else if (num2 <= 4060)
						{
							if (num2 != 4050)
							{
								if (num2 != 4060)
								{
									goto IL_70B;
								}
								if (obj != null)
								{
									this.p000277.m000cc3("\\trbrdrl");
									c0004e9.m000006(this.f000129, (Border)obj);
								}
							}
							else if (obj != null)
							{
								this.p000277.m000cc3("\\trbrdrt");
								c0004e9.m000006(this.f000129, (Border)obj);
							}
						}
						else if (num2 != 4070)
						{
							if (num2 != 4080)
							{
								if (num2 != 4090)
								{
									goto IL_70B;
								}
								if (obj != null)
								{
									this.p000277.m000cc3("\\trbrdrh");
									c0004e9.m000006(this.f000129, (Border)obj);
								}
							}
							else if (obj != null)
							{
								this.p000277.m000cc3("\\trbrdrr");
								c0004e9.m000006(this.f000129, (Border)obj);
							}
						}
						else if (obj != null)
						{
							this.p000277.m000cc3("\\trbrdrb");
							c0004e9.m000006(this.f000129, (Border)obj);
						}
					}
					else if (num2 <= 4150)
					{
						if (num2 <= 4110)
						{
							if (num2 != 4100)
							{
								if (num2 != 4110)
								{
									goto IL_70B;
								}
							}
							else if (obj != null)
							{
								this.p000277.m000cc3("\\trbrdrv");
								c0004e9.m000006(this.f000129, (Border)obj);
							}
						}
						else if (num2 != 4120 && num2 != 4140)
						{
							if (num2 != 4150)
							{
								goto IL_70B;
							}
							if (p0.p0005e7)
							{
								this.p000277.m000cc3(c0003ba.m000ade((RelativeHorizontalPosition)obj));
							}
						}
					}
					else if (num2 <= 4170)
					{
						if (num2 != 4160)
						{
							if (num2 != 4170)
							{
								goto IL_70B;
							}
						}
						else if (p0.p0005e7)
						{
							this.p000277.m000cc3(c0003ba.m000ae0((RelativeVerticalPosition)obj));
						}
					}
					else if (num2 != 4180 && num2 != 4190 && num2 != 4200)
					{
						goto IL_70B;
					}
				}
				else if (num2 <= 4290)
				{
					if (num2 <= 4240)
					{
						if (num2 <= 4220)
						{
							if (num2 != 4210)
							{
								if (num2 != 4220)
								{
									goto IL_70B;
								}
								if (p0.p0005e7)
								{
									this.p000277.m000cc3("\\tdfrmtxtTop", (int)obj);
								}
							}
							else if (p0.p0005e7)
							{
								this.p000277.m000cc3("\\tdfrmtxtLeft", (int)obj);
							}
						}
						else if (num2 != 4230)
						{
							if (num2 != 4240)
							{
								goto IL_70B;
							}
							this.p000277.m000cc6("\\trautofit", (bool)obj);
						}
						else
						{
							this.p000277.m000a41("\\trwWidth", "\\trftsWidth", (c0001b8)obj);
						}
					}
					else if (num2 <= 4260)
					{
						if (num2 != 4250)
						{
							if (num2 != 4260)
							{
								goto IL_70B;
							}
							this.p000277.m000a41("\\trwWidthA", "\\trftsWidthA", (c0001b8)obj);
						}
						else
						{
							this.p000277.m000a41("\\trwWidthB", "\\trftsWidthB", (c0001b8)obj);
						}
					}
					else if (num2 != 4270)
					{
						if (num2 != 4280)
						{
							if (num2 != 4290)
							{
								goto IL_70B;
							}
							this.p000277.m000cc3("\\trspdl", (int)obj);
							this.p000277.m000cc3("\\trspdfl3");
							this.p000277.m000cc3("\\trspdr", (int)obj);
							this.p000277.m000cc3("\\trspdfr3");
							this.p000277.m000cc3("\\trspdt", (int)obj);
							this.p000277.m000cc3("\\trspdft3");
							this.p000277.m000cc3("\\trspdb", (int)obj);
							this.p000277.m000cc3("\\trspdfb3");
						}
						else if (p0.p0005e7)
						{
							this.p000277.m000cc3("\\tdfrmtxtBottom", (int)obj);
						}
					}
					else if (p0.p0005e7)
					{
						this.p000277.m000cc3("\\tdfrmtxtRight", (int)obj);
					}
				}
				else if (num2 <= 4340)
				{
					if (num2 <= 4310)
					{
						if (num2 != 4300)
						{
							if (num2 != 4310)
							{
								goto IL_70B;
							}
							this.p000277.m000cc3("\\trpaddb", (int)obj);
							this.p000277.m000cc3("\\trpaddfb3");
						}
						else
						{
							this.p000277.m000cc3("\\trpaddt", (int)obj);
							this.p000277.m000cc3("\\trpaddft3");
						}
					}
					else if (num2 != 4320)
					{
						if (num2 != 4330 && num2 != 4340)
						{
							goto IL_70B;
						}
					}
					else
					{
						this.p000277.m000cc3("\\trpaddr", (int)obj);
						this.p000277.m000cc3("\\trpaddfr3");
					}
				}
				else if (num2 <= 4360)
				{
					if (num2 != 4350)
					{
						if (num2 != 4360)
						{
							goto IL_70B;
						}
						this.p000277.m000cc4("\\trkeep", !(bool)obj);
					}
					else if (p0.p0005e7)
					{
						this.p000277.m000cc6("\\tabsnoovrlp", !(bool)obj);
					}
				}
				else if (num2 != 4380 && num2 != 4999 && num2 != 10010)
				{
					goto IL_70B;
				}
				IL_711:
				i++;
				continue;
				IL_70B:
				bool flag = c0004f6.f00000d;
				goto IL_711;
			}
			this.m000d24(p0);
			this.m000d05(p0);
		}

		// Token: 0x0600297E RID: 10622 RVA: 0x000E8514 File Offset: 0x000E6714
		private void m000d24(c000066 p0)
		{
			switch (p0.p000674)
			{
			case HeightRule.AtLeast:
				this.p000277.m000cc3("\\trrh", p0.p0000b3);
				return;
			case HeightRule.Exactly:
				this.p000277.m000cc3("\\trrh", -p0.p0000b3);
				return;
			}
			this.p000277.m000cc3("\\trrh", 0);
		}

		// Token: 0x0600297F RID: 10623 RVA: 0x000E857C File Offset: 0x000E677C
		private void m000d05(c000066 p0)
		{
			if (!p0.p0005e7)
			{
				return;
			}
			if (p0.p0005e1)
			{
				if (p0.p000322 == HorizontalAlignment.None)
				{
					if (p0.p0005dc)
					{
						this.p000277.m000cc3((p0.p00031f < 0) ? "\\tposnegx" : "\\tposx", p0.p00031f);
					}
				}
				else
				{
					this.p000277.m000cc3(c0003ba.m000b24(p0.p000322));
				}
			}
			if (p0.p0005e2)
			{
				if (p0.p0002ef == VerticalAlignment.None)
				{
					if (p0.p0005dd)
					{
						this.p000277.m000cc3((p0.p000320 < 0) ? "\\tposnegy" : "\\tposy", p0.p000320);
						return;
					}
				}
				else
				{
					this.p000277.m000cc3(c0003ba.m000b26(p0.p0002ef));
				}
			}
		}

		// Token: 0x06002980 RID: 10624 RVA: 0x000E8640 File Offset: 0x000E6840
		private void m000cd9(c000066 p0)
		{
			if (!p0.p000576)
			{
				return;
			}
			c00026c p = p0.p000577;
			this.p000277.m000cc3("\\trauth", this.f000129.p00038d.m000063(p.p0000a8));
			this.p000277.m000cc3("\\trdate", c0003a8.m000019(p.p0003a1));
			this.p000277.m000cc7("\\oldtprops");
			this.m000006((c000066)p.p0005ca);
			this.p000277.m000cc8();
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06002981 RID: 10625 RVA: 0x000E86CC File Offset: 0x000E68CC
		private c0004e6 p000277
		{
			get
			{
				return this.f000129.p000277;
			}
		}

		// Token: 0x04002174 RID: 8564
		private c0004f0 f000129;

		// Token: 0x04002175 RID: 8565
		internal static bool f00000d;
	}
}
