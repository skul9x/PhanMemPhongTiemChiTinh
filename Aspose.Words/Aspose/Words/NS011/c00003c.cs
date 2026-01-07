using System;

namespace Aspose.Words.NS011
{
	// Token: 0x020000FF RID: 255
	internal class c00003c
	{
		// Token: 0x06000A83 RID: 2691 RVA: 0x00029418 File Offset: 0x00027618
		private c00003c()
		{
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x00029420 File Offset: 0x00027620
		internal static int m000076(int p0)
		{
			if (p0 <= 511)
			{
				if (p0 <= 255)
				{
					switch (p0)
					{
					case 119:
						return 256;
					case 120:
						return 128;
					case 121:
						return 64;
					case 122:
						return 32;
					case 123:
						return 16;
					case 124:
						return 8;
					case 125:
						return 4;
					case 126:
						return 2;
					case 127:
						return 1;
					default:
						switch (p0)
						{
						case 187:
							return 16;
						case 188:
							return 8;
						case 189:
							return 4;
						case 190:
							return 2;
						case 191:
							return 1;
						default:
							switch (p0)
							{
							case 240:
								return 32768;
							case 241:
								return 16384;
							case 242:
								return 8192;
							case 243:
								return 4096;
							case 244:
								return 2048;
							case 245:
								return 1024;
							case 246:
								return 512;
							case 247:
								return 256;
							case 248:
								return 128;
							case 249:
								return 64;
							case 250:
								return 32;
							case 251:
								return 16;
							case 252:
								return 8;
							case 253:
								return 4;
							case 254:
								return 2;
							case 255:
								return 1;
							}
							break;
						}
						break;
					}
				}
				else if (p0 <= 383)
				{
					switch (p0)
					{
					case 313:
						return 64;
					case 314:
					case 315:
						break;
					case 316:
						return 8;
					case 317:
						return 4;
					case 318:
						return 2;
					case 319:
						return 1;
					default:
						switch (p0)
						{
						case 378:
							return 32;
						case 379:
							return 16;
						case 380:
							return 8;
						case 381:
							return 4;
						case 382:
							return 2;
						case 383:
							return 1;
						}
						break;
					}
				}
				else
				{
					switch (p0)
					{
					case 441:
						return 64;
					case 442:
						return 32;
					case 443:
						return 16;
					case 444:
						return 8;
					case 445:
						return 4;
					case 446:
						return 2;
					case 447:
						return 1;
					default:
						switch (p0)
						{
						case 503:
							return 256;
						case 504:
							return 128;
						case 505:
							return 64;
						case 506:
							return 32;
						case 507:
							return 16;
						case 508:
							return 8;
						case 509:
							return 4;
						case 510:
							return 2;
						case 511:
							return 1;
						}
						break;
					}
				}
			}
			else if (p0 <= 767)
			{
				if (p0 <= 639)
				{
					switch (p0)
					{
					case 574:
						return 2;
					case 575:
						return 1;
					default:
						if (p0 == 639)
						{
							return 1;
						}
						break;
					}
				}
				else
				{
					switch (p0)
					{
					case 700:
						return 8;
					case 701:
						return 4;
					case 702:
						return 2;
					case 703:
						return 1;
					default:
						switch (p0)
						{
						case 763:
							return 16;
						case 764:
							return 8;
						case 765:
							return 4;
						case 766:
							return 2;
						case 767:
							return 1;
						}
						break;
					}
				}
			}
			else if (p0 <= 895)
			{
				switch (p0)
				{
				case 826:
					return 32;
				case 827:
					return 16;
				case 828:
					return 8;
				case 829:
					break;
				case 830:
					return 2;
				case 831:
					return 1;
				default:
					switch (p0)
					{
					case 889:
						return 64;
					case 890:
						return 32;
					case 891:
						return 16;
					case 892:
						return 8;
					case 893:
						return 4;
					case 894:
						return 2;
					case 895:
						return 1;
					}
					break;
				}
			}
			else
			{
				switch (p0)
				{
				case 944:
					return 32768;
				case 945:
					return 16384;
				case 946:
					return 8192;
				case 947:
					return 4096;
				case 948:
					return 2048;
				case 949:
					break;
				case 950:
					return 512;
				case 951:
					return 256;
				case 952:
					return 128;
				case 953:
					return 64;
				case 954:
					return 32;
				case 955:
					return 16;
				case 956:
					return 8;
				case 957:
					return 4;
				case 958:
					return 2;
				case 959:
					return 1;
				default:
					switch (p0)
					{
					case 1340:
						return 8;
					case 1341:
						return 4;
					case 1342:
						return 2;
					case 1343:
						return 1;
					}
					break;
				}
			}
			throw new InvalidOperationException(string.Intern("Unknown shape attribute."));
		}
	}
}
