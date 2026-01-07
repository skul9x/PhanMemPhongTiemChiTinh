using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace System.Security.Authentication.ExtendedProtection
{
	/// <summary>The <see cref="T:System.Security.Authentication.ExtendedProtection.ExtendedProtectionPolicyTypeConverter" /> class represents the type converter for extended protection policy used by the server to validate incoming client connections. </summary>
	// Token: 0x02000442 RID: 1090
	public class ExtendedProtectionPolicyTypeConverter : TypeConverter
	{
		/// <summary>Returns whether this converter can convert the object to the specified type.</summary>
		/// <returns>true if this converter can perform the conversion; otherwise false.</returns>
		/// <param name="context">The object to convert.</param>
		/// <param name="destinationType">A <see cref="T:System.Type" /> that represents the type you want to convert to.</param>
		// Token: 0x0600287F RID: 10367 RVA: 0x000B9F81 File Offset: 0x000B8181
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		/// <returns>An <see cref="T:System.Object" /> that represents the converted <paramref name="value" /> parameter.</returns>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context.</param>
		/// <param name="culture">A <see cref="T:System.Globalization.CultureInfo" /> object. If null is passed, the current culture is assumed.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to convert. This should be an <see cref="T:System.Security.Authentication.ExtendedProtection.ExtendedProtectionPolicy" /> object.</param>
		/// <param name="destinationType">The <see cref="T:System.Type" /> to convert the value parameter to.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="destinationType" /> parameter is null.</exception>
		/// <exception cref="T:System.NotSupportedException">The conversion could not be performed.</exception>
		// Token: 0x06002880 RID: 10368 RVA: 0x000B9FA0 File Offset: 0x000B81A0
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				ExtendedProtectionPolicy extendedProtectionPolicy = value as ExtendedProtectionPolicy;
				if (extendedProtectionPolicy != null)
				{
					Type[] types;
					object[] arguments;
					if (extendedProtectionPolicy.PolicyEnforcement == PolicyEnforcement.Never)
					{
						types = new Type[]
						{
							typeof(PolicyEnforcement)
						};
						arguments = new object[]
						{
							PolicyEnforcement.Never
						};
					}
					else
					{
						types = new Type[]
						{
							typeof(PolicyEnforcement),
							typeof(ProtectionScenario),
							typeof(ICollection)
						};
						object[] array = null;
						if (extendedProtectionPolicy.CustomServiceNames != null && extendedProtectionPolicy.CustomServiceNames.Count > 0)
						{
							array = new object[extendedProtectionPolicy.CustomServiceNames.Count];
							((ICollection)extendedProtectionPolicy.CustomServiceNames).CopyTo(array, 0);
						}
						arguments = new object[]
						{
							extendedProtectionPolicy.PolicyEnforcement,
							extendedProtectionPolicy.ProtectionScenario,
							array
						};
					}
					ConstructorInfo constructor = typeof(ExtendedProtectionPolicy).GetConstructor(types);
					return new InstanceDescriptor(constructor, arguments);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
