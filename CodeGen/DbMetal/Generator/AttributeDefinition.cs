using System;
using System.Collections.Generic;

namespace DbMetal.Generator
{
	// Token: 0x0200002A RID: 42
	public class AttributeDefinition
	{
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600017F RID: 383 RVA: 0x0000C934 File Offset: 0x0000AB34
		// (set) Token: 0x06000180 RID: 384 RVA: 0x0000C94B File Offset: 0x0000AB4B
		public string Name { get; set; }

		// Token: 0x17000054 RID: 84
		public object this[string key]
		{
			get
			{
				return this.Members[key];
			}
			set
			{
				this.Members[key] = value;
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000C983 File Offset: 0x0000AB83
		public AttributeDefinition(string name, IDictionary<string, object> members)
		{
			this.Members = members;
			this.Name = name;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000C99D File Offset: 0x0000AB9D
		public AttributeDefinition(string name)
		{
			this.Members = new Dictionary<string, object>();
			this.Name = name;
		}

		// Token: 0x04000079 RID: 121
		public IDictionary<string, object> Members;
	}
}
