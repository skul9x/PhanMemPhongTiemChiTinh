using System;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001F2 RID: 498
	internal class EPFTextObjectInstance : EPFReportObjectInstance
	{
		// Token: 0x06000AD5 RID: 2773 RVA: 0x0002890F File Offset: 0x0002790F
		internal EPFTextObjectInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.TextObjectInstance;
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000AD6 RID: 2774 RVA: 0x00028948 File Offset: 0x00027948
		internal Paragraphs Paragraphs
		{
			get
			{
				return this.m_Paragraphs;
			}
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x00028960 File Offset: 0x00027960
		internal override void getInstanceProperties(ReportObjectInstance instance)
		{
			base.getInstanceProperties(instance);
			TextObjectInstance textObjectInstance = instance as TextObjectInstance;
			if (textObjectInstance != null)
			{
				textObjectInstance.StartLineN = this.m_StartLineN;
				textObjectInstance.EndLineN = this.m_EndLineN;
				textObjectInstance.YStartOffset = this.m_YStartOffset;
				for (int i = 0; i < this.m_Paragraphs.Count; i++)
				{
					textObjectInstance.Paragraphs.Add(this.m_Paragraphs[i]);
				}
				if (this.factoryReference != null)
				{
					textObjectInstance.UsingTabUnits = this.factoryReference.m_textObjectsUsingTabUnits;
				}
			}
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x00028A00 File Offset: 0x00027A00
		internal override ReportObjectInstance getObjectInstance()
		{
			TextObjectInstance textObjectInstance;
			if (this.m_ReportObject is FieldObject)
			{
				textObjectInstance = new TextFieldObjectInstance();
			}
			else
			{
				textObjectInstance = new TextObjectInstance();
			}
			this.getInstanceProperties(textObjectInstance);
			return textObjectInstance;
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x00028A40 File Offset: 0x00027A40
		internal bool loadTextInstance(TSLVReader tslvReader, PageObjectFactory factory)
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
								flag = this.loadFlags(tslvReader, out flag2);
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
			return result;
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x00028B70 File Offset: 0x00027B70
		internal bool loadFlags(TSLVReader tslvReader, out bool bHasRawValue)
		{
			bHasRawValue = false;
			bool flag = false;
			if (tslvReader.UnreadBytesForCurRec() > 0)
			{
				byte b = tslvReader.ReadByte(ref flag);
				if (flag)
				{
					return flag;
				}
				bHasRawValue = ((b & 1) != 0);
			}
			return flag;
		}

		// Token: 0x04001199 RID: 4505
		protected short m_StartLineN = 0;

		// Token: 0x0400119A RID: 4506
		protected short m_EndLineN = 0;

		// Token: 0x0400119B RID: 4507
		protected int m_YStartOffset = 0;

		// Token: 0x0400119C RID: 4508
		protected PageObjectFactory factoryReference = null;

		// Token: 0x0400119D RID: 4509
		protected Paragraphs m_Paragraphs = new Paragraphs();
	}
}
