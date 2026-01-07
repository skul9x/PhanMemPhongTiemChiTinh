using System;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x0200002B RID: 43
	public abstract class RegexFlag : IEquatable<RegexFlag>
	{
		// Token: 0x060000A4 RID: 164 RVA: 0x00003450 File Offset: 0x00001650
		internal RegexFlag()
		{
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000345C File Offset: 0x0000165C
		public bool Equals(RegexFlag other)
		{
			return other != null && this.ToString() == other.ToString();
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00003490 File Offset: 0x00001690
		public override bool Equals(object obj)
		{
			return this.Equals(obj as RegexFlag);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000034B0 File Offset: 0x000016B0
		public override int GetHashCode()
		{
			return this.ToString().GetHashCode();
		}

		// Token: 0x0400004A RID: 74
		public static readonly RegexFlag CaseInsensitive = new RegexFlag.RegexFlagCaseInsensitive();

		// Token: 0x0400004B RID: 75
		public static readonly RegexFlag Comments = new RegexFlag.RegexFlagComments();

		// Token: 0x0400004C RID: 76
		public static readonly RegexFlag MultiLine = new RegexFlag.RegexFlagMultiLine();

		// Token: 0x0400004D RID: 77
		public static readonly RegexFlag Literal = new RegexFlag.RegexFlagLiteral();

		// Token: 0x0400004E RID: 78
		public static readonly RegexFlag DotAll = new RegexFlag.RegexFlagDotAll();

		// Token: 0x0400004F RID: 79
		public static readonly RegexFlag UnicodeCase = new RegexFlag.RegexFlagUnicodeCase();

		// Token: 0x04000050 RID: 80
		public static readonly RegexFlag CanonEq = new RegexFlag.RegexFlagCanonEq();

		// Token: 0x04000051 RID: 81
		public static readonly RegexFlag UnixLines = new RegexFlag.RegexFlagUnixLines();

		// Token: 0x0200002C RID: 44
		private class RegexFlagCaseInsensitive : RegexFlag
		{
			// Token: 0x060000A9 RID: 169 RVA: 0x00003530 File Offset: 0x00001730
			public override string ToString()
			{
				return "case_insensitive";
			}
		}

		// Token: 0x0200002D RID: 45
		private class RegexFlagComments : RegexFlag
		{
			// Token: 0x060000AB RID: 171 RVA: 0x00003550 File Offset: 0x00001750
			public override string ToString()
			{
				return "comments";
			}
		}

		// Token: 0x0200002E RID: 46
		private class RegexFlagMultiLine : RegexFlag
		{
			// Token: 0x060000AD RID: 173 RVA: 0x00003570 File Offset: 0x00001770
			public override string ToString()
			{
				return "multiline";
			}
		}

		// Token: 0x0200002F RID: 47
		private class RegexFlagLiteral : RegexFlag
		{
			// Token: 0x060000AF RID: 175 RVA: 0x00003590 File Offset: 0x00001790
			public override string ToString()
			{
				return "literal";
			}
		}

		// Token: 0x02000030 RID: 48
		private class RegexFlagDotAll : RegexFlag
		{
			// Token: 0x060000B1 RID: 177 RVA: 0x000035B0 File Offset: 0x000017B0
			public override string ToString()
			{
				return "dotall";
			}
		}

		// Token: 0x02000031 RID: 49
		private class RegexFlagUnicodeCase : RegexFlag
		{
			// Token: 0x060000B3 RID: 179 RVA: 0x000035D0 File Offset: 0x000017D0
			public override string ToString()
			{
				return "unicode_case";
			}
		}

		// Token: 0x02000032 RID: 50
		private class RegexFlagCanonEq : RegexFlag
		{
			// Token: 0x060000B5 RID: 181 RVA: 0x000035F0 File Offset: 0x000017F0
			public override string ToString()
			{
				return "canon_eq";
			}
		}

		// Token: 0x02000033 RID: 51
		private class RegexFlagUnixLines : RegexFlag
		{
			// Token: 0x060000B7 RID: 183 RVA: 0x00003610 File Offset: 0x00001810
			public override string ToString()
			{
				return "unix_lines";
			}
		}
	}
}
