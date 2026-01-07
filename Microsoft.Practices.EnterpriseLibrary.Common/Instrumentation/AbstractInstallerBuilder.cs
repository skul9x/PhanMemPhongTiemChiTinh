using System;
using System.Collections.Generic;
using System.Configuration.Install;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x020000B7 RID: 183
	public abstract class AbstractInstallerBuilder
	{
		// Token: 0x060003FB RID: 1019 RVA: 0x0000B7B8 File Offset: 0x0000A7B8
		public void Fill(Installer installer)
		{
			ICollection<Installer> collection = this.CreateInstallers(this.InstrumentedTypes);
			foreach (Installer value in collection)
			{
				installer.Installers.Add(value);
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x0000B814 File Offset: 0x0000A814
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x0000B81C File Offset: 0x0000A81C
		protected IList<Type> InstrumentedTypes
		{
			get
			{
				return this.instrumentedTypes;
			}
			set
			{
				this.instrumentedTypes = value;
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0000B825 File Offset: 0x0000A825
		protected AbstractInstallerBuilder(Type[] availableTypes, Type instrumentationAttributeType)
		{
			this.instrumentedTypes = this.FindInstrumentedTypes(availableTypes, instrumentationAttributeType);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0000B83C File Offset: 0x0000A83C
		protected bool ConfirmAttributeExists(Type instrumentedType, Type attributeType)
		{
			object[] customAttributes = instrumentedType.GetCustomAttributes(attributeType, false);
			return customAttributes.Length != 0;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0000B85A File Offset: 0x0000A85A
		protected bool IsInstrumented(Type instrumentedType, Type instrumentedAttributeType)
		{
			return instrumentedType != null && (this.ConfirmAttributeExists(instrumentedType, typeof(HasInstallableResourcesAttribute)) && this.ConfirmAttributeExists(instrumentedType, instrumentedAttributeType));
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0000B884 File Offset: 0x0000A884
		private Type[] FindInstrumentedTypes(Type[] reflectableTypes, Type instrumentedAttributeType)
		{
			List<Type> list = new List<Type>();
			foreach (Type type in reflectableTypes)
			{
				if (this.IsInstrumented(type, instrumentedAttributeType))
				{
					list.Add(type);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000402 RID: 1026
		protected abstract ICollection<Installer> CreateInstallers(ICollection<Type> instrumentedTypes);

		// Token: 0x04000127 RID: 295
		private IList<Type> instrumentedTypes;
	}
}
