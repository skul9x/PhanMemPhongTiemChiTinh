using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000064 RID: 100
	public static class ParseHelper
	{
		// Token: 0x06000266 RID: 614 RVA: 0x00007A14 File Offset: 0x00006A14
		public static T ParseEnum<T>(string value, bool throwIfInvalid)
		{
			try
			{
				return (T)((object)Enum.Parse(typeof(T), value));
			}
			catch (ArgumentException)
			{
				if (throwIfInvalid)
				{
					throw;
				}
			}
			return default(T);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00007A5C File Offset: 0x00006A5C
		public static bool TryParseEnum<T>(string value, out T result)
		{
			bool result2;
			try
			{
				result = (T)((object)Enum.Parse(typeof(T), value));
				result2 = true;
			}
			catch (ArgumentException)
			{
				result = default(T);
				result2 = false;
			}
			return result2;
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00007AA8 File Offset: 0x00006AA8
		public static Type ParseType(string value, bool throwIfInvalid)
		{
			Type type = Type.GetType(value, false);
			if (type == null && throwIfInvalid)
			{
				throw new ArgumentException();
			}
			return type;
		}
	}
}
