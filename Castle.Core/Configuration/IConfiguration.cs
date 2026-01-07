using System;
using System.Collections.Specialized;

namespace Castle.Core.Configuration
{
	// Token: 0x02000039 RID: 57
	public interface IConfiguration
	{
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000170 RID: 368
		string Name { get; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000171 RID: 369
		string Value { get; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000172 RID: 370
		ConfigurationCollection Children { get; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000173 RID: 371
		NameValueCollection Attributes { get; }

		// Token: 0x06000174 RID: 372
		object GetValue(Type type, object defaultValue);
	}
}
