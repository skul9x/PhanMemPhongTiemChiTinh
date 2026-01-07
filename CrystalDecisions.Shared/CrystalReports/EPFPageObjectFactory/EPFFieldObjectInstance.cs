using System;
using System.Collections;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001D9 RID: 473
	internal class EPFFieldObjectInstance : EPFReportObjectInstance
	{
		// Token: 0x06000A50 RID: 2640 RVA: 0x00026144 File Offset: 0x00025144
		internal EPFFieldObjectInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.FieldObjectInstance;
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x000261E4 File Offset: 0x000251E4
		internal override void getInstanceProperties(ReportObjectInstance instance)
		{
			base.getInstanceProperties(instance);
			FieldObjectInstance fieldObjectInstance = instance as FieldObjectInstance;
			if (fieldObjectInstance != null)
			{
				if (fieldObjectInstance.IsFieldNumeric)
				{
					NumericFieldObjectInstance numericFieldObjectInstance = (NumericFieldObjectInstance)fieldObjectInstance;
					numericFieldObjectInstance.FixedLeft = this.m_FixedLeft;
					numericFieldObjectInstance.FixedLeftReserve = this.m_FixedLeftReserve;
					numericFieldObjectInstance.FixedRight = this.m_FixedRight;
					numericFieldObjectInstance.FixedRightReserve = this.m_FixedRightReserve;
					numericFieldObjectInstance.LeftFill = this.m_LeftFill;
					numericFieldObjectInstance.RightFill = this.m_RightFill;
					numericFieldObjectInstance.Prefix = this.m_Prefix;
					numericFieldObjectInstance.PrefixReserve = this.m_PrefixReserve;
					numericFieldObjectInstance.Suffix = this.m_Suffix;
					numericFieldObjectInstance.SuffixReserve = this.m_SuffixReserve;
				}
				fieldObjectInstance.FontColor = this.m_FontColor;
				fieldObjectInstance.FieldFormat = this.m_FieldFormat;
				fieldObjectInstance.LeftAlignFixedLeft = this.m_LeftAlignFixedLeft;
				fieldObjectInstance.RightAlignFixedRight = this.m_RightAlignFixedRight;
				fieldObjectInstance.IsFieldNumeric = this.m_FieldIsNumeric;
				fieldObjectInstance.FieldHasRawValue = this.m_FieldHasRawValue;
				fieldObjectInstance.AllowClipping = this.m_AllowClipping;
				fieldObjectInstance.TextLines = this.m_TextLines;
			}
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x00026314 File Offset: 0x00025314
		internal override ReportObjectInstance getObjectInstance()
		{
			FieldObjectInstance fieldObjectInstance;
			if (this.m_FieldIsNumeric)
			{
				fieldObjectInstance = new NumericFieldObjectInstance();
			}
			else
			{
				fieldObjectInstance = new FieldObjectInstance();
			}
			this.getInstanceProperties(fieldObjectInstance);
			return fieldObjectInstance;
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x0002634C File Offset: 0x0002534C
		internal bool loadFieldInstance(TSLVReader tslvReader, PageObjectFactory factory)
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
								this.m_AllowClipping = ((b & 16) != 0);
								if (this.m_FieldIsNumeric)
								{
									flag = this.loadNumericFieldAttributes(tslvReader);
									if (flag)
									{
										return flag;
									}
								}
								if (this.m_nLines > 0)
								{
									for (int i = 0; i < this.m_nLines; i++)
									{
										string text = tslvReader.ReadString(ref flag);
										if (flag)
										{
											return flag;
										}
										if (text != null && text.Length > 0)
										{
											this.m_TextLines.Add(text);
										}
									}
								}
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
			return result;
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x00026580 File Offset: 0x00025580
		internal bool loadNumericFieldAttributes(TSLVReader tslvReader)
		{
			bool flag = false;
			this.m_Prefix = tslvReader.ReadString(ref flag);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				this.m_PrefixReserve = tslvReader.ReadString(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					this.m_Suffix = tslvReader.ReadString(ref flag);
					if (flag)
					{
						result = flag;
					}
					else
					{
						this.m_SuffixReserve = tslvReader.ReadString(ref flag);
						if (flag)
						{
							result = flag;
						}
						else
						{
							this.m_FixedLeft = tslvReader.ReadString(ref flag);
							if (flag)
							{
								result = flag;
							}
							else
							{
								this.m_FixedLeftReserve = tslvReader.ReadString(ref flag);
								if (flag)
								{
									result = flag;
								}
								else
								{
									this.m_FixedRight = tslvReader.ReadString(ref flag);
									if (flag)
									{
										result = flag;
									}
									else
									{
										this.m_FixedRightReserve = tslvReader.ReadString(ref flag);
										if (flag)
										{
											result = flag;
										}
										else
										{
											this.m_LeftFill = tslvReader.ReadString(ref flag);
											if (flag)
											{
												result = flag;
											}
											else
											{
												this.m_RightFill = tslvReader.ReadString(ref flag);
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

		// Token: 0x0400111E RID: 4382
		protected FontColor m_FontColor = null;

		// Token: 0x0400111F RID: 4383
		protected FieldFormat m_FieldFormat = null;

		// Token: 0x04001120 RID: 4384
		protected bool m_LeftAlignFixedLeft = true;

		// Token: 0x04001121 RID: 4385
		protected bool m_RightAlignFixedRight = false;

		// Token: 0x04001122 RID: 4386
		protected bool m_FieldIsNumeric = false;

		// Token: 0x04001123 RID: 4387
		protected bool m_FieldHasRawValue = false;

		// Token: 0x04001124 RID: 4388
		protected bool m_AllowClipping = false;

		// Token: 0x04001125 RID: 4389
		protected string m_FixedLeft = null;

		// Token: 0x04001126 RID: 4390
		protected string m_FixedLeftReserve = null;

		// Token: 0x04001127 RID: 4391
		protected string m_FixedRight = null;

		// Token: 0x04001128 RID: 4392
		protected string m_FixedRightReserve = null;

		// Token: 0x04001129 RID: 4393
		protected string m_LeftFill = null;

		// Token: 0x0400112A RID: 4394
		protected string m_RightFill = null;

		// Token: 0x0400112B RID: 4395
		protected string m_Prefix = null;

		// Token: 0x0400112C RID: 4396
		protected string m_PrefixReserve = null;

		// Token: 0x0400112D RID: 4397
		protected string m_Suffix = null;

		// Token: 0x0400112E RID: 4398
		protected string m_SuffixReserve = null;

		// Token: 0x0400112F RID: 4399
		protected int m_nLines;

		// Token: 0x04001130 RID: 4400
		protected ArrayList m_TextLines = new ArrayList();
	}
}
