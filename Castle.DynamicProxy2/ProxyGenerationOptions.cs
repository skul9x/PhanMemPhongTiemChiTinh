using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Castle.DynamicProxy
{
	// Token: 0x02000056 RID: 86
	[Serializable]
	public class ProxyGenerationOptions : ISerializable
	{
		// Token: 0x060001EB RID: 491 RVA: 0x00009ACE File Offset: 0x00008ACE
		public ProxyGenerationOptions(IProxyGenerationHook hook)
		{
			this.hook = hook;
			this.useSelector = false;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00009AF4 File Offset: 0x00008AF4
		public ProxyGenerationOptions() : this(new AllMethodsHook())
		{
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00009B04 File Offset: 0x00008B04
		private ProxyGenerationOptions(SerializationInfo info, StreamingContext context)
		{
			this.hook = (IProxyGenerationHook)info.GetValue("hook", typeof(IProxyGenerationHook));
			this.selector = (IInterceptorSelector)info.GetValue("selector", typeof(IInterceptorSelector));
			this.mixins = (ArrayList)info.GetValue("mixins", typeof(ArrayList));
			this.baseTypeForInterfaceProxy = Type.GetType(info.GetString("baseTypeForInterfaceProxy.AssemblyQualifiedName"));
			this.useSingleInterfaceProxy = info.GetBoolean("useSingleInterfaceProxy");
			this.useSelector = info.GetBoolean("useSelector");
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00009BC0 File Offset: 0x00008BC0
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("hook", this.hook);
			info.AddValue("selector", this.selector);
			info.AddValue("mixins", this.mixins);
			info.AddValue("baseTypeForInterfaceProxy.AssemblyQualifiedName", this.baseTypeForInterfaceProxy.AssemblyQualifiedName);
			info.AddValue("useSingleInterfaceProxy", this.useSingleInterfaceProxy);
			info.AddValue("useSelector", this.useSelector);
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001EF RID: 495 RVA: 0x00009C38 File Offset: 0x00008C38
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x00009C40 File Offset: 0x00008C40
		public IProxyGenerationHook Hook
		{
			get
			{
				return this.hook;
			}
			set
			{
				this.hook = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x00009C49 File Offset: 0x00008C49
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x00009C51 File Offset: 0x00008C51
		public IInterceptorSelector Selector
		{
			get
			{
				return this.selector;
			}
			set
			{
				this.selector = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x00009C5A File Offset: 0x00008C5A
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x00009C62 File Offset: 0x00008C62
		public bool UseSelector
		{
			get
			{
				return this.useSelector;
			}
			set
			{
				this.useSelector = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x00009C6B File Offset: 0x00008C6B
		// (set) Token: 0x060001F6 RID: 502 RVA: 0x00009C73 File Offset: 0x00008C73
		public bool UseSingleInterfaceProxy
		{
			get
			{
				return this.useSingleInterfaceProxy;
			}
			set
			{
				this.useSingleInterfaceProxy = value;
			}
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00009C7C File Offset: 0x00008C7C
		public void AddMixinInstance(object instance)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			if (this.mixins == null)
			{
				this.mixins = new ArrayList();
			}
			this.mixins.Add(instance);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00009CAC File Offset: 0x00008CAC
		public object[] MixinsAsArray()
		{
			if (this.mixins == null)
			{
				return new object[0];
			}
			return this.mixins.ToArray();
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x00009CC8 File Offset: 0x00008CC8
		public bool HasMixins
		{
			get
			{
				return this.mixins != null && this.mixins.Count != 0;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001FA RID: 506 RVA: 0x00009CE5 File Offset: 0x00008CE5
		// (set) Token: 0x060001FB RID: 507 RVA: 0x00009CED File Offset: 0x00008CED
		public Type BaseTypeForInterfaceProxy
		{
			get
			{
				return this.baseTypeForInterfaceProxy;
			}
			set
			{
				this.baseTypeForInterfaceProxy = value;
			}
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00009CF8 File Offset: 0x00008CF8
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			ProxyGenerationOptions proxyGenerationOptions = obj as ProxyGenerationOptions;
			return proxyGenerationOptions != null && object.Equals(this.hook.GetType(), proxyGenerationOptions.hook.GetType()) && object.Equals(this.selector, proxyGenerationOptions.selector) && object.Equals(this.mixins, proxyGenerationOptions.mixins) && object.Equals(this.baseTypeForInterfaceProxy, proxyGenerationOptions.baseTypeForInterfaceProxy) && object.Equals(this.useSelector, proxyGenerationOptions.useSelector) && object.Equals(this.useSingleInterfaceProxy, proxyGenerationOptions.useSingleInterfaceProxy);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00009DB4 File Offset: 0x00008DB4
		public override int GetHashCode()
		{
			int num = (this.hook != null) ? this.hook.GetType().GetHashCode() : 0;
			num = 29 * num + ((this.selector != null) ? this.selector.GetHashCode() : 0);
			num = 29 * num + ((this.mixins != null) ? this.mixins.GetHashCode() : 0);
			num = 29 * num + ((this.baseTypeForInterfaceProxy != null) ? this.baseTypeForInterfaceProxy.GetHashCode() : 0);
			num = 29 * num + this.useSelector.GetHashCode();
			return 29 * num + this.useSingleInterfaceProxy.GetHashCode();
		}

		// Token: 0x040000AC RID: 172
		public static readonly ProxyGenerationOptions Default = new ProxyGenerationOptions();

		// Token: 0x040000AD RID: 173
		private IProxyGenerationHook hook;

		// Token: 0x040000AE RID: 174
		private IInterceptorSelector selector;

		// Token: 0x040000AF RID: 175
		private ArrayList mixins;

		// Token: 0x040000B0 RID: 176
		private Type baseTypeForInterfaceProxy = typeof(object);

		// Token: 0x040000B1 RID: 177
		private bool useSingleInterfaceProxy;

		// Token: 0x040000B2 RID: 178
		private bool useSelector;
	}
}
