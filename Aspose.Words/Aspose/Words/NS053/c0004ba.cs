using System;
using System.IO;
using System.Text;

namespace Aspose.Words.NS053
{
	// Token: 0x02000443 RID: 1091
	internal class c0004ba
	{
		// Token: 0x06002742 RID: 10050 RVA: 0x000DADA8 File Offset: 0x000D8FA8
		public c0004ba()
		{
		}

		// Token: 0x06002743 RID: 10051 RVA: 0x000DADC8 File Offset: 0x000D8FC8
		public c0004ba(Stream stream)
		{
			stream.Position = 0L;
			BinaryReader binaryReader = new BinaryReader(stream, Encoding.Unicode);
			binaryReader.ReadUInt16();
			ushort num = binaryReader.ReadUInt16();
			if (num != 0)
			{
				throw new NotSupportedException(string.Intern("Cannot read property set in this format."));
			}
			binaryReader.ReadUInt32();
			this.f000916 = new Guid(binaryReader.ReadBytes(16));
			int num2 = binaryReader.ReadInt32();
			Guid[] array = new Guid[num2];
			int[] array2 = new int[num2];
			for (int i = 0; i < num2; i++)
			{
				array[i] = new Guid(binaryReader.ReadBytes(16));
				array2[i] = binaryReader.ReadInt32();
			}
			for (int j = 0; j < num2; j++)
			{
				binaryReader.BaseStream.Position = (long)array2[j];
				this.f0016f7.Add(new c0004bd(array[j], binaryReader));
			}
		}

		// Token: 0x06002744 RID: 10052 RVA: 0x000DAED0 File Offset: 0x000D90D0
		public void m00024e(Stream p0)
		{
			BinaryWriter binaryWriter = new BinaryWriter(p0, Encoding.Unicode);
			binaryWriter.Write(65534);
			binaryWriter.Write(0);
			binaryWriter.Write(131333U);
			binaryWriter.Write(this.f000916.ToByteArray());
			binaryWriter.Write(this.f0016f7.Count);
			int num = (int)p0.Position + 20 * this.f0016f7.Count;
			MemoryStream memoryStream = new MemoryStream();
			for (int i = 0; i < this.f0016f7.Count; i++)
			{
				binaryWriter.Write(this.f0016f7.get_p000013(i).p000354.ToByteArray());
				int value = num + (int)memoryStream.Length;
				binaryWriter.Write(value);
				byte[] array = this.f0016f7.get_p000013(i).m000c7e();
				memoryStream.Write(array, 0, array.Length);
			}
			p0.Write(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06002745 RID: 10053 RVA: 0x000DAFC4 File Offset: 0x000D91C4
		public c0004bb p000353
		{
			get
			{
				return this.f0016f7;
			}
		}

		// Token: 0x04002057 RID: 8279
		private const int f0016f6 = 20;

		// Token: 0x04002058 RID: 8280
		private Guid f000916 = Guid.Empty;

		// Token: 0x04002059 RID: 8281
		private c0004bb f0016f7 = new c0004bb();
	}
}
