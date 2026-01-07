using System;
using CrystalDecisions.CrystalReports.TSLV;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001F5 RID: 501
	internal class EPFSectionObject
	{
		// Token: 0x06000AE2 RID: 2786 RVA: 0x00028E3B File Offset: 0x00027E3B
		internal EPFSectionObject()
		{
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x00028E50 File Offset: 0x00027E50
		// (set) Token: 0x06000AE4 RID: 2788 RVA: 0x00028E68 File Offset: 0x00027E68
		internal string SectionName
		{
			get
			{
				return this.m_SectionName;
			}
			set
			{
				this.m_SectionName = value;
			}
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x00028E74 File Offset: 0x00027E74
		internal virtual bool load(TSLVReader tslvReader)
		{
			bool result = false;
			this.m_SectionName = tslvReader.ReadString(ref result);
			return result;
		}

		// Token: 0x040011A1 RID: 4513
		private string m_SectionName = null;
	}
}
