using System;

namespace Castle.Core
{
	// Token: 0x02000043 RID: 67
	[Serializable]
	public class DependencyModel
	{
		// Token: 0x060001B0 RID: 432 RVA: 0x00003CEC File Offset: 0x00002CEC
		public DependencyModel(DependencyType type, string dependencyKey, Type targetType, bool isOptional)
		{
			this.dependencyType = type;
			this.dependencyKey = dependencyKey;
			this.targetType = targetType;
			this.isOptional = isOptional;
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00003D11 File Offset: 0x00002D11
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x00003D19 File Offset: 0x00002D19
		public DependencyType DependencyType
		{
			get
			{
				return this.dependencyType;
			}
			set
			{
				this.dependencyType = value;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x00003D22 File Offset: 0x00002D22
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x00003D2A File Offset: 0x00002D2A
		public string DependencyKey
		{
			get
			{
				return this.dependencyKey;
			}
			set
			{
				this.dependencyKey = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00003D33 File Offset: 0x00002D33
		public Type TargetType
		{
			get
			{
				return this.targetType;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00003D3B File Offset: 0x00002D3B
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x00003D43 File Offset: 0x00002D43
		public bool IsOptional
		{
			get
			{
				return this.isOptional;
			}
			set
			{
				this.isOptional = value;
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00003D4C File Offset: 0x00002D4C
		public override string ToString()
		{
			return string.Format("{0} dependency '{1}' type '{2}'", this.DependencyType, this.dependencyKey, this.TargetType);
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00003D70 File Offset: 0x00002D70
		public override int GetHashCode()
		{
			int num = this.dependencyKey.GetHashCode();
			num += (37 ^ this.targetType.GetHashCode());
			num += (37 ^ this.isOptional.GetHashCode());
			return num + (37 ^ this.dependencyType.GetHashCode());
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00003DC4 File Offset: 0x00002DC4
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			DependencyModel dependencyModel = obj as DependencyModel;
			return dependencyModel != null && object.Equals(this.dependencyKey, dependencyModel.dependencyKey) && object.Equals(this.targetType, dependencyModel.targetType) && object.Equals(this.isOptional, dependencyModel.isOptional) && object.Equals(this.dependencyType, dependencyModel.dependencyType);
		}

		// Token: 0x0400005A RID: 90
		private string dependencyKey;

		// Token: 0x0400005B RID: 91
		private Type targetType;

		// Token: 0x0400005C RID: 92
		private bool isOptional;

		// Token: 0x0400005D RID: 93
		private DependencyType dependencyType;
	}
}
