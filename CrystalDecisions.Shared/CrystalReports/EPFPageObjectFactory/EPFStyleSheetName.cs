using System;
using CrystalDecisions.CrystalReports.TSLV;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001F4 RID: 500
	internal class EPFStyleSheetName
	{
		// Token: 0x06000ADE RID: 2782 RVA: 0x00028DE0 File Offset: 0x00027DE0
		internal EPFStyleSheetName()
		{
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x00028DF4 File Offset: 0x00027DF4
		// (set) Token: 0x06000AE0 RID: 2784 RVA: 0x00028E0C File Offset: 0x00027E0C
		internal string Name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				this.m_Name = value;
			}
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x00028E18 File Offset: 0x00027E18
		internal virtual bool load(TSLVReader tslvReader)
		{
			bool result = false;
			this.m_Name = tslvReader.ReadString(ref result);
			return result;
		}

		// Token: 0x040011A0 RID: 4512
		private string m_Name = null;
	}
}
