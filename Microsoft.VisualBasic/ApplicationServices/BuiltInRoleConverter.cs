using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Security.Principal;

namespace Microsoft.VisualBasic.ApplicationServices
{
	/// <summary>
	///               Provides a type converter to convert <see cref="T:Microsoft.VisualBasic.ApplicationServices.BuiltInRole" /> enumeration values to <see cref="T:System.Security.Principal.WindowsBuiltInRole" /> enumeration values.
	///           </summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000007 RID: 7
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class BuiltInRoleConverter : TypeConverter
	{
		/// <summary>
		///               Gets a value indicating whether this converter can convert an object to the given destination type using the context.
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Boolean" /> object that indicates whether this converter can perform the conversion.
		///           </returns>
		/// <param name="context">
		///               An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> object that provides a format context. 
		///           </param>
		/// <param name="destinationType">
		///               A <see cref="T:System.Type" /> object that represents the type you wish to convert to. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000029 RID: 41 RVA: 0x000026D8 File Offset: 0x000016D8
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return (destinationType != null && destinationType.Equals(typeof(WindowsBuiltInRole))) || base.CanConvertTo(context, destinationType);
		}

		/// <summary>
		///               Converts the given object to another type.
		///           </summary>
		/// <returns>
		///               The converted object.
		///           </returns>
		/// <param name="context">
		///               A formatter context. 
		///           </param>
		/// <param name="culture">
		///               The culture into which <paramref name="value" /> will be converted.
		///           </param>
		/// <param name="value">
		///               The object to convert. 
		///           </param>
		/// <param name="destinationType">
		///               The type to convert the object to. 
		///           </param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="destinationType" /> is Nothing.
		///           </exception>
		/// <exception cref="T:System.NotSupportedException">
		///               The conversion cannot be performed. 
		///           </exception>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600002A RID: 42 RVA: 0x00002704 File Offset: 0x00001704
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && destinationType.Equals(typeof(WindowsBuiltInRole)))
			{
				User.ValidateBuiltInRoleEnumValue((BuiltInRole)value, "value");
				return this.GetWindowsBuiltInRole(value);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002758 File Offset: 0x00001758
		private WindowsBuiltInRole GetWindowsBuiltInRole(object role)
		{
			string name = Enum.GetName(typeof(BuiltInRole), role);
			object obj = Enum.Parse(typeof(WindowsBuiltInRole), name);
			if (obj != null)
			{
				return (WindowsBuiltInRole)obj;
			}
			WindowsBuiltInRole result;
			return result;
		}
	}
}
