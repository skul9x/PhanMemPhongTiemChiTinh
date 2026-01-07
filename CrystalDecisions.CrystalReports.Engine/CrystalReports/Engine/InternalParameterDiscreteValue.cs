using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000067 RID: 103
	internal class InternalParameterDiscreteValue : IParameterDiscreteValue, IParameterValue
	{
		// Token: 0x060003F3 RID: 1011 RVA: 0x00012024 File Offset: 0x00011024
		public InternalParameterDiscreteValue(object value, InternalParameterValues values) : this(value, string.Empty, values)
		{
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00012036 File Offset: 0x00011036
		public InternalParameterDiscreteValue(object value, string description, InternalParameterValues values)
		{
			this.m_Value = value;
			this.m_Description = description;
			this.m_Parent = values;
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00012058 File Offset: 0x00011058
		// (set) Token: 0x060003F6 RID: 1014 RVA: 0x00012070 File Offset: 0x00011070
		public virtual string Description
		{
			get
			{
				return this.m_Description;
			}
			set
			{
				this.m_Description = value;
				this.m_Parent.Apply();
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00012088 File Offset: 0x00011088
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x000120A0 File Offset: 0x000110A0
		public virtual object Value
		{
			get
			{
				return this.m_Value;
			}
			set
			{
				this.m_Value = value;
				this.m_Parent.Apply();
			}
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x000120B8 File Offset: 0x000110B8
		public override bool Equals(object obj)
		{
			bool result;
			if (obj is InternalParameterDiscreteValue)
			{
				InternalParameterDiscreteValue internalParameterDiscreteValue = (InternalParameterDiscreteValue)obj;
				if (this.m_Value == null)
				{
					result = (this.m_Value == internalParameterDiscreteValue.Value);
				}
				else
				{
					result = this.m_Value.Equals(internalParameterDiscreteValue.Value);
				}
			}
			else if (obj is ParameterDiscreteValue)
			{
				ParameterDiscreteValue parameterDiscreteValue = (ParameterDiscreteValue)obj;
				if (this.m_Value == null)
				{
					result = (this.m_Value == parameterDiscreteValue.Value);
				}
				else
				{
					result = this.m_Value.Equals(parameterDiscreteValue.Value);
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0001216C File Offset: 0x0001116C
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x040000F7 RID: 247
		private InternalParameterValues m_Parent;

		// Token: 0x040000F8 RID: 248
		private object m_Value;

		// Token: 0x040000F9 RID: 249
		private string m_Description;
	}
}
