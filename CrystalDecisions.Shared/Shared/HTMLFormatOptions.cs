using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000134 RID: 308
	[CLSCompliant(true)]
	[XmlRoot]
	public class HTMLFormatOptions : ExportFormatOptions
	{
		// Token: 0x060003BD RID: 957 RVA: 0x000104E0 File Offset: 0x0000F4E0
		public HTMLFormatOptions()
		{
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00010530 File Offset: 0x0000F530
		public HTMLFormatOptions(HTMLFormatOptions formatOption)
		{
			this.HTMLFileName = formatOption.HTMLFileName;
			this.HTMLEnableSeparatedPages = formatOption.HTMLEnableSeparatedPages;
			this.HTMLHasPageNavigator = formatOption.HTMLHasPageNavigator;
			this.UsePageRange = formatOption.UsePageRange;
			this.FirstPageNumber = formatOption.FirstPageNumber;
			this.LastPageNumber = formatOption.LastPageNumber;
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060003BF RID: 959 RVA: 0x000105D0 File Offset: 0x0000F5D0
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x000105E8 File Offset: 0x0000F5E8
		[XmlAttribute]
		public string HTMLBaseFolderName
		{
			get
			{
				return this.m_HTMLBaseFolderName;
			}
			set
			{
				this.m_HTMLBaseFolderName = value;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x000105F4 File Offset: 0x0000F5F4
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x0001060C File Offset: 0x0000F60C
		[XmlAttribute]
		public string HTMLFileName
		{
			get
			{
				return this.m_HTMLFileName;
			}
			set
			{
				this.m_HTMLFileName = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x00010618 File Offset: 0x0000F618
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x00010630 File Offset: 0x0000F630
		[XmlAttribute]
		public bool HTMLEnableSeparatedPages
		{
			get
			{
				return this.m_HTMLSeparatePages;
			}
			set
			{
				this.m_HTMLSeparatePages = value;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x0001063C File Offset: 0x0000F63C
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x00010654 File Offset: 0x0000F654
		[XmlAttribute]
		public bool HTMLHasPageNavigator
		{
			get
			{
				return this.m_HTMLAppendNavigator;
			}
			set
			{
				this.m_HTMLAppendNavigator = value;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x00010660 File Offset: 0x0000F660
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x00010678 File Offset: 0x0000F678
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

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x00010684 File Offset: 0x0000F684
		// (set) Token: 0x060003CA RID: 970 RVA: 0x0001069C File Offset: 0x0000F69C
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

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060003CB RID: 971 RVA: 0x000106A8 File Offset: 0x0000F6A8
		// (set) Token: 0x060003CC RID: 972 RVA: 0x000106C0 File Offset: 0x0000F6C0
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

		// Token: 0x060003CD RID: 973 RVA: 0x000106CC File Offset: 0x0000F6CC
		public override object Clone()
		{
			return new HTMLFormatOptions(this);
		}

		// Token: 0x04000E07 RID: 3591
		private string m_HTMLBaseFolderName = string.Empty;

		// Token: 0x04000E08 RID: 3592
		private string m_HTMLFileName = string.Empty;

		// Token: 0x04000E09 RID: 3593
		private bool m_HTMLSeparatePages = false;

		// Token: 0x04000E0A RID: 3594
		private bool m_HTMLAppendNavigator = false;

		// Token: 0x04000E0B RID: 3595
		private bool m_UsePageRange = false;

		// Token: 0x04000E0C RID: 3596
		private int m_FirstPageNumber = 1;

		// Token: 0x04000E0D RID: 3597
		private int m_LastPageNumber = 1;
	}
}
