using System;

namespace Janus.Data
{
	// Token: 0x0200003D RID: 61
	public interface IJanusSelfReferencingSettings
	{
		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060005E5 RID: 1509
		// (set) Token: 0x060005E6 RID: 1510
		string ChildListMember { get; set; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060005E7 RID: 1511
		// (set) Token: 0x060005E8 RID: 1512
		SelfReferencingAggregationMode AggregationMode { get; set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060005E9 RID: 1513
		// (set) Token: 0x060005EA RID: 1514
		HierarchicalGroupMode HierarchicalGroupMode { get; set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060005EB RID: 1515
		// (set) Token: 0x060005EC RID: 1516
		string ChildMember { get; set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060005ED RID: 1517
		// (set) Token: 0x060005EE RID: 1518
		string ParentMember { get; set; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060005EF RID: 1519
		// (set) Token: 0x060005F0 RID: 1520
		object ParentRootValue { get; set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060005F1 RID: 1521
		// (set) Token: 0x060005F2 RID: 1522
		ParentRootMode ParentRootMode { get; set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060005F3 RID: 1523
		// (set) Token: 0x060005F4 RID: 1524
		bool TreatOrphanRowsAsRoot { get; set; }
	}
}
