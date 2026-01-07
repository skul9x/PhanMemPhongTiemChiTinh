using System;

namespace Castle.MicroKernel.Util
{
	// Token: 0x02000089 RID: 137
	public static class GenericTypeNameProvider
	{
		// Token: 0x060002CC RID: 716 RVA: 0x0000A5F6 File Offset: 0x000095F6
		public static string AppendGenericTypeName(IHandler handler, Type genericService, string key)
		{
			return key + "-->" + genericService.FullName;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000A60C File Offset: 0x0000960C
		public static string StripGenericTypeName(string key)
		{
			int num = key.IndexOf("-->");
			if (num != -1)
			{
				key = key.Substring(0, num);
			}
			return key;
		}
	}
}
