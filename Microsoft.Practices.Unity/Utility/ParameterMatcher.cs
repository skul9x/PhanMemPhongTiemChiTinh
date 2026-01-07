using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity.Utility
{
	// Token: 0x0200003E RID: 62
	public class ParameterMatcher
	{
		// Token: 0x0600017D RID: 381 RVA: 0x0000591F File Offset: 0x0000491F
		public ParameterMatcher(IEnumerable<InjectionParameterValue> parametersToMatch)
		{
			this.parametersToMatch = new List<InjectionParameterValue>(parametersToMatch);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00005934 File Offset: 0x00004934
		public virtual bool Matches(IEnumerable<Type> candidate)
		{
			List<Type> list = new List<Type>(candidate);
			if (this.parametersToMatch.Count == list.Count)
			{
				for (int i = 0; i < this.parametersToMatch.Count; i++)
				{
					if (!this.parametersToMatch[i].MatchesType(list[i]))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00005998 File Offset: 0x00004998
		public virtual bool Matches(IEnumerable<ParameterInfo> candidate)
		{
			return this.Matches(Sequence.Map<ParameterInfo, Type>(candidate, (ParameterInfo pi) => pi.ParameterType));
		}

		// Token: 0x04000052 RID: 82
		private readonly List<InjectionParameterValue> parametersToMatch;

		// Token: 0x04000053 RID: 83
		[CompilerGenerated]
		private static Converter<ParameterInfo, Type> <>9__CachedAnonymousMethodDelegate1;
	}
}
