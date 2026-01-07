using System;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001D5 RID: 469
	internal class EPFBlobFieldObjectInstance : EPFImageObjectInstance
	{
		// Token: 0x06000A46 RID: 2630 RVA: 0x00025DBB File Offset: 0x00024DBB
		internal EPFBlobFieldObjectInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.BlobFieldObjectInstance;
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x00025DD0 File Offset: 0x00024DD0
		internal override ReportObjectInstance getObjectInstance()
		{
			BlobFieldObjectInstance blobFieldObjectInstance = new BlobFieldObjectInstance();
			this.getInstanceProperties(blobFieldObjectInstance);
			return blobFieldObjectInstance;
		}
	}
}
