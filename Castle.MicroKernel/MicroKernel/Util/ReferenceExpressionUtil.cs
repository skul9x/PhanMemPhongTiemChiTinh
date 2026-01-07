using System;

namespace Castle.MicroKernel.Util
{
	// Token: 0x0200008C RID: 140
	public abstract class ReferenceExpressionUtil
	{
		// Token: 0x060002D3 RID: 723 RVA: 0x0000A671 File Offset: 0x00009671
		public static bool IsReference(string value)
		{
			return value != null && value.Length > 3 && value.StartsWith("${") && value.EndsWith("}");
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000A69C File Offset: 0x0000969C
		public static string ExtractComponentKey(string value)
		{
			if (ReferenceExpressionUtil.IsReference(value))
			{
				return value.Substring(2, value.Length - 3);
			}
			return null;
		}
	}
}
