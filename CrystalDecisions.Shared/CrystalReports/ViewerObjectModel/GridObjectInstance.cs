using System;
using System.Drawing;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x02000188 RID: 392
	public class GridObjectInstance : ReportObjectInstance
	{
		// Token: 0x06000758 RID: 1880 RVA: 0x0001BFA0 File Offset: 0x0001AFA0
		public GridObjectInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.GridObjectInstance;
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x0001C000 File Offset: 0x0001B000
		public int NumberOfRowGroups
		{
			get
			{
				int result;
				if (this.m_ReportObject != null)
				{
					result = ((GridObject)this.m_ReportObject).NRowGroups;
				}
				else
				{
					result = this.m_NumberOfRowGroups;
				}
				return result;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x0001C03C File Offset: 0x0001B03C
		public int NumberOfColumnGroups
		{
			get
			{
				int result;
				if (this.m_ReportObject != null)
				{
					result = ((GridObject)this.m_ReportObject).NColumnGroups;
				}
				else
				{
					result = this.m_NumberOfColumnGroups;
				}
				return result;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x0001C078 File Offset: 0x0001B078
		public bool UseOLAPGridTooltip
		{
			get
			{
				bool useOLAPGridTooltip;
				if (this.m_ReportObject != null)
				{
					useOLAPGridTooltip = ((GridObject)this.m_ReportObject).UseOLAPGridTooltip;
				}
				else
				{
					useOLAPGridTooltip = this.m_UseOLAPGridTooltip;
				}
				return useOLAPGridTooltip;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x0001C0B4 File Offset: 0x0001B0B4
		public Color GridColour
		{
			get
			{
				Color gridColour;
				if (this.m_ReportObject != null)
				{
					gridColour = ((GridObject)this.m_ReportObject).GridColour;
				}
				else
				{
					gridColour = this.m_GridColour;
				}
				return gridColour;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x0001C0F0 File Offset: 0x0001B0F0
		// (set) Token: 0x0600075E RID: 1886 RVA: 0x0001C108 File Offset: 0x0001B108
		public GridRowColumnAreas RowColumnAreas
		{
			get
			{
				return this.m_RowColumnAreas;
			}
			set
			{
				this.m_RowColumnAreas = value;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600075F RID: 1887 RVA: 0x0001C114 File Offset: 0x0001B114
		// (set) Token: 0x06000760 RID: 1888 RVA: 0x0001C12C File Offset: 0x0001B12C
		public LineObjectInstances GridLineInstances
		{
			get
			{
				return this.m_GridLines;
			}
			set
			{
				this.m_GridLines = value;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000761 RID: 1889 RVA: 0x0001C138 File Offset: 0x0001B138
		// (set) Token: 0x06000762 RID: 1890 RVA: 0x0001C150 File Offset: 0x0001B150
		public ReportObjectInstances ReportObjectInstances
		{
			get
			{
				return this.m_ReportObjectInstances;
			}
			set
			{
				this.m_ReportObjectInstances = value;
			}
		}

		// Token: 0x04000FBF RID: 4031
		protected int m_NumberOfRowGroups = 0;

		// Token: 0x04000FC0 RID: 4032
		protected int m_NumberOfColumnGroups = 0;

		// Token: 0x04000FC1 RID: 4033
		protected bool m_UseOLAPGridTooltip = false;

		// Token: 0x04000FC2 RID: 4034
		protected Color m_GridColour = default(Color);

		// Token: 0x04000FC3 RID: 4035
		protected GridRowColumnAreas m_RowColumnAreas = new GridRowColumnAreas();

		// Token: 0x04000FC4 RID: 4036
		protected LineObjectInstances m_GridLines = new LineObjectInstances();

		// Token: 0x04000FC5 RID: 4037
		protected ReportObjectInstances m_ReportObjectInstances = new ReportObjectInstances();
	}
}
