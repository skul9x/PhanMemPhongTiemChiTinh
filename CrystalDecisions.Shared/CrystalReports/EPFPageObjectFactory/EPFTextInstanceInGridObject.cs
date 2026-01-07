using System;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001F3 RID: 499
	internal class EPFTextInstanceInGridObject : EPFTextObjectInstance
	{
		// Token: 0x06000ADB RID: 2779 RVA: 0x00028BBA File Offset: 0x00027BBA
		internal EPFTextInstanceInGridObject()
		{
			this.m_Kind = ReportObjectInstanceKind.TextInstanceInGridObject;
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x00028BDC File Offset: 0x00027BDC
		internal ReportObjectInstance getTextInstanceInGrid(EPFReportObjectInstance EPFGridInstance)
		{
			TextInstanceInGridObject textInstanceInGridObject;
			if (this.m_ReportObject is FieldObject)
			{
				textInstanceInGridObject = new TextFieldInstanceInGridObject();
			}
			else
			{
				textInstanceInGridObject = new TextInstanceInGridObject();
			}
			this.getInstanceProperties(textInstanceInGridObject);
			textInstanceInGridObject.RowNumber = this.m_RowN;
			textInstanceInGridObject.ColumnNumber = this.m_ColumnN;
			TwipPoint offset;
			offset.X = this.m_OffsetInSection.X - EPFGridInstance.OffsetInSection.X;
			offset.Y = this.m_OffsetInSection.Y - EPFGridInstance.OffsetInSection.Y;
			textInstanceInGridObject.Offset = offset;
			return textInstanceInGridObject;
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x00028C78 File Offset: 0x00027C78
		internal bool loadTextinGrid(TSLVReader tslvReader, PageObjectFactory factory)
		{
			bool flag = false;
			this.factoryReference = factory;
			flag = base.load(tslvReader, factory);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				this.m_StartLineN = tslvReader.Read8_16(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					this.m_EndLineN = tslvReader.Read8_16(ref flag);
					if (flag)
					{
						result = flag;
					}
					else
					{
						this.m_RowN = tslvReader.Read8_16(ref flag);
						if (flag)
						{
							result = flag;
						}
						else
						{
							this.m_ColumnN = tslvReader.Read8_16(ref flag);
							if (flag)
							{
								result = flag;
							}
							else
							{
								flag = base.loadToolTip(tslvReader);
								if (flag)
								{
									result = flag;
								}
								else
								{
									flag = base.loadHyperLink(tslvReader);
									if (flag)
									{
										result = flag;
									}
									else
									{
										if (tslvReader.UnreadBytesForCurRec() > 0)
										{
											this.m_YStartOffset = tslvReader.Read16_32(ref flag);
											if (flag)
											{
												return flag;
											}
										}
										bool flag2 = false;
										flag = base.loadFlags(tslvReader, out flag2);
										if (flag)
										{
											result = flag;
										}
										else
										{
											if (flag2)
											{
												flag = base.loadRawData(tslvReader);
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
									}
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0400119E RID: 4510
		private short m_RowN = 0;

		// Token: 0x0400119F RID: 4511
		private short m_ColumnN = 0;
	}
}
