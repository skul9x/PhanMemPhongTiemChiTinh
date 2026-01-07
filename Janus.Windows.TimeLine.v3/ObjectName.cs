using System;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000089 RID: 137
	public class ObjectName
	{
		// Token: 0x06000A4B RID: 2635 RVA: 0x0003E828 File Offset: 0x0003CA28
		internal ObjectName(object obj, string name)
		{
			this.a = obj;
			this.a = name;
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x0003E83E File Offset: 0x0003CA3E
		// (set) Token: 0x06000A4D RID: 2637 RVA: 0x0003E846 File Offset: 0x0003CA46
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

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000A4E RID: 2638 RVA: 0x0003E84F File Offset: 0x0003CA4F
		// (set) Token: 0x06000A4F RID: 2639 RVA: 0x0003E857 File Offset: 0x0003CA57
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

		// Token: 0x06000A50 RID: 2640 RVA: 0x0003E860 File Offset: 0x0003CA60
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x040004BC RID: 1212
		private object a;

		// Token: 0x040004BD RID: 1213
		private string a;
	}
}
