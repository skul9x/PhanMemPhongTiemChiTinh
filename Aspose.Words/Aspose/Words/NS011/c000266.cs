using System;
using System.IO;
using Aspose.Words.NS013;

namespace Aspose.Words.NS011
{
	// Token: 0x02000121 RID: 289
	internal class c000266 : c00002f
	{
		// Token: 0x06000B98 RID: 2968 RVA: 0x00030058 File Offset: 0x0002E258
		internal void m000063(c000265 p0)
		{
			base.m000063(p0.p0000a6, p0);
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x00030068 File Offset: 0x0002E268
		internal void m0007d9(int p0, int p1)
		{
			this.m000063(new c000268(p0, p1));
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x00030078 File Offset: 0x0002E278
		internal void m0007da(int p0, string p1)
		{
			this.m000063(new c000267(p0, p1));
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x00030088 File Offset: 0x0002E288
		internal void m00001a(BinaryReader p0, int p1)
		{
			for (int i = 0; i < p1; i++)
			{
				int num = (int)p0.ReadUInt16();
				int num2 = num & 16383;
				bool flag = (num & 32768) != 0;
				int num3 = p0.ReadInt32();
				c000265 c;
				if (flag)
				{
					int num4 = num2 & -64;
					int num5 = num4;
					if (num5 <= 1408)
					{
						if (num5 != 448 && num5 != 1344 && num5 != 1408)
						{
							goto IL_8D;
						}
					}
					else if (num5 != 1472 && num5 != 1536 && num5 != 1600)
					{
						goto IL_8D;
					}
					int p2 = num3;
					c = c000266.m0007db(num2, p2);
					goto IL_A7;
					IL_8D:
					int p3 = num3;
					c = c000266.m0007dc(num2, p3);
				}
				else
				{
					c = new c000268(num2, num3);
				}
				IL_A7:
				if (c != null)
				{
					this.m000063(c);
				}
			}
			for (int j = 0; j < base.p000006; j++)
			{
				c000265 c2 = (c000265)base.m00006b(j);
				if (c2.p0001c8)
				{
					((c000269)c2).m0006c4(p0);
				}
			}
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x00030190 File Offset: 0x0002E390
		private static c000265 m0007db(int p0, int p1)
		{
			int num = p0 & -64;
			int num2 = p0 + (num - 448);
			int num3 = num2;
			if (num3 == 454)
			{
				return new c000267(p0, p1);
			}
			if (num3 != 463)
			{
				return new c00023d(p0, p1);
			}
			return new c00026a(p0, p1);
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x000301D8 File Offset: 0x0002E3D8
		private static c000265 m0007dc(int p0, int p1)
		{
			if (p0 <= 391)
			{
				if (p0 <= 261)
				{
					if (p0 != 192 && p0 != 197 && p0 != 261)
					{
						goto IL_123;
					}
					goto IL_113;
				}
				else if (p0 <= 326)
				{
					if (p0 == 272)
					{
						goto IL_113;
					}
					switch (p0)
					{
					case 325:
					case 326:
						break;
					default:
						goto IL_123;
					}
				}
				else
				{
					switch (p0)
					{
					case 337:
					case 338:
					case 341:
					case 342:
					case 343:
						break;
					case 339:
					case 340:
						goto IL_123;
					default:
						if (p0 != 391)
						{
							goto IL_123;
						}
						goto IL_113;
					}
				}
			}
			else if (p0 <= 910)
			{
				if (p0 != 407)
				{
					switch (p0)
					{
					case 896:
					case 897:
						goto IL_113;
					case 898:
						return new c00023c(p0, p1);
					case 899:
						break;
					default:
						switch (p0)
						{
						case 909:
						case 910:
							goto IL_113;
						default:
							goto IL_123;
						}
						break;
					}
				}
			}
			else if (p0 <= 922)
			{
				if (p0 != 919 && p0 != 922)
				{
					goto IL_123;
				}
				goto IL_113;
			}
			else if (p0 != 1284 && p0 != 1288)
			{
				goto IL_123;
			}
			return new c00026a(p0, p1);
			IL_113:
			return new c000267(p0, p1);
			IL_123:
			return new c00023d(p0, p1);
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x00030310 File Offset: 0x0002E510
		internal int m000006(BinaryWriter p0)
		{
			int num = (int)p0.BaseStream.Position;
			for (int i = 0; i < base.p000006; i++)
			{
				c000265 c = (c000265)base.m00006b(i);
				int num2 = c.p0000a6;
				if (c000266.m0007dd(c.p0000a6))
				{
					num2 |= 16384;
				}
				if (c.p0001c8)
				{
					num2 |= 32768;
				}
				p0.Write((short)num2);
				if (c.p0001c8)
				{
					p0.Write(((c000269)c).p0001ca);
				}
				else
				{
					p0.Write(c.p0001c9);
				}
			}
			for (int j = 0; j < base.p000006; j++)
			{
				c000265 c2 = (c000265)base.m00006b(j);
				if (c2.p0001c8)
				{
					((c000269)c2).m00075d(p0);
				}
			}
			return (int)p0.BaseStream.Position - num;
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x000303F0 File Offset: 0x0002E5F0
		private static bool m0007dd(int p0)
		{
			switch (p0)
			{
			case 260:
			case 261:
				break;
			default:
				switch (p0)
				{
				case 390:
				case 391:
					break;
				default:
					switch (p0)
					{
					case 453:
					case 454:
						break;
					default:
						return false;
					}
					break;
				}
				break;
			}
			return true;
		}
	}
}
