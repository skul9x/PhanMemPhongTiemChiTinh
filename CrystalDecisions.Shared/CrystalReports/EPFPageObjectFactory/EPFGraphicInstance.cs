using System;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001DB RID: 475
	internal class EPFGraphicInstance : EPFReportObjectInstance
	{
		// Token: 0x06000A58 RID: 2648 RVA: 0x000269BC File Offset: 0x000259BC
		internal EPFGraphicInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.BlobFieldObjectInstance;
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x000269D0 File Offset: 0x000259D0
		internal override bool load(TSLVReader tslvReader, PageObjectFactory factory)
		{
			bool flag = base.load(tslvReader, factory);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				if (tslvReader.UnreadBytesForCurRec() > 0)
				{
					flag = base.loadToolTip(tslvReader);
					if (flag)
					{
						return flag;
					}
					flag = base.loadHyperLink(tslvReader);
					if (flag)
					{
						return flag;
					}
				}
				if (base.HasReportPartBookmark || base.HasReportPartDrillDown)
				{
					flag = base.loadReportPartBookmark(tslvReader, factory);
					if (flag)
					{
						return flag;
					}
				}
				result = flag;
			}
			return result;
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x00026A68 File Offset: 0x00025A68
		internal override ReportObjectInstance getObjectInstance()
		{
			BlobFieldObjectInstance blobFieldObjectInstance = new BlobFieldObjectInstance();
			this.getInstanceProperties(blobFieldObjectInstance);
			return blobFieldObjectInstance;
		}
	}
}
