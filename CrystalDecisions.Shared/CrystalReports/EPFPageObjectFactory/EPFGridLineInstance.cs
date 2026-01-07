using System;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001DC RID: 476
	internal class EPFGridLineInstance
	{
		// Token: 0x06000A5B RID: 2651 RVA: 0x00026A8C File Offset: 0x00025A8C
		internal EPFGridLineInstance()
		{
			this.m_Start.X = 0;
			this.m_Start.Y = 0;
			this.m_End.X = 0;
			this.m_End.Y = 0;
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x00026ADC File Offset: 0x00025ADC
		internal LineObjectInstance getGridLine(EPFGridObjectInstance EPFGridInstance)
		{
			LineObjectInstance lineObjectInstance = new LineObjectInstance();
			TwipPoint twipPoint;
			twipPoint.X = this.m_Start.X - EPFGridInstance.OffsetInSection.X;
			twipPoint.Y = this.m_Start.Y - EPFGridInstance.OffsetInSection.Y;
			lineObjectInstance.TopLeft = twipPoint;
			twipPoint.X = this.m_End.X - EPFGridInstance.OffsetInSection.X;
			twipPoint.Y = this.m_End.Y - EPFGridInstance.OffsetInSection.Y;
			lineObjectInstance.BottomRight = twipPoint;
			lineObjectInstance.LineColor = this.m_GridLine.GridColor;
			lineObjectInstance.LineStyle = this.m_GridLine.LineStyle;
			return lineObjectInstance;
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x00026BA4 File Offset: 0x00025BA4
		internal bool load(TSLVReader tslvReader, PageObjectFactory factory)
		{
			bool flag = false;
			this.m_Start = tslvReader.ReadTwipPoint(ref flag);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				this.m_End = tslvReader.ReadTwipPoint(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					short index = tslvReader.Read8_16(ref flag);
					if (flag)
					{
						result = flag;
					}
					else
					{
						this.m_GridLine = factory.getNthGridLine((int)index);
						result = flag;
					}
				}
			}
			return result;
		}

		// Token: 0x04001133 RID: 4403
		private TwipPoint m_Start;

		// Token: 0x04001134 RID: 4404
		private TwipPoint m_End;

		// Token: 0x04001135 RID: 4405
		private GridLine m_GridLine = null;
	}
}
