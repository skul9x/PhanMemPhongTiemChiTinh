using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200005D RID: 93
	public class ValueListItemConverter : TypeConverter
	{
		// Token: 0x060008BE RID: 2238 RVA: 0x0003252B File Offset: 0x0003072B
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(destinationType);
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x00032544 File Offset: 0x00030744
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				TimeLineValueListItem timeLineValueListItem = (TimeLineValueListItem)value;
				Type[] array;
				if (timeLineValueListItem.ImageIndex != -1)
				{
					array = new Type[3];
				}
				else
				{
					array = new Type[2];
				}
				array[0] = typeof(object);
				array[1] = typeof(string);
				if (timeLineValueListItem.ImageIndex != -1)
				{
					array[2] = typeof(int);
				}
				ConstructorInfo constructor = typeof(TimeLineValueListItem).GetConstructor(array);
				object[] array2;
				if (timeLineValueListItem.ImageIndex != -1)
				{
					array2 = new object[3];
				}
				else
				{
					array2 = new object[2];
				}
				array2[0] = timeLineValueListItem.Value;
				array2[1] = timeLineValueListItem.Text;
				if (timeLineValueListItem.ImageIndex != -1)
				{
					array2[2] = timeLineValueListItem.ImageIndex;
				}
				return new InstanceDescriptor(constructor, array2, timeLineValueListItem.Image == null);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
