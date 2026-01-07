using System;

namespace Leadtools.Codecs
{
	// Token: 0x0200027B RID: 635
	public class CodecsVectorOptions
	{
		// Token: 0x06000A3F RID: 2623 RVA: 0x00025BDC File Offset: 0x00024FDC
		internal CodecsVectorOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsVectorLoadOptions(owner);
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsVectorOptions()
		{
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000A41 RID: 2625 RVA: 0x0001C310 File Offset: 0x0001B710
		public CodecsVectorLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		// Token: 0x0400089B RID: 2203
		private CodecsOptions _owner;

		// Token: 0x0400089C RID: 2204
		private CodecsVectorLoadOptions _load;
	}
}
