using System;
using System.IO;
using System.Text;

namespace Aspose.Words.NS041
{
	// Token: 0x020003A5 RID: 933
	internal class c0001e8
	{
		// Token: 0x0600211A RID: 8474 RVA: 0x000AF5AC File Offset: 0x000AD7AC
		internal static c0001eb m00001a(Stream p0, int p1, uint p2, int p3)
		{
			MemoryStream memoryStream = new MemoryStream();
			byte[] array = new byte[512];
			p0.Position = 76L;
			int count = Math.Min(p1, 109) * 4;
			p0.Read(array, 0, count);
			memoryStream.Write(array, 0, count);
			uint p4 = p2;
			for (int i = 0; i < p3; i++)
			{
				p0.Position = c0001ec.m0006b5(p4, true);
				p0.Read(array, 0, 512);
				int num = 508;
				memoryStream.Write(array, 0, num);
				p4 = (uint)((int)array[num] | (int)array[num + 1] << 8 | (int)array[num + 2] << 16 | (int)array[num + 3] << 24);
			}
			return new c0001eb(memoryStream);
		}

		// Token: 0x0600211B RID: 8475 RVA: 0x000AF658 File Offset: 0x000AD858
		internal static void m000006(Stream p0, uint p1, int p2, out uint p3, out int p4)
		{
			uint num = p1;
			BinaryWriter binaryWriter = new BinaryWriter(p0, Encoding.Unicode);
			long position = p0.Position;
			p0.Position = 76L;
			int num2 = Math.Min(p2, 109);
			for (int i = 0; i < num2; i++)
			{
				binaryWriter.Write(num);
				num += 1U;
			}
			c0001ec.m0006b7(binaryWriter);
			p0.Position = position;
			int j = p2 - num2;
			if (j > 0)
			{
				p3 = c0001ec.m0006b6(p0.Position, true);
				p4 = 0;
				while (j > 0)
				{
					int num3 = Math.Min(j, 127);
					for (int k = 0; k < num3; k++)
					{
						binaryWriter.Write(num);
						num += 1U;
					}
					c0001ec.m0006b7(binaryWriter);
					j -= num3;
					p4++;
					p0.Position -= 4L;
					if (j > 0)
					{
						uint value = c0001ec.m0006b6(p0.Position, true) + 1U;
						binaryWriter.Write(value);
					}
					else
					{
						binaryWriter.Write(4294967294U);
					}
				}
				return;
			}
			p3 = 4294967294U;
			p4 = 0;
		}
	}
}
