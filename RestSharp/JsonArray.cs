using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;

namespace RestSharp
{
	// Token: 0x02000053 RID: 83
	[GeneratedCode("simple-json", "1.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class JsonArray : List<object>
	{
		// Token: 0x060004CE RID: 1230 RVA: 0x0000D955 File Offset: 0x0000BB55
		public JsonArray()
		{
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0000D95D File Offset: 0x0000BB5D
		public JsonArray(int capacity) : base(capacity)
		{
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0000D966 File Offset: 0x0000BB66
		public override string ToString()
		{
			return SimpleJson.SerializeObject(this) ?? string.Empty;
		}
	}
}
