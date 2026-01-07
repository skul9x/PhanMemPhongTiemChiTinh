using System;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x0200002D RID: 45
	public class ON
	{
		// Token: 0x060003E4 RID: 996 RVA: 0x0001AAD8 File Offset: 0x00018CD8
		internal ON(object obj, string name)
		{
			this.a = obj;
			this.a = name;
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x0001AAFE File Offset: 0x00018CFE
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x0001AB06 File Offset: 0x00018D06
		public object Object
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x0001AB0F File Offset: 0x00018D0F
		// (set) Token: 0x060003E8 RID: 1000 RVA: 0x0001AB17 File Offset: 0x00018D17
		public string Name
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0001AB20 File Offset: 0x00018D20
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x040001DE RID: 478
		private object a;

		// Token: 0x040001DF RID: 479
		private string a = global::a.a("");
	}
}
