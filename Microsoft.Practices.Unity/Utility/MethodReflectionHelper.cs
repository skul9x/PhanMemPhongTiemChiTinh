using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity.Utility
{
	// Token: 0x0200003B RID: 59
	public class MethodReflectionHelper
	{
		// Token: 0x06000172 RID: 370 RVA: 0x000053DC File Offset: 0x000043DC
		public MethodReflectionHelper(MethodBase method)
		{
			this.method = method;
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000173 RID: 371 RVA: 0x000053F3 File Offset: 0x000043F3
		public bool MethodHasOpenGenericParameters
		{
			get
			{
				return Sequence.Exists<ParameterReflectionHelper>(this.GetParameterReflectors(), (ParameterReflectionHelper r) => r.IsOpenGeneric);
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00005584 File Offset: 0x00004584
		public IEnumerable<Type> ParameterTypes
		{
			get
			{
				MethodReflectionHelper.<get_ParameterTypes>d__2 <get_ParameterTypes>d__ = new MethodReflectionHelper.<get_ParameterTypes>d__2(-2);
				<get_ParameterTypes>d__.<>4__this = this;
				return <get_ParameterTypes>d__;
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000055A1 File Offset: 0x000045A1
		public Type[] GetClosedParameterTypes(Type[] genericTypeArguments)
		{
			return Sequence.ToArray<Type>(this.GetClosedParameterTypesSequence(genericTypeArguments));
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00005714 File Offset: 0x00004714
		private IEnumerable<ParameterReflectionHelper> GetParameterReflectors()
		{
			MethodReflectionHelper.<GetParameterReflectors>d__8 <GetParameterReflectors>d__ = new MethodReflectionHelper.<GetParameterReflectors>d__8(-2);
			<GetParameterReflectors>d__.<>4__this = this;
			return <GetParameterReflectors>d__;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x000058CC File Offset: 0x000048CC
		private IEnumerable<Type> GetClosedParameterTypesSequence(Type[] genericTypeArguments)
		{
			MethodReflectionHelper.<GetClosedParameterTypesSequence>d__e <GetClosedParameterTypesSequence>d__e = new MethodReflectionHelper.<GetClosedParameterTypesSequence>d__e(-2);
			<GetClosedParameterTypesSequence>d__e.<>4__this = this;
			<GetClosedParameterTypesSequence>d__e.<>3__genericTypeArguments = genericTypeArguments;
			return <GetClosedParameterTypesSequence>d__e;
		}

		// Token: 0x0400004E RID: 78
		private readonly MethodBase method;

		// Token: 0x0400004F RID: 79
		[CompilerGenerated]
		private static Predicate<ParameterReflectionHelper> <>9__CachedAnonymousMethodDelegate1;
	}
}
