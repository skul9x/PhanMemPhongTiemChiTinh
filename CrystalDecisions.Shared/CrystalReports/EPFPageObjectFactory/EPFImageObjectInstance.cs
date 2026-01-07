using System;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001D4 RID: 468
	internal class EPFImageObjectInstance : EPFReportObjectInstance
	{
		// Token: 0x06000A3E RID: 2622 RVA: 0x00025BE5 File Offset: 0x00024BE5
		internal EPFImageObjectInstance()
		{
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000A3F RID: 2623 RVA: 0x00025BF0 File Offset: 0x00024BF0
		// (set) Token: 0x06000A40 RID: 2624 RVA: 0x00025C08 File Offset: 0x00024C08
		internal short ImageIndex
		{
			get
			{
				return this.m_ImageIndex;
			}
			set
			{
				this.m_ImageIndex = value;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000A41 RID: 2625 RVA: 0x00025C14 File Offset: 0x00024C14
		// (set) Token: 0x06000A42 RID: 2626 RVA: 0x00025C2C File Offset: 0x00024C2C
		internal EPFReport Report
		{
			get
			{
				return this.m_Report;
			}
			set
			{
				this.m_Report = value;
			}
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x00025C38 File Offset: 0x00024C38
		internal override void getInstanceProperties(ReportObjectInstance instance)
		{
			base.getInstanceProperties(instance);
			ImageObjectInstance imageObjectInstance = (ImageObjectInstance)instance;
			EPFImage epfimage = this.m_Report.getNthEmfImage((int)this.m_ImageIndex);
			if (epfimage == null)
			{
				epfimage = this.m_Report.getNthImage((int)this.m_ImageIndex);
			}
			if (epfimage != null)
			{
				imageObjectInstance.ImageFormatType = epfimage.ImageFormatType;
				if (epfimage.ImageFormatType == ImageFormat.DIBImage)
				{
					imageObjectInstance.bitmap = epfimage.bitmap;
				}
				else if (epfimage.ImageFormatType == ImageFormat.EmfImage)
				{
					imageObjectInstance.PictureData = epfimage.PictureData;
				}
			}
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x00025CE4 File Offset: 0x00024CE4
		internal bool loadImageInstance(TSLVReader tslvReader, PageObjectFactory factory)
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
				this.m_ImageIndex = tslvReader.Read8_16(ref flag);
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
							flag = this.loadOleImageFlagsIfNeeded(tslvReader);
							if (flag)
							{
								result = flag;
							}
							else
							{
								if (base.HasReportPartBookmark || base.HasReportPartDrillDown)
								{
									flag = base.loadReportPartBookmark(tslvReader, factory);
									if (flag)
									{
										return flag;
									}
								}
								this.m_Report = factory.getCurReport();
								result = flag;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x00025DA8 File Offset: 0x00024DA8
		internal virtual bool loadOleImageFlagsIfNeeded(TSLVReader tslvReader)
		{
			return false;
		}

		// Token: 0x04001115 RID: 4373
		protected short m_ImageIndex;

		// Token: 0x04001116 RID: 4374
		protected EPFReport m_Report;
	}
}
