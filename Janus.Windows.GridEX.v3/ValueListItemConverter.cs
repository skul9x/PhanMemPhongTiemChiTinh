using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000106 RID: 262
	public class ValueListItemConverter : TypeConverter
	{
		// Token: 0x06001818 RID: 6168 RVA: 0x00095760 File Offset: 0x00093960
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(destinationType);
		}

		// Token: 0x06001819 RID: 6169 RVA: 0x00095778 File Offset: 0x00093978
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				GridEXValueListItem gridEXValueListItem = (GridEXValueListItem)value;
				Type[] array;
				if (gridEXValueListItem.ImageIndex != -1)
				{
					array = new Type[3];
				}
				else
				{
					array = new Type[2];
				}
				array[0] = typeof(object);
				array[1] = typeof(string);
				if (gridEXValueListItem.ImageIndex != -1)
				{
					array[2] = typeof(int);
				}
				ConstructorInfo constructor = typeof(GridEXValueListItem).GetConstructor(array);
				object[] array2;
				if (gridEXValueListItem.ImageIndex != -1)
				{
					array2 = new object[3];
				}
				else
				{
					array2 = new object[2];
				}
				array2[0] = gridEXValueListItem.Value;
				array2[1] = gridEXValueListItem.Text;
				if (gridEXValueListItem.ImageIndex != -1)
				{
					array2[2] = gridEXValueListItem.ImageIndex;
				}
				return new InstanceDescriptor(constructor, array2, gridEXValueListItem.Image == null);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
