using System;
using System.Reflection;
using Castle.DynamicProxy.Generators.Emitters;

namespace Castle.DynamicProxy.Generators
{
	// Token: 0x02000043 RID: 67
	public class EventToGenerate
	{
		// Token: 0x0600016B RID: 363 RVA: 0x00007CF2 File Offset: 0x00006CF2
		public EventToGenerate(EventEmitter emitter, MethodInfo addMethod, MethodInfo removeMethod, EventAttributes attributes)
		{
			this.addMethod = addMethod;
			this.removeMethod = removeMethod;
			this.emitter = emitter;
			this.attributes = attributes;
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00007D17 File Offset: 0x00006D17
		public EventEmitter Emitter
		{
			get
			{
				return this.emitter;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00007D1F File Offset: 0x00006D1F
		// (set) Token: 0x0600016E RID: 366 RVA: 0x00007D27 File Offset: 0x00006D27
		public MethodInfo AddMethod
		{
			get
			{
				return this.addMethod;
			}
			set
			{
				this.addMethod = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00007D30 File Offset: 0x00006D30
		// (set) Token: 0x06000170 RID: 368 RVA: 0x00007D38 File Offset: 0x00006D38
		public MethodInfo RemoveMethod
		{
			get
			{
				return this.removeMethod;
			}
			set
			{
				this.removeMethod = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00007D41 File Offset: 0x00006D41
		// (set) Token: 0x06000172 RID: 370 RVA: 0x00007D49 File Offset: 0x00006D49
		public EventAttributes Attributes
		{
			get
			{
				return this.attributes;
			}
			set
			{
				this.attributes = value;
			}
		}

		// Token: 0x04000077 RID: 119
		private MethodInfo addMethod;

		// Token: 0x04000078 RID: 120
		private MethodInfo removeMethod;

		// Token: 0x04000079 RID: 121
		private EventEmitter emitter;

		// Token: 0x0400007A RID: 122
		private EventAttributes attributes;
	}
}
