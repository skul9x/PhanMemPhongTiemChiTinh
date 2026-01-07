using System;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000183 RID: 387
	internal class JNSDV
	{
		// Token: 0x06001B38 RID: 6968 RVA: 0x000A1F23 File Offset: 0x000A0123
		internal JNSDV(object value)
		{
			if (value is string)
			{
				this.a = ((string)value).ToUpperInvariant();
				return;
			}
			this.a = value;
		}

		// Token: 0x06001B39 RID: 6969 RVA: 0x000A1F4C File Offset: 0x000A014C
		public object a()
		{
			return this.a;
		}

		// Token: 0x06001B3A RID: 6970 RVA: 0x000A1F54 File Offset: 0x000A0154
		public override bool Equals(object obj)
		{
			JNSDV jnsdv = (JNSDV)obj;
			if (this.a is string && jnsdv.a is string)
			{
				return string.Compare((string)this.a, (string)jnsdv.a, true) == 0;
			}
			if (this.a != null)
			{
				return this.a.Equals(jnsdv.a);
			}
			return jnsdv.a == null;
		}

		// Token: 0x06001B3B RID: 6971 RVA: 0x000A1FC7 File Offset: 0x000A01C7
		public override int GetHashCode()
		{
			if (this.a == null || this.a is DBNull)
			{
				return 0;
			}
			return this.a.GetHashCode();
		}

		// Token: 0x04000B49 RID: 2889
		private object a;
	}
}
