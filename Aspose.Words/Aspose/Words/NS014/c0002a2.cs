using System;

namespace Aspose.Words.NS014
{
	// Token: 0x020001DE RID: 478
	internal struct c0002a2
	{
		// Token: 0x06001209 RID: 4617 RVA: 0x000444A0 File Offset: 0x000426A0
		internal c0002a2(enum000186 pathType, int segmentCount)
		{
			this.f000cda = pathType;
			this.f000cdb = segmentCount;
		}

		// Token: 0x0600120A RID: 4618 RVA: 0x000444B0 File Offset: 0x000426B0
		public override string ToString()
		{
			return string.Format(string.Intern("PathType: {0}, Count: {1}"), this.f000cda, this.f000cdb);
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x000444DC File Offset: 0x000426DC
		internal int m00089c()
		{
			return this.m00089d() + this.m00089e() * this.f000cdb;
		}

		// Token: 0x0600120C RID: 4620 RVA: 0x000444F4 File Offset: 0x000426F4
		internal int m00089d()
		{
			enum000186 @enum = this.f000cda;
			if (@enum == enum000186.f000792)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x0600120D RID: 4621 RVA: 0x00044510 File Offset: 0x00042710
		internal int m00089e()
		{
			enum000186 @enum = this.f000cda;
			switch (@enum)
			{
			case enum000186.f000790:
				return 1;
			case enum000186.f000791:
				return 3;
			case enum000186.f000792:
			case enum000186.f000793:
			case enum000186.f000794:
				return 0;
			default:
				switch (@enum)
				{
				case enum000186.f000797:
				case enum000186.f000798:
				case enum000186.f000799:
				case enum000186.f00079a:
				case enum000186.f00079b:
				case enum000186.f00079c:
				case enum000186.f00079d:
				case enum000186.f00079e:
				case enum000186.f00079f:
					return 1;
				case enum000186.f0007a0:
				case enum000186.f0007a1:
				case enum000186.f0007a2:
				case enum000186.f0007a3:
				case enum000186.f0007a4:
				case enum000186.f0007a5:
				case enum000186.f0007a6:
				case enum000186.f0007a7:
				case enum000186.f0007a8:
				case enum000186.f0007a9:
				case enum000186.f0007aa:
					return 0;
				case enum000186.f0007ab:
				case enum000186.f0007ac:
					return 1;
				default:
					throw new InvalidOperationException(string.Intern("Unrecognized command in geometry path."));
				}
				break;
			}
		}

		// Token: 0x04000FA0 RID: 4000
		internal enum000186 f000cda;

		// Token: 0x04000FA1 RID: 4001
		internal int f000cdb;
	}
}
