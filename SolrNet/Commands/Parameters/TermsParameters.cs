using System;
using System.Collections.Generic;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x02000034 RID: 52
	public class TermsParameters
	{
		// Token: 0x060000B9 RID: 185 RVA: 0x00003630 File Offset: 0x00001830
		public TermsParameters(string field)
		{
			this.Fields = new List<string>
			{
				field
			};
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000365C File Offset: 0x0000185C
		public TermsParameters(IEnumerable<string> fields)
		{
			this.Fields = fields;
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00003670 File Offset: 0x00001870
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00003687 File Offset: 0x00001887
		public IEnumerable<string> Fields { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00003690 File Offset: 0x00001890
		// (set) Token: 0x060000BE RID: 190 RVA: 0x000036A7 File Offset: 0x000018A7
		public string Lower { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000036B0 File Offset: 0x000018B0
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x000036C7 File Offset: 0x000018C7
		public bool? LowerInclude { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x000036D0 File Offset: 0x000018D0
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x000036E7 File Offset: 0x000018E7
		public string Upper { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x000036F0 File Offset: 0x000018F0
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00003707 File Offset: 0x00001907
		public bool? UpperInclude { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00003710 File Offset: 0x00001910
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00003727 File Offset: 0x00001927
		public int? MinCount { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00003730 File Offset: 0x00001930
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00003747 File Offset: 0x00001947
		public int? MaxCount { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00003750 File Offset: 0x00001950
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00003767 File Offset: 0x00001967
		public string Prefix { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00003770 File Offset: 0x00001970
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00003787 File Offset: 0x00001987
		public string Regex { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00003790 File Offset: 0x00001990
		// (set) Token: 0x060000CE RID: 206 RVA: 0x000037A7 File Offset: 0x000019A7
		public ICollection<RegexFlag> RegexFlag { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000CF RID: 207 RVA: 0x000037B0 File Offset: 0x000019B0
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x000037C7 File Offset: 0x000019C7
		public int? Limit { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x000037D0 File Offset: 0x000019D0
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x000037E7 File Offset: 0x000019E7
		public bool? Raw { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x000037F0 File Offset: 0x000019F0
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00003807 File Offset: 0x00001A07
		public TermsSort Sort { get; set; }
	}
}
