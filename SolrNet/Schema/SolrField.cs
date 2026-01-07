using System;

namespace SolrNet.Schema
{
	// Token: 0x02000120 RID: 288
	public class SolrField
	{
		// Token: 0x060005DB RID: 1499 RVA: 0x00015728 File Offset: 0x00013928
		public SolrField(string name, SolrFieldType type)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.Name = name;
			this.Type = type;
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x0001577C File Offset: 0x0001397C
		// (set) Token: 0x060005DD RID: 1501 RVA: 0x00015793 File Offset: 0x00013993
		public string Name { get; private set; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x0001579C File Offset: 0x0001399C
		// (set) Token: 0x060005DF RID: 1503 RVA: 0x000157B3 File Offset: 0x000139B3
		public bool IsRequired { get; set; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x000157BC File Offset: 0x000139BC
		// (set) Token: 0x060005E1 RID: 1505 RVA: 0x000157D3 File Offset: 0x000139D3
		public bool IsMultiValued { get; set; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x000157DC File Offset: 0x000139DC
		// (set) Token: 0x060005E3 RID: 1507 RVA: 0x000157F3 File Offset: 0x000139F3
		public bool IsIndexed { get; set; }

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x000157FC File Offset: 0x000139FC
		// (set) Token: 0x060005E5 RID: 1509 RVA: 0x00015813 File Offset: 0x00013A13
		public bool IsStored { get; set; }

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x0001581C File Offset: 0x00013A1C
		// (set) Token: 0x060005E7 RID: 1511 RVA: 0x00015833 File Offset: 0x00013A33
		public bool IsDocValues { get; set; }

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0001583C File Offset: 0x00013A3C
		// (set) Token: 0x060005E9 RID: 1513 RVA: 0x00015853 File Offset: 0x00013A53
		public SolrFieldType Type { get; private set; }
	}
}
