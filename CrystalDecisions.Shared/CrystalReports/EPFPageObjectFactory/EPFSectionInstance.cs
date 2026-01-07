using System;
using System.Drawing;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001EE RID: 494
	internal class EPFSectionInstance
	{
		// Token: 0x06000AC8 RID: 2760 RVA: 0x00028258 File Offset: 0x00027258
		private AreaSectionKind ConvertSectionKind(EPFSectionInstance.InternalSectionKind sectionKind)
		{
			if (sectionKind <= EPFSectionInstance.InternalSectionKind.ReportFooter)
			{
				switch (sectionKind)
				{
				case EPFSectionInstance.InternalSectionKind.GroupHeader:
					return AreaSectionKind.GroupHeader;
				case EPFSectionInstance.InternalSectionKind.GroupFooter:
					return AreaSectionKind.GroupFooter;
				case (EPFSectionInstance.InternalSectionKind)3:
					break;
				case EPFSectionInstance.InternalSectionKind.ReportHeader:
					return AreaSectionKind.ReportHeader;
				default:
					if (sectionKind == EPFSectionInstance.InternalSectionKind.ReportFooter)
					{
						return AreaSectionKind.ReportFooter;
					}
					break;
				}
			}
			else
			{
				if (sectionKind == EPFSectionInstance.InternalSectionKind.PageHeader)
				{
					return AreaSectionKind.PageHeader;
				}
				if (sectionKind == EPFSectionInstance.InternalSectionKind.PageFooter)
				{
					return AreaSectionKind.PageFooter;
				}
				if (sectionKind == EPFSectionInstance.InternalSectionKind.Detail)
				{
					return AreaSectionKind.Detail;
				}
			}
			return AreaSectionKind.Detail;
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x000282BC File Offset: 0x000272BC
		internal EPFSectionInstance()
		{
			this.m_OffsetInPage.X = 0;
			this.m_OffsetInPage.Y = 0;
			this.m_Size.Width = 0;
			this.m_Size.Height = 0;
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000ACA RID: 2762 RVA: 0x0002832C File Offset: 0x0002732C
		internal EPFReportObjectInstances ReportObjectInstances
		{
			get
			{
				return this.m_ReportObjects;
			}
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x00028344 File Offset: 0x00027344
		internal void getSectionProperties(SectionInstance section)
		{
			section.BackColor = this.m_BackColor;
			section.OffsetInPage = this.m_OffsetInPage;
			section.Size = this.m_Size;
			section.Kind = this.m_Kind;
			section.TotallerNodeID = this.m_TotallerNodeID;
			section.IsUnderlaySection = this.m_isUnderlay;
			section.SectionName = this.m_SectionName;
			section.OptionsInstance = this.m_OptionsInstance;
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x000283BC File Offset: 0x000273BC
		internal bool load(TSLVReader tslvReader, PageObjectFactory factory)
		{
			bool flag = false;
			this.m_OffsetInPage = tslvReader.ReadTwipPoint(ref flag);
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
						byte b = tslvReader.ReadByte(ref flag);
						if (flag)
						{
							result = flag;
						}
						else
						{
							this.m_Kind = this.ConvertSectionKind((EPFSectionInstance.InternalSectionKind)(b & 127));
							this.m_isUnderlay = ((b & 128) != 0);
							if (this.m_Kind == AreaSectionKind.GroupFooter || this.m_Kind == AreaSectionKind.GroupHeader)
							{
								short num2 = tslvReader.Read8_16(ref flag);
								if (flag)
								{
									return flag;
								}
								short num3 = (short)factory.getCurReport().TotallerNodeIDs.Count;
								if (num2 >= 0 && num2 < num3)
								{
									this.m_TotallerNodeID = factory.getCurReport().TotallerNodeIDs[(int)num2];
								}
							}
							if (tslvReader.UnreadBytesForCurRec() > 0)
							{
								short num2 = tslvReader.Read8_16(ref flag);
								if (flag)
								{
									return flag;
								}
								EPFSectionObject nthSectionObject = factory.getCurReport().getNthSectionObject((int)num2);
								if (nthSectionObject != null)
								{
									this.m_SectionName = nthSectionObject.SectionName;
								}
							}
							if (tslvReader.UnreadBytesForCurRec() > 0)
							{
								short num2 = tslvReader.Read8_16(ref flag);
								if (flag)
								{
									return flag;
								}
								this.m_OptionsInstance = factory.getNthSectionOptionsInstance((int)num2);
							}
							result = flag;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0400117F RID: 4479
		private Color m_BackColor;

		// Token: 0x04001180 RID: 4480
		private TwipPoint m_OffsetInPage;

		// Token: 0x04001181 RID: 4481
		private TwipSize m_Size;

		// Token: 0x04001182 RID: 4482
		private AreaSectionKind m_Kind;

		// Token: 0x04001183 RID: 4483
		private TotallerNodeID m_TotallerNodeID = null;

		// Token: 0x04001184 RID: 4484
		private bool m_isUnderlay = false;

		// Token: 0x04001185 RID: 4485
		private string m_SectionName = null;

		// Token: 0x04001186 RID: 4486
		private SectionOptionsInstance m_OptionsInstance = null;

		// Token: 0x04001187 RID: 4487
		private EPFReportObjectInstances m_ReportObjects = new EPFReportObjectInstances();

		// Token: 0x020001EF RID: 495
		private enum InternalSectionKind
		{
			// Token: 0x04001189 RID: 4489
			Undefined,
			// Token: 0x0400118A RID: 4490
			GroupHeader,
			// Token: 0x0400118B RID: 4491
			GroupFooter,
			// Token: 0x0400118C RID: 4492
			ReportHeader = 4,
			// Token: 0x0400118D RID: 4493
			ReportFooter = 8,
			// Token: 0x0400118E RID: 4494
			PageHeader = 16,
			// Token: 0x0400118F RID: 4495
			PageFooter = 32,
			// Token: 0x04001190 RID: 4496
			Detail = 64
		}
	}
}
