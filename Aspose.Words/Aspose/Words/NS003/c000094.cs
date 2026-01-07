using System;
using System.IO;
using Aspose.Words.NS013;
using Aspose.Words.NS058;

namespace Aspose.Words.NS003
{
	// Token: 0x020000A3 RID: 163
	internal class c000094
	{
		// Token: 0x060007E1 RID: 2017 RVA: 0x0001956C File Offset: 0x0001776C
		internal c000094()
		{
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x00019574 File Offset: 0x00017774
		internal c000094(byte[] data)
		{
			this.f0001eb = data;
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00019584 File Offset: 0x00017784
		internal c000094(BinaryReader reader, int grpprlSize)
		{
			this.f0001eb = reader.ReadBytes(grpprlSize);
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x0001959C File Offset: 0x0001779C
		internal c000094 m0000f3()
		{
			return (c000094)base.MemberwiseClone();
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x000195AC File Offset: 0x000177AC
		public override int GetHashCode()
		{
			return (int)c000524.m000da0(this.f0001eb);
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x000195BC File Offset: 0x000177BC
		internal bool Equals(c000094 rhs)
		{
			return c00026d.m0007ef(this.f0001eb, rhs.f0001eb);
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x000195D0 File Offset: 0x000177D0
		internal new string ToString()
		{
			if (this.f0001eb != null)
			{
				return string.Format(string.Intern("Grpprl, length:{0}, data:({1})"), this.f0001eb.Length, c00026d.m0007f0(this.f0001eb));
			}
			return "Empty Grpprl";
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060007E8 RID: 2024 RVA: 0x0001960C File Offset: 0x0001780C
		// (set) Token: 0x060007E9 RID: 2025 RVA: 0x00019614 File Offset: 0x00017814
		internal byte[] p00005d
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

		// Token: 0x0400047F RID: 1151
		private byte[] f0001eb;
	}
}
