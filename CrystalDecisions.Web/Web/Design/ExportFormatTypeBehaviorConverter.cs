using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.Design
{
	// Token: 0x02000040 RID: 64
	public class ExportFormatTypeBehaviorConverter : EnumConverter
	{
		// Token: 0x0600043C RID: 1084 RVA: 0x00019D54 File Offset: 0x00018D54
		static ExportFormatTypeBehaviorConverter()
		{
			ExportFormatTypeBehaviorConverter.stringValues[0] = "NotSet";
			ExportFormatTypeBehaviorConverter.stringValues[1] = "Crystal Report";
			ExportFormatTypeBehaviorConverter.stringValues[2] = "Rich Text";
			ExportFormatTypeBehaviorConverter.stringValues[3] = "MS Word";
			ExportFormatTypeBehaviorConverter.stringValues[4] = "MS Excel";
			ExportFormatTypeBehaviorConverter.stringValues[6] = "HTML 3.2";
			ExportFormatTypeBehaviorConverter.stringValues[7] = "HTML 4.0";
			ExportFormatTypeBehaviorConverter.stringValues[8] = "MS Excel record only";
			ExportFormatTypeBehaviorConverter.stringValues[5] = "PDF";
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00019DDB File Offset: 0x00018DDB
		public ExportFormatTypeBehaviorConverter() : base(typeof(ExportFormatType))
		{
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00019DF0 File Offset: 0x00018DF0
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00019E24 File Offset: 0x00018E24
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			object result;
			if (value == null)
			{
				result = null;
			}
			else
			{
				if (value is string)
				{
					string text = ((string)value).Trim();
					if (text.Length == 0)
					{
						return ExportFormatType.NoFormat;
					}
					string text2 = text;
					switch (text2)
					{
					case "NotSet":
						return ExportFormatType.NoFormat;
					case "Crystal Report":
						return ExportFormatType.CrystalReport;
					case "Rich Text":
						return ExportFormatType.RichText;
					case "MS Word":
						return ExportFormatType.WordForWindows;
					case "MS Excel":
						return ExportFormatType.Excel;
					case "MS Excel record only":
						return ExportFormatType.ExcelRecord;
					case "PDF":
						return ExportFormatType.PortableDocFormat;
					case "HTML 3.2":
						return ExportFormatType.HTML32;
					case "HTML 4.0":
						return ExportFormatType.HTML40;
					}
				}
				result = base.ConvertFrom(context, culture, value);
			}
			return result;
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00019FA8 File Offset: 0x00018FA8
		public override bool CanConvertTo(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertTo(context, sourceType);
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00019FDC File Offset: 0x00018FDC
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			object result;
			if (destinationType == typeof(string) && (int)value <= 8)
			{
				result = ExportFormatTypeBehaviorConverter.stringValues[(int)value];
			}
			else
			{
				if (destinationType == typeof(InstanceDescriptor) && value != null)
				{
					FieldInfo field = typeof(ExportFormatType).GetField(value.ToString());
					if (field != null)
					{
						return new InstanceDescriptor(field, null);
					}
				}
				result = base.ConvertTo(context, culture, value, destinationType);
			}
			return result;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0001A06C File Offset: 0x0001906C
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (base.Values == null)
			{
				base.GetStandardValues(context);
				ArrayList arrayList = new ArrayList(base.Values);
				arrayList.Remove(ExportFormatType.HTML32);
				arrayList.Remove(ExportFormatType.HTML40);
				base.Values = new TypeConverter.StandardValuesCollection(arrayList);
			}
			return base.Values;
		}

		// Token: 0x04000276 RID: 630
		private static string[] stringValues = new string[9];
	}
}
