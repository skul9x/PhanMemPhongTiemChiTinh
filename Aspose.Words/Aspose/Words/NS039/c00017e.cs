using System;
using System.Drawing;
using System.IO;
using System.Text;
using Aspose.Words.NS013;
using Aspose.Words.NS038;

namespace Aspose.Words.NS039
{
	// Token: 0x02000364 RID: 868
	internal class c00017e : c00017f
	{
		// Token: 0x06001F01 RID: 7937 RVA: 0x000A700C File Offset: 0x000A520C
		protected override void DoPlay()
		{
			Stream p0000a = base.p0000fb.p0000a4;
			p0000a.Position = (long)base.p0000fb.p0000ec;
			this.f000053 = new c000197(p0000a);
			while (p0000a.Position < p0000a.Length)
			{
				int num = this.f000053.ReadInt32();
				enum000284 recordType = (enum000284)this.f000053.ReadUInt16();
				int num2 = (int)p0000a.Position;
				int num3 = num * 2 - 6;
				if (!this.DoPlayRecord(recordType, num3))
				{
					return;
				}
				int num4 = num2 + num3;
				if (p0000a.Position != (long)num4)
				{
					p0000a.Position = (long)num4;
				}
			}
		}

		// Token: 0x06001F02 RID: 7938 RVA: 0x000A70A0 File Offset: 0x000A52A0
		protected virtual bool DoPlayRecord(enum000284 recordType, int dataSize)
		{
			if (recordType <= enum000284.f000c52)
			{
				if (recordType <= enum000284.f000c6b)
				{
					if (recordType <= enum000284.f000c6d)
					{
						if (recordType <= enum000284.f000c4b)
						{
							if (recordType == enum000284.f0000e3)
							{
								return false;
							}
							if (recordType == enum000284.f000c4b)
							{
								base.m0004d3();
							}
						}
						else
						{
							switch (recordType)
							{
							case enum000284.f000c61:
							case (enum000284)54:
							case enum000284.f000c63:
								break;
							default:
								if (recordType == enum000284.f000c6d)
								{
									this.m0012c8();
								}
								break;
							}
						}
					}
					else if (recordType <= enum000284.f000c5b)
					{
						switch (recordType)
						{
						case enum000284.f000c2f:
							this.m0012cf();
							break;
						case enum000284.f000c30:
							this.m0012bf();
							break;
						case enum000284.f000c31:
						case enum000284.f000c32:
						case enum000284.f000c34:
							break;
						case enum000284.f000c33:
							this.m0012d0();
							break;
						case enum000284.f000c35:
							this.m0012d3();
							break;
						default:
							switch (recordType)
							{
							case enum000284.f000c54:
								base.m0004d4();
								break;
							case enum000284.f000c57:
								this.m0012bd();
								break;
							case enum000284.f000c58:
								this.m0012be();
								break;
							case enum000284.f000c5a:
								this.m00055a();
								break;
							case enum000284.f000c5b:
								this.m0012d2();
								break;
							}
							break;
						}
					}
					else if (recordType != enum000284.f000c65)
					{
						if (recordType != enum000284.f000c68)
						{
							if (recordType != enum000284.f000c6b)
							{
							}
						}
						else
						{
							this.m0012cd();
						}
					}
				}
				else if (recordType <= enum000284.f000c4d)
				{
					if (recordType <= enum000284.f000c6e)
					{
						if (recordType != enum000284.f000c6c)
						{
							if (recordType == enum000284.f000c6e)
							{
								this.m0012cc();
							}
						}
						else
						{
							this.m00085e();
						}
					}
					else
					{
						switch (recordType)
						{
						case enum000284.f000c2e:
							this.m0012ce();
							break;
						case (enum000284)514:
						case (enum000284)515:
						case (enum000284)516:
						case (enum000284)517:
						case (enum000284)518:
						case (enum000284)519:
						case (enum000284)520:
						case enum000284.f000c37:
						case (enum000284)528:
						case (enum000284)530:
							break;
						case enum000284.f000c36:
							this.m0012d1();
							break;
						case enum000284.f000c38:
							this.m0012c0();
							break;
						case enum000284.f000c39:
							this.m0012c1();
							break;
						case enum000284.f000c3a:
							this.m0012c4();
							break;
						case enum000284.f000c3b:
							this.m0012c5();
							break;
						case enum000284.f000c3c:
							this.m0012c2();
							break;
						case enum000284.f000c3e:
							this.m0012c6();
							break;
						case enum000284.f000c40:
							this.m0004ba();
							break;
						case enum000284.f000c41:
							this.m00072e();
							break;
						default:
							if (recordType == enum000284.f000c4d)
							{
								this.m0012da();
							}
							break;
						}
					}
				}
				else if (recordType <= enum000284.f000c5d)
				{
					if (recordType != enum000284.f000c55)
					{
						if (recordType != enum000284.f000c5d)
						{
						}
					}
					else
					{
						this.m0012bb();
					}
				}
				else if (recordType != enum000284.f000c60)
				{
					switch (recordType)
					{
					case enum000284.f000c6f:
						this.m0012c9();
						break;
					case enum000284.f000c70:
						this.m0012cb();
						break;
					case enum000284.f000c71:
						this.m0012ca();
						break;
					default:
						switch (recordType)
						{
						case enum000284.f000c51:
							this.m0004bd();
							break;
						case enum000284.f000c52:
							this.m0004be();
							break;
						}
						break;
					}
				}
			}
			else if (recordType <= enum000284.f000c53)
			{
				if (recordType <= enum000284.f000c62)
				{
					if (recordType <= enum000284.f000c4c)
					{
						switch (recordType)
						{
						case enum000284.f000c3d:
							this.m0012c3();
							break;
						case (enum000284)1041:
						case (enum000284)1043:
						case (enum000284)1044:
						case (enum000284)1047:
						case enum000284.f000c46:
						case (enum000284)1050:
							break;
						case enum000284.f000c3f:
							this.m0012c7();
							break;
						case enum000284.f000c42:
							this.m0012d9();
							break;
						case enum000284.f000c43:
							this.m0012d8();
							break;
						case enum000284.f000c45:
							this.m0004b6();
							break;
						case enum000284.f000c48:
							this.m0004c1();
							break;
						default:
							if (recordType == enum000284.f000c4c)
							{
								this.m0004c3();
							}
							break;
						}
					}
					else if (recordType != enum000284.f000c56)
					{
						if (recordType != enum000284.f000c62)
						{
						}
					}
					else
					{
						this.m0012bc();
					}
				}
				else if (recordType <= enum000284.f000c64)
				{
					if (recordType != enum000284.f000c4e)
					{
						if (recordType == enum000284.f000c64)
						{
							this.m0004bf();
						}
					}
					else
					{
						this.m0004c5();
					}
				}
				else if (recordType != enum000284.f000c6a)
				{
					switch (recordType)
					{
					case enum000284.f000c49:
						this.m0004c2();
						break;
					case enum000284.f000c4a:
						break;
					default:
						if (recordType == enum000284.f000c53)
						{
							this.m0012db();
						}
						break;
					}
				}
			}
			else if (recordType <= enum000284.f000c5c)
			{
				if (recordType <= enum000284.f000c44)
				{
					if (recordType != enum000284.f000c72)
					{
						if (recordType == enum000284.f000c44)
						{
							this.m0004b4();
						}
					}
					else
					{
						this.m00082d();
					}
				}
				else if (recordType != enum000284.f000c47)
				{
					if (recordType == enum000284.f000c5c)
					{
						this.m0004b5();
					}
				}
				else
				{
					this.m0004bb();
				}
			}
			else if (recordType <= enum000284.f000c5e)
			{
				if (recordType != enum000284.f000c66)
				{
					if (recordType == enum000284.f000c5e)
					{
						this.m0004b7();
					}
				}
				else
				{
					this.m0012d7();
				}
			}
			else if (recordType != enum000284.f000c67)
			{
				if (recordType != enum000284.f000c5f)
				{
					if (recordType == enum000284.f000c69)
					{
						this.m0012d4(dataSize);
					}
				}
			}
			else
			{
				this.m0012d5(dataSize);
			}
			return true;
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x000A7600 File Offset: 0x000A5800
		private void m0012bb()
		{
			uint p = (uint)this.f000053.ReadUInt16();
			uint p2 = (uint)this.f000053.ReadUInt16();
			c00017d p3 = (c00017d)base.p0000ff.get_p000013(p);
			this.f0000d6.m0004b9(p3, null, base.p0000fc.m000563(p2));
		}

		// Token: 0x06001F04 RID: 7940 RVA: 0x000A7650 File Offset: 0x000A5850
		private void m0012bc()
		{
			uint p = (uint)this.f000053.ReadUInt16();
			uint p2 = (uint)this.f000053.ReadUInt16();
			this.f000053.ReadInt16();
			int num = (int)this.f000053.ReadInt16();
			Pen pen = new Pen(base.p0000fc.m000563(p2));
			pen.Width = (float)num;
			c00017d p3 = (c00017d)base.p0000ff.get_p000013(p);
			this.f0000d6.m0004b9(p3, pen, null);
		}

		// Token: 0x06001F05 RID: 7941 RVA: 0x000A76CC File Offset: 0x000A58CC
		private void m0012bd()
		{
			uint p = (uint)this.f000053.ReadUInt16();
			c00017d p2 = (c00017d)base.p0000ff.get_p000013(p);
			this.f0000d6.m0004b9(p2, Pens.Black, null);
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x000A770C File Offset: 0x000A590C
		private void m0012be()
		{
			uint p = (uint)this.f000053.ReadUInt16();
			c00017d p2 = (c00017d)base.p0000ff.get_p000013(p);
			this.f0000d6.m0004b9(p2, null, base.p0000fc.p000112);
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x000A7750 File Offset: 0x000A5950
		private void m0012bf()
		{
			base.p0000fc.p00011a = (enum000277)this.f000053.ReadInt16();
			base.p0000fc.m000565();
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x000A7774 File Offset: 0x000A5974
		private void m0012c0()
		{
			base.p0000fc.m00055b(this.f000053.m000546());
			base.p0000fc.m000565();
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x000A7798 File Offset: 0x000A5998
		private void m0012c1()
		{
			SizeF p = this.f000053.m000548();
			base.p0000fc.m00055c(p);
			base.p0000fc.m000565();
		}

		// Token: 0x06001F0A RID: 7946 RVA: 0x000A77C8 File Offset: 0x000A59C8
		private void m0012c2()
		{
			PointF location = base.p0000fc.p000115.Location;
			PointF pointF = this.f000053.m000546();
			base.p0000fc.m00055b(new PointF(location.X + pointF.X, location.Y + pointF.Y));
			base.p0000fc.m000565();
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x000A7830 File Offset: 0x000A5A30
		private void m0012c3()
		{
			base.p0000fc.m00055c(this.m000835(base.p0000fc.p000115.Size));
			base.p0000fc.m000565();
		}

		// Token: 0x06001F0C RID: 7948 RVA: 0x000A786C File Offset: 0x000A5A6C
		private void m0012c4()
		{
			base.m0004d5(this.f000053.m000546());
			base.p0000fc.m000565();
		}

		// Token: 0x06001F0D RID: 7949 RVA: 0x000A788C File Offset: 0x000A5A8C
		private void m0012c5()
		{
			base.m0004d6(this.f000053.m000548());
			base.p0000fc.m000565();
		}

		// Token: 0x06001F0E RID: 7950 RVA: 0x000A78AC File Offset: 0x000A5AAC
		private void m0012c6()
		{
			PointF location = base.p0000fd.Location;
			PointF pointF = this.f000053.m000546();
			base.m0004d5(new PointF(location.X + pointF.X, location.Y + pointF.Y));
			base.p0000fc.m000565();
		}

		// Token: 0x06001F0F RID: 7951 RVA: 0x000A7908 File Offset: 0x000A5B08
		private SizeF m000835(SizeF p0)
		{
			int num = (int)this.f000053.ReadInt16();
			int num2 = (int)this.f000053.ReadInt16();
			int num3 = (int)this.f000053.ReadInt16();
			int num4 = (int)this.f000053.ReadInt16();
			if (num == 0 || num3 == 0)
			{
				throw new InvalidOperationException(string.Intern("Invalid scale values."));
			}
			return new SizeF(p0.Width * (float)num4 / (float)num3, p0.Height * (float)num2 / (float)num);
		}

		// Token: 0x06001F10 RID: 7952 RVA: 0x000A797C File Offset: 0x000A5B7C
		private void m0012c7()
		{
			base.m0004d6(this.m000835(base.p0000fd.Size));
			base.p0000fc.m000565();
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x000A79B0 File Offset: 0x000A5BB0
		private void m0012c8()
		{
			c0001fd p = new c0001fd();
			this.m00085d(p);
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x000A79CC File Offset: 0x000A5BCC
		private void m00082d()
		{
			c00017d c00017d = new c00017d();
			c00017d.m000697(this.f000053);
			this.m00085d(c00017d);
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x000A79F4 File Offset: 0x000A5BF4
		private void m0012c9()
		{
			c0001fd c0001fd = new c0001fd();
			c0001fd.m000697(this.f000053);
			this.m00085d(c0001fd);
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x000A7A1C File Offset: 0x000A5C1C
		private void m0012ca()
		{
			c000281 c = new c000281();
			c.m000697(this.f000053);
			this.m00085d(c);
		}

		// Token: 0x06001F15 RID: 7957 RVA: 0x000A7A44 File Offset: 0x000A5C44
		private void m0012cb()
		{
			c0001d8 c0001d = new c0001d8();
			c0001d.m000697(this.f000053);
			this.m00085d(c0001d);
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x000A7A6C File Offset: 0x000A5C6C
		private void m0012cc()
		{
			c000281 c = new c000281();
			c.m00081b(this.f000053);
			this.m00085d(c);
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x000A7A94 File Offset: 0x000A5C94
		private void m0012cd()
		{
			this.f000053.ReadUInt32();
			c000281 c = new c000281();
			c.m00081c(this.f000053);
			this.m00085d(c);
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x000A7AC8 File Offset: 0x000A5CC8
		private void m00055a()
		{
			uint p = (uint)this.f000053.ReadUInt16();
			base.p0000fc.m00055a(p);
		}

		// Token: 0x06001F19 RID: 7961 RVA: 0x000A7AF0 File Offset: 0x000A5CF0
		private void m00085e()
		{
			uint p = (uint)this.f000053.ReadUInt16();
			this.m00085e(p);
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x000A7B10 File Offset: 0x000A5D10
		private void m0012ce()
		{
			base.p0000fc.p000116 = this.f000053.m0002c7();
		}

		// Token: 0x06001F1B RID: 7963 RVA: 0x000A7B28 File Offset: 0x000A5D28
		private void m0012cf()
		{
			base.p0000fc.p000117 = (enum000276)this.f000053.ReadUInt16();
		}

		// Token: 0x06001F1C RID: 7964 RVA: 0x000A7B40 File Offset: 0x000A5D40
		private void m0012d0()
		{
			base.p0000fc.p00011b = (enum00019c)this.f000053.ReadUInt16();
		}

		// Token: 0x06001F1D RID: 7965 RVA: 0x000A7B58 File Offset: 0x000A5D58
		private void m0012d1()
		{
			base.p0000fc.p000118 = this.f000053.m0002c7();
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x000A7B70 File Offset: 0x000A5D70
		private void m0012d2()
		{
			base.p0000fc.p000119 = (enum000278)this.f000053.ReadUInt16();
		}

		// Token: 0x06001F1F RID: 7967 RVA: 0x000A7B88 File Offset: 0x000A5D88
		private void m0012d3()
		{
			int p00011e = (int)this.f000053.ReadInt16();
			base.p0000fc.p00011e = p00011e;
		}

		// Token: 0x06001F20 RID: 7968 RVA: 0x000A7BB0 File Offset: 0x000A5DB0
		private void m0004c5()
		{
			int p = (int)this.f000053.ReadUInt16();
			string p2 = this.m00007b(p);
			if (c0001c3.m00063f(this.f000053.BaseStream.Position))
			{
				this.f000053.BaseStream.Position += 1L;
			}
			PointF p3 = this.f000053.m000546();
			this.f0000d6.m0004c5(p3, p2);
		}

		// Token: 0x06001F21 RID: 7969 RVA: 0x000A7C1C File Offset: 0x000A5E1C
		private void m0004b7()
		{
			PointF p = this.f000053.m000546();
			int p2 = (int)this.f000053.ReadUInt16();
			int num = (int)this.f000053.ReadInt16();
			if (num != 0)
			{
				this.f000053.m000549();
			}
			string p3 = this.m00007b(p2);
			this.f0000d6.m0004c5(p, p3);
		}

		// Token: 0x06001F22 RID: 7970 RVA: 0x000A7C74 File Offset: 0x000A5E74
		private string m00007b(int p0)
		{
			byte[] array = this.f000053.ReadBytes(p0);
			if (base.p0000fc.p000113.p000148 == 2 || c000286.m000861(base.p0000fc.p000113.p000147))
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (byte p in array)
				{
					stringBuilder.Append(c000286.m000864((char)p));
				}
				return stringBuilder.ToString();
			}
			int codepage = c000287.m000865(base.p0000fc.p000113.p000148, 1252);
			Encoding encoding = Encoding.GetEncoding(codepage);
			return encoding.GetString(array);
		}

		// Token: 0x06001F23 RID: 7971 RVA: 0x000A7D18 File Offset: 0x000A5F18
		private void m0004c3()
		{
			Color p = this.f000053.m0002c7();
			PointF p2 = this.f000053.m000546();
			this.f0000d6.m0004c3(p2, p);
		}

		// Token: 0x06001F24 RID: 7972 RVA: 0x000A7D4C File Offset: 0x000A5F4C
		private void m00072e()
		{
			base.p0000fe = this.f000053.m000546();
		}

		// Token: 0x06001F25 RID: 7973 RVA: 0x000A7D60 File Offset: 0x000A5F60
		private void m0004ba()
		{
			PointF pointF = this.f000053.m000546();
			this.f0000d6.m0004ba(pointF);
			base.p0000fe = pointF;
		}

		// Token: 0x06001F26 RID: 7974 RVA: 0x000A7D8C File Offset: 0x000A5F8C
		private void m0004c1()
		{
			this.f0000d6.m0004c1(this.f000053.m000549());
		}

		// Token: 0x06001F27 RID: 7975 RVA: 0x000A7DA4 File Offset: 0x000A5FA4
		private void m0004be()
		{
			this.f0000d6.m0004be(this.f000053.m00054b());
		}

		// Token: 0x06001F28 RID: 7976 RVA: 0x000A7DBC File Offset: 0x000A5FBC
		private void m0004bd()
		{
			this.f0000d6.m0004bd(this.f000053.m00054b());
		}

		// Token: 0x06001F29 RID: 7977 RVA: 0x000A7DD4 File Offset: 0x000A5FD4
		private void m0004bf()
		{
			this.f0000d6.m0004bf(this.f000053.m00054c());
		}

		// Token: 0x06001F2A RID: 7978 RVA: 0x000A7DEC File Offset: 0x000A5FEC
		private void m0004b4()
		{
			PointF p = this.f000053.m000546();
			PointF p2 = this.f000053.m000546();
			RectangleF p3 = this.f000053.m000549();
			this.f0000d6.m0004b4(p3, p, p2);
		}

		// Token: 0x06001F2B RID: 7979 RVA: 0x000A7E2C File Offset: 0x000A602C
		private void m0004b6()
		{
			this.f0000d6.m0004b6(this.f000053.m000549());
		}

		// Token: 0x06001F2C RID: 7980 RVA: 0x000A7E44 File Offset: 0x000A6044
		private void m0004bb()
		{
			PointF p = this.f000053.m000546();
			PointF p2 = this.f000053.m000546();
			RectangleF p3 = this.f000053.m000549();
			this.f0000d6.m0004bb(p3, p, p2);
		}

		// Token: 0x06001F2D RID: 7981 RVA: 0x000A7E84 File Offset: 0x000A6084
		private void m0004b5()
		{
			PointF p = this.f000053.m000546();
			PointF p2 = this.f000053.m000546();
			RectangleF p3 = this.f000053.m000549();
			this.f0000d6.m0004b5(p3, p, p2);
		}

		// Token: 0x06001F2E RID: 7982 RVA: 0x000A7EC4 File Offset: 0x000A60C4
		private void m0004c2()
		{
			SizeF p = this.f000053.m000548();
			RectangleF p2 = this.f000053.m000549();
			this.f0000d6.m0004c2(p2, p);
		}

		// Token: 0x06001F2F RID: 7983 RVA: 0x000A7EF8 File Offset: 0x000A60F8
		private void m0012d4(int p0)
		{
			this.f000053.ReadUInt16();
			this.f000053.ReadUInt16();
			this.f000053.ReadUInt16();
			this.m0012d6(p0 - 22);
		}

		// Token: 0x06001F30 RID: 7984 RVA: 0x000A7F28 File Offset: 0x000A6128
		private void m0012d5(int p0)
		{
			this.f000053.ReadUInt16();
			this.f000053.ReadUInt16();
			this.m0012d6(p0 - 20);
		}

		// Token: 0x06001F31 RID: 7985 RVA: 0x000A7F4C File Offset: 0x000A614C
		private void m0012d6(int p0)
		{
			RectangleF p = this.f000053.m00054a();
			RectangleF p2 = this.f000053.m00054a();
			if (p0 > 0)
			{
				byte[] p3 = c0001c1.m00061c(this.f000053, p0);
				this.f0000d6.m0004c4(p, p2, p3);
			}
		}

		// Token: 0x06001F32 RID: 7986 RVA: 0x000A7F90 File Offset: 0x000A6190
		private void m0012d7()
		{
			this.f000053.ReadUInt16();
			this.f000053.ReadUInt16();
			this.f000053.ReadUInt16();
			this.f000053.ReadUInt16();
			this.f000053.ReadUInt16();
			RectangleF p = this.f000053.m00054a();
			this.f0000d6.m0004b8(p);
		}

		// Token: 0x06001F33 RID: 7987 RVA: 0x000A7FF4 File Offset: 0x000A61F4
		private void m0012d8()
		{
			RectangleF rect = this.f000053.m000549();
			base.p0000fc.p000128.Intersect(rect);
			base.p0000fc.f0008b5 = base.p0000fc.p000127.Clone();
		}

		// Token: 0x06001F34 RID: 7988 RVA: 0x000A803C File Offset: 0x000A623C
		private void m0012d9()
		{
			RectangleF rect = this.f000053.m000549();
			base.p0000fc.p000128.Exclude(rect);
		}

		// Token: 0x06001F35 RID: 7989 RVA: 0x000A8068 File Offset: 0x000A6268
		private void m0012da()
		{
			Point point = this.f000053.m000547();
			base.p0000fc.p000128.Translate(point.X, point.Y);
		}

		// Token: 0x06001F36 RID: 7990 RVA: 0x000A80A0 File Offset: 0x000A62A0
		private void m0012db()
		{
			this.f000053.ReadInt16();
			this.f000053.ReadUInt16();
		}

		// Token: 0x06001F37 RID: 7991 RVA: 0x000A80BC File Offset: 0x000A62BC
		private void m00085d(i0001d7 p0)
		{
			base.p0000ff.m000063(p0);
		}

		// Token: 0x06001F38 RID: 7992 RVA: 0x000A80CC File Offset: 0x000A62CC
		private void m00085e(uint p0)
		{
			base.p0000ff.m00085f(p0);
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06001F39 RID: 7993 RVA: 0x000A80DC File Offset: 0x000A62DC
		protected c000197 p000016
		{
			get
			{
				return this.f000053;
			}
		}

		// Token: 0x04001A06 RID: 6662
		private c000197 f000053;
	}
}
