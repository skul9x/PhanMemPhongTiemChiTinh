using System;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000010 RID: 16
	public class AssemblyQualifiedTypeNameConverter : ConfigurationConverterBase
	{
		// Token: 0x0600006D RID: 109 RVA: 0x00002B48 File Offset: 0x00001B48
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value != null)
			{
				Type type = value as Type;
				if (type == null)
				{
					throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionCanNotConvertType, new object[]
					{
						typeof(Type).Name
					}));
				}
				if (type != null)
				{
					return type.AssemblyQualifiedName;
				}
			}
			return null;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002B9C File Offset: 0x00001B9C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = (string)value;
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			Type type = Type.GetType(text, false);
			if (type == null)
			{
				throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionInvalidType, new object[]
				{
					text
				}));
			}
			return type;
		}
	}
}
