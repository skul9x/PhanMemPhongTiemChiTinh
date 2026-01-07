using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000133 RID: 307
	[XmlRoot]
	[CLSCompliant(true)]
	public class ExcelFormatOptions : ExportFormatOptions
	{
		// Token: 0x060003A8 RID: 936 RVA: 0x0001026C File Offset: 0x0000F26C
		public ExcelFormatOptions()
		{
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x000102C4 File Offset: 0x0000F2C4
		public ExcelFormatOptions(ExcelFormatOptions formatOption)
		{
			this.ExcelTabHasColumnHeadings = formatOption.ExcelTabHasColumnHeadings;
			this.ExcelUseConstantColumnWidth = formatOption.ExcelUseConstantColumnWidth;
			this.ExcelConstantColumnWidth = formatOption.ExcelConstantColumnWidth;
			this.ExcelAreaType = formatOption.ExcelAreaType;
			this.ExcelAreaGroupNumber = formatOption.ExcelAreaGroupNumber;
			this.UsePageRange = formatOption.UsePageRange;
			this.FirstPageNumber = formatOption.FirstPageNumber;
			this.LastPageNumber = formatOption.LastPageNumber;
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00010384 File Offset: 0x0000F384
		// (set) Token: 0x060003AB RID: 939 RVA: 0x0001039C File Offset: 0x0000F39C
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

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060003AC RID: 940 RVA: 0x000103A8 File Offset: 0x0000F3A8
		// (set) Token: 0x060003AD RID: 941 RVA: 0x000103C0 File Offset: 0x0000F3C0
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

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060003AE RID: 942 RVA: 0x000103CC File Offset: 0x0000F3CC
		// (set) Token: 0x060003AF RID: 943 RVA: 0x000103E4 File Offset: 0x0000F3E4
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

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x000103F0 File Offset: 0x0000F3F0
		// (set) Token: 0x060003B1 RID: 945 RVA: 0x00010408 File Offset: 0x0000F408
		[XmlAttribute]
		public bool ExcelTabHasColumnHeadings
		{
			get
			{
				return this.m_ExcelTabHasColumnHeadings;
			}
			set
			{
				this.m_ExcelTabHasColumnHeadings = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x00010414 File Offset: 0x0000F414
		// (set) Token: 0x060003B3 RID: 947 RVA: 0x0001042C File Offset: 0x0000F42C
		[XmlAttribute]
		public bool ExcelUseConstantColumnWidth
		{
			get
			{
				return this.m_useConstantColWidth;
			}
			set
			{
				this.m_useConstantColWidth = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x00010438 File Offset: 0x0000F438
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x00010450 File Offset: 0x0000F450
		[XmlAttribute]
		public double ExcelConstantColumnWidth
		{
			get
			{
				return this.m_constColWidth;
			}
			set
			{
				this.m_constColWidth = value;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x0001045C File Offset: 0x0000F45C
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x00010474 File Offset: 0x0000F474
		[XmlAttribute]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int UExcelAreaType
		{
			get
			{
				return (int)this.m_baseAreaType;
			}
			set
			{
				this.m_baseAreaType = (AreaSectionKind)value;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x00010480 File Offset: 0x0000F480
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x00010498 File Offset: 0x0000F498
		[XmlIgnore]
		public AreaSectionKind ExcelAreaType
		{
			get
			{
				return this.m_baseAreaType;
			}
			set
			{
				this.m_baseAreaType = value;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060003BA RID: 954 RVA: 0x000104A4 File Offset: 0x0000F4A4
		// (set) Token: 0x060003BB RID: 955 RVA: 0x000104BC File Offset: 0x0000F4BC
		[XmlAttribute]
		public short ExcelAreaGroupNumber
		{
			get
			{
				return this.m_baseAreaGroupNum;
			}
			set
			{
				this.m_baseAreaGroupNum = value;
			}
		}

		// Token: 0x060003BC RID: 956 RVA: 0x000104C8 File Offset: 0x0000F4C8
		public override object Clone()
		{
			return new ExcelFormatOptions(this);
		}

		// Token: 0x04000DFF RID: 3583
		private bool m_ExcelTabHasColumnHeadings = true;

		// Token: 0x04000E00 RID: 3584
		private bool m_useConstantColWidth = true;

		// Token: 0x04000E01 RID: 3585
		private double m_constColWidth = 720.0;

		// Token: 0x04000E02 RID: 3586
		private AreaSectionKind m_baseAreaType = AreaSectionKind.Detail;

		// Token: 0x04000E03 RID: 3587
		private short m_baseAreaGroupNum = 1;

		// Token: 0x04000E04 RID: 3588
		private bool m_UsePageRange = false;

		// Token: 0x04000E05 RID: 3589
		private int m_FirstPageNumber = 1;

		// Token: 0x04000E06 RID: 3590
		private int m_LastPageNumber = 1;
	}
}
