using System;
using System.Drawing;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001E1 RID: 481
	internal class EPFGridRowColumnLabel : EPFGridRowColumnArea
	{
		// Token: 0x06000A70 RID: 2672 RVA: 0x00027031 File Offset: 0x00026031
		internal EPFGridRowColumnLabel()
		{
			this.m_ForRow = false;
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x00027068 File Offset: 0x00026068
		internal override GridRowColumnArea getGridArea(EPFGridObjectInstance EPFGridInstance)
		{
			GridRowColumnLabel gridRowColumnLabel = new GridRowColumnLabel();
			TwipPoint offset;
			offset.X = this.m_OffsetInSection.X - EPFGridInstance.OffsetInSection.X;
			offset.Y = this.m_OffsetInSection.Y - EPFGridInstance.OffsetInSection.Y;
			gridRowColumnLabel.Offset = offset;
			gridRowColumnLabel.Size = this.m_Size;
			gridRowColumnLabel.BackColor = this.m_BackColor;
			gridRowColumnLabel.IsForRow = this.m_ForRow;
			gridRowColumnLabel.GrandTotal = this.m_GrandTotal;
			gridRowColumnLabel.RowOrColumnNumber = this.m_RowOrColumnNumber;
			gridRowColumnLabel.StartRowN = this.m_StartRowN;
			gridRowColumnLabel.EndRowN = this.m_EndRowN;
			gridRowColumnLabel.StartColumnN = this.m_StartColumnN;
			gridRowColumnLabel.EndColumnN = this.m_EndColumnN;
			gridRowColumnLabel.EmptyText = this.m_EmptyText;
			return gridRowColumnLabel;
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x00027148 File Offset: 0x00026148
		internal virtual bool loadGridLabelArea(TSLVReader tslvReader)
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
						this.m_StartRowN = tslvReader.Read8_16(ref flag);
						if (flag)
						{
							result = flag;
						}
						else
						{
							this.m_StartColumnN = tslvReader.Read8_16(ref flag);
							if (flag)
							{
								result = flag;
							}
							else
							{
								this.m_EndRowN = tslvReader.Read8_16(ref flag);
								if (flag)
								{
									result = flag;
								}
								else
								{
									this.m_EndColumnN = tslvReader.Read8_16(ref flag);
									if (flag)
									{
										result = flag;
									}
									else
									{
										byte b = 0;
										if (tslvReader.UnreadBytesForCurRec() > 0)
										{
											b = tslvReader.ReadByte(ref flag);
											if (flag)
											{
												return flag;
											}
										}
										this.m_ForRow = ((b & 1) != 0);
										this.m_EmptyText = ((b & 4) != 0);
										result = flag;
									}
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x04001141 RID: 4417
		private short m_StartRowN = 0;

		// Token: 0x04001142 RID: 4418
		private short m_EndRowN = 0;

		// Token: 0x04001143 RID: 4419
		private short m_StartColumnN = 0;

		// Token: 0x04001144 RID: 4420
		private short m_EndColumnN = 0;

		// Token: 0x04001145 RID: 4421
		private bool m_EmptyText = false;
	}
}
