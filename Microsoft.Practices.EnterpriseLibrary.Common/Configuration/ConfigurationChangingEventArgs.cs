using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x0200001F RID: 31
	[Serializable]
	public class ConfigurationChangingEventArgs : ConfigurationChangedEventArgs
	{
		// Token: 0x060000BF RID: 191 RVA: 0x000035E8 File Offset: 0x000025E8
		public ConfigurationChangingEventArgs(string sectionName, object oldValue, object newValue) : base(sectionName)
		{
			this.oldValue = oldValue;
			this.newValue = newValue;
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x000035FF File Offset: 0x000025FF
		public object OldValue
		{
			get
			{
				return this.oldValue;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00003607 File Offset: 0x00002607
		public object NewValue
		{
			get
			{
				return this.newValue;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x0000360F File Offset: 0x0000260F
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00003617 File Offset: 0x00002617
		public bool Cancel
		{
			get
			{
				return this.cancel;
			}
			set
			{
				this.cancel = value;
			}
		}

		// Token: 0x04000028 RID: 40
		private bool cancel;

		// Token: 0x04000029 RID: 41
		private readonly object newValue;

		// Token: 0x0400002A RID: 42
		private readonly object oldValue;
	}
}
