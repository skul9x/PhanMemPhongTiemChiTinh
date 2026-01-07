using System;
using System.Collections;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001EB RID: 491
	internal class EPFReport
	{
		// Token: 0x06000AAB RID: 2731 RVA: 0x00027E44 File Offset: 0x00026E44
		internal EPFReport()
		{
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x00027EA6 File Offset: 0x00026EA6
		internal void addReportObject(ReportObject reportObject)
		{
			this.m_ReportObjects.Add(reportObject);
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x00027EB6 File Offset: 0x00026EB6
		internal void addImage(int index, EPFImage image)
		{
			this.m_Images.Add(index, image);
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00027ECC File Offset: 0x00026ECC
		internal void addEmfImage(int index, EPFEmfImage image)
		{
			this.m_EmfImages.Add(index, image);
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00027EE2 File Offset: 0x00026EE2
		internal void addSectionObject(EPFSectionObject sectionObject)
		{
			this.m_SectionObjects.Add(sectionObject);
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x00027EF4 File Offset: 0x00026EF4
		internal int getReportObjectCount()
		{
			return this.m_ReportObjects.Count;
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x00027F14 File Offset: 0x00026F14
		internal int getImageCount()
		{
			return this.m_Images.Count;
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x00027F34 File Offset: 0x00026F34
		internal int getSectionObjectCount()
		{
			return this.m_SectionObjects.Count;
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00027F54 File Offset: 0x00026F54
		internal ReportObject getNthReportObject(int index)
		{
			ReportObject result;
			if (index >= 0 && index < this.m_ReportObjects.Count)
			{
				result = (ReportObject)this.m_ReportObjects[index];
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00027F98 File Offset: 0x00026F98
		internal EPFImage getNthImage(int index)
		{
			return (EPFImage)this.m_Images[index];
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00027FC4 File Offset: 0x00026FC4
		internal EPFEmfImage getNthEmfImage(int index)
		{
			return (EPFEmfImage)this.m_EmfImages[index];
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x00027FF0 File Offset: 0x00026FF0
		internal EPFSectionObject getNthSectionObject(int index)
		{
			EPFSectionObject result;
			if (index >= 0 && index < this.m_SectionObjects.Count)
			{
				result = (EPFSectionObject)this.m_SectionObjects[index];
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x00028034 File Offset: 0x00027034
		// (set) Token: 0x06000AB8 RID: 2744 RVA: 0x0002804C File Offset: 0x0002704C
		internal TotallerNodeIDs TotallerNodeIDs
		{
			get
			{
				return this.m_TotallerNodeIDs;
			}
			set
			{
				this.m_TotallerNodeIDs = value;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x00028058 File Offset: 0x00027058
		// (set) Token: 0x06000ABA RID: 2746 RVA: 0x00028070 File Offset: 0x00027070
		internal bool IsSubreport
		{
			get
			{
				return this.m_IsSubreport;
			}
			set
			{
				this.m_IsSubreport = value;
			}
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x0002807C File Offset: 0x0002707C
		internal bool load(TSLVReader tslvReader)
		{
			bool flag = false;
			this.m_ReportBlockIndex = tslvReader.Read8_16(ref flag);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				this.m_nImageInstances = tslvReader.Read8_16(ref flag);
				result = flag;
			}
			return result;
		}

		// Token: 0x04001174 RID: 4468
		private short m_ReportBlockIndex = 0;

		// Token: 0x04001175 RID: 4469
		private short m_nImageInstances = 0;

		// Token: 0x04001176 RID: 4470
		private Hashtable m_Images = new Hashtable();

		// Token: 0x04001177 RID: 4471
		private Hashtable m_EmfImages = new Hashtable();

		// Token: 0x04001178 RID: 4472
		private ArrayList m_ReportObjects = new ArrayList();

		// Token: 0x04001179 RID: 4473
		private ArrayList m_SectionObjects = new ArrayList();

		// Token: 0x0400117A RID: 4474
		private TotallerNodeIDs m_TotallerNodeIDs = new TotallerNodeIDs();

		// Token: 0x0400117B RID: 4475
		private bool m_IsSubreport = false;
	}
}
