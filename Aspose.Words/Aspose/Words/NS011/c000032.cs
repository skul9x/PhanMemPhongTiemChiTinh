using System;
using System.IO;

namespace Aspose.Words.NS011
{
	// Token: 0x020000F9 RID: 249
	internal class c000032
	{
		// Token: 0x06000A51 RID: 2641 RVA: 0x00028B8C File Offset: 0x00026D8C
		internal static c000039 m000074(BinaryReader p0)
		{
			c00003b c00003b = new c00003b(p0);
			Stream baseStream = p0.BaseStream;
			if (c00003b.p00001b < 0 || baseStream.Position + (long)c00003b.p00001b > baseStream.Length)
			{
				return null;
			}
			c000039 c = c000032.m000075(c00003b);
			c.m00001a(c00003b, p0);
			return c;
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x00028BD8 File Offset: 0x00026DD8
		internal static c000039 m000075(c00003b p0)
		{
			enum00003a p00000a = p0.p00000a;
			switch (p00000a)
			{
			case enum00003a.f000063:
				return new c000038();
			case enum00003a.f000064:
				return new c000241();
			case enum00003a.f000065:
				return new c000257();
			case enum00003a.f000066:
				return new c00025a();
			case enum00003a.f000067:
				return new c000260();
			case enum00003a.f000068:
				return new c000261();
			case enum00003a.f000069:
				return new c000031();
			case enum00003a.f00006a:
				return new c000244();
			case enum00003a.f00006b:
				return new c000259();
			case enum00003a.f00006c:
				return new c00025f();
			case enum00003a.f00006d:
				return new c00025b();
			case enum00003a.f00006e:
				break;
			case (enum00003a)61452:
			case (enum00003a)61454:
			case enum00003a.f000074:
			case enum00003a.f000076:
			case (enum00003a)61462:
			case enum00003a.f000078:
			case (enum00003a)61465:
			case (enum00003a)61472:
			case (enum00003a)61473:
			case (enum00003a)61474:
			case (enum00003a)61475:
			case (enum00003a)61476:
			case (enum00003a)61477:
			case (enum00003a)61478:
			case (enum00003a)61479:
			case (enum00003a)61480:
			case (enum00003a)61481:
				goto IL_18A;
			case enum00003a.f00006f:
				return new c000247();
			case enum00003a.f000070:
				return new c00024b();
			case enum00003a.f000071:
				return new c000248();
			case enum00003a.f000072:
				return new c00024a();
			case enum00003a.f000073:
				return new c000263();
			case enum00003a.f000075:
				return new c00024f();
			case enum00003a.f000077:
				return new c000251();
			case enum00003a.f000079:
			case enum00003a.f00007a:
			case enum00003a.f00007b:
				return new c00024e();
			case enum00003a.f00007c:
			case enum00003a.f00007d:
			case enum00003a.f00007e:
			case enum00003a.f00007f:
				return new c000255();
			default:
				switch (p00000a)
				{
				case enum00003a.f000080:
					return new c000250();
				case (enum00003a)61721:
				case (enum00003a)61723:
				case (enum00003a)61724:
					goto IL_18A;
				case enum00003a.f000081:
					return new c000250();
				case enum00003a.f000083:
					return new c000250();
				case enum00003a.f000082:
					return new c00024c();
				default:
					if (p00000a != enum00003a.f000084)
					{
						goto IL_18A;
					}
					break;
				}
				break;
			}
			return new c000264();
			IL_18A:
			return new c000250();
		}
	}
}
