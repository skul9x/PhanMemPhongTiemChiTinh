using System;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001DA RID: 474
	internal class EPFFieldInstanceInGridObject : EPFFieldObjectInstance
	{
		// Token: 0x06000A55 RID: 2645 RVA: 0x00026699 File Offset: 0x00025699
		internal EPFFieldInstanceInGridObject()
		{
			this.m_Kind = ReportObjectInstanceKind.FieldInstanceInGridObject;
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x000266BC File Offset: 0x000256BC
		internal ReportObjectInstance getFieldInstanceInGrid(EPFReportObjectInstance EPFGridInstance)
		{
			TwipPoint offset;
			offset.X = this.m_OffsetInSection.X - EPFGridInstance.OffsetInSection.X;
			offset.Y = this.m_OffsetInSection.Y - EPFGridInstance.OffsetInSection.Y;
			FieldObjectInstance fieldObjectInstance;
			if (!this.m_FieldIsNumeric)
			{
				fieldObjectInstance = new FieldInstanceInGridObject
				{
					RowNumber = this.m_RowN,
					ColumnNumber = this.m_ColumnN
				};
			}
			else
			{
				fieldObjectInstance = new NumericFieldInstanceInGridObject
				{
					RowNumber = (int)this.m_RowN,
					ColumnNumber = (int)this.m_ColumnN
				};
			}
			this.getInstanceProperties(fieldObjectInstance);
			fieldObjectInstance.Offset = offset;
			return fieldObjectInstance;
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x00026774 File Offset: 0x00025774
		internal bool loadFieldinGrid(TSLVReader tslvReader, PageObjectFactory factory)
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
				short index = tslvReader.Read8_16(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					this.m_FieldFormat = factory.getNthFieldFormat((int)index);
					index = tslvReader.Read8_16(ref flag);
					if (flag)
					{
						result = flag;
					}
					else
					{
						this.m_FontColor = factory.getNthFontColour((int)index);
						this.m_nLines = (int)((short)tslvReader.ReadUInt16(ref flag));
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
								this.m_LeftAlignFixedLeft = ((b & 1) != 0);
								this.m_RightAlignFixedRight = ((b & 2) != 0);
								this.m_FieldIsNumeric = ((b & 4) != 0);
								this.m_FieldHasRawValue = ((b & 8) != 0);
								if (this.m_FieldIsNumeric)
								{
									flag = base.loadNumericFieldAttributes(tslvReader);
									if (flag)
									{
										return flag;
									}
								}
								if (this.m_nLines > 0)
								{
									for (int i = 0; i < this.m_nLines; i++)
									{
										string value = tslvReader.ReadString(ref flag);
										if (flag)
										{
											return flag;
										}
										this.m_TextLines.Add(value);
									}
								}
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
												if (this.m_FieldHasRawValue)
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
			}
			return result;
		}

		// Token: 0x04001131 RID: 4401
		private short m_RowN = 0;

		// Token: 0x04001132 RID: 4402
		private short m_ColumnN = 0;
	}
}
