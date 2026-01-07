using System;
using System.Diagnostics;

namespace Aspose.Words.NS012
{
	// Token: 0x0200015A RID: 346
	internal class c0001f9 : i00026f
	{
		// Token: 0x06000CEA RID: 3306 RVA: 0x0003541C File Offset: 0x0003361C
		internal c0001f9(enum0001fa type)
		{
			this.f000041 = type;
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x00035438 File Offset: 0x00033638
		internal c0001f9(enum0001fa type, string author, DateTime dateTime) : this(type)
		{
			this.f0005be = author;
			this.f001dec = dateTime;
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x00035450 File Offset: 0x00033650
		internal enum0001fa p00000a
		{
			get
			{
				return this.f000041;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000CED RID: 3309 RVA: 0x00035458 File Offset: 0x00033658
		// (set) Token: 0x06000CEE RID: 3310 RVA: 0x00035460 File Offset: 0x00033660
		internal string p0000a8
		{
			get
			{
				return this.f0005be;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.f0005be = value;
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000CEF RID: 3311 RVA: 0x00035478 File Offset: 0x00033678
		// (set) Token: 0x06000CF0 RID: 3312 RVA: 0x00035480 File Offset: 0x00033680
		internal DateTime p0003a1
		{
			get
			{
				return this.f001dec;
			}
			set
			{
				this.f001dec = value;
			}
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x0003548C File Offset: 0x0003368C
		bool i00026f.m000813()
		{
			return false;
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00035490 File Offset: 0x00033690
		i00026f i00026f.m0000f3()
		{
			return (c0001f9)base.MemberwiseClone();
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x000354A0 File Offset: 0x000336A0
		[Conditional("ASPOSE_EDITOR")]
		private void m0006f5(bool p0, params object[] p1)
		{
		}

		// Token: 0x04000AF7 RID: 2807
		private readonly enum0001fa f000041;

		// Token: 0x04000AF8 RID: 2808
		private string f0005be = "";

		// Token: 0x04000AF9 RID: 2809
		private DateTime f001dec;
	}
}
