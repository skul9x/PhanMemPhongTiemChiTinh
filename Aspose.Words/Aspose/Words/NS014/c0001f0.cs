using System;
using System.IO;
using System.Text;
using Aspose.Words.NS013;
using Aspose.Words.NS041;

namespace Aspose.Words.NS014
{
	// Token: 0x020001DC RID: 476
	internal class c0001f0
	{
		// Token: 0x060011F6 RID: 4598 RVA: 0x00044158 File Offset: 0x00042358
		internal c0001f0(int id, c0001b9 data)
		{
			this.f0001ce = id;
			this.f0001eb = data;
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x00044170 File Offset: 0x00042370
		internal void m00024e(Stream p0, bool p1, string p2)
		{
			if (this.p000167)
			{
				this.m0006b8(p0);
				return;
			}
			if (p1)
			{
				this.m0006b9(p0, p2);
				return;
			}
			this.m0006ba(p0);
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x00044198 File Offset: 0x00042398
		private void m0006b8(Stream p0)
		{
			BinaryReader binaryReader = new BinaryReader(this.p000165, Encoding.ASCII);
			binaryReader.ReadInt32();
			int num = (int)binaryReader.ReadUInt16();
			if (num == 2)
			{
				c0001f0.m0006bb(binaryReader);
				c0001f0.m0006bb(binaryReader);
				binaryReader.ReadInt32();
				binaryReader.ReadInt32();
				c0001f0.m0006bb(binaryReader);
				int num2 = binaryReader.ReadInt32();
				byte[] array = new byte[num2];
				binaryReader.Read(array, 0, array.Length);
				p0.Write(array, 0, array.Length);
				return;
			}
			this.p000165.Position = 4L;
			c0001c3.m000646(this.p000165, p0);
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x0004422C File Offset: 0x0004242C
		private void m0006b9(Stream p0, string p1)
		{
			MemoryStream memoryStream = null;
			if (p1.StartsWith("Outlook.FileAttach"))
			{
				memoryStream = (this.f0001eb["AttachContents"] as MemoryStream);
			}
			else if (p1.StartsWith("AcroExch.Document"))
			{
				memoryStream = (this.f0001eb["CONTENTS"] as MemoryStream);
			}
			if (memoryStream != null)
			{
				memoryStream.Position = 0L;
				c0001c3.m000646(memoryStream, p0);
				return;
			}
			this.m0006ba(p0);
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x000442A0 File Offset: 0x000424A0
		private void m0006ba(Stream p0)
		{
			c0001f5 c0001f = new c0001f5(this.f0001eb);
			c0001f.m00024e(p0);
		}

		// Token: 0x060011FB RID: 4603 RVA: 0x000442C0 File Offset: 0x000424C0
		private static string m0006bb(BinaryReader p0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (;;)
			{
				char c = p0.ReadChar();
				if (c == '\0')
				{
					break;
				}
				stringBuilder.Append(c);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x060011FC RID: 4604 RVA: 0x000442F0 File Offset: 0x000424F0
		internal MemoryStream p000163
		{
			get
			{
				return (MemoryStream)this.f0001eb["\u0003META"];
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x060011FD RID: 4605 RVA: 0x00044308 File Offset: 0x00042508
		internal MemoryStream p000164
		{
			get
			{
				return (MemoryStream)this.f0001eb["\u0003PIC"];
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x060011FE RID: 4606 RVA: 0x00044320 File Offset: 0x00042520
		internal MemoryStream p000165
		{
			get
			{
				return (MemoryStream)this.f0001eb["\u0001Ole10Native"];
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x060011FF RID: 4607 RVA: 0x00044338 File Offset: 0x00042538
		internal MemoryStream p000166
		{
			get
			{
				return (MemoryStream)this.f0001eb["\u0001CompObj"];
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06001200 RID: 4608 RVA: 0x00044350 File Offset: 0x00042550
		internal bool p000167
		{
			get
			{
				return this.p000165 != null;
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06001201 RID: 4609 RVA: 0x00044360 File Offset: 0x00042560
		internal int p0000a6
		{
			get
			{
				return this.f0001ce;
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06001202 RID: 4610 RVA: 0x00044368 File Offset: 0x00042568
		internal string p000168
		{
			get
			{
				return this.f0001ce.ToString("_0");
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06001203 RID: 4611 RVA: 0x00044388 File Offset: 0x00042588
		// (set) Token: 0x06001204 RID: 4612 RVA: 0x00044390 File Offset: 0x00042590
		internal c0001b9 p00005d
		{
			get
			{
				return this.f0001eb;
			}
			set
			{
				this.f0001eb = value;
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06001205 RID: 4613 RVA: 0x0004439C File Offset: 0x0004259C
		internal bool p000169
		{
			get
			{
				MemoryStream memoryStream = (MemoryStream)this.f0001eb["\u0003ObjInfo"];
				if (memoryStream != null)
				{
					memoryStream.Position = 0L;
					int num = memoryStream.ReadByte();
					memoryStream.Position = 0L;
					return (num & 64) != 0;
				}
				return false;
			}
		}

		// Token: 0x04000F9E RID: 3998
		private readonly int f0001ce;

		// Token: 0x04000F9F RID: 3999
		private c0001b9 f0001eb;
	}
}
