using System;

namespace Aspose.Words.NS067
{
	// Token: 0x02000517 RID: 1303
	internal abstract class c000592
	{
		// Token: 0x06003111 RID: 12561 RVA: 0x00113D2C File Offset: 0x00111F2C
		protected internal c000592(c000589 context)
		{
			this.f001a74 = context;
		}

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06003112 RID: 12562 RVA: 0x00113D3C File Offset: 0x00111F3C
		// (set) Token: 0x06003113 RID: 12563 RVA: 0x00113D44 File Offset: 0x00111F44
		protected internal virtual c000593 Key
		{
			get
			{
				return this.f000924;
			}
			set
			{
				if (this.f000924 != null)
				{
					throw new InvalidOperationException("Key is already initialized.");
				}
				this.f000924 = value;
			}
		}

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06003114 RID: 12564 RVA: 0x00113D60 File Offset: 0x00111F60
		internal virtual bool p000412
		{
			get
			{
				return null == this.f000924;
			}
		}

		// Token: 0x06003115 RID: 12565 RVA: 0x00113D6C File Offset: 0x00111F6C
		protected void m000f60()
		{
			if (this.f000924 != null)
			{
				throw new InvalidOperationException(string.Intern("This instance is cached and cannot be modified."));
			}
		}

		// Token: 0x06003116 RID: 12566 RVA: 0x00113D88 File Offset: 0x00111F88
		public override bool Equals(object obj)
		{
			if (this.Key == null)
			{
				return false;
			}
			if (obj == this)
			{
				return true;
			}
			c000592 c = obj as c000592;
			return c != null && c.Key.Equals(this.Key);
		}

		// Token: 0x06003117 RID: 12567 RVA: 0x00113DC4 File Offset: 0x00111FC4
		public override int GetHashCode()
		{
			if (this.Key != null)
			{
				return this.Key.GetHashCode();
			}
			return int.MinValue;
		}

		// Token: 0x0400261D RID: 9757
		private c000593 f000924;

		// Token: 0x0400261E RID: 9758
		internal readonly c000589 f001a74;
	}
}
