using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000068 RID: 104
	internal class InternalParameterRangeValue : IParameterRangeValue, IParameterValue
	{
		// Token: 0x060003FB RID: 1019 RVA: 0x00012184 File Offset: 0x00011184
		internal InternalParameterRangeValue(object lowerBound, object upperBound, RangeBoundType lowerBoundType, RangeBoundType upperBoundType, InternalParameterValues values)
		{
			this.m_LowerBound = lowerBound;
			this.m_UpperBound = upperBound;
			this.m_LowerBoundType = lowerBoundType;
			this.m_UpperBoundType = upperBoundType;
			this.m_Parent = values;
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x000121BC File Offset: 0x000111BC
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x000121D4 File Offset: 0x000111D4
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

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x000121EC File Offset: 0x000111EC
		// (set) Token: 0x060003FF RID: 1023 RVA: 0x00012204 File Offset: 0x00011204
		public virtual object LowerBound
		{
			get
			{
				return this.m_LowerBound;
			}
			set
			{
				this.m_LowerBound = value;
				this.m_Parent.Apply();
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x0001221C File Offset: 0x0001121C
		// (set) Token: 0x06000401 RID: 1025 RVA: 0x00012234 File Offset: 0x00011234
		public virtual RangeBoundType LowerBoundType
		{
			get
			{
				return this.m_LowerBoundType;
			}
			set
			{
				this.m_LowerBoundType = value;
				this.m_Parent.Apply();
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x0001224C File Offset: 0x0001124C
		// (set) Token: 0x06000403 RID: 1027 RVA: 0x00012264 File Offset: 0x00011264
		public virtual object UpperBound
		{
			get
			{
				return this.m_UpperBound;
			}
			set
			{
				this.m_UpperBound = value;
				this.m_Parent.Apply();
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x0001227C File Offset: 0x0001127C
		// (set) Token: 0x06000405 RID: 1029 RVA: 0x00012294 File Offset: 0x00011294
		public virtual RangeBoundType UpperBoundType
		{
			get
			{
				return this.m_UpperBoundType;
			}
			set
			{
				this.m_UpperBoundType = value;
				this.m_Parent.Apply();
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x000122AC File Offset: 0x000112AC
		public override bool Equals(object obj)
		{
			bool result;
			if (obj is InternalParameterRangeValue)
			{
				InternalParameterRangeValue internalParameterRangeValue = (InternalParameterRangeValue)obj;
				result = (this.m_LowerBoundType == internalParameterRangeValue.LowerBoundType && (this.m_LowerBoundType == RangeBoundType.NoBound || object.Equals(this.m_LowerBound, internalParameterRangeValue.LowerBound)) && this.m_UpperBoundType == internalParameterRangeValue.UpperBoundType && (this.m_UpperBoundType == RangeBoundType.NoBound || object.Equals(this.m_UpperBound, internalParameterRangeValue.UpperBound)));
			}
			else if (obj is ParameterRangeValue)
			{
				ParameterRangeValue parameterRangeValue = (ParameterRangeValue)obj;
				result = (this.m_LowerBoundType == parameterRangeValue.LowerBoundType && (this.m_LowerBoundType == RangeBoundType.NoBound || object.Equals(this.m_LowerBound, parameterRangeValue.StartValue)) && this.m_UpperBoundType == parameterRangeValue.UpperBoundType && (this.m_UpperBoundType == RangeBoundType.NoBound || object.Equals(this.m_UpperBound, parameterRangeValue.EndValue)));
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x000123A4 File Offset: 0x000113A4
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x040000FA RID: 250
		private InternalParameterValues m_Parent = null;

		// Token: 0x040000FB RID: 251
		private object m_LowerBound;

		// Token: 0x040000FC RID: 252
		private object m_UpperBound;

		// Token: 0x040000FD RID: 253
		private RangeBoundType m_LowerBoundType;

		// Token: 0x040000FE RID: 254
		private RangeBoundType m_UpperBoundType;

		// Token: 0x040000FF RID: 255
		private string m_Description;
	}
}
