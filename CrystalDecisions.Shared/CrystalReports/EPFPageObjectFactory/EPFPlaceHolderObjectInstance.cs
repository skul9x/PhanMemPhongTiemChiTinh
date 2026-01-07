using System;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001E9 RID: 489
	internal class EPFPlaceHolderObjectInstance : EPFReportObjectInstance
	{
		// Token: 0x06000A94 RID: 2708 RVA: 0x00027AE9 File Offset: 0x00026AE9
		internal EPFPlaceHolderObjectInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.PlaceHolderObjectInstance;
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00027AFC File Offset: 0x00026AFC
		internal override ReportObjectInstance getObjectInstance()
		{
			PlaceHolderObjectInstance placeHolderObjectInstance = new PlaceHolderObjectInstance();
			base.getInstanceProperties(placeHolderObjectInstance);
			return placeHolderObjectInstance;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00027B20 File Offset: 0x00026B20
		internal bool loadPlaceHolder(TSLVReader tslvReader)
		{
			bool flag = false;
			this.m_OffsetInSection = tslvReader.ReadTwipPoint(ref flag);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				this.m_Size = tslvReader.ReadTwipSize(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					if (tslvReader.UnreadBytesForCurRec() > 0)
					{
						this.m_ToolTip = tslvReader.ReadString(ref flag);
					}
					result = flag;
				}
			}
			return result;
		}
	}
}
