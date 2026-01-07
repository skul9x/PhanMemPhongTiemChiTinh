using System;

namespace Aspose.Words.NS039
{
	// Token: 0x02000369 RID: 873
	internal class c00018f : i0001d7
	{
		// Token: 0x06001F5F RID: 8031 RVA: 0x000A85C0 File Offset: 0x000A67C0
		internal c00018f()
		{
		}

		// Token: 0x06001F60 RID: 8032 RVA: 0x000A85C8 File Offset: 0x000A67C8
		internal void m000698(c000198 p0)
		{
			this.f000925 = p0.ReadUInt32();
			p0.ReadInt16();
			int num = (int)p0.ReadInt16();
			this.f001e60 = new c00018c[num];
			for (int i = 0; i < num; i++)
			{
				this.f001e60[i] = new c00018c();
				this.f001e60[i].p000109 = p0.ReadByte();
				this.f001e60[i].p00010a = p0.ReadByte();
				this.f001e60[i].p00010b = p0.ReadByte();
				this.f001e60[i].p00010c = (enum00018b)p0.ReadByte();
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06001F61 RID: 8033 RVA: 0x000A8660 File Offset: 0x000A6860
		// (set) Token: 0x06001F62 RID: 8034 RVA: 0x000A8668 File Offset: 0x000A6868
		public uint p000144
		{
			get
			{
				return this.f000925;
			}
			set
			{
				this.f000925 = value;
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06001F63 RID: 8035 RVA: 0x000A8674 File Offset: 0x000A6874
		enum00018a i0001d7.p000145
		{
			get
			{
				return enum00018a.f0007c8;
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06001F64 RID: 8036 RVA: 0x000A8678 File Offset: 0x000A6878
		internal c00018c[] p000581
		{
			get
			{
				return this.f001e60;
			}
		}

		// Token: 0x04001A14 RID: 6676
		private c00018c[] f001e60;

		// Token: 0x04001A15 RID: 6677
		private uint f000925;
	}
}
