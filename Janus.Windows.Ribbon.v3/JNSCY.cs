using System;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200008A RID: 138
	internal class JNSCY
	{
		// Token: 0x06000C54 RID: 3156 RVA: 0x000514C8 File Offset: 0x0004F6C8
		public JNSCY(string keyTip, object command, JNSD layoutItem, JNSG toolTip, bool enabled)
		{
			this.a = keyTip;
			this.a = command;
			this.a = toolTip;
			this.a = enabled;
			this.a = layoutItem;
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x000514F5 File Offset: 0x0004F6F5
		public void a()
		{
			if (this.a != null)
			{
				this.a.p();
			}
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x0005150A File Offset: 0x0004F70A
		public bool a()
		{
			return this.a;
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x00051512 File Offset: 0x0004F712
		public string a()
		{
			return this.a;
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x0005151A File Offset: 0x0004F71A
		public void a(string A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x00051523 File Offset: 0x0004F723
		public object a()
		{
			return this.a;
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x0005152B File Offset: 0x0004F72B
		public JNSD a()
		{
			return this.a;
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x00051533 File Offset: 0x0004F733
		public JNSG a()
		{
			return this.a;
		}

		// Token: 0x0400064F RID: 1615
		private string a;

		// Token: 0x04000650 RID: 1616
		private object a;

		// Token: 0x04000651 RID: 1617
		private JNSG a;

		// Token: 0x04000652 RID: 1618
		private bool a;

		// Token: 0x04000653 RID: 1619
		private JNSD a;
	}
}
