using System;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001D7 RID: 471
	internal class EPFBoxObjectInstance : EPFLineObjectInstance
	{
		// Token: 0x06000A4B RID: 2635 RVA: 0x00025F87 File Offset: 0x00024F87
		internal EPFBoxObjectInstance()
		{
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x00025FA0 File Offset: 0x00024FA0
		internal BoxObjectInstance getBoxInstance()
		{
			return new BoxObjectInstance
			{
				TopLeft = this.m_TopLeftOffsetInPage,
				BottomRight = this.m_BottomRightOffsetInPage,
				LineColor = this.m_Adornment.ForeColor,
				LineStyle = this.m_Adornment.LeftEdgeStyle,
				LineWidth = this.m_Adornment.LineWidth,
				ObjectName = this.m_ReportObject.ObjectName,
				StyleSheetName = this.m_ObjectFormat.StyleSheetName,
				TopClosed = this.m_TopClosed,
				BottomClosed = this.m_BottomClosed,
				FillColor = this.m_Adornment.BackColor,
				CornerEllipseWidth = this.m_Adornment.CornerEllipse.Width,
				CornerEllipseHeight = this.m_Adornment.CornerEllipse.Height,
				HasDropShadow = this.m_Adornment.DropShadow
			};
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x0002609C File Offset: 0x0002509C
		internal override bool load(TSLVReader tslvReader, PageObjectFactory factory)
		{
			bool flag = false;
			flag = base.load(tslvReader, factory);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				byte b = tslvReader.ReadByte(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					this.m_TopClosed = ((b & 1) != 0);
					this.m_BottomClosed = ((b & 2) != 0);
					result = flag;
				}
			}
			return result;
		}

		// Token: 0x0400111C RID: 4380
		private bool m_TopClosed = false;

		// Token: 0x0400111D RID: 4381
		private bool m_BottomClosed = false;
	}
}
