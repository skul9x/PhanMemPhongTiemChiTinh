using System;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001E7 RID: 487
	internal class EPFOleObjectInstance : EPFImageObjectInstance
	{
		// Token: 0x06000A89 RID: 2697 RVA: 0x000276FF File Offset: 0x000266FF
		internal EPFOleObjectInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.OleObjectInstance;
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00027714 File Offset: 0x00026714
		internal override ReportObjectInstance getObjectInstance()
		{
			OleObjectInstance oleObjectInstance = new OleObjectInstance();
			this.getInstanceProperties(oleObjectInstance);
			return oleObjectInstance;
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00027738 File Offset: 0x00026738
		internal override bool loadOleImageFlagsIfNeeded(TSLVReader tslvReader)
		{
			bool flag = false;
			if (tslvReader.UnreadBytesForCurRec() > 0)
			{
				tslvReader.ReadInt16(ref flag);
				if (flag)
				{
					return flag;
				}
			}
			return flag;
		}
	}
}
