using System;
using System.Drawing;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001AF RID: 431
	public class SectionInstance
	{
		// Token: 0x060008E2 RID: 2274 RVA: 0x0001F844 File Offset: 0x0001E844
		public SectionInstance()
		{
			this.m_OffsetInPage.X = 0;
			this.m_OffsetInPage.Y = 0;
			this.m_Size.Width = 0;
			this.m_Size.Height = 0;
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060008E3 RID: 2275 RVA: 0x0001F8B8 File Offset: 0x0001E8B8
		// (set) Token: 0x060008E4 RID: 2276 RVA: 0x0001F8D0 File Offset: 0x0001E8D0
		public Color BackColor
		{
			get
			{
				return this.m_BackColor;
			}
			set
			{
				this.m_BackColor = value;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060008E5 RID: 2277 RVA: 0x0001F8DC File Offset: 0x0001E8DC
		// (set) Token: 0x060008E6 RID: 2278 RVA: 0x0001F8F4 File Offset: 0x0001E8F4
		public TwipPoint OffsetInPage
		{
			get
			{
				return this.m_OffsetInPage;
			}
			set
			{
				this.m_OffsetInPage = value;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060008E7 RID: 2279 RVA: 0x0001F900 File Offset: 0x0001E900
		// (set) Token: 0x060008E8 RID: 2280 RVA: 0x0001F918 File Offset: 0x0001E918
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

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x0001F924 File Offset: 0x0001E924
		// (set) Token: 0x060008EA RID: 2282 RVA: 0x0001F93C File Offset: 0x0001E93C
		public bool IsUnderlaySection
		{
			get
			{
				return this.m_isUnderlay;
			}
			set
			{
				this.m_isUnderlay = value;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x0001F948 File Offset: 0x0001E948
		// (set) Token: 0x060008EC RID: 2284 RVA: 0x0001F960 File Offset: 0x0001E960
		public AreaSectionKind Kind
		{
			get
			{
				return this.m_Kind;
			}
			set
			{
				this.m_Kind = value;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x0001F96C File Offset: 0x0001E96C
		// (set) Token: 0x060008EE RID: 2286 RVA: 0x0001F984 File Offset: 0x0001E984
		public ReportObjectInstances ReportObjectInstances
		{
			get
			{
				return this.m_ObjectInstances;
			}
			set
			{
				this.m_ObjectInstances = value;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060008EF RID: 2287 RVA: 0x0001F990 File Offset: 0x0001E990
		// (set) Token: 0x060008F0 RID: 2288 RVA: 0x0001F9A8 File Offset: 0x0001E9A8
		public TotallerNodeID TotallerNodeID
		{
			get
			{
				return this.m_TotallerNodeID;
			}
			set
			{
				this.m_TotallerNodeID = value;
			}
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x0001F9B4 File Offset: 0x0001E9B4
		public bool isGroupSection()
		{
			return this.m_TotallerNodeID != null;
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x0001F9D4 File Offset: 0x0001E9D4
		public bool canDrillDown()
		{
			return this.m_TotallerNodeID != null;
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060008F3 RID: 2291 RVA: 0x0001F9F4 File Offset: 0x0001E9F4
		// (set) Token: 0x060008F4 RID: 2292 RVA: 0x0001FA0C File Offset: 0x0001EA0C
		public string SectionName
		{
			get
			{
				return this.m_SectionName;
			}
			set
			{
				this.m_SectionName = value;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060008F5 RID: 2293 RVA: 0x0001FA18 File Offset: 0x0001EA18
		// (set) Token: 0x060008F6 RID: 2294 RVA: 0x0001FA30 File Offset: 0x0001EA30
		public SectionOptionsInstance OptionsInstance
		{
			get
			{
				return this.m_OptionsInstance;
			}
			set
			{
				this.m_OptionsInstance = value;
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060008F7 RID: 2295 RVA: 0x0001FA3C File Offset: 0x0001EA3C
		// (set) Token: 0x060008F8 RID: 2296 RVA: 0x0001FA80 File Offset: 0x0001EA80
		public string GroupNamePath
		{
			get
			{
				string result;
				if (this.m_GroupNamePath != null)
				{
					result = this.m_GroupNamePath;
				}
				else if (this.m_TotallerNodeID != null)
				{
					result = this.m_TotallerNodeID.GroupNamePath;
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (value != null && value.Length == 0)
				{
					this.m_GroupNamePath = null;
				}
				else
				{
					this.m_GroupNamePath = value;
				}
			}
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0001FAB4 File Offset: 0x0001EAB4
		public bool findString(string searchString, ref int nInstancesToIgnore)
		{
			for (int i = 0; i < this.m_ObjectInstances.Count; i++)
			{
				ReportObjectInstance reportObjectInstance = this.m_ObjectInstances[i];
				if (reportObjectInstance.findString(searchString, ref nInstancesToIgnore))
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

		// Token: 0x060008FA RID: 2298 RVA: 0x0001FB18 File Offset: 0x0001EB18
		public SectionInstance findGroupSection(TotallerNodeID totallerID)
		{
			SectionInstance result = null;
			if (this.m_Kind == AreaSectionKind.GroupHeader && this.isGroupSection() && this.m_TotallerNodeID.matchID(totallerID))
			{
				result = this;
			}
			return result;
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x0001FB58 File Offset: 0x0001EB58
		public bool buildGroupInfo(string groupInfo)
		{
			bool result;
			if (this.m_TotallerNodeID != null)
			{
				if (groupInfo.Length != 0)
				{
					groupInfo += ",";
				}
				short groupLevel = this.m_TotallerNodeID.GroupLevel;
				int[] groupPath = this.m_TotallerNodeID.GroupPath;
				if (groupPath == null)
				{
					result = false;
				}
				else
				{
					for (int i = 0; i < (int)groupLevel; i++)
					{
						string str = groupPath[i].ToString();
						groupInfo += str;
						if (i < (int)(groupLevel - 1))
						{
							groupInfo += "-";
						}
					}
					result = true;
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x0001FC14 File Offset: 0x0001EC14
		// (set) Token: 0x060008FD RID: 2301 RVA: 0x0001FC2C File Offset: 0x0001EC2C
		public bool Highlight
		{
			get
			{
				return this.m_Highlight;
			}
			set
			{
				this.m_Highlight = value;
			}
		}

		// Token: 0x04001066 RID: 4198
		private Color m_BackColor;

		// Token: 0x04001067 RID: 4199
		private TwipPoint m_OffsetInPage;

		// Token: 0x04001068 RID: 4200
		private TwipSize m_Size;

		// Token: 0x04001069 RID: 4201
		private AreaSectionKind m_Kind;

		// Token: 0x0400106A RID: 4202
		private TotallerNodeID m_TotallerNodeID = null;

		// Token: 0x0400106B RID: 4203
		private bool m_isUnderlay = false;

		// Token: 0x0400106C RID: 4204
		protected bool m_Highlight = false;

		// Token: 0x0400106D RID: 4205
		private string m_SectionName = null;

		// Token: 0x0400106E RID: 4206
		private SectionOptionsInstance m_OptionsInstance = null;

		// Token: 0x0400106F RID: 4207
		private ReportObjectInstances m_ObjectInstances = new ReportObjectInstances();

		// Token: 0x04001070 RID: 4208
		protected string m_GroupNamePath;
	}
}
