using System;
using System.Runtime.InteropServices;
using Microsoft.VisualStudio;
using Microsoft.VisualStudio.OLE.Interop;

namespace CrystalDecisions.VSDesigner.CodeGen
{
	// Token: 0x02000009 RID: 9
	internal class ServiceProvider : IServiceProvider, IObjectWithSite
	{
		// Token: 0x06000044 RID: 68 RVA: 0x000035E2 File Offset: 0x000025E2
		public ServiceProvider(IServiceProvider sp)
		{
			this.serviceProvider = sp;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000035F4 File Offset: 0x000025F4
		~ServiceProvider()
		{
			this.Dispose();
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003628 File Offset: 0x00002628
		public virtual void Dispose()
		{
			if (this.serviceProvider != null)
			{
				this.serviceProvider = null;
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000364C File Offset: 0x0000264C
		public virtual object GetService(Type serviceClass)
		{
			object result;
			if (this.serviceProvider == null || serviceClass == null)
			{
				result = null;
			}
			else
			{
				result = this.GetService(serviceClass.GUID, serviceClass);
			}
			return result;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003688 File Offset: 0x00002688
		public virtual object GetService(Guid guid)
		{
			return this.GetService(guid, null);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000036A4 File Offset: 0x000026A4
		private object GetService(Guid guid, Type serviceClass)
		{
			if (serviceClass == null)
			{
			}
			object result;
			if (guid.Equals(Guid.Empty))
			{
				result = null;
			}
			else if (guid.Equals(typeof(IServiceProvider).GUID))
			{
				result = this.serviceProvider;
			}
			else if (guid.Equals(typeof(IObjectWithSite).GUID))
			{
				result = this;
			}
			else
			{
				Guid iid_IUnknown = VSConstants.IID_IUnknown;
				IntPtr intPtr;
				int num = this.serviceProvider.QueryService(ref guid, ref iid_IUnknown, ref intPtr);
				object obj;
				if (ErrorHandler.Failed(num) || intPtr == IntPtr.Zero)
				{
					obj = null;
				}
				else
				{
					obj = Marshal.GetObjectForIUnknown(intPtr);
					Marshal.Release(intPtr);
				}
				result = obj;
			}
			return result;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003784 File Offset: 0x00002784
		void IObjectWithSite.SetSite(object pUnkSite)
		{
			if (pUnkSite is IServiceProvider)
			{
				this.serviceProvider = (IServiceProvider)pUnkSite;
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000037B0 File Offset: 0x000027B0
		public void GetSite(ref Guid riid, out IntPtr ppvSite)
		{
			if (riid.Equals(Guid.Empty))
			{
				ppvSite = IntPtr.Zero;
			}
			else if (riid.Equals(typeof(IServiceProvider).GUID))
			{
				ppvSite = Marshal.GetIUnknownForObject(this.serviceProvider);
			}
			else if (riid.Equals(typeof(IObjectWithSite).GUID))
			{
				ppvSite = Marshal.GetIUnknownForObject(this);
			}
			else
			{
				Guid iid_IUnknown = VSConstants.IID_IUnknown;
				this.serviceProvider.QueryService(ref riid, ref iid_IUnknown, ref ppvSite);
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003850 File Offset: 0x00002850
		public int QueryService(ref Guid guidService, ref Guid riid, out IntPtr ppvObject)
		{
			return this.serviceProvider.QueryService(ref guidService, ref riid, ref ppvObject);
		}

		// Token: 0x040000E3 RID: 227
		private IServiceProvider serviceProvider;
	}
}
