using System;
using System.Collections;

namespace Castle.MicroKernel.Proxy
{
	// Token: 0x0200005B RID: 91
	public class ProxyOptions
	{
		// Token: 0x0600019A RID: 410 RVA: 0x0000717A File Offset: 0x0000617A
		public ProxyOptions()
		{
			this.useSingleInterfaceProxy = false;
			this.omitTarget = false;
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00007190 File Offset: 0x00006190
		// (set) Token: 0x0600019C RID: 412 RVA: 0x00007198 File Offset: 0x00006198
		public IProxyHook Hook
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

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600019D RID: 413 RVA: 0x000071A1 File Offset: 0x000061A1
		// (set) Token: 0x0600019E RID: 414 RVA: 0x000071A9 File Offset: 0x000061A9
		public bool OmitTarget
		{
			get
			{
				return this.omitTarget;
			}
			set
			{
				this.omitTarget = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600019F RID: 415 RVA: 0x000071B2 File Offset: 0x000061B2
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x000071BA File Offset: 0x000061BA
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

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x000071C3 File Offset: 0x000061C3
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x000071CB File Offset: 0x000061CB
		public bool UseMarshalByRefAsBaseClass
		{
			get
			{
				return this.useMarshalByRefAsBaseClass;
			}
			set
			{
				this.useMarshalByRefAsBaseClass = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x000071D4 File Offset: 0x000061D4
		public Type[] AdditionalInterfaces
		{
			get
			{
				if (this.interfaceList != null)
				{
					return (Type[])this.interfaceList.ToArray(typeof(Type));
				}
				return new Type[0];
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x000071FF File Offset: 0x000061FF
		public void AddAdditionalInterfaces(params Type[] interfaces)
		{
			if (interfaces == null)
			{
				throw new ArgumentNullException("interfaces");
			}
			if (this.interfaceList == null)
			{
				this.interfaceList = new ArrayList();
			}
			this.interfaceList.AddRange(interfaces);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00007230 File Offset: 0x00006230
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			ProxyOptions proxyOptions = obj as ProxyOptions;
			return proxyOptions != null && object.Equals(this.hook, proxyOptions.hook) && object.Equals(this.useSingleInterfaceProxy, proxyOptions.useSingleInterfaceProxy) && object.Equals(this.omitTarget, proxyOptions.omitTarget) && this.AdditionalInterfacesAreEquals(proxyOptions);
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x000072A9 File Offset: 0x000062A9
		public override int GetHashCode()
		{
			return 29 * base.GetHashCode() + this.GetAdditionalInterfacesHashCode();
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x000072BC File Offset: 0x000062BC
		private bool AdditionalInterfacesAreEquals(ProxyOptions proxyOptions)
		{
			if (!object.Equals(this.interfaceList == null, proxyOptions.interfaceList == null))
			{
				return false;
			}
			if (this.interfaceList == null)
			{
				return true;
			}
			if (this.interfaceList.Count != proxyOptions.interfaceList.Count)
			{
				return false;
			}
			for (int i = 0; i < this.interfaceList.Count; i++)
			{
				if (!proxyOptions.interfaceList.Contains(this.interfaceList[0]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00007344 File Offset: 0x00006344
		private int GetAdditionalInterfacesHashCode()
		{
			int num = 0;
			if (this.interfaceList == null)
			{
				return num;
			}
			foreach (object obj in this.interfaceList)
			{
				num = 29 * num + obj.GetHashCode();
			}
			return num;
		}

		// Token: 0x0400006A RID: 106
		private IProxyHook hook;

		// Token: 0x0400006B RID: 107
		private ArrayList interfaceList;

		// Token: 0x0400006C RID: 108
		private bool useSingleInterfaceProxy;

		// Token: 0x0400006D RID: 109
		private bool useMarshalByRefAsBaseClass;

		// Token: 0x0400006E RID: 110
		private bool omitTarget;
	}
}
