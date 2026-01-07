using System;
using System.Diagnostics;

namespace Microsoft.QualityTools.Testing.Fakes
{
	// Token: 0x0200000A RID: 10
	internal static class FakesTraceSources
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002711 File Offset: 0x00000911
		public static TraceSource Runtime
		{
			get
			{
				TraceSource result;
				if ((result = FakesTraceSources.runtime) == null)
				{
					result = (FakesTraceSources.runtime = FakesTraceSources.CreateTraceSource("Runtime"));
				}
				return result;
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000272C File Offset: 0x0000092C
		private static TraceSource CreateTraceSource(string propertyName)
		{
			string name = typeof(FakesTraceSources).Namespace + "." + propertyName;
			return new TraceSource(name);
		}

		// Token: 0x0400000C RID: 12
		private static TraceSource runtime;
	}
}
