using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;

namespace Leadtools.Forms.Internal
{
	// Token: 0x02000016 RID: 22
	internal class LEADEnumDescConverter : EnumConverter
	{
		// Token: 0x060000E0 RID: 224 RVA: 0x00007280 File Offset: 0x00005480
		public static string GetEnumDescription(Enum value)
		{
			FieldInfo field = value.GetType().GetField(value.ToString());
			DescriptionAttribute[] array = (DescriptionAttribute[])field.GetCustomAttributes(typeof(DescriptionAttribute), false);
			if (array.Length <= 0)
			{
				if (true)
				{
				}
				return value.ToString();
			}
			return array[0].Description;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000072D8 File Offset: 0x000054D8
		public static string GetEnumDescription(Type value, string name)
		{
			FieldInfo field = value.GetField(name);
			DescriptionAttribute[] array = (DescriptionAttribute[])field.GetCustomAttributes(typeof(DescriptionAttribute), false);
			if (array.Length <= 0)
			{
				if (true)
				{
				}
				return name;
			}
			return array[0].Description;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00007320 File Offset: 0x00005520
		public static object GetEnumValue(Type value, string description)
		{
			object value2;
			for (;;)
			{
				FieldInfo[] fields = value.GetFields();
				FieldInfo[] array = fields;
				int num = 0;
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return value2;
					case 1:
					{
						FieldInfo fieldInfo;
						value2 = fieldInfo.GetValue(fieldInfo.Name);
						num2 = 6;
						continue;
					}
					case 2:
					{
						DescriptionAttribute[] array2;
						if (array2.Length > 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_128;
					}
					case 3:
						num2 = 5;
						continue;
					case 4:
						goto IL_102;
					case 5:
					{
						DescriptionAttribute[] array2;
						if (array2[0].Description == description)
						{
							num2 = 7;
							continue;
						}
						goto IL_128;
					}
					case 6:
						goto IL_89;
					case 7:
					{
						FieldInfo fieldInfo;
						value2 = fieldInfo.GetValue(fieldInfo.Name);
						num2 = 0;
						continue;
					}
					case 8:
					{
						if (true)
						{
						}
						FieldInfo fieldInfo;
						if (fieldInfo.Name == description)
						{
							num2 = 1;
							continue;
						}
						num++;
						num2 = 4;
						continue;
					}
					case 9:
						goto IL_102;
					case 10:
					{
						if (num >= array.Length)
						{
							num2 = 11;
							continue;
						}
						FieldInfo fieldInfo = array[num];
						DescriptionAttribute[] array2 = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);
						num2 = 2;
						continue;
					}
					case 11:
						return description;
					}
					break;
					IL_102:
					num2 = 10;
					continue;
					IL_128:
					num2 = 8;
				}
			}
			IL_89:
			return value2;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000074B0 File Offset: 0x000056B0
		public LEADEnumDescConverter(Type type) : base(type.GetType())
		{
			this.myVal = type;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000074D0 File Offset: 0x000056D0
		[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily")]
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (destinationType == typeof(string))
					{
						num = 4;
						continue;
					}
					goto IL_E9;
				case 2:
					num = 7;
					continue;
				case 3:
					if (value is string)
					{
						num = 6;
						continue;
					}
					goto IL_E9;
				case 4:
					goto IL_72;
				case 5:
					goto IL_C1;
				case 6:
					num = 0;
					continue;
				case 7:
					if (destinationType == typeof(string))
					{
						num = 5;
						continue;
					}
					goto IL_74;
				}
				if (value is Enum)
				{
					num = 2;
					continue;
				}
				IL_74:
				num = 3;
			}
			IL_72:
			return LEADEnumDescConverter.GetEnumDescription(this.myVal, (string)value);
			IL_C1:
			if (true)
			{
			}
			return LEADEnumDescConverter.GetEnumDescription((Enum)value);
			IL_E9:
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000075D4 File Offset: 0x000057D4
		[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily")]
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_39;
				case 1:
					if (true)
					{
					}
					if (value is Enum)
					{
						num = 2;
						continue;
					}
					goto IL_81;
				case 2:
					goto IL_6D;
				}
				if (value is string)
				{
					num = 0;
				}
				else
				{
					num = 1;
				}
			}
			IL_39:
			return LEADEnumDescConverter.GetEnumValue(this.myVal, (string)value);
			IL_6D:
			return LEADEnumDescConverter.GetEnumDescription((Enum)value);
			IL_81:
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000766C File Offset: 0x0000586C
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000767C File Offset: 0x0000587C
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			ArrayList arrayList;
			for (;;)
			{
				arrayList = new ArrayList();
				FieldInfo[] fields = this.myVal.GetFields();
				FieldInfo[] array = fields;
				int num = 0;
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						DescriptionAttribute[] array2;
						if (array2.Length > 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_4F;
					}
					case 1:
						goto IL_CE;
					case 2:
						goto IL_4F;
					case 3:
						goto IL_F2;
					case 4:
					{
						FieldInfo fieldInfo;
						arrayList.Add(fieldInfo.GetValue(fieldInfo.Name));
						num2 = 2;
						continue;
					}
					case 5:
					{
						if (num >= array.Length)
						{
							num2 = 3;
							continue;
						}
						FieldInfo fieldInfo = array[num];
						DescriptionAttribute[] array2 = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);
						num2 = 0;
						continue;
					}
					case 6:
						goto IL_CE;
					}
					break;
					IL_4F:
					num++;
					if (true)
					{
					}
					num2 = 1;
					continue;
					IL_CE:
					num2 = 5;
				}
			}
			IL_F2:
			return new TypeConverter.StandardValuesCollection(arrayList);
		}

		// Token: 0x0400004E RID: 78
		protected Type myVal;
	}
}
