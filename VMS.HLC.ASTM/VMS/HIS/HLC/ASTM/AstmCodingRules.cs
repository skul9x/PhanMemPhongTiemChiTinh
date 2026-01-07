using System;

namespace VMS.HIS.HLC.ASTM
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class AstmCodingRules
	{
		// Token: 0x06000020 RID: 32 RVA: 0x000028E8 File Offset: 0x00000AE8
		public AstmCodingRules()
		{
			this.EndOfRecordCharacter = '\r';
			this.FieldDelimiter = '|';
			this.RepeatDelimiter = '\\';
			this.ComponentDelimiter = '^';
			this.EscapeCharacter = '&';
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002920 File Offset: 0x00000B20
		// (set) Token: 0x06000022 RID: 34 RVA: 0x00002937 File Offset: 0x00000B37
		public char EndOfRecordCharacter { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002940 File Offset: 0x00000B40
		// (set) Token: 0x06000024 RID: 36 RVA: 0x00002957 File Offset: 0x00000B57
		public char FieldDelimiter { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002960 File Offset: 0x00000B60
		// (set) Token: 0x06000026 RID: 38 RVA: 0x00002977 File Offset: 0x00000B77
		public char RepeatDelimiter { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002980 File Offset: 0x00000B80
		// (set) Token: 0x06000028 RID: 40 RVA: 0x00002997 File Offset: 0x00000B97
		public char ComponentDelimiter { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000029 RID: 41 RVA: 0x000029A0 File Offset: 0x00000BA0
		// (set) Token: 0x0600002A RID: 42 RVA: 0x000029B7 File Offset: 0x00000BB7
		public char EscapeCharacter { get; set; }
	}
}
