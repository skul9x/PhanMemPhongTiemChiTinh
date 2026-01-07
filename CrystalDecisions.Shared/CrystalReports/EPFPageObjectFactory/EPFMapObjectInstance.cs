using System;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001E5 RID: 485
	internal class EPFMapObjectInstance : EPFImageObjectInstance
	{
		// Token: 0x06000A84 RID: 2692 RVA: 0x000275F8 File Offset: 0x000265F8
		internal EPFMapObjectInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.MapObjectInstance;
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x0002760C File Offset: 0x0002660C
		internal override ReportObjectInstance getObjectInstance()
		{
			MapObjectInstance mapObjectInstance = new MapObjectInstance();
			this.getInstanceProperties(mapObjectInstance);
			mapObjectInstance.GraphType = ((MapObject)this.m_ReportObject).GraphType;
			return mapObjectInstance;
		}
	}
}
