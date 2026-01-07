using System;

namespace VNS.Libs
{
	// Token: 0x0200006C RID: 108
	public interface IDataBoundable
	{
		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060005DC RID: 1500
		// (set) Token: 0x060005DD RID: 1501
		object DataSource { get; set; }

		// Token: 0x060005DE RID: 1502
		void DataBind();
	}
}
