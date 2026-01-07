using System;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;

namespace Aspose.Words.NS003
{
	// Token: 0x0200009B RID: 155
	internal class c000059 : c000052, i0001af
	{
		// Token: 0x060007A5 RID: 1957 RVA: 0x00015AA4 File Offset: 0x00013CA4
		internal c000059(BinaryReader dataReader, c000051 revisionAuthors) : base(revisionAuthors)
		{
			this.f001e17 = new c00005b(this, dataReader);
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x00015ABC File Offset: 0x00013CBC
		internal c0000a3 m000006(c00028a p0, c000055 p1)
		{
			this.f001e21 = p1;
			return new c0000a3(p0.p0002ee, base.m000006(p0));
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x00015AD8 File Offset: 0x00013CD8
		internal void m00001a(c0000a3 p0, c00028a p1, c000055 p2)
		{
			p1.p0002ee = p0.p0002ee;
			this.m00001a(p0.p00005d, p1, p2);
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00015AF4 File Offset: 0x00013CF4
		internal void m00001a(byte[] p0, c00028a p1, c000055 p2)
		{
			this.m001267(p1, p2);
			this.f001e17.m00001a(p0);
			this.m001268();
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x00015B10 File Offset: 0x00013D10
		internal void m001267(c00028a p0, c000055 p1)
		{
			this.f0000c0 = p0;
			this.f001e21 = p1;
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x00015B20 File Offset: 0x00013D20
		internal void m001268()
		{
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00015B24 File Offset: 0x00013D24
		public bool m0005dc(enum000097 p0, enum000053 p1, int p2, BinaryReader p3)
		{
			if (p1 != enum000053.f0000c4)
			{
				return true;
			}
			this.f000053 = p3;
			if (p0 > enum000097.f000294)
			{
				if (p0 <= enum000097.f0002f2)
				{
					if (p0 <= enum000097.f0002c6)
					{
						if (p0 <= enum000097.f0002bf)
						{
							if (p0 == enum000097.f000293)
							{
								this.m00127b(1160);
								return true;
							}
							if (p0 != enum000097.f0002bf)
							{
								return false;
							}
							int num = (int)this.f000053.ReadInt16();
							bool flag = this.f000053.ReadInt16() != 0;
							if (num >= 0)
							{
								this.f0000c0.SetAttr(1190, flag ? LineSpacingRule.Multiple : LineSpacingRule.AtLeast);
							}
							else
							{
								this.f0000c0.SetAttr(1190, LineSpacingRule.Exactly);
							}
							this.f0000c0.SetAttr(1180, Math.Abs(num));
							return true;
						}
						else
						{
							switch (p0)
							{
							case enum000097.f0002c0:
								base.m0000b7(1350);
								return true;
							case enum000097.f0002c1:
								base.m0000b7(1360);
								return true;
							case enum000097.f0002c2:
								base.m0000b7(1370);
								return true;
							case enum000097.f0002c3:
								base.m0000b7(1380);
								return true;
							case enum000097.f0002c4:
								base.m0000b7(1390);
								return true;
							default:
								if (p0 != enum000097.f0002c6)
								{
									return false;
								}
								this.f0000c0.SetAttr(1580, this.f000053.ReadInt32());
								return true;
							}
						}
					}
					else if (p0 <= enum000097.f0002c8)
					{
						if (p0 == enum000097.f0002c7)
						{
							return true;
						}
						if (p0 != enum000097.f0002c8)
						{
							return false;
						}
						base.m0000b7(1400);
						return true;
					}
					else if (p0 != enum000097.f0002cb)
					{
						switch (p0)
						{
						case enum000097.f0002e7:
							this.f0000c0.SetAttr(1630, (int)this.f000053.ReadInt16());
							return true;
						case enum000097.f0002e9:
							this.f0000c0.SetAttr(1620, (int)this.f000053.ReadInt16());
							return true;
						case (enum000097)33808:
							return false;
						case enum000097.f0002eb:
							break;
						default:
							switch (p0)
							{
							case enum000097.f0002f0:
								base.m0000bd(1292, 1290);
								return true;
							case enum000097.f0002f1:
								base.m0000be(1302, 1300);
								return true;
							case enum000097.f0002f2:
								this.f0000c0.SetAttr(1310, (int)this.f000053.ReadInt16());
								return true;
							default:
								return false;
							}
							break;
						}
					}
					else
					{
						if (this.f001e21 == null)
						{
							return true;
						}
						this.f001e21.f0000cc = this.f000053.ReadInt32();
						if (this.f001e21.f0000cc < 0 || this.f001e21.f0000cc > 1000)
						{
							this.f001e21.f0000cc = 1;
							return true;
						}
						return true;
					}
				}
				else if (p0 <= enum000097.f000303)
				{
					if (p0 <= enum000097.f0002ec)
					{
						switch (p0)
						{
						case enum000097.f0002f3:
							this.f0000c0.SetAttr(1490, (int)this.f000053.ReadInt16());
							return true;
						case enum000097.f0002f4:
							this.f0000c0.SetAttr(1500, (int)this.f000053.ReadInt16());
							return true;
						default:
							switch (p0)
							{
							case enum000097.f0002e8:
								this.f0000c0.SetAttr(1150, (int)this.f000053.ReadInt16());
								return true;
							case enum000097.f0002ea:
								this.f0000c0.SetAttr(1160, (int)this.f000053.ReadInt16());
								return true;
							case (enum000097)33887:
								return false;
							case enum000097.f0002ec:
								break;
							default:
								return false;
							}
							break;
						}
					}
					else
					{
						switch (p0)
						{
						case enum000097.f0002ff:
							this.f0000c0.SetAttr(1200, (int)this.f000053.ReadInt16());
							return true;
						case enum000097.f000300:
							this.f0000c0.SetAttr(1220, (int)this.f000053.ReadInt16());
							return true;
						default:
							if (p0 != enum000097.f000302)
							{
								if (p0 != enum000097.f000303)
								{
									return false;
								}
								if (this.p00017d.p00021c == null)
								{
									this.p00017d.p00021c = new TabStopCollection();
								}
								c000054.m00001a(this.f000053, this.p00017d.p00021c, false);
								return true;
							}
							else
							{
								p3.ReadByte();
								int num2 = (int)p3.ReadUInt16();
								int num3 = (int)p3.ReadUInt16();
								int num4 = num3 - num2;
								int[] array = new int[num4 + 1];
								for (int i = 0; i < array.Length; i++)
								{
									array[i] = (int)p3.ReadUInt16();
								}
								if (this.p00017d.p0002ee > num2 && this.p00017d.p0002ee <= num3)
								{
									this.p00017d.p0002ee = array[this.p00017d.p0002ee - num2];
									return true;
								}
								return true;
							}
							break;
						}
					}
				}
				else if (p0 <= enum000097.f000306)
				{
					if (p0 == enum000097.f000304)
					{
						if (this.p00017d.p00021c == null)
						{
							this.p00017d.p00021c = new TabStopCollection();
						}
						c000054.m00001a(this.f000053, this.p00017d.p00021c, true);
						return true;
					}
					if (p0 != enum000097.f000306)
					{
						return false;
					}
					return true;
				}
				else
				{
					if (p0 == enum000097.f000308)
					{
						this.p00017d.m0012fe();
						this.m000ac3(this.p00017d.p0005d2);
						return true;
					}
					switch (p0)
					{
					case enum000097.f00030a:
						base.m0000ba(1460);
						return true;
					case enum000097.f000309:
						base.m0000b8(1350);
						return true;
					case enum000097.f00030b:
						base.m0000b8(1360);
						return true;
					case enum000097.f00030c:
						base.m0000b8(1370);
						return true;
					case enum000097.f00030d:
						base.m0000b8(1380);
						return true;
					case enum000097.f00030e:
						base.m0000b8(1390);
						return true;
					default:
						if (p0 != enum000097.f000313)
						{
							return false;
						}
						base.m0000bb(new c00028a());
						return true;
					}
				}
				this.f0000c0.SetAttr(1170, (int)this.f000053.ReadInt16());
				return true;
			}
			if (p0 <= enum000097.f000229)
			{
				if (p0 <= enum000097.f000219)
				{
					if (p0 <= enum000097.f00020f)
					{
						switch (p0)
						{
						case enum000097.f000206:
							this.f0000c0.SetAttr(1610, (ParagraphAlignment)this.f000053.ReadByte());
							return true;
						case enum000097.f000207:
							this.f0000c0.SetAttr(1030, this.f000053.ReadByte() == 1);
							return true;
						case enum000097.f000208:
							this.f0000c0.SetAttr(1040, this.f000053.ReadByte() == 1);
							return true;
						case enum000097.f000209:
							this.f0000c0.SetAttr(1050, this.f000053.ReadByte() == 1);
							return true;
						case enum000097.f00020a:
							this.f0000c0.SetAttr(1060, this.f000053.ReadByte() == 1);
							return true;
						case enum000097.f00020b:
						case enum000097.f00020c:
						case (enum000097)9226:
						case (enum000097)9227:
							break;
						case enum000097.f00020d:
							this.f0000c0.SetAttr(1130, this.f000053.ReadByte() == 1);
							return true;
						default:
							switch (p0)
							{
							case enum000097.f00020e:
							{
								if (this.f001e21 == null)
								{
									return true;
								}
								bool flag2 = this.f000053.ReadByte() == 1;
								if (flag2 && this.f001e21.f0000cc == 0)
								{
									this.f001e21.f0000cc = 1;
									return true;
								}
								return true;
							}
							case enum000097.f00020f:
								if (this.f001e21 != null)
								{
									this.f001e21.f0000c9 = (this.f000053.ReadByte() == 1);
									return true;
								}
								return true;
							}
							break;
						}
					}
					else
					{
						if (p0 == enum000097.f000210)
						{
							this.f0000c0.SetAttr(1340, (WrapType)this.f000053.ReadByte());
							return true;
						}
						switch (p0)
						{
						case enum000097.f000211:
							this.f0000c0.SetAttr(1410, this.f000053.ReadByte() == 1);
							return true;
						case enum000097.f000212:
							this.f0000c0.SetAttr(1520, this.f000053.ReadByte() == 1);
							return true;
						case enum000097.f000213:
							this.f0000c0.SetAttr(1470, this.f000053.ReadByte() == 1);
							return true;
						case enum000097.f000214:
							this.f0000c0.SetAttr(1070, this.f000053.ReadByte() == 1);
							return true;
						case enum000097.f000215:
							this.f0000c0.SetAttr(1080, this.f000053.ReadByte() == 1);
							return true;
						case enum000097.f000216:
							this.f0000c0.SetAttr(1090, this.f000053.ReadByte() == 1);
							return true;
						case enum000097.f000217:
							this.f0000c0.SetAttr(1100, this.f000053.ReadByte() == 1);
							return true;
						case enum000097.f000218:
							this.f0000c0.SetAttr(1240, this.f000053.ReadByte() == 1);
							return true;
						case enum000097.f000219:
							this.f0000c0.SetAttr(1250, this.f000053.ReadByte() == 1);
							return true;
						}
					}
				}
				else if (p0 <= enum000097.f000223)
				{
					switch (p0)
					{
					case enum000097.f00021b:
						this.p00017d.p000590 = (this.f000053.ReadByte() == 1);
						return true;
					case (enum000097)9282:
					case (enum000097)9285:
					case (enum000097)9286:
					case (enum000097)9289:
					case (enum000097)9290:
						break;
					case enum000097.f00021c:
						this.p00017d.m0012fe();
						this.p00017d.p0005d2.p0005c0 = (p3.ReadByte() != 0);
						return true;
					case enum000097.f00021d:
						return true;
					case enum000097.f00021e:
						this.f0000c0.SetAttr(1260, this.f000053.ReadByte() == 1);
						return true;
					case enum000097.f00021f:
						this.f0000c0.SetAttr(1270, this.f000053.ReadByte() == 1);
						return true;
					case enum000097.f000220:
						if (this.f001e21 != null)
						{
							this.f001e21.f0000cb = (this.f000053.ReadByte() == 1);
							return true;
						}
						return true;
					case enum000097.f000221:
						if (this.f001e21 != null)
						{
							this.f001e21.f0000ca = (this.f000053.ReadByte() == 1);
							return true;
						}
						return true;
					default:
						switch (p0)
						{
						case enum000097.f000222:
							this.f0000c0.SetAttr(1210, this.f000053.ReadByte() == 1);
							return true;
						case enum000097.f000223:
							this.f0000c0.SetAttr(1230, this.f000053.ReadByte() == 1);
							return true;
						}
						break;
					}
				}
				else
				{
					if (p0 == enum000097.f000224)
					{
						this.f0000c0.SetAttr(1020, (ParagraphAlignment)this.f000053.ReadByte());
						return true;
					}
					if (p0 == enum000097.f000226)
					{
						this.f0000c0.SetAttr(1022, this.f000053.ReadByte() == 1);
						return true;
					}
					if (p0 == enum000097.f000229)
					{
						return true;
					}
				}
			}
			else if (p0 <= enum000097.f00022d)
			{
				if (p0 <= enum000097.f00022b)
				{
					if (p0 == enum000097.f00022a)
					{
						this.p00017d.p000093 = (int)this.f000053.ReadByte();
						return true;
					}
					if (p0 == enum000097.f00022b)
					{
						base.m0000c1(1320, 1330);
						return true;
					}
				}
				else
				{
					if (p0 == enum000097.f00022c)
					{
						this.f0000c0.SetAttr(1280, (OutlineLevel)this.f000053.ReadByte());
						return true;
					}
					if (p0 == enum000097.f00022d)
					{
						this.f000053.ReadByte();
						return true;
					}
				}
			}
			else if (p0 <= enum000097.f00028d)
			{
				switch (p0)
				{
				case enum000097.f000289:
				{
					int num5 = (int)this.f000053.ReadInt16();
					if (num5 > 0)
					{
						this.f0000c0.SetAttr(1420, num5);
						this.f0000c0.SetAttr(1430, HeightRule.Exactly);
						return true;
					}
					if (num5 < 0)
					{
						this.f0000c0.SetAttr(1420, num5 & 32767);
						this.f0000c0.SetAttr(1430, HeightRule.AtLeast);
						return true;
					}
					this.f0000c0.SetAttr(1420, 0);
					this.f0000c0.SetAttr(1430, HeightRule.Auto);
					return true;
				}
				case enum000097.f00028a:
				{
					int num6 = (int)this.f000053.ReadInt16();
					this.f0000c0.SetAttr(1440, (enum00028b)(num6 & 7));
					this.f0000c0.SetAttr(1450, (num6 & 248) >> 3);
					return true;
				}
				case enum000097.f00028b:
					base.m0000b9(1460);
					return true;
				default:
					switch (p0)
					{
					case enum000097.f00028c:
						this.f0000c0.SetAttr(1510, (enum00028c)this.f000053.ReadUInt16());
						return true;
					case enum000097.f00028d:
						this.f0000c0.SetAttr(1480, (TextOrientation)this.f000053.ReadInt16());
						return true;
					}
					break;
				}
			}
			else
			{
				if (p0 == enum000097.f000291)
				{
					this.p00017d.p0002ee = (int)this.f000053.ReadInt16();
					return true;
				}
				if (p0 == enum000097.f000292)
				{
					int num7 = (int)this.f000053.ReadInt16();
					if (num7 == 2047)
					{
						num7 = 0;
					}
					this.f0000c0.SetAttr(1120, num7);
					return true;
				}
				if (p0 == enum000097.f000294)
				{
					this.m00127b(1620);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x000169E8 File Offset: 0x00014BE8
		private void m00127b(int p0)
		{
			int num = (int)this.f000053.ReadInt16();
			int num2 = (int)this.f0000c0.m0006a1(p0);
			int num3 = num2 + num;
			this.f0000c0.SetAttr(p0, (num3 < 0) ? 0 : num3);
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00016A30 File Offset: 0x00014C30
		protected override void WriteCore()
		{
			this.f0000c0.SetAttr(1174, null);
			this.f0000c0.SetAttr(1172, null);
			this.f0000c0.SetAttr(1288, null);
			this.f0000c0.SetAttr(1522, null);
			for (int i = 0; i < this.f0000c0.p000006; i++)
			{
				int num = this.f0000c0.m00006c(i);
				object obj = this.f0000c0.m00006b(i);
				int num2 = num;
				if (num2 <= 1230)
				{
					if (num2 <= 1110)
					{
						if (num2 <= 1050)
						{
							if (num2 <= 1020)
							{
								if (num2 != 1000)
								{
									if (num2 == 1020)
									{
										this.m00126a((ParagraphAlignment)obj);
									}
								}
								else if (base.p00001c)
								{
									base.m0000a8(enum000097.f000291, obj);
								}
							}
							else if (num2 != 1030)
							{
								if (num2 != 1040)
								{
									if (num2 == 1050)
									{
										base.m0000a3(enum000097.f000209, obj);
									}
								}
								else
								{
									base.m0000a3(enum000097.f000208, obj);
								}
							}
							else
							{
								base.m0000a3(enum000097.f000207, obj);
							}
						}
						else if (num2 <= 1080)
						{
							if (num2 != 1060)
							{
								if (num2 != 1070)
								{
									if (num2 == 1080)
									{
										base.m0000a3(enum000097.f000215, obj);
									}
								}
								else
								{
									base.m0000a3(enum000097.f000214, obj);
								}
							}
							else
							{
								base.m0000a3(enum000097.f00020a, obj);
							}
						}
						else if (num2 != 1090)
						{
							if (num2 != 1100)
							{
								if (num2 == 1110)
								{
									base.m0000a6(enum000097.f00022a, obj);
								}
							}
							else
							{
								base.m0000a3(enum000097.f000217, obj);
							}
						}
						else
						{
							base.m0000a3(enum000097.f000216, obj);
						}
					}
					else if (num2 <= 1150)
					{
						if (num2 <= 1125)
						{
							if (num2 != 1120)
							{
								if (num2 == 1125)
								{
									this.m000d07();
								}
							}
							else
							{
								base.m0000a8(enum000097.f000292, obj);
							}
						}
						else if (num2 != 1130)
						{
							if (num2 != 1140)
							{
								if (num2 == 1150)
								{
									this.m00127c((int)obj, enum000097.f0002e7, enum000097.f0002e9);
								}
							}
							else
							{
								TabStopCollection p00021c = this.p00017d.p00021c;
								if (p00021c != null && !p00021c.HasTolerances)
								{
									c000054.m000006(p00021c, this.f0000c2);
								}
							}
						}
						else
						{
							base.m0000a3(enum000097.f00020d, obj);
						}
					}
					else if (num2 <= 1200)
					{
						if (num2 != 1160)
						{
							switch (num2)
							{
							case 1170:
								base.m0000a8(enum000097.f0002eb, obj);
								break;
							case 1171:
							case 1173:
								break;
							case 1172:
							{
								TabStopCollection p00021c2 = this.p00017d.p00021c;
								if (p00021c2 != null && p00021c2.HasTolerances)
								{
									c000054.m000006(p00021c2, this.f0000c2);
								}
								break;
							}
							case 1174:
								this.m000d03();
								break;
							default:
								if (num2 == 1200)
								{
									base.m0000a8(enum000097.f0002ff, obj);
								}
								break;
							}
						}
						else
						{
							this.m00127c((int)obj, enum000097.f0002e9, enum000097.f0002e7);
						}
					}
					else if (num2 != 1210)
					{
						if (num2 != 1220)
						{
							if (num2 == 1230)
							{
								base.m0000a3(enum000097.f000223, obj);
							}
						}
						else
						{
							base.m0000a8(enum000097.f000300, obj);
						}
					}
					else
					{
						base.m0000a3(enum000097.f000222, obj);
					}
				}
				else if (num2 <= 1390)
				{
					if (num2 <= 1280)
					{
						if (num2 <= 1250)
						{
							if (num2 != 1240)
							{
								if (num2 == 1250)
								{
									base.m0000a3(enum000097.f000219, obj);
								}
							}
							else
							{
								base.m0000a3(enum000097.f000218, obj);
							}
						}
						else if (num2 != 1260)
						{
							if (num2 != 1270)
							{
								if (num2 == 1280)
								{
									base.m0000a6(enum000097.f00022c, obj);
								}
							}
							else
							{
								base.m0000a3(enum000097.f00021f, obj);
							}
						}
						else
						{
							base.m0000a3(enum000097.f00021e, obj);
						}
					}
					else if (num2 <= 1360)
					{
						if (num2 != 1288)
						{
							if (num2 != 1350)
							{
								if (num2 == 1360)
								{
									base.m0000b0(enum000097.f0002c1, obj);
								}
							}
							else
							{
								base.m0000b0(enum000097.f0002c0, obj);
							}
						}
						else
						{
							base.m0000bf(enum000097.f0002f0, 1292, 1290);
							base.m0000c0(enum000097.f0002f1, 1302, 1300);
							base.m0000a7(enum000097.f0002f2, 1310);
							base.m0000c2(enum000097.f00022b, 1320, 1330);
							base.m0000a5(enum000097.f000210, 1340);
						}
					}
					else if (num2 != 1370)
					{
						if (num2 != 1380)
						{
							if (num2 == 1390)
							{
								base.m0000b0(enum000097.f0002c4, obj);
							}
						}
						else
						{
							base.m0000b0(enum000097.f0002c3, obj);
						}
					}
					else
					{
						base.m0000b0(enum000097.f0002c2, obj);
					}
				}
				else if (num2 <= 1460)
				{
					if (num2 <= 1410)
					{
						if (num2 != 1400)
						{
							if (num2 == 1410)
							{
								base.m0000a3(enum000097.f000211, obj);
							}
						}
						else
						{
							base.m0000b0(enum000097.f0002c8, obj);
						}
					}
					else if (num2 != 1430)
					{
						if (num2 != 1440)
						{
							if (num2 == 1460)
							{
								base.m0000b4(enum000097.f00028b, obj);
							}
						}
						else
						{
							enum00028b enum00028b = (enum00028b)this.f0000c0.m0006a1(1440);
							int num3 = (int)this.f0000c0.m0006a1(1450);
							int p = (int)(enum00028b | (enum00028b)(num3 << 3));
							this.f0000c2.m000194(enum000097.f00028a, p);
						}
					}
					else
					{
						int num4 = (int)this.f0000c0.m0006a1(1420);
						if ((HeightRule)this.f0000c0.m0006a1(1430) == HeightRule.AtLeast)
						{
							num4 |= 32768;
						}
						this.f0000c2.m000194(enum000097.f000289, num4);
					}
				}
				else if (num2 <= 1490)
				{
					if (num2 != 1470)
					{
						if (num2 != 1480)
						{
							if (num2 == 1490)
							{
								base.m0000a8(enum000097.f0002f3, obj);
							}
						}
						else
						{
							base.m0000a8(enum000097.f00028d, obj);
						}
					}
					else
					{
						base.m0000a3(enum000097.f000213, obj);
					}
				}
				else if (num2 != 1500)
				{
					if (num2 != 1510)
					{
						switch (num2)
						{
						case 1520:
							base.m0000a3(enum000097.f000212, obj);
							break;
						case 1522:
							base.m0000b5(enum000097.f00030a, 1460);
							base.m0000b1(enum000097.f000309, 1350);
							base.m0000b1(enum000097.f00030b, 1360);
							base.m0000b1(enum000097.f00030c, 1370);
							base.m0000b1(enum000097.f00030d, 1380);
							base.m0000b1(enum000097.f00030e, 1390);
							break;
						}
					}
					else
					{
						base.m0000a8(enum000097.f00028c, obj);
					}
				}
				else
				{
					base.m0000a8(enum000097.f0002f4, obj);
				}
			}
			if (this.f001e21 != null)
			{
				if (this.f001e21.f0000cb)
				{
					this.f0000c2.m000196(enum000097.f000220, this.f001e21.f0000cb);
				}
				if (this.f001e21.f0000ca)
				{
					this.f0000c2.m000196(enum000097.f000221, this.f001e21.f0000ca);
				}
				if (this.f001e21.f0000cc != 0)
				{
					this.f0000c2.m000196(enum000097.f00020e, true);
				}
				if (this.f001e21.f0000c9)
				{
					this.f0000c2.m000196(enum000097.f00020f, this.f001e21.f0000c9);
				}
				if (this.f001e21.f0000cc != 0)
				{
					this.f0000c2.m000195(enum000097.f0002cb, this.f001e21.f0000cc);
				}
			}
			base.m0000a2(enum000097.f00021b, 1560);
			base.m0000a7(enum000097.f0002e8, 1150);
			base.m0000a7(enum000097.f0002ea, 1160);
			base.m0000a7(enum000097.f0002ec, 1170);
			base.m0000a5(enum000097.f000224, 1020);
			base.m0000a2(enum000097.f000226, 1022);
			base.m0000a9(enum000097.f0002c6, 1580);
			base.m0000bc(enum000097.f000313, enum000097.f00022d);
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00017368 File Offset: 0x00015568
		private void m00126a(ParagraphAlignment p0)
		{
			if (this.p00017d.p000590)
			{
				p0 = c00028a.m0012ff(p0);
			}
			this.f0000c2.m000193(enum000097.f000206, (int)p0);
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00017390 File Offset: 0x00015590
		private void m00127c(int p0, enum000097 p1, enum000097 p2)
		{
			enum000097 p3 = this.p00017d.p000590 ? p2 : p1;
			this.f0000c2.m000194(p3, p0);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x000173BC File Offset: 0x000155BC
		private void m000d03()
		{
			if (this.f0000c0.m000067(1180) || this.f0000c0.m000067(1190))
			{
				LineSpacingRule lineSpacingRule = (LineSpacingRule)this.f0000c0.m0006a1(1190);
				int num = (int)this.f0000c0.m0006a1(1180);
				if (lineSpacingRule == LineSpacingRule.Exactly)
				{
					num = -num;
				}
				this.f0000c2.m000197(enum000097.f0002bf);
				this.f0000c2.Write((short)num);
				this.f0000c2.Write((lineSpacingRule == LineSpacingRule.Multiple) ? 1 : 0);
			}
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00017454 File Offset: 0x00015654
		private void m000ac3(c00023b p0)
		{
			int num = (int)this.f000053.ReadByte();
			p0.p0005c1 = (num != 0);
			this.f000053.ReadByte();
			p0.p0000a8 = this.f0000c3.m00009f((int)this.f000053.ReadInt16());
			p0.p0003a1 = c000007.m00001a(this.f000053);
			for (int i = 0; i < 9; i++)
			{
				p0.p0005c2[i] = this.f000053.ReadByte();
			}
			for (int j = 0; j < 9; j++)
			{
				p0.p0005c3[j] = (NumberStyle)this.f000053.ReadByte();
			}
			this.f000053.ReadInt16();
			for (int k = 0; k < 9; k++)
			{
				p0.p0005c4[k] = this.f000053.ReadInt32();
			}
			p0.p00035f = c00002c.m000051(this.f000053, 64);
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x00017534 File Offset: 0x00015734
		private void m000d07()
		{
			c00023b p0005d = this.p00017d.p0005d2;
			if (p0005d == null)
			{
				return;
			}
			if (p0005d.p0005c0)
			{
				this.f0000c2.m000196(enum000097.f00021c, true);
			}
			if (p0005d.p0005be)
			{
				this.f0000c2.m000197(enum000097.f000308);
				this.f0000c2.Write(128);
				int num = (int)this.f0000c2.BaseStream.Position;
				this.f0000c2.Write(p0005d.p0005c1 ? 1 : 0);
				this.f0000c2.Write(0);
				this.f0000c2.Write((short)this.f0000c3.m0000a0(p0005d.p0000a8));
				c000007.m000006(p0005d.p0003a1, this.f0000c2);
				for (int i = 0; i < 9; i++)
				{
					this.f0000c2.Write(p0005d.p0005c2[i]);
				}
				for (int j = 0; j < 9; j++)
				{
					this.f0000c2.Write((byte)p0005d.p0005c3[j]);
				}
				this.f0000c2.Write(0);
				for (int k = 0; k < 9; k++)
				{
					this.f0000c2.Write(p0005d.p0005c4[k]);
				}
				c00002c.m000052(p0005d.p00035f, this.f0000c2, 64);
				long position = this.f0000c2.BaseStream.Position;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x00017690 File Offset: 0x00015890
		private c00028a p00017d
		{
			get
			{
				return (c00028a)this.f0000c0;
			}
		}

		// Token: 0x04000465 RID: 1125
		private const int f001e1f = 128;

		// Token: 0x04000466 RID: 1126
		private const int f001e20 = 64;

		// Token: 0x04000467 RID: 1127
		private readonly c00005b f001e17;

		// Token: 0x04000468 RID: 1128
		private c000055 f001e21;
	}
}
