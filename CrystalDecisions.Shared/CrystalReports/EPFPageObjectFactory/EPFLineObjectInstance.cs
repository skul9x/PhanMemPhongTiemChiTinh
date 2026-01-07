using System;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001D6 RID: 470
	internal class EPFLineObjectInstance
	{
		// Token: 0x06000A48 RID: 2632 RVA: 0x00025DF1 File Offset: 0x00024DF1
		internal EPFLineObjectInstance()
		{
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x00025E14 File Offset: 0x00024E14
		internal LineObjectInstance getLineInstance()
		{
			LineObjectInstance lineObjectInstance = new LineObjectInstance();
			lineObjectInstance.TopLeft = this.m_TopLeftOffsetInPage;
			lineObjectInstance.BottomRight = this.m_BottomRightOffsetInPage;
			lineObjectInstance.LineColor = this.m_Adornment.ForeColor;
			LineObject lineObject = (LineObject)this.m_ReportObject;
			if (lineObject.IsHoriz)
			{
				lineObjectInstance.LineStyle = this.m_Adornment.TopEdgeStyle;
			}
			else
			{
				lineObjectInstance.LineStyle = this.m_Adornment.LeftEdgeStyle;
			}
			lineObjectInstance.LineWidth = this.m_Adornment.LineWidth;
			lineObjectInstance.ObjectName = this.m_ReportObject.ObjectName;
			lineObjectInstance.StyleSheetName = this.m_ObjectFormat.StyleSheetName;
			return lineObjectInstance;
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00025ED0 File Offset: 0x00024ED0
		internal virtual bool load(TSLVReader tslvReader, PageObjectFactory factory)
		{
			bool flag = false;
			this.m_TopLeftOffsetInPage = tslvReader.ReadTwipPoint(ref flag);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				this.m_BottomRightOffsetInPage = tslvReader.ReadTwipPoint(ref flag);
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
						this.m_ReportObject = factory.getCurReport().getNthReportObject((int)index);
						index = tslvReader.Read8_16(ref flag);
						if (flag)
						{
							result = flag;
						}
						else
						{
							this.m_ObjectFormat = factory.getNthObjectFormat((int)index);
							index = tslvReader.Read8_16(ref flag);
							if (flag)
							{
								result = flag;
							}
							else
							{
								this.m_Adornment = factory.getNthAdornment((int)index);
								result = flag;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x04001117 RID: 4375
		protected TwipPoint m_TopLeftOffsetInPage;

		// Token: 0x04001118 RID: 4376
		protected TwipPoint m_BottomRightOffsetInPage;

		// Token: 0x04001119 RID: 4377
		protected ReportObject m_ReportObject = null;

		// Token: 0x0400111A RID: 4378
		protected ObjectFormat m_ObjectFormat = null;

		// Token: 0x0400111B RID: 4379
		protected Adornment m_Adornment = null;
	}
}
