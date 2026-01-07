using System;

namespace System.Web.Http.SelfHost.Channels
{
	// Token: 0x02000022 RID: 34
	internal static class HttpBindingSecurityModeHelper
	{
		// Token: 0x06000153 RID: 339 RVA: 0x00005F91 File Offset: 0x00004191
		public static bool IsDefined(HttpBindingSecurityMode value)
		{
			return value == HttpBindingSecurityMode.None || value == HttpBindingSecurityMode.Transport || value == HttpBindingSecurityMode.TransportCredentialOnly;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00005FA0 File Offset: 0x000041A0
		public static void Validate(HttpBindingSecurityMode value, string parameterName)
		{
			if (!HttpBindingSecurityModeHelper.IsDefined(value))
			{
				throw Error.InvalidEnumArgument(parameterName, (int)value, HttpBindingSecurityModeHelper._httpBindingSecurityMode);
			}
		}

		// Token: 0x0400004B RID: 75
		private static readonly Type _httpBindingSecurityMode = typeof(HttpBindingSecurityMode);
	}
}
