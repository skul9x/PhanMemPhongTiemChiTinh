using System;

namespace RestSharp
{
	// Token: 0x02000041 RID: 65
	public class Parameter
	{
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000366 RID: 870 RVA: 0x0000A68A File Offset: 0x0000888A
		// (set) Token: 0x06000367 RID: 871 RVA: 0x0000A692 File Offset: 0x00008892
		public string Name { get; set; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0000A69B File Offset: 0x0000889B
		// (set) Token: 0x06000369 RID: 873 RVA: 0x0000A6A3 File Offset: 0x000088A3
		public object Value { get; set; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600036A RID: 874 RVA: 0x0000A6AC File Offset: 0x000088AC
		// (set) Token: 0x0600036B RID: 875 RVA: 0x0000A6B4 File Offset: 0x000088B4
		public ParameterType Type { get; set; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600036C RID: 876 RVA: 0x0000A6BD File Offset: 0x000088BD
		// (set) Token: 0x0600036D RID: 877 RVA: 0x0000A6C5 File Offset: 0x000088C5
		public string ContentType { get; set; }

		// Token: 0x0600036E RID: 878 RVA: 0x0000A6CE File Offset: 0x000088CE
		public override string ToString()
		{
			return string.Format("{0}={1}", this.Name, this.Value);
		}
	}
}
