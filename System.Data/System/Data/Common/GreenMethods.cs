using System;
using System.Reflection;
using System.Security.Permissions;

namespace System.Data.Common
{
	// Token: 0x02000330 RID: 816
	internal static class GreenMethods
	{
		// Token: 0x0600334D RID: 13133 RVA: 0x0013CA04 File Offset: 0x0013BE04
		internal static object SystemDataSqlClientSqlProviderServices_Instance()
		{
			if (null == GreenMethods.SystemDataSqlClientSqlProviderServices_Instance_FieldInfo)
			{
				Type type = Type.GetType("System.Data.SqlClient.SqlProviderServices, System.Data.Entity, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", false);
				if (null != type)
				{
					GreenMethods.SystemDataSqlClientSqlProviderServices_Instance_FieldInfo = type.GetField("Instance", BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic);
				}
			}
			return GreenMethods.SystemDataSqlClientSqlProviderServices_Instance_GetValue();
		}

		// Token: 0x0600334E RID: 13134 RVA: 0x0013CA4C File Offset: 0x0013BE4C
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
		private static object SystemDataSqlClientSqlProviderServices_Instance_GetValue()
		{
			object result = null;
			if (null != GreenMethods.SystemDataSqlClientSqlProviderServices_Instance_FieldInfo)
			{
				result = GreenMethods.SystemDataSqlClientSqlProviderServices_Instance_FieldInfo.GetValue(null);
			}
			return result;
		}

		// Token: 0x04001E01 RID: 7681
		private const string ExtensionAssemblyRef = "System.Data.Entity, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";

		// Token: 0x04001E02 RID: 7682
		private const string SystemDataCommonDbProviderServices_TypeName = "System.Data.Common.DbProviderServices, System.Data.Entity, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";

		// Token: 0x04001E03 RID: 7683
		internal static Type SystemDataCommonDbProviderServices_Type = Type.GetType("System.Data.Common.DbProviderServices, System.Data.Entity, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", false);

		// Token: 0x04001E04 RID: 7684
		private const string SystemDataSqlClientSqlProviderServices_TypeName = "System.Data.SqlClient.SqlProviderServices, System.Data.Entity, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";

		// Token: 0x04001E05 RID: 7685
		private static FieldInfo SystemDataSqlClientSqlProviderServices_Instance_FieldInfo;
	}
}
