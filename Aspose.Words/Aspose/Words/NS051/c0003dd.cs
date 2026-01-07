using System;
using System.Xml;

namespace Aspose.Words.NS051
{
	// Token: 0x02000433 RID: 1075
	internal class c0003dd : XmlNameTable
	{
		// Token: 0x060026EC RID: 9964 RVA: 0x000D97B0 File Offset: 0x000D79B0
		internal c0003dd()
		{
		}

		// Token: 0x060026ED RID: 9965 RVA: 0x000D97C4 File Offset: 0x000D79C4
		internal string m000bb5(string p0)
		{
			string text = this.Get(p0);
			if (text == null)
			{
				return this.Add(p0);
			}
			return text;
		}

		// Token: 0x060026EE RID: 9966 RVA: 0x000D97E8 File Offset: 0x000D79E8
		public override string Add(string array)
		{
			return this.f001528.Add(array);
		}

		// Token: 0x060026EF RID: 9967 RVA: 0x000D97F8 File Offset: 0x000D79F8
		public override string Get(string array)
		{
			return this.f001528.Get(array);
		}

		// Token: 0x060026F0 RID: 9968 RVA: 0x000D9808 File Offset: 0x000D7A08
		public override string Get(char[] array, int offset, int length)
		{
			return this.f001528.Get(array, offset, length);
		}

		// Token: 0x060026F1 RID: 9969 RVA: 0x000D9818 File Offset: 0x000D7A18
		public override string Add(char[] array, int offset, int length)
		{
			return this.f001528.Add(array, offset, length);
		}

		// Token: 0x0400202A RID: 8234
		private NameTable f001528 = new NameTable();
	}
}
