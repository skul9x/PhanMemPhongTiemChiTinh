using System;
using System.Reflection;
using Castle.DynamicProxy.Generators.Emitters;

namespace Castle.DynamicProxy.Generators
{
	// Token: 0x0200004B RID: 75
	public class PropertyToGenerate
	{
		// Token: 0x06000192 RID: 402 RVA: 0x00008D41 File Offset: 0x00007D41
		public PropertyToGenerate(bool canRead, bool canWrite, PropertyEmitter emitter, MethodInfo getMethod, MethodInfo setMethod)
		{
			this.canRead = canRead;
			this.canWrite = canWrite;
			this.emitter = emitter;
			this.getMethod = getMethod;
			this.setMethod = setMethod;
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00008D6E File Offset: 0x00007D6E
		public bool CanRead
		{
			get
			{
				return this.canRead;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00008D76 File Offset: 0x00007D76
		public bool CanWrite
		{
			get
			{
				return this.canWrite;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00008D7E File Offset: 0x00007D7E
		public PropertyEmitter Emitter
		{
			get
			{
				return this.emitter;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00008D86 File Offset: 0x00007D86
		public MethodInfo GetMethod
		{
			get
			{
				return this.getMethod;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00008D8E File Offset: 0x00007D8E
		public MethodInfo SetMethod
		{
			get
			{
				return this.setMethod;
			}
		}

		// Token: 0x04000085 RID: 133
		private readonly bool canRead;

		// Token: 0x04000086 RID: 134
		private readonly bool canWrite;

		// Token: 0x04000087 RID: 135
		private readonly PropertyEmitter emitter;

		// Token: 0x04000088 RID: 136
		private readonly MethodInfo getMethod;

		// Token: 0x04000089 RID: 137
		private readonly MethodInfo setMethod;
	}
}
