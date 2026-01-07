using System;
using System.IO;
using Aspose.Words.Fonts;
using Aspose.Words.NS012;
using Aspose.Words.NS016;

namespace Aspose.Words.NS003
{
	// Token: 0x0200009C RID: 156
	internal class c00005a : c000052, i0001af
	{
		// Token: 0x060007B4 RID: 1972 RVA: 0x000176A0 File Offset: 0x000158A0
		internal c00005a(FontInfoCollection fontInfos, c000051 revisionAuthors) : base(revisionAuthors)
		{
			this.f000b89 = fontInfos;
			this.f001e17 = new c00005b(this, null);
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x000176C0 File Offset: 0x000158C0
		internal void m00001a(byte[] p0, c0001fe p1, c00005c p2)
		{
			this.f0000c0 = p1;
			this.f001e21 = p2;
			this.f001e17.m00001a(p0);
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x000176DC File Offset: 0x000158DC
		internal c00009c m000006(c0001fe p0, c00005c p1)
		{
			this.f001e21 = p1;
			return new c00009c(base.m000006(p0));
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x000176F4 File Offset: 0x000158F4
		protected override void WriteCore()
		{
			this.f0000c0.SetAttr(16, null);
			this.f0000c0.SetAttr(202, null);
			this.f0000c0.SetAttr(402, null);
			for (int i = 0; i < this.f0000c0.p000006; i++)
			{
				int num = this.f0000c0.m00006c(i);
				object p = this.f0000c0.m00006b(i);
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
									base.m0000a6(enum000097.f0001ef, p);
									break;
								case 11:
								case 13:
								case 15:
									break;
								case 12:
									this.m000d1d(false);
									break;
								case 14:
									this.m000d1d(true);
									break;
								case 16:
									if (this.f001e21 != null)
									{
										if (this.f001e21.f0000e0 != -1)
										{
											this.f0000c2.m000195(enum000097.f0002d8, this.f001e21.f0000e0);
										}
										if (this.f001e21.f0000df)
										{
											this.f0000c2.m000193(enum000097.f0001f1, 1);
										}
										if (this.f001e21.f0000dd)
										{
											this.f0000c2.m000193(enum000097.f0001f0, 1);
										}
									}
									break;
								default:
									if (num2 != 20)
									{
										if (num2 == 30)
										{
											base.m0000aa(enum000097.f0002d0, p);
										}
									}
									else
									{
										base.m0000ac(enum000097.f000231, p);
									}
									break;
								}
							}
							else if (num2 != 40)
							{
								if (num2 != 45)
								{
									if (num2 == 50)
									{
										base.m0000a8(enum000097.f0002ad, p);
									}
								}
								else
								{
									base.m0000a6(enum000097.f000230, p);
								}
							}
							else
							{
								base.m0000aa(enum000097.f0002d1, p);
							}
						}
						else if (num2 <= 80)
						{
							if (num2 != 60)
							{
								if (num2 != 70)
								{
									if (num2 == 80)
									{
										base.m0000a6(enum000097.f0001f5, p);
									}
								}
								else
								{
									base.m0000a6(enum000097.f0001f4, p);
								}
							}
							else
							{
								base.m0000a6(enum000097.f0001f3, p);
							}
						}
						else if (num2 != 90)
						{
							if (num2 != 100)
							{
								if (num2 == 110)
								{
									base.m0000a6(enum000097.f0001f8, p);
								}
							}
							else
							{
								base.m0000a6(enum000097.f0001f7, p);
							}
						}
						else
						{
							base.m0000a6(enum000097.f0001f6, p);
						}
					}
					else if (num2 <= 170)
					{
						if (num2 <= 140)
						{
							if (num2 != 120)
							{
								if (num2 != 130)
								{
									if (num2 == 140)
									{
										base.m0000a6(enum000097.f000236, p);
									}
								}
								else
								{
									base.m0000a6(enum000097.f0001fa, p);
								}
							}
							else
							{
								base.m0000a6(enum000097.f0001f9, p);
							}
						}
						else if (num2 != 150)
						{
							if (num2 != 160)
							{
								if (num2 == 170)
								{
									base.m0000a6(enum000097.f0001fe, p);
								}
							}
							else
							{
								base.m0000ac(enum000097.f000237, p);
							}
						}
						else
						{
							base.m0000a8(enum000097.f0002f5, p);
						}
					}
					else if (num2 <= 202)
					{
						if (num2 != 180)
						{
							if (num2 != 190)
							{
								switch (num2)
								{
								case 200:
									base.m0000a8(enum000097.f00029f, p);
									break;
								case 202:
									if (this.f001e21 != null)
									{
										if (this.f001e21.f0000dc)
										{
											this.f0000c2.m000193(enum000097.f0001fc, 1);
										}
										if (this.f001e21.f0000de)
										{
											this.f0000c2.m000193(enum000097.f0001fd, 1);
										}
									}
									break;
								}
							}
							else
							{
								base.m0000a8(enum000097.f0002b0, p);
							}
						}
						else
						{
							base.m0000a6(enum000097.f0001fb, p);
						}
					}
					else if (num2 <= 220)
					{
						if (num2 != 210)
						{
							if (num2 == 220)
							{
								base.m0000a8(enum000097.f0002a0, p);
							}
						}
						else
						{
							base.m0000a6(enum000097.f00023a, p);
						}
					}
					else if (num2 != 230)
					{
						if (num2 == 235)
						{
							this.m00127d(enum000097.f0002b3, p);
						}
					}
					else
					{
						this.m00127d(enum000097.f0002b2, p);
					}
				}
				else if (num2 <= 360)
				{
					if (num2 <= 290)
					{
						if (num2 <= 260)
						{
							if (num2 != 240)
							{
								if (num2 != 250)
								{
									if (num2 == 260)
									{
										base.m0000a6(enum000097.f000202, p);
									}
								}
								else
								{
									base.m0000a6(enum000097.f000201, p);
								}
							}
							else
							{
								this.m00127d(enum000097.f0002b4, p);
							}
						}
						else if (num2 != 265)
						{
							switch (num2)
							{
							case 268:
								base.m0000a6(enum000097.f000205, p);
								break;
							case 269:
								break;
							case 270:
								this.m00127d(enum000097.f0002b5, p);
								break;
							default:
								if (num2 == 290)
								{
									base.m0000a8(enum000097.f0002a2, p);
								}
								break;
							}
						}
						else
						{
							base.m0000a6(enum000097.f0001ff, p);
						}
					}
					else if (num2 <= 330)
					{
						if (num2 != 300)
						{
							if (num2 != 310)
							{
								if (num2 == 330)
								{
									base.m0000a6(enum000097.f000203, p);
								}
							}
							else
							{
								base.m0000a6(enum000097.f00022e, p);
							}
						}
						else
						{
							base.m0000a6(enum000097.f00023b, p);
						}
					}
					else if (num2 != 340)
					{
						if (num2 != 350)
						{
							if (num2 == 360)
							{
								base.m0000b0(enum000097.f0002d4, p);
							}
						}
						else
						{
							base.m0000a8(enum000097.f0002b7, p);
						}
					}
					else
					{
						base.m0000a8(enum000097.f0002a3, p);
					}
				}
				else if (num2 <= 420)
				{
					if (num2 <= 390)
					{
						if (num2 != 370)
						{
							if (num2 != 380)
							{
								if (num2 == 390)
								{
									base.m0000a8(enum000097.f0002a9, p);
								}
							}
							else
							{
								base.m0000a8(enum000097.f0002a8, p);
							}
						}
						else
						{
							base.m0000b4(enum000097.f0002a5, p);
						}
					}
					else
					{
						switch (num2)
						{
						case 400:
							base.m0000a6(enum000097.f00022f, p);
							break;
						case 401:
							break;
						case 402:
							base.m0000ad(enum000097.f0002d5, 160);
							base.m0000b5(enum000097.f00031c, 370);
							base.m0000b1(enum000097.f00031d, 360);
							break;
						default:
							if (num2 != 410)
							{
								if (num2 == 420)
								{
									base.m0000a8(enum000097.f0002ab, p);
								}
							}
							else
							{
								base.m0000a8(enum000097.f0002aa, p);
							}
							break;
						}
					}
				}
				else if (num2 <= 450)
				{
					if (num2 != 430)
					{
						if (num2 != 440)
						{
							if (num2 == 450)
							{
								base.m0000ae(enum000097.f0002d6, p);
							}
						}
						else
						{
							base.m0000a6(enum000097.f000204, p);
						}
					}
					else
					{
						base.m0000a8(enum000097.f0002a7, p);
					}
				}
				else if (num2 <= 480)
				{
					if (num2 != 460)
					{
						if (num2 == 480)
						{
							base.m0000aa(enum000097.f0002d7, p);
						}
					}
					else if (this.f0000c0.m000067(460))
					{
						this.f0000c2.m000197(enum000097.f0002a1);
						enum0001c0 enum0001c = (enum0001c0)this.f0000c0.m0006a1(460);
						this.f0000c2.Write((byte)enum0001c);
						int num3 = (int)this.f0000c0.m0006a1(470);
						this.f0000c2.Write((byte)num3);
					}
				}
				else if (num2 != 490)
				{
					if (num2 != 600)
					{
					}
				}
				else
				{
					base.m0000a8(enum000097.f0002ac, p);
				}
			}
			base.m0000bc(enum000097.f00031e, enum000097.f00023c);
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00017F58 File Offset: 0x00016158
		private void m00127d(enum000097 p0, object p1)
		{
			if (p1 != null)
			{
				string p2 = (string)p1;
				this.f0000c2.m000194(p0, this.f000b89.m000c0e(p2));
			}
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x00017F88 File Offset: 0x00016188
		private void m000d1d(bool p0)
		{
			c0001f9 c0001f = p0 ? this.p00017e.p000593 : this.p00017e.p000592;
			if (c0001f == null)
			{
				return;
			}
			this.f0000c2.m000193(p0 ? enum000097.f0001ee : enum000097.f0001ed, 129);
			int p = this.f0000c3.m0000a0(c0001f.p0000a8);
			this.f0000c2.m000194(p0 ? enum000097.f00029c : enum000097.f0002a4, p);
			this.f0000c2.m000197(p0 ? enum000097.f0002ce : enum000097.f0002d3);
			c000007.m000006(c0001f.p0003a1, this.f0000c2);
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x0001802C File Offset: 0x0001622C
		bool i0001af.m0005dc(enum000097 p0, enum000053 p1, int p2, BinaryReader p3)
		{
			if (p1 != enum000053.f0000c5)
			{
				return true;
			}
			this.f000053 = p3;
			if (p0 > enum000097.f0002a6)
			{
				if (p0 <= enum000097.f0002d2)
				{
					if (p0 <= enum000097.f0002b0)
					{
						if (p0 <= enum000097.f0002ac)
						{
							switch (p0)
							{
							case enum000097.f0002a7:
								this.f0000c0.SetAttr(430, (int)this.f000053.ReadInt16());
								return true;
							case (enum000097)18540:
								return false;
							case enum000097.f0002a8:
								this.f0000c0.SetAttr(380, (int)this.f000053.ReadUInt16());
								return true;
							case enum000097.f0002a9:
								this.f0000c0.SetAttr(390, (int)this.f000053.ReadUInt16());
								return true;
							default:
								switch (p0)
								{
								case enum000097.f0002aa:
									this.f0000c0.SetAttr(410, (int)this.f000053.ReadUInt16());
									return true;
								case enum000097.f0002ab:
									this.f0000c0.SetAttr(420, (int)this.f000053.ReadUInt16());
									return true;
								default:
									if (p0 != enum000097.f0002ac)
									{
										return false;
									}
									this.f0000c0.SetAttr(490, (enum00005e)this.f000053.ReadInt16());
									return true;
								}
								break;
							}
						}
						else
						{
							if (p0 == enum000097.f0002ad)
							{
								this.f0000c0.SetAttr(50, (int)this.f000053.ReadInt16());
								return true;
							}
							if (p0 == enum000097.f0002ae)
							{
								string value = this.f000b89.m000acb((int)this.f000053.ReadInt16());
								this.f0000c0.SetAttr(230, value);
								this.f0000c0.SetAttr(270, value);
								this.f0000c0.SetAttr(235, value);
								this.f0000c0.SetAttr(240, value);
								return true;
							}
							switch (p0)
							{
							case enum000097.f0002af:
							{
								int num = (int)this.f000053.ReadUInt16();
								this.f0000c0.SetAttr(380, num);
								this.f0000c0.SetAttr(340, num);
								this.f0000c0.SetAttr(390, num);
								return true;
							}
							case (enum000097)19010:
								return false;
							case enum000097.f0002b0:
								break;
							default:
								return false;
							}
						}
					}
					else if (p0 <= enum000097.f0002b7)
					{
						switch (p0)
						{
						case enum000097.f0002b2:
							this.f0000c0.SetAttr(230, this.f000b89.m000acb((int)this.f000053.ReadInt16()));
							return true;
						case enum000097.f0002b3:
							this.f0000c0.SetAttr(235, this.f000b89.m000acb((int)this.f000053.ReadInt16()));
							return true;
						case enum000097.f0002b4:
							this.f0000c0.SetAttr(240, this.f000b89.m000acb((int)this.f000053.ReadInt16()));
							return true;
						default:
							if (p0 == enum000097.f0002b5)
							{
								this.f0000c0.SetAttr(270, this.f000b89.m000acb((int)this.f000053.ReadInt16()));
								return true;
							}
							if (p0 != enum000097.f0002b7)
							{
								return false;
							}
							this.f0000c0.SetAttr(350, (int)this.f000053.ReadUInt16());
							return true;
						}
					}
					else
					{
						if (p0 == enum000097.f0002ce)
						{
							this.m00127f(this.p00017e.p000593);
							return true;
						}
						if (p0 != enum000097.f0002cf)
						{
							switch (p0)
							{
							case enum000097.f0002d0:
								this.f0000c0.SetAttr(30, this.f000053.ReadInt32());
								return true;
							case enum000097.f0002d1:
								this.f0000c0.SetAttr(40, this.f000053.ReadInt32());
								return true;
							case enum000097.f0002d2:
								return true;
							default:
								return false;
							}
						}
						else
						{
							if (this.f001e21 != null)
							{
								this.f001e21.f0000e0 = this.f000053.ReadInt32();
								return true;
							}
							return true;
						}
					}
				}
				else if (p0 <= enum000097.f0002d9)
				{
					if (p0 <= enum000097.f0002d6)
					{
						switch (p0)
						{
						case enum000097.f0002d3:
							this.m00127f(this.p00017e.p000592);
							return true;
						case enum000097.f0002d4:
							base.m0000b7(360);
							return true;
						default:
							if (p0 == enum000097.f0002d5)
							{
								this.f0000c0.SetAttr(160, c00004d.m00009d(this.f000053.ReadInt32()));
								return true;
							}
							if (p0 != enum000097.f0002d6)
							{
								return false;
							}
							this.f0000c0.SetAttr(450, c00004d.m00009d(this.f000053.ReadInt32()));
							return true;
						}
					}
					else
					{
						if (p0 == enum000097.f0002d7)
						{
							this.f0000c0.SetAttr(480, this.f000053.ReadInt32());
							return true;
						}
						if (p0 != enum000097.f0002d8)
						{
							if (p0 != enum000097.f0002d9)
							{
								return false;
							}
							if (this.f001e21 != null)
							{
								this.f001e21.f0000e2 = this.f000b89.m000acb((int)this.f000053.ReadUInt16());
								this.f001e21.f0000e1 = (char)this.f000053.ReadUInt16();
								this.f001e21.f0000dc = true;
								return true;
							}
							return true;
						}
						else
						{
							if (this.f001e21 != null)
							{
								this.f001e21.f0000e0 = this.f000053.ReadInt32();
								this.f001e21.f0000dc = true;
								return true;
							}
							return true;
						}
					}
				}
				else if (p0 <= enum000097.f000317)
				{
					if (p0 == enum000097.f0002f5)
					{
						this.f0000c0.SetAttr(150, (int)this.f000053.ReadInt16());
						return true;
					}
					if (p0 == enum000097.f000314)
					{
						return true;
					}
					switch (p0)
					{
					case enum000097.f000316:
						return true;
					case (enum000097)51784:
						return false;
					case enum000097.f000317:
						break;
					default:
						return false;
					}
				}
				else if (p0 <= enum000097.f00031a)
				{
					if (p0 != enum000097.f000319 && p0 != enum000097.f00031a)
					{
						return false;
					}
					return true;
				}
				else
				{
					switch (p0)
					{
					case enum000097.f00031c:
						base.m0000ba(370);
						return true;
					case enum000097.f00031d:
						base.m0000b8(360);
						return true;
					default:
						if (p0 != enum000097.f00031e)
						{
							return false;
						}
						base.m0000bb(new c0001fe());
						return true;
					}
				}
				this.f0000c0.SetAttr(190, (int)this.f000053.ReadUInt16());
				return true;
			}
			if (p0 <= enum000097.f000231)
			{
				if (p0 <= enum000097.f000203)
				{
					if (p0 <= enum000097.f0001f2)
					{
						switch (p0)
						{
						case enum000097.f0001ed:
						{
							int num2 = (int)this.f000053.ReadByte();
							if (num2 != 0)
							{
								this.p00017e.p000592 = new c0001f9(enum0001fa.f000ab6);
								return true;
							}
							return true;
						}
						case enum000097.f0001ee:
						{
							int num3 = (int)this.f000053.ReadByte();
							if (num3 != 0)
							{
								this.p00017e.p000593 = new c0001f9(enum0001fa.f000ab5);
								return true;
							}
							return true;
						}
						case enum000097.f0001ef:
							this.f0000c0.SetAttr(10, c00005a.m001280(this.f000053.ReadByte()));
							return true;
						case (enum000097)2051:
						case (enum000097)2052:
						case (enum000097)2053:
							break;
						case enum000097.f0001f0:
							if (this.f001e21 != null)
							{
								this.f001e21.f0000dd = (this.f000053.ReadByte() == 1);
								return true;
							}
							return true;
						default:
							if (p0 != enum000097.f0001f1)
							{
								if (p0 == enum000097.f0001f2)
								{
									return true;
								}
							}
							else
							{
								if (this.f001e21 != null)
								{
									this.f001e21.f0000df = (this.f000053.ReadByte() == 1);
									return true;
								}
								return true;
							}
							break;
						}
					}
					else
					{
						switch (p0)
						{
						case enum000097.f0001f3:
							this.f0000c0.SetAttr(60, c00005a.m001280(this.f000053.ReadByte()));
							return true;
						case enum000097.f0001f4:
							this.f0000c0.SetAttr(70, c00005a.m001280(this.f000053.ReadByte()));
							return true;
						case enum000097.f0001f5:
							this.f0000c0.SetAttr(80, c00005a.m001280(this.f000053.ReadByte()));
							return true;
						case enum000097.f0001f6:
							this.f0000c0.SetAttr(90, c00005a.m001280(this.f000053.ReadByte()));
							return true;
						case enum000097.f0001f7:
							this.f0000c0.SetAttr(100, c00005a.m001280(this.f000053.ReadByte()));
							return true;
						case enum000097.f0001f8:
							this.f0000c0.SetAttr(110, c00005a.m001280(this.f000053.ReadByte()));
							return true;
						case enum000097.f0001f9:
							this.f0000c0.SetAttr(120, c00005a.m001280(this.f000053.ReadByte()));
							return true;
						case enum000097.f0001fa:
							this.f0000c0.SetAttr(130, c00005a.m001280(this.f000053.ReadByte()));
							return true;
						default:
							switch (p0)
							{
							case enum000097.f0001fb:
								this.f0000c0.SetAttr(180, c00005a.m001280(this.f000053.ReadByte()));
								return true;
							case enum000097.f0001fc:
								if (this.f001e21 != null)
								{
									this.f001e21.f0000dc = (this.f000053.ReadByte() == 1);
									return true;
								}
								return true;
							case enum000097.f0001fd:
								if (this.f001e21 != null)
								{
									this.f001e21.f0000de = (this.f000053.ReadByte() == 1);
									return true;
								}
								return true;
							case (enum000097)2135:
							case (enum000097)2137:
							case enum000097.f000200:
								break;
							case enum000097.f0001fe:
								this.f0000c0.SetAttr(170, c00005a.m001280(this.f000053.ReadByte()));
								return true;
							case enum000097.f0001ff:
								this.f0000c0.SetAttr(265, c00005a.m001280(this.f000053.ReadByte()));
								return true;
							case enum000097.f000201:
								this.f0000c0.SetAttr(250, c00005a.m001280(this.f000053.ReadByte()));
								return true;
							case enum000097.f000202:
								this.f0000c0.SetAttr(260, c00005a.m001280(this.f000053.ReadByte()));
								return true;
							default:
								if (p0 == enum000097.f000203)
								{
									this.f0000c0.SetAttr(330, c00005a.m001280(this.f000053.ReadByte()));
									return true;
								}
								break;
							}
							break;
						}
					}
				}
				else if (p0 <= enum000097.f00022e)
				{
					if (p0 == enum000097.f000204)
					{
						this.f0000c0.SetAttr(440, c00005a.m001280(this.f000053.ReadByte()));
						return true;
					}
					if (p0 == enum000097.f000205)
					{
						this.f0000c0.SetAttr(268, c00005a.m001280(this.f000053.ReadByte()));
						return true;
					}
					if (p0 == enum000097.f00022e)
					{
						this.f0000c0.SetAttr(310, (TextEffect)this.f000053.ReadByte());
						return true;
					}
				}
				else
				{
					if (p0 == enum000097.f00022f)
					{
						this.f0000c0.SetAttr(400, (int)this.f000053.ReadByte());
						return true;
					}
					if (p0 == enum000097.f000230)
					{
						this.f0000c0.SetAttr(45, (enum000201)this.f000053.ReadByte());
						return true;
					}
					if (p0 == enum000097.f000231)
					{
						enum000049 p4 = (enum000049)this.f000053.ReadByte();
						this.f0000c0.SetAttr(20, c00004d.m000098(p4));
						return true;
					}
				}
			}
			else if (p0 <= enum000097.f00023d)
			{
				if (p0 <= enum000097.f00023a)
				{
					if (p0 == enum000097.f000236)
					{
						this.f0000c0.SetAttr(140, (Underline)this.f000053.ReadByte());
						return true;
					}
					if (p0 == enum000097.f000237)
					{
						this.f0000c0.SetAttr(160, c00004d.m000098((enum000049)this.f000053.ReadByte()));
						return true;
					}
					if (p0 == enum000097.f00023a)
					{
						this.f0000c0.SetAttr(210, (enum000061)this.f000053.ReadByte());
						return true;
					}
				}
				else
				{
					if (p0 == enum000097.f00023b)
					{
						this.f0000c0.SetAttr(300, c00005a.m001280(this.f000053.ReadByte()));
						return true;
					}
					if (p0 == enum000097.f00023c)
					{
						this.f000053.ReadByte();
						return true;
					}
					if (p0 == enum000097.f00023d)
					{
						return true;
					}
				}
			}
			else if (p0 <= enum000097.f0002a0)
			{
				if (p0 == enum000097.f00029c)
				{
					this.m00127e(this.p00017e.p000593);
					return true;
				}
				if (p0 == enum000097.f00029f)
				{
					this.f0000c0.SetAttr(200, (int)this.f000053.ReadInt16());
					return true;
				}
				if (p0 == enum000097.f0002a0)
				{
					this.f0000c0.SetAttr(220, (int)this.f000053.ReadUInt16());
					return true;
				}
			}
			else if (p0 <= enum000097.f0002a2)
			{
				if (p0 == enum000097.f0002a1)
				{
					this.f0000c0.SetAttr(460, (enum0001c0)this.f000053.ReadByte());
					this.f0000c0.SetAttr(470, (int)this.f000053.ReadByte());
					return true;
				}
				if (p0 == enum000097.f0002a2)
				{
					this.f0000c0.SetAttr(290, (int)this.f000053.ReadUInt16());
					return true;
				}
			}
			else
			{
				if (p0 == enum000097.f0002a3)
				{
					this.f0000c0.SetAttr(340, (int)this.f000053.ReadUInt16());
					return true;
				}
				switch (p0)
				{
				case enum000097.f0002a4:
					this.m00127e(this.p00017e.p000592);
					return true;
				case enum000097.f0002a5:
					base.m0000b9(370);
					return true;
				case enum000097.f0002a6:
					return true;
				}
			}
			return false;
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00018ED8 File Offset: 0x000170D8
		private void m00127e(c0001f9 p0)
		{
			int p = (int)this.f000053.ReadInt16();
			if (p0 != null)
			{
				p0.p0000a8 = this.f0000c3.m00009f(p);
			}
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00018F08 File Offset: 0x00017108
		private void m00127f(c0001f9 p0)
		{
			DateTime p0003a = c000007.m00001a(this.f000053);
			if (p0 != null)
			{
				p0.p0003a1 = p0003a;
			}
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00018F2C File Offset: 0x0001712C
		private static enum000165 m001280(byte p0)
		{
			switch (p0)
			{
			case 0:
				return enum000165.f000723;
			case 1:
				return enum000165.f000724;
			default:
				switch (p0)
				{
				case 128:
					return enum000165.f000725;
				case 129:
					return enum000165.f000726;
				default:
					return enum000165.f000724;
				}
				break;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x00018F70 File Offset: 0x00017170
		private c0001fe p00017e
		{
			get
			{
				return this.f0000c0 as c0001fe;
			}
		}

		// Token: 0x04000469 RID: 1129
		private readonly FontInfoCollection f000b89;

		// Token: 0x0400046A RID: 1130
		private readonly c00005b f001e17;

		// Token: 0x0400046B RID: 1131
		private c00005c f001e21;
	}
}
