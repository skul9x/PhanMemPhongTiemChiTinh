using System;
using System.Reflection;

namespace Microsoft.QualityTools.Testing.Fakes.Stubs
{
	// Token: 0x02000102 RID: 258
	public sealed class StubObservedCall
	{
		// Token: 0x0600038F RID: 911 RVA: 0x000090A7 File Offset: 0x000072A7
		public StubObservedCall(Type stubbedType, Delegate stub, object[] arguments)
		{
			this.stubbedType = stubbedType;
			this.stub = stub;
			this._arguments = arguments;
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000390 RID: 912 RVA: 0x000090C4 File Offset: 0x000072C4
		public Type StubbedType
		{
			get
			{
				return this.stubbedType;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000391 RID: 913 RVA: 0x000090CC File Offset: 0x000072CC
		public Delegate Stub
		{
			get
			{
				return this.stub;
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x000090D4 File Offset: 0x000072D4
		public object[] GetArguments()
		{
			if (this._arguments != null)
			{
				return (object[])this._arguments.Clone();
			}
			return StubObservedCall.emptyArguments;
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000393 RID: 915 RVA: 0x000090F4 File Offset: 0x000072F4
		public MethodInfo StubbedMethod
		{
			get
			{
				MethodInfo methodInfo = this._stubbedMethod;
				if (methodInfo == null)
				{
					methodInfo = (this._stubbedMethod = StubRuntime.ResolveStubbedMethod(this.StubbedType, this.Stub));
				}
				return methodInfo;
			}
		}

		// Token: 0x04000057 RID: 87
		private readonly Type stubbedType;

		// Token: 0x04000058 RID: 88
		private readonly Delegate stub;

		// Token: 0x04000059 RID: 89
		private readonly object[] _arguments;

		// Token: 0x0400005A RID: 90
		private static readonly object[] emptyArguments = new object[0];

		// Token: 0x0400005B RID: 91
		private MethodInfo _stubbedMethod;
	}
}
