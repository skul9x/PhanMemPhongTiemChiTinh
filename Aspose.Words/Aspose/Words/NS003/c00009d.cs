using System;
using System.IO;
using Aspose.Words.Fields;
using Aspose.Words.NS013;

namespace Aspose.Words.NS003
{
	// Token: 0x020000A9 RID: 169
	internal class c00009d : i0001ad
	{
		// Token: 0x06000800 RID: 2048 RVA: 0x00019B4C File Offset: 0x00017D4C
		internal c00009d(byte ch, byte flt)
		{
			this.f001e47 = ch;
			this.f001e48 = flt;
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00019B64 File Offset: 0x00017D64
		internal c00009d(BinaryReader reader)
		{
			this.f001e47 = reader.ReadByte();
			this.f001e48 = reader.ReadByte();
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00019B84 File Offset: 0x00017D84
		void i0001ad.m000006(BinaryWriter p0)
		{
			p0.Write(this.f001e47);
			p0.Write(this.f001e48);
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x00019BA0 File Offset: 0x00017DA0
		// (set) Token: 0x06000804 RID: 2052 RVA: 0x00019BA8 File Offset: 0x00017DA8
		internal byte p000570
		{
			get
			{
				return this.f001e48;
			}
			set
			{
				this.f001e48 = value;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x00019BB4 File Offset: 0x00017DB4
		internal FieldType p00000a
		{
			get
			{
				return (FieldType)this.f001e48;
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x00019BBC File Offset: 0x00017DBC
		// (set) Token: 0x06000807 RID: 2055 RVA: 0x00019BD0 File Offset: 0x00017DD0
		internal bool p000571
		{
			get
			{
				return (this.f001e48 & 128) != 0;
			}
			set
			{
				this.f001e48 = (byte)c0001c3.m000178((int)this.f001e48, 128, value);
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x00019BEC File Offset: 0x00017DEC
		// (set) Token: 0x06000809 RID: 2057 RVA: 0x00019C00 File Offset: 0x00017E00
		internal bool p000572
		{
			get
			{
				return (this.f001e48 & 64) != 0;
			}
			set
			{
				this.f001e48 = (byte)c0001c3.m000178((int)this.f001e48, 64, value);
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x00019C18 File Offset: 0x00017E18
		// (set) Token: 0x0600080B RID: 2059 RVA: 0x00019C2C File Offset: 0x00017E2C
		internal bool p000573
		{
			get
			{
				return (this.f001e48 & 32) != 0;
			}
			set
			{
				this.f001e48 = (byte)c0001c3.m000178((int)this.f001e48, 32, value);
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x00019C44 File Offset: 0x00017E44
		// (set) Token: 0x0600080D RID: 2061 RVA: 0x00019C58 File Offset: 0x00017E58
		internal bool p0002da
		{
			get
			{
				return (this.f001e48 & 16) != 0;
			}
			set
			{
				this.f001e48 = (byte)c0001c3.m000178((int)this.f001e48, 16, value);
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x00019C70 File Offset: 0x00017E70
		// (set) Token: 0x0600080F RID: 2063 RVA: 0x00019C80 File Offset: 0x00017E80
		internal bool p000574
		{
			get
			{
				return (this.f001e48 & 8) != 0;
			}
			set
			{
				this.f001e48 = (byte)c0001c3.m000178((int)this.f001e48, 8, value);
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x00019C98 File Offset: 0x00017E98
		// (set) Token: 0x06000811 RID: 2065 RVA: 0x00019CA8 File Offset: 0x00017EA8
		internal bool p000575
		{
			get
			{
				return (this.f001e48 & 4) != 0;
			}
			set
			{
				this.f001e48 = (byte)c0001c3.m000178((int)this.f001e48, 4, value);
			}
		}

		// Token: 0x04000487 RID: 1159
		internal const int f0000d5 = 2;

		// Token: 0x04000488 RID: 1160
		private byte f001e47;

		// Token: 0x04000489 RID: 1161
		private byte f001e48;
	}
}
