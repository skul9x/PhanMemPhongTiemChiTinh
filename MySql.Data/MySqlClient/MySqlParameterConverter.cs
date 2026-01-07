using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Data;
using System.Globalization;
using System.Reflection;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000018 RID: 24
	internal class MySqlParameterConverter : TypeConverter
	{
		// Token: 0x0600010A RID: 266 RVA: 0x00009C2F File Offset: 0x00008C2F
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00009C48 File Offset: 0x00008C48
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(InstanceDescriptor))
			{
				ConstructorInfo constructor = typeof(MySqlParameter).GetConstructor(new Type[]
				{
					typeof(string),
					typeof(MySqlDbType),
					typeof(int),
					typeof(ParameterDirection),
					typeof(bool),
					typeof(byte),
					typeof(byte),
					typeof(string),
					typeof(DataRowVersion),
					typeof(object)
				});
				MySqlParameter mySqlParameter = (MySqlParameter)value;
				return new InstanceDescriptor(constructor, new object[]
				{
					mySqlParameter.ParameterName,
					mySqlParameter.DbType,
					mySqlParameter.Size,
					mySqlParameter.Direction,
					mySqlParameter.IsNullable,
					mySqlParameter.Precision,
					mySqlParameter.Scale,
					mySqlParameter.SourceColumn,
					mySqlParameter.SourceVersion,
					mySqlParameter.Value
				});
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
