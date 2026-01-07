using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000131 RID: 305
	[XmlRoot]
	[CLSCompliant(true)]
	public class ExportOptions : ICloneable
	{
		// Token: 0x0600038D RID: 909 RVA: 0x0000FFC0 File Offset: 0x0000EFC0
		public static ExcelFormatOptions CreateExcelFormatOptions()
		{
			return new ExcelFormatOptions();
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0000FFD8 File Offset: 0x0000EFD8
		public static HTMLFormatOptions CreateHTMLFormatOptions()
		{
			return new HTMLFormatOptions();
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0000FFF0 File Offset: 0x0000EFF0
		public static PdfRtfWordFormatOptions CreatePdfRtfWordFormatOptions()
		{
			return new PdfRtfWordFormatOptions();
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00010008 File Offset: 0x0000F008
		public static MicrosoftMailDestinationOptions CreateMicrosoftMailDestinationOptions()
		{
			return new MicrosoftMailDestinationOptions();
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00010020 File Offset: 0x0000F020
		public static DiskFileDestinationOptions CreateDiskFileDestinationOptions()
		{
			return new DiskFileDestinationOptions();
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00010038 File Offset: 0x0000F038
		public static ExchangeFolderDestinationOptions CreateExchangeFolderDestinationOptions()
		{
			return new ExchangeFolderDestinationOptions();
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0001004F File Offset: 0x0000F04F
		public ExportOptions()
		{
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00010078 File Offset: 0x0000F078
		public ExportOptions(ExportOptions exportInfo)
		{
			this.UExportFormatType = exportInfo.UExportFormatType;
			this.UExportDestinationType = exportInfo.UExportDestinationType;
			if (exportInfo.FormatOptions != null)
			{
				this.m_FormatOptions = ((ICloneable)exportInfo.FormatOptions).Clone();
			}
			if (exportInfo.DestinationOptions != null)
			{
				this.m_DestinationOptions = ((ICloneable)exportInfo.DestinationOptions).Clone();
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000395 RID: 917 RVA: 0x00010110 File Offset: 0x0000F110
		// (set) Token: 0x06000396 RID: 918 RVA: 0x00010128 File Offset: 0x0000F128
		[Browsable(false)]
		[XmlAttribute]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int UExportFormatType
		{
			get
			{
				return (int)this.m_ExportFormatType;
			}
			set
			{
				this.m_ExportFormatType = (ExportFormatType)value;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00010134 File Offset: 0x0000F134
		// (set) Token: 0x06000398 RID: 920 RVA: 0x0001014C File Offset: 0x0000F14C
		[XmlIgnore]
		public ExportFormatType ExportFormatType
		{
			get
			{
				return this.m_ExportFormatType;
			}
			set
			{
				this.m_ExportFormatType = value;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00010158 File Offset: 0x0000F158
		// (set) Token: 0x0600039A RID: 922 RVA: 0x00010170 File Offset: 0x0000F170
		[EditorBrowsable(EditorBrowsableState.Never)]
		[XmlAttribute]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int UExportDestinationType
		{
			get
			{
				return (int)this.m_ExportDestinationType;
			}
			set
			{
				this.m_ExportDestinationType = (ExportDestinationType)value;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600039B RID: 923 RVA: 0x0001017C File Offset: 0x0000F17C
		// (set) Token: 0x0600039C RID: 924 RVA: 0x00010194 File Offset: 0x0000F194
		[XmlIgnore]
		public ExportDestinationType ExportDestinationType
		{
			get
			{
				return this.m_ExportDestinationType;
			}
			set
			{
				this.m_ExportDestinationType = value;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600039D RID: 925 RVA: 0x000101A0 File Offset: 0x0000F1A0
		// (set) Token: 0x0600039E RID: 926 RVA: 0x000101B8 File Offset: 0x0000F1B8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[XmlElement("ExcelFormatOptions", typeof(ExcelFormatOptions))]
		[XmlElement("HTMLFormatOptions", typeof(HTMLFormatOptions))]
		[XmlElement("PdfRtfWordFormatOptions", typeof(PdfRtfWordFormatOptions))]
		public object FormatOptions
		{
			get
			{
				return this.m_FormatOptions;
			}
			set
			{
				this.m_FormatOptions = value;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600039F RID: 927 RVA: 0x000101C4 File Offset: 0x0000F1C4
		// (set) Token: 0x060003A0 RID: 928 RVA: 0x000101E1 File Offset: 0x0000F1E1
		[XmlIgnore]
		public ExportFormatOptions ExportFormatOptions
		{
			get
			{
				return (ExportFormatOptions)this.m_FormatOptions;
			}
			set
			{
				this.m_FormatOptions = value;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x000101EC File Offset: 0x0000F1EC
		// (set) Token: 0x060003A2 RID: 930 RVA: 0x00010204 File Offset: 0x0000F204
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[XmlElement("DiskFileDestinationOptions", typeof(DiskFileDestinationOptions))]
		[XmlElement("MicrosoftMailDestinationOptions", typeof(MicrosoftMailDestinationOptions))]
		[XmlElement("ExchangeFolderDestinationOptions", typeof(ExchangeFolderDestinationOptions))]
		public object DestinationOptions
		{
			get
			{
				return this.m_DestinationOptions;
			}
			set
			{
				this.m_DestinationOptions = value;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x00010210 File Offset: 0x0000F210
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x0001022D File Offset: 0x0000F22D
		[XmlIgnore]
		public ExportDestinationOptions ExportDestinationOptions
		{
			get
			{
				return (ExportDestinationOptions)this.m_DestinationOptions;
			}
			set
			{
				this.m_DestinationOptions = value;
			}
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00010238 File Offset: 0x0000F238
		public virtual object Clone()
		{
			return new ExportOptions(this);
		}

		// Token: 0x04000DFB RID: 3579
		private ExportFormatType m_ExportFormatType = ExportFormatType.NoFormat;

		// Token: 0x04000DFC RID: 3580
		private object m_FormatOptions = null;

		// Token: 0x04000DFD RID: 3581
		private ExportDestinationType m_ExportDestinationType = ExportDestinationType.NoDestination;

		// Token: 0x04000DFE RID: 3582
		private object m_DestinationOptions = null;
	}
}
