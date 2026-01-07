using System;
using System.Reflection;

namespace Castle.Core
{
	// Token: 0x02000040 RID: 64
	[Serializable]
	public class ConstructorCandidate
	{
		// Token: 0x060001A9 RID: 425 RVA: 0x00003C54 File Offset: 0x00002C54
		public ConstructorCandidate(ConstructorInfo constructorInfo, params DependencyModel[] dependencies)
		{
			this.constructorInfo = constructorInfo;
			this.dependencies = dependencies;
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00003C6A File Offset: 0x00002C6A
		public ConstructorInfo Constructor
		{
			get
			{
				return this.constructorInfo;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00003C72 File Offset: 0x00002C72
		public DependencyModel[] Dependencies
		{
			get
			{
				return this.dependencies;
			}
		}

		// Token: 0x04000053 RID: 83
		private ConstructorInfo constructorInfo;

		// Token: 0x04000054 RID: 84
		private DependencyModel[] dependencies;
	}
}
