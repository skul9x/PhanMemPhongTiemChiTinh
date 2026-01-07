using System;
using System.Collections.Generic;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000034 RID: 52
	internal class NamedTypesRegistry
	{
		// Token: 0x06000124 RID: 292 RVA: 0x000042F8 File Offset: 0x000032F8
		public NamedTypesRegistry() : this(null)
		{
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00004301 File Offset: 0x00003301
		public NamedTypesRegistry(NamedTypesRegistry parent)
		{
			this.parent = parent;
			this.registeredKeys = new Dictionary<Type, List<string>>();
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00004334 File Offset: 0x00003334
		public void RegisterType(Type t, string name)
		{
			if (!string.IsNullOrEmpty(name))
			{
				if (!this.registeredKeys.ContainsKey(t))
				{
					this.registeredKeys[t] = new List<string>();
				}
				this.registeredKeys[t].RemoveAll((string s) => name == s);
				this.registeredKeys[t].Add(name);
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000464C File Offset: 0x0000364C
		public IEnumerable<string> GetKeys(Type t)
		{
			NamedTypesRegistry.<GetKeys>d__4 <GetKeys>d__ = new NamedTypesRegistry.<GetKeys>d__4(-2);
			<GetKeys>d__.<>4__this = this;
			<GetKeys>d__.<>3__t = t;
			return <GetKeys>d__;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00004670 File Offset: 0x00003670
		public void Clear()
		{
			this.registeredKeys.Clear();
		}

		// Token: 0x04000032 RID: 50
		private Dictionary<Type, List<string>> registeredKeys;

		// Token: 0x04000033 RID: 51
		private NamedTypesRegistry parent;
	}
}
