using System;
using Aspose.Words.Fields;

namespace Aspose.Words.NS055
{
	// Token: 0x02000456 RID: 1110
	internal abstract class c0004cf : Field
	{
		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x060027CB RID: 10187
		internal abstract string p0001e2 { get; }

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x060027CC RID: 10188
		internal abstract string p00035e { get; }

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x060027CD RID: 10189
		internal abstract string p00035f { get; }

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x060027CE RID: 10190
		internal abstract string p000360 { get; }

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x060027CF RID: 10191
		internal abstract enum0004cd p000361 { get; }

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x060027D0 RID: 10192
		internal abstract string p000362 { get; }

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x060027D1 RID: 10193
		internal abstract string p000363 { get; }

		// Token: 0x060027D2 RID: 10194 RVA: 0x000DDAD8 File Offset: 0x000DBCD8
		protected static void m000c9c(string p0, out string p1, out string p2)
		{
			p1 = "";
			p2 = p0;
			string text = p0.ToLower();
			for (int i = 0; i < c0004cf.f001734.Length; i++)
			{
				for (int j = 0; j < c0004cf.f001735.Length; j++)
				{
					string text2 = c0004cf.f001734[i] + c0004cf.f001735[j];
					if (text.StartsWith(text2))
					{
						p1 = p0.Substring(0, text2.Length - 1);
						p2 = p0.Substring(text2.Length);
						return;
					}
				}
			}
		}

		// Token: 0x040020BE RID: 8382
		private static readonly string[] f001734 = new string[]
		{
			"tablestart",
			"tableend",
			"image"
		};

		// Token: 0x040020BF RID: 8383
		private static readonly char[] f001735 = new char[]
		{
			':',
			'_'
		};
	}
}
