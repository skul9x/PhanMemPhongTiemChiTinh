using System;
using CrystalDecisions.CrystalReports.TSLV;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001ED RID: 493
	internal class EPFReportOptions
	{
		// Token: 0x06000AC2 RID: 2754 RVA: 0x0002819B File Offset: 0x0002719B
		internal EPFReportOptions()
		{
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x000281B4 File Offset: 0x000271B4
		// (set) Token: 0x06000AC4 RID: 2756 RVA: 0x000281CC File Offset: 0x000271CC
		internal short ZoomFactor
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

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x000281D8 File Offset: 0x000271D8
		// (set) Token: 0x06000AC6 RID: 2758 RVA: 0x000281F0 File Offset: 0x000271F0
		internal bool ShowGroupTree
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

		// Token: 0x06000AC7 RID: 2759 RVA: 0x000281FC File Offset: 0x000271FC
		internal bool load(TSLVReader tslvReader)
		{
			bool flag = false;
			byte b = tslvReader.ReadByte(ref flag);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				short zoomFactor = tslvReader.ReadInt16(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					this.m_ShowGroupTree = ((b & 1) != 0);
					this.m_ZoomFactor = zoomFactor;
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x0400117D RID: 4477
		private short m_ZoomFactor = 1;

		// Token: 0x0400117E RID: 4478
		private bool m_ShowGroupTree = true;
	}
}
