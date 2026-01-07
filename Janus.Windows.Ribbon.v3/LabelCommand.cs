using System;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000081 RID: 129
	public class LabelCommand : ButtonCommand
	{
		// Token: 0x06000BD5 RID: 3029 RVA: 0x0004FE70 File Offset: 0x0004E070
		public LabelCommand()
		{
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x0004FE78 File Offset: 0x0004E078
		public LabelCommand(string key) : base(key)
		{
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x0004FE81 File Offset: 0x0004E081
		public LabelCommand(string key, string text) : this(key, text, -1)
		{
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0004FE8C File Offset: 0x0004E08C
		public LabelCommand(string key, string text, int imageIndex) : base(key)
		{
			base.Key = key;
			base.Text = text;
			base.ImageIndex = imageIndex;
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x0004FEAA File Offset: 0x0004E0AA
		internal override CommandType CommandType
		{
			get
			{
				return CommandType.Label;
			}
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x0004FEAE File Offset: 0x0004E0AE
		internal override CommandSizeStyle GetSizeStyle()
		{
			if (this.SizeStyle == CommandSizeStyle.Default)
			{
				return CommandSizeStyle.Small;
			}
			return this.SizeStyle;
		}
	}
}
