using System;
using System.Globalization;
using Microsoft.Practices.ObjectBuilder2.Properties;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200004B RID: 75
	public static class BuildKey
	{
		// Token: 0x0600016E RID: 366 RVA: 0x00005004 File Offset: 0x00004004
		public static Type GetType(object buildKey)
		{
			Type result;
			if (!BuildKey.TryGetType(buildKey, out result))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.CannotExtractTypeFromBuildKey, new object[]
				{
					buildKey
				}), "buildKey");
			}
			return result;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00005044 File Offset: 0x00004044
		public static bool TryGetType(object buildKey, out Type type)
		{
			type = (buildKey as Type);
			if (type == null)
			{
				IBuildKey buildKey2 = buildKey as IBuildKey;
				if (buildKey2 != null)
				{
					type = buildKey2.Type;
				}
			}
			return type != null;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00005078 File Offset: 0x00004078
		public static object ReplaceType(object buildKey, Type newType)
		{
			Type type = buildKey as Type;
			if (type != null)
			{
				return newType;
			}
			IBuildKey buildKey2 = buildKey as IBuildKey;
			if (buildKey2 != null)
			{
				return buildKey2.ReplaceType(newType);
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.CannotExtractTypeFromBuildKey, new object[]
			{
				buildKey
			}), "buildKey");
		}
	}
}
