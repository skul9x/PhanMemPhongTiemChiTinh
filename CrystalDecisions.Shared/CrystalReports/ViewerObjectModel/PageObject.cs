using System;
using System.Collections;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001A7 RID: 423
	public class PageObject
	{
		// Token: 0x06000879 RID: 2169 RVA: 0x0001EB80 File Offset: 0x0001DB80
		public PageObject()
		{
			this.m_Size.Width = 0;
			this.m_Size.Width = 0;
			this.m_Margins.leftMargin = 0;
			this.m_Margins.topMargin = 0;
			this.m_Margins.rightMargin = 0;
			this.m_Margins.bottomMargin = 0;
			this.m_PhysSize.Width = 0;
			this.m_PhysSize.Height = 0;
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0001ECA8 File Offset: 0x0001DCA8
		public void CleanUpContent()
		{
			this.m_LastPage = false;
			this.m_LastPageKnown = false;
			this.m_MissingTotalPageCount = true;
			this.m_ContainPlaceHolders = false;
			this.m_PageNumber = 1;
			this.m_Sections = new SectionInstances();
			this.m_LineObjectInstances = new ArrayList();
			this.m_BoxObjectInstances = new ArrayList();
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x0001ECFC File Offset: 0x0001DCFC
		// (set) Token: 0x0600087C RID: 2172 RVA: 0x0001ED14 File Offset: 0x0001DD14
		public PageInfo PageInfo
		{
			get
			{
				return this.m_PageInfo;
			}
			set
			{
				this.m_PageInfo = value;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x0001ED20 File Offset: 0x0001DD20
		// (set) Token: 0x0600087E RID: 2174 RVA: 0x0001ED38 File Offset: 0x0001DD38
		public SectionInstances SectionInstances
		{
			get
			{
				return this.m_Sections;
			}
			set
			{
				this.m_Sections = value;
			}
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0001ED42 File Offset: 0x0001DD42
		public void addLineObjectInstance(LineObjectInstance lineInstance)
		{
			this.m_LineObjectInstances.Add(lineInstance);
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0001ED54 File Offset: 0x0001DD54
		public LineObjectInstance getLineObjectInstance(int index)
		{
			LineObjectInstance result;
			if (index >= this.m_LineObjectInstances.Count || index < 0)
			{
				result = null;
			}
			else
			{
				result = (LineObjectInstance)this.m_LineObjectInstances[index];
			}
			return result;
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0001ED97 File Offset: 0x0001DD97
		public void addBoxObjectInstance(BoxObjectInstance boxInstance)
		{
			this.m_BoxObjectInstances.Add(boxInstance);
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x0001EDA8 File Offset: 0x0001DDA8
		public BoxObjectInstance getBoxObjectInstance(int index)
		{
			BoxObjectInstance result;
			if (index >= this.m_BoxObjectInstances.Count || index < 0)
			{
				result = null;
			}
			else
			{
				result = (BoxObjectInstance)this.m_BoxObjectInstances[index];
			}
			return result;
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000883 RID: 2179 RVA: 0x0001EDEC File Offset: 0x0001DDEC
		public int boxInstancesN
		{
			get
			{
				return this.m_BoxObjectInstances.Count;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000884 RID: 2180 RVA: 0x0001EE0C File Offset: 0x0001DE0C
		public int lineInstancesN
		{
			get
			{
				return this.m_LineObjectInstances.Count;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x0001EE2C File Offset: 0x0001DE2C
		// (set) Token: 0x06000886 RID: 2182 RVA: 0x0001EE44 File Offset: 0x0001DE44
		public bool ForSubreport
		{
			get
			{
				return this.m_ForSubreport;
			}
			set
			{
				this.m_ForSubreport = value;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000887 RID: 2183 RVA: 0x0001EE50 File Offset: 0x0001DE50
		// (set) Token: 0x06000888 RID: 2184 RVA: 0x0001EE68 File Offset: 0x0001DE68
		public TwipSize Size
		{
			get
			{
				return this.m_Size;
			}
			set
			{
				this.m_Size = value;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x0001EE74 File Offset: 0x0001DE74
		// (set) Token: 0x0600088A RID: 2186 RVA: 0x0001EE8C File Offset: 0x0001DE8C
		public PageMargins Margins
		{
			get
			{
				return this.m_Margins;
			}
			set
			{
				this.m_Margins = value;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x0001EE98 File Offset: 0x0001DE98
		// (set) Token: 0x0600088C RID: 2188 RVA: 0x0001EEB0 File Offset: 0x0001DEB0
		public TwipSize PhysSize
		{
			get
			{
				return this.m_PhysSize;
			}
			set
			{
				this.m_PhysSize = value;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x0001EEBC File Offset: 0x0001DEBC
		// (set) Token: 0x0600088E RID: 2190 RVA: 0x0001EED4 File Offset: 0x0001DED4
		public bool LastPage
		{
			get
			{
				return this.m_LastPage;
			}
			set
			{
				this.m_LastPage = value;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x0600088F RID: 2191 RVA: 0x0001EEE0 File Offset: 0x0001DEE0
		// (set) Token: 0x06000890 RID: 2192 RVA: 0x0001EEF8 File Offset: 0x0001DEF8
		public bool LastPageKnown
		{
			get
			{
				return this.m_LastPageKnown;
			}
			set
			{
				this.m_LastPageKnown = value;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000891 RID: 2193 RVA: 0x0001EF04 File Offset: 0x0001DF04
		// (set) Token: 0x06000892 RID: 2194 RVA: 0x0001EF1C File Offset: 0x0001DF1C
		public bool MissingTotalPageCount
		{
			get
			{
				return this.m_MissingTotalPageCount;
			}
			set
			{
				this.m_MissingTotalPageCount = value;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000893 RID: 2195 RVA: 0x0001EF28 File Offset: 0x0001DF28
		// (set) Token: 0x06000894 RID: 2196 RVA: 0x0001EF40 File Offset: 0x0001DF40
		public bool ContainPlaceHolders
		{
			get
			{
				return this.m_ContainPlaceHolders;
			}
			set
			{
				this.m_ContainPlaceHolders = value;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000895 RID: 2197 RVA: 0x0001EF4C File Offset: 0x0001DF4C
		// (set) Token: 0x06000896 RID: 2198 RVA: 0x0001EF64 File Offset: 0x0001DF64
		public int PageNumber
		{
			get
			{
				return this.m_PageNumber;
			}
			set
			{
				this.m_PageNumber = value;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000897 RID: 2199 RVA: 0x0001EF70 File Offset: 0x0001DF70
		// (set) Token: 0x06000898 RID: 2200 RVA: 0x0001EF88 File Offset: 0x0001DF88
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

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000899 RID: 2201 RVA: 0x0001EF94 File Offset: 0x0001DF94
		// (set) Token: 0x0600089A RID: 2202 RVA: 0x0001EFAC File Offset: 0x0001DFAC
		public string PrinterName
		{
			get
			{
				return this.m_PrinterName;
			}
			set
			{
				this.m_PrinterName = value;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x0600089B RID: 2203 RVA: 0x0001EFB8 File Offset: 0x0001DFB8
		// (set) Token: 0x0600089C RID: 2204 RVA: 0x0001EFD0 File Offset: 0x0001DFD0
		public string DriverName
		{
			get
			{
				return this.m_DriverName;
			}
			set
			{
				this.m_DriverName = value;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x0001EFDC File Offset: 0x0001DFDC
		// (set) Token: 0x0600089E RID: 2206 RVA: 0x0001EFF4 File Offset: 0x0001DFF4
		public string PortName
		{
			get
			{
				return this.m_PortName;
			}
			set
			{
				this.m_PortName = value;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x0001F000 File Offset: 0x0001E000
		// (set) Token: 0x060008A0 RID: 2208 RVA: 0x0001F018 File Offset: 0x0001E018
		public PaperSize PaperSize
		{
			get
			{
				return this.m_PaperSize;
			}
			set
			{
				this.m_PaperSize = value;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x060008A1 RID: 2209 RVA: 0x0001F024 File Offset: 0x0001E024
		// (set) Token: 0x060008A2 RID: 2210 RVA: 0x0001F03C File Offset: 0x0001E03C
		public short PaperLength
		{
			get
			{
				return this.m_PaperLength;
			}
			set
			{
				this.m_PaperLength = value;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x060008A3 RID: 2211 RVA: 0x0001F048 File Offset: 0x0001E048
		// (set) Token: 0x060008A4 RID: 2212 RVA: 0x0001F060 File Offset: 0x0001E060
		public short PaperWidth
		{
			get
			{
				return this.m_PaperWidth;
			}
			set
			{
				this.m_PaperWidth = value;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x060008A5 RID: 2213 RVA: 0x0001F06C File Offset: 0x0001E06C
		// (set) Token: 0x060008A6 RID: 2214 RVA: 0x0001F084 File Offset: 0x0001E084
		public PaperOrientation PaperOrientation
		{
			get
			{
				return this.m_Orientation;
			}
			set
			{
				this.m_Orientation = value;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x0001F090 File Offset: 0x0001E090
		// (set) Token: 0x060008A8 RID: 2216 RVA: 0x0001F0A8 File Offset: 0x0001E0A8
		public bool UseDefaultPrinterSettings
		{
			get
			{
				return this.m_UseDefaultPrinterSettings;
			}
			set
			{
				this.m_UseDefaultPrinterSettings = value;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x060008A9 RID: 2217 RVA: 0x0001F0B4 File Offset: 0x0001E0B4
		// (set) Token: 0x060008AA RID: 2218 RVA: 0x0001F0CC File Offset: 0x0001E0CC
		public bool UseDefaultPrinter
		{
			get
			{
				return this.m_UseDefaultPrinter;
			}
			set
			{
				this.m_UseDefaultPrinter = value;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x060008AB RID: 2219 RVA: 0x0001F0D8 File Offset: 0x0001E0D8
		// (set) Token: 0x060008AC RID: 2220 RVA: 0x0001F0F0 File Offset: 0x0001E0F0
		public short ZoomFactor
		{
			get
			{
				return this.m_ZoomFactor;
			}
			set
			{
				this.m_ZoomFactor = value;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x0001F0FC File Offset: 0x0001E0FC
		// (set) Token: 0x060008AE RID: 2222 RVA: 0x0001F114 File Offset: 0x0001E114
		public bool ShowGroupTree
		{
			get
			{
				return this.m_ShowGroupTree;
			}
			set
			{
				this.m_ShowGroupTree = value;
			}
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x0001F120 File Offset: 0x0001E120
		public bool findString(string searchString, ref int nInstancesToIgnore)
		{
			for (int i = 0; i < this.m_Sections.Count; i++)
			{
				SectionInstance sectionInstance = this.m_Sections[i];
				if (sectionInstance.findString(searchString, ref nInstancesToIgnore))
				{
					if (nInstancesToIgnore == 0)
					{
						return true;
					}
					nInstancesToIgnore--;
				}
			}
			return false;
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x0001F184 File Offset: 0x0001E184
		public bool findGroup(TotallerNodeID totallerID)
		{
			for (int i = 0; i < this.m_Sections.Count; i++)
			{
				SectionInstance sectionInstance = this.m_Sections[i];
				if (sectionInstance.findGroupSection(totallerID) != null)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x0001F1D4 File Offset: 0x0001E1D4
		public bool findGroup(TotallerTreeNode node)
		{
			return this.findGroup(new TotallerNodeID
			{
				GroupLevel = (short)node.GroupLevel,
				GroupName = node.GroupName,
				GroupPath = node.GroupPath
			});
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x0001F21C File Offset: 0x0001E21C
		public string buildGroupInfo()
		{
			string text = "";
			for (int i = 0; i < this.m_Sections.Count; i++)
			{
				if (this.m_Sections[i].Kind == AreaSectionKind.GroupHeader && !this.m_Sections[i].buildGroupInfo(text))
				{
					return null;
				}
			}
			return text;
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x060008B3 RID: 2227 RVA: 0x0001F284 File Offset: 0x0001E284
		public PrinterInfo PrinterInfo
		{
			get
			{
				if (this.m_PrinterInfo == null)
				{
					this.m_PrinterInfo = new PrinterInfo();
				}
				this.m_PrinterInfo.PrinterName = this.m_PrinterName;
				this.m_PrinterInfo.DriverName = this.m_DriverName;
				this.m_PrinterInfo.PortName = this.m_PortName;
				this.m_PrinterInfo.PaperSize = this.m_PaperSize;
				this.m_PrinterInfo.PaperLength = this.m_PaperLength;
				this.m_PrinterInfo.PaperWidth = this.m_PaperWidth;
				this.m_PrinterInfo.Orientation = this.m_Orientation;
				this.m_PrinterInfo.UseDefaultPrinter = this.m_UseDefaultPrinter;
				this.m_PrinterInfo.UseDefaultPrinterSettings = this.m_UseDefaultPrinterSettings;
				return this.m_PrinterInfo;
			}
		}

		// Token: 0x0400103D RID: 4157
		private bool m_ForSubreport = false;

		// Token: 0x0400103E RID: 4158
		private TwipSize m_Size;

		// Token: 0x0400103F RID: 4159
		private PageMargins m_Margins;

		// Token: 0x04001040 RID: 4160
		private TwipSize m_PhysSize;

		// Token: 0x04001041 RID: 4161
		private bool m_LastPage = false;

		// Token: 0x04001042 RID: 4162
		private bool m_LastPageKnown = false;

		// Token: 0x04001043 RID: 4163
		private bool m_MissingTotalPageCount = true;

		// Token: 0x04001044 RID: 4164
		private bool m_ContainPlaceHolders = false;

		// Token: 0x04001045 RID: 4165
		private int m_PageNumber = 0;

		// Token: 0x04001046 RID: 4166
		private int m_LastPageNumber = 0;

		// Token: 0x04001047 RID: 4167
		private SectionInstances m_Sections = new SectionInstances();

		// Token: 0x04001048 RID: 4168
		private ArrayList m_LineObjectInstances = new ArrayList();

		// Token: 0x04001049 RID: 4169
		private ArrayList m_BoxObjectInstances = new ArrayList();

		// Token: 0x0400104A RID: 4170
		private string m_PrinterName = null;

		// Token: 0x0400104B RID: 4171
		private string m_DriverName = null;

		// Token: 0x0400104C RID: 4172
		private string m_PortName = null;

		// Token: 0x0400104D RID: 4173
		private PaperSize m_PaperSize = PaperSize.DefaultPaperSize;

		// Token: 0x0400104E RID: 4174
		private short m_PaperLength = 0;

		// Token: 0x0400104F RID: 4175
		private short m_PaperWidth = 0;

		// Token: 0x04001050 RID: 4176
		private PaperOrientation m_Orientation = PaperOrientation.DefaultPaperOrientation;

		// Token: 0x04001051 RID: 4177
		private bool m_UseDefaultPrinter = true;

		// Token: 0x04001052 RID: 4178
		private bool m_UseDefaultPrinterSettings = true;

		// Token: 0x04001053 RID: 4179
		private PrinterInfo m_PrinterInfo = null;

		// Token: 0x04001054 RID: 4180
		private short m_ZoomFactor = 1;

		// Token: 0x04001055 RID: 4181
		private bool m_ShowGroupTree = true;

		// Token: 0x04001056 RID: 4182
		private PageInfo m_PageInfo = new PageInfo();
	}
}
