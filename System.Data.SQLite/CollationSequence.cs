using System;

namespace System.Data.SQLite
{
	// Token: 0x02000019 RID: 25
	public struct CollationSequence
	{
		// Token: 0x060000C9 RID: 201 RVA: 0x000ADAFB File Offset: 0x000A8EFB
		public int Compare(string s1, string s2)
		{
			return this._func._base.ContextCollateCompare(this.Encoding, this._func._context, s1, s2);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000ADB20 File Offset: 0x000A8F20
		public int Compare(char[] c1, char[] c2)
		{
			return this._func._base.ContextCollateCompare(this.Encoding, this._func._context, c1, c2);
		}

		// Token: 0x04000066 RID: 102
		public string Name;

		// Token: 0x04000067 RID: 103
		public CollationTypeEnum Type;

		// Token: 0x04000068 RID: 104
		public CollationEncodingEnum Encoding;

		// Token: 0x04000069 RID: 105
		internal SQLiteFunction _func;
	}
}
