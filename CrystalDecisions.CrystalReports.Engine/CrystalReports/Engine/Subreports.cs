using System;
using System.Collections;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200005A RID: 90
	[CLSCompliant(true)]
	public class Subreports : ReadOnlyCollectionBase
	{
		// Token: 0x06000341 RID: 833 RVA: 0x0000F434 File Offset: 0x0000E434
		internal Subreports(ReportDocument doc)
		{
			Strings strings = doc.QuerySubreportNames();
			foreach (object obj in strings)
			{
				string subreportName = (string)obj;
				base.InnerList.Add(doc.GetSubreport(subreportName));
			}
		}

		// Token: 0x17000168 RID: 360
		public virtual ReportDocument this[int index]
		{
			get
			{
				return (ReportDocument)base.InnerList[index];
			}
		}

		// Token: 0x17000169 RID: 361
		public virtual ReportDocument this[string name]
		{
			get
			{
				for (int i = 0; i < base.InnerList.Count; i++)
				{
					ReportDocument reportDocument = (ReportDocument)base.InnerList[i];
					if (reportDocument.Name == name)
					{
						return reportDocument;
					}
				}
				return null;
			}
		}
	}
}
