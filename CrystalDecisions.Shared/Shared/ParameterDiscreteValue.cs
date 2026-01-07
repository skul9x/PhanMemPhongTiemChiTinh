using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200013F RID: 319
	[CLSCompliant(true)]
	[XmlRoot]
	public class ParameterDiscreteValue : ParameterValue, ICloneable
	{
		// Token: 0x0600048F RID: 1167 RVA: 0x00012E4A File Offset: 0x00011E4A
		public ParameterDiscreteValue()
		{
			base.Kind = DiscreteOrRangeKind.DiscreteValue;
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00012E76 File Offset: 0x00011E76
		public ParameterDiscreteValue(ParameterDiscreteValue value)
		{
			base.Kind = value.Kind;
			this.m_Value = value.Value;
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00012EB3 File Offset: 0x00011EB3
		public ParameterDiscreteValue(IParameterDiscreteValue value)
		{
			base.Kind = DiscreteOrRangeKind.DiscreteValue;
			this.m_ParameterValue = value;
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x00012EE8 File Offset: 0x00011EE8
		// (set) Token: 0x06000493 RID: 1171 RVA: 0x00012F20 File Offset: 0x00011F20
		public override string Description
		{
			get
			{
				string description;
				if (this.m_ParameterValue == null)
				{
					description = this.m_Description;
				}
				else
				{
					description = this.m_ParameterValue.Description;
				}
				return description;
			}
			set
			{
				if (this.m_ParameterValue == null)
				{
					this.m_Description = value;
				}
				else
				{
					this.m_ParameterValue.Description = value;
				}
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00012F58 File Offset: 0x00011F58
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x00012F90 File Offset: 0x00011F90
		[XmlElement("ValueDouble", typeof(double))]
		[XmlElement("ValueCurrency", typeof(decimal))]
		[XmlElement("ValueDateTime", typeof(DateTime))]
		[XmlElement("ValueBool", typeof(bool))]
		[XmlElement("ValueString", typeof(string), IsNullable = true)]
		public object Value
		{
			get
			{
				object value;
				if (this.m_ParameterValue == null)
				{
					value = this.m_Value;
				}
				else
				{
					value = this.m_ParameterValue.Value;
				}
				return value;
			}
			set
			{
				if (this.m_ParameterValue == null)
				{
					this.m_Value = SharedUtils.ConvertToDecimal(value);
				}
				else
				{
					this.m_ParameterValue.Value = value;
				}
			}
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00012FD0 File Offset: 0x00011FD0
		public virtual object Clone()
		{
			return new ParameterDiscreteValue(this);
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00012FE8 File Offset: 0x00011FE8
		public override bool Equals(object obj)
		{
			bool result;
			if (this.m_ParameterValue == null)
			{
				if (obj is ParameterDiscreteValue)
				{
					ParameterDiscreteValue parameterDiscreteValue = (ParameterDiscreteValue)obj;
					result = object.Equals(this.m_Value, parameterDiscreteValue.Value);
				}
				else
				{
					result = (obj is IParameterDiscreteValue && obj.Equals(this));
				}
			}
			else
			{
				result = this.m_ParameterValue.Equals(obj);
			}
			return result;
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00013064 File Offset: 0x00012064
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x04000E33 RID: 3635
		private IParameterDiscreteValue m_ParameterValue = null;

		// Token: 0x04000E34 RID: 3636
		private string m_Description = string.Empty;

		// Token: 0x04000E35 RID: 3637
		private object m_Value = null;
	}
}
