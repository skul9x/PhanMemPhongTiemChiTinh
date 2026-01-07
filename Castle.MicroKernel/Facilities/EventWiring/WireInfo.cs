using System;

namespace Castle.Facilities.EventWiring
{
	// Token: 0x02000018 RID: 24
	internal class WireInfo
	{
		// Token: 0x0600006C RID: 108 RVA: 0x000032D4 File Offset: 0x000022D4
		public WireInfo(string eventName, string handler)
		{
			this.eventName = eventName;
			this.handler = handler;
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600006D RID: 109 RVA: 0x000032EA File Offset: 0x000022EA
		public string EventName
		{
			get
			{
				return this.eventName;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000032F2 File Offset: 0x000022F2
		public string Handler
		{
			get
			{
				return this.handler;
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000032FA File Offset: 0x000022FA
		public override int GetHashCode()
		{
			return this.eventName.GetHashCode() + 29 * this.handler.GetHashCode();
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003318 File Offset: 0x00002318
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			WireInfo wireInfo = obj as WireInfo;
			return wireInfo != null && object.Equals(this.eventName, wireInfo.eventName) && object.Equals(this.handler, wireInfo.handler);
		}

		// Token: 0x04000016 RID: 22
		private string eventName;

		// Token: 0x04000017 RID: 23
		private string handler;
	}
}
