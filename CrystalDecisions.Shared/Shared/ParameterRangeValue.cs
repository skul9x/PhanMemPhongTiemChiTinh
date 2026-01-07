using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000140 RID: 320
	[CLSCompliant(true)]
	[XmlRoot]
	public class ParameterRangeValue : ParameterValue, ICloneable
	{
		// Token: 0x06000499 RID: 1177 RVA: 0x0001307C File Offset: 0x0001207C
		public ParameterRangeValue()
		{
			base.Kind = DiscreteOrRangeKind.RangeValue;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x000130C8 File Offset: 0x000120C8
		public ParameterRangeValue(ParameterRangeValue value)
		{
			base.Kind = value.Kind;
			this.m_StartValue = value.StartValue;
			this.m_EndValue = value.EndValue;
			this.UUpperBoundType = value.UUpperBoundType;
			this.ULowerBoundType = value.ULowerBoundType;
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0001314C File Offset: 0x0001214C
		public ParameterRangeValue(IParameterRangeValue value)
		{
			base.Kind = DiscreteOrRangeKind.RangeValue;
			this.m_ParameterValue = value;
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x000131A0 File Offset: 0x000121A0
		public virtual object Clone()
		{
			return new ParameterRangeValue(this);
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x000131B8 File Offset: 0x000121B8
		// (set) Token: 0x0600049E RID: 1182 RVA: 0x000131F0 File Offset: 0x000121F0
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

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x00013228 File Offset: 0x00012228
		// (set) Token: 0x060004A0 RID: 1184 RVA: 0x00013260 File Offset: 0x00012260
		[XmlElement("StartValueDouble", typeof(double))]
		[XmlElement("StartValueBool", typeof(bool))]
		[XmlElement("StartValueDateTime", typeof(DateTime))]
		[XmlElement("StartValueString", typeof(string), IsNullable = true)]
		[XmlElement("StartValueCurrency", typeof(decimal))]
		public object StartValue
		{
			get
			{
				object result;
				if (this.m_ParameterValue == null)
				{
					result = this.m_StartValue;
				}
				else
				{
					result = this.m_ParameterValue.LowerBound;
				}
				return result;
			}
			set
			{
				if (this.m_ParameterValue == null)
				{
					this.m_StartValue = SharedUtils.ConvertToDecimal(value);
				}
				else
				{
					this.m_ParameterValue.LowerBound = value;
				}
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x000132A0 File Offset: 0x000122A0
		// (set) Token: 0x060004A2 RID: 1186 RVA: 0x000132D8 File Offset: 0x000122D8
		[XmlElement("EndValueBool", typeof(bool))]
		[XmlElement("EndValueDateTime", typeof(DateTime))]
		[XmlElement("EndValueCurrency", typeof(decimal))]
		[XmlElement("EndValueDouble", typeof(double))]
		[XmlElement("EndValueString", typeof(string), IsNullable = true)]
		public object EndValue
		{
			get
			{
				object result;
				if (this.m_ParameterValue == null)
				{
					result = this.m_EndValue;
				}
				else
				{
					result = this.m_ParameterValue.UpperBound;
				}
				return result;
			}
			set
			{
				if (this.m_ParameterValue == null)
				{
					this.m_EndValue = SharedUtils.ConvertToDecimal(value);
				}
				else
				{
					this.m_ParameterValue.UpperBound = value;
				}
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x00013318 File Offset: 0x00012318
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x00013330 File Offset: 0x00012330
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[XmlAttribute]
		public int UUpperBoundType
		{
			get
			{
				return (int)this.m_UpperBoundType;
			}
			set
			{
				this.UpperBoundType = (RangeBoundType)value;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0001333C File Offset: 0x0001233C
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x00013374 File Offset: 0x00012374
		[XmlIgnore]
		public RangeBoundType UpperBoundType
		{
			get
			{
				RangeBoundType upperBoundType;
				if (this.m_ParameterValue == null)
				{
					upperBoundType = this.m_UpperBoundType;
				}
				else
				{
					upperBoundType = this.m_ParameterValue.UpperBoundType;
				}
				return upperBoundType;
			}
			set
			{
				if (this.m_ParameterValue == null)
				{
					this.m_UpperBoundType = value;
				}
				else
				{
					this.m_ParameterValue.UpperBoundType = value;
				}
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x000133AC File Offset: 0x000123AC
		// (set) Token: 0x060004A8 RID: 1192 RVA: 0x000133C4 File Offset: 0x000123C4
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[XmlAttribute]
		public int ULowerBoundType
		{
			get
			{
				return (int)this.m_LowerBoundType;
			}
			set
			{
				this.LowerBoundType = (RangeBoundType)value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x000133D0 File Offset: 0x000123D0
		// (set) Token: 0x060004AA RID: 1194 RVA: 0x00013408 File Offset: 0x00012408
		[XmlIgnore]
		public RangeBoundType LowerBoundType
		{
			get
			{
				RangeBoundType lowerBoundType;
				if (this.m_ParameterValue == null)
				{
					lowerBoundType = this.m_LowerBoundType;
				}
				else
				{
					lowerBoundType = this.m_ParameterValue.LowerBoundType;
				}
				return lowerBoundType;
			}
			set
			{
				if (this.m_ParameterValue == null)
				{
					this.m_LowerBoundType = value;
				}
				else
				{
					this.m_ParameterValue.LowerBoundType = value;
				}
			}
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00013440 File Offset: 0x00012440
		public override bool Equals(object obj)
		{
			bool result;
			if (this.m_ParameterValue == null)
			{
				if (obj is ParameterRangeValue)
				{
					ParameterRangeValue parameterRangeValue = (ParameterRangeValue)obj;
					result = (this.m_LowerBoundType == parameterRangeValue.LowerBoundType && (this.m_LowerBoundType == RangeBoundType.NoBound || object.Equals(this.m_StartValue, parameterRangeValue.StartValue)) && this.m_UpperBoundType == parameterRangeValue.UpperBoundType && (this.m_UpperBoundType == RangeBoundType.NoBound || object.Equals(this.m_EndValue, parameterRangeValue.EndValue)));
				}
				else
				{
					result = (obj is IParameterRangeValue && obj.Equals(this));
				}
			}
			else
			{
				result = this.m_ParameterValue.Equals(obj);
			}
			return result;
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00013504 File Offset: 0x00012504
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x04000E36 RID: 3638
		private IParameterRangeValue m_ParameterValue = null;

		// Token: 0x04000E37 RID: 3639
		private object m_StartValue = null;

		// Token: 0x04000E38 RID: 3640
		private object m_EndValue = null;

		// Token: 0x04000E39 RID: 3641
		private RangeBoundType m_UpperBoundType = RangeBoundType.BoundInclusive;

		// Token: 0x04000E3A RID: 3642
		private RangeBoundType m_LowerBoundType = RangeBoundType.BoundInclusive;

		// Token: 0x04000E3B RID: 3643
		private string m_Description = string.Empty;
	}
}
