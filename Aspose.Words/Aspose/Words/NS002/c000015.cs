using System;
using System.IO;

namespace Aspose.Words.NS002
{
	// Token: 0x02000087 RID: 135
	internal class c000015
	{
		// Token: 0x060006F8 RID: 1784 RVA: 0x000112C4 File Offset: 0x0000F4C4
		internal c000015(int id, string uri, string tag)
		{
			this.f000012 = id;
			this.f000033 = uri;
			this.f000034 = tag;
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00011304 File Offset: 0x0000F504
		internal c000015(BinaryReader reader)
		{
			reader.ReadInt32();
			this.f000012 = (reader.ReadInt32() & 65535);
			this.f000033 = c000014.m00001a(reader);
			this.f000034 = c000014.m00001a(reader);
			this.f000035 = c000014.m00001a(reader);
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00011378 File Offset: 0x0000F578
		internal void m000006(BinaryWriter p0)
		{
			int value = 4 + c000014.m000031(this.f000033) + c000014.m000031(this.f000034) + c000014.m000031(this.f000035);
			p0.Write(value);
			p0.Write(this.f000012);
			c000014.m000006(p0, this.f000033);
			c000014.m000006(p0, this.f000034);
			c000014.m000006(p0, this.f000035);
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x000113E4 File Offset: 0x0000F5E4
		public override string ToString()
		{
			return string.Format(string.Intern("Id:{0}, Uri:{1}, Tag:{2}, DownloadUri:{3}"), new object[]
			{
				this.f000012,
				this.f000033,
				this.f000034,
				this.f000035
			});
		}

		// Token: 0x04000426 RID: 1062
		internal int f000012;

		// Token: 0x04000427 RID: 1063
		internal string f000033 = "";

		// Token: 0x04000428 RID: 1064
		internal string f000034 = "";

		// Token: 0x04000429 RID: 1065
		internal string f000035 = "";
	}
}
