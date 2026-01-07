using System;
using System.Collections.Generic;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x0200002C RID: 44
	internal class XlsWorkbookGlobals
	{
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00003AC8 File Offset: 0x00001CC8
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x00003AD0 File Offset: 0x00001CD0
		public XlsBiffInterfaceHdr InterfaceHdr
		{
			get
			{
				return this.m_InterfaceHdr;
			}
			set
			{
				this.m_InterfaceHdr = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00003AD9 File Offset: 0x00001CD9
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00003AE1 File Offset: 0x00001CE1
		public XlsBiffRecord MMS
		{
			get
			{
				return this.m_MMS;
			}
			set
			{
				this.m_MMS = value;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00003AEA File Offset: 0x00001CEA
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x00003AF2 File Offset: 0x00001CF2
		public XlsBiffRecord WriteAccess
		{
			get
			{
				return this.m_WriteAccess;
			}
			set
			{
				this.m_WriteAccess = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00003AFB File Offset: 0x00001CFB
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00003B03 File Offset: 0x00001D03
		public XlsBiffSimpleValueRecord CodePage
		{
			get
			{
				return this.m_CodePage;
			}
			set
			{
				this.m_CodePage = value;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00003B0C File Offset: 0x00001D0C
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00003B14 File Offset: 0x00001D14
		public XlsBiffRecord DSF
		{
			get
			{
				return this.m_DSF;
			}
			set
			{
				this.m_DSF = value;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00003B1D File Offset: 0x00001D1D
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00003B25 File Offset: 0x00001D25
		public XlsBiffRecord Country
		{
			get
			{
				return this.m_Country;
			}
			set
			{
				this.m_Country = value;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00003B2E File Offset: 0x00001D2E
		// (set) Token: 0x060000BF RID: 191 RVA: 0x00003B36 File Offset: 0x00001D36
		public XlsBiffSimpleValueRecord Backup
		{
			get
			{
				return this.m_Backup;
			}
			set
			{
				this.m_Backup = value;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00003B3F File Offset: 0x00001D3F
		public List<XlsBiffRecord> Fonts
		{
			get
			{
				return this.m_Fonts;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00003B47 File Offset: 0x00001D47
		public Dictionary<ushort, XlsBiffFormatString> Formats
		{
			get
			{
				return this.m_Formats;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00003B4F File Offset: 0x00001D4F
		public List<XlsBiffRecord> ExtendedFormats
		{
			get
			{
				return this.m_ExtendedFormats;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00003B57 File Offset: 0x00001D57
		public List<XlsBiffRecord> Styles
		{
			get
			{
				return this.m_Styles;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00003B5F File Offset: 0x00001D5F
		public List<XlsBiffBoundSheet> Sheets
		{
			get
			{
				return this.m_Sheets;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00003B67 File Offset: 0x00001D67
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00003B6F File Offset: 0x00001D6F
		public XlsBiffSST SST
		{
			get
			{
				return this.m_SST;
			}
			set
			{
				this.m_SST = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00003B78 File Offset: 0x00001D78
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00003B80 File Offset: 0x00001D80
		public XlsBiffRecord ExtSST
		{
			get
			{
				return this.m_ExtSST;
			}
			set
			{
				this.m_ExtSST = value;
			}
		}

		// Token: 0x040000D7 RID: 215
		private readonly List<XlsBiffRecord> m_ExtendedFormats = new List<XlsBiffRecord>();

		// Token: 0x040000D8 RID: 216
		private readonly List<XlsBiffRecord> m_Fonts = new List<XlsBiffRecord>();

		// Token: 0x040000D9 RID: 217
		private readonly Dictionary<ushort, XlsBiffFormatString> m_Formats = new Dictionary<ushort, XlsBiffFormatString>();

		// Token: 0x040000DA RID: 218
		private readonly List<XlsBiffBoundSheet> m_Sheets = new List<XlsBiffBoundSheet>();

		// Token: 0x040000DB RID: 219
		private readonly List<XlsBiffRecord> m_Styles = new List<XlsBiffRecord>();

		// Token: 0x040000DC RID: 220
		private XlsBiffSimpleValueRecord m_Backup;

		// Token: 0x040000DD RID: 221
		private XlsBiffSimpleValueRecord m_CodePage;

		// Token: 0x040000DE RID: 222
		private XlsBiffRecord m_Country;

		// Token: 0x040000DF RID: 223
		private XlsBiffRecord m_DSF;

		// Token: 0x040000E0 RID: 224
		private XlsBiffRecord m_ExtSST;

		// Token: 0x040000E1 RID: 225
		private XlsBiffInterfaceHdr m_InterfaceHdr;

		// Token: 0x040000E2 RID: 226
		private XlsBiffRecord m_MMS;

		// Token: 0x040000E3 RID: 227
		private XlsBiffSST m_SST;

		// Token: 0x040000E4 RID: 228
		private XlsBiffRecord m_WriteAccess;
	}
}
