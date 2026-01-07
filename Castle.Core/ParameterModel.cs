using System;
using Castle.Core.Configuration;

namespace Castle.Core
{
	// Token: 0x0200004C RID: 76
	[Serializable]
	public class ParameterModel
	{
		// Token: 0x060001E2 RID: 482 RVA: 0x00004118 File Offset: 0x00003118
		public ParameterModel(string name, string value)
		{
			this.name = name;
			this.value = value;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000412E File Offset: 0x0000312E
		public ParameterModel(string name, IConfiguration value)
		{
			this.name = name;
			this.configValue = value;
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x00004144 File Offset: 0x00003144
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000414C File Offset: 0x0000314C
		public string Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x00004154 File Offset: 0x00003154
		public IConfiguration ConfigValue
		{
			get
			{
				return this.configValue;
			}
		}

		// Token: 0x0400006C RID: 108
		private string name;

		// Token: 0x0400006D RID: 109
		private string value;

		// Token: 0x0400006E RID: 110
		private IConfiguration configValue;
	}
}
