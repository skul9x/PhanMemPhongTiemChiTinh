using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;

namespace Aspose.Words.NS041
{
	// Token: 0x020003A6 RID: 934
	[DefaultMember("Item")]
	internal class c0001eb : ArrayList
	{
		// Token: 0x0600211C RID: 8476 RVA: 0x000AF758 File Offset: 0x000AD958
		internal c0001eb()
		{
		}

		// Token: 0x0600211D RID: 8477 RVA: 0x000AF760 File Offset: 0x000AD960
		internal c0001eb(Stream stream)
		{
			stream.Position = 0L;
			this.m00001a(stream, (int)stream.Length / 4);
		}

		// Token: 0x0600211E RID: 8478 RVA: 0x000AF780 File Offset: 0x000AD980
		internal void m00001a(Stream p0, int p1)
		{
			BinaryReader binaryReader = new BinaryReader(p0, Encoding.Unicode);
			for (int i = 0; i < p1; i++)
			{
				this.Add(binaryReader.ReadUInt32());
			}
		}

		// Token: 0x0600211F RID: 8479 RVA: 0x000AF7B8 File Offset: 0x000AD9B8
		internal MemoryStream m0006ad()
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Encoding.Unicode);
			uint num = 0U;
			while ((ulong)num < (ulong)((long)this.Count))
			{
				binaryWriter.Write(this.get_p000013(num));
				num += 1U;
			}
			return memoryStream;
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06002120 RID: 8480 RVA: 0x000AF7F8 File Offset: 0x000AD9F8
		// (set) Token: 0x06002121 RID: 8481 RVA: 0x000AF808 File Offset: 0x000ADA08
		internal uint p000013
		{
			get
			{
				return (uint)base[(int)p0];
			}
			set
			{
				base[(int)p0] = value;
			}
		}
	}
}
