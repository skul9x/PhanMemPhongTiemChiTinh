using System;
using System.IO;
using Aspose.Words.NS016;
using Aspose.Words.NS019;
using Aspose.Words.Tables;

namespace Aspose.Words.NS003
{
	// Token: 0x02000098 RID: 152
	internal class c000056 : c000052, i0001af
	{
		// Token: 0x06000784 RID: 1924 RVA: 0x00013ED8 File Offset: 0x000120D8
		internal c000056(BinaryReader dataReader, c000051 revisionAuthors, bool isIgnoreCantSplitOld) : base(revisionAuthors)
		{
			this.f001e17 = new c00005b(this, dataReader);
			this.f001e19 = isIgnoreCantSplitOld;
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00013F64 File Offset: 0x00012164
		internal c000094 m000006(c000066 p0)
		{
			return new c000094(base.m000006(p0));
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x00013F74 File Offset: 0x00012174
		internal void m00001a(byte[] p0, c000066 p1)
		{
			this.m001267(p1);
			this.f001e17.m00001a(p0);
			this.m001268();
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x00013F90 File Offset: 0x00012190
		internal void m001267(c000066 p0)
		{
			this.f0000c0 = p0;
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x00013F9C File Offset: 0x0001219C
		internal void m001268()
		{
			c000069 p0006b = this.p0000ba.p0006b1;
			if (p0006b == null)
			{
				return;
			}
			if (p0006b.Count == 0)
			{
				return;
			}
			if (this.p0000ba.m000067(4122))
			{
				int num = this.f001e1a + c000066.m0013f8(this.p0000ba, this.p0000ba.p0006b1.get_p000013(0));
				this.p0000ba.p0006b0 = num - this.p0000ba.p0005d3;
			}
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00014010 File Offset: 0x00012210
		public bool m0005dc(enum000097 p0, enum000053 p1, int p2, BinaryReader p3)
		{
			if (p1 != enum000053.f0000c8)
			{
				return true;
			}
			this.f000053 = p3;
			if (p0 <= enum000097.f0002f6)
			{
				if (p0 <= enum000097.f0002b8)
				{
					if (p0 <= enum000097.f00027e)
					{
						switch (p0)
						{
						case enum000097.f00027c:
						{
							int num = (int)p3.ReadByte();
							if (!this.f001e19)
							{
								this.f0000c0.SetAttr(4360, num == 0);
								return true;
							}
							return true;
						}
						case enum000097.f00027d:
							this.f0000c0.SetAttr(4040, p3.ReadByte() == 1);
							return true;
						default:
							switch (p0)
							{
							case enum000097.f00027f:
								this.f0000c0.SetAttr(4350, p3.ReadByte() == 0);
								return true;
							case enum000097.f000281:
							{
								int num2 = (int)p3.ReadByte();
								this.f0000c0.SetAttr(4360, num2 == 0);
								return true;
							}
							default:
								if (p0 == enum000097.f00027e)
								{
									base.m0000c1(4150, 4160);
									return true;
								}
								break;
							}
							break;
						}
					}
					else
					{
						if (p0 == enum000097.f000280)
						{
							this.f0000c0.SetAttr(4240, p3.ReadByte() == 1);
							return true;
						}
						if (p0 == enum000097.f000282)
						{
							this.f000053.ReadByte();
							return true;
						}
						if (p0 == enum000097.f0002b8)
						{
							this.f0000c0.SetAttr(4810, (RowAlignment)p3.ReadInt16());
							return true;
						}
					}
				}
				else if (p0 <= enum000097.f0002de)
				{
					if (p0 == enum000097.f0002b9)
					{
						this.f0000c0.SetAttr(4010, (RowAlignment)p3.ReadInt16());
						return true;
					}
					if (p0 == enum000097.f0002ba)
					{
						this.f0000c0.SetAttr(4380, p3.ReadInt16() != 0);
						return true;
					}
					if (p0 == enum000097.f0002de)
					{
						p3.ReadInt16();
						this.f0000c0.SetAttr(4140, (enum000067)p3.ReadInt16());
						return true;
					}
				}
				else
				{
					if (p0 == enum000097.f0002e0)
					{
						return true;
					}
					if (p0 == enum000097.f0002e1)
					{
						this.f0000c0.SetAttr(4400, p3.ReadInt32());
						return true;
					}
					if (p0 == enum000097.f0002f6)
					{
						int num3 = (int)p3.ReadInt16();
						HeightRule heightRule;
						if (num3 == 0)
						{
							heightRule = HeightRule.Auto;
						}
						else if (num3 > 0)
						{
							heightRule = HeightRule.AtLeast;
						}
						else
						{
							heightRule = HeightRule.Exactly;
						}
						this.f0000c0.SetAttr(4110, heightRule);
						this.f0000c0.SetAttr(4120, Math.Abs(num3));
						return true;
					}
				}
			}
			else if (p0 <= enum000097.f00032c)
			{
				if (p0 <= enum000097.f0002fe)
				{
					switch (p0)
					{
					case enum000097.f0002f7:
						base.m0000bd(4170, 4180);
						return true;
					case enum000097.f0002f8:
						base.m0000be(4190, 4200);
						return true;
					case enum000097.f0002f9:
						this.f0000c0.SetAttr(4210, (int)p3.ReadInt16());
						return true;
					case enum000097.f0002fa:
						this.f0000c0.SetAttr(4220, (int)p3.ReadInt16());
						return true;
					default:
						switch (p0)
						{
						case enum000097.f0002fb:
							this.f0000c0.SetAttr(4270, (int)p3.ReadInt16());
							return true;
						case enum000097.f0002fc:
							this.f0000c0.SetAttr(4280, (int)p3.ReadInt16());
							return true;
						default:
							if (p0 == enum000097.f0002fe)
							{
								p3.ReadInt16();
								return true;
							}
							break;
						}
						break;
					}
				}
				else
				{
					switch (p0)
					{
					case enum000097.f000320:
						base.m0000b7(4050);
						base.m0000b7(4060);
						base.m0000b7(4070);
						base.m0000b7(4080);
						base.m0000b7(4090);
						base.m0000b7(4100);
						return true;
					case enum000097.f000321:
					case (enum000097)54791:
						break;
					case enum000097.f000322:
					{
						int num4 = (int)p3.BaseStream.Position;
						int num5 = (int)p3.ReadByte();
						int[] array = new int[num5 + 1];
						for (int i = 0; i < array.Length; i++)
						{
							array[i] = (int)p3.ReadInt16();
						}
						this.f001e1a = array[0];
						c000069 c = new c000069();
						this.p0000ba.SetAttr(4122, c);
						bool flag = false;
						for (int j = 0; j < num5; j++)
						{
							c000068 c2 = new c000068();
							int num6 = (int)p3.BaseStream.Position - num4;
							if (num6 < p2)
							{
								c000058.m00001a(p3, c2);
							}
							else
							{
								flag = true;
							}
							int p0000e = array[j + 1] - array[j];
							c2.p0000e9 = p0000e;
							c.Add(c2);
						}
						if (flag)
						{
							this.p0000ba.p00066d = 108;
							this.p0000ba.p00066f = 108;
							return true;
						}
						return true;
					}
					case enum000097.f000323:
					{
						int num7 = p2 / 2;
						c000069 p0006b = this.p0000ba.p0006b1;
						for (int k = 0; k < num7; k++)
						{
							base.m0000b9(3170, p0006b.get_p000013(k));
						}
						return true;
					}
					default:
						if (p0 == enum000097.f000324)
						{
							this.m001269(44, p2, false);
							return true;
						}
						switch (p0)
						{
						case enum000097.f000325:
							this.m001269(0, p2, false);
							return true;
						case enum000097.f000326:
							base.m0000b8(4050);
							base.m0000b8(4060);
							base.m0000b8(4070);
							base.m0000b8(4080);
							base.m0000b8(4090);
							base.m0000b8(4100);
							return true;
						case enum000097.f000327:
							this.m001269(22, p2, false);
							return true;
						case enum000097.f000328:
							this.m001279(3110, p2);
							return true;
						case enum000097.f000329:
							this.m001279(3120, p2);
							return true;
						case enum000097.f00032a:
							this.m001279(3130, p2);
							return true;
						case enum000097.f00032b:
							this.m001279(3140, p2);
							return true;
						case enum000097.f00032c:
							this.m00127a(false);
							return true;
						}
						break;
					}
				}
			}
			else if (p0 <= enum000097.f000337)
			{
				switch (p0)
				{
				case enum000097.f000331:
					this.m00127a(true);
					return true;
				case (enum000097)54832:
				case (enum000097)54833:
					break;
				case enum000097.f000332:
				{
					int num8 = (int)p3.ReadByte();
					int num9 = (int)p3.ReadByte();
					c000056.enum00020d enum00020d = (c000056.enum00020d)p3.ReadByte();
					int num10;
					if (this.m001278(out num10))
					{
						num8 = Math.Min(num8, this.p0000ba.p0006b1.Count);
						num9 = Math.Min(num9, this.p0000ba.p0006b1.Count);
						for (int l = num8; l < num9; l++)
						{
							c000068 c3 = this.p0000ba.p0006b1.get_p000013(l);
							if ((enum00020d & c000056.enum00020d.f0007d2) != (c000056.enum00020d)0)
							{
								c3.SetAttr(3090, num10);
							}
							if ((enum00020d & c000056.enum00020d.f000098) != (c000056.enum00020d)0)
							{
								c3.SetAttr(3070, num10);
							}
							if ((enum00020d & c000056.enum00020d.f0007d4) != (c000056.enum00020d)0)
							{
								c3.SetAttr(3080, num10);
							}
							if ((enum00020d & c000056.enum00020d.f0007d3) != (c000056.enum00020d)0)
							{
								c3.SetAttr(3100, num10);
							}
						}
						return true;
					}
					return true;
				}
				case enum000097.f000333:
				{
					p3.ReadByte();
					p3.ReadByte();
					c000056.enum00020d enum00020d2 = (c000056.enum00020d)p3.ReadByte();
					int num11;
					if (this.m001278(out num11) && enum00020d2 == c000056.enum00020d.f000ad2)
					{
						this.f0000c0.SetAttr(4290, num11);
						return true;
					}
					return true;
				}
				case enum000097.f000334:
				{
					p3.ReadByte();
					p3.ReadByte();
					c000056.enum00020d enum00020d3 = (c000056.enum00020d)p3.ReadByte();
					int num12;
					if (!this.m001278(out num12))
					{
						enum00020d3 &= (c000056.enum00020d.f0007d2 | c000056.enum00020d.f0007d3);
						num12 = 0;
					}
					if ((enum00020d3 & c000056.enum00020d.f0007d2) != (c000056.enum00020d)0)
					{
						this.f0000c0.SetAttr(4020, num12);
					}
					if ((enum00020d3 & c000056.enum00020d.f000098) != (c000056.enum00020d)0)
					{
						this.f0000c0.SetAttr(4300, num12);
					}
					if ((enum00020d3 & c000056.enum00020d.f0007d4) != (c000056.enum00020d)0)
					{
						this.f0000c0.SetAttr(4310, num12);
					}
					if ((enum00020d3 & c000056.enum00020d.f0007d3) != (c000056.enum00020d)0)
					{
						this.f0000c0.SetAttr(4320, num12);
						return true;
					}
					return true;
				}
				default:
					switch (p0)
					{
					case enum000097.f000335:
						base.m0000ba(4330);
						return true;
					case (enum000097)54881:
						break;
					case enum000097.f000336:
						return true;
					default:
						if (p0 == enum000097.f000337)
						{
							base.m0000bb(new c000066());
							return true;
						}
						break;
					}
					break;
				}
			}
			else
			{
				switch (p0)
				{
				case enum000097.f000338:
					this.m001269(0, p2, true);
					return true;
				case enum000097.f000339:
					this.m001269(22, p2, true);
					return true;
				case (enum000097)54898:
					break;
				case enum000097.f00033a:
					this.m001269(44, p2, true);
					return true;
				default:
					switch (p0)
					{
					case enum000097.f00033d:
						this.f0000c0.SetAttr(4230, this.m001277());
						return true;
					case (enum000097)62997:
					case (enum000097)62998:
						break;
					case enum000097.f00033e:
						this.f0000c0.SetAttr(4250, this.m001277());
						return true;
					case enum000097.f00033f:
						this.f0000c0.SetAttr(4260, this.m001277());
						return true;
					default:
						if (p0 == enum000097.f000340)
						{
							int num13;
							if (this.m001278(out num13))
							{
								this.f0000c0.SetAttr(4340, num13);
								return true;
							}
							return true;
						}
						break;
					}
					break;
				}
			}
			return false;
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x000149F0 File Offset: 0x00012BF0
		private void m001269(int p0, int p1, bool p2)
		{
			int num = p1 % 10;
			int num2 = num;
			if (num2 != 0)
			{
				if (num2 != 4)
				{
					throw new InvalidOperationException(string.Intern("Cell shading in unknown format is encountered."));
				}
				p1 += 256;
			}
			if (!p2)
			{
				c000069 p0006b = this.p0000ba.p0006b1;
				int num3 = p1 / 10;
				int num4 = p0 + num3;
				for (int i = p0; i < num4; i++)
				{
					base.m0000ba(3170, p0006b.get_p000013(i));
				}
				return;
			}
			this.f000053.BaseStream.Position += (long)p1;
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00014A80 File Offset: 0x00012C80
		protected override void WriteCore()
		{
			this.m00126a();
			if (this.p0000ba.m000067(4020))
			{
				this.f0000c2.m000194(enum000097.f0002fe, (this.p0000ba.p00066d + this.p0000ba.p00066f) / 2);
			}
			base.m0000a4(enum000097.f00027c, 4360);
			base.m0000a2(enum000097.f00027d, 4040);
			this.m00126c(false);
			this.m000d24();
			this.m00126e();
			this.m00126b(false, false, 0);
			this.m00126d();
			base.m0000a7(enum000097.f0002ba, 4380);
			base.m0000c2(enum000097.f00027e, 4150, 4160);
			base.m0000bf(enum000097.f0002f7, 4170, 4180);
			base.m0000c0(enum000097.f0002f8, 4190, 4200);
			base.m0000a7(enum000097.f0002f9, 4210);
			base.m0000a7(enum000097.f0002fa, 4220);
			this.m00126b(true, false, 2);
			this.m00126b(true, false, 0);
			this.m00126c(true);
			this.m001272(enum000097.f00033d, 4230);
			base.m0000a2(enum000097.f000280, 4240);
			this.m00126b(true, false, 1);
			this.m001272(enum000097.f00033e, 4250);
			this.m001272(enum000097.f00033f, 4260);
			this.m00126f(enum000097.f000328, 3110);
			this.m00126f(enum000097.f000329, 3120);
			this.m00126f(enum000097.f00032a, 3130);
			this.m00126f(enum000097.f00032b, 3140);
			base.m0000a7(enum000097.f0002fb, 4270);
			base.m0000a7(enum000097.f0002fc, 4280);
			this.m001274();
			if (this.p0000ba.m000067(4290))
			{
				this.m001276(enum000097.f000333, 0, 1, c000056.enum00020d.f000ad2, this.p0000ba.p000268);
			}
			this.m001275();
			this.m001270();
			base.m0000b5(enum000097.f000335, 4330);
			this.m001273(enum000097.f000340, 4340, enum0001bb.f000923);
			base.m0000a4(enum000097.f00027f, 4350);
			base.m0000a4(enum000097.f000281, 4360);
			this.m00126b(true, true, 0);
			this.m00126b(true, true, 1);
			this.m00126b(true, true, 2);
			base.m0000a7(enum000097.f0002b9, 4010);
			base.m0000a9(enum000097.f0002e1, 4400);
			base.m0000bc(enum000097.f000337, enum000097.f000282);
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00014D0C File Offset: 0x00012F0C
		private void m00126a()
		{
			object obj = this.p0000ba.m0006ed(4010);
			if (obj != null)
			{
				if (this.p0000ba.p000590)
				{
					obj = c000066.m0012ff((RowAlignment)obj);
				}
				this.f0000c2.m000194(enum000097.f0002b8, (int)obj);
			}
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00014D64 File Offset: 0x00012F64
		private void m00126b(bool p0, bool p1, int p2)
		{
			c000069 p0006b = this.p0000ba.p0006b1;
			if (p0006b.p000022)
			{
				int num;
				int num2;
				enum000097 p3;
				if (p0)
				{
					num = p2 * 22;
					if (num >= p0006b.Count)
					{
						return;
					}
					num2 = Math.Min(p0006b.Count, (p2 + 1) * 22);
					p3 = (p1 ? c000056.f001e1c[p2] : c000056.f001e1b[p2]);
				}
				else
				{
					num = 0;
					num2 = p0006b.Count;
					p3 = enum000097.f000323;
				}
				int num3 = num2 - num;
				int num4 = num3 * c00004c.m00008e(p0);
				if (num4 > 220)
				{
					throw new InvalidOperationException(string.Intern("Cell shading sprm is too long."));
				}
				this.f0000c2.m000197(p3);
				this.f0000c2.Write((byte)num4);
				for (int i = num; i < num2; i++)
				{
					Shading shading = (Shading)p0006b.get_p000013(i).m0006ed(3170);
					if (shading == null || shading.p0002cc)
					{
						shading = c000056.f001e1d;
					}
					c00004c.m000006(shading, this.f0000c2, p0);
				}
			}
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00014E64 File Offset: 0x00013064
		private void m00126c(bool p0)
		{
			if (this.p0000ba.p0006a4)
			{
				this.f0000c2.m000197(p0 ? enum000097.f000326 : enum000097.f000320);
				this.f0000c2.Write((byte)(c00004a.m00008e(p0) * 6));
				c00004a.m000006(this.p0000ba.p0000c4, this.f0000c2, false, p0);
				c00004a.m000006(this.p0000ba.p0000c6, this.f0000c2, false, p0);
				c00004a.m000006(this.p0000ba.p0000c5, this.f0000c2, false, p0);
				c00004a.m000006(this.p0000ba.p0000c7, this.f0000c2, false, p0);
				c00004a.m000006(this.p0000ba.p0006a5, this.f0000c2, false, p0);
				c00004a.m000006(this.p0000ba.p0006a6, this.f0000c2, false, p0);
			}
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00014F40 File Offset: 0x00013140
		private void m000d24()
		{
			if (this.p0000ba.m000067(4110) || this.p0000ba.m000067(4120))
			{
				int num = this.p0000ba.p0000b3;
				if (this.p0000ba.p000674 == HeightRule.Exactly)
				{
					num = -num;
				}
				this.f0000c2.m000194(enum000097.f0002f6, num);
			}
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00014FA0 File Offset: 0x000131A0
		private void m00126d()
		{
			if (this.p0000ba.m000067(4140))
			{
				this.f0000c2.m000197(enum000097.f0002de);
				this.f0000c2.Write(0);
				this.f0000c2.Write((short)this.p0000ba.p0006a7);
			}
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00014FF4 File Offset: 0x000131F4
		private void m00126e()
		{
			c000069 p0006b = this.p0000ba.p0006b1;
			this.f0000c2.m000197(enum000097.f000322);
			int num = 1 + (p0006b.Count + 1) * 2 + p0006b.Count * 20 + 1;
			this.f0000c2.Write((short)num);
			this.f0000c2.Write((byte)p0006b.Count);
			int num2 = c000066.m0013f9(this.p0000ba, p0006b.get_p000013(0));
			this.f0000c2.Write((short)num2);
			for (int i = 0; i < p0006b.Count; i++)
			{
				num2 += p0006b.get_p000013(i).p0000e9;
				this.f0000c2.Write((short)num2);
			}
			for (int j = 0; j < p0006b.Count; j++)
			{
				c000058.m000006(p0006b.get_p000013(j), this.f0000c2);
			}
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x000150CC File Offset: 0x000132CC
		private void m00126f(enum000097 p0, int p1)
		{
			c000069 p0006b = this.p0000ba.p0006b1;
			this.f0000c2.m000197(p0);
			this.f0000c2.Write((byte)(p0006b.Count * 4));
			for (int i = 0; i < p0006b.Count; i++)
			{
				Border border = (Border)p0006b.get_p000013(i).m0006ed(p1);
				if (border == null || border.p0002cc)
				{
					border = c000056.f001e1e;
				}
				this.f0000c2.Write(c00004d.m00009c(border.Color));
			}
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00015150 File Offset: 0x00013350
		private void m001270()
		{
			c000069 p0006b = this.p0000ba.p0006b1;
			for (int i = 0; i < p0006b.Count; i++)
			{
				c000068 p = p0006b.get_p000013(i);
				this.m001271(p, i, 3150, c000056.enum00020d.f000ad0, false);
				this.m001271(p, i, 3150, c000056.enum00020d.f000ad0, true);
				this.m001271(p, i, 3160, c000056.enum00020d.f000ad1, false);
				this.m001271(p, i, 3160, c000056.enum00020d.f000ad1, true);
			}
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x000151C4 File Offset: 0x000133C4
		private void m001271(c000068 p0, int p1, int p2, c000056.enum00020d p3, bool p4)
		{
			Border border = (Border)p0.m0006ed(p2);
			if (border == null)
			{
				return;
			}
			this.f0000c2.m000197(p4 ? enum000097.f000331 : enum000097.f00032c);
			int num = 3 + c00004a.m00008e(p4);
			this.f0000c2.Write((byte)num);
			this.f0000c2.Write((byte)p1);
			this.f0000c2.Write((byte)(p1 + 1));
			this.f0000c2.Write((byte)p3);
			c00004a.m000006(border, this.f0000c2, false, p4);
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00015250 File Offset: 0x00013450
		private void m001272(enum000097 p0, int p1)
		{
			if (this.p0000ba.m000067(p1))
			{
				this.f0000c2.m000197(p0);
				c0001b8 c0001b = (c0001b8)this.p0000ba.m0006a1(p1);
				this.f0000c2.Write((byte)c0001b.p00000a);
				this.f0000c2.Write((short)c0001b.p0004a5);
			}
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x000152AC File Offset: 0x000134AC
		private void m001273(enum000097 p0, int p1, enum0001bb p2)
		{
			if (this.p0000ba.m000067(p1))
			{
				this.f0000c2.m000197(p0);
				this.f0000c2.Write((byte)p2);
				int num = (int)this.p0000ba.m0006a1(p1);
				this.f0000c2.Write((short)num);
			}
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00015300 File Offset: 0x00013500
		private void m001274()
		{
			c000069 p0006b = this.p0000ba.p0006b1;
			for (int i = 0; i < p0006b.Count; i++)
			{
				c000068 c = p0006b.get_p000013(i);
				if (c.p00066e == c.p000670 && c.p00066d == c.p00066f)
				{
					if (c.m000067(3070) || c.m000067(3080))
					{
						this.m001276(enum000097.f000332, i, i + 1, c000056.enum00020d.f000098 | c000056.enum00020d.f0007d4, c.p00066e);
					}
					if (c.m000067(3090) || c.m000067(3100))
					{
						this.m001276(enum000097.f000332, i, i + 1, c000056.enum00020d.f0007d2 | c000056.enum00020d.f0007d3, c.p00066d);
					}
				}
				else
				{
					if (c.m000067(3070))
					{
						this.m001276(enum000097.f000332, i, i + 1, c000056.enum00020d.f000098, c.p00066e);
					}
					if (c.m000067(3090))
					{
						this.m001276(enum000097.f000332, i, i + 1, c000056.enum00020d.f0007d2, c.p00066d);
					}
					if (c.m000067(3080))
					{
						this.m001276(enum000097.f000332, i, i + 1, c000056.enum00020d.f0007d4, c.p000670);
					}
					if (c.m000067(3100))
					{
						this.m001276(enum000097.f000332, i, i + 1, c000056.enum00020d.f0007d3, c.p00066f);
					}
				}
			}
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x0001544C File Offset: 0x0001364C
		private void m001275()
		{
			int p00066e = this.p0000ba.p00066e;
			int p = this.p0000ba.p000670;
			int p00066d = this.p0000ba.p00066d;
			int p00066f = this.p0000ba.p00066f;
			if (p00066e == p && p00066d == p00066f)
			{
				if (this.p0000ba.m000067(4300) || this.p0000ba.m000067(4310))
				{
					this.m001276(enum000097.f000334, 0, 1, c000056.enum00020d.f000098 | c000056.enum00020d.f0007d4, p00066e);
				}
				if (this.p0000ba.m000067(4020) || this.p0000ba.m000067(4320))
				{
					this.m001276(enum000097.f000334, 0, 1, c000056.enum00020d.f0007d2 | c000056.enum00020d.f0007d3, p00066d);
					return;
				}
			}
			else
			{
				if (this.p0000ba.m000067(4300))
				{
					this.m001276(enum000097.f000334, 0, 1, c000056.enum00020d.f000098, p00066e);
				}
				if (this.p0000ba.m000067(4020))
				{
					this.m001276(enum000097.f000334, 0, 1, c000056.enum00020d.f0007d2, p00066d);
				}
				if (this.p0000ba.m000067(4310))
				{
					this.m001276(enum000097.f000334, 0, 1, c000056.enum00020d.f0007d4, p);
				}
				if (this.p0000ba.m000067(4320))
				{
					this.m001276(enum000097.f000334, 0, 1, c000056.enum00020d.f0007d3, p00066f);
				}
			}
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00015580 File Offset: 0x00013780
		private void m001276(enum000097 p0, int p1, int p2, c000056.enum00020d p3, int p4)
		{
			this.f0000c2.m000197(p0);
			this.f0000c2.Write(6);
			this.f0000c2.Write((byte)p1);
			this.f0000c2.Write((byte)p2);
			this.f0000c2.Write((byte)p3);
			this.f0000c2.Write(3);
			this.f0000c2.Write((short)p4);
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x000155E8 File Offset: 0x000137E8
		private c0001b8 m001277()
		{
			enum0001bb p = (enum0001bb)this.f000053.ReadByte();
			int p2 = (int)this.f000053.ReadInt16();
			return c0001b8.m001087(p2, p);
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00015614 File Offset: 0x00013814
		private bool m001278(out int p0)
		{
			c0001b8 c0001b = this.m001277();
			if (c0001b.p00000a == enum0001bb.f000923)
			{
				p0 = c0001b.p0004a5;
				return true;
			}
			p0 = 0;
			return false;
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00015640 File Offset: 0x00013840
		private void m001279(int p0, int p1)
		{
			int num = p1 / 4;
			c000069 p0006b = this.p0000ba.p0006b1;
			for (int i = 0; i < num; i++)
			{
				int p2 = this.f000053.ReadInt32();
				if (p0006b.get_p000013(i).m000067(p0))
				{
					Border border = (Border)p0006b.get_p000013(i).m0006a1(p0);
					border.Color = c00004d.m00009d(p2);
				}
			}
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x000156A8 File Offset: 0x000138A8
		private void m00127a(bool p0)
		{
			int num = (int)this.f000053.ReadByte();
			int num2 = (int)this.f000053.ReadByte();
			c000056.enum00020d enum00020d = (c000056.enum00020d)this.f000053.ReadByte();
			Border border = p0 ? c00004a.m00008b(this.f000053, null) : c00004a.m00008a(this.f000053, null);
			num = Math.Min(num, this.p0000ba.p0006b1.Count);
			num2 = Math.Min(num2, this.p0000ba.p0006b1.Count);
			for (int i = num; i < num2; i++)
			{
				c000068 c = this.p0000ba.p0006b1.get_p000013(i);
				if ((enum00020d & c000056.enum00020d.f0007d2) != (c000056.enum00020d)0)
				{
					c.SetAttr(3120, border.m0000f3());
				}
				if ((enum00020d & c000056.enum00020d.f000098) != (c000056.enum00020d)0)
				{
					c.SetAttr(3110, border.m0000f3());
				}
				if ((enum00020d & c000056.enum00020d.f0007d4) != (c000056.enum00020d)0)
				{
					c.SetAttr(3130, border.m0000f3());
				}
				if ((enum00020d & c000056.enum00020d.f0007d3) != (c000056.enum00020d)0)
				{
					c.SetAttr(3140, border.m0000f3());
				}
				if ((enum00020d & c000056.enum00020d.f000ad0) != (c000056.enum00020d)0)
				{
					c.SetAttr(3150, border.m0000f3());
				}
				if ((enum00020d & c000056.enum00020d.f000ad1) != (c000056.enum00020d)0)
				{
					c.SetAttr(3160, border.m0000f3());
				}
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x000157DC File Offset: 0x000139DC
		private c000066 p0000ba
		{
			get
			{
				return (c000066)this.f0000c0;
			}
		}

		// Token: 0x04000454 RID: 1108
		private const int f001e18 = 22;

		// Token: 0x04000455 RID: 1109
		private readonly c00005b f001e17;

		// Token: 0x04000456 RID: 1110
		private readonly bool f001e19;

		// Token: 0x04000457 RID: 1111
		private int f001e1a;

		// Token: 0x04000458 RID: 1112
		private static readonly enum000097[] f001e1b = new enum000097[]
		{
			enum000097.f000325,
			enum000097.f000327,
			enum000097.f000324
		};

		// Token: 0x04000459 RID: 1113
		private static readonly enum000097[] f001e1c = new enum000097[]
		{
			enum000097.f000338,
			enum000097.f000339,
			enum000097.f00033a
		};

		// Token: 0x0400045A RID: 1114
		private static readonly Shading f001e1d = new Shading();

		// Token: 0x0400045B RID: 1115
		private static readonly Border f001e1e = new Border();

		// Token: 0x02000099 RID: 153
		[Flags]
		private enum enum00020d
		{
			// Token: 0x0400045D RID: 1117
			f000098 = 1,
			// Token: 0x0400045E RID: 1118
			f0007d2 = 2,
			// Token: 0x0400045F RID: 1119
			f0007d4 = 4,
			// Token: 0x04000460 RID: 1120
			f0007d3 = 8,
			// Token: 0x04000461 RID: 1121
			f000ad0 = 16,
			// Token: 0x04000462 RID: 1122
			f000ad1 = 32,
			// Token: 0x04000463 RID: 1123
			f000ad2 = 15
		}
	}
}
