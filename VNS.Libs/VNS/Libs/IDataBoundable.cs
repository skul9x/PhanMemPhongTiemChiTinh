using System;

namespace VNS.Libs
{
	// Token: 0x02000037 RID: 55
	public interface IDataBoundable
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060001D0 RID: 464
		// (set) Token: 0x060001D1 RID: 465
		object DataSource { get; set; }

		// Token: 0x060001D2 RID: 466
		void DataBind();
	}
}
