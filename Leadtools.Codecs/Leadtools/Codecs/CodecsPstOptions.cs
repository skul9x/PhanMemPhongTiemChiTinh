using System;

namespace Leadtools.Codecs
{
	// Token: 0x0200027D RID: 637
	public class CodecsPstOptions
	{
		// Token: 0x06000A4A RID: 2634 RVA: 0x00023B30 File Offset: 0x00022F30
		internal CodecsPstOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsPstLoadOptions(owner);
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsPstOptions()
		{
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x0001C408 File Offset: 0x0001B808
		public CodecsPstLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		// Token: 0x0400089E RID: 2206
		private CodecsOptions _owner;

		// Token: 0x0400089F RID: 2207
		private CodecsPstLoadOptions _load;
	}
}
