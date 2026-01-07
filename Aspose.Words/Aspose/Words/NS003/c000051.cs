using System;
using System.Collections.Specialized;
using System.IO;

namespace Aspose.Words.NS003
{
	// Token: 0x02000094 RID: 148
	internal class c000051
	{
		// Token: 0x06000751 RID: 1873 RVA: 0x000132F8 File Offset: 0x000114F8
		internal c000051(c0000b1 fib, BinaryReader reader)
		{
			reader.BaseStream.Position = (long)fib.f00040d;
			this.f000011 = new StringCollection();
			c00001c.m00001a(reader, fib.f00040e, this.f000011);
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00013330 File Offset: 0x00011530
		internal c000051()
		{
			this.f000011 = new StringCollection();
			this.f000011.Add("Unknown");
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00013354 File Offset: 0x00011554
		internal int m000006(BinaryWriter p0)
		{
			return c00001c.m000006(p0, this.f000011);
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00013364 File Offset: 0x00011564
		internal string m00009f(int p0)
		{
			if (p0 < 0 || p0 >= this.f000011.Count)
			{
				return "Unknown";
			}
			return this.f000011[p0];
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x0001338C File Offset: 0x0001158C
		internal int m0000a0(string p0)
		{
			int num = this.f000011.IndexOf(p0);
			if (num < 0)
			{
				num = this.m0000a1(p0);
			}
			return num;
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x000133B4 File Offset: 0x000115B4
		internal int m0000a1(string p0)
		{
			return this.f000011.Add(p0);
		}

		// Token: 0x04000449 RID: 1097
		private const string f0000bf = "Unknown";

		// Token: 0x0400044A RID: 1098
		private readonly StringCollection f000011;
	}
}
