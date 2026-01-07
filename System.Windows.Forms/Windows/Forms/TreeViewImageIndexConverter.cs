using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Forms
{
	/// <summary>Provides a type converter to convert data for an image index to and from one data type to another for use by the <see cref="T:System.Windows.Forms.TreeView" /> control.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200041F RID: 1055
	public class TreeViewImageIndexConverter : ImageIndexConverter
	{
		/// <summary>Gets a value indicating null is valid in the <see cref="T:System.ComponentModel.TypeConverter.StandardValuesCollection" /> collection.</summary>
		/// <returns>true if null is valid in the standard values collection; otherwise, false.</returns>
		// Token: 0x17001216 RID: 4630
		// (get) Token: 0x060049CC RID: 18892 RVA: 0x0001180C File Offset: 0x0000FA0C
		protected override bool IncludeNoneAsStandardValue
		{
			get
			{
				return false;
			}
		}

		/// <param name="context"></param>
		/// <param name="culture"></param>
		/// <param name="value"></param>
		// Token: 0x060049CD RID: 18893 RVA: 0x00136CB4 File Offset: 0x00134EB4
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text != null)
			{
				if (string.Compare(text, SR.GetString("toStringDefault"), true, culture) == 0)
				{
					return -1;
				}
				if (string.Compare(text, SR.GetString("toStringNone"), true, culture) == 0)
				{
					return -2;
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		/// <param name="context"></param>
		/// <param name="culture"></param>
		/// <param name="value"></param>
		/// <param name="destinationType"></param>
		// Token: 0x060049CE RID: 18894 RVA: 0x00136D0C File Offset: 0x00134F0C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(string) && value is int)
			{
				int num = (int)value;
				if (num == -1)
				{
					return SR.GetString("toStringDefault");
				}
				if (num == -2)
				{
					return SR.GetString("toStringNone");
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		/// <param name="context"></param>
		// Token: 0x060049CF RID: 18895 RVA: 0x00136D7C File Offset: 0x00134F7C
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				object obj = context.Instance;
				PropertyDescriptor propertyDescriptor = ImageListUtils.GetImageListProperty(context.PropertyDescriptor, ref obj);
				while (obj != null && propertyDescriptor == null)
				{
					PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(obj);
					foreach (object obj2 in properties)
					{
						PropertyDescriptor propertyDescriptor2 = (PropertyDescriptor)obj2;
						if (typeof(ImageList).IsAssignableFrom(propertyDescriptor2.PropertyType))
						{
							propertyDescriptor = propertyDescriptor2;
							break;
						}
					}
					if (propertyDescriptor == null)
					{
						PropertyDescriptor propertyDescriptor3 = properties[base.ParentImageListProperty];
						if (propertyDescriptor3 != null)
						{
							obj = propertyDescriptor3.GetValue(obj);
						}
						else
						{
							obj = null;
						}
					}
				}
				if (propertyDescriptor != null)
				{
					ImageList imageList = (ImageList)propertyDescriptor.GetValue(obj);
					if (imageList != null)
					{
						int num = imageList.Images.Count + 2;
						object[] array = new object[num];
						array[num - 2] = -1;
						array[num - 1] = -2;
						for (int i = 0; i < num - 2; i++)
						{
							array[i] = i;
						}
						return new TypeConverter.StandardValuesCollection(array);
					}
				}
			}
			return new TypeConverter.StandardValuesCollection(new object[]
			{
				-1,
				-2
			});
		}
	}
}
