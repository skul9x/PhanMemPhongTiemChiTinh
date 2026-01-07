using System;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000009 RID: 9
	public class ReportObjectHitTest
	{
		// Token: 0x06000090 RID: 144 RVA: 0x000054F8 File Offset: 0x000044F8
		public static SectionInstance GetSectionFromPoint(TwipPoint position, PageObject page)
		{
			if (page != null)
			{
				SectionInstances sectionInstances = page.SectionInstances;
				for (int i = sectionInstances.Count - 1; i >= 0; i--)
				{
					SectionInstance sectionInstance = sectionInstances[i];
					TwipRect twipRect = new TwipRect(sectionInstance.OffsetInPage, sectionInstance.Size);
					if (twipRect.containsPoint(position))
					{
						return sectionInstance;
					}
				}
			}
			return null;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00005570 File Offset: 0x00004570
		public static ReportObjectInstance GetObjectFromPoint(TwipPoint position, PageObject page)
		{
			SectionInstance sectionInstance;
			ReportObjectInstance reportObjectInstance;
			ReportObjectHitTest.GetSectionAndObjectFromPoint(position, page, out sectionInstance, out reportObjectInstance);
			ReportObjectInstance result;
			if (reportObjectInstance == null)
			{
				result = null;
			}
			else
			{
				TwipPoint pt = new TwipPoint(position);
				pt.X -= sectionInstance.OffsetInPage.X;
				pt.Y -= sectionInstance.OffsetInPage.Y;
				if (reportObjectInstance is OlapGridObjectInstance)
				{
					OlapGridObjectInstance olapInstance = (OlapGridObjectInstance)reportObjectInstance;
					ReportObjectInstance reportObjectInstance2 = ReportObjectHitTest.hitTestInOlap(pt, olapInstance);
					if (reportObjectInstance2 != null)
					{
						return reportObjectInstance2;
					}
				}
				if (reportObjectInstance is GridObjectInstance)
				{
					GridObjectInstance gridInstance = (GridObjectInstance)reportObjectInstance;
					ReportObjectInstance reportObjectInstance3 = ReportObjectHitTest.hitTestInGrid(pt, gridInstance);
					if (reportObjectInstance3 != null)
					{
						return reportObjectInstance3;
					}
				}
				result = reportObjectInstance;
			}
			return result;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00005650 File Offset: 0x00004650
		public static void GetSectionAndObjectFromPoint(TwipPoint position, PageObject page, out int sectionIndex, out int objectIndex)
		{
			sectionIndex = -1;
			if (page != null)
			{
				SectionInstances sectionInstances = page.SectionInstances;
				for (int i = sectionInstances.Count - 1; i >= 0; i--)
				{
					SectionInstance sectionInstance = sectionInstances[i];
					TwipRect twipRect = new TwipRect(sectionInstance.OffsetInPage, sectionInstance.Size);
					if (twipRect.containsPoint(position))
					{
						if (sectionIndex < 0)
						{
							sectionIndex = i;
						}
						TwipPoint pt = new TwipPoint(position);
						pt.X -= sectionInstance.OffsetInPage.X;
						pt.Y -= sectionInstance.OffsetInPage.Y;
						ReportObjectInstances reportObjectInstances = sectionInstance.ReportObjectInstances;
						for (int j = reportObjectInstances.Count - 1; j >= 0; j--)
						{
							ReportObjectInstance reportObjectInstance = reportObjectInstances[j];
							TwipRect twipRect2 = new TwipRect(reportObjectInstance.Offset, reportObjectInstance.Size);
							if (twipRect2.containsPoint(pt))
							{
								sectionIndex = i;
								objectIndex = j;
								return;
							}
						}
					}
				}
			}
			objectIndex = -1;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00005784 File Offset: 0x00004784
		public static void GetSectionAndObjectFromPoint(TwipPoint position, PageObject page, out SectionInstance section, out ReportObjectInstance instance)
		{
			int num;
			int num2;
			ReportObjectHitTest.GetSectionAndObjectFromPoint(position, page, out num, out num2);
			if (num < 0)
			{
				section = null;
				instance = null;
			}
			else if (num2 < 0)
			{
				section = page.SectionInstances[num];
				instance = null;
			}
			else
			{
				section = page.SectionInstances[num];
				instance = section.ReportObjectInstances[num2];
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000057F4 File Offset: 0x000047F4
		private static ReportObjectInstance hitTestInOlap(TwipPoint pt, OlapGridObjectInstance olapInstance)
		{
			TwipPoint twipPoint = new TwipPoint(pt);
			twipPoint.X -= olapInstance.Offset.X;
			twipPoint.Y -= olapInstance.Offset.Y;
			OlapGridSectionHeadInstance olapSectionHead = olapInstance.OlapSectionHead;
			TwipRect twipRect = new TwipRect(olapSectionHead.Offset, olapSectionHead.Size);
			ReportObjectInstance result;
			if (twipRect.containsPoint(twipPoint))
			{
				TwipPoint pt2 = new TwipPoint(twipPoint);
				pt2.X -= olapSectionHead.Offset.X;
				pt2.Y -= olapSectionHead.Offset.Y;
				ReportObjectInstances reportObjectInstances = olapSectionHead.ReportObjectInstances;
				for (int i = reportObjectInstances.Count - 1; i >= 0; i--)
				{
					ReportObjectInstance reportObjectInstance = reportObjectInstances[i];
					TwipRect twipRect2 = new TwipRect(reportObjectInstance.Offset, reportObjectInstance.Size);
					if (twipRect2.containsPoint(pt2))
					{
						return reportObjectInstance;
					}
				}
				result = null;
			}
			else
			{
				GridObjectInstance gridObjectInstance = olapInstance.GridObjectInstance;
				TwipRect twipRect3 = new TwipRect(gridObjectInstance.Offset, gridObjectInstance.Size);
				if (twipRect3.containsPoint(twipPoint))
				{
					result = ReportObjectHitTest.hitTestInGrid(twipPoint, gridObjectInstance);
				}
				else
				{
					result = null;
				}
			}
			return result;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00005954 File Offset: 0x00004954
		private static ReportObjectInstance hitTestInGrid(TwipPoint pt, GridObjectInstance gridInstance)
		{
			TwipPoint pt2 = new TwipPoint(pt);
			pt2.X -= gridInstance.Offset.X;
			pt2.Y -= gridInstance.Offset.Y;
			ReportObjectInstances reportObjectInstances = gridInstance.ReportObjectInstances;
			for (int i = reportObjectInstances.Count - 1; i >= 0; i--)
			{
				ReportObjectInstance reportObjectInstance = reportObjectInstances[i];
				TwipRect twipRect = new TwipRect(reportObjectInstance.Offset, reportObjectInstance.Size);
				if (twipRect.containsPoint(pt2))
				{
					return reportObjectInstance;
				}
			}
			return null;
		}
	}
}
