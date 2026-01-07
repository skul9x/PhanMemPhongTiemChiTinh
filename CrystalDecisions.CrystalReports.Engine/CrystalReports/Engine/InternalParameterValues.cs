using System;
using System.Collections;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000066 RID: 102
	internal class InternalParameterValues : CollectionBase, IParameterValues, IList, ICollection, IEnumerable
	{
		// Token: 0x060003E5 RID: 997 RVA: 0x00011B74 File Offset: 0x00010B74
		public InternalParameterValues(ParameterFieldDefinition fieldDef, bool isCurrentValues)
		{
			this.fieldDefinition = fieldDef;
			this.m_isCurrentValue = isCurrentValues;
			ParameterValues parameterValues;
			if (isCurrentValues)
			{
				parameterValues = fieldDef.CurrentValues;
			}
			else
			{
				parameterValues = fieldDef.DefaultValues;
			}
			if (parameterValues != null)
			{
				foreach (object obj in parameterValues)
				{
					ParameterValue parameterValue = (ParameterValue)obj;
					if (parameterValue.IsRange)
					{
						ParameterRangeValue parameterRangeValue = (ParameterRangeValue)parameterValue;
						base.InnerList.Add(new ParameterRangeValue(new InternalParameterRangeValue(parameterRangeValue.StartValue, parameterRangeValue.EndValue, parameterRangeValue.UpperBoundType, parameterRangeValue.LowerBoundType, this)));
					}
					else
					{
						ParameterDiscreteValue parameterDiscreteValue = (ParameterDiscreteValue)parameterValue;
						base.InnerList.Add(new ParameterDiscreteValue(new InternalParameterDiscreteValue(parameterDiscreteValue.Value, this)));
					}
				}
			}
		}

		// Token: 0x170001AF RID: 431
		public virtual ParameterValue this[int index]
		{
			get
			{
				return (ParameterValue)base.InnerList[index];
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x00011CC0 File Offset: 0x00010CC0
		// (set) Token: 0x060003E8 RID: 1000 RVA: 0x00011CD8 File Offset: 0x00010CD8
		internal virtual bool IsCurrentValue
		{
			get
			{
				return this.m_isCurrentValue;
			}
			set
			{
				this.m_isCurrentValue = value;
			}
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00011CE4 File Offset: 0x00010CE4
		internal virtual void Apply()
		{
			if (this.IsCurrentValue)
			{
				this.fieldDefinition.ApplyCurrentValues(this);
			}
			else
			{
				this.fieldDefinition.ApplyDefaultValues(this);
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00011D1C File Offset: 0x00010D1C
		public virtual void Insert(int index, ParameterValue parameterValue)
		{
			if (parameterValue is ParameterDiscreteValue)
			{
				ParameterDiscreteValue parameterDiscreteValue = (ParameterDiscreteValue)parameterValue;
				base.InnerList.Insert(index, new ParameterDiscreteValue(new InternalParameterDiscreteValue(parameterDiscreteValue.Value, this)));
			}
			else
			{
				ParameterRangeValue parameterRangeValue = (ParameterRangeValue)parameterValue;
				base.InnerList.Insert(index, new ParameterRangeValue(new InternalParameterRangeValue(parameterRangeValue.StartValue, parameterRangeValue.EndValue, parameterRangeValue.LowerBoundType, parameterRangeValue.UpperBoundType, this)));
			}
			this.Apply();
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00011DA4 File Offset: 0x00010DA4
		public virtual int Add(ParameterValue parameterValue)
		{
			int count = base.Count;
			this.Insert(count, parameterValue);
			return count;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00011DC8 File Offset: 0x00010DC8
		public virtual void AddRange(ICollection parameterValues)
		{
			foreach (object obj in parameterValues)
			{
				ParameterValue parameterValue = (ParameterValue)obj;
				this.Add(parameterValue);
			}
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00011E2C File Offset: 0x00010E2C
		public virtual void InsertRange(int index, ICollection parameterValues)
		{
			foreach (object obj in parameterValues)
			{
				ParameterValue parameterValue = (ParameterValue)obj;
				this.Insert(index, parameterValue);
				index++;
			}
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00011E94 File Offset: 0x00010E94
		public virtual ParameterDiscreteValue AddValue(object value)
		{
			ParameterDiscreteValue parameterDiscreteValue = new ParameterDiscreteValue(new InternalParameterDiscreteValue(value, this));
			base.InnerList.Add(parameterDiscreteValue);
			this.Apply();
			return parameterDiscreteValue;
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00011EC8 File Offset: 0x00010EC8
		public virtual ParameterRangeValue AddRangeValue(object lowerBound, object upperBound, RangeBoundType lowerBoundType, RangeBoundType upperBoundType)
		{
			ParameterRangeValue parameterRangeValue = new ParameterRangeValue(new InternalParameterRangeValue(lowerBound, upperBound, lowerBoundType, upperBoundType, this));
			base.InnerList.Add(parameterRangeValue);
			this.Apply();
			return parameterRangeValue;
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00011F00 File Offset: 0x00010F00
		protected override void OnClearComplete()
		{
			base.OnClearComplete();
			this.Apply();
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00011F14 File Offset: 0x00010F14
		public override bool Equals(object obj)
		{
			bool result;
			if (obj is InternalParameterValues)
			{
				InternalParameterValues internalParameterValues = (InternalParameterValues)obj;
				if (base.Count != internalParameterValues.Count)
				{
					result = false;
				}
				else
				{
					for (int i = 0; i < base.Count; i++)
					{
						if (!object.Equals(this[i], internalParameterValues[i]))
						{
							return false;
						}
					}
					result = true;
				}
			}
			else if (obj is ParameterValues)
			{
				ParameterValues parameterValues = (ParameterValues)obj;
				if (base.Count != parameterValues.Count)
				{
					result = false;
				}
				else
				{
					for (int i = 0; i < base.Count; i++)
					{
						if (!object.Equals(this[i], parameterValues[i]))
						{
							return false;
						}
					}
					result = true;
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0001200C File Offset: 0x0001100C
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x040000F5 RID: 245
		private ParameterFieldDefinition fieldDefinition = null;

		// Token: 0x040000F6 RID: 246
		private bool m_isCurrentValue = true;
	}
}
