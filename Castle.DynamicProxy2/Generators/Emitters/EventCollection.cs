using System;
using System.Collections;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x0200002D RID: 45
	public class EventCollection : CollectionBase
	{
		// Token: 0x060000C6 RID: 198 RVA: 0x00003BC6 File Offset: 0x00002BC6
		public void Add(EventEmitter eventEmitter)
		{
			base.InnerList.Add(eventEmitter);
		}
	}
}
