using System;
using System.IO;
using System.Text;
using Aspose.Words.NS013;

namespace Aspose.Words.NS041
{
	// Token: 0x020003A4 RID: 932
	internal class c0001e7 : c0001eb
	{
		// Token: 0x06002115 RID: 8469 RVA: 0x000AF31C File Offset: 0x000AD51C
		internal c0001e7(Stream stream, c0001e1 header)
		{
			this.f000560 = stream;
			this.f00003e = header;
		}

		// Token: 0x06002116 RID: 8470 RVA: 0x000AF334 File Offset: 0x000AD534
		internal void m00001a()
		{
			c0001eb c0001eb = c0001e8.m00001a(this.f000560, this.f00003e.f000a5b, this.f00003e.f000a60, this.f00003e.f000a61);
			byte[] buffer = new byte[512];
			BinaryReader binaryReader = new BinaryReader(new MemoryStream(buffer), Encoding.Unicode);
			uint num = 0U;
			while ((ulong)num < (ulong)((long)this.f00003e.f000a5b))
			{
				this.f000560.Position = c0001ec.m0006b5(c0001eb.get_p000013(num), true);
				this.f000560.Read(buffer, 0, 512);
				binaryReader.BaseStream.Position = 0L;
				for (int i = 0; i < 128; i++)
				{
					this.Add(binaryReader.ReadUInt32());
				}
				num += 1U;
			}
		}

		// Token: 0x06002117 RID: 8471 RVA: 0x000AF400 File Offset: 0x000AD600
		internal void m0009d4()
		{
			using (StreamWriter streamWriter = new StreamWriter(string.Intern("D:\\x.log")))
			{
				for (int i = 0; i < this.Count; i++)
				{
					streamWriter.WriteLine(string.Format("{0} {1} 0x{2:X8}", i, this[i], this[i]));
				}
			}
		}

		// Token: 0x06002118 RID: 8472 RVA: 0x000AF470 File Offset: 0x000AD670
		internal void m000006()
		{
			MemoryStream memoryStream = base.m0006ad();
			BinaryWriter binaryWriter = new BinaryWriter(this.f000560, Encoding.Unicode);
			uint p = c0001ec.m0006b6(this.f000560.Position, true);
			int count = base.Count;
			int num = c0001c3.m000640((long)count, 128);
			num = c0001c3.m000640((long)(count + num), 128);
			this.f000560.Write(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
			for (int i = 0; i < num; i++)
			{
				binaryWriter.Write(4294967293U);
			}
			int num2 = c0001c3.m000640((long)(count + num), 128);
			if (num2 > 109)
			{
				int num3 = c0001c3.m000640((long)(num2 - 109), 127);
				for (int j = 0; j < num3; j++)
				{
					binaryWriter.Write(4294967293U);
				}
				for (int k = 0; k < num3; k++)
				{
					binaryWriter.Write(4294967292U);
				}
				num2 = c0001c3.m000640((long)(count + num + num3), 128);
			}
			this.f00003e.f000a5b = num2;
			c0001ec.m0006b7(binaryWriter);
			c0001e8.m000006(this.f000560, p, num2, out this.f00003e.f000a60, out this.f00003e.f000a61);
		}

		// Token: 0x04001CE7 RID: 7399
		private Stream f000560;

		// Token: 0x04001CE8 RID: 7400
		private c0001e1 f00003e;
	}
}
