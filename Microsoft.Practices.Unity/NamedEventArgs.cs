using System;

namespace Microsoft.Practices.Unity
{
	// Token: 0x0200000A RID: 10
	public abstract class NamedEventArgs : EventArgs
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002269 File Offset: 0x00001269
		protected NamedEventArgs()
		{
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002271 File Offset: 0x00001271
		protected NamedEventArgs(string name)
		{
			this.name = name;
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002280 File Offset: 0x00001280
		// (set) Token: 0x06000022 RID: 34 RVA: 0x00002288 File Offset: 0x00001288
		public virtual string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x04000004 RID: 4
		private string name;
	}
}
