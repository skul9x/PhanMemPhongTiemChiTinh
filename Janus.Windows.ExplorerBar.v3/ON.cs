using System;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000044 RID: 68
	public class ON
	{
		// Token: 0x060004E3 RID: 1251 RVA: 0x0001C5DB File Offset: 0x0001A7DB
		internal ON(object obj, string name)
		{
			this.a = obj;
			this.a = name;
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x0001C601 File Offset: 0x0001A801
		// (set) Token: 0x060004E5 RID: 1253 RVA: 0x0001C609 File Offset: 0x0001A809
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

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x0001C612 File Offset: 0x0001A812
		// (set) Token: 0x060004E7 RID: 1255 RVA: 0x0001C61A File Offset: 0x0001A81A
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

		// Token: 0x060004E8 RID: 1256 RVA: 0x0001C623 File Offset: 0x0001A823
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x04000276 RID: 630
		private object a;

		// Token: 0x04000277 RID: 631
		private string a = global::a.a("");
	}
}
