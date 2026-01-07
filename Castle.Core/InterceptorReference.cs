using System;

namespace Castle.Core
{
	// Token: 0x02000046 RID: 70
	[Serializable]
	public class InterceptorReference
	{
		// Token: 0x060001C2 RID: 450 RVA: 0x00003EB4 File Offset: 0x00002EB4
		public InterceptorReference(string componentKey)
		{
			if (componentKey == null)
			{
				throw new ArgumentNullException("componentKey cannot be null");
			}
			this.refType = InterceptorReferenceType.Key;
			this.componentKey = componentKey;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00003ED8 File Offset: 0x00002ED8
		public InterceptorReference(Type serviceType)
		{
			if (serviceType == null)
			{
				throw new ArgumentNullException("'serviceType' cannot be null");
			}
			this.refType = InterceptorReferenceType.Interface;
			this.serviceType = serviceType;
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x00003EFC File Offset: 0x00002EFC
		public Type ServiceType
		{
			get
			{
				return this.serviceType;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x00003F04 File Offset: 0x00002F04
		public string ComponentKey
		{
			get
			{
				return this.componentKey;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00003F0C File Offset: 0x00002F0C
		public InterceptorReferenceType ReferenceType
		{
			get
			{
				return this.refType;
			}
		}

		// Token: 0x04000061 RID: 97
		private readonly InterceptorReferenceType refType;

		// Token: 0x04000062 RID: 98
		private Type serviceType;

		// Token: 0x04000063 RID: 99
		private string componentKey;
	}
}
