using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000135 RID: 309
	[XmlRoot]
	[CLSCompliant(true)]
	public class PdfRtfWordFormatOptions : ExportFormatOptions
	{
		// Token: 0x060003CE RID: 974 RVA: 0x000106E4 File Offset: 0x0000F6E4
		public PdfRtfWordFormatOptions()
		{
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00010704 File Offset: 0x0000F704
		public PdfRtfWordFormatOptions(PdfRtfWordFormatOptions formatOption)
		{
			this.m_UsePageRange = formatOption.m_UsePageRange;
			this.m_FirstPageNumber = formatOption.m_FirstPageNumber;
			this.m_LastPageNumber = formatOption.m_LastPageNumber;
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x00010754 File Offset: 0x0000F754
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x0001076C File Offset: 0x0000F76C
		[XmlAttribute]
		public bool UsePageRange
		{
			get
			{
				return this.m_UsePageRange;
			}
			set
			{
				this.m_UsePageRange = value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x00010778 File Offset: 0x0000F778
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x00010790 File Offset: 0x0000F790
		[XmlAttribute]
		public int FirstPageNumber
		{
			get
			{
				return this.m_FirstPageNumber;
			}
			set
			{
				this.m_FirstPageNumber = value;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x0001079C File Offset: 0x0000F79C
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x000107B4 File Offset: 0x0000F7B4
		[XmlAttribute]
		public int LastPageNumber
		{
			get
			{
				return this.m_LastPageNumber;
			}
			set
			{
				this.m_LastPageNumber = value;
			}
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x000107C0 File Offset: 0x0000F7C0
		public override object Clone()
		{
			return new PdfRtfWordFormatOptions(this);
		}

		// Token: 0x04000E0E RID: 3598
		private bool m_UsePageRange = false;

		// Token: 0x04000E0F RID: 3599
		private int m_FirstPageNumber = 1;

		// Token: 0x04000E10 RID: 3600
		private int m_LastPageNumber = 1;
	}
}
