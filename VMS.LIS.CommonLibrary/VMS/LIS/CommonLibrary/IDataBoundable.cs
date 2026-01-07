using System;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200003E RID: 62
	public interface IDataBoundable
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060001F5 RID: 501
		// (set) Token: 0x060001F6 RID: 502
		object DataSource { get; set; }

		// Token: 0x060001F7 RID: 503
		void DataBind();
	}
}
