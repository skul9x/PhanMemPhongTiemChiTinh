using System;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace RestSharp.Authenticators.OAuth
{
	// Token: 0x0200001A RID: 26
	internal class WebParameterCollection : WebPairCollection
	{
		// Token: 0x06000104 RID: 260 RVA: 0x00004771 File Offset: 0x00002971
		public WebParameterCollection(IEnumerable<WebPair> parameters) : base(parameters)
		{
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000477A File Offset: 0x0000297A
		public WebParameterCollection(NameValueCollection collection) : base(collection)
		{
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00004783 File Offset: 0x00002983
		public WebParameterCollection()
		{
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000478B File Offset: 0x0000298B
		public WebParameterCollection(int capacity) : base(capacity)
		{
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00004794 File Offset: 0x00002994
		public WebParameterCollection(IDictionary<string, string> collection) : base(collection)
		{
		}

		// Token: 0x06000109 RID: 265 RVA: 0x000047A0 File Offset: 0x000029A0
		public override void Add(string name, string value)
		{
			WebParameter parameter = new WebParameter(name, value);
			base.Add(parameter);
		}
	}
}
