using System;
using System.Globalization;
using Microsoft.Practices.Unity.Properties;

namespace Microsoft.Practices.Unity.Utility
{
	// Token: 0x02000033 RID: 51
	public static class Guard
	{
		// Token: 0x06000121 RID: 289 RVA: 0x00004271 File Offset: 0x00003271
		public static void ArgumentNotNull(object argumentValue, string argumentName)
		{
			if (argumentValue == null)
			{
				throw new ArgumentNullException(argumentName);
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000427D File Offset: 0x0000327D
		public static void ArgumentNotNullOrEmpty(string argumentValue, string argumentName)
		{
			if (argumentValue == null)
			{
				throw new ArgumentNullException(argumentName);
			}
			if (argumentValue.Length == 0)
			{
				throw new ArgumentException(Resources.ArgumentMustNotBeEmpty, argumentName);
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x000042A0 File Offset: 0x000032A0
		public static void TypeIsAssignable(Type assignmentTargetType, Type assignmentValueType, string argumentName)
		{
			if (assignmentTargetType == null)
			{
				throw new ArgumentNullException("assignmentTargetType");
			}
			if (assignmentValueType == null)
			{
				throw new ArgumentNullException("assignmentValueType");
			}
			if (!assignmentTargetType.IsAssignableFrom(assignmentValueType))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.TypesAreNotAssignable, new object[]
				{
					assignmentTargetType,
					assignmentValueType
				}), argumentName);
			}
		}
	}
}
