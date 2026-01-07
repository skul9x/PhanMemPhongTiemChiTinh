using System;

namespace SolrNet.Schema
{
	// Token: 0x0200011F RID: 287
	public class SolrDynamicField
	{
		// Token: 0x060005D8 RID: 1496 RVA: 0x000156D4 File Offset: 0x000138D4
		public SolrDynamicField(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.Name = name;
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x00015708 File Offset: 0x00013908
		// (set) Token: 0x060005DA RID: 1498 RVA: 0x0001571F File Offset: 0x0001391F
		public string Name { get; private set; }
	}
}
