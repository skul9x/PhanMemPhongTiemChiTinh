using System;

namespace Aspose.Words.NS051
{
	// Token: 0x0200042F RID: 1071
	internal class c0003d9
	{
		// Token: 0x060026AC RID: 9900 RVA: 0x000D8A00 File Offset: 0x000D6C00
		internal c0003d9(enum0003d2 code, int line, int linePosition, int streamPosition, string sourceText, string reason)
		{
			this.f00151d = code;
			this.f0014db = line;
			this.f00151e = linePosition;
			this.f00151f = streamPosition;
			this.f001520 = sourceText;
			this.f001521 = reason;
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x060026AD RID: 9901 RVA: 0x000D8A38 File Offset: 0x000D6C38
		internal enum0003d2 p0002bb
		{
			get
			{
				return this.f00151d;
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x060026AE RID: 9902 RVA: 0x000D8A40 File Offset: 0x000D6C40
		internal int p00022d
		{
			get
			{
				return this.f0014db;
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x060026AF RID: 9903 RVA: 0x000D8A48 File Offset: 0x000D6C48
		internal int p0002a2
		{
			get
			{
				return this.f00151e;
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x060026B0 RID: 9904 RVA: 0x000D8A50 File Offset: 0x000D6C50
		internal int p0002a3
		{
			get
			{
				return this.f00151f;
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x060026B1 RID: 9905 RVA: 0x000D8A58 File Offset: 0x000D6C58
		internal string p0002bc
		{
			get
			{
				return this.f001520;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x060026B2 RID: 9906 RVA: 0x000D8A60 File Offset: 0x000D6C60
		internal string p0002bd
		{
			get
			{
				return this.f001521;
			}
		}

		// Token: 0x04002013 RID: 8211
		private enum0003d2 f00151d;

		// Token: 0x04002014 RID: 8212
		private int f0014db;

		// Token: 0x04002015 RID: 8213
		private int f00151e;

		// Token: 0x04002016 RID: 8214
		private int f00151f;

		// Token: 0x04002017 RID: 8215
		private string f001520;

		// Token: 0x04002018 RID: 8216
		private string f001521;
	}
}
