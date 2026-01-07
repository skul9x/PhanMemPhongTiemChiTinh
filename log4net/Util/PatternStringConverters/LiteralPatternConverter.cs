using System;
using System.IO;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x0200003F RID: 63
	internal class LiteralPatternConverter : PatternConverter
	{
		// Token: 0x06000197 RID: 407 RVA: 0x00005030 File Offset: 0x00004030
		public override PatternConverter SetNext(PatternConverter pc)
		{
			LiteralPatternConverter literalPatternConverter = pc as LiteralPatternConverter;
			if (literalPatternConverter != null)
			{
				this.Option += literalPatternConverter.Option;
				return this;
			}
			return base.SetNext(pc);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00005067 File Offset: 0x00004067
		public override void Format(TextWriter writer, object state)
		{
			writer.Write(this.Option);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00005075 File Offset: 0x00004075
		protected override void Convert(TextWriter writer, object state)
		{
			throw new InvalidOperationException("Should never get here because of the overridden Format method");
		}
	}
}
