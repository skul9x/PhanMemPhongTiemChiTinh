using System;
using System.IO;

namespace Aspose.Words.NS041
{
	// Token: 0x020003A1 RID: 929
	internal class c0001e1
	{
		// Token: 0x06002105 RID: 8453 RVA: 0x000AED0C File Offset: 0x000ACF0C
		internal c0001e1()
		{
			this.f000a56 = 33;
			this.f000a57 = 3;
			this.f000a58 = 9;
			this.f000a59 = 6;
			this.f000a5d = 4096U;
		}

		// Token: 0x06002106 RID: 8454 RVA: 0x000AED40 File Offset: 0x000ACF40
		internal c0001e1(BinaryReader reader)
		{
			ulong num = reader.ReadUInt64();
			if (num != 16220472316735377360UL)
			{
				throw new InvalidOperationException(string.Intern("This is not a structured storage file."));
			}
			reader.ReadBytes(16);
			this.f000a56 = reader.ReadUInt16();
			this.f000a57 = reader.ReadUInt16();
			if (this.f000a57 > 3)
			{
				throw new NotSupportedException(string.Intern("This structured storage version is not supported."));
			}
			reader.ReadUInt16();
			this.f000a58 = reader.ReadUInt16();
			this.f000a59 = reader.ReadUInt16();
			reader.ReadUInt16();
			reader.ReadUInt32();
			this.f000a5a = reader.ReadInt32();
			this.f000a5b = reader.ReadInt32();
			this.f000a5c = reader.ReadUInt32();
			reader.ReadUInt32();
			this.f000a5d = reader.ReadUInt32();
			this.f000a5e = reader.ReadUInt32();
			this.f000a5f = reader.ReadInt32();
			this.f000a60 = reader.ReadUInt32();
			this.f000a61 = reader.ReadInt32();
		}

		// Token: 0x06002107 RID: 8455 RVA: 0x000AEE48 File Offset: 0x000AD048
		internal void m000006(BinaryWriter p0)
		{
			p0.Write(16220472316735377360UL);
			p0.Write(new byte[16]);
			p0.Write(this.f000a56);
			p0.Write(this.f000a57);
			p0.Write(65534);
			p0.Write(this.f000a58);
			p0.Write(this.f000a59);
			p0.Write(0);
			p0.Write(0);
			p0.Write(this.f000a5a);
			p0.Write(this.f000a5b);
			p0.Write(this.f000a5c);
			p0.Write(0);
			p0.Write(this.f000a5d);
			p0.Write(this.f000a5e);
			p0.Write(this.f000a5f);
			p0.Write(this.f000a60);
			p0.Write(this.f000a61);
		}

		// Token: 0x06002108 RID: 8456 RVA: 0x000AEF24 File Offset: 0x000AD124
		internal bool m0006aa(long p0)
		{
			return p0 >= (long)((ulong)this.f000a5d);
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06002109 RID: 8457 RVA: 0x000AEF34 File Offset: 0x000AD134
		internal int p00014f
		{
			get
			{
				return this.f000a5f * 512;
			}
		}

		// Token: 0x04001CC5 RID: 7365
		internal const int f000a51 = 109;

		// Token: 0x04001CC6 RID: 7366
		internal const int f000a52 = 76;

		// Token: 0x04001CC7 RID: 7367
		private const int f000a53 = 3;

		// Token: 0x04001CC8 RID: 7368
		private const ulong f000a54 = 16220472316735377360UL;

		// Token: 0x04001CC9 RID: 7369
		private const int f000a55 = 16;

		// Token: 0x04001CCA RID: 7370
		internal ushort f000a56;

		// Token: 0x04001CCB RID: 7371
		internal ushort f000a57;

		// Token: 0x04001CCC RID: 7372
		internal ushort f000a58;

		// Token: 0x04001CCD RID: 7373
		internal ushort f000a59;

		// Token: 0x04001CCE RID: 7374
		internal int f000a5a;

		// Token: 0x04001CCF RID: 7375
		internal int f000a5b;

		// Token: 0x04001CD0 RID: 7376
		internal uint f000a5c;

		// Token: 0x04001CD1 RID: 7377
		internal uint f000a5d;

		// Token: 0x04001CD2 RID: 7378
		internal uint f000a5e;

		// Token: 0x04001CD3 RID: 7379
		internal int f000a5f;

		// Token: 0x04001CD4 RID: 7380
		internal uint f000a60;

		// Token: 0x04001CD5 RID: 7381
		internal int f000a61;
	}
}
