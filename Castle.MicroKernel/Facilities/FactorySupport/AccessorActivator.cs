using System;
using System.Reflection;
using Castle.Core;
using Castle.MicroKernel;
using Castle.MicroKernel.ComponentActivator;
using Castle.MicroKernel.Facilities;

namespace Castle.Facilities.FactorySupport
{
	// Token: 0x02000019 RID: 25
	public class AccessorActivator : DefaultComponentActivator
	{
		// Token: 0x06000071 RID: 113 RVA: 0x00003362 File Offset: 0x00002362
		public AccessorActivator(ComponentModel model, IKernel kernel, ComponentInstanceDelegate onCreation, ComponentInstanceDelegate onDestruction) : base(model, kernel, onCreation, onDestruction)
		{
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003370 File Offset: 0x00002370
		protected override object Instantiate(CreationContext context)
		{
			string name = (string)base.Model.ExtendedProperties["instance.accessor"];
			PropertyInfo property = base.Model.Implementation.GetProperty(name, BindingFlags.Static | BindingFlags.Public);
			if (property == null)
			{
				string message = string.Format("You have specified an instance accessor for the component '{0}' {1} which could not be found (no public static property has this name)", base.Model.Name, base.Model.Implementation.FullName);
				throw new FacilityException(message);
			}
			if (!property.CanRead)
			{
				string message2 = string.Format("You have specified an instance accessor for the component '{0}' {1} which is write-only", base.Model.Name, base.Model.Implementation.FullName);
				throw new FacilityException(message2);
			}
			object value;
			try
			{
				value = property.GetValue(null, new object[0]);
			}
			catch (Exception innerException)
			{
				string message3 = string.Format("The instance accessor invocation failed for '{0}' {1}", base.Model.Name, base.Model.Implementation.FullName);
				throw new FacilityException(message3, innerException);
			}
			return value;
		}
	}
}
