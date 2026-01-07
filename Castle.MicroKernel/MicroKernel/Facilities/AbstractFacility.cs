using System;
using Castle.Core.Configuration;

namespace Castle.MicroKernel.Facilities
{
	// Token: 0x02000016 RID: 22
	public abstract class AbstractFacility : IFacility, IDisposable
	{
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002DA0 File Offset: 0x00001DA0
		public IKernel Kernel
		{
			get
			{
				return this.kernel;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002DA8 File Offset: 0x00001DA8
		public IConfiguration FacilityConfig
		{
			get
			{
				return this.facilityConfig;
			}
		}

		// Token: 0x06000059 RID: 89
		protected abstract void Init();

		// Token: 0x0600005A RID: 90 RVA: 0x00002DB0 File Offset: 0x00001DB0
		public void Init(IKernel kernel, IConfiguration facilityConfig)
		{
			this.kernel = kernel;
			this.facilityConfig = facilityConfig;
			this.Init();
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002DC6 File Offset: 0x00001DC6
		public void Terminate()
		{
			this.Dispose();
			this.kernel = null;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002DD5 File Offset: 0x00001DD5
		public virtual void Dispose()
		{
		}

		// Token: 0x04000013 RID: 19
		private IKernel kernel;

		// Token: 0x04000014 RID: 20
		private IConfiguration facilityConfig;
	}
}
