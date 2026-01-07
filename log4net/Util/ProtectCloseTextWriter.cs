using System;
using System.IO;

namespace log4net.Util
{
	// Token: 0x020000CB RID: 203
	public class ProtectCloseTextWriter : TextWriterAdapter
	{
		// Token: 0x06000609 RID: 1545 RVA: 0x0001234D File Offset: 0x0001134D
		public ProtectCloseTextWriter(TextWriter writer) : base(writer)
		{
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00012356 File Offset: 0x00011356
		public void Attach(TextWriter writer)
		{
			base.Writer = writer;
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0001235F File Offset: 0x0001135F
		public override void Close()
		{
		}
	}
}
