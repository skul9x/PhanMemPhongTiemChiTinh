using System;
using System.Drawing;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001DF RID: 479
	internal class EPFGridRowColumnArea
	{
		// Token: 0x06000A68 RID: 2664 RVA: 0x00026D90 File Offset: 0x00025D90
		internal EPFGridRowColumnArea()
		{
			this.m_OffsetInSection.X = 0;
			this.m_OffsetInSection.Y = 0;
			this.m_Size.Width = 0;
			this.m_Size.Height = 0;
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00026DEC File Offset: 0x00025DEC
		internal virtual GridRowColumnArea getGridArea(EPFGridObjectInstance EPFGridInstance)
		{
			GridRowColumnArea gridRowColumnArea = new GridRowColumnArea();
			TwipPoint offset;
			offset.X = this.m_OffsetInSection.X - EPFGridInstance.OffsetInSection.X;
			offset.Y = this.m_OffsetInSection.Y - EPFGridInstance.OffsetInSection.Y;
			gridRowColumnArea.Offset = offset;
			gridRowColumnArea.Size = this.m_Size;
			gridRowColumnArea.BackColor = this.m_BackColor;
			gridRowColumnArea.IsForRow = this.m_ForRow;
			gridRowColumnArea.GrandTotal = this.m_GrandTotal;
			gridRowColumnArea.RowOrColumnNumber = this.m_RowOrColumnNumber;
			return gridRowColumnArea;
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x00026E8C File Offset: 0x00025E8C
		internal virtual bool loadGridRowColumnArea(TSLVReader tslvReader, bool isRow)
		{
			this.m_ForRow = isRow;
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
					uint num = tslvReader.ReadUInt32(ref flag);
					if (flag)
					{
						result = flag;
					}
					else
					{
						if ((num ^ 4294967295U) == 0U)
						{
							this.m_BackColor = Color.Transparent;
						}
						else
						{
							byte red = (byte)(num & 255U);
							num >>= 8;
							byte green = (byte)(num & 255U);
							num >>= 8;
							byte blue = (byte)(num & 255U);
							this.m_BackColor = Color.FromArgb((int)red, (int)green, (int)blue);
						}
						this.m_RowOrColumnNumber = tslvReader.Read8_16(ref flag);
						if (flag)
						{
							result = flag;
						}
						else
						{
							this.m_GrandTotal = false;
							if (tslvReader.UnreadBytesForCurRec() > 0)
							{
								byte b = tslvReader.ReadByte(ref flag);
								this.m_GrandTotal = ((b & 1) != 0);
							}
							result = flag;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0400113A RID: 4410
		protected TwipPoint m_OffsetInSection;

		// Token: 0x0400113B RID: 4411
		protected TwipSize m_Size;

		// Token: 0x0400113C RID: 4412
		protected Color m_BackColor;

		// Token: 0x0400113D RID: 4413
		protected bool m_ForRow = true;

		// Token: 0x0400113E RID: 4414
		protected bool m_GrandTotal = false;

		// Token: 0x0400113F RID: 4415
		protected short m_RowOrColumnNumber = 0;
	}
}
